// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests ordered attribute keys and decimal references on repeated choice branches.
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
public sealed class ScopedReferenceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));


    private const string Tuple = "MS-IdentityConstraint2006-07-15/idH018";
    private const string Scoped = "Id/id044";
    private const string Start = "<doc xmlns='http://id044.ly/'>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks each frozen original through both session types and both input routes.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="index">Instance within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Tuple, 0, true)]
    [InlineData(Scoped, 0, false)]
    [InlineData(Scoped, 1, true)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks that both string fields participate in the key.</summary>
    /// <param name="rows">Row markup.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<t row='a' col='bc'/><t row='ab' col='c'/>", true)]
    [InlineData("<t row='' col=''/><t row=' ' col=''/>", true)]
    [InlineData("<t row='1' col='2'/><t col='2' row='1'/>", false)]
    [InlineData("<t row='1'/>", false)]
    [InlineData("<t col='1'/>", false)]
    [InlineData("<t row='a' col='b'>text</t>", false)]
    [InlineData("", false)]
    public void AttributePair(string rows, bool valid) => Check(Tuple, $"<root>{rows}</root>", valid);

    /// <summary>Checks exact values and scope per occurrence.</summary>
    /// <param name="owners">Choice content.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<chap><section nr='1' ref='2.00'/><section nr='2'>text</section></chap>", true)]
    [InlineData("<appx><section nr='-0' ref='0.00'/></appx>", true)]
    [InlineData("<chap><section nr='1'/></chap><chap><section nr='1'/></chap>", true)]
    [InlineData("<chap><section nr='1'/></chap><chap><section nr='2' ref='1'/></chap>", false)]
    [InlineData("<chap><section nr='1'/></chap><appx><section nr='2' ref='1'/></appx>", false)]
    [InlineData("<appx><section nr='1'/><section nr='1.0'/></appx>", false)]
    [InlineData("<appx><section nr='1' ref='3'/></appx>", false)]
    [InlineData("<appx><section ref='1'/></appx>", false)]
    [InlineData("<appx><section nr='abc'/></appx>", false)]
    [InlineData("<chap/>", false)]
    [InlineData("", false)]
    public void Scope(string owners, bool valid) => Check(Scoped, Start + owners + "</doc>", valid);

    /// <summary>Applies the shared limit across different choice owners.</summary>
    /// <param name="count">Total number of rows.</param>
    [Theory]
    [InlineData(16)]
    [InlineData(17)]
    public void Capacity(int count)
    {
        var rows = string.Concat(Enumerable.Range(1, count).Select(i => $"<t row='{i}' col='a'/>"));
        Check(Tuple, $"<root>{rows}</root>", true, overLimit: count > 16);
        var sections = string.Concat(Enumerable.Range(1, count - 1).Select(i => $"<section nr='{i}'/>"));
        Check(Scoped, Start + $"<chap>{sections}</chap><appx><section nr='1'/></appx></doc>", true, overLimit: count > 16);
    }

    /// <summary>Refuses fields outside the closed declarations.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData(Tuple, "@row", "@missing")]
    [InlineData(Tuple, "@row", "@col")]
    [InlineData(Scoped, "@ref", "@other")]
    [InlineData(Scoped, "s:section", "section")]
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
