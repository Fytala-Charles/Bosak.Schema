// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks imported scalar fields and replacement ordering through both catalog sessions.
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

/// <summary>Checks imported fields on a direct type replacement.</summary>
public sealed class ImportedOverrideTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static (string Root, Dictionary<string, string> Catalog, JsonElement Cases) Inputs()
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "Override/over029");
        return (trial.GetProperty("rootUri").GetString()!,
            trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!, trial.GetProperty("cases"));
    }

    private const string Foreign = "http://datypic.com/spc";

    /// <summary>Checks the original inputs and independent field constraints.</summary>
    /// <param name="index">Index of the original instance.</param>
    /// <param name="expected">Expected assessment.</param>
    /// <param name="before">Optional text to replace.</param>
    /// <param name="after">New instance fragment.</param>
    [Theory]
    [InlineData(0, NativeSchemaOutcome.Invalid)]
    [InlineData(1, NativeSchemaOutcome.Valid)]
    [InlineData(1, NativeSchemaOutcome.Valid, "100", "0")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "100", "-1")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "100", "1.5")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "spc:points", "points")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "spc:giftWrap", "giftWrap")]
    [InlineData(1, NativeSchemaOutcome.Valid, "spc:points=\"100\"", "")]
    [InlineData(1, NativeSchemaOutcome.Valid, "<spc:giftWrap>ADULT BDAY</spc:giftWrap>", "")]
    [InlineData(1, NativeSchemaOutcome.Valid, "<size>10</size>", "")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "<number>557</number>", "")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "</product>", "<spc:giftWrap/></product>")]
    [InlineData(1, NativeSchemaOutcome.Valid, "spc:", "alias:")]
    public void Fields(int index, NativeSchemaOutcome expected, string? before = null, string? after = null)
    {
        var (root, catalog, cases) = Inputs();
        var xml = cases[index].GetProperty("instance").GetString()!;
        if (before is not null) xml = xml.Replace(before, after);
        if (before == "spc:") xml = xml.Replace("xmlns:spc=", "xmlns:alias=");
        using var scalar = NativeSchemaSession.Create(root, catalog, Options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        var a = scalar.Assess(xml, Context);
        var b = nodes.Assess(xml, Context);
        using var value = a.Value;
        using var data = b.Value;
        Assert.Equal(expected, a.Outcome);
        Assert.Equal(expected, b.Outcome);
        Assert.Equal(expected == NativeSchemaOutcome.Valid, value is not null);
        Assert.Equal(expected == NativeSchemaOutcome.Valid, data is not null);
    }

    /// <summary>Checks that original attribute owners, names and typed values survive prefix changes.</summary>
    [Fact]
    public void NodeIdentity()
    {
        var (root, catalog, cases) = Inputs();
        catalog[root] = catalog[root].Replace("xmlns:spc=", "xmlns:library=").Replace("spc:", "library:");
        var input = cases[1].GetProperty("instance").GetString()!.Replace("100", "+00100");
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        using var data = nodes.Assess(input, Context).Value!;
        Assert.Equal(100, (int)data.ReadAttribute([0], Foreign, "points").IntegerValue);
        Assert.Equal("ADULT BDAY", data.ReadElement([0, 3]).StringValue);
        Assert.Contains("+00100", data.ExportXml());
        data.Dispose();
        Assert.Throws<ObjectDisposedException>(() => data.ExportXml());
        using var global = nodes.Assess($"<giftWrap xmlns='{Foreign}'>single</giftWrap>", Context).Value!;
        Assert.Equal("single", global.ReadElement([]).StringValue);
    }

    /// <summary>Checks resolution against only the supplied catalog and original bindings.</summary>
    /// <param name="before">Schema fragment to change.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("over029a.xsd", "missing.xsd", NativeSchemaOutcome.Unsupported)]
    [InlineData("over029b.xsd", "missing.xsd", NativeSchemaOutcome.Unsupported)]
    [InlineData("spc:points", "spc:unknown", NativeSchemaOutcome.Invalid)]
    [InlineData("spc:giftWrap", "spc:unknown", NativeSchemaOutcome.Invalid)]
    [InlineData("spc:giftWrap", "giftWrap", NativeSchemaOutcome.Invalid)]
    [InlineData("xs:nonNegativeInteger", "xs:integer", NativeSchemaOutcome.Unsupported)]
    [InlineData("name=\"ProductType\"", "name=\"OtherType\"", NativeSchemaOutcome.Invalid)]
    public void Bindings(string before, string after, NativeSchemaOutcome expected)
    {
        var (root, catalog, _) = Inputs();
        var source = before == "xs:nonNegativeInteger"
            ? catalog.Keys.Single(key => key.EndsWith("029a.xsd", StringComparison.Ordinal)) : root;
        catalog[source] = catalog[source].Replace(before, after);
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var value = scalar.Value;
        var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var data = nodes.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, nodes.Outcome);
    }
}
