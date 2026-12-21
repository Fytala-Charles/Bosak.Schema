// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check paired simple-content assertions and inherited integer attributes.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks string containment and inherited attribute presence in both sessions.</summary>
public sealed class SimpleContentAssertionPairTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="A"><xs:complexType><xs:simpleContent><xs:restriction base="B">
            <xs:assertion test="contains($value, 'Element')"/>
            <xs:assert test="@a"/>
          </xs:restriction></xs:simpleContent></xs:complexType></xs:element>
          <xs:complexType name="B"><xs:simpleContent><xs:extension base="xs:string">
            <xs:attribute name="a" type="xs:int"/>
          </xs:extension></xs:simpleContent></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks typed values and preservation of the supplied lexical form.</summary>
    [Fact]
    public void ReadValues()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<A a='+015'> An Element A </A>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(15, (int)a.ReadAttribute(0).Value.IntegerValue);
        Assert.Equal(15, (int)b.ReadAttribute([], "", "a").IntegerValue);
        Assert.Equal(" An Element A ", b.ReadElement([]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks the value and presence assertions independently of integer validation.</summary>
    /// <param name="xml">Supplied document.</param>
    /// <param name="expected">Expected validity.</param>
    [Theory]
    [InlineData("<A a='0'>Element</A>", NativeSchemaOutcome.Valid)]
    [InlineData("<A a='-1'>An Element</A>", NativeSchemaOutcome.Valid)]
    [InlineData("<A a='1'>Ele<!--gap-->ment</A>", NativeSchemaOutcome.Valid)]
    [InlineData("<A>Element</A>", NativeSchemaOutcome.Invalid)]
    [InlineData("<A a='1'>element</A>", NativeSchemaOutcome.Invalid)]
    [InlineData("<A a='1'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<A a='bad'>Element</A>", NativeSchemaOutcome.Invalid)]
    [InlineData("<A a='2147483648'>Element</A>", NativeSchemaOutcome.Invalid)]
    [InlineData("<A a='1' b='1'>Element</A>", NativeSchemaOutcome.Invalid)]
    [InlineData("<A a='1'><Element/></A>", NativeSchemaOutcome.Invalid)]
    public void Assess(string xml, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks that unsupported assertion pairs fail at compilation.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("@a", "@other")]
    [InlineData("@a", "not(@a)")]
    [InlineData("contains", "starts-with")]
    [InlineData("$value", ".")]
    [InlineData("'Element'", "$value")]
    [InlineData("xs:int", "xs:integer")]
    [InlineData("name=\"a\"", "name=\"a\" use=\"required\"")]
    [InlineData("name=\"a\"", "name=\"a\" default=\"2\"")]
    public void Refuse(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
