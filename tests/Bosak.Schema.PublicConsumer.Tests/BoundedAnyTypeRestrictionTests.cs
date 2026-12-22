// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Check independent implicit anyType ranges in both public sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks independent ranges in an implicit anyType sequence restriction.</summary>
public sealed class BoundedAnyTypeRestrictionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.org/doc.xsd";
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:include schemaLocation="base.xsd"/>
          <xs:element name="doc" type="Derived"/>
          <xs:complexType name="Derived"><xs:complexContent><xs:restriction base="Base">
            <xs:sequence>
              <xs:element name="a" maxOccurs="2"/>
              <xs:element name="b" maxOccurs="3"/>
            </xs:sequence>
          </xs:restriction></xs:complexContent></xs:complexType>
        </xs:schema>
        """;
    private const string Library = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="Base"><xs:sequence>
            <xs:element name="a" maxOccurs="5"/>
            <xs:element name="b" maxOccurs="4"/>
          </xs:sequence></xs:complexType>
        </xs:schema>
        """;

    private static Dictionary<string, string> Catalog(string root, string library) =>
        new() { [Root] = root, ["https://example.org/base.xsd"] = library };

    /// <summary>Checks ordered occurrences and expanded names in both public sessions.</summary>
    /// <param name="children">Content of the document element.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<a/><b/>", NativeSchemaOutcome.Valid)]
    [InlineData("<a/><a>v</a><b/><b/><b/>", NativeSchemaOutcome.Valid)]
    [InlineData("<a/><a/><a/><b/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a/><b/><b/><b/><b/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<b/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a/><b/><a/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a/><b xmlns='urn:other'/>", NativeSchemaOutcome.Invalid)]
    public void Assess(string children, NativeSchemaOutcome expected)
    {
        var catalog = Catalog(Schema, Library);
        using var scalar = NativeSchemaSession.Create(Root, catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Root, catalog, Options).Value!;
        var xml = $"<doc>{children}</doc>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
        if (expected != NativeSchemaOutcome.Valid) return;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a!.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b!.ExportXml())));
    }

    /// <summary>Checks widening and profile boundaries after a repeated first member.</summary>
    /// <param name="maximum">Second base maximum.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData(2, NativeSchemaOutcome.Invalid)]
    [InlineData(3, NativeSchemaOutcome.Valid)]
    [InlineData(5, NativeSchemaOutcome.Valid)]
    [InlineData(6, NativeSchemaOutcome.Unsupported)]
    public void SecondRange(int maximum, NativeSchemaOutcome expected)
    {
        var catalog = Catalog(Schema, Library.Replace("maxOccurs=\"4\"", $"maxOccurs='{maximum}'"));
        var scalar = NativeSchemaSession.Create(Root, catalog, Options);
        var node = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }
}
