// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies source-scoped default groups in bounded catalog compilation.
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
// ===========================================================================================================================================================
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Proves that catalog composition preserves source-local default groups.</summary>
public sealed class NativeCatalogDefaultContextTests
{
    private const string Root = "https://scope.test/root.xsd";
    private const string Child = "https://scope.test/child.xsd";
    private const string Plain = "https://scope.test/plain.xsd";
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string content, string attributes = "") =>
        $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' {attributes}>{content}</xs:schema>";

    private static string Owner(string name, string attributes = "") =>
        $"<xs:element name='{name}'><xs:complexType {attributes}/></xs:element>";

    private static string Group(string name, string attribute) =>
        $"<xs:attributeGroup name='{name}'><xs:attribute name='{attribute}' type='xs:decimal' use='required'/></xs:attributeGroup>";

    private static string Include(string path) => $"<xs:include schemaLocation='{path}'/>";

    /// <summary>Distinct defaults, explicit absence, and opt-out stay attached to the original owners.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SourceDefaultsDoNotLeak(bool data)
    {
        var catalog = new Dictionary<string, string>
        {
            [Root] = Schema(Include("child.xsd") + Include("child.xsd") + Include("plain.xsd") + Owner("entry") +
                Owner("opt", "defaultAttributesApply='false'"), "defaultAttributes='entryGroup'"),
            [Child] = Schema(Include("root.xsd") + Group("entryGroup", "n") + Group("childGroup", "m") + Owner("child"),
                "defaultAttributes='childGroup'"),
            [Plain] = Schema(Owner("plain") + "<xs:include xmlns:vc='http://www.w3.org/2007/XMLSchema-versioning' schemaLocation='missing.xsd' vc:minVersion='5'/>")
        };
        var original = catalog.ToArray();
        var compiled = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var assembly = compiled.Value!;
        Assert.Equal(2, assembly.DefaultContexts.Length);
        Assert.Equal(Root, assembly.DefaultContexts[0].SourceUri);
        Assert.Equal(Child, assembly.DefaultContexts[1].SourceUri);
        Assert.Equal(original, catalog.ToArray());

        if (data)
        {
            var result = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
            using var owner = result.Value!;
            var missing = owner.Assess("<entry/>", Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, missing.Outcome);
            Assert.Null(missing.Value);
            Assert.Equal(NativeSchemaOutcome.Invalid, owner.Assess("<child m='bad'/>", Context).Outcome);
            foreach (var xml in new[] { "<plain/>", "<opt/>" })
            {
                var valid = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Valid, valid.Outcome);
                using var document = valid.Value!;
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
            }
            using var value = owner.Assess("<child m='3'/>", Context).Value!;
            Assert.Equal("3", value.ReadAttribute([], "", "m").DecimalValue.ToInvariantString(256));
            value.Dispose();
            Assert.Throws<ObjectDisposedException>(() => value.ReadAttribute([], "", "m"));
        }
        else
        {
            var result = NativeSchemaSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
            using var owner = result.Value!;
            foreach (var xml in new[] { "<entry/>", "<entry n='bad'/>", "<child/>" })
            {
                var invalid = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
                Assert.Null(invalid.Value);
            }
            foreach (var xml in new[] { "<plain/>", "<opt/>", "<entry n='2'/>", "<child m='3'/>" })
            {
                var valid = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Valid, valid.Outcome);
                using var document = valid.Value!;
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
            }
        }
    }

    /// <summary>Default QNames resolve in source scope before flattening and preserve group authority.</summary>
    [Fact]
    public void QNameAndCanonicalUseAreSourceBound()
    {
        const string ns = "urn:scope";
        var catalog = new Dictionary<string, string>
        {
            [Root] = Schema(Include("child.xsd") + Owner("entry"), "targetNamespace='urn:scope' xmlns:p='urn:wrong'"),
            [Child] = Schema(Group("g", "n") + Owner("a") + Owner("b"),
                "targetNamespace='urn:scope' xmlns:p='urn:scope' defaultAttributes='p:g'")
        };
        var assembled = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
        var assembly = assembled.Value!;
        Assert.Equal(XName.Get("g", ns), Assert.Single(assembly.DefaultContexts).Group);
        var result = NativeNodeDataCore.Create(assembly.Text, Options, importedTypeNamespaces: assembly.SimpleTypeNamespaces,
            chameleonOrigins: assembly.ChameleonOrigins, catalogDefaults: assembly.DefaultContexts);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        using var owner = result.Value!;
        using var first = owner.Assess("<a xmlns='urn:scope' n='2'/>", DateTimeOffset.UnixEpoch, 0).Value!;
        using var second = owner.Assess("<b xmlns='urn:scope' n='3'/>", DateTimeOffset.UnixEpoch, 0).Value!;
        var fact = Assert.Single(first.Assessment.AttributeFacts);
        Assert.Same(fact.Declaration, Assert.Single(second.Assessment.AttributeFacts).Declaration);
        Assert.Same(fact.Type, Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems).TypeEvidence.DeclaredType);
        catalog[Child] = catalog[Child].Replace("xmlns:p='urn:scope'", "xmlns:p='urn:wrong'", StringComparison.Ordinal);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
    }

    /// <summary>A nested inline owner inherits its declaring source, while a referenced type keeps its own source.</summary>
    [Fact]
    public void NestedOwnersKeepTheirOriginalSource()
    {
        var body = "<xs:element name='parent'><xs:complexType defaultAttributesApply='false'>" +
            "<xs:sequence><xs:element name='inline'><xs:complexType/></xs:element>" +
            "<xs:element name='named' type='External'/></xs:sequence></xs:complexType></xs:element>";
        var catalog = new Dictionary<string, string>
        {
            [Root] = Schema(Include("child.xsd") + Group("entryGroup", "n") + body, "defaultAttributes='entryGroup'"),
            [Child] = Schema(Group("childGroup", "m") + "<xs:complexType name='External'/>", "defaultAttributes='childGroup'")
        };

        var result = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
        using var owner = result.Value!;
        var valid = owner.Assess("<parent><inline n='2'/><named m='3'/></parent>", Context);
        Assert.Equal(NativeSchemaOutcome.Valid, valid.Outcome);
        using var doc = valid.Value!;
        Assert.Equal("2", doc.ReadAttribute([0], "", "n").DecimalValue.ToInvariantString(256));
        Assert.Equal("3", doc.ReadAttribute([1], "", "m").DecimalValue.ToInvariantString(256));
        var invalid = owner.Assess("<parent><inline n='2'/><named n='3'/></parent>", Context);
        Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
        Assert.Null(invalid.Value);
    }

    /// <summary>Closed catalog, duplicate, namespace and cancellation boundaries are retained.</summary>
    [Fact]
    public void CompositionBoundariesRemainExplicit()
    {
        var catalog = new Dictionary<string, string>
        {
            [Root] = Schema(Include("child.xsd") + Group("g", "n") + Owner("entry"), "defaultAttributes='g'"),
            [Child] = Schema(Group("g", "m"))
        };
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(Root, catalog, Options).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleIncludes(Root, catalog, default).Outcome);
        catalog[Child] = Schema(Owner("foreign"), "targetNamespace='urn:foreign'");
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
        catalog.Remove(Child);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => NativeSchemaSession.Create(Root, catalog, Options, cancellation.Token));
    }
}
