// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 03 December 2026
// PURPOSE              : Verifies governing type and declaration identity for an inherited selector.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 03-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies conditional governing types without changing original declarations.</summary>
public sealed class NativeInheritedScalarAlternativeTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="Example">
            <xs:complexType>
              <xs:sequence>
                <xs:element name="x" type="xs:integer" maxOccurs="unbounded">
                  <xs:alternative test="@kind = 'NNI'" type="xs:nonNegativeInteger"/>
                </xs:element>
              </xs:sequence>
              <xs:attribute name="kind" type="xs:string" inheritable="true"/>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks original declaration identity, governing type and physical attributes.</summary>
    /// <param name="selected">Whether the inherited attribute selects the alternative type.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GoverningTypePreservesDeclaration(bool selected)
    {
        var compiled = NativeDecimalSchema.Compile(Schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var declaration = Assert.Single(plan.Children);
        Assert.Equal("integer", declaration.Type.Name);

        var openingTag = selected ? "<Example kind='NNI'>" : "<Example>";
        var result = plan.Assess(openingTag + "<x>1</x><x>2</x></Example>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var document = result.Value!;
        var governingName = selected ? "nonNegativeInteger" : "integer";
        var governingType = Assert.Single(plan.NamedTypes, type =>
            type.NamespaceUri == "http://www.w3.org/2001/XMLSchema" && type.Name == governingName);

        var children = document.Elements.Skip(1).ToArray();
        Assert.Equal(2, children.Length);
        Assert.All(children, child =>
        {
            Assert.Same(declaration, child.Declaration);
            Assert.Same(governingType, child.GoverningType);
        });
        if (selected) Assert.Empty(Assert.Single(document.Attributes).OwnerElementPath);
        else Assert.Empty(document.Attributes);
    }
}
