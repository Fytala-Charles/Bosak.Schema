// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks closed notation libraries, expanded enumeration names and XML exports.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks closed notation libraries, expanded enumeration names and XML exports.</summary>
public sealed class ImportedNotationTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/library.xsd";

    private static Dictionary<string, string> Catalog(string ns) => new()
    {
        [Root] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="entry"
                       xmlns:e="entry" xmlns:p="entry">
              <xs:import namespace="{ns}" schemaLocation="library.xsd"/>
              <xs:notation name="png" public="local"/>
              <xs:complexType name="Picture">
                <xs:attribute name="type"><xs:simpleType><xs:restriction base="xs:NOTATION">
                  <xs:enumeration xmlns:p="{ns}" value="p:png"/>
                </xs:restriction></xs:simpleType></xs:attribute>
              </xs:complexType>
              <xs:element name="a" type="e:Picture"/>
            </xs:schema>
            """,
        [Library] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="{ns}">
              <xs:notation name="png" public="image/png"/>
              <xs:element name="a" type="xs:string"/>
            </xs:schema>
            """
    };

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    /// <summary>Checks matching by expanded name, two independent roots and lexical preservation.</summary>
    /// <param name="ns">The library namespace.</param>
    [Theory]
    [InlineData("tck_test")]
    [InlineData("urn:library")]
    public void ResolveNotation(string ns)
    {
        var files = Catalog(ns);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        Check($"<a xmlns='entry' xmlns:q='{ns}' type='  q:png  '/>", true);
        Check($"<e:a xmlns:e='entry' xmlns='{ns}' type='png'/>", true);
        Check("<a xmlns='entry' type='png'/>", false);
        Check($"<a xmlns='entry' xmlns:q='{ns}' type='q:PNG'/>", false);
        Check("<a xmlns='entry' type='unknown:png'/>", false);

        void Check(string xml, bool valid)
        {
            var first = scalar.Assess(xml, context);
            var second = node.Assess(xml, context);
            using var a = first.Value;
            using var b = second.Value;
            Assert.Equal(valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid, first.Outcome);
            Assert.Equal(first.Outcome, second.Outcome);
            if (!valid) return;
            var value = a!.ReadAttributeItems(0).Single().QNameValue;
            var other = b!.ReadAttributeItems([], "", "type").Single().QNameValue;
            Assert.Equal((ns, "png"), (value.NamespaceUri, value.LocalName));
            Assert.Equal((ns, "png"), (other.NamespaceUri, other.LocalName));
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        }
    }

    /// <summary>Checks that unused types still bind imported enumerations in a closed catalog.</summary>
    /// <param name="change">Library variation.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData("original", NativeSchemaOutcome.Valid)]
    [InlineData("missing", NativeSchemaOutcome.Unsupported)]
    [InlineData("namespace", NativeSchemaOutcome.Invalid)]
    [InlineData("renamed", NativeSchemaOutcome.Invalid)]
    [InlineData("duplicate", NativeSchemaOutcome.Invalid)]
    [InlineData("identifier", NativeSchemaOutcome.Invalid)]
    [InlineData("integer", NativeSchemaOutcome.Unsupported)]
    public void ClosedLibrary(string change, NativeSchemaOutcome expected)
    {
        var files = Catalog("remote");
        files[Root] = files[Root].Replace("e:Picture", "xs:string", StringComparison.Ordinal);
        switch (change)
        {
            case "missing": files.Remove(Library); break;
            case "namespace": files[Library] = files[Library].Replace("remote", "Remote", StringComparison.Ordinal); break;
            case "renamed": files[Library] = files[Library].Replace("png", "gif", StringComparison.Ordinal); break;
            case "duplicate": files[Library] = files[Library].Replace("</xs:schema>", "<xs:notation name='png' public='again'/></xs:schema>", StringComparison.Ordinal); break;
            case "identifier": files[Library] = files[Library].Replace("public=\"image/png\"", "", StringComparison.Ordinal); break;
            case "integer": files[Library] = files[Library].Replace("xs:string", "xs:integer", StringComparison.Ordinal); break;
        }
        var scalar = NativeSchemaSession.Create(Root, files, Options);
        var node = NativeSchemaNodeDataSession.Create(Root, files, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }
}
