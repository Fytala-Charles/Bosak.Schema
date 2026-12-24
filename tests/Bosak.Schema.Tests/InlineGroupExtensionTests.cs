// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks base and declaration identity for an inline extension by a model group.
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

/// <summary>Checks base and declaration identity for an inline extension by a model group.</summary>
public sealed class InlineGroupExtensionTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/item.xsd";


    private const string Entry = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:include schemaLocation="item.xsd"/>
          <xs:complexType name="Base"><xs:sequence><xs:element name="first"/></xs:sequence></xs:complexType>
          <xs:element name="item"><xs:complexType><xs:complexContent>
            <xs:extension base="Base"><xs:group ref="tail"/></xs:extension>
          </xs:complexContent></xs:complexType></xs:element>
          <xs:element name="doc"><xs:complexType><xs:sequence>
            <xs:element ref="item"/>
          </xs:sequence></xs:complexType></xs:element>
        </xs:schema>
        """;

    private const string Group = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:group name="tail"><xs:sequence><xs:element name="last"/></xs:sequence></xs:group>
        </xs:schema>
        """;

    private static NativeResult<NativeDecimalSchema> Compile(string entry, string library)
    {
        var catalog = new Dictionary<string, string> { [Root] = entry, [Library] = library };
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Value!;
        return NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
    }

    /// <summary>Checks canonical base and element references on both assessment paths.</summary>
    [Fact]
    public void PreservesDerivation()
    {
        var compiled = Compile(Entry, Group);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var item = plan.Roots.Single(r => r.Root.Name == "item");
        Assert.Null(item.Root.Type.Name);
        Assert.Same(plan.NamedTypes.Single(t => t.Name == "Base"), item.Root.Type.DerivationBase);
        const string xml = "<item><first/><last/></item>";
        var direct = plan.Assess(xml);
        var wrapped = plan.Assess("<doc>" + xml + "</doc>");
        Assert.Equal(NativeOutcome.Valid, direct.Outcome);
        Assert.Equal(NativeOutcome.Valid, wrapped.Outcome);
        Assert.Same(item.Root, wrapped.Value!.Elements[1].Declaration!.CanonicalDeclaration);
        for (int i = 1; i <= 2; i++)
            Assert.Same(direct.Value!.Elements[i].Declaration, wrapped.Value.Elements[i + 1].Declaration);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<item><last/><first/></item>").Outcome);
    }

    /// <summary>Checks independent typing of the inherited and appended leaves.</summary>
    [Fact]
    public void MixedLeafTypes()
    {
        foreach (bool typedBase in new[] { true, false })
        {
            var entry = typedBase ? Entry.Replace("name=\"first\"", "name=\"first\" type='xs:string'") : Entry;
            var library = typedBase ? Group : Group.Replace("name=\"last\"", "name=\"last\" type='xs:string'");
            var plan = Compile(entry, library).Value!;
            var item = plan.Roots.Single(r => r.Root.Name == "item");
            Assert.Equal(typedBase, item.Children[0].Type.IsString);
            Assert.Equal(!typedBase, item.Children[1].Type.IsString);
            Assert.Equal(NativeOutcome.Valid, plan.Assess("<item><first>1</first><last>2</last></item>").Outcome);
        }
    }

    /// <summary>Checks missing references, duplicate groups and occurrence boundaries.</summary>
    [Fact]
    public void RequiresSingletonGroup()
    {
        Assert.Equal(NativeOutcome.Unsupported, Compile(Entry, Group.Replace("tail", "other")).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, Compile(Entry.Replace("<xs:group ", "<xs:group minOccurs='0' "), Group).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, Compile(Entry, Group.Replace("last", "first")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, Compile(Entry, Group.Replace("</xs:schema>",
            "<xs:group name='tail'><xs:sequence><xs:element name='x'/></xs:sequence></xs:group></xs:schema>")).Outcome);
    }
}
