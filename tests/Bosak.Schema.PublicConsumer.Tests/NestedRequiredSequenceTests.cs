// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks ordered local elements in nested required sequences.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 18-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks ordered local elements in nested required sequences.</summary>
public sealed class NestedRequiredSequenceTests
{
    private const string Uri = "https://example.org/doc.xsd";
    private const string Schema = """
        <s:schema xmlns:s='http://www.w3.org/2001/XMLSchema'>
          <s:element name='doc' type='Row'/>
          <s:complexType name='Row'>
            <s:sequence>
              <s:sequence>
                <s:sequence><s:element name='a'/><s:element name='b'/></s:sequence>
                <s:sequence><s:element name='c'/></s:sequence>
              </s:sequence>
              <s:sequence>
                <s:sequence><s:element name='d'/></s:sequence>
                <s:sequence><s:element name='e'/><s:element name='f'/></s:sequence>
              </s:sequence>
            </s:sequence>
          </s:complexType>
        </s:schema>
        """;

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    /// <summary>Checks the effective particle bounds, child identity and typed reads.</summary>
    /// <param name="catalog">Whether to assemble the schema from a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Assess(bool catalog)
    {
        var documents = new Dictionary<string, string> { [Uri] = Schema };
        var scalar = catalog ? NativeSchemaSession.Create(Uri, documents, Options) : NativeSchemaSession.Create(Schema, Options);
        var node = catalog ? NativeSchemaNodeDataSession.Create(Uri, documents, Options) : NativeSchemaNodeDataSession.Create(Schema, Options);
        using var s = Assert.IsType<NativeSchemaSession>(scalar.Value);
        using var n = Assert.IsType<NativeSchemaNodeDataSession>(node.Value);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        foreach (var content in new[] { "<a/><b/><c/><d/><e/><f/>", "<a>1</a><b>2</b><c> 3 </c><!--gap--><d>4</d><e>5</e><f>6</f>" })
        {
            var xml = $"<doc>{content}</doc>";
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            using var av = a.Value;
            using var bv = b.Value;
            Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
            Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
            var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
            var children = original.Elements().ToArray();
            Assert.Equal(children.Length, av!.ScalarCount);
            Assert.False(av.HasRootScalar);
            for (var i = 0; i < children.Length; i++)
            {
                var value = Assert.Single(av.ReadScalarItems(i));
                var item = Assert.Single(bv!.ReadElementItems([i]));
                Assert.Equal(NativeScalarKind.String, value.Kind);
                Assert.Equal(value.Kind, item.Kind);
                Assert.Equal(children[i].Value, value.StringValue);
                Assert.Equal(children[i].Value, item.StringValue);
            }
            Assert.True(XNode.DeepEquals(original, XElement.Parse(av.ExportXml(), LoadOptions.PreserveWhitespace)));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(bv!.ExportXml(), LoadOptions.PreserveWhitespace)));
        }
        foreach (var (content, expected) in new[]
        {
            ("", NativeSchemaOutcome.Invalid),
            ("<a/><b/><c/><d/><e/>", NativeSchemaOutcome.Invalid),
            ("<a/><b/><d/><e/><f/>", NativeSchemaOutcome.Invalid),
            ("<a/><b/><d/><c/><e/><f/>", NativeSchemaOutcome.Invalid),
            ("<a/><b/><c/><d/><e/><e/><f/>", NativeSchemaOutcome.Invalid),
            ("<a/><b/><c/><d/><e/><f xmlns='urn:other'/>", NativeSchemaOutcome.Invalid),
            ("<a/><b/><c/><d/><e/><f extra='1'/>", NativeSchemaOutcome.Unsupported),
            ("<a/><b/><c/><d/><e/><f><child/></f>", NativeSchemaOutcome.Unsupported)
        })
        {
            var xml = $"<doc>{content}</doc>";
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
            Assert.Null(a.Value);
            Assert.Null(b.Value);
        }
    }

    /// <summary>Checks depth, occurrence and declaration limits on the nested path.</summary>
    /// <param name="catalog">Whether to assemble the schema from a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Exclusions(bool catalog)
    {
        const string item = "<s:element name='c'/>";
        const string inner = "<s:sequence>" + item + "</s:sequence>";
        foreach (var candidate in new[]
        {
            Schema.Replace(inner, $"<s:sequence minOccurs='0'>{item}</s:sequence>", StringComparison.Ordinal),
            Schema.Replace(inner, $"<s:sequence maxOccurs='2'>{item}</s:sequence>", StringComparison.Ordinal),
            Schema.Replace(item, $"<s:sequence>{item}</s:sequence>", StringComparison.Ordinal),
            Schema.Replace(item, "", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element name='c' minOccurs='0'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element name='c' type='s:string'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element name='a'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element ref='doc'/>", StringComparison.Ordinal),
            Schema.Replace(inner, $"<s:choice>{item}</s:choice>", StringComparison.Ordinal)
        })
        {
            var documents = new Dictionary<string, string> { [Uri] = candidate };
            var scalar = catalog ? NativeSchemaSession.Create(Uri, documents, Options) : NativeSchemaSession.Create(candidate, Options);
            var node = catalog ? NativeSchemaNodeDataSession.Create(Uri, documents, Options) : NativeSchemaNodeDataSession.Create(candidate, Options);
            Assert.True(scalar.Outcome == NativeSchemaOutcome.Unsupported, candidate);
            Assert.True(node.Outcome == NativeSchemaOutcome.Unsupported, candidate);
            Assert.Null(scalar.Value);
            Assert.Null(node.Value);
        }
    }

    /// <summary>Checks the combined leaf budget across multiple groups.</summary>
    [Fact]
    public void Capacity()
    {
        const string item = "<s:element name='c'/>";
        var leaves = string.Concat(Enumerable.Range(1, 11).Select(i => $"<s:element name='v{i}'/>"));
        var atLimit = Schema.Replace(item, leaves, StringComparison.Ordinal);
        var overLimit = Schema.Replace(item, leaves + item, StringComparison.Ordinal);
        using var scalar = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(atLimit, Options).Value);
        using var node = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(atLimit, Options).Value);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(overLimit, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(overLimit, Options).Outcome);
    }

    /// <summary>Checks cancellation before direct and catalog compilation.</summary>
    [Fact]
    public void Cancellation()
    {
        var documents = new Dictionary<string, string> { [Uri] = Schema };
        var token = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => NativeSchemaSession.Create(Schema, Options, token));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaNodeDataSession.Create(Schema, Options, token));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaSession.Create(Uri, documents, Options, token));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaNodeDataSession.Create(Uri, documents, Options, token));
    }
}
