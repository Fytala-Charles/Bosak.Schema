// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 December 2026
// PURPOSE              : Checks a singleton all group restricted to a choice in a closed catalog.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks a singleton all group restricted to a choice in a closed catalog.</summary>
public sealed class SingletonGroupRedefinitionTests
{
    private const string Entry = "https://example.test/entry.xsd";
    private const string Original = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:group name="content"><xs:all><xs:element name="part"/></xs:all></xs:group>
        </xs:schema>
        """;
    private const string Replacement = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:redefine schemaLocation="base.xsd">
            <xs:group name="content"><xs:choice><xs:element name="part"/></xs:choice></xs:group>
          </xs:redefine>
          <xs:element name="record" type="Record"/>
          <xs:complexType name="Record"><xs:sequence><xs:group ref="content"/></xs:sequence></xs:complexType>
        </xs:schema>
        """;

    private static Dictionary<string, string> Catalog(string entry, string original) =>
        new() { [Entry] = entry, ["https://example.test/base.xsd"] = original };

    /// <summary>Preserves the required element, its namespace and its implicit type.</summary>
    [Fact]
    public void RequiredSingleton()
    {
        var catalog = Catalog(Replacement, Original);
        var assembled = NativeDecimalSchema.AssembleCatalog(Entry, catalog, default);
        Assert.True(assembled.Outcome == NativeOutcome.Valid, assembled.Diagnostic);
        var schema = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(schema.Text, new(256, 256), default, 1024,
            schema.SimpleTypeNamespaces, schema.ChameleonOrigins);
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        Assert.True(plan.Children.Single().Type.IsAnyType);
        foreach (var child in new[] { "<part/>", "<part>hello</part>" })
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<record>{child}</record>").Outcome);
        foreach (var child in new[] { "", "<part/><part/>", "<other/>", "<part xmlns='urn:other'/>" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<record>{child}</record>").Outcome);
        Assert.Equal(Replacement, catalog[Entry]);
    }

    /// <summary>Rejects changed names and refuses non-equivalent group shapes.</summary>
    [Fact]
    public void RestrictionGuards()
    {
        var renamed = Catalog(Replacement.Replace("part", "other"), Original);
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.AssembleCatalog(Entry, renamed, default).Outcome);
        foreach (var catalog in new[]
        {
            Catalog(Replacement.Replace("<xs:element ", "<xs:element minOccurs='0' "), Original),
            Catalog(Replacement.Replace("</xs:choice>", "<xs:element name='extra'/></xs:choice>"), Original),
            Catalog(Replacement, Original.Replace("<xs:element ", "<xs:element type='xs:string' ")),
            Catalog(Replacement, Original.Replace("xs:all", "xs:sequence"))
        })
            Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Entry, catalog, default).Outcome);
    }
}
