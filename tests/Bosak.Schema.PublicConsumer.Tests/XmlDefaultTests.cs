// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks XML language attributes across direct redefine and override catalogs.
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

/// <summary>Checks document-local XML defaults across both assessment APIs.</summary>
public sealed class XmlDefaultTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private const string Xml = "http://www.w3.org/XML/1998/namespace";
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static (string Root, Dictionary<string, string> Catalog, JsonElement Cases) Inputs(string id)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "Open/" + id);
        return (trial.GetProperty("rootUri").GetString()!,
            trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!, trial.GetProperty("cases"));
    }

    /// <summary>Checks both original upstream documents and scoped variants.</summary>
    /// <param name="id">Original group name.</param>
    /// <param name="xml">Optional authored instance.</param>
    /// <param name="expected">Expected outcome for the authored instance.</param>
    [Theory]
    [InlineData("open044")]
    [InlineData("open045")]
    [InlineData("open044", "<doc><a/><b/></doc>", NativeSchemaOutcome.Valid)]
    [InlineData("open045", "<doc><a/><b xml:lang='de'/></doc>", NativeSchemaOutcome.Invalid)]
    [InlineData("open045", "<doc xml:lang='de'><a/><b/></doc>", NativeSchemaOutcome.Valid)]
    [InlineData("open044", "<doc><a/><b lang='jp'/></doc>", NativeSchemaOutcome.Invalid)]
    [InlineData("open044", "<doc><a/><b xml:lang='de'> </b></doc>", NativeSchemaOutcome.Invalid)]
    [InlineData("open044", "<doc><a/><b xml:space='preserve'/></doc>", NativeSchemaOutcome.Unsupported)]
    [InlineData("open044", "<doc><a/><b xmlns:f='urn:f' f:lang='jp'/></doc>", NativeSchemaOutcome.Invalid)]
    [InlineData("open044", "<doc xml:lang='de'><b/><a/></doc>", NativeSchemaOutcome.Invalid)]
    public void Scope(string id, string? xml = null, NativeSchemaOutcome expected = NativeSchemaOutcome.Valid)
    {
        var (root, catalog, cases) = Inputs(id);
        using var scalar = NativeSchemaSession.Create(root, catalog, Options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        void Check(string input, NativeSchemaOutcome outcome)
        {
            var a = scalar.Assess(input, Context);
            using var value = a.Value;
            var b = nodes.Assess(input, Context);
            using var data = b.Value;
            Assert.Equal(outcome, a.Outcome);
            Assert.Equal(outcome, b.Outcome);
            Assert.Equal(outcome == NativeSchemaOutcome.Valid, value is not null);
            Assert.Equal(outcome == NativeSchemaOutcome.Valid, data is not null);
        }
        if (xml is not null) Check(xml, expected);
        else foreach (var item in cases.EnumerateArray())
            Check(item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid"
                ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid);
    }

    /// <summary>Preserves both physical owners, mixed text, empty values and session reuse.</summary>
    [Fact]
    public void OriginalNodes()
    {
        var (root, catalog, _) = Inputs("open044");
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        const string input = "<doc xml:lang='de'>one<a/>two<b xml:lang=' jp '/>three</doc>";
        using var data = nodes.Assess(input, Context).Value!;
        Assert.Equal("de", data.ReadAttribute([], Xml, "lang").StringValue);
        Assert.Equal(" jp ", data.ReadAttribute([1], Xml, "lang").StringValue);
        Assert.Equal("onetwothree", data.ReadElement([]).StringValue);
        Assert.Empty(data.ReadElementItems([0]));
        Assert.Equal("", data.ReadElement([1]).StringValue);
        Assert.Contains("xml:lang=", data.ExportXml());
        data.Dispose();
        Assert.Throws<ObjectDisposedException>(() => data.ExportXml());
        using var bare = nodes.Assess("<doc><a/><b/></doc>", Context).Value!;
        Assert.Empty(bare.ReadElementItems([1]));
    }

    /// <summary>Checks default binding and refusal of broader wildcard scopes.</summary>
    /// <param name="before">Original text.</param>
    /// <param name="after">Replacement text.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("defaultAttributes=\"dag\"", "defaultAttributes=\"missing\"", NativeSchemaOutcome.Invalid)]
    [InlineData("##other", "##local", NativeSchemaOutcome.Unsupported)]
    [InlineData("processContents=\"lax\"", "processContents=\"skip\"", NativeSchemaOutcome.Unsupported)]
    [InlineData("type=\"alpha\"", "type=\"xs:string\"", NativeSchemaOutcome.Unsupported)]
    [InlineData(Xml, "##any", NativeSchemaOutcome.Unsupported)]
    public void Composition(string before, string after, NativeSchemaOutcome expected)
    {
        var (root, catalog, _) = Inputs("open044");
        foreach (var key in catalog.Keys) catalog[key] = catalog[key].Replace(before, after);
        var a = NativeSchemaSession.Create(root, catalog, Options);
        using var scalar = a.Value;
        var b = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = b.Value;
        Assert.Equal(expected, a.Outcome);
        Assert.Equal(expected, b.Outcome);
    }
}
