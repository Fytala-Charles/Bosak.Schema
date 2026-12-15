// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks type projection along a partially assessed recursive branch.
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
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks that wildcard projection is local to the assessed subtree.</summary>
public sealed class RecursiveIdProofTests
{
    /// <summary>Checks canonical declarations and unrelated siblings before and after the wildcard.</summary>
    [Fact]
    public void PartialBranch()
    {
        const string schema = """
            <x:schema xmlns:x="http://www.w3.org/2001/XMLSchema">
              <x:attributeGroup name="attributes">
                <x:attribute name="key" type="x:ID" use="required"/>
                <x:anyAttribute namespace="##other" processContents="lax"/>
              </x:attributeGroup>
              <x:element name="item"><x:complexType>
                <x:sequence>
                  <x:element name="title" type="x:string"/>
                  <x:element ref="item" minOccurs="0" maxOccurs="unbounded"/>
                </x:sequence>
                <x:attributeGroup ref="attributes"/>
                <x:attribute name="price" type="x:decimal" use="required"/>
              </x:complexType></x:element>
            </x:schema>
            """;
        const string instance = """
            <item price="1" key="a"><title>A</title><item price="2" key="b"><title>B</title></item><item price="3" key="c" xml:space="preserve"><title>C</title></item><item price="4" key="d"><title>D</title></item></item>
            """;
        var plan = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 8).Value!;
        var assessed = plan.Assess(instance);
        Assert.Equal(NativeOutcome.Valid, assessed.Outcome);
        var doc = assessed.Value!;
        Assert.True(doc.Elements[0].GoverningType.IsAnyType);
        Assert.Same(doc.Elements[0].GoverningType, doc.Elements[4].GoverningType);
        Assert.Equal("ABCD", doc.Elements[0].StringValue);
        Assert.Equal("C", doc.Elements[4].StringValue);
        foreach (var index in new[] { 0, 2, 4, 6 })
            Assert.Same(plan.Root, doc.Elements[index].Declaration);
        Assert.Same(plan.Root.Type, doc.Elements[2].GoverningType);
        Assert.Same(plan.Root.Type, doc.Elements[6].GoverningType);
        var unknown = Assert.Single(doc.Attributes.Where(a => a.Declaration is null));
        Assert.Equal(4, unknown.OwnerElementIndex);
        Assert.Equal(2, Assert.Single(unknown.OwnerElementPath));
        Assert.Equal("anySimpleType", unknown.GoverningType.Name);
        Assert.Equal("untypedAtomic", unknown.ActualAtomicType!.Name);
        var overflow = plan.Assess(instance.Replace(">A<", ">AAAAAA<"));
        Assert.Equal(NativeOutcome.Unsupported, overflow.Outcome);
        Assert.Null(overflow.Value);
    }
}
