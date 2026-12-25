// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 December 2026
// PURPOSE              : Checks repeated derived items under named and inline sequence wrappers.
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
//                      | Charles Korthout | 0.2   | 25-12-2026     | Distinguish unbounded processing limits from finite maximum violations.                  |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks repeated derived items under named and inline sequence wrappers.</summary>
public sealed class FiniteItemTests
{
    private static string Catalog(bool named, bool description, string maximum = "2")
    {
        var extra = description
            ? "<xs:sequence><xs:element name='description' type='xs:string'/></xs:sequence>"
            : "<xs:attribute name='id' type='xs:string'/>";
        var sequence = $"<xs:sequence><xs:element name='item' type='Derived' maxOccurs='{maximum}'/></xs:sequence>";
        var entry = named
            ? $"<xs:element name='items' type='List'/><xs:complexType name='List'>{sequence}</xs:complexType>"
            : $"<xs:element name='items'><xs:complexType>{sequence}</xs:complexType></xs:element>";
        return $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              {entry}
              <xs:complexType name="Derived"><xs:complexContent><xs:extension base="Item">
                {extra}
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
    }

    /// <summary>Checks fixed branch identity, required occurrences and numeric failures on later items.</summary>
    [Fact]
    public void RepeatedItems()
    {
        foreach (var named in new[] { true, false })
        foreach (var description in new[] { true, false })
        {
            var result = NativeDecimalSchema.Compile(Catalog(named, description), new(256, 256), default, 1024);
            Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
            var plan = result.Value!;
            var derived = plan.Children.Single().Type;
            Assert.Same(plan.NamedTypes.Single(t => t.Name == "Item"), derived.DerivationBase);
            var item = description ? "<item price='1'><description>Book</description></item>" : "<item price='1' id='a'/>";
            var wrong = description ? "<item id='x'/>" : "<item><description/></item>";
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<items>{item}{item}</items>").Outcome);
            foreach (var content in new[] { "", item + item + item, item + wrong, item + item.Replace("1", "-1") })
                Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<items>{content}</items>").Outcome);
        }
    }

    /// <summary>Checks the finite ceiling and preserves refusal of unsupported occurrence ranges.</summary>
    [Fact]
    public void Limits()
    {
        var plan = NativeDecimalSchema.Compile(Catalog(true, false, "16"), new(256, 256), default, 1024).Value!;
        var full = string.Concat(Enumerable.Repeat("<item id='x'/>", 16));
        Assert.Equal(NativeOutcome.Valid, plan.Assess($"<items>{full}</items>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<items>{full}<item/></items>").Outcome);
        Assert.Equal(NativeOutcome.Unsupported,
            NativeDecimalSchema.Compile(Catalog(false, true, "17"), new(256, 256), default, 1024).Outcome);
    }

    /// <summary>Checks the unbounded processing limit and validates attributes on the last admitted item.</summary>
    [Fact]
    public void UnboundedItems()
    {
        foreach (var named in new[] { true, false })
        foreach (var description in new[] { true, false })
        {
            var schema = Catalog(named, description, "unbounded");
            var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
            Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
            var plan = result.Value!;
            var item = description ? "<item price='1'><description>Book</description></item>" : "<item price='1' id='a'/>";
            var prefix = string.Concat(Enumerable.Repeat(item, 15));
            Assert.Equal(NativeOutcome.Invalid, plan.Assess("<items/>").Outcome);
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<items>{prefix}{item}</items>").Outcome);
            Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<items>{prefix}{item.Replace("1", "-1")}</items>").Outcome);
            Assert.Equal(NativeOutcome.Unsupported, plan.Assess($"<items>{prefix}{item}{item}</items>").Outcome);
            Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(
                schema.Replace("maxOccurs=", "minOccurs='0' maxOccurs="), new(256, 256), default, 1024).Outcome);
        }
    }

    /// <summary>Checks independent public value paths on siblings.</summary>
    [Fact]
    public void SiblingValues()
    {
        const string uri = "https://example.test/entry.xsd";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var catalog = new Dictionary<string, string> { [uri] = Catalog(false, true) };
        using var session = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value!;
        using var result = session.Assess("<items><item price='1'><description>A</description></item>" +
            "<item price='3.50'><description> B </description></item></items>",
            new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0)).Value!;
        Assert.Equal("1", result.ReadAttribute([0], "", "price").DecimalValue.ToInvariantString(256));
        Assert.Equal("3.5", result.ReadAttribute([1], "", "price").DecimalValue.ToInvariantString(256));
        Assert.Equal("A", result.ReadElementItems([0, 0]).Single().StringValue);
        Assert.Equal(" B ", result.ReadElementItems([1, 0]).Single().StringValue);
    }
}
