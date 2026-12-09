// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies declaration replacement and preservation in a NOTATION override.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 08-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================|
// ===========================================================================================================================================================
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies the materialized declarations of a direct NOTATION override.</summary>
public sealed class NativeNotationOverrideProofTests
{
    /// <summary>Checks replacement identifiers and ensures an unmatched notation is ignored.</summary>
    /// <param name="unmatched">Whether to rename the replacement for bar so it matches no target.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReplacesOnlyMatchingDeclarations(bool unmatched)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideNotationChoice", "cases.json");
        using var payload = JsonDocument.Parse(File.ReadAllText(path));
        var request = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
        var rootUri = request.GetProperty("rootUri").GetString()!;
        var catalog = request.GetProperty("documents").EnumerateObject()
            .ToDictionary(item => item.Name, item => item.Value.GetString()!, StringComparer.Ordinal);
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        if (unmatched)
        {
            var entry = XElement.Parse(catalog[rootUri]);
            var replacement = entry.Element(xs + "override")!.Elements(xs + "notation")
                .Single(item => (string?)item.Attribute("name") == "bar");
            replacement.SetAttributeValue("name", "unmatched");
            catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
        }

        var assembled = NativeDecimalSchema.AssembleCatalog(rootUri, catalog, default);
        Assert.True(assembled.Outcome == NativeOutcome.Valid, assembled.Diagnostic);
        var schema = XElement.Parse(assembled.Value!.Text);
        var notations = schema.Elements(xs + "notation")
            .ToDictionary(item => (string)item.Attribute("name")!, item => (string)item.Attribute("public")!);
        Assert.Equal(3, notations.Count);
        Assert.Equal("pubfoo2", notations["foo"]);
        Assert.Equal(unmatched ? "pubbar" : "pubbar2", notations["bar"]);
        Assert.Equal("pubbez", notations["bez"]);
        Assert.Equal("structuredDate", (string?)Assert.Single(schema.Elements(xs + "complexType")).Attribute("name"));
        Assert.Single(Assert.Single(schema.Elements(xs + "element")).Descendants(xs + "choice"));
        var values = Assert.Single(schema.Elements(xs + "simpleType")).Descendants(xs + "enumeration");
        Assert.Equal(new[] { "foo", "bar", "bez" }, values.Select(item => (string?)item.Attribute("value")));
    }
}
