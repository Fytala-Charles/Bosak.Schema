// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests default suffix projection and explicit overrides on nested integer groups.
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
public sealed class NestedIntegerGroupTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private const string Id = "PopenContent/s3_4_1ii01";
    private const string Ordered = "<a>1</a><b>2</b>";
    private const string Unordered = "<n>8</n><m>7</m>";
    private const string Body = "<p>" + Ordered + "</p><o>" + Ordered +
        "</o><i>" + Unordered + "</i><u>" + Unordered + "</u>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Compiles the original schema and rejects the misplaced wildcard elements.</summary>
    [Fact]
    public void Original() => Check(Id, Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!, false);

    /// <summary>Exercises the independent suffix positions and required members.</summary>
    /// <param name="before">Original instance fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Unordered, Unordered, true)]
    [InlineData(Unordered, "<m>3</m><n>4</n>", true)]
    [InlineData("</u>", "<e/></u><extra/>", true)]
    [InlineData("</u>", "</u><u>tail</u>", true)]
    [InlineData("</i>", "<m>untyped</m></i>", true)]
    [InlineData("</p>", "<extra/></p>", false)]
    [InlineData("</o>", "<extra/></o>", false)]
    [InlineData("<i>", "<i><e/>", false)]
    [InlineData("</n>", "</n><e/>", false)]
    [InlineData("</i>", "</i><e/>", false)]
    [InlineData(Unordered, "<m>3</m>", false)]
    [InlineData(Unordered, "<m>3</m><m>4</m><n>1</n>", false)]
    [InlineData(Unordered, "<m>bad</m><n>1</n>", false)]
    [InlineData(Ordered, "<b>2</b><a>1</a>", false)]
    public void Placement(string before, string after, bool valid) =>
        Check(Id, $"<a:root xmlns:a='a'>{Body.Replace(before, after, StringComparison.Ordinal)}</a:root>", valid);

    /// <summary>Counts wildcard leaves across sibling groups and the outer suffix.</summary>
    /// <param name="extra">Number of outer wildcard leaves.</param>
    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    public void Capacity(int extra)
    {
        var body = Body.Replace("</i>", "<extra/></i>", StringComparison.Ordinal) +
            string.Concat(Enumerable.Repeat("<extra/>", extra));
        Check(Id, $"<a:root xmlns:a='a'>{body}</a:root>", true, overLimit: extra == 8);
    }

    /// <summary>Refuses an optional unordered member under the default suffix.</summary>
    [Fact]
    public void OptionalMember() => Check(Id, "", null, "name=\"m\"", "name=\"m\" minOccurs=\"0\"");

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
