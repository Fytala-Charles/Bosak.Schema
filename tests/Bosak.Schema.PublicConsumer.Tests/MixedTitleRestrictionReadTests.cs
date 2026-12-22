// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Verify mixed type defaults through both public sessions.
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

/// <summary>Checks anonymous default registration and mixed title readback.</summary>
public sealed class MixedTitleRestrictionReadTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:t" xmlns:t="urn:t">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="title" maxOccurs="5">
              <xs:alternative id="id1" test="@type='text'">
                <xs:complexType mixed="true"><xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="type" type="xs:string"/>
                </xs:restriction></xs:complexContent></xs:complexType>
              </xs:alternative>
              <xs:alternative id="id2" test="@type='number'">
                <xs:complexType mixed="true"><xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="type" type="xs:string"/>
                </xs:restriction></xs:complexContent></xs:complexType>
              </xs:alternative>
              <xs:alternative id="id4">
                <xs:complexType mixed="true" id="id3"><xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="type" type="xs:anySimpleType"/>
                </xs:restriction></xs:complexContent></xs:complexType>
              </xs:alternative>
            </xs:element>
          </xs:sequence></xs:complexType></xs:element>
          <xs:complexType name="Base" mixed="true"><xs:attribute name="type" type="xs:anySimpleType"/></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Reads both matched and default titles and preserves their original content.</summary>
    /// <param name="selector">Attribute fragment on the second title.</param>
    [Theory]
    [InlineData("")]
    [InlineData(" type='other'")]
    [InlineData(" type='Number'")]
    public void ReadDefault(string selector)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = $"<t:root xmlns:t='urn:t'><title type='number'>007</title><title{selector}>abc</title></t:root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("007", a.ReadScalar(0).StringValue);
        Assert.Equal("abc", a.ReadScalar(1).StringValue);
        Assert.Equal("007", b.ReadElement([0]).StringValue);
        Assert.Equal("abc", b.ReadElement([1]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }
}
