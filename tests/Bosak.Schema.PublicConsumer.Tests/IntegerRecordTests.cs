// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests concrete integer extensions and conditional equality on repeated records.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercises the original catalogs and isolated controls through both session types.</summary>
public sealed class IntegerRecordTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private const string Id = "CTA/typeAlternatives_001";
    private const string Triangle = "<polygon kind='triangle'><a>1</a><b>2</b><c>3</c></polygon>";
    private const string Square = "<polygon kind='square'><a>1</a><b>1</b><c>1</c><d>1</d></polygon>";
    private const string Rectangle = "<polygon kind='rectangle'><a>3</a><b>1</b><c>3</c><d>1</d></polygon>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Assesses the unchanged upstream document.</summary>
    [Fact]
    public void Original() => Check(Id, Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!, true);

    /// <summary>Checks lexical selection, typed comparisons and required content.</summary>
    /// <param name="body">Polygon records.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Triangle + Rectangle + Square, true)]
    [InlineData(Rectangle + Square + Triangle + Rectangle, true)]
    [InlineData("<polygon kind='square'><a>02</a><b>2</b><c>+2</c><d>2</d></polygon>", true)]
    [InlineData("<polygon kind='square'><a>1</a><b>2</b><c>2</c><d>2</d></polygon>", false)]
    [InlineData("<polygon kind='square'><a>1</a><b>1</b><c>2</c><d>2</d></polygon>", false)]
    [InlineData("<polygon kind='square'><a>1</a><b>1</b><c>1</c><d>2</d></polygon>", false)]
    [InlineData("<polygon kind='rectangle'><a>1</a><b>1</b><c>2</c><d>1</d></polygon>", false)]
    [InlineData("<polygon kind='rectangle'><a>1</a><b>2</b><c>1</c><d>1</d></polygon>", false)]
    [InlineData("<polygon kind='rectangle'><a>1</a><b>2</b><c>1</c></polygon>", false)]
    [InlineData("<polygon kind='square '><a>1</a><b>2</b><c>3</c></polygon>", true)]
    [InlineData("<polygon kind='Square'><a>1</a><b>2</b><c>3</c></polygon>", true)]
    [InlineData("<polygon kind='square'><a>0</a><b>0</b><c>0</c><d>0</d></polygon>", false)]
    [InlineData("<polygon><a>1</a><b>2</b><c>3</c></polygon>", false)]
    [InlineData("<polygon kind='other'><a>1</a><b>2</b><c>3</c><d>4</d></polygon>", false)]
    [InlineData("", false)]
    public void Selection(string body, bool valid) => Check(Id, $"<shapes>{body}</shapes>", valid);

    /// <summary>Counts inherited and extended members against one document limit.</summary>
    /// <param name="last">Final record.</param>
    /// <param name="overLimit">Whether the input exceeds sixteen values.</param>
    [Theory]
    [InlineData(Square, false)]
    [InlineData(Square + Triangle, true)]
    public void Capacity(string last, bool overLimit) =>
        Check(Id, $"<shapes>{Square}{Rectangle}{Square}{last}</shapes>", true, overLimit: overLimit);

    /// <summary>Checks the declared upper bound independently of the value budget.</summary>
    [Fact]
    public void Finite() => Check(Id, $"<shapes>{Square}{Triangle}</shapes>", false, "unbounded", "1");

    /// <summary>Refuses unsupported attribute expressions and field comparisons.</summary>
    /// <param name="before">Original schema fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("@kind", "@unknown")]
    [InlineData("a = b", "a = missing")]
    [InlineData("a = c", "a != c")]
    [InlineData("else true()", "else false()")]
    [InlineData("name=\"d\"", "name=\"a\"")]
    [InlineData(" or ", " and ")]
    public void Refusal(string before, string after) => Check(Id, "", null, before, after);

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null, bool overLimit = false)
    {
        var group = Group(id);
        var root = group.GetProperty("rootUri").GetString()!;
        var catalog = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        if (before is not null)
        {
            Assert.Contains(before, catalog[root], StringComparison.Ordinal);
            catalog[root] = catalog[root].Replace(before, after, StringComparison.Ordinal);
        }
        foreach (var direct in catalog.Count == 1 ? new[] { false, true } : new[] { false })
        {
            var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
            var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
            using var session = scalar.Value;
            using var nodes = node.Value;
            var compile = valid is null ? NativeSchemaOutcome.Unsupported : NativeSchemaOutcome.Valid;
            Assert.Equal(compile, scalar.Outcome);
            Assert.Equal(compile, node.Outcome);
            if (valid is null) continue;
            var first = session!.Assess(xml, Context);
            var second = nodes!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = overLimit ? NativeSchemaOutcome.Unsupported : valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }
}
