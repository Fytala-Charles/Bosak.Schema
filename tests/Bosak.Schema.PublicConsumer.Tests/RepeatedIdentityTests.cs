// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks repeated row identity tables, typed equality and local reference scope.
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

/// <summary>Checks repeated row constraints on original and authored inputs.</summary>
public sealed class RepeatedIdentityTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static (string Root, Dictionary<string, string> Catalog, JsonElement Cases) Inputs(string id)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString()!.EndsWith("/" + id, StringComparison.Ordinal));
        return (trial.GetProperty("rootUri").GetString()!,
            trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!, trial.GetProperty("cases"));
    }

    /// <summary>Checks the unchanged upstream documents and authored variants on both facades.</summary>
    /// <param name="id">Original test group.</param>
    /// <param name="content">Optional authored child content.</param>
    /// <param name="expected">Expected validity.</param>
    [Theory]
    [InlineData("addB050", null, NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", null, NativeSchemaOutcome.Valid)]
    [InlineData("addB050", "<A/><B><part key-number='1'/></B>", NativeSchemaOutcome.Valid)]
    [InlineData("addB050", "<A><part ref-number='1'/></A><B><part key-number='1'/></B>", NativeSchemaOutcome.Invalid)]
    [InlineData("addB050", "<A><part/></A><B><part key-number='1'/></B>", NativeSchemaOutcome.Valid)]
    [InlineData("addB050", "<A/><B><part/></B>", NativeSchemaOutcome.Invalid)]
    [InlineData("addB050", "<A/><B><part key-number='1'/></B><B><part key-number='+01'/></B>", NativeSchemaOutcome.Invalid)]
    [InlineData("addB050", "<A/><B><part key-number='1.0'/></B>", NativeSchemaOutcome.Invalid)]
    [InlineData("addB050", "<B><part key-number='1'/></B><A/>", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", "<t2><Id>x</Id></t2><t1><Id>x</Id></t1>", NativeSchemaOutcome.Valid)]
    [InlineData("idZ007", "<t1/><t2/><t1/>", NativeSchemaOutcome.Valid)]
    [InlineData("idZ007", "<t1/><t2><Id/></t2>", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", "<t1><Id/></t1><t2><Id/></t2>", NativeSchemaOutcome.Valid)]
    [InlineData("idZ007", "<t1><Id>x</Id></t1><t1><Id>x</Id></t1>", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", "<t1><Id>x</Id></t1><t2><Id> x</Id></t2>", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", "<t1><Id>123456</Id></t1>", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", "", NativeSchemaOutcome.Invalid)]
    public void Rows(string id, string? content, NativeSchemaOutcome expected)
    {
        var (root, catalog, cases) = Inputs(id);
        var xml = content is null ? cases[0].GetProperty("instance").GetString()! :
            id == "addB050" ? $"<root xmlns='foo'>{content}</root>" : $"<NewDataSet>{content}</NewDataSet>";
        foreach (var direct in new[] { true, false })
        {
            using var scalar = (direct ? NativeSchemaSession.Create(catalog[root], Options) :
                NativeSchemaSession.Create(root, catalog, Options)).Value!;
            using var nodes = (direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) :
                NativeSchemaNodeDataSession.Create(root, catalog, Options)).Value!;
            var a = scalar.Assess(xml, Context);
            var b = nodes.Assess(xml, Context);
            using var value = a.Value;
            using var data = b.Value;
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
            Assert.Equal(expected == NativeSchemaOutcome.Valid, value is not null);
            Assert.Equal(expected == NativeSchemaOutcome.Valid, data is not null);
        }
    }

    /// <summary>Checks assessment limits, later recovery and the original element path.</summary>
    /// <param name="id">Original test group.</param>
    /// <param name="count">Number of repeated items.</param>
    /// <param name="expected">Expected outcome for the first assessment.</param>
    [Theory]
    [InlineData("idZ007", 16, NativeSchemaOutcome.Valid)]
    [InlineData("idZ007", 17, NativeSchemaOutcome.Unsupported)]
    [InlineData("addB050", 15, NativeSchemaOutcome.Valid)]
    [InlineData("addB050", 16, NativeSchemaOutcome.Unsupported)]
    public void Limits(string id, int count, NativeSchemaOutcome expected)
    {
        var (root, catalog, _) = Inputs(id);
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        var choice = id == "idZ007";
        var repeated = string.Concat(Enumerable.Repeat(choice ? "<t1/>" : "<part/>", count));
        var input = choice ? $"<NewDataSet>{repeated}</NewDataSet>" :
            $"<root xmlns='foo'><A>{repeated}</A><B><part key-number='5'/></B></root>";
        var result = nodes.Assess(input, Context);
        using (result.Value) Assert.Equal(expected, result.Outcome);
        if (choice)
        {
            using var valid = nodes.Assess("<NewDataSet><t2><Id> abc </Id></t2><t1><Id> abc </Id></t1></NewDataSet>", Context).Value!;
            Assert.Equal(" abc ", valid.ReadElement([1, 0]).StringValue);
        }
        else
        {
            using var valid = nodes.Assess("<root xmlns='foo'><A/><B><part key-number='+05'>text</part></B></root>", Context).Value!;
            Assert.Equal("text", valid.ReadElement([1, 0]).StringValue);
            Assert.Single(valid.ReadAttributeItems([1, 0], "", "key-number"));
            Assert.Contains("+05", valid.ExportXml());
        }
    }

    /// <summary>Checks unbound references, invalid IDs and unsupported selectors.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="before">Original schema fragment.</param>
    /// <param name="after">Replacement schema fragment.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("idZ007", "id=\"NewDataSet\"", "id=\"bad id\"", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", "refer=\"Constraint1\"", "refer=\"unknown\"", NativeSchemaOutcome.Invalid)]
    [InlineData("idZ007", ".//t1", ".//t2", NativeSchemaOutcome.Unsupported)]
    [InlineData("addB050", "r:B/r:part", "r:A/r:part", NativeSchemaOutcome.Unsupported)]
    [InlineData("addB050", "refer=\"r:pNumKey\"", "refer=\"r:missing\"", NativeSchemaOutcome.Invalid)]
    [InlineData("addB050", "r:B/r:part", "m:B/r:part", NativeSchemaOutcome.Invalid)]
    public void Bindings(string id, string before, string after, NativeSchemaOutcome expected)
    {
        var (root, catalog, _) = Inputs(id);
        catalog[root] = catalog[root].Replace(before, after);
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }
}
