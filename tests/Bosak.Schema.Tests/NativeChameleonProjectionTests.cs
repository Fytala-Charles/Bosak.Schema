// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies isolated chameleon scalar catalog projection and ownership.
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
//                      | Charles Korthout | 0.2   | 29-11-2026     | Verify original coordinates on canonical types and facts.                               |
//                      | Charles Korthout | 0.3   | 03-12-2026     | Verify original chameleon attribute wildcard fixtures and source coordinates             |
//                      | Charles Korthout | 0.4   | 03-12-2026     | Verify unchanged chameleon element wildcard fixtures                                     |
//                      | Charles Korthout | 0.5   | 03-12-2026     | Verify ctE018 source coordinates and original typed attributes                           |
//                      | Charles Korthout | 0.6   | 03-12-2026     | Verify ctE019 restriction attributes in an inline diagnostic schema                     |
//                      | Charles Korthout | 0.7   | 03-12-2026     | Verify original ctE019 catalog and projected global attribute coordinates                |
//                      | Charles Korthout | 0.8   | 03-12-2026     | Verify missing includes still refuse unresolved component references                    |
// ===========================================================================================================================================================
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Exercises closed-catalog chameleon projections through both owned sessions.</summary>
public sealed class NativeChameleonProjectionTests
{
    private const string Root = "https://projection.test/root.xsd";
    private const string Xsd = "http://www.w3.org/2001/XMLSchema";
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string content, string bindings = "") =>
        $"<xs:schema xmlns:xs='{Xsd}' {bindings}>{content}</xs:schema>";

    private static string Include(string location) => $"<xs:include schemaLocation='{location}'/>";
    private static string Type(string name, string basis, string facets = "") =>
        $"<xs:simpleType name='{name}'><xs:restriction base='{basis}'>{facets}</xs:restriction></xs:simpleType>";

    private static Dictionary<string, string> Catalog(string root, params (string Name, string Text)[] sources)
    {
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [Root] = root };
        foreach (var (name, text) in sources)
            catalog.Add(new Uri(new Uri(Root), name).AbsoluteUri, text);
        return catalog;
    }

    /// <summary>One source projects independently under two namespaces, with repeated includes and a cycle.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SharedLibraryUsesDistinctEffectiveTypes(bool data)
    {
        var root = Schema(
            "<xs:import namespace='urn:a' schemaLocation='a.xsd'/><xs:import namespace='urn:b' schemaLocation='b.xsd'/>" +
            "<xs:element name='a' type='a:D'/><xs:element name='b' type='b:D'/>",
            "xmlns:a='urn:a' xmlns:b='urn:b'");
        var library = Schema(Include("nested.xsd") + Include("nested.xsd") + "<xs:discarded vc:minVersion='5'/>" + Type("D", "Base"),
            "xmlns:vc='http://www.w3.org/2007/XMLSchema-versioning'");
        var nested = Schema(Include("library.xsd") + Type("Base", "xs:decimal", "<xs:minInclusive value='2'/>"),
            "elementFormDefault='qualified'");
        var catalog = Catalog(root, ("a.xsd", Schema(Include("library.xsd"), "targetNamespace='urn:a'")),
            ("b.xsd", Schema(Include("library.xsd"), "targetNamespace='urn:b'")),
            ("library.xsd", library), ("nested.xsd", nested));

        var assembled = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembled.Outcome);
        Assert.Equal(2, assembled.Value!.SimpleTypeNamespaces.Values.Count(value => value == "urn:a"));
        Assert.Equal(2, assembled.Value.SimpleTypeNamespaces.Values.Count(value => value == "urn:b"));
        var compiled = NativeDecimalSchema.Compile(assembled.Value.Text, new(256, 256), maxStringCharacters: 1024,
            importedTypeNamespaces: assembled.Value.SimpleTypeNamespaces, chameleonOrigins: assembled.Value.ChameleonOrigins);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var definitions = compiled.Value!.NamedTypes;
        var a = Assert.Single(definitions, type => type.Name == "D" && type.NamespaceUri == "urn:a");
        var b = Assert.Single(definitions, type => type.Name == "D" && type.NamespaceUri == "urn:b");
        Assert.NotSame(a, b);
        Assert.Equal(new NativeChameleonOrigin("https://projection.test/library.xsd", 3, "urn:a"), a.ChameleonOrigin);
        Assert.Equal(new NativeChameleonOrigin("https://projection.test/library.xsd", 3, "urn:b"), b.ChameleonOrigin);
        Assert.Equal(new NativeChameleonOrigin("https://projection.test/nested.xsd", 1, "urn:a"), a.DerivationBase!.ChameleonOrigin);
        Assert.Null(Assert.Single(definitions, type => type.Name == "decimal" && type.NamespaceUri == Xsd).ChameleonOrigin);
        Assert.Same(Assert.Single(definitions, type => type.Name == "Base" && type.NamespaceUri == "urn:a"), a.DerivationBase);
        Assert.Same(Assert.Single(definitions, type => type.Name == "Base" && type.NamespaceUri == "urn:b"), b.DerivationBase);
        Assert.Equal(library, catalog["https://projection.test/library.xsd"]);
        Assert.Equal(nested, catalog["https://projection.test/nested.xsd"]);

        using var core = NativeNodeDataCore.Create(assembled.Value.Text, Options,
            importedTypeNamespaces: assembled.Value.SimpleTypeNamespaces, chameleonOrigins: assembled.Value.ChameleonOrigins).Value!;
        using var native = core.Assess("<a>2</a>", DateTimeOffset.UnixEpoch, 0).Value!;
        var fact = Assert.Single(native.Assessment.ElementFacts);
        Assert.Equal(a.ChameleonOrigin, fact.NativeType.ChameleonOrigin);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(native.Assessment.Origin, atom.TypeEvidence.OriginalAssessment);
        native.Dispose();
        Assert.Throws<ObjectDisposedException>(() => fact.NativeType);

        if (data)
        {
            var opened = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, opened.Outcome);
            using var owner = opened.Value!;
            catalog.Clear();
            var invalid = owner.Assess("<a>1</a>", Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
            Assert.Null(invalid.Value);
            using var first = owner.Assess("<a>2</a>", Context).Value!;
            using var second = owner.Assess("<b>3</b>", Context).Value!;
            Assert.Equal("2", first.ReadElement([]).DecimalValue.ToInvariantString(256));
            Assert.Equal("3", second.ReadElement([]).DecimalValue.ToInvariantString(256));
            Assert.True(XNode.DeepEquals(XElement.Parse("<a>2</a>"), XElement.Parse(first.ExportXml())));
            first.Dispose();
            Assert.Throws<ObjectDisposedException>(() => first.ReadElement([]));
        }
        else
        {
            var opened = NativeSchemaSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, opened.Outcome);
            using var owner = opened.Value!;
            catalog.Clear();
            var invalid = owner.Assess("<a>1</a>", Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
            Assert.Null(invalid.Value);
            using var first = owner.Assess("<a>2</a>", Context).Value!;
            using var second = owner.Assess("<b>3</b>", Context).Value!;
            Assert.Equal("2", first.ReadRootScalar().DecimalValue.ToInvariantString(256));
            Assert.Equal("3", second.ReadRootScalar().DecimalValue.ToInvariantString(256));
            Assert.True(XNode.DeepEquals(XElement.Parse("<b>3</b>"), XElement.Parse(second.ExportXml())));
            second.Dispose();
            Assert.Throws<ObjectDisposedException>(() => second.ReadRootScalar());
        }
    }

    /// <summary>Namespace projection changes the base reference while keeping the QName literal in source scope.</summary>
    [Fact]
    public void QNameLiteralsRetainTheOriginalNamespace()
    {
        var catalog = Catalog(
            Schema(Include("library.xsd") + "<xs:element name='value' type='t:Choice'/>",
                "targetNamespace='urn:target' xmlns:t='urn:target' xmlns='urn:aggregate'"),
            ("library.xsd", Schema(
                Type("Base", "QName").Replace("<xs:restriction ", $"<xs:restriction xmlns='{Xsd}' ", StringComparison.Ordinal) +
                Type("Choice", "Base", "<xs:enumeration value='token'/><xs:enumeration value='chameleon0:token'/>"),
                "xmlns:chameleon0='urn:literal'")));
        var result = NativeSchemaSession.Create(Root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
        using var owner = result.Value!;
        const string unqualified = "<t:value xmlns:t='urn:target'>token</t:value>";
        var assessed = owner.Assess(unqualified, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, assessed.Outcome);
        using var first = assessed.Value!;
        Assert.Equal("", first.ReadRootScalar().QNameValue.NamespaceUri);

        const string prefixed = "<t:value xmlns:t='urn:target' xmlns:v='urn:literal'>v:token</t:value>";
        using var second = owner.Assess(prefixed, Context).Value!;
        Assert.Equal("urn:literal", second.ReadRootScalar().QNameValue.NamespaceUri);
        Assert.Equal(NativeSchemaOutcome.Invalid,
            owner.Assess("<value xmlns='urn:target'>token</value>", Context).Outcome);
    }

    /// <summary>Composes after conditional inclusion and keeps closed-catalog refusal boundaries.</summary>
    [Fact]
    public void FilteringAndRefusalBoundaries()
    {
        var root = Schema(Include("library.xsd") + "<xs:element name='value' type='t:D'/>",
            "targetNamespace='urn:target' xmlns:t='urn:target'");
        var scalar = Type("D", "xs:decimal");
        var excluded = "<xs:include schemaLocation='missing.xsd' vc:minVersion='5'/><xs:future vc:minVersion='5'/>";
        var filtered = Schema(excluded + scalar, "xmlns:vc='http://www.w3.org/2007/XMLSchema-versioning'");
        var catalog = Catalog(root, ("library.xsd", filtered));
        var valid = NativeSchemaSession.Create(Root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, valid.Outcome);
        valid.Value!.Dispose();
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleIncludes(Root, catalog, default).Outcome);
        var incompleteCatalog = Catalog(root);
        var omitted = NativeDecimalSchema.AssembleCatalog(Root, incompleteCatalog, default);
        Assert.Equal(NativeOutcome.Valid, omitted.Outcome);
        Assert.Empty(XElement.Parse(omitted.Value!.Text).Elements(XName.Get("include", "http://www.w3.org/2001/XMLSchema")));
        var incomplete = NativeSchemaSession.Create(Root, incompleteCatalog, Options);
        using var incompleteSession = incomplete.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, incomplete.Outcome);
        Assert.Null(incompleteSession);
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.AssembleCatalog(Root,
            Catalog(root, ("library.xsd", Schema(scalar, "targetNamespace='urn:other'"))), default).Outcome);
        Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.AssembleCatalog(Root,
            Catalog(root, ("library.xsd", Schema("<xs:import namespace='urn:target' schemaLocation='root.xsd'/>" + scalar))), default).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root,
            Catalog(root, ("library.xsd", Schema("<xs:complexType name='D'><xs:anyAttribute/></xs:complexType>"))), default).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root,
            Catalog(root, ("library.xsd", Schema(Type("D", "xs:string", "<xs:assertion test='true()'/>")))), default).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.AssembleCatalog(Root,
            Catalog(root, ("library.xsd", Schema(scalar + "<!--" + new string('x', 32768) + "-->"))), default).Outcome);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => NativeSchemaSession.Create(Root, catalog, Options, cancellation.Token));
    }

    /// <summary>Assesses unchanged wild011 fixtures using the recovered chameleon source.</summary>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the positive upstream instance.</param>
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void OriginalChameleonWildcard(bool data, bool valid) =>
        AssessOriginalWildcard("wild011", "wild009", data, valid);

    /// <summary>Assesses unchanged wild012 fixtures against the recovered chameleon source.</summary>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the positive upstream instance.</param>
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void OriginalChameleonElementWildcard(bool data, bool valid) =>
        AssessOriginalWildcard("wild012", "wild010", data, valid);

    private static void AssessOriginalWildcard(string schemaName, string instanceName, bool data, bool valid)
    {
        var include = schemaName + "inc.xsd";
        var dependency = "https://projection.test/" + include;
        const string ns = "http://eden.com/";
        var directory = Path.Combine(AppContext.BaseDirectory, "TestData", "ChameleonWildcard");
        var catalog = Catalog(File.ReadAllText(Path.Combine(directory, schemaName + ".xsd")),
            (include, File.ReadAllText(Path.Combine(directory, include))));
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembly.Outcome);
        Assert.Equal(new NativeChameleonOrigin(dependency, 0, ns),
            assembly.Value!.ChameleonElementOrigins[XName.Get("eden", ns)]);

        var xml = File.ReadAllText(Path.Combine(directory, instanceName + (valid ? ".v1.xml" : ".n1.xml")));
        var expected = valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var session = compiled.Value!;
            var result = session.Assess(xml, Context);
            Assert.Equal(expected, result.Outcome);
            using var document = result.Value;
            if (valid) Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document!.ExportXml())));
            else Assert.Null(document);
        }
        else
        {
            var compiled = NativeSchemaSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var session = compiled.Value!;
            var result = session.Assess(xml, Context);
            Assert.Equal(expected, result.Outcome);
            using var document = result.Value;
            if (valid) Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document!.ExportXml())));
            else Assert.Null(document);
        }
    }

    /// <summary>Assesses the original ctE018 catalog and checks typed attributes and source coordinates.</summary>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the original valid instance or an invalid integer control.</param>
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void OriginalChameleonExtension(bool data, bool valid)
    {
        const string dependency = "https://projection.test/ctE018_b.xsd";
        var directory = Path.Combine(AppContext.BaseDirectory, "TestData", "ChameleonExtension");
        var catalog = Catalog(File.ReadAllText(Path.Combine(directory, "ctE018_a.xsd")),
            ("ctE018_b.xsd", File.ReadAllText(Path.Combine(directory, "ctE018_b.xsd"))));
        var assembly = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
        Assert.Equal(NativeOutcome.Valid, assembly.Outcome);
        Assert.Equal(new NativeChameleonOrigin(dependency, 1, "a"),
            assembly.Value!.ChameleonComplexTypeOrigins[XName.Get("fooType", "a")]);
        Assert.Equal(new NativeChameleonOrigin(dependency, 2, "a"),
            assembly.Value.ChameleonAttributeGroupOrigins[XName.Get("grp", "a")]);

        var xml = File.ReadAllText(Path.Combine(directory, "ctE018.xml"));
        if (!valid) xml = xml.Replace("attrTest1=\"1\"", "attrTest1=\"bad\"", StringComparison.Ordinal);
        var expected = valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var session = compiled.Value!;
            var result = session.Assess(xml, Context);
            Assert.Equal(expected, result.Outcome);
            using var document = result.Value;
            if (!valid) { Assert.Null(document); return; }
            Assert.Equal(System.Numerics.BigInteger.One, document!.ReadAttribute([], "", "attrTest1").IntegerValue);
            Assert.Equal("b", document.ReadAttribute([], "", "attrTest2").StringValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
        }
        else
        {
            var compiled = NativeSchemaSession.Create(Root, catalog, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var session = compiled.Value!;
            var result = session.Assess(xml, Context);
            Assert.Equal(expected, result.Outcome);
            using var document = result.Value;
            if (!valid) { Assert.Null(document); return; }
            Assert.Equal(System.Numerics.BigInteger.One, document!.ReadAttribute(0).Value.IntegerValue);
            Assert.Equal("b", document.ReadAttribute(1).Value.StringValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
        }
    }

    /// <summary>Verifies explicit and inherited attribute uses in the ctE019 inline control.</summary>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the original valid instance or an invalid ID control.</param>
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void InlineRestrictionAttributeReferences(bool data, bool valid) =>
        AssessRestrictionAttributeReferences(data, valid, useCatalog: false);

    /// <summary>Verifies the original ctE019 catalog and global attribute provenance.</summary>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the original valid instance or an invalid ID control.</param>
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void OriginalRestrictionAttributeReferences(bool data, bool valid) =>
        AssessRestrictionAttributeReferences(data, valid, useCatalog: true);

    private static void AssessRestrictionAttributeReferences(bool data, bool valid, bool useCatalog)
    {
        const string dependency = "https://projection.test/ctE019_b.xsd";
        var directory = Path.Combine(AppContext.BaseDirectory, "TestData", "ChameleonRestriction");
        var rootText = File.ReadAllText(Path.Combine(directory, "ctE019_a.xsd"));
        var sourceText = File.ReadAllText(Path.Combine(directory, "ctE019_b.xsd"));
        var catalog = Catalog(rootText, ("ctE019_b.xsd", sourceText));
        var schema = rootText;
        if (useCatalog)
        {
            var assembly = NativeDecimalSchema.AssembleCatalog(Root, catalog, default);
            Assert.Equal(NativeOutcome.Valid, assembly.Outcome);
            Assert.Equal(new NativeChameleonOrigin(dependency, 2, "a"),
                assembly.Value!.ChameleonComplexTypeOrigins[XName.Get("fooType", "a")]);
            Assert.Equal(new NativeChameleonOrigin(dependency, 3, "a"),
                assembly.Value.ChameleonAttributeOrigins[XName.Get("attrTest1", "a")]);
            Assert.Equal(new NativeChameleonOrigin(dependency, 4, "a"),
                assembly.Value.ChameleonAttributeOrigins[XName.Get("attrTest2", "a")]);
        }
        else
        {
            var root = XElement.Parse(rootText);
            var source = XElement.Parse(sourceText);
            root.Element(XName.Get("include", Xsd))!.ReplaceWith(source.Elements());
            schema = root.ToString(SaveOptions.DisableFormatting);
        }
        var xml = File.ReadAllText(Path.Combine(directory, "ctE019.xml"));
        if (!valid) xml = xml.Replace("attrTest2=\"b\"", "attrTest2=\"1bad\"", StringComparison.Ordinal);
        var expected = valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;

        if (data)
        {
            var compiled = useCatalog ? NativeSchemaNodeDataSession.Create(Root, catalog, Options)
                : NativeSchemaNodeDataSession.Create(schema, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var session = compiled.Value!;
            var result = session.Assess(xml, Context);
            Assert.Equal(expected, result.Outcome);
            using var document = result.Value;
            if (!valid) { Assert.Null(document); return; }
            Assert.Equal(System.Numerics.BigInteger.One, document!.ReadAttribute([], "a", "attrTest1").IntegerValue);
            Assert.Equal("b", document.ReadAttribute([], "a", "attrTest2").StringValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
        }
        else
        {
            var compiled = useCatalog ? NativeSchemaSession.Create(Root, catalog, Options)
                : NativeSchemaSession.Create(schema, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var session = compiled.Value!;
            var result = session.Assess(xml, Context);
            Assert.Equal(expected, result.Outcome);
            using var document = result.Value;
            if (!valid) { Assert.Null(document); return; }
            Assert.Equal(2, document!.AttributeCount);
            Assert.Equal(System.Numerics.BigInteger.One, document.ReadAttribute(0).Value.IntegerValue);
            Assert.Equal("b", document.ReadAttribute(1).Value.StringValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
        }
    }
}
