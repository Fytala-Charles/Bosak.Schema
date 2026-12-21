// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check QName equality in repeated child assertions.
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

/// <summary>Checks QName assertion scope and child occurrence budgets in both sessions.</summary>
public sealed class QNameAttributeAssertionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:k="urn:outer">
          <xs:element name="Test"><xs:complexType><xs:sequence>
            <xs:element name="Rule" maxOccurs="unbounded"><xs:complexType>
              <xs:attribute name="name" type="xs:QName" use="required"/>
              <xs:assert xmlns:k="urn:expected" test="@name eq xs:QName('k:element')"/>
            </xs:complexType></xs:element>
          </xs:sequence></xs:complexType></xs:element>
        </xs:schema>
        """;
    private const string Rule = "<Rule name='p:element'/>";

    /// <summary>Checks aliases, lexical preservation and owner-specific typed values.</summary>
    /// <param name="maximum">Sequence particle maximum.</param>
    [Theory]
    [InlineData("2")]
    [InlineData("unbounded")]
    public void ReadValues(string maximum)
    {
        var schema = Schema.Replace("unbounded", maximum);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<Test xmlns:p='urn:expected'>" + Rule + "<Rule xmlns:q='urn:expected' name=' q:element '/></Test>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("element", a.ReadDescendantAttribute(1).Value.QNameValue.LocalName);
        Assert.Equal("urn:expected", b.ReadAttribute([1], "", "name").QNameValue.NamespaceUri);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks later failures and separates occurrence violations from capacity refusals.</summary>
    /// <param name="maximum">Sequence particle maximum.</param>
    /// <param name="count">Number of matching initial children.</param>
    /// <param name="tail">Additional content.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("unbounded", 0, "", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", 1, "<Rule name='p:other'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", 1, "<Rule xmlns:p='urn:other' name='p:element'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", 1, "<Rule name='k:element'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", 1, "<Rule/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", 1, "<Rule name='element'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", 16, "", NativeSchemaOutcome.Valid)]
    [InlineData("unbounded", 17, "", NativeSchemaOutcome.Unsupported)]
    [InlineData("16", 17, "", NativeSchemaOutcome.Invalid)]
    [InlineData("1", 2, "", NativeSchemaOutcome.Invalid)]
    public void Boundaries(string maximum, int count, string tail, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace("unbounded", maximum);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        var xml = "<Test xmlns:p='urn:expected'>" + string.Concat(Enumerable.Repeat(Rule, count)) + tail + "</Test>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks unsupported grammar, unresolved schema names and optional attributes.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("xs:QName(", "k:QName(")]
    [InlineData("k:element", "unknown:element")]
    [InlineData("@name", "@other")]
    [InlineData("required", "optional")]
    [InlineData(" eq ", " = ")]
    public void Refusals(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
