// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Verify repeated named choices in both public assessment sessions.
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

/// <summary>Checks bounded repetitions of a named choice through both session types.</summary>
public sealed class RepeatedNamedChoiceTests
{
    private const string Members = "<xs:element name='a'/><xs:element name='b'/>";
    private const string Schema = """
        <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns:t='urn:g'
                   targetNamespace='urn:g' elementFormDefault='qualified'>
          <xs:group name='G'><xs:choice>
        """ + Members + """
          </xs:choice></xs:group>
          <xs:element name='doc'><xs:complexType>
            <xs:group ref='t:G' minOccurs='2' maxOccurs='4'/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Checks per-child selection, reference bounds and readback in original order.</summary>
    /// <param name="minimum">Required number of children.</param>
    /// <param name="maximum">Maximum number of children.</param>
    /// <param name="catalog">Whether to use catalog creation.</param>
    [Theory]
    [InlineData(1, 2, false)]
    [InlineData(1, 2, true)]
    [InlineData(2, 4, false)]
    [InlineData(2, 4, true)]
    [InlineData(16, 16, false)]
    public void Assess(int minimum, int maximum, bool catalog)
    {
        const string uri = "https://example.test/choice.xsd";
        var schema = Schema.Replace("minOccurs='2'", minimum == 1 ? "" : $"minOccurs='{minimum}'")
                           .Replace("maxOccurs='4'", $"maxOccurs='{maximum}'");
        var files = new Dictionary<string, string> { [uri] = schema };
        using var scalar = (catalog ? NativeSchemaSession.Create(uri, files, Options) : NativeSchemaSession.Create(schema, Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(uri, files, Options) : NativeSchemaNodeDataSession.Create(schema, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var length in new[] { minimum - 1, minimum, (minimum + maximum) / 2, maximum, maximum + 1 })
        foreach (var pattern in new[] { "ab", "ba", "a", "b" })
        {
            var children = string.Concat(Enumerable.Range(0, length).Select(i =>
            {
                var name = pattern[i % pattern.Length];
                return $"<p:{name}>{i}</p:{name}>";
            }));
            var xml = $"<doc xmlns='urn:g' xmlns:p='urn:g'>{children}</doc>";
            var expected = length >= minimum && length <= maximum ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            var sr = scalar.Assess(xml, Context);
            var nr = node.Assess(xml, Context);
            using var a = sr.Value;
            using var b = nr.Value;
            Assert.Equal(expected, sr.Outcome);
            Assert.Equal(expected, nr.Outcome);
            if (expected != NativeSchemaOutcome.Valid) continue;
            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.Equal(length, a.ScalarCount);
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(i.ToString(), a.ReadScalar(i).StringValue);
                Assert.Equal(i.ToString(), b.ReadElement([i]).StringValue);
            }
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        }
    }

    /// <summary>Retains the distinction between invalid names and unsupported terminal content.</summary>
    /// <param name="children">Instance children.</param>
    /// <param name="expected">Expected assessment outcome.</param>
    [Theory]
    [InlineData("<a/><c/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a/><b xmlns=''/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a/><b x='1'/>", NativeSchemaOutcome.Unsupported)]
    [InlineData("<a/><b><a/></b>", NativeSchemaOutcome.Unsupported)]
    public void RejectsContent(string children, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = $"<doc xmlns='urn:g'>{children}</doc>";
        Assert.Equal(expected, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(expected, node.Assess(xml, Context).Outcome);
    }

    /// <summary>Checks unsupported shapes and duplicate names before assessment.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("minOccurs='2'", "minOccurs='0'")]
    [InlineData("maxOccurs='4'", "maxOccurs='17'")]
    [InlineData("maxOccurs='4'", "maxOccurs='unbounded'")]
    [InlineData("t:G", "t:other")]
    [InlineData("name='b'", "name='a'", NativeSchemaOutcome.Invalid)]
    [InlineData("name='b'", "name='b' maxOccurs='2'")]
    [InlineData("name='b'", "name='b' minOccurs='0'")]
    [InlineData("name='b'", "name='b' type='xs:string'")]
    [InlineData(Members, "<xs:element name='a'/>")]
    [InlineData(Members, Members + "<xs:element name='c'/>")]
    [InlineData(Members, "<xs:element name='a'/><xs:group ref='t:G'/>")]
    [InlineData(Members, "<xs:element name='a'/><xs:any/>")]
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
}
