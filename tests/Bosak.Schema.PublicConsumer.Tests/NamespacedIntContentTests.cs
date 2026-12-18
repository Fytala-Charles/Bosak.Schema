// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks signed integer content and local attributes in a target namespace.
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

/// <summary>Checks signed integer content and local attributes in a target namespace.</summary>
public sealed class NamespacedIntContentTests
{
    private const string Uri = "https://example.org/int.xsd";
    private const string Local = "<s:attribute name='t' type='s:int'/>";
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    private static string Schema(string ns, string attribute = Local) => $"""
        <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema" xmlns:q="{ns}" targetNamespace="{ns}">
          <s:element name="a" type="q:A"/>
          <s:complexType name="A">
            <s:simpleContent><s:extension base="s:int">{attribute}</s:extension></s:simpleContent>
          </s:complexType>
        </s:schema>
        """;

    /// <summary>Checks the root namespace, unqualified attribute, independent bounds and exported values.</summary>
    /// <param name="ns">The schema target namespace.</param>
    /// <param name="catalog">Whether to use catalog creation.</param>
    [Theory]
    [InlineData("derivationMethod", false)]
    [InlineData("derivationMethod", true)]
    [InlineData("urn:example:int", false)]
    [InlineData("urn:example:int", true)]
    public void Values(string ns, bool catalog)
    {
        var schema = Schema(ns);
        var documents = new Dictionary<string, string> { [Uri] = schema };
        var scalar = catalog ? NativeSchemaSession.Create(Uri, documents, Options) : NativeSchemaSession.Create(schema, Options);
        var node = catalog ? NativeSchemaNodeDataSession.Create(Uri, documents, Options) : NativeSchemaNodeDataSession.Create(schema, Options);
        using var s = Assert.IsType<NativeSchemaSession>(scalar.Value);
        using var n = Assert.IsType<NativeSchemaNodeDataSession>(node.Value);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        foreach (var (content, attribute) in new (int, int?)[] { (123, null), (int.MinValue, int.MaxValue), (int.MaxValue, int.MinValue) })
        {
            var xml = attribute is null ? $"<a xmlns='{ns}'>123</a>" :
                $"<p:a xmlns:p='{ns}' t='{attribute}'>{content}</p:a>";
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            using var av = a.Value;
            using var bv = b.Value;
            Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
            Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
            Assert.Equal(content, (int)Assert.Single(av!.ReadRootItems()).IntegerValue);
            Assert.Equal(content, (int)Assert.Single(bv!.ReadElementItems([])).IntegerValue);
            Assert.Equal(attribute.HasValue ? 1 : 0, av.AttributeCount);
            if (attribute is int expected)
            {
                Assert.Equal(expected, (int)Assert.Single(av.ReadAttributeItems(0)).IntegerValue);
                Assert.Equal(expected, (int)Assert.Single(bv.ReadAttributeItems([], "", "t")).IntegerValue);
            }
            foreach (var export in new[] { av.ExportXml(), bv.ExportXml() })
            {
                var root = XElement.Parse(export);
                Assert.Equal(XName.Get("a", ns), root.Name);
                Assert.Equal(content, (int)root);
                Assert.Equal(attribute, (int?)root.Attribute("t"));
                Assert.Null(root.Attribute(XName.Get("t", ns)));
            }
        }
        foreach (var xml in new[]
        {
            "<a>1</a>", "<a xmlns='urn:wrong'>1</a>", $"<p:a xmlns:p='{ns}' p:t='1'>123</p:a>",
            $"<a xmlns='{ns}' t='x'>123</a>", $"<a xmlns='{ns}' t='2147483648'>1</a>",
            $"<a xmlns='{ns}' t='-2147483649'>1</a>", $"<a xmlns='{ns}' t='1'>2147483648</a>",
            $"<a xmlns='{ns}' t='1'>-2147483649</a>", $"<a xmlns='{ns}' t='1'>1.5</a>"
        })
        {
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            Assert.True(a.Outcome == NativeSchemaOutcome.Invalid, xml);
            Assert.True(b.Outcome == NativeSchemaOutcome.Invalid, xml);
            Assert.Null(a.Value);
            Assert.Null(b.Value);
        }
    }

    /// <summary>Checks exclusions specific to the namespaced profile.</summary>
    /// <param name="catalog">Whether to use catalog creation.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Exclusions(bool catalog)
    {
        const string ns = "urn:example";
        foreach (var schema in new[]
        {
            Schema(ns, "<s:attribute name='t' type='s:int' form='qualified'/>"),
            Schema(ns, "<s:attribute name='t' type='s:int' use='required'/>"),
            Schema(ns, "<s:attribute name='t' type='s:int' default='1'/>"),
            Schema(ns, "<s:attribute name='t' type='s:integer'/>"),
            Schema(ns, "<s:attribute name='t'><s:simpleType><s:restriction base='s:int'/></s:simpleType></s:attribute>"),
            Schema(ns, "<s:attribute ref='q:t'/>").Replace("</s:schema>", "<s:attribute name='t' type='s:int'/></s:schema>", StringComparison.Ordinal),
            Schema(ns).Replace("</s:schema>", "<s:element name='b' type='q:A'/></s:schema>", StringComparison.Ordinal),
            Schema(ns).Replace("<s:schema ", "<s:schema attributeFormDefault='qualified' ", StringComparison.Ordinal)
        })
        {
            var documents = new Dictionary<string, string> { [Uri] = schema };
            var scalar = catalog ? NativeSchemaSession.Create(Uri, documents, Options) : NativeSchemaSession.Create(schema, Options);
            var node = catalog ? NativeSchemaNodeDataSession.Create(Uri, documents, Options) : NativeSchemaNodeDataSession.Create(schema, Options);
            Assert.True(scalar.Outcome == NativeSchemaOutcome.Unsupported, schema);
            Assert.True(node.Outcome == NativeSchemaOutcome.Unsupported, schema);
            Assert.Null(scalar.Value);
            Assert.Null(node.Value);
        }
    }

    /// <summary>Checks cancellation before direct or catalog compilation.</summary>
    [Fact]
    public void Cancellation()
    {
        var schema = Schema("urn:example");
        var documents = new Dictionary<string, string> { [Uri] = schema };
        var token = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => NativeSchemaSession.Create(schema, Options, token));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaNodeDataSession.Create(schema, Options, token));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaSession.Create(Uri, documents, Options, token));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaNodeDataSession.Create(Uri, documents, Options, token));
    }
}
