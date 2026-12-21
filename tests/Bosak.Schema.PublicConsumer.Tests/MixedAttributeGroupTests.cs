// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check mixed text and nested attribute groups without element particles.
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

/// <summary>Checks mixed roots with no element particles.</summary>
public sealed class MixedAttributeGroupTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:attribute name="label" type="xs:string"/>
          <xs:attributeGroup name="numbers"><xs:attribute name="score" type="Score" use="required"/></xs:attributeGroup>
          <xs:attributeGroup name="all"><xs:attribute ref="label"/><xs:attributeGroup ref="numbers"/></xs:attributeGroup>
          <xs:simpleType name="Score"><xs:restriction base="xs:positiveInteger">
            <xs:maxExclusive value="100"/>
          </xs:restriction></xs:simpleType>
          <xs:element name="entry"><xs:complexType mixed="true"><xs:attributeGroup ref="all"/></xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Preserves the original nodes and lexical forms while assessing typed attributes.</summary>
    /// <param name="text">Mixed content.</param>
    /// <param name="value">Expected string value.</param>
    [Theory]
    [InlineData("", "")]
    [InlineData(" a<!--keep--> b ", " a b ")]
    [InlineData("a<?p ok?>b", "ab")]
    public void TextAndAttributes(string text, string value)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<entry label=' a ' score='+099'>{text}</entry>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(value, b.ReadElement([]).StringValue);
        Assert.Equal(99, (int)b.ReadAttribute([], "", "score").IntegerValue);
        Assert.Equal(" a ", b.ReadAttribute([], "", "label").StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Rejects invalid attributes and any element child.</summary>
    /// <param name="xml">Invalid instance.</param>
    [Theory]
    [InlineData("<entry/>")]
    [InlineData("<entry score='0'>a</entry>")]
    [InlineData("<entry score='100'/>")]
    [InlineData("<entry score='bad'/>")]
    [InlineData("<entry score='1' extra='v'/>")]
    [InlineData("<entry score='1'>a<marker/>b</entry>")]
    public void Invalid(string xml)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
    }
}
