// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Check a single floating alternative and fallback in both public sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks a single floating-point alternative and its declared fallback.</summary>
public sealed class SingleFloatingAlternativeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:t" xmlns:t="urn:t">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="value" type="t:Base" maxOccurs="5">
              <xs:alternative test="@type='numeric'" type="t:Number"/>
            </xs:element>
          </xs:sequence></xs:complexType></xs:element>
          <xs:complexType name="Base"><xs:simpleContent><xs:extension base="xs:anySimpleType">
            <xs:attribute name="type" type="xs:string"/>
          </xs:extension></xs:simpleContent></xs:complexType>
          <xs:complexType name="Number"><xs:simpleContent><xs:restriction base="t:Base">
            <xs:simpleType><xs:restriction base="xs:float"/></xs:simpleType>
          </xs:restriction></xs:simpleContent></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks selected values, lexical fallback and exported content in both sessions.</summary>
    /// <param name="single">Whether the numeric branch selects single precision.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadValues(bool single)
    {
        var schema = single ? Schema : Schema.Replace("xs:float", "xs:double");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<t:root xmlns:t='urn:t'><value type='numeric'>1.5</value>" +
            "<value type='Numeric'>other</value><value>plain</value></t:root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        foreach (var value in new[] { a.ReadScalarItems(0).Single(), b.ReadElementItems([0]).Single() })
        {
            Assert.Equal(single ? NativeScalarKind.Float : NativeScalarKind.Double, value.Kind);
            if (single) Assert.Equal(1.5f, value.FloatValue);
            else Assert.Equal(1.5, value.DoubleValue);
        }
        Assert.Equal("other", b.ReadElement([1]).StringValue);
        Assert.Equal("plain", b.ReadElement([2]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks malformed selected content and exact selector equality.</summary>
    /// <param name="label">Lexical selector value.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("numeric", NativeSchemaOutcome.Invalid)]
    [InlineData("numeric ", NativeSchemaOutcome.Valid)]
    [InlineData("other", NativeSchemaOutcome.Valid)]
    public void SelectEachOccurrence(string label, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = $"<t:root xmlns:t='urn:t'><value>ok</value><value type='{label}'>INVALID</value></t:root>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks that selector and derivation constraints still apply.</summary>
    /// <param name="before">Original schema fragment.</param>
    /// <param name="after">Unsupported replacement.</param>
    [Theory]
    [InlineData("@type=", "@other=")]
    [InlineData("xs:float", "xs:integer")]
    public void Refuse(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
