// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Check mixed anonymous types and schema ID uniqueness.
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

/// <summary>Checks mixed governing types, attribute uses and schema ID constraints.</summary>
public sealed class MixedTitleRestrictionTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:t" xmlns:t="urn:t">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="title" maxOccurs="5">
              <xs:alternative id="id1" test="@type='text'">
                <xs:complexType mixed="true"><xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="type" type="xs:string"/>
                </xs:restriction></xs:complexContent></xs:complexType>
              </xs:alternative>
              <xs:alternative id="id2" test="@type='number'">
                <xs:complexType mixed="true"><xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="type" type="xs:string"/>
                </xs:restriction></xs:complexContent></xs:complexType>
              </xs:alternative>
              <xs:alternative id="id4">
                <xs:complexType mixed="true" id="id3"><xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="type" type="xs:anySimpleType"/>
                </xs:restriction></xs:complexContent></xs:complexType>
              </xs:alternative>
            </xs:element>
          </xs:sequence></xs:complexType></xs:element>
          <xs:complexType name="Base" mixed="true"><xs:attribute name="type" type="xs:anySimpleType"/></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks anonymous type identity, per-occurrence selection and default reuse.</summary>
    /// <param name="overlap">Whether both tests match the number selector.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Identity(bool overlap)
    {
        var source = overlap ? Schema.Replace("'text'", "'number'") : Schema;
        var compiled = NativeDecimalSchema.Compile(source, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var schema = compiled.Value!;
        var title = Assert.Single(schema.Children);
        Assert.True(title.Type.IsAnyType);
        var first = title.LocalTypeAlternatives[0].Plan!;
        var second = title.LocalTypeAlternatives[1].Plan!;
        var fallback = title.Container!;
        Assert.NotSame(first.Root.Type, second.Root.Type);
        Assert.NotSame(first.Root.Type, fallback.Root.Type);
        Assert.NotSame(second.Root.Type, fallback.Root.Type);
        var result = schema.Assess("""
            <t:root xmlns:t="urn:t"><title type="text">abc</title><title type="number">007</title>
            <title type="other">x</title><title>y</title><title type="number">abc</title></t:root>
            """);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var doc = result.Value!;
        var selected = new[] { overlap ? fallback : first, overlap ? first : second, fallback, fallback, overlap ? first : second };
        var basis = first.Root.Type.DerivationBase!;
        Assert.Equal("Base", basis.Name);
        for (var i = 0; i < selected.Length; i++)
        {
            var state = doc.Elements[i + 1];
            Assert.Same(title, state.Declaration);
            Assert.Same(selected[i].Root.Type, state.GoverningType);
            Assert.Same(basis, state.GoverningType.DerivationBase);
            Assert.True(state.GoverningType.MixedContent);
            Assert.Null(state.GoverningType.Name);
        }
        Assert.Equal("007", doc.Elements[2].StringValue);
        Assert.Same(selected[1].AttributeUses[0], doc.Attributes[1].Declaration);
        Assert.Same(fallback.AttributeUses[0], doc.Attributes[2].Declaration);
    }

    /// <summary>Rejects malformed IDs and collisions after whitespace collapse.</summary>
    /// <param name="id">Replacement anonymous type ID.</param>
    [Theory]
    [InlineData("id1")]
    [InlineData(" id4 ")]
    [InlineData("1bad")]
    [InlineData("a:b")]
    [InlineData("a b")]
    [InlineData("")]
    public void InvalidId(string id) =>
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.Compile(Schema.Replace("id3", id),
            new(256, 256), maxStringCharacters: 1024).Outcome);

    /// <summary>Checks the shared identifier space for annotations and alternatives.</summary>
    [Fact]
    public void AnnotationCollision()
    {
        var source = Schema.Replace("<xs:sequence>", "<xs:sequence><xs:annotation id='id2'/>");
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.Compile(source, new(256, 256), maxStringCharacters: 1024).Outcome);
    }
}
