// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 18 December 2026
// PURPOSE              : Checks document-scoped simple content IDs through both native session types.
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
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks document-scoped simple content metadata through both session types.</summary>
public sealed class SimpleContentIdTests
{
    private const string Uri = "https://example.org/root.xsd";
    private const string Schema = """
        <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema">
          <s:complexType name="Label">
            <s:simpleContent id="label"><s:extension base="s:string"/></s:simpleContent>
          </s:complexType>
          <s:element name="root" type="Label"/>
        </s:schema>
        """;

    private static void Verify(string schema, NativeSchemaOutcome expected, bool catalog,
        Dictionary<string, string>? documents = null)
    {
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        documents ??= new() { [Uri] = schema };
        var scalar = catalog ? NativeSchemaSession.Create(Uri, documents, options) : NativeSchemaSession.Create(schema, options);
        var node = catalog ? NativeSchemaNodeDataSession.Create(Uri, documents, options) : NativeSchemaNodeDataSession.Create(schema, options);
        using var s = scalar.Value;
        using var n = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
        if (expected != NativeSchemaOutcome.Valid)
        {
            Assert.Null(s);
            Assert.Null(n);
            return;
        }
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        foreach (var xml in new[] { "<root> label </root>", "<root><extra/></root>" })
        {
            var verdict = xml.Contains("extra", StringComparison.Ordinal) ? NativeSchemaOutcome.Invalid : NativeSchemaOutcome.Valid;
            var a = s!.Assess(xml, context);
            var b = n!.Assess(xml, context);
            using var av = a.Value;
            using var bv = b.Value;
            Assert.Equal(verdict, a.Outcome);
            Assert.Equal(verdict, b.Outcome);
        }
    }

    /// <summary>Checks lexical validity, annotation collisions and opaque application data.</summary>
    /// <param name="catalog">Whether to assemble the schema from a closed catalog.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Metadata(bool catalog)
    {
        string Change(string value) => Schema.Replace("id=\"label\"", value, StringComparison.Ordinal);
        string Annotate(string text) => Schema.Replace("<s:extension", text + "<s:extension", StringComparison.Ordinal);
        Verify(Schema, NativeSchemaOutcome.Valid, catalog);
        Verify(Change(""), NativeSchemaOutcome.Valid, catalog);
        Verify(Change("id=' &#x9;&#xC9;tiquette '"), NativeSchemaOutcome.Valid, catalog);
        Verify(Annotate("<s:annotation id='Label'><s:appinfo><s:simpleContent id='label'/></s:appinfo></s:annotation>"),
            NativeSchemaOutcome.Valid, catalog);
        foreach (var value in new[] { "", " ", "a b", "a:b", "3bad" })
            Verify(Change($"id='{value}'"), NativeSchemaOutcome.Invalid, catalog);
        Verify(Annotate("<s:annotation id=' label '/>"), NativeSchemaOutcome.Invalid, catalog);
        Verify(Schema.Replace("</s:simpleContent>", "<s:annotation/></s:simpleContent>", StringComparison.Ordinal),
            NativeSchemaOutcome.Invalid, catalog);
        Verify(Change("xmlns:f='urn:test' f:id='label'"), NativeSchemaOutcome.Unsupported, catalog);
        Verify(Change("id='label' extra='x'"), NativeSchemaOutcome.Unsupported, catalog);
        Verify(Schema.Replace("s:extension", "s:restriction", StringComparison.Ordinal), NativeSchemaOutcome.Unsupported, catalog);
        Verify(Schema.Replace("s:string", "s:decimal", StringComparison.Ordinal), NativeSchemaOutcome.Unsupported, catalog);
        Verify(Schema.Replace("<s:complexType", "<s:element xmlns:v='http://www.w3.org/2007/XMLSchema-versioning' v:minVersion='2' name='unused'/><s:complexType",
            StringComparison.Ordinal), NativeSchemaOutcome.Unsupported, catalog);
    }

    /// <summary>Checks that assembling two sources cannot manufacture the eligible shape.</summary>
    [Fact]
    public void IncludedTypeRemainsOutsideProfile()
    {
        var documents = new Dictionary<string, string>
        {
            [Uri] = "<s:schema xmlns:s='http://www.w3.org/2001/XMLSchema'><s:include schemaLocation='type.xsd'/><s:element name='root' type='Label'/></s:schema>",
            ["https://example.org/type.xsd"] = Schema.Replace("<s:element name=\"root\" type=\"Label\"/>", "", StringComparison.Ordinal)
        };
        Verify(documents[Uri], NativeSchemaOutcome.Unsupported, true, documents);
    }

    /// <summary>Checks that additional catalog entries keep ID admission disabled.</summary>
    [Fact]
    public void ExtraCatalogEntryRemainsOutsideProfile()
    {
        Verify(Schema, NativeSchemaOutcome.Unsupported, true, new()
        {
            [Uri] = Schema,
            ["https://example.org/unused.xsd"] = Schema
        });
    }

    /// <summary>Checks cancellation before metadata validation through both entry points.</summary>
    [Fact]
    public void CancellationPrecedesMetadata()
    {
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var documents = new Dictionary<string, string> { [Uri] = Schema };
        var canceled = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => NativeSchemaSession.Create(Schema, options, canceled));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaNodeDataSession.Create(Schema, options, canceled));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaSession.Create(Uri, documents, options, canceled));
        Assert.Throws<OperationCanceledException>(() => NativeSchemaNodeDataSession.Create(Uri, documents, options, canceled));
    }
}
