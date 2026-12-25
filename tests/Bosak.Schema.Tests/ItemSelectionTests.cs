// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 December 2026
// PURPOSE              : Checks per-item type selection using an original attribute.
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
//                      | Charles Korthout | 0.3   | 25-12-2026     | Check both branches and occurrence boundaries inside a direct order.                     |
//                      | Charles Korthout | 0.4   | 25-12-2026     | Exercise both buyer branches with per-item selection and full capacity.                  |
//                      | Charles Korthout | 0.5   | 25-12-2026     | Exercise full and empty addresses and reject missing or malformed fields.                |
//                      | Charles Korthout | 0.6   | 25-12-2026     | Verify the order derivation base and reject unsupported inherited rules.                 |
//                      | Charles Korthout | 0.7   | 25-12-2026     | Check both address directions, empty content, presence and unsupported predicates.       |
//                      | Charles Korthout | 0.8   | 25-12-2026     | Exercise exact tax and bill rules independently and together.                            |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks per-item type selection using an original attribute.</summary>
public sealed class ItemSelectionTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="items" type="List"/>
          <xs:complexType name="List"><xs:sequence>
            <xs:element name="item" type="Item" maxOccurs="unbounded">
              <xs:alternative test="@id" type="Short"/>
              <xs:alternative type="Long"/>
            </xs:element>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Item">
            <xs:attribute name="quantity" type="xs:positiveInteger"/>
            <xs:attribute name="price" type="Price"/>
          </xs:complexType>
          <xs:complexType name="Short"><xs:complexContent><xs:extension base="Item">
            <xs:attribute name="id" type="xs:string"/>
          </xs:extension></xs:complexContent></xs:complexType>
          <xs:complexType name="Long"><xs:complexContent><xs:extension base="Item">
            <xs:sequence><xs:element name="description" type="xs:string"/></xs:sequence>
          </xs:extension></xs:complexContent></xs:complexType>
          <xs:simpleType name="Price"><xs:restriction base="xs:decimal">
            <xs:minInclusive value="0"/>
          </xs:restriction></xs:simpleType>
        </xs:schema>
        """;

    private const string Short = "<item id='' quantity='2'/>";
    private const string Long = "<item price='3.50'><description> Book </description></item>";

    /// <summary>Checks presence including the empty string, mixed order and conflicting content.</summary>
    [Fact]
    public void Branches()
    {
        var result = NativeDecimalSchema.Compile(Schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        var item = plan.Children.Single();
        Assert.Equal(2, item.LocalTypeAlternatives.Length);
        Assert.All(item.LocalTypeAlternatives, branch => Assert.Same(item.Type, branch.Plan!.Root.Type.DerivationBase));
        foreach (var children in new[] { Short, Long, Short + Long, Long + Short, Short + Long + Short })
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<items>{children}</items>").Outcome);
        foreach (var children in new[] { "", "<item/>", "<item id='x'><description/></item>",
            Long + "<item id='x' quantity='0'/>", Short + "<item price='-1'><description/></item>" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<items>{children}</items>").Outcome);
    }

    /// <summary>Preserves the local declaration while switching the governing type for each item.</summary>
    [Fact]
    public void GoverningTypes()
    {
        var schema = Schema.Replace("@id", "@code").Replace("name=\"id\"", "name=\"code\"");
        var plan = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024).Value!;
        var item = plan.Children.Single();
        var result = plan.Assess($"<items>{Long}<item code='0'/>{Long}</items>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var states = result.Value!.Elements.Where(e => ReferenceEquals(e.Declaration, item)).ToArray();
        Assert.Equal(new[] { "Long", "Short", "Long" }, states.Select(e => e.GoverningType.Name));
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(
            "<items xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'><item code='0' xsi:type='Short'/></items>").Outcome);
    }

    /// <summary>Checks a separate effective type and value path for each sibling.</summary>
    [Fact]
    public void Siblings()
    {
        const string uri = "https://example.test/entry.xsd";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var catalog = new Dictionary<string, string> { [uri] = Schema };
        using var session = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value!;
        using var result = session.Assess($"<items>{Short}{Long}{Short}</items>",
            new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0)).Value!;
        Assert.Equal("", result.ReadAttribute([0], "", "id").StringValue);
        Assert.Equal("3.5", result.ReadAttribute([1], "", "price").DecimalValue.ToInvariantString(256));
        Assert.Equal(" Book ", result.ReadElementItems([1, 0]).Single().StringValue);
        Assert.Equal(2, (int)result.ReadAttribute([2], "", "quantity").IntegerValue);
    }

    /// <summary>Checks capacity, finite maxima and unsupported tests.</summary>
    [Fact]
    public void Limits()
    {
        var full = string.Concat(Enumerable.Repeat(Short + Long, 8));
        foreach (var max in new[] { "16", "unbounded" })
        {
            var plan = NativeDecimalSchema.Compile(Schema.Replace("unbounded", max), new(256, 256), default, 1024).Value!;
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<items>{full}</items>").Outcome);
            Assert.Equal(max == "16" ? NativeOutcome.Invalid : NativeOutcome.Unsupported,
                plan.Assess($"<items>{full}{Short}</items>").Outcome);
        }
        foreach (var test in new[] { "@price", "not(@id)", "@id = 1" })
            Assert.Equal(NativeOutcome.Unsupported,
                NativeDecimalSchema.Compile(Schema.Replace("@id", test), new(256, 256), default, 1024).Outcome);
    }

    /// <summary>Checks nested selection, malformed branches and the maximum description count.</summary>
    [Fact]
    public void DirectOrder()
    {
        var schema = OrderSchema();
        static string Order(string rows) =>
            $"<order><contact>A</contact><items>{rows}</items><tax>1</tax><bill>2</bill><currency>B</currency></order>";
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Order(Short + Long)).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Order(Short + "<item/>")).Outcome);
        var full = string.Concat(Enumerable.Repeat(Long, 16));
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Order(full)).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(Order(full + Long)).Outcome);
        var pair = NativeDecimalSchema.Compile(schema.Replace("unbounded", "2"), new(256, 256), default, 1024);
        Assert.Equal(NativeOutcome.Invalid, pair.Value!.Assess(Order(Long + Short + Long)).Outcome);
    }

    private static string OrderSchema() => Schema.Replace("""<xs:element name="items" type="List"/>""", """
            <xs:element name="order" type="Order"/>
            <xs:simpleType name="Contact"><xs:restriction base="xs:string"/></xs:simpleType>
            <xs:complexType name="Order"><xs:sequence>
              <xs:element name="contact" type="Contact"/>
              <xs:element name="items" type="List"/>
              <xs:element name="tax" type="Price"/>
              <xs:element name="bill" type="Price"/>
              <xs:element name="currency" type="xs:string"/>
            </xs:sequence></xs:complexType>
            """);

    /// <summary>Checks combined branch selection and the maximum number of order values.</summary>
    [Fact]
    public void BuyerAndItems()
    {
        var schema = BuyerSchema();
        static string Order(string buyer, string rows) =>
            $"<order><buyer>{buyer}</buyer><contact>A</contact><items>{rows}</items><tax>1</tax><bill>2</bill><currency>B</currency></order>";
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        const string names = "<first>A</first><middle>B</middle><last>C</last>";
        var full = string.Concat(Enumerable.Repeat(Long, 16));
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Order(names, full)).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(Order(names, full + Long)).Outcome);
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Order("<company/>", Short + Long)).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Order(names + "<company/>", Short)).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Order(names, "<item/>")).Outcome);
    }

    private static string BuyerSchema() => OrderSchema().Replace("<xs:element name=\"contact\"", """
            <xs:element name="buyer" type="Buyer"/>
            <xs:element name="contact"
            """).Replace("</xs:schema>", """
            <xs:complexType name="Buyer"><xs:choice>
              <xs:sequence>
                <xs:element name="first" type="xs:string"/>
                <xs:element name="middle" type="xs:string" minOccurs="0"/>
                <xs:element name="last" type="xs:string"/>
              </xs:sequence>
              <xs:element name="company" type="xs:string"/>
            </xs:choice></xs:complexType></xs:schema>
            """);

    /// <summary>Validates two independent addresses at the full order capacity.</summary>
    [Fact]
    public void AddressPair()
    {
        var schema = AddressSchema();
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        const string address = "<line>A</line><extra>B</extra><city>ABC</city><zip>123</zip><state>DEF</state><country>XYZ</country>";
        var order = "<order><buyer><first>A</first><middle>B</middle><last>C</last></buyer>" +
            $"<billing>{address}</billing><shipping>{address}</shipping><contact>A</contact><items>" +
            string.Concat(Enumerable.Repeat(Long, 16)) + "</items><tax>1</tax><bill>2</bill><currency>B</currency></order>";
        Assert.Equal(NativeOutcome.Valid, plan.Assess(order).Outcome);
        Assert.Equal(NativeOutcome.Valid, plan.Assess(order.Replace(address, "")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(order.Replace($"<shipping>{address}</shipping>", "")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(order.Replace("<shipping>", "<shipping><city>AB</city>")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(order.Replace("ABC", "AB")).Outcome);
    }

    private static string AddressSchema() => BuyerSchema().Replace("<xs:element name=\"contact\"", """
            <xs:element name="billing" type="Address"/>
            <xs:element name="shipping" type="Address"/>
            <xs:element name="contact"
            """).Replace("</xs:schema>", """
            <xs:simpleType name="Location"><xs:restriction base="xs:string">
              <xs:minLength value="3"/>
            </xs:restriction></xs:simpleType>
            <xs:complexType name="Address"><xs:sequence>
              <xs:element name="line" type="xs:string" minOccurs="0"/>
              <xs:element name="extra" type="xs:string" minOccurs="0"/>
              <xs:element name="city" type="Location" minOccurs="0"/>
              <xs:element name="zip" type="Location" minOccurs="0"/>
              <xs:element name="state" type="Location" minOccurs="0"/>
              <xs:element name="country" type="Location" minOccurs="0"/>
            </xs:sequence></xs:complexType></xs:schema>
            """);

    /// <summary>Preserves the empty base and refuses to discard inherited constraints.</summary>
    [Fact]
    public void OrderExtension()
    {
        var schema = ExtendedOrderSchema();
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        Assert.Equal("Rules", plan.Root.Type.DerivationBase!.Name);
        Assert.True(plan.Root.Type.DerivationBase.EmptyContent);
        var order = $"<order><buyer><company/></buyer><billing/><shipping/><contact>A</contact><items>{Long}</items>" +
            "<tax>1</tax><bill>2</bill><currency>B</currency></order>";
        Assert.Equal(NativeOutcome.Valid, plan.Assess(order).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(order.Replace("<billing/>", "")).Outcome);
        var constrained = schema.Replace("""<xs:complexType name="Rules"/>""", """
            <xs:complexType name="Rules"><xs:assert test="false()"/></xs:complexType>
            """);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(constrained, new(256, 256), default, 1024).Outcome);
    }

    private static string ExtendedOrderSchema()
    {
        var schema = AddressSchema().Replace("""<xs:complexType name="Order"><xs:sequence>""", """
            <xs:complexType name="Rules"/>
            <xs:complexType name="Order"><xs:complexContent><xs:extension base="Rules"><xs:sequence>
            """);
        var end = schema.IndexOf("</xs:sequence>", schema.IndexOf("name=\"currency\"", StringComparison.Ordinal),
            StringComparison.Ordinal) + "</xs:sequence>".Length;
        return schema.Insert(end, "</xs:extension></xs:complexContent>");
    }

    /// <summary>Checks an inherited conditional on renamed fields after ordinary validation.</summary>
    [Fact]
    public void InheritedAddressRule()
    {
        var schema = ExtendedOrderSchema().Replace("""<xs:complexType name="Rules"/>""", """
            <xs:complexType name="Rules">
              <xs:assert test="if (billing/* and not(shipping/*)) then (billing[line and city and country])
                else if (shipping/* and not(billing/*)) then (shipping[line and city and country])
                else if (shipping/* and billing/*) then (billing[line and city and country] and shipping[line and city and country])
                else true()"/>
            </xs:complexType>
            """);
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        Assert.Single(plan.StructuralAssertions);
        const string complete = "<line/><city>ABC</city><country>XYZ</country>";
        foreach (var billing in new[] { "", complete, "<city>ABC</city>" })
        foreach (var shipping in new[] { "", complete, "<line/>" })
        {
            var order = $"<order><buyer><company/></buyer><billing>{billing}</billing><shipping>{shipping}</shipping>" +
                $"<contact>A</contact><items>{Long}</items><tax>1</tax><bill>2</bill><currency>B</currency></order>";
            var valid = (billing is "" or complete) && (shipping is "" or complete);
            Assert.Equal(valid ? NativeOutcome.Valid : NativeOutcome.Invalid, plan.Assess(order).Outcome);
        }
        var changed = schema.Replace("else true()", "else false()");
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(changed, new(256, 256), default, 1024).Outcome);
    }

    /// <summary>Checks exact sums, omitted prices, quantity independence and each assertion separately.</summary>
    [Fact]
    public void InheritedAmounts()
    {
        const string tax = """<xs:assert test="tax = sum(items/item/@price) * 0.1"/>""";
        const string bill = """<xs:assert test="bill = sum(items/item/@price) + tax"/>""";
        static NativeDecimalSchema Compile(string rules)
        {
            var schema = ExtendedOrderSchema().Replace("""<xs:complexType name="Rules"/>""",
                $"<xs:complexType name='Rules'>{rules}</xs:complexType>");
            var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
            Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
            return result.Value!;
        }
        static string Order(string rows, string duty, string amount) =>
            $"<order><buyer><company/></buyer><billing/><shipping/><contact>A</contact><items>{rows}</items>" +
            $"<tax>{duty}</tax><bill>{amount}</bill><currency>B</currency></order>";
        var both = Compile(tax + bill);
        const string items = "<item id='x' quantity='7' price='0.001'/>" + Long;
        Assert.Equal(NativeOutcome.Valid, both.Assess(Order(items, "0.3501", "3.8511")).Outcome);
        Assert.Equal(NativeOutcome.Valid, both.Assess(Order(Short, "0", "0")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, both.Assess(Order(items, "0.35", "3.851")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, both.Assess(Order(items, "0.3501", "3.851")).Outcome);
        Assert.Equal(NativeOutcome.Valid, Compile(tax).Assess(Order(items, "0.3501", "0")).Outcome);
        Assert.Equal(NativeOutcome.Valid, Compile(bill).Assess(Order(items, "1", "4.501")).Outcome);
        Assert.Equal(NativeOutcome.Valid, both.Assess(Order("<item id='x' price='1234567890123456789012345678901'/>",
            "123456789012345678901234567890.1", "1358024679135802467913580246791.1")).Outcome);
    }
}
