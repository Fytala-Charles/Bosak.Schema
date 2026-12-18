// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks exactly two occurrences of a single local integer in an all group.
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

/// <summary>Checks exactly two occurrences of a single local integer in an all group.</summary>
public sealed class SingletonAllCountTests
{
    private const string Uri = "https://example.org/doc.xsd";
    private const string Schema = """
        <s:schema xmlns:s='http://www.w3.org/2001/XMLSchema' xmlns:t='urn:test' targetNamespace='urn:test'>
          <s:element name='doc' type='t:Row'/>
          <s:complexType name='Row'>
            <s:all><s:element name='item' type='s:integer' minOccurs='2' maxOccurs='2'/></s:all>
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
        foreach (var content in new[] { "<item> +01 </item><item>-2</item>", "<item>0</item><!--gap--><item>0</item>" })
        {
            var xml = $"<t:doc xmlns:t='urn:test'>{content}</t:doc>";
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
                Assert.Equal(NativeScalarKind.Integer, value.Kind);
                Assert.Equal(value.Kind, item.Kind);
                Assert.Equal((int)children[i], (int)value.IntegerValue);
                Assert.Equal(value.IntegerValue, item.IntegerValue);
            }
            Assert.True(XNode.DeepEquals(original, XElement.Parse(av.ExportXml(), LoadOptions.PreserveWhitespace)));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(bv!.ExportXml(), LoadOptions.PreserveWhitespace)));
        }
        foreach (var (content, expected) in new[]
        {
            ("", NativeSchemaOutcome.Invalid),
            ("<item>1</item>", NativeSchemaOutcome.Invalid),
            ("<item>1</item><item>2</item><item>3</item>", NativeSchemaOutcome.Invalid),
            ("<item>1</item><other>2</other>", NativeSchemaOutcome.Invalid),
            ("<item>1</item><t:item>2</t:item>", NativeSchemaOutcome.Invalid),
            ("<item>1</item><item>1.5</item>", NativeSchemaOutcome.Invalid),
            ("<item/><item>2</item>", NativeSchemaOutcome.Invalid)
        })
        {
            var xml = $"<t:doc xmlns:t='urn:test'>{content}</t:doc>";
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
            Assert.Null(a.Value);
            Assert.Null(b.Value);
        }
    }

    /// <summary>Checks that other types, bounds and group shapes stay outside this extension.</summary>
    /// <param name="catalog">Whether to assemble the schema from a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Exclusions(bool catalog)
    {
        const string item = "<s:element name='item' type='s:integer' minOccurs='2' maxOccurs='2'/>";
        foreach (var candidate in new[]
        {
            Schema.Replace(item, item + "<s:element name='second'/>", StringComparison.Ordinal),
            Schema.Replace("s:integer", "s:string", StringComparison.Ordinal),
            Schema.Replace("minOccurs='2'", "minOccurs='1'", StringComparison.Ordinal),
            Schema.Replace("maxOccurs='2'", "maxOccurs='3'", StringComparison.Ordinal),
            Schema.Replace("<s:all>", "<s:all minOccurs='0'>", StringComparison.Ordinal),
            Schema.Replace("name='item'", "name='item' form='qualified'", StringComparison.Ordinal),
            Schema.Replace("</s:all>", "</s:all><s:attribute name='code' type='s:string'/>", StringComparison.Ordinal)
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
