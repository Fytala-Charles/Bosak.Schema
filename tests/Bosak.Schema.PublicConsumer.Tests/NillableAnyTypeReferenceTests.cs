// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check required references to nillable implicit anyType elements.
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

/// <summary>Checks required repeated references to a nillable global declaration.</summary>
public sealed class NillableAnyTypeReferenceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element ref="entry" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:element name="entry" nillable="true"/>
        </xs:schema>
        """;

    private static string Document(string items) =>
        $"<root xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'>{items}</root>";

    /// <summary>Checks nil flags, text and export at distinct occurrence paths.</summary>
    [Fact]
    public void ReadValues()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = Document("<entry>01</entry><entry xsi:nil='true'/><entry xsi:nil='false'>last</entry>");
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.False(b.IsNilled([0]));
        Assert.True(b.IsNilled([1]));
        Assert.False(b.IsNilled([2]));
        Assert.Equal("01", b.ReadElement([0]).StringValue);
        Assert.Empty(b.ReadElementItems([1]));
        Assert.Equal("last", b.ReadElement([2]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Separates validity from limits on content and representation.</summary>
    /// <param name="items">Repeated content.</param>
    /// <param name="count">Number of repetitions.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("<entry/>", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("<entry/>", 16, NativeSchemaOutcome.Valid)]
    [InlineData("<entry/>", 17, NativeSchemaOutcome.Unsupported)]
    [InlineData("<entry xsi:nil='1'/>", 16, NativeSchemaOutcome.Valid)]
    [InlineData("<entry xsi:nil='1'>x</entry>", 1, NativeSchemaOutcome.Invalid)]
    [InlineData("<entry/><other xsi:nil='true'/>", 1, NativeSchemaOutcome.Invalid)]
    [InlineData("<entry><child/></entry>", 1, NativeSchemaOutcome.Unsupported)]
    public void Assess(string items, int count, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = Document(string.Concat(Enumerable.Repeat(items, count)));
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks that other reference shapes remain outside this extension.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("unbounded", "17")]
    [InlineData("unbounded", "2147483647")]
    [InlineData("maxOccurs", "minOccurs='0' maxOccurs")]
    [InlineData("nillable", "type='xs:anyType' nillable")]
    [InlineData("nillable=\"true\"", "nillable='false'")]
    public void Boundaries(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
