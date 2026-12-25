// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 December 2026
// PURPOSE              : Checks an optional string attribute added to a numeric base type.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 25-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks an optional string attribute added to a numeric base type.</summary>
public sealed class ItemAttributeExtensionTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="item" type="Short"/>
          <xs:complexType name="Short"><xs:complexContent><xs:extension base='Item'>
            <xs:attribute name="id" type='xs:string'/>
          </xs:extension></xs:complexContent></xs:complexType>
          <xs:complexType name="Item">
            <xs:attribute name="quantity" type="xs:positiveInteger"/>
            <xs:attribute name="price" type="Price"/>
          </xs:complexType>
          <xs:simpleType name="Price"><xs:restriction base="xs:decimal">
            <xs:minInclusive value="0"/>
          </xs:restriction></xs:simpleType>
        </xs:schema>
        """;

    /// <summary>Resolves a forward base and retains the original named types and attribute uses.</summary>
    [Fact]
    public void BaseIdentity()
    {
        var result = NativeDecimalSchema.Compile(Schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        Assert.Same(plan.NamedTypes.Single(t => t.Name == "Item"), plan.Root.Type.DerivationBase);
        Assert.False(plan.Root.Type.IsComplexRestriction);
        Assert.True(plan.Root.Type.EmptyContent);
        Assert.Equal(3, plan.AttributeUses.Length);
        Assert.All(plan.AttributeUses, use => Assert.Same(use, use.CanonicalDeclaration));
        Assert.Same(plan.NamedTypes.Single(t => t.Name == "Price"), plan.AttributeUses.Single(a => a.Name == "price").Type);
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<item/>").Outcome);
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<item price='0'/>").Outcome);
        foreach (var xml in new[] { "<item price='-1'/>", "<item quantity='0'/>", "<item quantity='1.5'/>",
            "<item><description/></item>" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess(xml).Outcome);
    }

    /// <summary>Checks exact values and string whitespace through the public node session.</summary>
    [Fact]
    public void AttributeValues()
    {
        const string uri = "https://example.test/entry.xsd";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var catalog = new Dictionary<string, string> { [uri] = Schema };
        using var session = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value!;
        using var result = session.Assess("<item price='088.10' id=' 007 ' quantity='+02'/>",
            new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0)).Value!;
        Assert.Equal("88.1", result.ReadAttribute([], "", "price").DecimalValue.ToInvariantString(256));
        Assert.Equal(2, (int)result.ReadAttribute([], "", "quantity").IntegerValue);
        Assert.Equal(" 007 ", result.ReadAttribute([], "", "id").StringValue);
    }

    /// <summary>Rejects redeclarations and refuses missing, cyclic or out-of-profile bases.</summary>
    [Fact]
    public void ExtensionLimits()
    {
        static NativeOutcome Compile(string xml) =>
            NativeDecimalSchema.Compile(xml, new(256, 256), default, 1024).Outcome;
        Assert.Equal(NativeOutcome.Invalid, Compile(Schema.Replace("id", "price")));
        foreach (var name in new[] { "Missing", "Short" })
            Assert.Equal(NativeOutcome.Unsupported, Compile(Schema.Replace("base='Item'", $"base='{name}'")));
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema.Replace("xs:positiveInteger", "xs:integer")));
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema.Replace("type='xs:string'", "type='xs:string' use='required'")));
    }
}
