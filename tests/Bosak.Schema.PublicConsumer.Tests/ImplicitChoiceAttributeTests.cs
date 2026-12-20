// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check required and optional implicit attributes on complex choice owners.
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

/// <summary>Checks implicit choice attributes in both public sessions.</summary>
public sealed class ImplicitChoiceAttributeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:p="urn:p"
                   targetNamespace="urn:p" elementFormDefault="qualified">
          <xs:attribute name="global" type="xs:string"/>
          <xs:attributeGroup name="common">
            <xs:attribute name="code" use="required"/>
            <xs:attribute ref="p:global"/>
          </xs:attributeGroup>
          <xs:element name="root"><xs:complexType>
            <xs:choice><xs:element name="row"><xs:complexType>
              <xs:attribute name="code" form="qualified" use="required"/>
              <xs:attribute name="extra"/>
              <xs:attribute ref="p:global" use="required"/>
            </xs:complexType></xs:element></xs:choice>
            <xs:attributeGroup ref="p:common"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Preserves whitespace, empty values and independent owner paths.</summary>
    [Fact]
    public void ReadValues()
    {
        const string xml = """
            <root xmlns="urn:p" xmlns:p="urn:p" code=" 001 ">
              <row p:code="" extra=" a  b " p:global="ok"/>
            </root>
            """;
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(" 001 ", b.ReadAttribute([], "", "code").StringValue);
        Assert.Equal("", b.ReadAttribute([0], "urn:p", "code").StringValue);
        Assert.Equal(" a  b ", b.ReadAttribute([0], "", "extra").StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks required names on the declaring owner.</summary>
    /// <param name="root">Root attributes.</param>
    /// <param name="row">Child attributes.</param>
    [Theory]
    [InlineData("", "p:code='x' p:global='s'")]
    [InlineData("code='x'", "p:global='s'")]
    [InlineData("code='x'", "code='y' p:global='s'")]
    [InlineData("code='x' p:global='s'", "p:code='y'")]
    [InlineData("p:code='x'", "p:code='y' p:global='s'")]
    public void InvalidUses(string root, string row)
    {
        var xml = $"<root xmlns='urn:p' xmlns:p='urn:p' {root}><row {row}/></root>";
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
    }

    /// <summary>Does not extend implicit typing to unrelated groups or general sequences.</summary>
    /// <param name="sequence">Whether to change the compositor.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OutsideScope(bool sequence)
    {
        var schema = sequence ? Schema.Replace("xs:choice", "xs:sequence") :
            Schema.Replace("</xs:schema>", """
                <xs:attributeGroup name="unused"><xs:attribute name="other" use="required"/></xs:attributeGroup>
                </xs:schema>
                """);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
