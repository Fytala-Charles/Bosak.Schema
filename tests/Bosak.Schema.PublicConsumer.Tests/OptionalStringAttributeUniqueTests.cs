// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks uniqueness of optional string attributes on repeated empty elements.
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

/// <summary>Checks uniqueness of optional string attributes on repeated empty elements.</summary>
public sealed class OptionalStringAttributeUniqueTests
{
    private const string Uri = "https://example.org/doc.xsd";
    private const string Schema = """
        <s:schema xmlns:s='http://www.w3.org/2001/XMLSchema'>
          <s:element name='doc'>
            <s:complexType><s:sequence>
              <s:element ref='uid' maxOccurs='unbounded'/>
            </s:sequence></s:complexType>
            <s:unique name='values' id='constraint'>
              <s:selector xpath='.//uid'/><s:field xpath='@val'/>
            </s:unique>
          </s:element>
          <s:element name='uid'>
            <s:complexType><s:attribute name='val' type='s:string'/></s:complexType>
          </s:element>
        </s:schema>
        """;

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    /// <summary>Checks per-document uniqueness, original values and recovery after a duplicate.</summary>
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
        foreach (var content in new[]
        {
            "<uid val='1'/><uid val='11'/><uid val='111'/><uid val='1.0'/>",
            "<uid/><uid/>",
            "<uid/><uid val=''/><uid/><uid val=' '/><uid val='a'/><uid val='A'/><uid val=' a '/>",
            string.Concat(Enumerable.Range(0, 16).Select(i => $"<uid val='{i}'/>"))
        })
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
            for (var i = 0; i < children.Length; i++)
            {
                if (children[i].Attribute("val") is not { } attribute) continue;
                var item = Assert.Single(bv!.ReadAttributeItems([i], "", "val"));
                Assert.Equal(NativeScalarKind.String, item.Kind);
                Assert.Equal(attribute.Value, item.StringValue);
            }
            Assert.True(XNode.DeepEquals(original, XElement.Parse(av!.ExportXml(), LoadOptions.PreserveWhitespace)));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(bv!.ExportXml(), LoadOptions.PreserveWhitespace)));
        }
        foreach (var (content, expected) in new[]
        {
            ("", NativeSchemaOutcome.Invalid),
            ("<uid val='a'/><uid/><uid val='a'/>", NativeSchemaOutcome.Invalid),
            ("<uid val=''/><uid val=''/>", NativeSchemaOutcome.Invalid),
            ("<uid val='1'/><uid val='&#49;'/>", NativeSchemaOutcome.Invalid),
            ("<uid val='x'/><uid val='y'/><uid val='x'/>", NativeSchemaOutcome.Invalid),
            (string.Concat(Enumerable.Repeat("<uid/>", 17)), NativeSchemaOutcome.Unsupported)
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
        const string retry = "<doc><uid val='a'/></doc>";
        using var scalarRetry = s.Assess(retry, context).Value;
        using var nodeRetry = n.Assess(retry, context).Value;
        Assert.NotNull(scalarRetry);
        Assert.NotNull(nodeRetry);
    }

    /// <summary>Checks selector, field, value type and declaration exclusions.</summary>
    /// <param name="catalog">Whether to assemble the schema from a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Exclusions(bool catalog)
    {
        foreach (var candidate in new[]
        {
            Schema.Replace(".//uid", ".//other", StringComparison.Ordinal),
            Schema.Replace(".//uid", ".//*", StringComparison.Ordinal),
            Schema.Replace("@val", "@other", StringComparison.Ordinal),
            Schema.Replace("@val", "@*", StringComparison.Ordinal),
            Schema.Replace("s:string", "s:integer", StringComparison.Ordinal),
            Schema.Replace("name='uid'", "name='uid' nillable='true'", StringComparison.Ordinal),
            Schema.Replace("type='s:string'", "type='s:string' default='v'", StringComparison.Ordinal),
            Schema.Replace("type='s:string'", "type='s:string' use='required'", StringComparison.Ordinal),
            Schema.Replace("<s:schema ", "<s:schema xpathDefaultNamespace='urn:other' ", StringComparison.Ordinal)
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

    /// <summary>Checks that the same field remains mandatory for a key.</summary>
    [Fact]
    public void KeyRequiresAttribute()
    {
        var key = Schema.Replace("s:unique", "s:key", StringComparison.Ordinal);
        using var scalar = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(key, Options).Value);
        using var node = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(key, Options).Value);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        const string xml = "<doc><uid/><uid val='a'/></doc>";
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, context).Outcome);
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
