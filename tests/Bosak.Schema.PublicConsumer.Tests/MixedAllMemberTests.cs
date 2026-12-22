// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check mixed text and independently repeated all members.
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

/// <summary>Checks mixed text and independently repeated unordered members.</summary>
public sealed class MixedAllMemberTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType mixed="true"><xs:all>
            <xs:element name="row" minOccurs="0" maxOccurs="2"/>
            <xs:element name="note" minOccurs="0" maxOccurs="unbounded"/>
            <xs:element name="end" minOccurs="0"/>
          </xs:all></xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks document order, mixed string value, direct and catalog compilation.</summary>
    /// <param name="direct">Whether to use the direct schema entry point.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadValues(bool direct)
    {
        const string uri = "https://example.org/all.xsd";
        var catalog = new Dictionary<string, string> { [uri] = Schema };
        using var scalar = (direct ? NativeSchemaSession.Create(Schema, Options) :
            NativeSchemaSession.Create(uri, catalog, Options)).Value;
        using var node = (direct ? NativeSchemaNodeDataSession.Create(Schema, Options) :
            NativeSchemaNodeDataSession.Create(uri, catalog, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<root> A<end>z</end><!--gap--><row>1</row>B<note>!</note><row>2</row> C</root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(" Az1B!2 C", b.ReadElement([]).StringValue);
        Assert.Equal(" Az1B!2 C", a.ReadRootScalar().StringValue);
        Assert.Equal("z", b.ReadElement([0]).StringValue);
        Assert.Equal("1", b.ReadElement([1]).StringValue);
        Assert.Equal("!", b.ReadElement([2]).StringValue);
        Assert.Equal("2", b.ReadElement([3]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks individual maxima and the shared child budget.</summary>
    /// <param name="fragment">Repeated root content.</param>
    /// <param name="count">Number of repetitions.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("", 1, NativeSchemaOutcome.Valid)]
    [InlineData("text", 1, NativeSchemaOutcome.Valid)]
    [InlineData("<row/><note/>", 2, NativeSchemaOutcome.Valid)]
    [InlineData("<row/><note/>", 3, NativeSchemaOutcome.Invalid)]
    [InlineData("<end/>", 2, NativeSchemaOutcome.Invalid)]
    [InlineData("<note/>", 15, NativeSchemaOutcome.Valid)]
    [InlineData("<note/>", 16, NativeSchemaOutcome.Unsupported)]
    [InlineData("<other/>", 1, NativeSchemaOutcome.Invalid)]
    [InlineData("<row xmlns='urn:other'/>", 1, NativeSchemaOutcome.Invalid)]
    [InlineData("<row><child/></row>", 1, NativeSchemaOutcome.Unsupported)]
    [InlineData("<row key='1'/>", 1, NativeSchemaOutcome.Unsupported)]
    public void Assess(string fragment, int count, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = "<root>" + string.Concat(Enumerable.Repeat(fragment, count)) + "</root>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks that the extension stays within its declared profile.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("unbounded", "17")]
    [InlineData("unbounded", "2147483647")]
    [InlineData("minOccurs", "type='xs:string' minOccurs")]
    [InlineData("minOccurs=\"0\"", "minOccurs='1'")]
    [InlineData("mixed=\"true\"", "mixed='false'")]
    public void Boundaries(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
