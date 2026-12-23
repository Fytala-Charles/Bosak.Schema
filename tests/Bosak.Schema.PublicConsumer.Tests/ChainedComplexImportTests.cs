// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks ordered children and document-relative resolution across two imports.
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

/// <summary>Checks ordered children and document-relative resolution across two imports.</summary>
public sealed class ChainedComplexImportTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Derived = "https://example.test/types/derived.xsd";
    private const string Basis = "https://example.test/types/base.xsd";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="main"
                       xmlns:m="main" xmlns:t="shadow" elementFormDefault="qualified">
              <xs:import namespace="derived" schemaLocation="types/derived.xsd"/>
              <xs:complexType name="Record"><xs:sequence>
                <xs:element name="item" type="t:Record" xmlns:t="derived"/>
              </xs:sequence></xs:complexType>
              <xs:element name="root" type="m:Record"/>
            </xs:schema>
            """,
        [Derived] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="derived"
                       xmlns:t="derived" elementFormDefault="qualified">
              <xs:import namespace="basis" schemaLocation="base.xsd"/>
              <xs:complexType name="Record"><xs:complexContent>
                <xs:extension xmlns:t="basis" base="t:Record"><xs:sequence>
                  <xs:element name="value"/>
                </xs:sequence></xs:extension>
              </xs:complexContent></xs:complexType>
            </xs:schema>
            """,
        [Basis] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="basis"
                       elementFormDefault="qualified">
              <xs:complexType name="Record"><xs:sequence>
                <xs:element name="value"/>
              </xs:sequence></xs:complexType>
            </xs:schema>
            """
    };

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    /// <summary>Checks exact expanded names, order and lexical preservation.</summary>
    /// <param name="children">Children of the imported record.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<b:value> 007 </b:value><a:value>two</a:value>", NativeSchemaOutcome.Valid)]
    [InlineData("<a:value/><b:value/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<b:value/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<a:value/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<value/><value/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<b:value/><a:value/><a:value/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<b:value><child/></b:value><a:value/>", NativeSchemaOutcome.Unsupported)]
    public void QualifiedChildren(string children, NativeSchemaOutcome expected)
    {
        var files = Catalog();
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<root xmlns='main' xmlns:a='derived' xmlns:b='basis'><item>{children}</item></root>";
        var first = scalar!.Assess(xml, context);
        var second = node!.Assess(xml, context);
        using var a = first.Value;
        using var b = second.Value;
        Assert.Equal(expected, first.Outcome);
        Assert.Equal(expected, second.Outcome);
        if (expected != NativeSchemaOutcome.Valid) return;
        Assert.Equal(" 007 ", a!.ReadScalar(0).StringValue);
        Assert.Equal("two", a.ReadScalar(1).StringValue);
        Assert.Equal(" 007 ", b!.ReadElement([0, 0]).StringValue);
        Assert.Equal("two", b.ReadElement([0, 1]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Validates both edges and keeps the accepted extension shape bounded.</summary>
    /// <param name="change">Change to the supplied documents.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData("missing-middle", NativeSchemaOutcome.Unsupported)]
    [InlineData("missing-base", NativeSchemaOutcome.Unsupported)]
    [InlineData("location", NativeSchemaOutcome.Unsupported)]
    [InlineData("middle-namespace", NativeSchemaOutcome.Invalid)]
    [InlineData("base-namespace", NativeSchemaOutcome.Invalid)]
    [InlineData("wrong-type", NativeSchemaOutcome.Invalid)]
    [InlineData("cycle", NativeSchemaOutcome.Unsupported)]
    [InlineData("optional", NativeSchemaOutcome.Unsupported)]
    [InlineData("unqualified", NativeSchemaOutcome.Unsupported)]
    [InlineData("integer", NativeSchemaOutcome.Unsupported)]
    public void CatalogBoundaries(string change, NativeSchemaOutcome expected)
    {
        var files = Catalog();
        switch (change)
        {
            case "missing-middle": files.Remove(Derived); break;
            case "missing-base": files.Remove(Basis); break;
            case "location": files["https://example.test/base.xsd"] = files[Basis]; files.Remove(Basis); break;
            case "middle-namespace": files[Derived] = files[Derived].Replace("derived", "Derived", StringComparison.Ordinal); break;
            case "base-namespace": files[Basis] = files[Basis].Replace("basis", "Basis", StringComparison.Ordinal); break;
            case "wrong-type": files[Basis] = files[Basis].Replace("Record", "Other", StringComparison.Ordinal); break;
            case "cycle": files[Derived] = files[Derived].Replace("base.xsd", "../entry.xsd", StringComparison.Ordinal); break;
            case "optional": files[Basis] = files[Basis].Replace("name=\"value\"", "name='value' minOccurs='0'", StringComparison.Ordinal); break;
            case "unqualified": files[Derived] = files[Derived].Replace("qualified", "unqualified", StringComparison.Ordinal); break;
            case "integer": files[Basis] = files[Basis].Replace("name=\"value\"", "name='value' type='xs:integer'", StringComparison.Ordinal); break;
        }
        var scalar = NativeSchemaSession.Create(Root, files, Options);
        var node = NativeSchemaNodeDataSession.Create(Root, files, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }
}
