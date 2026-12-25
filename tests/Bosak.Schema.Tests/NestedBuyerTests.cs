// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 24 December 2026
// PURPOSE              : Checks a nested buyer choice followed by required scalar siblings.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 24-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks a nested buyer choice followed by required scalar siblings.</summary>
public sealed class NestedBuyerTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="order" type="Order"/>
          <xs:complexType name="Order"><xs:sequence>
            <xs:element name="buyer" type="Buyer"/>
            <xs:element name="email" type="xs:string"/>
            <xs:element name="tax" type="xs:decimal"/>
            <xs:element name="bill" type="xs:decimal"/>
            <xs:element name="currency" type="xs:string"/>
          </xs:sequence><xs:attribute name="id" type="xs:string" use="required"/></xs:complexType>
          <xs:complexType name="Buyer"><xs:choice>
            <xs:sequence>
              <xs:element name="first" type="xs:string"/>
              <xs:element name="middle" type="xs:string" minOccurs="0"/>
              <xs:element name="last" type="xs:string"/>
            </xs:sequence>
            <xs:element name="company" type="xs:string"/>
          </xs:choice></xs:complexType>
        </xs:schema>
        """;

    private static string Order(string buyer) =>
        $"<order id='100'><buyer>{buyer}</buyer><email>a@b.org</email><tax>1.20</tax><bill>13.20</bill><currency>USD</currency></order>";

    /// <summary>Checks nested leaf and following sibling paths under both alternatives.</summary>
    [Fact]
    public void BranchValues()
    {
        const string uri = "https://example.test/entry.xsd";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var catalog = new Dictionary<string, string> { [uri] = Schema };
        using var session = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value!;
        foreach (var (children, expected) in new[]
        {
            ("<first>A</first><last>C</last>", new[] { "A", "C" }),
            ("<first>A</first><middle> B </middle><last>C</last>", new[] { "A", " B ", "C" }),
            ("<company>ACME</company>", new[] { "ACME" })
        })
        {
            using var result = session.Assess(Order(children),
                new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0)).Value!;
            for (var i = 0; i < expected.Length; i++)
                Assert.Equal(expected[i], result.ReadElementItems([0, i]).Single().StringValue);
            Assert.Equal("1.2", result.ReadElementItems([2]).Single().DecimalValue.ToInvariantString(256));
            Assert.Equal("USD", result.ReadElementItems([4]).Single().StringValue);
            Assert.Equal("100", result.ReadAttribute([], "", "id").StringValue);
        }
    }

    /// <summary>Rejects absent, incomplete and mixed branches and missing required siblings.</summary>
    [Fact]
    public void InvalidOrders()
    {
        var result = NativeDecimalSchema.Compile(Schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        foreach (var buyer in new[] { "", "<first/>", "<last/><first/>", "<company/><company/>",
            "<first/><last/><company/>", "<company/><first/><last/>", "<company xmlns='urn:other'/>" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess(Order(buyer)).Outcome);
        var order = Order("<company/>");
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(order.Replace(" id='100'", "")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(order.Replace("<tax>1.20</tax>", "")).Outcome);
    }
}
