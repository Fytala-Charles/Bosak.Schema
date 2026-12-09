// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies canonical declarations in bounded recursive section assessment.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 08-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================|
// ===========================================================================================================================================================
using Bosak.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies canonical declarations in bounded recursive section assessment.</summary>
public sealed class NativeRecursiveSectionProofTests
{
    /// <summary>Checks that recursive assessments retain canonical element and attribute identity.</summary>
    [Fact]
    public void RecursiveSectionUsesOneDeclaration()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="section">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element name="head" type="xs:string"/>
                    <xs:element ref="section" minOccurs="0" maxOccurs="unbounded"/>
                  </xs:sequence>
                  <xs:attribute name="nr" type="xs:decimal" use="required"/>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        const string xml = """
            <section nr="1"><head>A</head>
              <section nr="1.1"><head>B</head><section nr="1.11"><head>C</head></section></section>
              <section nr="1.2"><head>D</head></section>
            </section>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var assessed = plan.Assess(xml);
        Assert.Equal(NativeOutcome.Valid, assessed.Outcome);
        var document = assessed.Value!;
        var sections = document.Elements.Where(state => state.Declaration?.Name == "section").ToArray();
        Assert.Equal(4, sections.Length);
        Assert.All(sections, state =>
        {
            Assert.Same(plan.Root, state.Declaration);
            Assert.Same(plan.Root.Type, state.GoverningType);
        });
        Assert.Equal(new[] { "A", "B", "C", "D" },
            document.Elements.Where(state => state.Declaration?.Name == "head").Select(state => state.StringValue));
        Assert.Equal(4, document.Attributes.Length);
        Assert.All(document.Attributes, state => Assert.Same(plan.AttributeUses[0], state.Declaration));
    }
}
