// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Verify the private base and shared declarations of redefined mixed rows.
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

namespace Bosak.Schema.Tests;

/// <summary>Verifies private derivation and shared row declarations after redefinition.</summary>
public sealed class RedefinedMixedKeyProofTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/base.xsd";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:redefine schemaLocation="base.xsd">
                <xs:complexType name="Record"><xs:complexContent><xs:extension base="Record">
                  <xs:sequence><xs:element name="note">
                    <xs:complexType mixed="true"><xs:attribute name="code" type="xs:string"/></xs:complexType>
                  </xs:element></xs:sequence>
                </xs:extension></xs:complexContent></xs:complexType>
              </xs:redefine>
              <xs:element name="root">
                <xs:complexType><xs:sequence><xs:element ref="item" maxOccurs="unbounded"/></xs:sequence></xs:complexType>
                <xs:key name="ids"><xs:selector xpath=".//item/note"/><xs:field xpath="@code"/></xs:key>
              </xs:element>
              <xs:element name="item" type="Record"/>
            </xs:schema>
            """,
        [Library] = """
            <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema">
              <s:complexType name="Record"><s:sequence>
                <s:element name="title" type="s:string"/>
              </s:sequence></s:complexType>
            </s:schema>
            """
    };

    /// <summary>Checks the private original base and the declarations used for every row.</summary>
    [Fact]
    public void PreserveBase()
    {
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, Catalog(), default);
        Assert.Equal(NativeOutcome.Valid, assembly.Outcome);
        var source = assembly.Value!;
        var compiled = NativeDecimalSchema.Compile(source.Text, new(256, 256), default, 1024,
            source.SimpleTypeNamespaces, source.ChameleonOrigins, source.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var schema = compiled.Value!;
        var row = schema.Roots.Single(p => p.Root.Name == "item");
        var type = row.Root.Type;
        Assert.Equal("Record", type.Name);
        Assert.NotNull(type.DerivationBase);
        Assert.Null(type.DerivationBase.Name);
        Assert.DoesNotContain(type.DerivationBase, schema.NamedTypes);
        Assert.Same(type, schema.NamedTypes.Single(t => t.Name == "Record"));
        Assert.Equal("title", row.Children[0].Name);
        Assert.Equal(1, row.Children[0].MinOccurs);
        Assert.True(row.Children[1].Type.MixedContent);
        var result = schema.Assess("<root><item><title/><note code='a'/></item><item><title/><note code='b'/></item></root>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var elements = result.Value!.Elements;
        Assert.Same(row.Children[0], elements[2].Declaration);
        Assert.Same(row.Children[0], elements[5].Declaration);
        Assert.Same(row.Children[1], elements[3].Declaration);
        Assert.Same(row.Children[1], elements[6].Declaration);
    }
}
