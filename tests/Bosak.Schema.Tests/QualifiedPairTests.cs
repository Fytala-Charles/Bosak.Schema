// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks nullable choices and namespace identity for qualified element pairs.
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

namespace Bosak.Schema.Tests;

/// <summary>Checks nullable choices and namespace identity for qualified element pairs.</summary>
public sealed class QualifiedPairTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/item.xsd";


    private const string Choice = """
        <xs:complexType name="A"><xs:choice>
          <xs:element name="a"/>
          <xs:element name="b" minOccurs="0"/>
        </xs:choice></xs:complexType>
        <xs:element name="foo" type="e:A"/>
        """;

    private static string Entry(string content) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:entry"
                   xmlns:e="urn:entry" elementFormDefault="qualified">
          {content}
        </xs:schema>
        """;

    /// <summary>Checks empty content, both branches, order, multiplicity and namespace.</summary>
    [Fact]
    public void OptionalAlternative()
    {
        var compiled = NativeDecimalSchema.Compile(Entry(Choice), new(256, 256), default, 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        foreach (var child in new[] { "", "<a/>", "<b/>" })
            Assert.Equal(NativeOutcome.Valid, compiled.Value!.Assess($"<foo xmlns='urn:entry'>{child}</foo>").Outcome);
        foreach (var child in new[] { "<a/><b/>", "<b/><b/>", "<b xmlns=''/>", "<c/>" })
            Assert.Equal(NativeOutcome.Invalid, compiled.Value!.Assess($"<foo xmlns='urn:entry'>{child}</foo>").Outcome);
        var both = Choice.Replace("name=\"a\"", "name=\"a\" minOccurs=\"0\"");
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(Entry(both), new(256, 256), default, 1024).Outcome);
    }

    /// <summary>Checks that same-name imports remain available without capturing entry references.</summary>
    [Fact]
    public void ForeignGlobalIsDistinct()
    {
        var catalog = new Dictionary<string, string>
        {
            [Root] = Entry("""
                <xs:import namespace="urn:other" schemaLocation="item.xsd"/>
                <xs:element name="doc"><xs:complexType><xs:sequence>
                  <xs:element ref="e:item"/><xs:element ref="e:end"/>
                </xs:sequence></xs:complexType></xs:element>
                <xs:element name="item"/><xs:element name="end"/>
                """ + Choice),
            [Library] = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:other"
                           elementFormDefault="qualified"><xs:element name="item"/></xs:schema>
                """
        };
        var assembled = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
        var assembly = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var foreign = plan.Roots.Single(r => r.Root.NamespaceUri == "urn:other").Root;
        Assert.Equal(XName.Get("item", "urn:other"), foreign.ExpandedName);
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<item xmlns='urn:other'/>").Outcome);
        var result = plan.Assess("<doc xmlns='urn:entry'><item/><end/></doc>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var local = plan.Roots.Single(r => r.Root.ExpandedName == XName.Get("item", "urn:entry")).Root;
        Assert.Same(local, result.Value!.Elements[1].Declaration!.CanonicalDeclaration);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<doc xmlns='urn:entry'><item xmlns='urn:other'/><end/></doc>").Outcome);
    }
}
