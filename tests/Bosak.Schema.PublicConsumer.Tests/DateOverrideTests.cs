// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks built-in date overrides in direct, chameleon and cyclic catalogs.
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

/// <summary>Checks original date overrides through both public catalog facades.</summary>
public sealed class DateOverrideTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private static Dictionary<string, string> Catalog(string group, out string root, out JsonElement cases)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == $"Override/{group}");
        root = trial.GetProperty("rootUri").GetString()!;
        cases = trial.GetProperty("cases");
        return trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
    }

    /// <summary>Checks original instances and rejects an invalid leap day.</summary>
    /// <param name="group">The original override group.</param>
    [Theory]
    [InlineData("over018")]
    [InlineData("over019")]
    [InlineData("over023")]
    public void OriginalPairs(string group)
    {
        var catalog = Catalog(group, out var root, out var cases);
        Assert.Equal(2, cases.GetArrayLength());
        foreach (var item in cases.EnumerateArray())
        {
            var xml = item.GetProperty("instance").GetString()!;
            var valid = item.GetProperty("expected").GetString() == "valid";
            Assess(root, catalog, xml, valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid);
            if (valid)
                Assess(root, catalog, xml.Replace("2001-01-01", "2001-02-29"), NativeSchemaOutcome.Invalid);
        }
    }

    /// <summary>Checks original sibling visibility and prefix resolution at the replacement.</summary>
    /// <param name="group">The original override group.</param>
    [Theory]
    [InlineData("over018")]
    [InlineData("over019")]
    public void SiblingAndBinding(string group)
    {
        var catalog = Catalog(group, out var root, out var cases);
        catalog[root] = catalog[root].Replace("type=\"xs:date\"",
            "xmlns:d='http://www.w3.org/2001/XMLSchema' type='d:date'");
        Assess(root, catalog, cases[1].GetProperty("instance").GetString()!, NativeSchemaOutcome.Valid);
        Assess(root, catalog, $"<para xmlns='http://example.com/{group}'>text</para>", NativeSchemaOutcome.Valid);
    }

    /// <summary>Refuses unrelated types, unmatched replacements and unreviewed graph shapes.</summary>
    /// <param name="group">Original schema group.</param>
    /// <param name="entry">Whether to edit the entry or its target.</param>
    /// <param name="from">Original fragment.</param>
    /// <param name="to">Replacement fragment.</param>
    [Theory]
    [InlineData("over018", true, "xs:date", "xs:dateTime")]
    [InlineData("over018", true, "doc", "missing")]
    [InlineData("over019", false, "xs:string", "xs:integer")]
    [InlineData("over023", false, "over023.xsd", "missing.xsd")]
    [InlineData("over023", false, "over023.xsd", "over023a.xsd")]
    [InlineData("over023", false, "over023.xsd\"/>", "over023.xsd\"><xs:element name='x'/></xs:override>")]
    public void UnsupportedShape(string group, bool entry, string from, string to)
    {
        var catalog = Catalog(group, out var root, out _);
        var key = entry ? root : catalog.Keys.Single(k => k != root);
        Assert.Contains(from, catalog[key]);
        catalog[key] = catalog[key].Replace(from, to);
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Outcome);
        Assert.Null(session);
        Assert.Null(nodes);
    }

    private static void Assess(string root, Dictionary<string, string> catalog, string xml, NativeSchemaOutcome expected)
    {
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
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
