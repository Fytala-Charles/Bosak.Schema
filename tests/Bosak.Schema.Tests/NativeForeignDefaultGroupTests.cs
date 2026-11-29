// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies bounded foreign default groups and original attribute forms.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 29-11-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.2   | 29-11-2026     | Keep the nonempty imported complex refusal explicit.                                     |
// ===========================================================================================================================================================
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Tests foreign default groups with local scalar uses and closed import authority.</summary>
public sealed class NativeForeignDefaultGroupTests
{
    private const string Root = "https://foreign.test/root.xsd";
    private const string Library = "https://foreign.test/library.xsd";
    private const string Import = "<xs:import namespace='urn:foreign' schemaLocation='library.xsd'/>";
    private const string ForeignGroup = "<xs:attributeGroup name='g'><xs:attribute name='amount' type='xs:decimal' use='required'/>" +
        "<xs:attribute name='day' type='xs:date'/></xs:attributeGroup>";
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string content, string attributes = "") =>
        $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' {attributes}>{content}</xs:schema>";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = Schema(Import + "<xs:element name='a'><xs:complexType/></xs:element>" +
            "<xs:element name='b'><xs:complexType/></xs:element>",
            "xmlns:f='urn:foreign' defaultAttributes='f:g'"),
        [Library] = Schema(ForeignGroup, "targetNamespace='urn:foreign' attributeFormDefault='qualified'")
    };

    /// <summary>Both facades retain foreign attribute namespaces, value semantics and export.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ForeignGroupPreservesQualifiedScalarUses(bool data)
    {
        const string valid = "<a xmlns:f='urn:foreign' f:amount='5.25' f:day='2000-01-02'/>";
        var invalid = new[] { "<a/>", "<a amount='5.25'/>", "<a xmlns:f='urn:foreign' f:amount='bad'/>" };
        var catalog = Catalog();
        if (data)
        {
            var opened = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, opened.Outcome);
            using var owner = opened.Value!;
            foreach (var input in invalid)
            {
                var refused = owner.Assess(input, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, refused.Outcome);
                Assert.Null(refused.Value);
            }
            var assessed = owner.Assess(valid, Context);
            Assert.Equal(NativeSchemaOutcome.Valid, assessed.Outcome);
            using var document = assessed.Value!;
            Assert.Equal("5.25", document.ReadAttribute([], "urn:foreign", "amount").DecimalValue.ToInvariantString(256));
            Assert.Equal(2000, document.ReadAttribute([], "urn:foreign", "day").DateValue.Year);
            Assert.True(XNode.DeepEquals(XElement.Parse(valid), XElement.Parse(document.ExportXml())));
            document.Dispose();
            Assert.Throws<ObjectDisposedException>(() => document.ReadAttribute([], "urn:foreign", "amount"));
        }
        else
        {
            var opened = NativeSchemaSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, opened.Outcome);
            using var owner = opened.Value!;
            foreach (var input in invalid)
            {
                var refused = owner.Assess(input, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, refused.Outcome);
                Assert.Null(refused.Value);
            }
            var assessed = owner.Assess(valid, Context);
            Assert.Equal(NativeSchemaOutcome.Valid, assessed.Outcome);
            using var document = assessed.Value!;
            Assert.Equal(2, document.AttributeCount);
            Assert.True(XNode.DeepEquals(XElement.Parse(valid), XElement.Parse(document.ExportXml())));
        }
    }

    /// <summary>The original group supplies one canonical declaration across different owners.</summary>
    [Fact]
    public void ReusesCanonicalForeignAttributeDeclaration()
    {
        var assembled = NativeDecimalSchema.AssembleCatalog(Root, Catalog(), default);
        Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
        var assembly = assembled.Value!;
        var result = NativeNodeDataCore.Create(assembly.Text, Options, importedTypeNamespaces: assembly.SimpleTypeNamespaces,
            chameleonOrigins: assembly.ChameleonOrigins, catalogDefaults: assembly.DefaultContexts, foreignGroups: assembly.ForeignGroups);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        using var owner = result.Value!;
        using var first = owner.Assess("<a xmlns:f='urn:foreign' f:amount='2'/>", DateTimeOffset.UnixEpoch, 0).Value!;
        using var second = owner.Assess("<b xmlns:f='urn:foreign' f:amount='3'/>", DateTimeOffset.UnixEpoch, 0).Value!;
        var attr = Assert.Single(first.Assessment.AttributeFacts);
        Assert.Same(attr.Declaration, Assert.Single(second.Assessment.AttributeFacts).Declaration);
        Assert.Equal("urn:foreign", attr.NativeDeclaration!.NamespaceUri);
        var atom = Assert.Single(attr.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(attr.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(first.Assessment.Origin, atom.TypeEvidence.OriginalAssessment);
    }

    /// <summary>Foreign defaults require a direct import, and nonempty complex components remain outside the profile.</summary>
    [Fact]
    public void ImportAndComponentBoundariesRemainExplicit()
    {
        var noImport = Catalog();
        noImport[Root] = noImport[Root].Replace(Import, "", StringComparison.Ordinal);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, noImport, default).Outcome);

        var missing = Catalog();
        missing.Remove(Library);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, missing, default).Outcome);

        var complex = Catalog();
        complex[Library] = Schema(ForeignGroup + "<xs:complexType name='External'><xs:sequence/></xs:complexType>",
            "targetNamespace='urn:foreign' attributeFormDefault='qualified'");
        var refused = NativeDecimalSchema.AssembleCatalog(Root, complex, default);
        Assert.Equal(NativeOutcome.Unsupported, refused.Outcome);
        Assert.Contains("Only empty foreign complex types", refused.Diagnostic!);
    }
}
