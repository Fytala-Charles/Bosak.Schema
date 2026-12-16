// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests unconstrained simple content and exact floating-point alternative selection.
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
public sealed class FloatingAlternativeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private const string Id = "TypeAlternativeTests/s3_12v04";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the unchanged upstream document and the two selected numeric values.</summary>
    [Fact]
    public void Original() => Check(Id, Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!, true, original: true);

    /// <summary>Checks fallback text and per-occurrence lexical selection.</summary>
    /// <param name="body">Local elements.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<elem1>text</elem1>", true)]
    [InlineData("<elem1/>", true)]
    [InlineData("<elem1 type='float '>text</elem1>", true)]
    [InlineData("<elem1 type='Double'>text</elem1>", true)]
    [InlineData("<elem1 type='float'>bad</elem1>", false)]
    [InlineData("<elem1 type='double'>bad</elem1>", false)]
    [InlineData("<elem1 type='float'>1.5</elem1><elem1>other</elem1><elem1 type='double'>2.5</elem1>", true)]
    [InlineData("<elem1 type='float'>INF</elem1><elem1 type='double'>NaN</elem1>", true)]
    [InlineData("<elem1 type='double'/>", false)]
    [InlineData("<elem1 extra='x'/>", false)]
    [InlineData("<elem1><nested/></elem1>", false)]
    [InlineData("", false)]
    [InlineData("<elem1/><elem1/><elem1/><elem1/><elem1/>", true)]
    [InlineData("<elem1/><elem1/><elem1/><elem1/><elem1/><elem1/>", false)]
    public void Selection(string body, bool valid) =>
        Check(Id, $"<t:root xmlns:t='http://xstest-tns'>{body}</t:root>", valid);

    /// <summary>Refuses unsupported selector and derivation shapes.</summary>
    /// <param name="before">Original schema text.</param>
    /// <param name="after">Replacement text.</param>
    [Theory]
    [InlineData("@type=", "@other=")]
    [InlineData("@type='float'", "exists(@type)")]
    [InlineData("base=\"xs:float\"", "base=\"xs:integer\"")]
    [InlineData("type=\"xs:string\"", "type=\"xs:integer\"")]
    public void Refusal(string before, string after) => Check(Id, "", null, before, after);

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null, bool original = false)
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
            if (!original) continue;
            Assert.True(float.IsPositiveInfinity(document!.ReadScalarItems(0).Single().FloatValue));
            Assert.True(double.IsPositiveInfinity(document.ReadScalarItems(1).Single().DoubleValue));
            Assert.True(float.IsPositiveInfinity(tree!.ReadElementItems([0]).Single().FloatValue));
            Assert.True(double.IsPositiveInfinity(tree.ReadElementItems([1]).Single().DoubleValue));
        }
    }
}
