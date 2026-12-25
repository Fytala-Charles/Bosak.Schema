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
}
