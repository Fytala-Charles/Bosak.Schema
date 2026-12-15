// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks document-wide IDs and original wildcard attributes on recursive owners.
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

/// <summary>Checks recursive group overrides through both public catalog sessions.</summary>
public sealed class RecursiveIdTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static (string Root, Dictionary<string, string> Catalog, JsonElement Cases) Inputs()
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "Override/over008");
        return (trial.GetProperty("rootUri").GetString()!,
            trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!, trial.GetProperty("cases"));
    }

    /// <summary>Checks original and authored recursive documents.</summary>
    /// <param name="index">Index of the original document.</param>
    /// <param name="expected">Expected assessment.</param>
    /// <param name="before">Optional text to replace.</param>
    /// <param name="after">New instance fragment.</param>
    [Theory]
    [InlineData(0, NativeSchemaOutcome.Invalid)]
    [InlineData(1, NativeSchemaOutcome.Valid)]
    [InlineData(0, NativeSchemaOutcome.Invalid, "xml:space=\"preserve\"", "")]
    [InlineData(1, NativeSchemaOutcome.Valid, "xml:space=\"preserve\"", "")]
    [InlineData(1, NativeSchemaOutcome.Valid, "xml:space=\"preserve\"", "xml:space=\"default\"")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "id=\"c\"", "id=\" a \"")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "id=\"b\"", "")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "id=\"a\"", "")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "nr=\"1.2\"", "")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "nr=\"1.2\"", "nr=\"bad\"")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "xml:space=\"preserve\"", "extra=\"x\"")]
    [InlineData(1, NativeSchemaOutcome.Valid, "xml:space=\"preserve\"", "xmlns:f=\"urn:f\" f:id=\"a\"")]
    [InlineData(1, NativeSchemaOutcome.Unsupported, "xml:space=\"preserve\"", "xml:lang=\"en\"")]
    [InlineData(1, NativeSchemaOutcome.Invalid, "<head>Intro</head>", "")]
    public void Original(int index, NativeSchemaOutcome expected, string? before = null, string? after = null)
    {
        var (root, catalog, cases) = Inputs();
        var xml = cases[index].GetProperty("instance").GetString()!;
        if (before is not null) xml = xml.Replace(before, after);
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

    /// <summary>Checks recursion depth, recovery and original node reads after a refusal.</summary>
    [Fact]
    public void Owners()
    {
        var (root, catalog, _) = Inputs();
        using var nodes = NativeSchemaNodeDataSession.Create(root, catalog, Options).Value!;
        const string input = "<section id='a' nr='1'><head>A</head><section id='b' nr='2'><head>B</head>" +
            "<section id='c' nr='3' xml:space='preserve'><head>C</head></section></section></section>";
        var tooDeep = nodes.Assess(input.Replace("<head>C</head>", "<head>C</head><section id='d' nr='4'><head>D</head></section>"), Context);
        Assert.Equal(NativeSchemaOutcome.Unsupported, tooDeep.Outcome);
        Assert.Null(tooDeep.Value);
        using var data = nodes.Assess(input, Context).Value!;
        Assert.Equal("ABC", data.ReadElement([]).StringValue);
        Assert.Equal("BC", data.ReadElement([1]).StringValue);
        Assert.Equal("C", data.ReadElement([1, 1]).StringValue);
        Assert.Equal("preserve", data.ReadAttribute([1, 1], "http://www.w3.org/XML/1998/namespace", "space").StringValue);
        Assert.Equal("c", data.ReadAttribute([1, 1], "", "id").StringValue);
        Assert.Contains("xml:space=", data.ExportXml());
        data.Dispose();
        Assert.Throws<ObjectDisposedException>(() => data.ExportXml());
    }

    /// <summary>Refuses broader wildcard groups and missing targets.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">New fragment.</param>
    [Theory]
    [InlineData("##other", "##any")]
    [InlineData("lax", "skip")]
    [InlineData("xs:ID", "xs:string")]
    [InlineData("over008a.xsd", "missing.xsd")]
    [InlineData("ref=\"g\"", "ref=\"absent\"")]
    public void Refusal(string before, string after)
    {
        var (root, catalog, _) = Inputs();
        catalog[root] = catalog[root].Replace(before, after);
        var result = NativeSchemaSession.Create(root, catalog, Options);
        using var session = result.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, result.Outcome);
        Assert.Null(session);
    }
}
