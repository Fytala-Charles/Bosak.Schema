// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks required foreign elements and closed catalog boundaries.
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

/// <summary>Checks required foreign elements and closed catalog boundaries.</summary>
public sealed class ImportedSingletonElementTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/item.xsd";

    private static Dictionary<string, string> Catalog(string ns) => new()
    {
        [Root] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:entry"
                       xmlns:e="urn:entry" xmlns:p="urn:shadow" elementFormDefault="qualified">
              <xs:import namespace="{ns}" schemaLocation="item.xsd"/>
              <xs:complexType name="Record"><xs:sequence>
                <xs:element xmlns:p="{ns}" ref="p:item"/>
              </xs:sequence></xs:complexType>
              <xs:element name="doc" type="e:Record"/>
            </xs:schema>
            """,
        [Library] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="{ns}">
              <xs:element name="item"/>
            </xs:schema>
            """
    };

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    /// <summary>Checks singleton cardinality, exact names and original character data.</summary>
    /// <param name="ns">The namespace supplied by the library.</param>
    [Theory]
    [InlineData("remoteNS")]
    [InlineData("urn:remote")]
    public void RequiredChild(string ns)
    {
        var files = Catalog(ns);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        Check("<q:item> 007 </q:item>", NativeSchemaOutcome.Valid);
        Check("", NativeSchemaOutcome.Invalid);
        Check("<q:item/><q:item/>", NativeSchemaOutcome.Invalid);
        Check("<q:other/>", NativeSchemaOutcome.Invalid);
        Check("<item/>", NativeSchemaOutcome.Invalid);
        Check("<item xmlns='urn:shadow'/>", NativeSchemaOutcome.Invalid);
        Check($"<item xmlns='{ns.ToUpperInvariant()}'/>", NativeSchemaOutcome.Invalid);
        Check("<q:item><child/></q:item>", NativeSchemaOutcome.Unsupported);

        void Check(string child, NativeSchemaOutcome expected)
        {
            var xml = $"<doc xmlns='urn:entry' xmlns:q='{ns}'>{child}</doc>";
            var first = scalar.Assess(xml, context);
            var second = node.Assess(xml, context);
            using var a = first.Value;
            using var b = second.Value;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
            if (expected != NativeSchemaOutcome.Valid) return;
            Assert.Equal(" 007 ", a!.ReadScalar(0).StringValue);
            Assert.Equal(" 007 ", b!.ReadElement([0]).StringValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        }
    }

    /// <summary>Checks catalog errors and prevents wider reference forms from entering the profile.</summary>
    /// <param name="change">Change to the supplied documents.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("missing", NativeSchemaOutcome.Unsupported)]
    [InlineData("namespace", NativeSchemaOutcome.Invalid)]
    [InlineData("renamed", NativeSchemaOutcome.Invalid)]
    [InlineData("typed", NativeSchemaOutcome.Unsupported)]
    [InlineData("optional", NativeSchemaOutcome.Unsupported)]
    [InlineData("repeat", NativeSchemaOutcome.Unsupported)]
    [InlineData("path", NativeSchemaOutcome.Unsupported)]
    [InlineData("extra", NativeSchemaOutcome.Unsupported)]
    public void CatalogBoundaries(string change, NativeSchemaOutcome expected)
    {
        var files = Catalog(change == "path" ? "relative/path" : "remoteNS");
        switch (change)
        {
            case "missing": files.Remove(Library); break;
            case "namespace": files[Library] = files[Library].Replace("remoteNS", "remoteNs", StringComparison.Ordinal); break;
            case "renamed": files[Library] = files[Library].Replace("item", "other", StringComparison.Ordinal); break;
            case "typed": files[Library] = files[Library].Replace("name=", "type='xs:string' name=", StringComparison.Ordinal); break;
            case "optional": files[Root] = files[Root].Replace("ref=", "minOccurs='0' ref=", StringComparison.Ordinal); break;
            case "repeat": files[Root] = files[Root].Replace("ref=", "maxOccurs='2' ref=", StringComparison.Ordinal); break;
            case "extra": files[Library] = files[Library].Replace("</xs:schema>", "<xs:element name='other'/></xs:schema>", StringComparison.Ordinal); break;
        }
        var scalar = NativeSchemaSession.Create(Root, files, Options);
        var node = NativeSchemaNodeDataSession.Create(Root, files, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }
}
