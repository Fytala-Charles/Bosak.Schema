// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests repeated simple content keys and single-field string table references.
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
public sealed class StringReferenceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private const string People = "ElemDecl/idconstrdefs00204m";
    private const string Table = "MS-IdentityConstraint2006-07-15/idL059";
    private const string Other = "MS-IdentityConstraint2006-07-15/idL062";
    private const string PersonStart = "<e:root xmlns:e='ElemDecl/identityConstraintDefs'>";
    private const string TableStart = "<root xmlns='myNS.tempuri.org'>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Assesses unchanged W3C reference instances through both loading paths.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="index">Instance within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(People, 0, false)]
    [InlineData(People, 1, true)]
    [InlineData(Table, 0, true)]
    [InlineData(Other, 0, false)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks exact string keys and optional parent references in either direction.</summary>
    /// <param name="body">Local string records.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<person parent='b'>a</person><person>b</person>", true)]
    [InlineData("<person>b</person><person parent='b'>a</person>", true)]
    [InlineData("<person parent='a'>a</person>", true)]
    [InlineData("<person parent='b'>a</person><person parent='a'>b</person>", true)]
    [InlineData("<person parent=' a '> a </person>", true)]
    [InlineData("<person parent='a'> a </person>", false)]
    [InlineData("<person parent='a'>A</person>", false)]
    [InlineData("<person parent=''>a</person>", false)]
    [InlineData("<person parent=''/>", true)]
    [InlineData("<person>x</person><person>x</person>", false)]
    [InlineData("<person/><person/>", false)]
    [InlineData("<person>x</person><person> x </person>", true)]
    [InlineData("", false)]
    public void Parent(string body, bool valid) => Check(People, PersonStart + body + "</e:root>", valid);

    /// <summary>Checks wildcard fields select a single child and preserve its exact value.</summary>
    /// <param name="body">Table and key records.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<t col='ignored'><row>x</row></t><kid>x</kid>", true)]
    [InlineData("<t><row>x</row></t><t><row>x</row></t><kid>x</kid>", true)]
    [InlineData("<t><row> x </row></t><kid>x</kid>", false)]
    [InlineData("<t><row>x</row></t><kid>x</kid><kid>x</kid>", false)]
    [InlineData("<t><row>x</row><row>y</row></t><kid>x</kid><kid>y</kid>", false)]
    [InlineData("<t><row>x</row><row>x</row></t><kid>x</kid>", false)]
    [InlineData("<t><row/></t><kid/>", true)]
    [InlineData("<t/><kid>x</kid>", false)]
    public void Wildcard(string body, bool valid) => Check(Table, TableStart + body + "</root>", valid);

    /// <summary>Bounds assessed values while retaining the schema occurrence maximum.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="count">Value count including scalar keys.</param>
    [Theory]
    [InlineData(People, 16)]
    [InlineData(People, 17)]
    [InlineData(Table, 16)]
    [InlineData(Table, 17)]
    public void Capacity(string id, int count)
    {
        var xml = id == People
            ? PersonStart + string.Concat(Enumerable.Range(0, count).Select(i => $"<person>{i}</person>")) + "</e:root>"
            : TableStart + string.Concat(Enumerable.Repeat("<t><row>x</row></t>", count - 1)) + "<kid>x</kid></root>";
        Check(id, xml, true, overLimit: count > 16);
    }

    /// <summary>Rejects paths outside the closed record models.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData(People, "@parent", "@unknown")]
    [InlineData(People, "./person", "./other")]
    [InlineData(Table, "xpath=\"*\"", "xpath=\"*/*\"")]
    public void Refusal(string id, string before, string after) => Check(id, "", null, before, after);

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
