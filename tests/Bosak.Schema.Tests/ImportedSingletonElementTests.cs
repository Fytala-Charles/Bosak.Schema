// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks canonical imported element identity under prefix shadowing.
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

/// <summary>Checks canonical imported element identity under prefix shadowing.</summary>
public sealed class ImportedSingletonElementTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/item.xsd";

    private static Dictionary<string, string> Catalog(string ns) => new()
    {
        [Root] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:entry"
                       xmlns:e="urn:entry" xmlns:p="urn:shadow" elementFormDefault="qualified">
              <xs:import namespace="{ns}" schemaLocation="item.xsd"/>
              <xs:complexType name="Record"><xs:sequence>
                <xs:element xmlns:p="{ns}" ref="p:item"/>
              </xs:sequence></xs:complexType>
              <xs:element name="doc" type="e:Record"/>
            </xs:schema>
            """,
        [Library] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="{ns}">
              <xs:element name="item"/>
            </xs:schema>
            """
    };

    /// <summary>Checks that the assessed child points to the global in the supplied library.</summary>
    /// <param name="ns">The exact namespace of the imported declaration.</param>
    [Theory]
    [InlineData("remoteNS")]
    [InlineData("urn:remote")]
    public void CanonicalReference(string ns)
    {
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, Catalog(ns), default).Value!;
        var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var global = plan.Roots.Single(r => r.Root.NamespaceUri == ns).Root;
        Assert.Equal(XName.Get("item", ns), global.ExpandedName);
        Assert.True(global.Type.IsAnyType);
        var result = plan.Assess($"<doc xmlns='urn:entry'><item xmlns='{ns}'> 007 </item></doc>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        Assert.Same(global, result.Value!.Elements[1].Declaration!.CanonicalDeclaration);
    }
}
