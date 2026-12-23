// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks qualified type derivation and inherited particle identity across imports.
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

/// <summary>Checks qualified type derivation and inherited particle identity across imports.</summary>
public sealed class ChainedComplexImportTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Derived = "https://example.test/types/derived.xsd";
    private const string Basis = "https://example.test/types/base.xsd";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="main"
                       xmlns:m="main" xmlns:t="shadow" elementFormDefault="qualified">
              <xs:import namespace="derived" schemaLocation="types/derived.xsd"/>
              <xs:complexType name="Record"><xs:sequence>
                <xs:element name="item" type="t:Record" xmlns:t="derived"/>
              </xs:sequence></xs:complexType>
              <xs:element name="root" type="m:Record"/>
            </xs:schema>
            """,
        [Derived] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="derived"
                       xmlns:t="derived" elementFormDefault="qualified">
              <xs:import namespace="basis" schemaLocation="base.xsd"/>
              <xs:complexType name="Record"><xs:complexContent>
                <xs:extension xmlns:t="basis" base="t:Record"><xs:sequence>
                  <xs:element name="value"/>
                </xs:sequence></xs:extension>
              </xs:complexContent></xs:complexType>
            </xs:schema>
            """,
        [Basis] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="basis"
                       elementFormDefault="qualified">
              <xs:complexType name="Record"><xs:sequence>
                <xs:element name="value"/>
              </xs:sequence></xs:complexType>
            </xs:schema>
            """
    };

    /// <summary>Verifies canonical type and particle bindings with shadowed prefixes and equal local names.</summary>
    [Fact]
    public void InheritedDeclarations()
    {
        var assembled = NativeDecimalSchema.AssembleCatalog(Root, Catalog(), default).Value!;
        var result = NativeDecimalSchema.Compile(assembled.Text, new(256, 256), default, 1024,
            assembled.SimpleTypeNamespaces, assembled.ChameleonOrigins, assembled.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var plan = result.Value!;
        var basis = plan.NamedTypes.Single(t => t.NamespaceUri == "basis" && t.Name == "Record");
        var derived = plan.NamedTypes.Single(t => t.NamespaceUri == "derived" && t.Name == "Record");
        Assert.Same(basis, derived.DerivationBase);
        var item = Assert.Single(plan.Children);
        Assert.Equal(XName.Get("item", "main"), item.ExpandedName);
        Assert.Same(derived, item.Type);
        var leaves = item.Container!.Children;
        Assert.Equal(XName.Get("value", "basis"), leaves[0].ExpandedName);
        Assert.Equal(XName.Get("value", "derived"), leaves[1].ExpandedName);
        var assessed = plan.Assess("""
            <root xmlns="main"><item><value xmlns="basis"/><value xmlns="derived"/></item></root>
            """);
        Assert.Equal(NativeOutcome.Valid, assessed.Outcome);
        Assert.Same(derived, assessed.Value!.Elements[1].GoverningType);
        Assert.Same(leaves[0], assessed.Value.Elements[2].Declaration!.CanonicalDeclaration);
        Assert.Same(leaves[1], assessed.Value.Elements[3].Declaration!.CanonicalDeclaration);
    }
}
