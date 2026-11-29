// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies foreign empty complex types and closed attribute authority.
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

/// <summary>Verifies imported empty types through closed native catalogs.</summary>
public sealed class NativeForeignEmptyTypeTests
{
    private const string Root = "https://foreign-type.test/root.xsd";
    private const string First = "https://foreign-type.test/first.xsd";
    private const string Second = "https://foreign-type.test/second.xsd";
    private const string RootBindings = "xmlns:f='urn:first' xmlns:s='urn:second'";
    private const string FirstImport = "<xs:import namespace='urn:first' schemaLocation='first.xsd'/>";
    private const string SecondImport = "<xs:import namespace='urn:second' schemaLocation='second.xsd'/>";
    private const string EmptyType = "<xs:complexType name='Empty'/>";
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string body, string bindings = "") =>
        $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' {bindings}>{body}</xs:schema>";

    private static Dictionary<string, string> Catalog(string body) => new()
    {
        [Root] = Schema(FirstImport + SecondImport + body, RootBindings),
        [First] = Schema(EmptyType, "targetNamespace='urn:first'"),
        [Second] = Schema(EmptyType, "targetNamespace='urn:second'")
    };

    /// <summary>Flat global owners retain the imported type and reject undeclared attributes.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GlobalOwnersHaveClosedAttributes(bool data)
    {
        var catalog = Catalog("<xs:element name='a' type='f:Empty'/><xs:element name='b' type='s:Empty'/>");
        if (data)
        {
            var opened = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, opened.Outcome);
            using var owner = opened.Value!;
            var invalid = owner.Assess("<a extra='value'/>", Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
            Assert.Null(invalid.Value);
            using var valid = owner.Assess("<b><!--original--></b>", Context).Value!;
            Assert.True(XNode.DeepEquals(XElement.Parse("<b><!--original--></b>"), XElement.Parse(valid.ExportXml())));
        }
        else
        {
            var opened = NativeSchemaSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, opened.Outcome);
            using var owner = opened.Value!;
            var invalid = owner.Assess("<b xmlns:f='urn:first' f:extra='value'/>", Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
            Assert.Null(invalid.Value);
            using var valid = owner.Assess("<a/>", Context).Value!;
            Assert.Equal(0, valid.AttributeCount);
            Assert.True(XNode.DeepEquals(XElement.Parse("<a/>"), XElement.Parse(valid.ExportXml())));
            valid.Dispose();
            Assert.Throws<ObjectDisposedException>(() => valid.ExportXml());
        }
    }

    /// <summary>Nested elements retain separate declaration namespaces and canonical foreign type identities.</summary>
    [Fact]
    public void ImportedTypeIdentityIsSeparateFromTheElement()
    {
        var catalog = Catalog("<xs:element name='doc'><xs:complexType><xs:sequence>" +
            "<xs:element name='a' type='f:Empty'/><xs:element name='b' type='s:Empty'/>" +
            "<xs:element name='c' type='f:Empty'/></xs:sequence></xs:complexType></xs:element>");
        var built = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, built.Outcome);
        var assembly = built.Value!;
        Assert.Equal(2, assembly.ForeignEmptyTypes.Count);
        Assert.Contains(assembly.ForeignEmptyTypes.Values, type => type.SourceUri == First && type.NamespaceUri == "urn:first");
        var opened = NativeNodeDataCore.Create(assembly.Text, Options, importedTypeNamespaces: assembly.SimpleTypeNamespaces,
            chameleonOrigins: assembly.ChameleonOrigins, catalogDefaults: assembly.DefaultContexts,
            foreignGroups: assembly.ForeignGroups, foreignEmptyTypes: assembly.ForeignEmptyTypes);
        Assert.Equal(NativeOutcome.Valid, opened.Outcome);
        using var owner = opened.Value!;
        var invalid = owner.Assess("<doc><a/><b extra='value'/><c/></doc>", DateTimeOffset.UnixEpoch, 0);
        Assert.Equal(NativeOutcome.Invalid, invalid.Outcome);
        Assert.Null(invalid.Value);
        using var valid = owner.Assess("<doc><a/><b/><c/></doc>", DateTimeOffset.UnixEpoch, 0).Value!;
        var facts = valid.Assessment.ElementFacts;
        Assert.Equal("urn:first", facts[1].NativeType.NamespaceUri);
        Assert.Equal("urn:second", facts[2].NativeType.NamespaceUri);
        Assert.Equal("", facts[1].NativeDeclaration!.NamespaceUri);
        Assert.NotSame(facts[1].Type, facts[2].Type);
        Assert.Same(facts[1].Type, facts[3].Type);
        Assert.NotSame(facts[1].Declaration, facts[3].Declaration);
        valid.Dispose();
        Assert.Throws<ObjectDisposedException>(() => facts[1].NativeType);
    }

    /// <summary>Each referring source requires a direct import and foreign derivation is refused.</summary>
    [Fact]
    public void SourceImportAndShapeGuardsRemainExplicit()
    {
        const string included = "https://foreign-type.test/included.xsd";
        var catalog = Catalog("<xs:include schemaLocation='included.xsd'/><xs:element name='b' type='s:Empty'/>");
        catalog[included] = Schema("<xs:element name='a' type='f:Empty'/>", RootBindings);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);

        catalog[included] = Schema(FirstImport + "<xs:element name='a' type='f:Empty'/>", RootBindings);
        Assert.Equal(NativeOutcome.Valid, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
        catalog[included] = Schema(FirstImport + "<xs:complexType name='Derived'><xs:complexContent>" +
            "<xs:extension base='f:Empty'/></xs:complexContent></xs:complexType>", RootBindings);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);

        catalog = Catalog("<xs:element name='a' type='f:Empty'/>");
        catalog[First] = Schema(EmptyType, "targetNamespace='urn:wrong'");
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
        catalog.Remove(First);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root, catalog, default).Outcome);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => NativeSchemaSession.Create(Root, catalog, Options, cancellation.Token));
    }
}
