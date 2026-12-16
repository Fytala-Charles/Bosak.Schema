// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks isolated scalar key scope and typed month comparisons on both public sessions.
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

/// <summary>Checks bounded scalar key and duration reference behavior.</summary>
public sealed class ScalarReferenceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private static void Check(string id, int index, NativeSchemaOutcome expected, string? xml = null)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == id);
        var root = trial.GetProperty("rootUri").GetString()!;
        var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        xml ??= trial.GetProperty("cases")[index].GetProperty("instance").GetString()!;
        foreach (var direct in new[] { true, false }) Assess(root, catalog, xml, expected, direct);
    }

    /// <summary>Checks the unchanged upstream instances.</summary>
    /// <param name="id">Original group name.</param>
    /// <param name="index">Index of the instance in the request.</param>
    /// <param name="expected">Expected validity.</param>
    [Theory]
    [InlineData("ElemDecl/name00505m1", 0, NativeSchemaOutcome.Valid)]
    [InlineData("Zone/zone302", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("Zone/zone302", 1, NativeSchemaOutcome.Valid)]
    public void Original(string id, int index, NativeSchemaOutcome expected) => Check(id, index, expected);

    /// <summary>Checks self-key scope on each possible document root.</summary>
    /// <param name="name">Name of the selected root.</param>
    /// <param name="expected">Expected validity.</param>
    [Theory]
    [InlineData("root", NativeSchemaOutcome.Valid)]
    [InlineData("Global1", NativeSchemaOutcome.Invalid)]
    [InlineData("Global2", NativeSchemaOutcome.Invalid)]
    public void RootScope(string name, NativeSchemaOutcome expected) =>
        Check("ElemDecl/name00505m1", 0, expected, $"<{name} xmlns='ElemDecl/name'>same</{name}>");

    /// <summary>Checks equality by total months, order and the actual value budget.</summary>
    /// <param name="key">Target duration.</param>
    /// <param name="reference">Duration to look up.</param>
    /// <param name="count">Number of references.</param>
    /// <param name="expected">Expected result.</param>
    [Theory]
    [InlineData("-P1Y2M", "-P14M", 2, NativeSchemaOutcome.Valid)]
    [InlineData("P0Y", "-P0M", 1, NativeSchemaOutcome.Valid)]
    [InlineData("P1Y", "P12M", 15, NativeSchemaOutcome.Valid)]
    [InlineData("P1Y", "P12M", 16, NativeSchemaOutcome.Unsupported)]
    [InlineData("P1Y", "P1Y", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("P1Y", "P13M", 1, NativeSchemaOutcome.Invalid)]
    [InlineData("P1Y", "P1D", 1, NativeSchemaOutcome.Invalid)]
    public void Duration(string key, string reference, int count, NativeSchemaOutcome expected)
    {
        var items = string.Concat(Enumerable.Repeat($"<equiv>{reference}</equiv>", count));
        Check("Zone/zone302", 0, expected, $"<doc><target>{key}</target>{items}</doc>");
    }

    /// <summary>Rejects unresolved key names and duplicate component names.</summary>
    /// <param name="from">Original fragment.</param>
    /// <param name="to">Replacement fragment.</param>
    [Theory]
    [InlineData("refer=\"key\"", "refer=\"missing\"")]
    [InlineData("UNIQ2", "UNIQ1")]
    [InlineData("refer=\"key\"", "refer=\"UNIQ2\"")]
    public void InvalidBinding(string from, string to)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "ElemDecl/name00505m1");
        var root = trial.GetProperty("rootUri").GetString()!;
        var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        catalog[root] = catalog[root].Replace(from, to);
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Outcome);
    }

    private static void Assess(string root, Dictionary<string, string> catalog, string xml,
        NativeSchemaOutcome expected, bool direct, int offset = 0)
    {
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, offset);
        var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        var result = session!.Assess(xml, context);
        using var value = result.Value;
        var data = nodes!.Assess(xml, context);
        using var nodeValue = data.Value;
        Assert.Equal(expected, result.Outcome);
        Assert.Equal(expected, data.Outcome);
    }
}
