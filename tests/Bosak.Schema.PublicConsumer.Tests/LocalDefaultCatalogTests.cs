// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks standalone catalog default attribute groups and type opt-out.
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

/// <summary>Checks local default groups on both public catalog routes.</summary>
public sealed class LocalDefaultCatalogTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "LocalDefault", "DELIVERY49-OPEN-REQUEST.json")));

    /// <summary>Checks the unchanged W3C instances with and without type opt-out.</summary>
    /// <param name="group">Original schema group.</param>
    /// <param name="index">Index of the original instance in the request.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("open201", 0, NativeSchemaOutcome.Valid)]
    [InlineData("open202", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("open202", 1, NativeSchemaOutcome.Valid)]
    public void OriginalInstances(string group, int index, NativeSchemaOutcome expected)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == $"Open/{group}/catalog");
        var root = trial.GetProperty("rootUri").GetString()!;
        var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        var xml = trial.GetProperty("cases")[index].GetProperty("instance").GetString()!;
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

    /// <summary>Prevents local defaults from leaking into other document scopes.</summary>
    /// <param name="group">Default group reference.</param>
    /// <param name="directive">Optional composition directive.</param>
    [Theory]
    [InlineData("f:da", "")]
    [InlineData("da", "include")]
    [InlineData("da", "redefine")]
    [InlineData("da", "override")]
    public void UnsupportedScope(string group, string directive)
    {
        const string root = "https://example.org/root.xsd";
        var schema = Trials[0].GetProperty("documents").EnumerateObject().Single().Value.GetString()!;
        var composition = directive.Length == 0 ? "" : $"<xs:{directive} schemaLocation='child.xsd'/>";
        var catalog = new Dictionary<string, string>
        {
            [root] = schema.Replace("defaultAttributes=\"da\"", $"xmlns:f='urn:foreign' defaultAttributes='{group}'")
                .Replace("<xs:element name=\"doc\"", composition + "<xs:element name=\"doc\""),
            ["https://example.org/child.xsd"] = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'/>"
        };
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Outcome);
        Assert.Null(session);
        Assert.Null(nodes);
    }
}
