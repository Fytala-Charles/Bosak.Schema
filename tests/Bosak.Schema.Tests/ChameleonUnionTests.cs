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

using Xunit;

namespace Bosak.Schema.Tests;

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

    /// <summary>Checks forward references and the identity of every named component.</summary>
    [Fact]
    public void RetainsOriginalOrdinalsAndProjectedReferences()
    {
        var catalog = Catalog(Types);
        var original = catalog[Library];
        var assembled = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
        var source = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(source.Text, new(256, 256), maxStringCharacters: 1024,
            importedTypeNamespaces: source.SimpleTypeNamespaces, chameleonOrigins: source.ChameleonOrigins);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        NativeType Find(string name, int ordinal)
        {
            var type = Assert.Single(compiled.Value!.NamedTypes, t => t.NamespaceUri == "urn:a" && t.Name == name);
            Assert.Equal(new NativeChameleonOrigin(Library, ordinal, "urn:a"), type.ChameleonOrigin);
            return type;
        }
        var choice = Find("Choice", 0);
        var sequence = Find("Seq", 1);
        var item = Find("Item", 2);
        Assert.Same(sequence, choice.UnionMembers[0]);
        Assert.Equal("int", choice.UnionMembers[1].Name);
        Assert.Same(item, choice.UnionMembers[2].DerivationBase);
        Assert.Same(item, sequence.ListItemType);
        Assert.Equal(original, catalog[Library]);
    }

    /// <summary>Ensures an entry binding cannot resolve an unbound or foreign member name.</summary>
    /// <param name="member">The member reference as written in the library.</param>
    [Theory]
    [InlineData("entry:Seq")]
    [InlineData("chameleon0:Seq")]
    [InlineData("Missing")]
    [InlineData("xs:date")]
    [InlineData("bad:prefix:Seq")]
    [InlineData("Seq Seq Seq Seq Seq Seq Seq Seq")]
    public void RefusesUnsupportedMembers(string member)
    {
        var catalog = Catalog(Types.Replace("Seq   xs:int", member));
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
    }
}
