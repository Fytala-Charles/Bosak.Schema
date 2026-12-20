// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check attribute groups and required string extensions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks inherited attributes, implicit values and required string sequence extensions.</summary>
public sealed class GroupExtensionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="doc"><xs:complexType><xs:sequence>
            <xs:element name="item" type="Derived"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:attribute name="note" type="xs:integer"/>
          <xs:attributeGroup name="extras">
            <xs:attribute name="note"/>
            <xs:attribute name="value" type="xs:int"/>
            <xs:attribute name="code" type="xs:int" fixed="37"/>
          </xs:attributeGroup>
          <xs:complexType name="Derived"><xs:complexContent><xs:extension base="Base">
            <xs:attributeGroup ref="extras"/>
          </xs:extension></xs:complexContent></xs:complexType>
          <xs:complexType name="Base"><xs:attribute name="unit" type="xs:string"/></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Reads untyped local text independently of the global integer of the same name.</summary>
    /// <param name="code">Optional supplied fixed integer.</param>
    [Theory]
    [InlineData("")]
    [InlineData("code='+0037'")]
    public void Values(string code)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<doc><item unit='USD' note=' raw ' value='-42' {code}/></doc>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(4, a.DescendantAttributeCount);
        Assert.Equal("USD", a.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal(" raw ", a.ReadDescendantAttribute(1).Value.StringValue);
        Assert.Equal(-42, (int)a.ReadDescendantAttribute(2).Value.IntegerValue);
        Assert.Equal(37, (int)a.ReadDescendantAttribute(3).Value.IntegerValue);
        Assert.Equal("USD", b.ReadAttribute([0], "", "unit").StringValue);
        Assert.Equal(" raw ", b.ReadAttribute([0], "", "note").StringValue);
        Assert.Equal(37, (int)b.ReadAttribute([0], "", "code").IntegerValue);
        var expected = XElement.Parse(xml);
        if (code.Length == 0) expected.Element("item")!.SetAttributeValue("code", "37");
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(b.ExportXml())));
    }

    /// <summary>Rejects malformed, unknown and conflicting attributes.</summary>
    /// <param name="attributes">Supplied attributes.</param>
    [Theory]
    [InlineData("code='38'")]
    [InlineData("code='bad'")]
    [InlineData("value='2147483648'")]
    [InlineData("extra='x'")]
    [InlineData("xmlns:p='urn:t' p:code='37'")]
    public void Reject(string attributes)
    {
        using var a = NativeSchemaSession.Create(Schema, Options).Value!;
        using var b = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = $"<doc><item {attributes}/></doc>";
        Assert.Equal(NativeSchemaOutcome.Invalid, a.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, b.Assess(xml, Context).Outcome);
    }

    /// <summary>Rejects a group-local use that duplicates the inherited name.</summary>
    [Fact]
    public void Duplicate()
    {
        var schema = Schema.Replace("name=\"unit\"", "name=\"note\"");
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }

    /// <summary>Checks every required inherited child before the extension child.</summary>
    [Fact]
    public void StringRow()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="row" type="Extended"/>
              <xs:complexType name="Extended"><xs:complexContent><xs:extension base="Base">
                <xs:sequence><xs:element name="d" type="xs:string"/></xs:sequence>
              </xs:extension></xs:complexContent></xs:complexType>
              <xs:complexType name="Base"><xs:sequence>
                <xs:element name="a" type="xs:string"/><xs:element name="b" type="xs:string"/>
                <xs:element name="c" type="xs:string"/>
              </xs:sequence></xs:complexType>
            </xs:schema>
            """;
        using var a = NativeSchemaSession.Create(schema, Options).Value!;
        using var b = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        const string xml = "<row><a/><b/><c/><d>end</d></row>";
        using var left = a.Assess(xml, Context).Value!;
        using var right = b.Assess(xml, Context).Value!;
        Assert.Equal("end", left.ReadScalar(3).StringValue);
        Assert.Equal("end", right.ReadElement([3]).StringValue);
        foreach (var bad in new[] { "<row><a/><b/><c/></row>", "<row><b/><a/><c/><d/></row>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, a.Assess(bad, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, b.Assess(bad, Context).Outcome);
        }
    }
}
