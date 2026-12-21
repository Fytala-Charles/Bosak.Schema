// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check required child counts and ordered attribute suffixes.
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

/// <summary>Checks declared counts and increasing suffixes in both assessment sessions.</summary>
public sealed class OrderedAttributeSuffixTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType>
            <xs:sequence><xs:element name="item" type="Row" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="size" type="xs:nonNegativeInteger" use="required"/>
            <xs:assert test="@size eq count(./item)"/>
            <xs:assert test="every $v in item[position() lt last()] satisfies
                number($v/@key/substring-after(.,'val')) lt number($v/following-sibling::item[1]/@key/substring-after(.,'val'))"/>
          </xs:complexType></xs:element>
          <xs:complexType name="Row"><xs:simpleContent><xs:extension base="Even">
            <xs:attribute name="key" type="Label" use="required"/>
          </xs:extension></xs:simpleContent></xs:complexType>
          <xs:simpleType name="Even"><xs:restriction base="xs:positiveInteger">
            <xs:assertion test="$value mod 2 = 0"/>
          </xs:restriction></xs:simpleType>
          <xs:simpleType name="Label"><xs:restriction base="xs:string">
            <xs:pattern value="val[1-9][0-9]*"/><xs:maxLength value="20"/>
          </xs:restriction></xs:simpleType>
        </xs:schema>
        """;

    /// <summary>Checks counts, numeric ordering, facets and the assessment limit.</summary>
    /// <param name="count">Declared count.</param>
    /// <param name="keys">Suffix values.</param>
    /// <param name="value">Item text.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("+01", "9", "2", NativeSchemaOutcome.Valid)]
    [InlineData("2", "2 10", "4", NativeSchemaOutcome.Valid)]
    [InlineData("2", "10 2", "4", NativeSchemaOutcome.Invalid)]
    [InlineData("2", "2 2", "4", NativeSchemaOutcome.Invalid)]
    [InlineData("2", "9007199254740992 9007199254740993", "2", NativeSchemaOutcome.Invalid)]
    [InlineData("3", "1 2", "4", NativeSchemaOutcome.Invalid)]
    [InlineData("1", "1", "3", NativeSchemaOutcome.Invalid)]
    [InlineData("1", "1", "0", NativeSchemaOutcome.Invalid)]
    [InlineData("1", "01", "2", NativeSchemaOutcome.Invalid)]
    [InlineData("17", "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17", "2", NativeSchemaOutcome.Unsupported)]
    public void Assess(string count, string keys, string value, NativeSchemaOutcome expected)
    {
        var schema = Schema;
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        var xml = ($"<root size='{count}'>" +
            string.Concat(keys.Split(' ').Select(key => $"<item key='val{key}'>{value}</item>")) + "</root>");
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
    [InlineData("@size", "@wrong", NativeSchemaOutcome.Unsupported)]
    [InlineData("$v/@", "$w/@", NativeSchemaOutcome.Unsupported)]
    [InlineData("::item", "::other", NativeSchemaOutcome.Unsupported)]
    [InlineData("@key", "@other", NativeSchemaOutcome.Unsupported)]
    [InlineData("use=\"required\"", "use=\"optional\"", NativeSchemaOutcome.Unsupported)]
    public void SchemaBoundaries(string before, string after, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(expected, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(expected, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
