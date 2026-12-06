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
//                      | Charles Korthout | 0.2   | 04-12-2026     | Verify assertion extension base and particle identity                                     |
//                      | Charles Korthout | 0.3   | 04-12-2026     | Verify original facts across Boolean complex type selection                              |
//                      | Charles Korthout | 0.4   | 04-12-2026     | Verify declaration identity across extended complex occurrences                         |
//                      | Charles Korthout | 0.5   | 04-12-2026     | Check scalar and fallback type facts across inherited integer selection                  |
//                      | Charles Korthout | 0.6   | 04-12-2026     | Verify selector facts on both finite and extended repetitions                           |
//                      | Charles Korthout | 0.7   | 04-12-2026     | Verify retained string restriction attribute and type identity                          |
//                      | Charles Korthout | 0.8   | 04-12-2026     | Verify castability preserves the original attribute declaration                          |
//                      | Charles Korthout | 0.9   | 04-12-2026     | Verify original same-name position and selected type identities                          |
//                      | Charles Korthout | 0.10  | 04-12-2026     | Verify named sequence restriction component identity                                    |
//                      | Charles Korthout | 0.11  | 04-12-2026     | Verify global Boolean selection preserves root and attribute identity                   |
//                      | Charles Korthout | 0.12  | 05-12-2026     | Verify attributed integer content values and original owner identity                     |
//                      | Charles Korthout | 0.13  | 05-12-2026     | Verify declaration identity under extended named repetition                             |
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

    /// <summary>Checks that assertion-only extension shares the original base particle.</summary>
    [Fact]
    public void AssertionExtensionPreservesBaseParticle()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base">
                <xs:sequence><xs:element name="B" type="xs:integer"/></xs:sequence>
              </xs:complexType>
              <xs:complexType name="Derived">
                <xs:complexContent>
                  <xs:extension base="Base"><xs:assert test="B mod 2 = 0"/></xs:extension>
                </xs:complexContent>
              </xs:complexType>
              <xs:element name="base" type="Base"/>
              <xs:element name="derived" type="Derived"/>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var basePlan = Assert.Single(plan.Roots, root => root.Root.Name == "base");
        var derivedPlan = Assert.Single(plan.Roots, root => root.Root.Name == "derived");
        var originalChild = Assert.Single(basePlan.Children);

        Assert.Same(basePlan.Root.Type, derivedPlan.Root.Type.DerivationBase);
        Assert.Same(originalChild, Assert.Single(derivedPlan.Children));
        var result = plan.Assess("<derived><B>12</B></derived>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        Assert.Same(derivedPlan.Root.Type, result.Value!.Elements[0].GoverningType);
        Assert.Same(originalChild, result.Value.Elements[1].Declaration);
    }

    /// <summary>Checks original particle identities through both complex branches.</summary>
    [Fact]
    public void BooleanAlternativePreservesBothDeclarations()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base">
                <xs:sequence><xs:element name="B" type="xs:integer"/></xs:sequence>
              </xs:complexType>
              <xs:element name="X">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element name="A" type="Base">
                      <xs:alternative test="@a cast as xs:boolean">
                        <xs:complexType><xs:complexContent>
                          <xs:extension base="Base"><xs:assert test="B mod 2 = 0"/></xs:extension>
                        </xs:complexContent></xs:complexType>
                      </xs:alternative>
                    </xs:element>
                  </xs:sequence>
                  <xs:attribute name="a" type="xs:boolean" inheritable="true"/>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var fallback = plan.Assess("<X a='false'><A><B>11</B></A></X>");
        var selected = plan.Assess("<X a='true'><A><B>12</B></A></X>");
        Assert.Equal(NativeOutcome.Valid, fallback.Outcome);
        Assert.Equal(NativeOutcome.Valid, selected.Outcome);
        var before = fallback.Value!.Elements;
        var after = selected.Value!.Elements;
        Assert.Same(before[1].Declaration, after[1].Declaration);
        Assert.Same(before[2].Declaration, after[2].Declaration);
        Assert.Same(before[1].GoverningType, after[1].GoverningType.DerivationBase);
        Assert.Null(after[1].GoverningType.Name);
        Assert.Empty(Assert.Single(selected.Value.Attributes).OwnerElementPath);
    }

    /// <summary>Checks that repeated owners share declarations and keep separate attribute facts.</summary>
    [Fact]
    public void ExtendedComplexOccurrencePreservesOriginalFacts()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="owner" maxOccurs="unbounded"><xs:complexType>
                  <xs:sequence><xs:element name="v" type="xs:integer"/></xs:sequence>
                  <xs:attribute name="code" type="xs:integer"/>
                </xs:complexType></xs:element>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var owner = Assert.Single(plan.Children);
        var leaf = Assert.Single(owner.Container!.Children);
        Assert.Equal(int.MaxValue, owner.MaxOccurs);

        var result = plan.Assess("<root><owner code='1'><v>11</v></owner><owner code='2'><v>22</v></owner></root>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var document = result.Value!;
        Assert.Same(owner, document.Elements[1].Declaration);
        Assert.Same(owner, document.Elements[3].Declaration);
        Assert.Same(leaf, document.Elements[2].Declaration);
        Assert.Same(leaf, document.Elements[4].Declaration);
        Assert.Equal(0, Assert.Single(document.Attributes[0].OwnerElementPath));
        Assert.Equal(1, Assert.Single(document.Attributes[1].OwnerElementPath));
        Assert.Same(document.Attributes[0].Declaration, document.Attributes[1].Declaration);
        Assert.NotEqual(document.Attributes[0].IntegerValue, document.Attributes[1].IntegerValue);
    }

    /// <summary>Checks isolated owner values and physical leaf identity through the type table.</summary>
    /// <param name="maximum">The finite or unbounded schema maximum.</param>
    [Theory]
    [InlineData("3")]
    [InlineData("unbounded")]
    public void IntegerAlternativesPreserveDeclarationAndSeparateOwnerContext(string maximum)
    {
        var schema = $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="owner" maxOccurs="{{maximum}}"><xs:complexType>
                  <xs:sequence><xs:element name="v" type="xs:anyType">
                    <xs:alternative test="@code &lt;= 10" type="xs:string"/>
                    <xs:alternative test="@code > 10" type="xs:integer"/>
                  </xs:element></xs:sequence>
                  <xs:attribute name="code" type="xs:integer" inheritable="true"/>
                </xs:complexType></xs:element>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        const string instance = "<root><owner code='1'><v>abc</v></owner><owner code='11'><v>123</v></owner><owner><v>raw</v></owner></root>";
        var result = plan.Assess(instance);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var document = result.Value!;
        var states = document.Elements;
        Assert.Same(states[2].Declaration, states[4].Declaration);
        Assert.Same(states[2].Declaration, states[6].Declaration);
        Assert.Same(states[2].Declaration!.Type, states[6].GoverningType);
        Assert.Equal("string", states[2].GoverningType.Name);
        Assert.Equal("integer", states[4].GoverningType.Name);
        var options = new NativeSchemaSessionOptions(256, 256, 16384, 65536, 2, 256, 16, 256, 1024);
        using var core = NativeNodeDataCore.Create(schema, options).Value!;
        using var assessed = core.Assess(instance, DateTimeOffset.UnixEpoch, 0).Value!;
        var fallbackValue = Assert.Single(assessed.Assessment.ElementFacts[6].ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("untypedAtomic", fallbackValue.Value.SchemaTypeName);
        Assert.Equal(0, Assert.Single(document.Attributes[0].OwnerElementPath));
        Assert.Equal(1, Assert.Single(document.Attributes[1].OwnerElementPath));
        Assert.Equal(2, document.Attributes.Length);
    }

    /// <summary>Checks that string restriction retains its canonical optional attribute use.</summary>
    [Theory]
    [InlineData(null, " raw ")]
    [InlineData("integer", " +42 ")]
    [InlineData("double", " 4.2E1 ")]
    public void StringRestrictionRetainsOriginalAttributeUse(string? castTarget, string text)
    {
        var facet = castTarget is null ? "" : $"<xs:assertion test='$value castable as xs:{castTarget}'/>";
        var schema = $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base"><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="type" type="xs:integer"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:complexType name="Derived"><xs:simpleContent><xs:restriction base="Base">{{facet}}</xs:restriction></xs:simpleContent></xs:complexType>
              <xs:element name="base" type="Base"/>
              <xs:element name="derived" type="Derived"/>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var basePlan = Assert.Single(plan.Roots, root => root.Root.Name == "base");
        var derivedPlan = Assert.Single(plan.Roots, root => root.Root.Name == "derived");
        var original = Assert.Single(basePlan.AttributeUses);
        Assert.Same(original, Assert.Single(derivedPlan.AttributeUses));
        Assert.Same(basePlan.Root.Type, derivedPlan.Root.Type.DerivationBase);
        Assert.Same(basePlan.Root.Type.ContentType, derivedPlan.Root.Type.ContentType!.DerivationBase);

        var result = plan.Assess($"<derived type='01'>{text}</derived>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        Assert.Same(original, Assert.Single(result.Value!.Attributes).Declaration);
        Assert.Equal(text, Assert.Single(result.Value.Elements).StringValue);
        Assert.Equal(NativeOutcome.Valid, plan.Assess($"<derived>{text}</derived>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<derived type='bad'>{text}</derived>").Outcome);
        if (castTarget is not null)
            Assert.Equal(NativeOutcome.Invalid, plan.Assess("<derived type='01'>raw</derived>").Outcome);
    }
    /// <summary>Checks that same-name positions retain distinct declarations and their selected types.</summary>
    [Fact]
    public void SameNamePositionsRetainSeparateDeclarations()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base"><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="type" type="xs:integer"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:complexType name="Int"><xs:simpleContent><xs:restriction base="Base">
                <xs:assertion test="$value castable as xs:integer"/>
              </xs:restriction></xs:simpleContent></xs:complexType>
              <xs:complexType name="Double"><xs:simpleContent><xs:restriction base="Base">
                <xs:assertion test="$value castable as xs:double"/>
              </xs:restriction></xs:simpleContent></xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="a" type="Base"><xs:alternative test="@type='1'" type="Int"/><xs:alternative test="@type='2'" type="Double"/></xs:element>
                <xs:element name="a" type="Base"><xs:alternative test="@type='1'" type="Int"/><xs:alternative test="@type='2'" type="Double"/></xs:element>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var result = plan.Assess("<root><a type='1'>42</a><a type='2'>93.7</a></root>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var document = result.Value!;
        var first = document.Elements[1];
        var second = document.Elements[2];
        Assert.Same(plan.Children[0], first.Declaration);
        Assert.Same(plan.Children[1], second.Declaration);
        Assert.NotSame(first.Declaration, second.Declaration);
        Assert.Same(first.Declaration!.Type, second.Declaration!.Type);
        Assert.Equal("Int", first.GoverningType.Name);
        Assert.Equal("Double", second.GoverningType.Name);
        Assert.Same(document.Attributes[0].Declaration, document.Attributes[1].Declaration);
        Assert.Equal(0, Assert.Single(document.Attributes[0].OwnerElementPath));
        Assert.Equal(1, Assert.Single(document.Attributes[1].OwnerElementPath));
    }

    /// <summary>Checks that a named sequence restriction retains the base attribute and its own child declaration.</summary>
    [Fact]
    public void NamedSequenceRestrictionRetainsOriginalComponents()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base">
                <xs:sequence>
                  <xs:element name="a" type="xs:string" minOccurs="0"/>
                  <xs:element name="b" type="xs:string" minOccurs="0"/>
                </xs:sequence>
                <xs:attribute name="minimal" type="xs:boolean"/>
              </xs:complexType>
              <xs:complexType name="Derived"><xs:complexContent><xs:restriction base="Base">
                <xs:sequence><xs:element name="a" type="xs:string"/></xs:sequence>
              </xs:restriction></xs:complexContent></xs:complexType>
              <xs:element name="base" type="Base"/>
              <xs:element name="derived" type="Derived"/>
              <xs:element name="conditional" type="Base">
                <xs:alternative test="@minimal cast as xs:boolean" type="Derived"/>
              </xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var basePlan = Assert.Single(plan.Roots, root => root.Root.Name == "base");
        var derivedPlan = Assert.Single(plan.Roots, root => root.Root.Name == "derived");
        var particle = Assert.Single(derivedPlan.Children);
        var attribute = Assert.Single(basePlan.AttributeUses);
        Assert.Same(basePlan.Root.Type, derivedPlan.Root.Type.DerivationBase);
        Assert.NotSame(basePlan.Children[0], particle);
        Assert.Same(basePlan.Children[0].Type, particle.Type);
        Assert.Same(attribute, Assert.Single(derivedPlan.AttributeUses));

        var result = plan.Assess("<derived minimal='1'><a>value</a></derived>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        Assert.Same(derivedPlan.Root.Type, result.Value!.Elements[0].GoverningType);
        Assert.Same(particle, result.Value.Elements[1].Declaration);
        Assert.Same(attribute, Assert.Single(result.Value.Attributes).Declaration);

        var conditional = Assert.Single(plan.Roots, root => root.Root.Name == "conditional");
        var selected = plan.Assess("<conditional minimal='1'><a>value</a></conditional>");
        Assert.Equal(NativeOutcome.Valid, selected.Outcome);
        Assert.Same(conditional.Root, selected.Value!.Elements[0].Declaration);
        Assert.Same(derivedPlan.Root.Type, selected.Value.Elements[0].GoverningType);
        Assert.Same(particle, selected.Value.Elements[1].Declaration);
        Assert.Same(attribute, Assert.Single(selected.Value.Attributes).Declaration);

        var fallback = plan.Assess("<conditional minimal='0'><b>value</b></conditional>");
        Assert.Equal(NativeOutcome.Valid, fallback.Outcome);
        Assert.Same(conditional.Root, fallback.Value!.Elements[0].Declaration);
        Assert.Same(basePlan.Root.Type, fallback.Value.Elements[0].GoverningType);
        Assert.Same(basePlan.Children[1], fallback.Value.Elements[1].Declaration);
        Assert.Same(attribute, Assert.Single(fallback.Value.Attributes).Declaration);
    }

    /// <summary>Checks separate typed values and declaration identity for an integer-content particle.</summary>
    /// <param name="maximum">The declared maximum occurrence.</param>
    [Theory]
    [InlineData("2")]
    [InlineData("unbounded")]
    public void NamedIntegerContentRetainsAttributeOwners(string maximum)
    {
        var schema = $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Entry"><xs:simpleContent><xs:extension base="xs:integer">
                <xs:attribute name="code" type="xs:integer"/>
                <xs:attribute name="label" type="xs:string"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="entry" type="Entry" maxOccurs="{{maximum}}"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var particle = Assert.Single(plan.Children);
        var result = plan.Assess("<root><entry code='02' label=' a '>3</entry><entry code='4'>5</entry></root>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var document = result.Value!;
        Assert.Same(particle, document.Elements[1].Declaration);
        Assert.Same(particle, document.Elements[2].Declaration);
        Assert.Same(particle.Type.ContentType, document.Elements[1].GoverningType.ContentType);
        Assert.Equal(new System.Numerics.BigInteger(3), document.Elements[1].IntegerValue);
        Assert.Equal(new System.Numerics.BigInteger(2), document.Attributes[0].IntegerValue);
        Assert.Equal(" a ", document.Attributes[1].StringValue);
        Assert.Same(particle.Container!.AttributeUses[0], document.Attributes[0].Declaration);
        Assert.Same(particle.Container.AttributeUses[1], document.Attributes[1].Declaration);
        Assert.Same(document.Attributes[0].Declaration, document.Attributes[2].Declaration);
        Assert.Equal(0, Assert.Single(document.Attributes[0].OwnerElementPath));
        Assert.Equal(1, Assert.Single(document.Attributes[2].OwnerElementPath));
    }

}
