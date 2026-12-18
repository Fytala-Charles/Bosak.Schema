// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks an optional sequence containing one required local element.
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
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks an optional sequence containing one required local element.</summary>
public sealed class OptionalSingletonSequenceTests
{
    private const string Uri = "https://example.org/doc.xsd";
    private const string Schema = """
        <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema">
          <s:element name="doc" type="Row"/>
          <s:complexType name="Row">
            <s:sequence minOccurs="0"><s:element name="item"/></s:sequence>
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
        foreach (var content in new[] { "", "<item/>", "<item> text </item>" })
        {
            var xml = $"<doc>{content}</doc>";
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            using var av = a.Value;
            using var bv = b.Value;
            Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
            Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
            Assert.Equal(content.Length == 0 ? 0 : 1, av!.ScalarCount);
            if (content.Length == 0) continue;
            var expected = content == "<item/>" ? "" : " text ";
            var value = Assert.Single(av.ReadScalarItems(0));
            var item = Assert.Single(bv!.ReadElementItems([0]));
            Assert.Equal(NativeScalarKind.String, value.Kind);
            Assert.Equal(value.Kind, item.Kind);
            Assert.Equal(expected, value.StringValue);
            Assert.Equal(expected, item.StringValue);
        }
        foreach (var content in new[] { "<item/><item/>", "<other/>", "<item xmlns='urn:other'/>", "<item/><other/>" })
        {
            var xml = $"<doc>{content}</doc>";
            var a = s.Assess(xml, context);
            var b = n.Assess(xml, context);
            Assert.Equal(NativeSchemaOutcome.Invalid, a.Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, b.Outcome);
            Assert.Null(a.Value);
            Assert.Null(b.Value);
        }
    }

    /// <summary>Checks that the minimum cannot be moved across siblings or another occurrence bound.</summary>
    /// <param name="catalog">Whether to assemble the schema from a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Exclusions(bool catalog)
    {
        const string item = "<s:element name=\"item\"/>";
        foreach (var schema in new[]
        {
            Schema.Replace(item, item + "<s:element name='second'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element name='item' minOccurs='0'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element name='item' maxOccurs='1'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element name='item' type='s:string'/>", StringComparison.Ordinal),
            Schema.Replace(item, "<s:element ref='doc'/>", StringComparison.Ordinal),
            Schema.Replace(item, $"<s:sequence>{item}</s:sequence>", StringComparison.Ordinal),
            Schema.Replace("minOccurs=", "maxOccurs='2' minOccurs=", StringComparison.Ordinal),
            Schema.Replace("<s:complexType ", "<s:complexType mixed='true' ", StringComparison.Ordinal)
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
