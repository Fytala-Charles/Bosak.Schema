// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Verify metadata and positive integer facets on included simple type libraries.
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

/// <summary>Checks projected schema metadata and numeric value constraints.</summary>
public sealed class ProjectedRestrictionMetadataTests
{
    private const string Entry = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/types.xsd";
    private const string Definition = """
        <simpleType name="Code"><restriction base="positiveInteger">
          <totalDigits value="2"/>
        </restriction></simpleType>
        """;

    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static Dictionary<string, string> Catalog(string metadata, string body = Definition) => new()
    {
        [Entry] = """
            <schema xmlns="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:codes" xmlns:c="urn:codes">
              <include schemaLocation="types.xsd"/>
              <element name="root" type="c:Code"/>
            </schema>
            """,
        [Library] = $"<schema xmlns='http://www.w3.org/2001/XMLSchema' {metadata}>{body}</schema>"
    };

    /// <summary>Both sessions enforce positivity and totalDigits after projection.</summary>
    /// <param name="metadata">Attributes on the included schema.</param>
    [Theory]
    [InlineData("version='1.0' xml:lang='EN'")]
    [InlineData("version='1.0'")]
    [InlineData("xml:lang=' en-GB '")]
    [InlineData("version='1.1' xml:lang=''")]
    [InlineData("")]
    public void ChecksValueSpace(string metadata)
    {
        var catalog = Catalog(metadata);
        var original = catalog[Library];
        using var scalar = NativeSchemaSession.Create(Entry, catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Entry, catalog, Options).Value!;
        Assert.Equal(original, catalog[Library]);
        const string xml = "<root xmlns='urn:codes'>+0099</root>";
        using var a = scalar.Assess(xml, Context).Value!;
        using var b = node.Assess(xml, Context).Value!;
        Assert.Equal(99, (int)Assert.Single(a.ReadRootItems()).IntegerValue);
        Assert.Equal(99, (int)Assert.Single(b.ReadElementItems([])).IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        foreach (var value in new[] { "0", "-1", "100", "1.5" })
        {
            var invalid = $"<root xmlns='urn:codes'>{value}</root>";
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(invalid, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(invalid, Context).Outcome);
        }
    }

    /// <summary>Rejects malformed language tags and out-of-scope catalog attributes.</summary>
    /// <param name="metadata">Library attributes.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("xml:lang='en_US'", NativeSchemaOutcome.Invalid)]
    [InlineData("xml:lang='   '", NativeSchemaOutcome.Invalid)]
    [InlineData("xml:lang='EN' version='2.0'", NativeSchemaOutcome.Unsupported)]
    [InlineData("version='1.0' lang='EN'", NativeSchemaOutcome.Unsupported)]
    [InlineData("version='1.0' xml:space='preserve'", NativeSchemaOutcome.Unsupported)]
    [InlineData("version='1.0' targetNamespace='urn:codes'", NativeSchemaOutcome.Unsupported)]
    public void ChecksMetadata(string metadata, NativeSchemaOutcome expected) =>
        CheckRefusal(Catalog(metadata), expected);

    /// <summary>Checks capacity, component scope, unused declarations and entry isolation.</summary>
    [Fact]
    public void KeepsAdmissionLocal()
    {
        CheckRefusal(Catalog($"xml:lang='{new string('a', 257)}'"), NativeSchemaOutcome.Unsupported);
        CheckRefusal(Catalog("version='1.0'", Definition + "<element name='other' type='string'/>"),
            NativeSchemaOutcome.Unsupported);
        CheckRefusal(Catalog("version='1.0'", Definition +
            "<simpleType name='Other'><restriction base='date'/></simpleType>"), NativeSchemaOutcome.Unsupported);
        var catalog = Catalog("");
        catalog[Entry] = catalog[Entry].Replace("<schema ", "<schema version='1.0' ");
        CheckRefusal(catalog, NativeSchemaOutcome.Unsupported);
    }

    private static void CheckRefusal(Dictionary<string, string> catalog, NativeSchemaOutcome expected)
    {
        var scalar = NativeSchemaSession.Create(Entry, catalog, Options);
        var node = NativeSchemaNodeDataSession.Create(Entry, catalog, Options);
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
        Assert.Null(scalar.Value);
        Assert.Null(node.Value);
    }
}
