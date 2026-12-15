// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests inherited suffix placement and nested wildcard scope.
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
public sealed class SuffixExtensionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Retains the four original W3C instance verdicts.</summary>
    /// <param name="id">Original selection group.</param>
    /// <param name="index">Index within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("Open/open027", 0, false)]
    [InlineData("Open/open027", 1, true)]
    [InlineData("PopenContent/s3_4_1v07", 0, true)]
    [InlineData("PopenContent/s3_4_1ii03", 0, false)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks suffix placement after the entire extended sequence.</summary>
    /// <param name="body">Child elements.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<a>text</a><a/><d/><e xmlns='http://open.com/'/>", true)]
    [InlineData("<a/><e xmlns='http://open.com/'/>", true)]
    [InlineData("<b/><d/>", false)]
    [InlineData("<a/><d/><d/>", false)]
    [InlineData("<a/><e xmlns='http://open.com/'/><a/>", false)]
    [InlineData("<a/><e/>", false)]
    public void Sequence(string body, bool valid) => Check("Open/open027", $"<doc>{body}</doc>", valid);

    /// <summary>Checks unordered members before lax suffix entry.</summary>
    /// <param name="body">Nested children.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<z>3</z><x>1</x><y>2</y><extra/>", true)]
    [InlineData("<x>1</x><y>2</y><extra/><z>3</z>", false)]
    [InlineData("<x>1</x><y>2</y>", false)]
    [InlineData("<x>1</x><y>2</y><z>bad</z>", false)]
    public void Unordered(string body, bool valid) =>
        Check("PopenContent/s3_4_1v07", $"<a:root xmlns:a='a'><p>{body}</p></a:root>", valid);

    /// <summary>Checks the default wildcard applies only on the enclosing type.</summary>
    /// <param name="body">Root children.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<e/><p><a>1</a><b>2</b></p>", false)]
    [InlineData("<w:e/><p><a>1</a><b>2</b></p><w:f/>", true)]
    [InlineData("<p><a>1</a><b>2</b><w:e/></p>", false)]
    [InlineData("<p><a>1</a><w:e/><b>2</b></p>", false)]
    [InlineData("<p><a>1</a><b>bad</b></p>", false)]
    public void Scope(string body, bool valid) =>
        Check("PopenContent/s3_4_1ii03", $"<a:root xmlns:a='a' xmlns:w='b'>{body}</a:root>", valid);

    /// <summary>Refuses unsupported variations without assessing an instance.</summary>
    /// <param name="id">Original selection group.</param>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("Open/open027", "name=\"d\" minOccurs=\"0\"", "name=\"d\" minOccurs=\"1\"")]
    [InlineData("PopenContent/s3_4_1ii03", "namespace=\"b\"", "namespace=\"../b\"")]
    public void Refusal(string id, string before, string after) => Check(id, "", null, before, after);

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null)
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
            var expected = valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }
}
