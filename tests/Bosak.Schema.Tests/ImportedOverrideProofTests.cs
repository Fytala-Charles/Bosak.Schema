// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Verifies canonical foreign components and local alternatives in a scalar override.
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
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks component identity with independent catalog namespaces.</summary>
public sealed class ImportedOverrideProofTests
{
    private const string Root = "https://example.org/entry.xsd";
    private const string Entry = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:entry"
                   xmlns:e="urn:entry" xmlns:lib="urn:shadow" elementFormDefault="qualified">
          <xs:import namespace="urn:library" schemaLocation="library.xsd"/>
          <xs:override schemaLocation="base.xsd" xmlns:lib="urn:library">
            <xs:complexType name="Record">
              <xs:sequence>
                <xs:element name="label" type="xs:string"/>
                <xs:element ref="lib:label" minOccurs="0"/>
              </xs:sequence>
              <xs:attribute ref="lib:count"/>
            </xs:complexType>
          </xs:override>
          <xs:complexType name="Outer"><xs:sequence>
            <xs:element name="row" type="e:Record"/>
          </xs:sequence></xs:complexType>
          <xs:element name="doc" type="e:Outer"/>
        </xs:schema>
        """;

    /// <summary>Verifies canonical identity under prefix shadowing and equal local names.</summary>
    [Fact]
    public void ForeignComponents()
    {
        var documents = new Dictionary<string, string>
        {
            [Root] = Entry,
            ["https://example.org/base.xsd"] = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:entry"
                           elementFormDefault="qualified">
                  <xs:complexType name="Record"><xs:sequence/></xs:complexType>
                </xs:schema>
                """,
            ["https://example.org/library.xsd"] = """
                <x:schema xmlns:x="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:library">
                  <x:attribute name="count" type="x:nonNegativeInteger"/>
                  <x:element name="label" type="x:string"/>
                </x:schema>
                """
        };
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, documents, default).Value!;
        var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var global = plan.Roots.Single(r => r.Root.NamespaceUri == "urn:library").Root;
        var attribute = Assert.Single(plan.GlobalAttributeDeclarations);
        var assessment = plan.Assess("""
            <doc xmlns="urn:entry" xmlns:l="urn:library">
              <row l:count="+02"><label>local</label><l:label>foreign</l:label></row>
            </doc>
            """);
        Assert.Equal(NativeOutcome.Valid, assessment.Outcome);
        var doc = assessment.Value!;
        Assert.NotSame(global, doc.Elements[2].Declaration!.CanonicalDeclaration);
        Assert.Same(global, doc.Elements[3].Declaration!.CanonicalDeclaration);
        Assert.Equal(XName.Get("label", "urn:library"), global.ExpandedName);
        var field = Assert.Single(doc.Attributes);
        Assert.Same(attribute, field.Declaration!.CanonicalDeclaration);
        Assert.Equal(XName.Get("count", "urn:library"), attribute.ExpandedName);
        Assert.Equal("nonNegativeInteger", field.GoverningType.Name);
        Assert.Equal(0, Assert.Single(field.OwnerElementPath));
        Assert.Equal(1, field.OwnerElementIndex);
    }
}
