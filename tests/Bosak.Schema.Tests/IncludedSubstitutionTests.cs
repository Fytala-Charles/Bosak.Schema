// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 24 December 2026
// PURPOSE              : Checks projected member provenance and local versus global particle identity.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 24-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks projected member provenance and local versus global particle identity.</summary>
public sealed class IncludedSubstitutionTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/item.xsd";


    private const string Entry = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:entry"
                   xmlns:e="urn:entry" xmlns:p="urn:shadow" elementFormDefault="qualified">
          <xs:include schemaLocation="item.xsd"/>
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="item" type="xs:string"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:element name="item"/>
        </xs:schema>
        """;
    private const string Included = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:p="urn:entry">
          <xs:element name="member" type="xs:int" substitutionGroup="p:item"/>
        </xs:schema>
        """;

    private static NativeResult<NativeSchemaAssembly> Assemble(string entry, string library) =>
        NativeDecimalSchema.AssembleCatalog(Root, new Dictionary<string, string>
            { [Root] = entry, [Library] = library }, default);

    /// <summary>Checks source identity, actual member selection and independent local string typing.</summary>
    [Fact]
    public void LocalVersusReference()
    {
        const string instance = "<root xmlns='urn:entry'><member>123</member></root>";
        foreach (bool reference in new[] { false, true })
        {
            var entry = reference ? Entry.Replace("name=\"item\" type=\"xs:string\"", "ref='e:item'") : Entry;
            var assembled = Assemble(entry, Included);
            Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
            var assembly = assembled.Value!;
            var name = XName.Get("member", "urn:entry");
            var origin = assembly.ChameleonElementOrigins[name];
            Assert.Equal(Library, origin.SourceUri);
            Assert.Equal("urn:entry", origin.EffectiveNamespace);
            var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
                assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
            Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
            var plan = compiled.Value!;
            var member = plan.Roots.Single(r => r.Root.ExpandedName == name).Root;
            var result = plan.Assess(instance);
            Assert.Equal(reference ? NativeOutcome.Valid : NativeOutcome.Invalid, result.Outcome);
            if (reference) Assert.Same(member, result.Value!.Elements[1].Declaration!.CanonicalDeclaration);
            var head = plan.Roots.Single(r => r.Root.Name == "item").Root;
            var exact = plan.Assess("<root xmlns='urn:entry'><item>abc</item></root>");
            Assert.Equal(NativeOutcome.Valid, exact.Outcome);
            var actual = exact.Value!.Elements[1].Declaration!.CanonicalDeclaration;
            if (reference) Assert.Same(head, actual);
            else
            {
                Assert.NotSame(head, actual);
                Assert.True(actual.Type.IsString);
            }
            Assert.Equal(NativeOutcome.Invalid, plan.Assess("<member xmlns='urn:entry'>2147483648</member>").Outcome);
        }
    }

    /// <summary>Checks that library affiliations cannot borrow bindings from the including document.</summary>
    [Fact]
    public void RejectsUnresolvedBindings()
    {
        foreach (var library in new[] { Included.Replace("urn:entry", "urn:foreign"),
                     Included.Replace("p:item", "e:item"), Included.Replace("p:item", "p:item p:other") })
            Assert.Equal(NativeOutcome.Unsupported, Assemble(Entry, library).Outcome);
    }

    /// <summary>Checks absent heads and collisions with an existing global declaration.</summary>
    [Fact]
    public void MissingHeadAndDuplicateMember()
    {
        var duplicate = Assemble(Entry, Included.Replace("name=\"member\"", "name='item'"));
        Assert.Equal(NativeOutcome.Invalid, duplicate.Outcome);
        Assert.Equal("Duplicate projected global element.", duplicate.Diagnostic);

        var assembled = Assemble(Entry, Included.Replace("p:item", "p:missing"));
        Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
        var assembly = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(assembly.Text, new(256, 256), default, 1024,
            assembly.SimpleTypeNamespaces, assembly.ChameleonOrigins, assembly.RedefinedComplexBase);
        Assert.Equal(NativeOutcome.Invalid, compiled.Outcome);
        Assert.Equal("The substitution head is absent from the closed schema.", compiled.Diagnostic);
    }
}
