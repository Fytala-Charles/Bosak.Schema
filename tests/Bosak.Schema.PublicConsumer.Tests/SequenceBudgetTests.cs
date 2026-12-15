// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks actual capacity limits for unbounded nested and temporal union sequences.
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
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks original unbounded sequences through both facades and compilation routes.</summary>
public sealed class SequenceBudgetTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private const string Books = "Open/open035";
    private const string Times = "explicitTimezone/d4_3_16v04";

    /// <summary>Checks original valid and invalid instances without rewriting their schemas.</summary>
    /// <param name="id">Original group identifier.</param>
    /// <param name="index">Instance within the group.</param>
    /// <param name="expected">Expected validity.</param>
    [Theory]
    [InlineData(Books, 0, NativeSchemaOutcome.Invalid)]
    [InlineData(Books, 1, NativeSchemaOutcome.Valid)]
    [InlineData(Times, 0, NativeSchemaOutcome.Valid)]
    [InlineData("explicitTimezone/d4_3_16ii04", 0, NativeSchemaOutcome.Invalid)]
    public void OriginalInstances(string id, int index, NativeSchemaOutcome expected) =>
        Check(id, index, expected, null);

    /// <summary>Checks record capacity, required attributes and the minimum count.</summary>
    /// <param name="count">Number of five-leaf records.</param>
    /// <param name="omitId">Whether the last record lacks its required ID.</param>
    /// <param name="expected">Expected result.</param>
    [Theory]
    [InlineData(0, false, NativeSchemaOutcome.Invalid)]
    [InlineData(3, false, NativeSchemaOutcome.Valid)]
    [InlineData(3, true, NativeSchemaOutcome.Invalid)]
    [InlineData(4, false, NativeSchemaOutcome.Unsupported)]
    public void RecordCapacity(int count, bool omitId, NativeSchemaOutcome expected) =>
        Check(Books, 1, expected, root =>
        {
            var book = root.Elements().Single();
            root.RemoveNodes();
            for (var i = 0; i < count; i++)
            {
                var copy = new XElement(book);
                copy.SetAttributeValue("id", omitId && i == count - 1 ? null : $"b{i}");
                root.Add(copy);
            }
        });

    /// <summary>Checks the shared value budget independently of the schema maximum.</summary>
    /// <param name="count">Total number of scalar children.</param>
    /// <param name="reverse">Whether to put the last particle first.</param>
    /// <param name="expected">Expected result.</param>
    [Theory]
    [InlineData(0, false, NativeSchemaOutcome.Valid)]
    [InlineData(16, false, NativeSchemaOutcome.Valid)]
    [InlineData(16, true, NativeSchemaOutcome.Invalid)]
    [InlineData(17, false, NativeSchemaOutcome.Unsupported)]
    public void SharedCapacity(int count, bool reverse, NativeSchemaOutcome expected) =>
        Check(Times, 0, expected, root =>
        {
            root.RemoveNodes();
            for (var i = 0; i < count; i++)
                root.Add(new XElement((i < 8) ^ reverse ? "eldTimeUnionA" : "eldTimeUnionC", "2000-01-01T00:00:00Z"));
        });

    private static void Check(string id, int index, NativeSchemaOutcome expected, Action<XElement>? edit)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == id);
        var root = trial.GetProperty("rootUri").GetString()!;
        var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        var xml = trial.GetProperty("cases")[index].GetProperty("instance").GetString()!;
        if (edit is not null)
        {
            var instance = XElement.Parse(xml);
            edit(instance);
            xml = instance.ToString(SaveOptions.DisableFormatting);
        }
        Assess(root, catalog, xml, expected, true);
        Assess(root, catalog, xml, expected, false);
    }

    private static void Assess(string root, Dictionary<string, string> catalog, string xml,
        NativeSchemaOutcome expected, bool direct)
    {
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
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
