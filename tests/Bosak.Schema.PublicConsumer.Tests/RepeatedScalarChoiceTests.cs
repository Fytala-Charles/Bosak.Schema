// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check repeated scalar choices with global substitutions and local integers.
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

/// <summary>Checks repeated substitutions and local scalar particles in both sessions.</summary>
public sealed class RepeatedScalarChoiceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 2048, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="foo"
                   xmlns="foo" elementFormDefault="qualified">
          <xs:element name="e1" type="xs:boolean"/>
          <xs:element name="foo" substitutionGroup="e1" type="xs:boolean"/>
          <xs:element name="root" type="B"/>
          <xs:complexType name="B"><xs:choice maxOccurs="1000">
            <xs:element ref="e1"/><xs:element name="foo" type="xs:int" form="unqualified"/>
          </xs:choice></xs:complexType>
        </xs:schema>
        """;

    private static string Document(string content) => $"<p:root xmlns:p='foo'>{content}</p:root>";

    /// <summary>Checks actual types, order, repeated members and lexical preservation.</summary>
    [Fact]
    public void ReadOrderedValues()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = Document("<p:foo>true</p:foo><foo>+0123</foo><!--keep--><p:e1>0</p:e1><p:foo>1</p:foo><p:foo>false</p:foo>");
        using var a = scalar.Assess(xml, Context).Value!;
        using var b = node.Assess(xml, Context).Value!;
        Assert.Equal(5, a.ScalarCount);
        Assert.True(a.ReadScalar(0).BooleanValue);
        Assert.Equal(123, (int)a.ReadScalar(1).IntegerValue);
        Assert.False(a.ReadScalar(2).BooleanValue);
        Assert.True(b.ReadElement([3]).BooleanValue);
        Assert.False(b.ReadElement([4]).BooleanValue);
        Assert.Equal(123, (int)b.ReadElement([1]).IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks whole-choice occurrence limits and late invalid values.</summary>
    /// <param name="count">Number of initial local integers.</param>
    /// <param name="tail">Additional content.</param>
    /// <param name="expected">Expected assessment status.</param>
    [Theory]
    [InlineData(0, "", NativeSchemaOutcome.Invalid)]
    [InlineData(0, "<p:foo>true</p:foo>", NativeSchemaOutcome.Valid)]
    [InlineData(1, "<p:foo>123</p:foo>", NativeSchemaOutcome.Invalid)]
    [InlineData(1, "<foo>true</foo>", NativeSchemaOutcome.Invalid)]
    [InlineData(1, "<other/>", NativeSchemaOutcome.Invalid)]
    [InlineData(999, "<p:foo>1</p:foo>", NativeSchemaOutcome.Unsupported)]
    [InlineData(1000, "<p:foo>1</p:foo>", NativeSchemaOutcome.Unsupported)]
    public void Boundaries(int count, string tail, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = Document(string.Concat(Enumerable.Repeat("<foo>1</foo>", count)) + tail);
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks a finite maximum inside the document capacity.</summary>
    [Fact]
    public void CountAcrossBranches()
    {
        var schema = Schema.Replace("1000", "2");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        const string pair = "<foo>1</foo><p:foo>true</p:foo>";
        using var a = scalar.Assess(Document(pair), Context).Value;
        using var b = node.Assess(Document(pair), Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        var extra = Document(pair + "<p:e1>0</p:e1>");
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(extra, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(extra, Context).Outcome);
    }

    /// <summary>Checks the supplied coefficient budget independently of the particle count.</summary>
    [Fact]
    public void NumericBudget()
    {
        var options = new NativeSchemaSessionOptions(2, 2, 1024, 65536, 2, 256, 16, 256, 1024);
        using var scalar = NativeSchemaSession.Create(Schema, options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, options).Value!;
        var xml = Document("<p:foo>true</p:foo><foo>123</foo>");
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Assess(xml, Context).Outcome);
    }

    /// <summary>Checks excluded outer and branch repetitions.</summary>
    /// <param name="before">Original schema fragment.</param>
    /// <param name="after">Unsupported replacement.</param>
    [Theory]
    [InlineData("1000", "1001")]
    [InlineData("1000", "unbounded")]
    [InlineData("ref=\"e1\"", "ref=\"e1\" maxOccurs=\"2\"")]
    [InlineData("xs:int", "xs:string")]
    public void ExcludedShapes(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
