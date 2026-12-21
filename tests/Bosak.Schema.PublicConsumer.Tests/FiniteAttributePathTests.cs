// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check finite attribute paths in both public sessions.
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

/// <summary>Checks finite absolute and relative attribute counts in both assessment sessions.</summary>
public sealed class FiniteAttributePathTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="row" maxOccurs="4"><xs:complexType>
              <xs:attribute name="key" type="xs:string"/>
            </xs:complexType></xs:element>
          </xs:sequence><xs:assert test="EXPR"/></xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks path context, empty strings, exact counts and child validation.</summary>
    /// <param name="test">Assertion expression.</param>
    /// <param name="items">Content of the root.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("count(.//@key) eq 0", "<row/>", NativeSchemaOutcome.Valid)]
    [InlineData("count(.//@key) eq 0", "<row key=''/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(.//@key) eq 1", "<row key=''/>", NativeSchemaOutcome.Valid)]
    [InlineData("count(.//@key) eq 1", "<row/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(//@key) eq 0", "<row/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(//@key) eq 1", "<row key='a'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(.//@key) eq 1", "<other key='a'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(.//@key) eq 1", "<row/><row key='b'/>", NativeSchemaOutcome.Valid)]
    [InlineData("count(.//@key) eq 1", "<row key='a'/><row key='b'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("count(.//@key) eq 1", "<row/><row/><row/><row key='a'/>", NativeSchemaOutcome.Valid)]
    [InlineData("count(.//@key) eq 0", "<row/><row/><row/><row/><row/>", NativeSchemaOutcome.Invalid)]
    public void Assess(string test, string items, NativeSchemaOutcome expected)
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
