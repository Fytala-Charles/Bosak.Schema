// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Verify declaration identity for mixed leaves with an extended attribute.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 16-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks the effective type and inherited attribute declaration on a nested extension.</summary>
public sealed class MixedAttributeExtensionTests
{
    /// <summary>Preserves the declared element and base attribute across distinct governing types.</summary>
    [Fact]
    public void DerivedOwner()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element ref="t" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name="t" type="T"/>
              <xs:complexType name="T"><xs:sequence>
                <xs:element name="c" type="C"/><xs:element name="r" type="xs:string"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="D" mixed="true"><xs:complexContent><xs:extension base="C">
                <xs:attribute name="extra" type="xs:string"/>
              </xs:extension></xs:complexContent></xs:complexType>
              <xs:complexType name="C" mixed="true"><xs:attribute name="base" type="xs:string"/></xs:complexType>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var result = compiled.Value!.Assess("""
            <root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
              <t><c base="a">one</c><r>x</r></t>
              <t><c xsi:type="D" base="b" extra=" y "> two </c><r>y</r></t>
            </root>
            """);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var doc = result.Value!;
        var first = doc.Elements[2];
        var second = doc.Elements[5];
        Assert.Same(first.Declaration, second.Declaration);
        Assert.Equal("C", first.GoverningType.Name);
        Assert.Equal("D", second.GoverningType.Name);
        Assert.Same(first.GoverningType, second.GoverningType.DerivationBase);
        Assert.Equal(" two ", second.StringValue);
        Assert.Same(doc.Attributes[0].Declaration, doc.Attributes[1].Declaration);
        var added = doc.Attributes.Single(state => state.Declaration?.Name == "extra");
        Assert.Equal(" y ", added.StringValue);
        Assert.Equal(new[] { 1, 0 }, added.OwnerElementPath.ToArray());
    }
}
