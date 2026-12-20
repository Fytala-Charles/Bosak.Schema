// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests child wildcards, inherited string assertions and repeated skip interleave.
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
//                      | Charles Korthout | 0.2   | 20-12-2026     | Check explicit qualified child fields on both loading paths.                             |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercises the original catalogs and isolated controls through both session types.</summary>
public sealed class WildcardAndStringFacetTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));

    private const string Axis = "MS-IdentityConstraint2006-07-15/idL060";
    private const string Qualified = "MS-IdentityConstraint2006-07-15/idL063";
    private const string Inherited = "assertion/d4_3_15v07";
    private const string Combined = "assertion/d4_3_15v05";
    private const string Open = "Open/open025";
    private const string Table = "<root xmlns='myNS.tempuri.org'><t>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Assesses unchanged instances through both loading paths and session types.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="index">Instance within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Axis, 0, true)]
    [InlineData(Qualified, 0, true)]
    [InlineData(Inherited, 0, true)]
    [InlineData(Combined, 0, true)]
    [InlineData("Assert/assert_007", 0, true)]
    [InlineData(Open, 0, false)]
    [InlineData(Open, 1, true)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks field cardinality, exact target text and namespace selection.</summary>
    /// <param name="step">Reference field expression.</param>
    /// <param name="rows">Row content and keys.</param>
    /// <param name="valid">Expected validity or null for unsupported compilation.</param>
    [Theory]
    [InlineData("child::myNS:row", "<row>x</row></t><kid>x</kid>", true)]
    [InlineData("child::myNS:row", "<row>x</row></t><kid> x</kid>", false)]
    [InlineData("child::myNS:row", "<row>x</row><row>x</row></t><kid>x</kid>", false)]
    [InlineData("child::myNS:row", "<row>x</row></t><kid>x</kid><kid>x</kid>", false)]
    [InlineData("child::xsd:row", "", null)]
    [InlineData("child::myNS:other", "", null)]
    [InlineData("child::myNS:row/myNS:other", "", null)]
    [InlineData("child::row", "", null)]
    [InlineData("child::*", "<row>x</row></t><kid> x</kid>", false)]
    [InlineData("myNS:*", "<row>x</row><row>x</row></t><kid>x</kid>", false)]
    [InlineData("child::myNS:*", "<row>x</row></t><kid>x</kid>", true)]
    [InlineData("child::myNS:*", "<row>x</row></t><kid>y</kid>", false)]
    [InlineData("xsd:*", "<row>x</row><row>x</row></t><kid>y</kid>", true)]
    [InlineData("xsd:*", "<row>x</row></t><kid>y</kid><kid>y</kid>", false)]
    [InlineData("unknown:*", "", null)]
    [InlineData("child::*/*", "", null)]
    [InlineData("descendant::*", "", null)]
    public void Field(string step, string rows, bool? valid) =>
        Check(Axis, Table + rows + "</root>", valid, "child::*", step);

    /// <summary>Checks inherited suffix and length facets against Unicode code points.</summary>
    /// <param name="id">Assertion group.</param>
    /// <param name="value">Candidate text.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Inherited, "xyz", false)]
    [InlineData(Inherited, "axyz", true)]
    [InlineData(Inherited, "axyZ", false)]
    [InlineData(Inherited, "12345678901234567890123xyz", false)]
    [InlineData(Combined, "1234567890", true)]
    [InlineData(Combined, "0123456781", false)]
    [InlineData(Combined, "12345678900", false)]
    [InlineData(Combined, "123456789\U0001F600", true)]
    [InlineData(Combined, "1234567890\U0001F600", false)]
    public void Facets(string id, string value, bool valid) => Check(id, $"<root>{value}</root>", valid);

    /// <summary>Checks particle precedence before and after the date sequence begins.</summary>
    /// <param name="content">Child sequence.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<i>1</i><j/><i>2</i><d>2008-02-29</d>", true)]
    [InlineData("<i>1</i><j/><i>2.5</i>", false)]
    [InlineData("<i>1</i><j/><d>2008-02-30</d>", false)]
    [InlineData("<i>1</i><d>2008-02-29</d><i>text</i><d>bad</d>", false)]
    [InlineData("<i>1</i><d>2008-02-29</d><i>text</i>", true)]
    [InlineData("<d>bad</d><i>1</i>", true)]
    [InlineData("<d>2008-02-29</d>", false)]
    [InlineData("<i>1</i><j xmlns='urn:other'/>", false)]
    public void Interleave(string content, bool valid) => Check(Open, $"<doc>{content}</doc>", valid);

    /// <summary>Checks finite particle exhaustion and the shared assessment limit.</summary>
    [Fact]
    public void Limits()
    {
        Check(Open, "<doc><i>1</i><i>text</i><d>2008-02-29</d><d>bad</d></doc>", true, "unbounded", "1");
        foreach (var count in new[] { 16, 17 })
        {
            var extras = string.Concat(Enumerable.Repeat("<extra/>", count - 1));
            Check(Open, $"<doc><i>1</i>{extras}</doc>", true, overLimit: count > 16);
        }
    }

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
