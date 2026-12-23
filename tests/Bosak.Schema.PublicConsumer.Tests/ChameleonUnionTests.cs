// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Verify chameleon union and list projection in supplied catalogs.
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

/// <summary>Verifies simple type references projected into an including namespace.</summary>
public sealed class ChameleonUnionTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/types.xsd";
    private const string Types = """
        <xs:simpleType name="Choice">
          <xs:union memberTypes="  Seq   xs:int  " xmlns:chameleon0="urn:shadow">
            <xs:simpleType><xs:restriction base="Item"/></xs:simpleType>
          </xs:union>
        </xs:simpleType>
        <xs:simpleType name="Seq"><xs:list itemType="Item"/></xs:simpleType>
        <xs:simpleType name="Item">
          <xs:restriction base="xs:Name"><xs:maxLength value="4"/></xs:restriction>
        </xs:simpleType>
        """;

    private static Dictionary<string, string> Catalog(string types) => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:a"
                       xmlns="urn:a" xmlns:entry="urn:a" elementFormDefault="qualified">
              <xs:include schemaLocation="types.xsd"/>
              <xs:element name="root" type="Choice"/>
            </xs:schema>
            """,
        [Library] = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              {types}
            </xs:schema>
            """
    };

    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Checks list item order, whitespace, invalid items and an integer fallback.</summary>
    [Fact]
    public void ReadsProjectedValuesInBothSessions()
    {
        var catalog = Catalog(Types);
        using var scalar = NativeSchemaSession.Create(Root, catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Root, catalog, Options).Value!;
        catalog.Clear();
        const string xml = "<root xmlns='urn:a'>  ab  cde </root>";
        using var a = scalar.Assess(xml, Context).Value!;
        using var b = node.Assess(xml, Context).Value!;
        Assert.Equal(new[] { "ab", "cde" }, a.ReadRootItems().Select(x => x.StringValue));
        Assert.Equal(new[] { "ab", "cde" }, b.ReadElementItems([]).Select(x => x.StringValue));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        const string number = "<root xmlns='urn:a'>123</root>";
        using var c = scalar.Assess(number, Context).Value!;
        using var d = node.Assess(number, Context).Value!;
        Assert.Equal(123, (int)Assert.Single(c.ReadRootItems()).IntegerValue);
        Assert.Equal(123, (int)Assert.Single(d.ReadElementItems([])).IntegerValue);
        foreach (var text in new[] { "abcd efghi", "ab 123" })
        {
            var invalid = $"<root xmlns='urn:a'>{text}</root>";
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(invalid, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(invalid, Context).Outcome);
        }
    }

    /// <summary>Both sessions reject cycles, unresolved inline bases and unused bad declarations.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("Seq   xs:int", "Choice")]
    [InlineData("itemType=\"Item\"", "itemType=\"Choice\"")]
    [InlineData("base=\"Item\"", "base=\"entry:Item\"")]
    [InlineData("Seq   xs:int", "entry:Seq")]
    [InlineData("Seq   xs:int", "chameleon0:Seq")]
    [InlineData("Seq   xs:int", "Seq   xs:int")]
    public void RejectsUnresolvedTypeGraphs(string before, string after)
    {
        var types = Types.Replace(before, after);
        if (before == after)
            types += "<xs:simpleType name='Unused'><xs:list itemType='Missing'/></xs:simpleType>";
        var catalog = Catalog(types);
        var scalar = NativeSchemaSession.Create(Root, catalog, Options);
        var node = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
        Assert.Null(scalar.Value);
        Assert.Null(node.Value);
        Assert.Equal(scalar.Outcome, node.Outcome);
        Assert.NotEqual(NativeSchemaOutcome.Valid, scalar.Outcome);
    }
}
