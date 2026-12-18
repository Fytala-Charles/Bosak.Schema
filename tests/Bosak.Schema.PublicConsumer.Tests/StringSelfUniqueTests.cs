// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks uniqueness of repeated global strings selected by a local descendant path.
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

/// <summary>Checks uniqueness of repeated global strings selected by a local descendant path.</summary>
public sealed class StringSelfUniqueTests
{
    private const string Uri = "https://example.org/doc.xsd";
    private const string Schema = """
        <s:schema xmlns:s='http://www.w3.org/2001/XMLSchema'>
          <s:element name='doc'>
            <s:complexType><s:sequence>
              <s:element ref='uid' maxOccurs='unbounded'/>
            </s:sequence></s:complexType>
            <s:unique name='values' id='constraint'>
              <s:selector xpath='.//uid'/><s:field xpath='.'/>
            </s:unique>
          </s:element>
          <s:element name='uid' type='s:string'/>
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
            "<uid>1</uid><uid>11</uid><uid>111</uid><uid>a</uid>",
            "<uid/><uid> </uid><uid>1</uid><uid> 1 </uid><uid>1.0</uid><uid>A</uid><uid>a</uid>"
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
            ("<uid>1</uid><uid>11</uid><uid>11</uid><uid>a</uid>", NativeSchemaOutcome.Invalid),
            ("<uid>a</uid><uid>b</uid><uid>a</uid>", NativeSchemaOutcome.Invalid),
            ("<uid/><uid></uid>", NativeSchemaOutcome.Invalid),
            ("<uid>ab</uid><uid>a<!--gap-->b</uid>", NativeSchemaOutcome.Invalid),
            ("<uid>1</uid><uid>&#49;</uid>", NativeSchemaOutcome.Invalid),
            ("<uid xmlns='urn:other'>a</uid>", NativeSchemaOutcome.Invalid)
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
        const string retry = "<doc><uid>a</uid></doc>";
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
            Schema.Replace("xpath='.'", "xpath='..'", StringComparison.Ordinal),
            Schema.Replace("s:string", "s:integer", StringComparison.Ordinal),
            Schema.Replace("type='s:string'", "type='s:string' nillable='true'", StringComparison.Ordinal),
            Schema.Replace("type='s:string'", "type='s:string' default='v'", StringComparison.Ordinal),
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
