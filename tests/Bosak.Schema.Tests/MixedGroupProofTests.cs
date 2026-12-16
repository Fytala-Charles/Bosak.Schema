// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks canonical types and element identity across XML group replacement.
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

/// <summary>Checks original component identity after closed catalog assembly.</summary>
public sealed class MixedGroupProofTests
{
    /// <summary>Checks relative imports, shared declarations and original attribute owners.</summary>
    [Fact]
    public void SharedDeclarations()
    {
        const string entry = "https://example.test/entry.xsd";
        var catalog = new Dictionary<string, string>
        {
            [entry] = """
                <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:book">
                  <s:import namespace="http://www.w3.org/XML/1998/namespace" schemaLocation="xml.xsd"/>
                  <s:override schemaLocation="parts/body.xsd">
                    <s:attributeGroup name="metadata">
                      <s:attribute ref="xml:id"/><s:attribute ref="xml:base"/>
                    </s:attributeGroup>
                  </s:override>
                </s:schema>
                """,
            ["https://example.test/xml.xsd"] = """
                <x:schema xmlns:x="http://www.w3.org/2001/XMLSchema" targetNamespace="http://www.w3.org/XML/1998/namespace">
                  <x:attribute name="id" type="x:ID"/><x:attribute name="base"/>
                </x:schema>
                """,
            ["https://example.test/parts/body.xsd"] = """
                <t:schema xmlns:t="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:book" xmlns:b="urn:book">
                  <t:import namespace="http://www.w3.org/XML/1998/namespace" schemaLocation="../xml.xsd"/>
                  <t:attributeGroup name="metadata"><t:attribute ref="xml:id"/></t:attributeGroup>
                  <t:group name="inline"><t:choice><t:element ref="b:word"/></t:choice></t:group>
                  <t:complexType name="Text" mixed="true">
                    <t:choice minOccurs="0" maxOccurs="unbounded"><t:group ref="b:inline"/></t:choice>
                    <t:attribute name="style"/><t:attributeGroup ref="b:metadata"/>
                  </t:complexType>
                  <t:element name="word" type="b:Text"/>
                </t:schema>
                """
        };
        var assembly = NativeDecimalSchema.AssembleCatalog(entry, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembly.Outcome);
        var source = assembly.Value!;
        var compiled = NativeDecimalSchema.Compile(source.Text, new(256, 256), default, 1024,
            source.SimpleTypeNamespaces, source.ChameleonOrigins, source.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var schema = compiled.Value!;
        var result = schema.Assess("<word xmlns='urn:book' xml:id='w'>a<word style=' italic ' xml:base='b'>x</word>z</word>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var doc = result.Value!;
        Assert.Same(schema.Root, doc.Elements[0].Declaration);
        Assert.Same(schema.Root, doc.Elements[1].Declaration);
        Assert.Equal("axz", doc.Elements[0].StringValue);
        Assert.True(doc.Elements[1].GoverningType.MixedContent);
        var id = doc.Attributes.Single(a => a.ExpandedName == XNamespace.Xml + "id");
        var basis = doc.Attributes.Single(a => a.ExpandedName == XNamespace.Xml + "base");
        var local = doc.Attributes.Single(a => a.ExpandedName == XName.Get("style"));
        Assert.Equal("ID", id.GoverningType.Name);
        Assert.Equal("anySimpleType", basis.GoverningType.Name);
        Assert.Same(local.GoverningType, basis.GoverningType);
        Assert.Equal("untypedAtomic", local.ActualAtomicType!.Name);
        Assert.Equal(" italic ", local.StringValue);
        Assert.Equal(0, Assert.Single(basis.OwnerElementPath));
        Assert.Same(schema.GlobalAttributeDeclarations.Single(a => a.Name == "base"), basis.Declaration!.CanonicalDeclaration);
    }
}
