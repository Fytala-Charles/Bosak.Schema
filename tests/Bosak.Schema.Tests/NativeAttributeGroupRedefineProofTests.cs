// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies declaration identity for attribute-group redefinition.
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
//                      | Charles Korthout | 0.2   | 26-12-2026     | Check non-self-referencing restrictions and strict wildcard dispatch.                    |
//                      |==================|=======|================|=========================================================================================|
// ===========================================================================================================================================================
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies canonical uses after a direct attribute-group redefinition.</summary>
public sealed class NativeAttributeGroupRedefineProofTests
{
    /// <summary>Checks that the original and added uses are shared across group consumers.</summary>
    [Fact]
    public void RedefinedAttributeUsesRetainCanonicalIdentity()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineAttributeGroup", "cases.json");
        using var payload = JsonDocument.Parse(File.ReadAllText(path));
        var request = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
        var rootUri = request.GetProperty("rootUri").GetString()!;
        var catalog = request.GetProperty("documents").EnumerateObject()
            .ToDictionary(item => item.Name, item => item.Value.GetString()!, StringComparer.Ordinal);
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var entry = XElement.Parse(catalog[rootUri]);
        entry.Add(new XElement(xs + "element", new XAttribute("name", "other"),
            new XElement(xs + "complexType", new XElement(xs + "attributeGroup", new XAttribute("ref", "car")))));
        catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
        var assembled = NativeDecimalSchema.AssembleCatalog(rootUri, catalog, default);
        Assert.True(assembled.Outcome == NativeOutcome.Valid, assembled.Diagnostic);
        var schema = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(schema.Text, new(256, 256), default, 1024,
            schema.SimpleTypeNamespaces, schema.ChameleonOrigins);
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        var first = plan.Assess("<doc att='7' foo1='234'/>");
        var second = plan.Assess("<other att='8' foo1='235'/>");
        Assert.True(first.Outcome == NativeOutcome.Valid, first.Diagnostic);
        Assert.True(second.Outcome == NativeOutcome.Valid, second.Diagnostic);

        var firstUses = first.Value!.Attributes.ToDictionary(use => use.Declaration!.Name);
        var secondUses = second.Value!.Attributes.ToDictionary(use => use.Declaration!.Name);
        Assert.Equal(2, firstUses.Count);
        Assert.Equal(2, secondUses.Count);
        foreach (var name in new[] { "att", "foo1" })
        {
            Assert.Same(firstUses[name].Declaration, secondUses[name].Declaration);
            Assert.Same(firstUses[name].Declaration, firstUses[name].Declaration!.CanonicalDeclaration);
            Assert.Equal("int", firstUses[name].GoverningType.Name);
        }
    }

    private const string Entry = "https://example.test/entry.xsd";
    private const string Original = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:g" xmlns="urn:g">
          <xs:attributeGroup name="pair">
            <xs:attribute name="note"/><xs:attribute name="code"/><xs:attribute name="old" type="number"/>
          </xs:attributeGroup>
          <xs:simpleType name="number"><xs:restriction base="xs:int"><xs:totalDigits value="2"/></xs:restriction></xs:simpleType>
          <xs:complexType name="First"><xs:attributeGroup ref="pair"/></xs:complexType>
          <xs:element name="first" type="First"/>
        </xs:schema>
        """;
    private const string Replacement = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:g" xmlns="urn:g">
          <xs:redefine schemaLocation="base.xsd">
            <xs:attributeGroup name="pair">
              <xs:attribute name="note"/><xs:attribute name="code" use="required" fixed="ok"/>
            </xs:attributeGroup>
          </xs:redefine>
          <xs:complexType name="Second"><xs:attributeGroup ref="pair"/></xs:complexType>
          <xs:element name="second" type="Second"/><xs:element name="n" type="number"/>
          <xs:element name="root"><xs:complexType><xs:choice maxOccurs="unbounded">
            <xs:any processContents="strict"/>
          </xs:choice></xs:complexType></xs:element>
        </xs:schema>
        """;

    private static Dictionary<string, string> Catalog(string entry, string original) =>
        new() { [Entry] = entry, ["https://example.test/base.xsd"] = original };

    /// <summary>Checks fixed uses on both consumers and the sibling's integer facets.</summary>
    [Fact]
    public void RestrictedUsesAreShared()
    {
        var assembled = NativeDecimalSchema.AssembleCatalog(Entry, Catalog(Replacement, Original), default);
        Assert.True(assembled.Outcome == NativeOutcome.Valid, assembled.Diagnostic);
        var schema = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(schema.Text, new(256, 256), default, 1024,
            schema.SimpleTypeNamespaces, schema.ChameleonOrigins);
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        static string Root(string body) => $"<root xmlns='urn:g'>{body}</root>";
        var valid = plan.Assess(Root("<first code='ok'/><n>99</n><second code='ok'/>"));
        Assert.True(valid.Outcome == NativeOutcome.Valid, valid.Diagnostic);
        var uses = valid.Value!.Attributes;
        Assert.Equal(2, uses.Length);
        Assert.Same(uses[0].Declaration, uses[1].Declaration);
        Assert.Equal("anySimpleType", uses[0].GoverningType.Name);
        foreach (var body in new[] { "<first/>", "<second code='bad'/>", "<first code='ok' old='2'/>",
            "<n>100</n>", "<unknown/>", "" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess(Root(body)).Outcome);
    }

    /// <summary>Rejects new attribute names and refuses to drop a required original use.</summary>
    [Fact]
    public void RestrictionGuards()
    {
        var added = Replacement.Replace("note", "extra");
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.AssembleCatalog(Entry, Catalog(added, Original), default).Outcome);
        var required = Original.Replace("name=\"old\"", "name='old' use='required'");
        Assert.Equal(NativeOutcome.Unsupported,
            NativeDecimalSchema.AssembleCatalog(Entry, Catalog(Replacement, required), default).Outcome);
    }
}
