// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Check anonymous title alternatives and governing type identity.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks anonymous governing types and declaration identity in mixed alternatives.</summary>
public sealed class InlineTitleAlternativeTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:t" xmlns:t="urn:t">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="title" type="t:Base" maxOccurs="5">
              <xs:alternative test="@type='text'">
                <xs:complexType><xs:simpleContent><xs:restriction base="t:Base">
                  <xs:simpleType><xs:restriction base="xs:string"/></xs:simpleType>
                </xs:restriction></xs:simpleContent></xs:complexType>
              </xs:alternative>
              <xs:alternative test="@type='number'">
                <xs:complexType><xs:simpleContent><xs:restriction base="t:Base">
                  <xs:simpleType><xs:restriction base="xs:integer"/></xs:simpleType>
                </xs:restriction></xs:simpleContent></xs:complexType>
              </xs:alternative>
              <xs:alternative type="t:Base"/>
            </xs:element>
          </xs:sequence></xs:complexType></xs:element>
          <xs:complexType name="Base" mixed="true"><xs:attribute name="type" type="xs:anySimpleType"/></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks reuse of each anonymous type and separation from its declared base.</summary>
    [Fact]
    public void Identity()
    {
        var compiled = NativeDecimalSchema.Compile(Schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var schema = compiled.Value!;
        var title = Assert.Single(schema.Children);
        var result = schema.Assess("""
            <t:root xmlns:t="urn:t"><title type="text">007</title><title type="number">007</title>
            <title type="text">x</title><title type="number">12</title><title>other</title></t:root>
            """);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var elements = result.Value!.Elements;
        Assert.Same(title.Type, elements[5].GoverningType);
        Assert.NotSame(elements[1].GoverningType, elements[2].GoverningType);
        for (var i = 0; i < 2; i++)
        {
            var branch = title.LocalTypeAlternatives[i].Plan!;
            var type = elements[i + 1].GoverningType;
            Assert.Null(type.Name);
            Assert.Same(branch.Root.Type, type);
            Assert.Same(title.Type, type.DerivationBase);
            Assert.Same(type, elements[i + 3].GoverningType);
            Assert.Same(title, elements[i + 1].Declaration);
            Assert.Same(title.Container!.AttributeUses[0], branch.AttributeUses[0]);
        }
    }

    /// <summary>Refuses targets and restrictions outside the inline profile.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("xs:integer", "xs:decimal")]
    [InlineData("base=\"t:Base\"", "base='t:Other'")]
    [InlineData("@type=", "@other=")]
    [InlineData("xs:restriction base=\"xs:integer\"", "xs:union memberTypes='xs:integer xs:string'")]
    [InlineData("test=", "type='t:Base' test=")]
    public void Boundaries(string before, string after)
    {
        var result = NativeDecimalSchema.Compile(Schema.Replace(before, after), new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Unsupported, result.Outcome);
    }
}
