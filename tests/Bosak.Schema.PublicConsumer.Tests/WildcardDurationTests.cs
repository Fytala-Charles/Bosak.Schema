// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Verify relative wildcard namespaces and duration references in both public assessment sessions.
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

/// <summary>Checks namespace membership and exact duration identity in both public sessions.</summary>
public sealed class WildcardDurationTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private const string Uri = "https://example.test/entry.xsd";
    private const string Wildcard = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:owner">
          <xs:element name="root"><xs:complexType>
            <xs:anyAttribute namespace="alpha_1 beta-2 urn:third" processContents="skip"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;
    private const string Keys = """
        <xs:key name="key"><xs:selector xpath="base"/><xs:field xpath="."/></xs:key>
        <xs:keyref name="refs" refer="key"><xs:selector xpath="item"/><xs:field xpath="."/></xs:keyref>
        """;
    private static string Durations(string keys) => $$"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element name="base" type="xs:dayTimeDuration"/>
              <xs:element name="item" type="xs:dayTimeDuration" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            {{keys}}
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks relative names against the literal namespace URI in either creation mode.</summary>
    /// <param name="catalog">Whether to use a closed catalog.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void NamespaceList(bool catalog)
    {
        var files = new Dictionary<string, string> { [Uri] = Wildcard };
        using var scalar = (catalog ? NativeSchemaSession.Create(Uri, files, Options)
            : NativeSchemaSession.Create(Wildcard, Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(Uri, files, Options)
            : NativeSchemaNodeDataSession.Create(Wildcard, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string valid = "<root xmlns='urn:owner' xmlns:a='alpha_1' xmlns:b='beta-2' xmlns:c='urn:third' a:x='1' b:x='2' c:x='3'/>";
        using var a = scalar.Assess(valid, Context).Value;
        using var b = node.Assess(valid, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.True(XNode.DeepEquals(XElement.Parse(valid), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(valid), XElement.Parse(b.ExportXml())));
        foreach (var ns in new[] { "Alpha_1", "https://example.test/alpha_1", "urn:owner", "alpha" })
        {
            var xml = valid.Replace("alpha_1", ns);
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
        }
    }

    /// <summary>Checks namespace and owner exclusions.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Unsupported replacement.</param>
    [Theory]
    [InlineData("skip", "strict")]
    [InlineData("skip", "lax")]
    [InlineData("namespace=", "notNamespace=")]
    [InlineData("alpha_1", "alpha/1")]
    [InlineData("alpha_1 beta-2 urn:third", "a b c d e f g h i")]
    [InlineData("<xs:anyAttribute", "<xs:attribute name='code' type='xs:string'/><xs:anyAttribute")]
    public void Exclusions(string before, string after)
    {
        var schema = Wildcard.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }

    /// <summary>Checks shared capacity and exact typed equality with and without a reference.</summary>
    /// <param name="catalog">Whether to use a closed catalog.</param>
    /// <param name="keyed">Whether to require matching duration values.</param>
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void DurationSequence(bool catalog, bool keyed)
    {
        var schema = Durations(keyed ? Keys : "");
        var files = new Dictionary<string, string> { [Uri] = schema };
        using var scalar = (catalog ? NativeSchemaSession.Create(Uri, files, Options)
            : NativeSchemaSession.Create(schema, Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(Uri, files, Options)
            : NativeSchemaNodeDataSession.Create(schema, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        static string Xml(string items) => $"<root><base>-P1DT0.125S</base>{items}</root>";
        const string match = "<item>-PT86400.1250S</item>";
        var items = string.Concat(Enumerable.Repeat(match, 15));
        using var a = scalar.Assess(Xml(items), Context).Value;
        using var b = node.Assess(Xml(items), Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(16, a.ScalarCount);
        foreach (var value in new[] { a.ReadScalar(15), b.ReadElement([15]) })
        {
            Assert.Equal(NativeScalarKind.DayTimeDuration, value.Kind);
            Assert.Equal("-86400.125", value.DurationSeconds.ToInvariantString(256));
        }
        var different = Xml(match + "<item>-PT86400.1250000000000000000000000000001S</item>");
        var expected = keyed ? NativeSchemaOutcome.Invalid : NativeSchemaOutcome.Valid;
        var left = scalar.Assess(different, Context);
        var right = node.Assess(different, Context);
        using var leftDocument = left.Value;
        using var rightDocument = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
        foreach (var invalid in new[] { "", "<item>P1M</item>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(Xml(invalid), Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(Xml(invalid), Context).Outcome);
        }
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Assess(Xml(items + match), Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Assess(Xml(items + match), Context).Outcome);
    }

    /// <summary>Checks that selector and family changes cannot bypass identity validation.</summary>
    [Fact]
    public void RejectUnsupportedKeys()
    {
        foreach (var schema in new[] { Durations(Keys.Replace("xpath=\"item\"", "xpath=\"base\"")),
            Durations(Keys).Replace("item\" type=\"xs:dayTimeDuration", "item\" type=\"xs:yearMonthDuration") })
        {
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
        }
    }
}
