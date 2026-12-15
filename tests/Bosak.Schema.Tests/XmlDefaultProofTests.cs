// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Verifies original XML attribute identity and assessment-local type projection.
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

/// <summary>Checks the declaration-absent XML attribute on an explicit wildcard child.</summary>
public sealed class XmlDefaultProofTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="empty"><xs:sequence/></xs:complexType>
          <xs:complexType name="localized"><xs:sequence/>
            <xs:anyAttribute namespace="http://www.w3.org/XML/1998/namespace" processContents="lax"/>
          </xs:complexType>
          <xs:element name="root"><xs:complexType mixed="true"><xs:sequence>
            <xs:element name="first" type="empty"/><xs:element name="last" type="localized"/>
          </xs:sequence></xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks declaration identity, owner path, actual type and capacity recovery.</summary>
    [Fact]
    public void Projection()
    {
        var plan = NativeDecimalSchema.Compile(Schema, new(256, 256), maxStringCharacters: 3).Value!;
        var overflow = plan.Assess("<root><first/><last xml:lang='abcd'/></root>");
        Assert.Equal(NativeOutcome.Unsupported, overflow.Outcome);
        Assert.Null(overflow.Value);
        var document = plan.Assess("<root><first/><last xml:lang='abc'/></root>").Value!;
        var attribute = Assert.Single(document.Attributes);
        Assert.Null(attribute.Declaration);
        Assert.Equal(XNamespace.Xml + "lang", attribute.ExpandedName);
        Assert.Equal(1, Assert.Single(attribute.OwnerElementPath));
        Assert.Equal(2, attribute.OwnerElementIndex);
        Assert.Equal("anySimpleType", attribute.GoverningType.Name);
        Assert.Equal("untypedAtomic", attribute.ActualAtomicType!.Name);
        Assert.Equal("abc", attribute.StringValue);
        Assert.True(document.Elements[0].GoverningType.IsAnyType);
        Assert.True(document.Elements[1].GoverningType.EmptyContent);
        Assert.Same(document.Elements[0].GoverningType, document.Elements[2].GoverningType);
        Assert.True(document.Elements[2].Declaration!.Type.EmptyContent);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<root><first xml:lang='de'/><last/></root>").Outcome);
    }
}
