// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check strict ascending order and annotated integer assertion facets.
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

/// <summary>Checks adjacent integer ordering independently of per-item assertions.</summary>
public sealed class AscendingIntegerAssertionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:seq" targetNamespace="urn:seq">
          <xs:element name="root" type="t:Series"/>
          <xs:complexType name="Series">
            <xs:sequence>
              <xs:element name="value" maxOccurs="unbounded">
                <xs:simpleType><xs:restriction base="xs:positiveInteger">
                  <xs:assertion test="$value mod 2 = 0">
                    <xs:annotation><xs:documentation>Even</xs:documentation></xs:annotation>
                  </xs:assertion>
                </xs:restriction></xs:simpleType>
              </xs:element>
            </xs:sequence>
            <xs:assert test="every $v in value[position() lt last()] satisfies ($v lt $v/following-sibling::value[1])">
              <xs:annotation><xs:documentation>Increasing</xs:documentation></xs:annotation>
            </xs:assert>
          </xs:complexType>
        </xs:schema>
        """;

    private static string Document(string items) => $"<t:root xmlns:t='urn:seq'>{items}</t:root>";

    /// <summary>Checks numeric comparison, input order and original lexical spelling.</summary>
    [Fact]
    public void ReadValues()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = Document("<value>8</value><!--gap--><value>+010</value><value>12</value>");
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(10, (int)a.ReadScalar(1).IntegerValue);
        Assert.Equal(12, (int)b.ReadElement([2]).IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks order, parity, positivity, occurrence and resource bounds.</summary>
    /// <param name="maximum">Maximum occurrences.</param>
    /// <param name="items">Space-separated lexical values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("unbounded", "", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", "2", NativeSchemaOutcome.Valid)]
    [InlineData("unbounded", "2 4 6 8 10", NativeSchemaOutcome.Valid)]
    [InlineData("unbounded", "4 2", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", "2 4 8 6", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", "2 02", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", "2 3 4", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", "0 2", NativeSchemaOutcome.Invalid)]
    [InlineData("unbounded", "2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32", NativeSchemaOutcome.Valid)]
    [InlineData("unbounded", "2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32 34", NativeSchemaOutcome.Unsupported)]
    [InlineData("2", "8 10", NativeSchemaOutcome.Valid)]
    [InlineData("2", "2 4 6", NativeSchemaOutcome.Invalid)]
    [InlineData("2", "8 8", NativeSchemaOutcome.Invalid)]
    public void Cases(string maximum, string items, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace("unbounded", maximum);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        var xml = Document(string.Concat(items.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(item => $"<value>{item}</value>")));
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks binding, annotation validation and unsupported expressions.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData("$v lt", "$other lt", NativeSchemaOutcome.Unsupported)]
    [InlineData("$v/following", "$other/following", NativeSchemaOutcome.Unsupported)]
    [InlineData("::value", "::other", NativeSchemaOutcome.Unsupported)]
    [InlineData("::value[1]", "::value[2]", NativeSchemaOutcome.Unsupported)]
    [InlineData("in value", "in other", NativeSchemaOutcome.Unsupported)]
    [InlineData("<xs:assert test", "<xs:assert xpathDefaultNamespace='urn:seq' test", NativeSchemaOutcome.Unsupported)]
    [InlineData("<xs:annotation>", "<xs:annotation/><xs:annotation>", NativeSchemaOutcome.Invalid)]
    public void SchemaBoundaries(string before, string after, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(expected, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(expected, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
