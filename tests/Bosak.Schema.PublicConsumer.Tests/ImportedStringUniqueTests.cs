// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check imported string references under a local unique constraint.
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

/// <summary>Checks unique string values on imported global elements in a supplied catalog.</summary>
public sealed class ImportedStringUniqueTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.org/root.xsd";
    private const string Library = "https://example.org/lib.xsd";

    private static Dictionary<string, string> Catalog(string ns) => new()
    {
        [Root] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:p="{ns}">
              <xs:import namespace="{ns}" schemaLocation="lib.xsd"/>
              <xs:element name="root">
                <xs:complexType><xs:sequence>
                  <xs:element ref="item" maxOccurs="unbounded"/>
                </xs:sequence></xs:complexType>
                <xs:unique name="values">
                  <xs:selector xpath=".//item"/><xs:field xmlns:f="{ns}" xpath="f:value"/>
                </xs:unique>
              </xs:element>
              <xs:element name="item">
                <xs:complexType>
                  <xs:sequence><xs:element ref="p:value"/></xs:sequence>
                  <xs:attribute name="label" type="xs:string"/>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """,
        [Library] = $"""
            <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema" targetNamespace="{ns}">
              <s:element name="value" type="s:string"/>
            </s:schema>
            """
    };

    private static string Row(string text, string label = "a") =>
        $"<item label='{label}'><q:value>{text}</q:value></item>";

    /// <summary>Compares child values independently of labels, preserving whitespace and namespace names.</summary>
    /// <param name="ns">The imported namespace name.</param>
    [Theory]
    [InlineData("remoteNS")]
    [InlineData("urn:remote")]
    public void Values(string ns)
    {
        var files = Catalog(ns);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        Check(Row("a") + Row(" a "), NativeSchemaOutcome.Valid);
        Check(Row("a") + Row("a", "b"), NativeSchemaOutcome.Invalid);
        Check(Row("") + Row(""), NativeSchemaOutcome.Invalid);
        Check("<item/>", NativeSchemaOutcome.Invalid);
        Check("<item><value>a</value></item>", NativeSchemaOutcome.Invalid);
        Check("<item><q:value>a</q:value><q:value>b</q:value></item>", NativeSchemaOutcome.Invalid);
        var full = string.Concat(Enumerable.Range(0, 16).Select(i => Row($"v{i}")));
        Check(full, NativeSchemaOutcome.Valid);
        Check(full + Row("v16"), NativeSchemaOutcome.Unsupported);

        void Check(string items, NativeSchemaOutcome expected)
        {
            var xml = $"<root xmlns:q='{ns}'>{items}</root>";
            var first = scalar.Assess(xml, Context);
            var second = node.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }

    /// <summary>Checks exact catalog bindings, library types and the closed import boundary.</summary>
    [Fact]
    public void CatalogBoundaries()
    {
        var files = Catalog("remoteNS");
        files.Remove(Library);
        Check(NativeSchemaOutcome.Unsupported);
        files = Catalog("remoteNS");
        files[Library] = files[Library].Replace("remoteNS", "RemoteNS");
        Check(NativeSchemaOutcome.Invalid);
        files = Catalog("remoteNS");
        files[Library] = files[Library].Replace("value", "other");
        Check(NativeSchemaOutcome.Invalid);
        files = Catalog("remoteNS");
        files[Library] = files[Library].Replace("s:string", "s:integer");
        Check(NativeSchemaOutcome.Unsupported);
        files = Catalog("remoteNS");
        files[Root] = files[Root].Replace("f:value", "f:other");
        Check(NativeSchemaOutcome.Unsupported);
        files = Catalog("remoteNS");
        files[Root] = files[Root].Replace("xmlns:f=\"remoteNS\"", "xmlns:f=\"urn:other\"");
        Check(NativeSchemaOutcome.Unsupported);

        void Check(NativeSchemaOutcome expected)
        {
            Assert.Equal(expected, NativeSchemaSession.Create(Root, files, Options).Outcome);
            Assert.Equal(expected, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
        }
    }
}
