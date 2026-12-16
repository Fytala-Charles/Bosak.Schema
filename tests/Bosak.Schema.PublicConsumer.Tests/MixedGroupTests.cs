// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks closed XML group overrides and recursive mixed-content assessment.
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

/// <summary>Checks model group choices and shared XML namespace imports.</summary>
public sealed class MixedGroupTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static (string Root, Dictionary<string, string> Catalog, JsonElement Cases) Inputs()
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "Override/over030");
        return (trial.GetProperty("rootUri").GetString()!,
            trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!, trial.GetProperty("cases"));
    }

    private const string Xml = "http://www.w3.org/XML/1998/namespace";
    private const string Document = "http://example.org/ns/document";

    /// <summary>Checks the unchanged input and independent content constraints.</summary>
    /// <param name="children">Authored content or null for the original.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData(null, NativeSchemaOutcome.Valid)]
    [InlineData("<title/><p/>", NativeSchemaOutcome.Valid)]
    [InlineData("<title/><p><phrase/><abbrev/><property/><superscript/><subscript/></p>", NativeSchemaOutcome.Valid)]
    [InlineData("<title/><p><blockquote><p><emphasis>nested</emphasis></p></blockquote></p>", NativeSchemaOutcome.Valid)]
    [InlineData("<title/><blockquote><title/><p/></blockquote><p/>", NativeSchemaOutcome.Valid)]
    [InlineData("<title/><xsdextra/><p/>", NativeSchemaOutcome.Valid)]
    [InlineData("<title/><xsdextra> </xsdextra><p/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<p/><title/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/><p><other/></p>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/><p xmlns='urn:wrong'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title><blockquote><p/></blockquote></title><p/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/><blockquote/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/>text<p/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title xml:id='t'/><p xml:id='t'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title xml:lang='en'/><p/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/><p xml:id='bad id'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<title/><p xml:base='dir/' role='lead'/>", NativeSchemaOutcome.Valid)]
    [InlineData("<title/><p xmlns:x='urn:foreign' x:role='lead'/>", NativeSchemaOutcome.Invalid)]
    public void OriginalAndControls(string? children, NativeSchemaOutcome expected)
    {
        var (root, catalog, cases) = Inputs();
        var input = children is null ? cases[0].GetProperty("instance").GetString()! :
            $"<doc xmlns='{Document}'>{children}</doc>";
        using var scalar = NativeSchemaSession.Create(root, catalog, Options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        var a = scalar.Assess(input, Context);
        var b = nodes.Assess(input, Context);
        using var value = a.Value;
        using var data = b.Value;
        Assert.Equal(expected, a.Outcome);
        Assert.Equal(expected, b.Outcome);
        Assert.Equal(expected == NativeSchemaOutcome.Valid, value is not null);
        Assert.Equal(expected == NativeSchemaOutcome.Valid, data is not null);
    }

    /// <summary>Checks mixed string values, original owners and XML group replacement by expanded name.</summary>
    [Fact]
    public void Nodes()
    {
        var (root, catalog, _) = Inputs();
        using var session = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        var instance = $"<doc xmlns='{Document}'><title xml:id='t'>Title</title>" +
            "<p xml:base='path/' role='  lead '>one<emphasis>two<phrase>!</phrase></emphasis>three</p></doc>";
        var result = session.Assess(instance, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
        using var data = result.Value!;
        Assert.Equal("onetwo!three", data.ReadElement([1]).StringValue);
        Assert.Equal("two!", data.ReadElement([1, 0]).StringValue);
        Assert.Equal("!", data.ReadElement([1, 0, 0]).StringValue);
        Assert.Equal("t", data.ReadAttribute([0], Xml, "id").StringValue);
        Assert.Equal("path/", data.ReadAttribute([1], Xml, "base").StringValue);
        Assert.Equal("  lead ", data.ReadAttribute([1], "", "role").StringValue);
        Assert.Contains("xml:base=", data.ExportXml());
        data.Dispose();
        Assert.Throws<ObjectDisposedException>(() => data.ExportXml());
    }

    /// <summary>Checks that replacing the supplied group changes which XML attributes are admitted.</summary>
    [Fact]
    public void Replacement()
    {
        var (root, catalog, _) = Inputs();
        catalog[root] = catalog[root].Replace("xml:base", "xml:lang");
        using var session = NativeSchemaSession.Create(root, catalog, Options).Value!;
        var ok = session.Assess($"<p xmlns='{Document}' xml:lang='en'/>", Context);
        using var value = ok.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, ok.Outcome);
        var bad = session.Assess($"<p xmlns='{Document}' xml:base='relative'/>", Context);
        Assert.Equal(NativeSchemaOutcome.Invalid, bad.Outcome);
        Assert.Null(bad.Value);
    }

    /// <summary>Checks actual value limits and recovery in the same session.</summary>
    /// <param name="count">Number of paragraphs in addition to the title.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData(15, NativeSchemaOutcome.Valid)]
    [InlineData(16, NativeSchemaOutcome.Unsupported)]
    public void Limits(int count, NativeSchemaOutcome expected)
    {
        var (root, catalog, cases) = Inputs();
        using var session = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        var body = string.Concat(Enumerable.Repeat("<p/>", count));
        var result = session.Assess($"<doc xmlns='{Document}'><title/>{body}</doc>", Context);
        using (result.Value) Assert.Equal(expected, result.Outcome);
        var retry = session.Assess(cases[0].GetProperty("instance").GetString()!, Context);
        using var data = retry.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, retry.Outcome);
    }

    /// <summary>Checks original source bindings, group termination and deterministic choice.</summary>
    /// <param name="file">Catalog document suffix.</param>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData("030.xsd", "over030a.xsd", "absent.xsd", NativeSchemaOutcome.Unsupported)]
    [InlineData("030.xsd", "over030b.xsd", "absent.xsd", NativeSchemaOutcome.Unsupported)]
    [InlineData("030a.xsd", "over030b.xsd", "other.xsd", NativeSchemaOutcome.Unsupported)]
    [InlineData("030.xsd", "common.attributes", "missing", NativeSchemaOutcome.Invalid)]
    [InlineData("030.xsd", "xml:base", "xml:missing", NativeSchemaOutcome.Invalid)]
    [InlineData("030a.xsd", "ref=\"ex:phrase\"", "ref=\"ex:subscript\"", NativeSchemaOutcome.Invalid)]
    [InlineData("030a.xsd", "ref=\"ex:domain.inlines\"", "ref=\"ex:all.inlines\"", NativeSchemaOutcome.Invalid)]
    [InlineData("030a.xsd", "ref=\"ex:all.blocks\"", "ref=\"ex:missing\"", NativeSchemaOutcome.Invalid)]
    [InlineData("030a.xsd", "ref=\"ex:emphasis\"", "ref=\"ex:missing\"", NativeSchemaOutcome.Invalid)]
    [InlineData("030b.xsd", "xs:ID", "xs:string", NativeSchemaOutcome.Unsupported)]
    public void Bindings(string file, string before, string after, NativeSchemaOutcome expected)
    {
        var (root, catalog, _) = Inputs();
        var uri = catalog.Keys.Single(key => key.EndsWith(file, StringComparison.Ordinal));
        Assert.Contains(before, catalog[uri]);
        catalog[uri] = catalog[uri].Replace(before, after);
        var a = NativeSchemaSession.Create(root, catalog, Options);
        using var scalar = a.Value;
        var b = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var data = b.Value;
        Assert.Equal(expected, a.Outcome);
        Assert.Equal(expected, b.Outcome);
    }
}
