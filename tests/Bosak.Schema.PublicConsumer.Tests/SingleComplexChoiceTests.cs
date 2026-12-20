// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check required complex choices and qualified attribute uses.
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

/// <summary>Checks expanded attribute names on a single complex choice branch.</summary>
public sealed class SingleComplexChoiceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Body = """
        <xs:attribute ref="p:number" use="required"/>
        <xs:attributeGroup ref="p:details"/>
        """;

    private static string Schema(bool named) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:p"
                   xmlns:p="urn:p" elementFormDefault="qualified">
          <xs:attribute name="number" type="xs:integer"/>
          <xs:attribute name="size" type="xs:integer"/>
          <xs:attributeGroup name="details"><xs:attribute ref="p:size"/></xs:attributeGroup>
          {(named ? $"<xs:complexType name='Row'>{Body}</xs:complexType>" : "")}
          <xs:element name="root"><xs:complexType>
            <xs:choice>
              {(named ? "<xs:element name='row' type='p:Row'/>" :
                  $"<xs:element name='row'><xs:complexType>{Body}</xs:complexType></xs:element>")}
            </xs:choice>
            <xs:attribute ref="p:number"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Preserves separate uses of one declaration on root and child.</summary>
    /// <param name="named">Whether to reference a named child type.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadQualifiedAttributes(bool named)
    {
        using var scalar = NativeSchemaSession.Create(Schema(named), Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema(named), Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<root xmlns='urn:p' xmlns:p='urn:p' p:number='3'><row p:number='+004' p:size='7'/></root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(3, (int)b.ReadAttribute([], "urn:p", "number").IntegerValue);
        Assert.Equal(4, (int)b.ReadAttribute([0], "urn:p", "number").IntegerValue);
        Assert.Equal(7, (int)b.ReadAttribute([0], "urn:p", "size").IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Requires one matching child and validates attributes in the correct scope.</summary>
    /// <param name="content">Invalid root content.</param>
    [Theory]
    [InlineData("")]
    [InlineData("<row/>")]
    [InlineData("<row number='4'/>")]
    [InlineData("<row p:number='4' size='7'/>")]
    [InlineData("<row p:number='4' p:size='bad'/>")]
    [InlineData("<other p:number='4'/>")]
    [InlineData("<row p:number='4'/><row p:number='5'/>")]
    [InlineData("<row p:number='4'>text</row>")]
    public void InvalidContent(string content)
    {
        using var scalar = NativeSchemaSession.Create(Schema(false), Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema(false), Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<root xmlns='urn:p' xmlns:p='urn:p' p:number='1'>{content}</root>";
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
    }

    /// <summary>Excludes optional and repeated complex branches.</summary>
    /// <param name="rule">Occurrence override.</param>
    [Theory]
    [InlineData("minOccurs='0'")]
    [InlineData("maxOccurs='2'")]
    public void UnsupportedOccurrences(string rule)
    {
        var schema = Schema(true).Replace("name='row'", $"name='row' {rule}");
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
