// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check recursive attribute path assertions in both public sessions.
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

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks recursive attribute counts in both assessment sessions.</summary>
public sealed class RecursiveAttributePathTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root" type="Tree"/>
          <xs:complexType name="Tree"><xs:sequence>
            <xs:element name="leaf" type="Leaf" minOccurs="0" maxOccurs="unbounded"/>
            <xs:element name="branch" type="Branch" minOccurs="0" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Leaf"><xs:sequence>
            <xs:element name="down" type="Tree" minOccurs="0" maxOccurs="unbounded"/>
          </xs:sequence><xs:attribute name="key" type="xs:string"/></xs:complexType>
          <xs:complexType name="Branch"><xs:sequence>
            <xs:element name="next" type="Tree" minOccurs="0" maxOccurs="unbounded"/>
          </xs:sequence><xs:attribute name="note" type="xs:string"/>
          <xs:assert test="EXPR"/></xs:complexType>
        </xs:schema>
        """;

    private const string One = "<branch note='b'><next><leaf key=''/></next></branch>";
    private const string Relative = "count(.//@key) eq 1";
    private const string Absolute = "count(//@key) eq 1";

    /// <summary>Checks assertion scope, recursive edges and sequence order.</summary>
    /// <param name="test">Assertion expression.</param>
    /// <param name="items">Root content.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData(Absolute, "", NativeSchemaOutcome.Valid)]
    [InlineData(Absolute, "<leaf key='a'/>", NativeSchemaOutcome.Valid)]
    [InlineData(Absolute, One, NativeSchemaOutcome.Invalid)]
    [InlineData("count(//@key) eq 0", "<branch/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(.//@key) eq 0", "<leaf key='a'/><branch/>", NativeSchemaOutcome.Valid)]
    [InlineData(Relative, One + One, NativeSchemaOutcome.Valid)]
    [InlineData(Relative, One + "<branch/>", NativeSchemaOutcome.Invalid)]
    [InlineData(Relative, "<leaf key='a'><down>" + One + "</down></leaf>", NativeSchemaOutcome.Valid)]
    [InlineData(Relative, "<leaf key='a'/><branch/>", NativeSchemaOutcome.Invalid)]
    [InlineData(Relative, "<branch><next>" + One + "</next></branch>", NativeSchemaOutcome.Valid)]
    [InlineData(Relative, "<branch><next><leaf key='a'/><leaf key='a'/></next></branch>", NativeSchemaOutcome.Invalid)]
    [InlineData(Relative, One + "<leaf/>", NativeSchemaOutcome.Invalid)]
    [InlineData(Relative, "<leaf note='bad'/>", NativeSchemaOutcome.Invalid)]
    public void Assess(string test, string items, NativeSchemaOutcome expected) => CheckTree(test, items, expected);

    /// <summary>Checks the shared element limit across deep and wide trees.</summary>
    [Fact]
    public void Capacity()
    {
        var wide = string.Concat(Enumerable.Repeat("<leaf/>", 15));
        var deep = "<leaf/>";
        for (var i = 0; i < 7; i++) deep = $"<leaf><down>{deep}</down></leaf>";
        CheckTree(Relative, wide, NativeSchemaOutcome.Valid);
        CheckTree(Relative, wide + "<leaf/>", NativeSchemaOutcome.Unsupported);
        CheckTree(Relative, deep, NativeSchemaOutcome.Valid);
        CheckTree(Relative, $"<leaf><down>{deep}</down></leaf>", NativeSchemaOutcome.Unsupported);
    }

    private static void CheckTree(string test, string items, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace("EXPR", test);
        var left = NativeSchemaSession.Create(schema, Options);
        var right = NativeSchemaNodeDataSession.Create(schema, Options);
        using var scalar = left.Value;
        using var node = right.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, left.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, right.Outcome);
        var xml = $"<root>{items}</root>";
        var a = scalar!.Assess(xml, Context);
        var b = node!.Assess(xml, Context);
        using var first = a.Value;
        using var second = b.Value;
        Assert.Equal(expected, a.Outcome);
        Assert.Equal(expected, b.Outcome);
    }

    /// <summary>Checks declaration binding and grammar limits.</summary>
    /// <param name="test">Expression outside the profile.</param>
    [Theory]
    [InlineData("count(.//@other) eq 0")]
    [InlineData("count(//@other) eq 1")]
    [InlineData("count(.//@key) eq 2")]
    [InlineData("count(.//@*) eq 1")]
    [InlineData("count(.//@key) eq 1 or true()")]
    public void Unsupported(string test)
    {
        var schema = Schema.Replace("EXPR", test);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
