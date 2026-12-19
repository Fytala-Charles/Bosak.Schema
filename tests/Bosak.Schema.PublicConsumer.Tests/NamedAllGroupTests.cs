// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Verify named all groups in both public assessment sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 19-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks required references to named all groups in both public sessions.</summary>
public sealed class NamedAllGroupTests
{
    private const string Members = "<xs:element name='a'/><xs:element name='b' maxOccurs='1'/>";
    private const string Use = "<xs:group ref='t:G' minOccurs='1' maxOccurs='1'/>";
    private const string Schema = """
        <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns:t='urn:g'
                   targetNamespace='urn:g' elementFormDefault='qualified'>
          <xs:group name='G'><xs:all>
        """ + Members + """
          </xs:all></xs:group>
          <xs:element name='doc'><xs:complexType>
        """ + Use + """
          </xs:complexType></xs:element>
        </xs:schema>
        """;
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Checks document order, cardinality, namespace matching and original XML.</summary>
    /// <param name="catalog">Use catalog creation with a second global element.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AssessMembers(bool catalog)
    {
        const string uri = "https://example.test/all.xsd";
        var files = new Dictionary<string, string>
        {
            [uri] = Schema.Replace("</xs:schema>", "<xs:element name='other'/></xs:schema>")
        };
        using var scalar = (catalog ? NativeSchemaSession.Create(uri, files, Options) : NativeSchemaSession.Create(Schema, Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(uri, files, Options) : NativeSchemaNodeDataSession.Create(Schema, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var children in new[] { "<a>A</a><b>B</b>", "<b>B</b><a>A</a>" })
        {
            var xml = $"<doc xmlns='urn:g'>{children}</doc>";
            var original = XElement.Parse(xml);
            using var a = scalar.Assess(xml, Context).Value;
            using var b = node.Assess(xml, Context).Value;
            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.Equal(2, a.ScalarCount);
            var expected = original.Elements().Select(e => e.Value).ToArray();
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], a.ReadScalar(i).StringValue);
                Assert.Equal(expected[i], b.ReadElement([i]).StringValue);
            }
            Assert.True(XNode.DeepEquals(original, XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(b.ExportXml())));
        }
        foreach (var children in new[] { "", "<a/>", "<b/>", "<a/><a/><b/>", "<a/><b/><c/>", "<a xmlns=''/><b/>" })
        {
            var xml = $"<doc xmlns='urn:g'>{children}</doc>";
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
        }
    }

    /// <summary>Preserves the boundaries of named group compilation.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData(Use, "<xs:group ref='t:G' minOccurs='0'/>")]
    [InlineData(Use, "<xs:group ref='t:G' maxOccurs='2'/>")]
    [InlineData(Use, "<xs:group ref='t:missing'/>")]
    [InlineData(Use, "<xs:group ref='G'/>")]
    [InlineData(Use, "<xs:sequence/>")]
    [InlineData(Members, "<xs:group ref='t:G'/>")]
    [InlineData(Members, "<xs:element name='a' minOccurs='0'/>")]
    [InlineData(Members, "<xs:element name='a' type='xs:string'/>")]
    [InlineData(Members, "<xs:any/>")]
    [InlineData(Members, "<xs:element name='a'/><xs:element name='a'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("xs:all", "xs:choice")]
    public void CompileBoundary(string before, string after, NativeSchemaOutcome expected = NativeSchemaOutcome.Unsupported)
    {
        var schema = Schema.Replace(before, after);
        var scalar = NativeSchemaSession.Create(schema, Options);
        var node = NativeSchemaNodeDataSession.Create(schema, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }

    /// <summary>Checks the existing sixteen-member capacity.</summary>
    /// <param name="count">Number of required local members.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData(1, NativeSchemaOutcome.Valid)]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void MemberCapacity(int count, NativeSchemaOutcome expected)
    {
        var members = string.Concat(Enumerable.Range(0, count).Select(i => $"<xs:element name='e{i}'/>"));
        CompileBoundary(Members, members, expected);
    }
}
