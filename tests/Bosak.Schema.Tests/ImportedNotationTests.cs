// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks imported notation identity and same-name global string roots.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks imported notation identity and same-name global string roots.</summary>
public sealed class ImportedNotationTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/library.xsd";

    private static Dictionary<string, string> Catalog(string ns) => new()
    {
        [Root] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="entry"
                       xmlns:e="entry" xmlns:p="entry">
              <xs:import namespace="{ns}" schemaLocation="library.xsd"/>
              <xs:notation name="png" public="local"/>
              <xs:complexType name="Picture">
                <xs:attribute name="type"><xs:simpleType><xs:restriction base="xs:NOTATION">
                  <xs:enumeration xmlns:p="{ns}" value="p:png"/>
                </xs:restriction></xs:simpleType></xs:attribute>
              </xs:complexType>
              <xs:element name="a" type="e:Picture"/>
            </xs:schema>
            """,
        [Library] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="{ns}">
              <xs:notation name="png" public="image/png"/>
              <xs:element name="a" type="xs:string"/>
            </xs:schema>
            """
    };

    /// <summary>Checks imported NOTATION identity despite a local decoy and prefix shadowing.</summary>
    [Fact]
    public void ExpandedNames()
    {
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, Catalog("remote"), default).Value!;
        var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var local = plan.Roots.Single(r => r.Root.ExpandedName == XName.Get("a", "entry")).Root;
        var foreign = plan.Roots.Single(r => r.Root.ExpandedName == XName.Get("a", "remote")).Root;
        Assert.Equal("Picture", local.Type.Name);
        Assert.True(foreign.Type.IsString);
        var doc = plan.Assess("<a xmlns='entry' xmlns:q='remote' type='q:png'/>").Value!;
        Assert.Same(local, doc.Elements[0].Declaration);
        var value = Assert.Single(doc.Attributes).InterchangeValue!;
        Assert.Equal(NativeInterchangeKind.Notation, value.Kind);
        Assert.Equal("remote", value.Name.NamespaceUri);
        Assert.Equal("png", value.Name.LocalName);
        var other = plan.Assess("<a xmlns='remote'>text</a>").Value!;
        Assert.Same(foreign, other.Elements[0].Declaration);
    }
}
