// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks named wildcard and imported attribute declaration identity.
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

/// <summary>Checks named wildcard and imported attribute declaration identity.</summary>
public sealed class NamedAttributeExclusionTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Left = "https://example.test/left.xsd";
    private const string Right = "https://example.test/right.xsd";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="entry"
                       xmlns:e="entry" xmlns:r="left">
              <xs:import namespace="left" schemaLocation="left.xsd"/>
              <xs:import namespace="right" schemaLocation="right.xsd"/>
              <xs:complexType name="Record">
                <xs:anyAttribute xmlns:r="right" notNamespace="left entry" notQName="r:blocked"/>
              </xs:complexType>
              <xs:attribute name="value" type="xs:integer"/>
              <xs:element name="doc" type="e:Record"/>
            </xs:schema>
            """,
        [Left] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="left">
              <xs:attribute name="value" type="xs:integer"/>
            </xs:schema>
            """,
        [Right] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="right">
              <xs:attribute name="blocked" type="xs:integer"/>
              <xs:attribute name="value" type="xs:integer"/>
            </xs:schema>
            """
    };

    /// <summary>Checks the named root type and canonical foreign attribute despite equal local names.</summary>
    [Fact]
    public void ImportedDeclaration()
    {
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, Catalog(), default).Value!;
        var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var global = plan.GlobalAttributeDeclarations.Single(a => a.ExpandedName == XName.Get("value", "right"));
        var result = plan.Assess("<doc xmlns='entry' xmlns:x='right' x:value='+007'/>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var doc = result.Value!;
        Assert.Equal("Record", doc.Elements[0].GoverningType.Name);
        Assert.Equal("entry", doc.Elements[0].GoverningType.NamespaceUri);
        var field = Assert.Single(doc.Attributes);
        Assert.Same(global, field.Declaration!.CanonicalDeclaration);
        Assert.Equal("integer", field.GoverningType.Name);
    }
}
