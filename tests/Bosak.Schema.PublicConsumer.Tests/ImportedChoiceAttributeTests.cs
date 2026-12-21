// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check imported and local attribute declarations on a single choice branch.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks expanded names and values across a supplied attribute import.</summary>
public sealed class ImportedChoiceAttributeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/foreign.xsd";
    private const string Entry = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:local"
            xmlns:l="urn:local" xmlns:f="urn:foreign" elementFormDefault="qualified" attributeFormDefault="qualified">
          <xs:import namespace="urn:foreign" schemaLocation="foreign.xsd"/>
          <xs:attributeGroup name="codes">
            <xs:attribute name="code" use="required"/>
            <xs:attribute ref="f:code" use="required"/>
            <xs:attribute ref="f:count"/>
          </xs:attributeGroup>
          <xs:complexType name="Record"><xs:attributeGroup ref="l:codes"/></xs:complexType>
          <xs:element name="root"><xs:complexType><xs:choice>
            <xs:element name="item" type="l:Record"/>
          </xs:choice></xs:complexType></xs:element>
        </xs:schema>
        """;
    private const string Foreign = """
        <t:schema xmlns:t="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:foreign">
          <t:attribute name="code"/>
          <t:attribute name="count" type="t:integer"/>
        </t:schema>
        """;

    private static Dictionary<string, string> Files() => new() { [Root] = Entry, [Library] = Foreign };

    /// <summary>Reads both attributes independently using instance prefixes different from the schema.</summary>
    [Fact]
    public void ReadImportedAttributes()
    {
        const string xml = """
            <x:root xmlns:x="urn:local" xmlns:y="urn:foreign"><x:item x:code=" a " y:code=" b " y:count="+007"/></x:root>
            """;
        using var scalar = NativeSchemaSession.Create(Root, Files(), Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, Files(), Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(" a ", b.ReadAttribute([0], "urn:local", "code").StringValue);
        Assert.Equal(" b ", b.ReadAttribute([0], "urn:foreign", "code").StringValue);
        Assert.Equal(7, (int)b.ReadAttribute([0], "urn:foreign", "count").IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Rejects absent, unqualified, unknown or ill-typed uses.</summary>
    /// <param name="attributes">Invalid child attributes.</param>
    [Theory]
    [InlineData("x:code='a'")]
    [InlineData("y:code='a'")]
    [InlineData("code='a' y:code='b'")]
    [InlineData("x:code='a' y:code='b' y:other='c'")]
    [InlineData("x:code='a' y:code='b' y:count='NaN'")]
    public void InvalidUses(string attributes)
    {
        var xml = $"<x:root xmlns:x='urn:local' xmlns:y='urn:foreign'><x:item {attributes}/></x:root>";
        using var scalar = NativeSchemaSession.Create(Root, Files(), Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, Files(), Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
    }

    /// <summary>Requires a supplied library with supported global declarations.</summary>
    /// <param name="missing">Remove the library or change its type.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ClosedLibrary(bool missing)
    {
        var files = Files();
        if (missing) files.Remove(Library);
        else files[Library] = Foreign.Replace("t:integer", "t:date");
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Root, files, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
    }
}
