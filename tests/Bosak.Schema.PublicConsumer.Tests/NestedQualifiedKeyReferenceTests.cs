// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check nested qualified attribute references and string key membership.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks references from a qualified child attribute to a qualified string key.</summary>
public sealed class NestedQualifiedKeyReferenceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.org/pairs.xsd";
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:p="urn:items"
                   targetNamespace="urn:items" elementFormDefault="qualified" attributeFormDefault="qualified">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element name="source" type="p:Record" maxOccurs="unbounded"/>
              <xs:element ref="p:target" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            <xs:key name="ids"><xs:selector xpath=".//p:target"/><xs:field xpath="@p:id"/></xs:key>
            <xs:keyref name="links" refer="p:ids">
              <xs:selector xpath=".//p:source"/>
              <xs:field xmlns:f="urn:items" xpath="f:link/@f:ref"/>
            </xs:keyref>
          </xs:element>
          <xs:complexType name="Record"><xs:sequence>
            <xs:element name="link"><xs:complexType>
              <xs:attribute name="ref" type="xs:string"/>
            </xs:complexType></xs:element>
          </xs:sequence></xs:complexType>
          <xs:element name="target"><xs:complexType>
            <xs:attribute name="id" type="xs:string"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;

    private static string Source(string value) => $"<source><link q:ref='{value}'/></source>";
    private static string Target(string value) => $"<target q:id='{value}'/>";

    /// <summary>Checks forward references, missing values and exact string membership across rows.</summary>
    [Fact]
    public void Membership()
    {
        Check(Source("a") + Source("a") + Source("b") + Target("b") + Target("a"), NativeSchemaOutcome.Valid);
        Check("<source><link/></source>" + Target("a"), NativeSchemaOutcome.Valid);
        Check(Source("") + Target(""), NativeSchemaOutcome.Valid);
        Check(Source("a") + Source("b") + Target("a"), NativeSchemaOutcome.Invalid);
        Check(Source("1") + Target("1.0"), NativeSchemaOutcome.Invalid);
        Check(Source(" a") + Target("a"), NativeSchemaOutcome.Invalid);
        Check(Source("a") + Target("a") + Target("a"), NativeSchemaOutcome.Invalid);
        Check(Source("a") + Target("a") + "<target/>", NativeSchemaOutcome.Invalid);
        Check("<source><link ref='a'/></source>" + Target("a"), NativeSchemaOutcome.Invalid);
        Check("<source/>" + Target("a"), NativeSchemaOutcome.Invalid);
        Check("<source><link/><link/></source>" + Target("a"), NativeSchemaOutcome.Invalid);
    }

    /// <summary>Checks each repeated particle independently at and above its budget.</summary>
    [Fact]
    public void Limits()
    {
        var sources = string.Concat(Enumerable.Range(0, 8).Select(i => Source($"k{i}")));
        var targets = string.Concat(Enumerable.Range(0, 8).Select(i => Target($"k{i}")));
        Check(sources + targets, NativeSchemaOutcome.Valid);
        Check(sources + Source("k1") + targets, NativeSchemaOutcome.Unsupported);
        Check(sources + targets + Target("k8"), NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Rejects unrelated names, axes, namespace bindings and paths outside this shape.</summary>
    /// <param name="path">Candidate reference field.</param>
    [Theory]
    [InlineData("p:other/@p:ref")]
    [InlineData("p:link/@p:other")]
    [InlineData("p:link/@xs:ref")]
    [InlineData("p:link/@ref")]
    [InlineData("p:link/p:link/@p:ref")]
    [InlineData("@p:ref")]
    [InlineData(".//p:link/@p:ref")]
    public void Refuse(string path) => Check("", null, Schema.Replace("f:link/@f:ref", path));

    private static void Check(string content, NativeSchemaOutcome? expected, string schema = Schema)
    {
        var files = new Dictionary<string, string> { [Root] = schema };
        var xml = $"<root xmlns='urn:items' xmlns:q='urn:items'>{content}</root>";
        foreach (var direct in new[] { false, true })
        {
            var a = direct ? NativeSchemaSession.Create(schema, Options) : NativeSchemaSession.Create(Root, files, Options);
            var b = direct ? NativeSchemaNodeDataSession.Create(schema, Options) : NativeSchemaNodeDataSession.Create(Root, files, Options);
            using var scalar = a.Value;
            using var node = b.Value;
            var compile = expected.HasValue ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Unsupported;
            Assert.Equal(compile, a.Outcome);
            Assert.Equal(compile, b.Outcome);
            if (!expected.HasValue) continue;
            var first = scalar!.Assess(xml, Context);
            var second = node!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            Assert.Equal(expected.Value, first.Outcome);
            Assert.Equal(expected.Value, second.Outcome);
        }
    }
}
