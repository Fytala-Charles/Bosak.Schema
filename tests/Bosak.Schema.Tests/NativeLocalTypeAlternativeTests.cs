// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies ordered local alternatives and retained declaration authority.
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
//                      | Charles Korthout | 0.2   | 29-11-2026     | Support equivalent fixed-one local type tables.                                          |
//                      | Charles Korthout | 0.3   | 29-11-2026     | Qualify local alternatives on an uncomposed catalog root.                                |
//                      | Charles Korthout | 0.4   | 29-11-2026     | Support local alternatives across one bounded catalog include.                           |
//                      | Charles Korthout | 0.5   | 29-11-2026     | Preserve include-local namespace prefixes in conditional tables.                         |
//                      | Charles Korthout | 0.6   | 29-11-2026     | Preserve shared prefix shadowing across one include.                                     |
//                      | Charles Korthout | 0.7   | 29-11-2026     | Keep catalog-root-only prefixes on their original components.                            |
//                      | Charles Korthout | 0.8   | 30-11-2026     | Preserve distinct original default namespace bindings.                                   |
//                      | Charles Korthout | 0.9   | 30-11-2026     | Qualify a bounded same-namespace include chain.                                          |
//                      | Charles Korthout | 0.10  | 30-11-2026     | Qualify sibling includes in the bounded conditional catalog.                             |
//                      | Charles Korthout | 0.11  | 30-11-2026     | Qualify four-document conditional include trees.                                         |
//                      | Charles Korthout | 0.12  | 30-11-2026     | Use the existing closed catalog document capacity.                                       |
//                      | Charles Korthout | 0.13  | 30-11-2026     | Qualify shared documents on acyclic include paths.                                       |
//                      | Charles Korthout | 0.14  | 30-11-2026     | Reuse one original schema for repeated include directives.                               |
//                      | Charles Korthout | 0.15  | 30-11-2026     | Assemble original schemas once across cyclic includes.                                   |
//                      | Charles Korthout | 0.16  | 30-11-2026     | Admit one closed foreign simple-type import for local tables.                            |
//                      | Charles Korthout | 0.17  | 30-11-2026     | Support two root-direct foreign simple-type imports.                                     |
//                      | Charles Korthout | 0.18  | 30-11-2026     | Use the existing catalog limit for direct simple-type imports.                           |
//                      | Charles Korthout | 0.19  | 30-11-2026     | Qualify independent same-namespace includes with direct imports.                         |
//                      | Charles Korthout | 0.20  | 30-11-2026     | Qualify sibling independent includes alongside imports.                                  |
//                      | Charles Korthout | 0.21  | 30-11-2026     | Qualify nested independent includes alongside direct imports.                            |
//                      | Charles Korthout | 0.22  | 30-11-2026     | Reuse shared and cyclic includes in mixed catalogs.                                      |
//                      | Charles Korthout | 0.23  | 30-11-2026     | Reuse foreign simple-type libraries for equivalent imports.                              |
//                      | Charles Korthout | 0.24  | 30-11-2026     | Admit same-namespace includes in imported simple-type libraries.                         |
//                      | Charles Korthout | 0.25  | 30-11-2026     | Admit a bounded transitive integer restriction import.                                   |
//                      | Charles Korthout | 0.26  | 30-11-2026     | Qualify bounded linear foreign integer import chains.                                    |
//                      | Charles Korthout | 0.27  | 30-11-2026     | Qualify branching foreign integer import trees.                                          |
//                      | Charles Korthout | 0.28  | 30-11-2026     | Qualify shared base libraries in acyclic import graphs.                                  |
//                      | Charles Korthout | 0.29  | 30-11-2026     | Reuse equivalent import directives in transitive catalogs.                               |
//                      | Charles Korthout | 0.30  | 30-11-2026     | Admit import cycles with acyclic type derivations.                                       |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Tests bounded local type tables over original untyped attributes.</summary>
public sealed class NativeLocalTypeAlternativeTests
{
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);
    private const string First = "<xs:alternative test=\"@kind='1'\" type='IntegerText'/>";
    private const string Second = "<xs:alternative test=\"@kind='2'\" type='DoubleText'/>";

    private static string Schema(string alternatives, string localAttributes = "") =>
        "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" +
        "<xs:complexType name='Base'><xs:simpleContent><xs:extension base='xs:string'>" +
        "<xs:attribute name='kind' type='xs:integer'/></xs:extension></xs:simpleContent></xs:complexType>" +
        Restriction("IntegerText", "integer") + Restriction("DoubleText", "double") +
        "<xs:complexType name='Unrelated'><xs:simpleContent><xs:extension base='xs:string'/></xs:simpleContent></xs:complexType>" +
        "<xs:element name='root'><xs:complexType><xs:sequence><xs:element name='item' type='Base' " + localAttributes + ">" +
        alternatives + "</xs:element></xs:sequence></xs:complexType></xs:element></xs:schema>";

    private static string Restriction(string name, string target) =>
        $"<xs:complexType name='{name}'><xs:simpleContent><xs:restriction base='Base'>" +
        $"<xs:assertion test='$value castable as xs:{target}'/></xs:restriction></xs:simpleContent></xs:complexType>";

    /// <summary>Both public facades select exact lexical attributes, apply the branch, and preserve XML.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LexicalSelectionAndFallback(bool data)
    {
        var source = Schema(First + Second);
        string[] valid =
        [
            "<root><item kind='1'>42</item></root>",
            "<root><item kind='2'>93.7</item></root>",
            "<root><item kind='01'>not numeric</item></root>",
            "<root><item>fallback</item></root>"
        ];
        string[] invalid =
        [
            "<root><item kind='1'>42.0</item></root>",
            "<root><item kind='2'>nan</item></root>",
            "<root><item kind='bad'>fallback attribute must still validate</item></root>"
        ];
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(source, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var owner = compiled.Value!;
            foreach (var xml in invalid)
            {
                var result = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, result.Outcome);
                Assert.Null(result.Value);
            }
            foreach (var xml in valid)
            {
                var result = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
                using var document = result.Value!;
                Assert.Equal(XElement.Parse(xml).Element("item")!.Value, document.ReadElement([0]).StringValue);
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
            }
        }
        else
        {
            var compiled = NativeSchemaSession.Create(source, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var owner = compiled.Value!;
            foreach (var xml in invalid)
            {
                var result = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, result.Outcome);
                Assert.Null(result.Value);
            }
            foreach (var xml in valid)
            {
                var result = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
                using var document = result.Value!;
                Assert.Equal(XElement.Parse(xml).Element("item")!.Value, document.ReadScalar(0).StringValue);
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
            }
        }
    }

    /// <summary>The original declaration remains canonical across distinct selected types.</summary>
    [Fact]
    public void FactsKeepDeclaredAndGoverningTypesSeparate()
    {
        var compiled = NativeNodeDataCore.Create(Schema(First + Second), Options);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        using var owner = compiled.Value!;
        using var integer = owner.Assess("<root><item kind='1'>42</item></root>", DateTimeOffset.UnixEpoch, 0).Value!;
        using var floating = owner.Assess("<root><item kind='2'>93.7</item></root>", DateTimeOffset.UnixEpoch, 0).Value!;
        var first = integer.Assessment.ElementFacts[1];
        var second = floating.Assessment.ElementFacts[1];
        Assert.Same(first.Declaration, second.Declaration);
        Assert.Equal("Base", first.NativeDeclaration!.Type.Name);
        Assert.Equal("IntegerText", first.NativeType.Name);
        Assert.Equal("DoubleText", second.NativeType.Name);
        Assert.Same(first.NativeDeclaration.Type, first.NativeType.DerivationBase);
        Assert.Same(first.NativeDeclaration.Type, second.NativeType.DerivationBase);
        Assert.Same(Assert.Single(integer.Assessment.DescendantAttributeFacts).Declaration,
            Assert.Single(floating.Assessment.DescendantAttributeFacts).Declaration);
        var atom = Assert.Single(first.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(first.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(integer.Assessment.Origin, atom.TypeEvidence.OriginalAssessment);
        integer.Dispose();
        Assert.Throws<ObjectDisposedException>(() => first.NativeType);
    }

    /// <summary>The first successful selector fixes the schema plan, even if assessment then fails.</summary>
    [Fact]
    public void FirstMatchDoesNotFallThroughOnInvalidContent()
    {
        var overlap = Second.Replace("'2'", "'1'", StringComparison.Ordinal);
        using var first = NativeSchemaSession.Create(Schema(First + overlap), Options).Value!;
        Assert.Equal(NativeSchemaOutcome.Invalid, first.Assess("<root><item kind='1'>93.7</item></root>", Context).Outcome);
        using var reversed = NativeSchemaSession.Create(Schema(overlap + First), Options).Value!;
        var result = reversed.Assess("<root><item kind='1'>93.7</item></root>", Context);
        Assert.Equal(NativeSchemaOutcome.Valid, result.Outcome);
        result.Value!.Dispose();
    }

    /// <summary>Substitutability and the prototype's input boundaries are explicit.</summary>
    [Fact]
    public void OutOfProfileAlternativesRefuse()
    {
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(
            Schema(First.Replace("IntegerText", "Unrelated", StringComparison.Ordinal)), Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(
            Schema("<xs:alternative type='IntegerText'/>"), Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(
            Schema(First, "maxOccurs='2'"), Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(
            Schema(string.Concat(Enumerable.Repeat(First, 5))), Options).Outcome);
        const string root = "https://type-table.test/root.xsd";
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root,
            new Dictionary<string,string> { [root] = Schema(First), ["https://type-table.test/unused.xsd"] = Schema(First) }, Options).Outcome);
        using var owner = NativeSchemaSession.Create(Schema(First), Options).Value!;
        var instanceType = owner.Assess("<root><item xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='Base' kind='1'>42</item></root>", Context);
        Assert.Equal(NativeSchemaOutcome.Unsupported, instanceType.Outcome);
        Assert.Null(instanceType.Value);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => owner.Assess("<root><item kind='1'>42</item></root>", Context, cancellation.Token));
    }

    /// <summary>Each same-name position selects independently and retains its own declaration.</summary>
    [Fact]
    public void SameNamePositionsKeepDistinctDeclarations()
    {
        var source = Pair(First + Second, First + Second);
        using var owner = NativeNodeDataCore.Create(source, Options).Value!;
        const string xml = "<root><item kind='1'>42</item><item kind='2'>93.7</item></root>";
        var assessed = owner.Assess(xml, DateTimeOffset.UnixEpoch, 0);
        Assert.Equal(NativeOutcome.Valid, assessed.Outcome);
        using var document = assessed.Value!;
        var positions = document.Assessment.ElementFacts;
        Assert.NotSame(positions[1].Declaration, positions[2].Declaration);
        Assert.Same(positions[1].NativeDeclaration!.Type, positions[2].NativeDeclaration!.Type);
        Assert.Equal("IntegerText", positions[1].NativeType.Name);
        Assert.Equal("DoubleText", positions[2].NativeType.Name);

        using var publicOwner = NativeSchemaSession.Create(source, Options).Value!;
        var valid = publicOwner.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, valid.Outcome);
        using var validated = valid.Value!;
        Assert.Equal("42", validated.ReadScalar(0).StringValue);
        Assert.Equal("93.7", validated.ReadScalar(1).StringValue);
        foreach (var invalid in new[]
        {
            "<root><item>one</item></root>",
            "<root><item>one</item><item>two</item><item>three</item></root>",
            "<root><item>one</item><item kind='1'>93.7</item></root>"
        })
        {
            var result = publicOwner.Assess(invalid, Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, result.Outcome);
            Assert.Null(result.Value);
        }
    }

    /// <summary>Same-name positions require the same ordered table and static context.</summary>
    [Fact]
    public void DifferentSameNameTablesRefuse()
    {
        foreach (var source in new[]
        {
            Pair(First + Second, Second + First),
            Pair(First, Second),
            Pair(First, First.Replace("IntegerText", "DoubleText", StringComparison.Ordinal)),
            Pair(First, First.Replace("test=", "xmlns:p='urn:different' test=", StringComparison.Ordinal)),
            Pair(First, First, "minOccurs='0'"),
            Pair(First, "")
        })
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(source, Options).Outcome);
    }

    /// <summary>Both catalog facades assess independent same-name positions with or without a self-include.</summary>
    [Fact]
    public void ClosedRootCatalogSupportsSameNamePositions()
    {
        const string root = "https://type-table.test/root.xsd";
        var schema = Pair(First + Second, First + Second);
        var catalog = new Dictionary<string, string> { [root] = schema };
        const string xml = "<root><item kind='1'>42</item><item kind='2'>93.7</item></root>";

        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = scalar.Value!;
        var scalarAssessment = scalarSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, scalarAssessment.Outcome);
        using var scalarDocument = scalarAssessment.Value!;
        Assert.Equal("93.7", scalarDocument.ReadScalar(1).StringValue);

        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        using var nodeSession = node.Value!;
        var nodeAssessment = nodeSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, nodeAssessment.Outcome);
        using var nodeDocument = nodeAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(nodeDocument.ExportXml())));

        catalog[root] = schema.Replace("<xs:complexType name='Base'>",
            "<xs:include schemaLocation='root.xsd'/><xs:complexType name='Base'>", StringComparison.Ordinal);
        var self = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, self.Outcome);
        using var selfSession = self.Value!;
        var selfAssessment = selfSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, selfAssessment.Outcome);
        selfAssessment.Value!.Dispose();
        var selfNode = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, selfNode.Outcome);
        selfNode.Value!.Dispose();
    }

    /// <summary>Both catalog facades preserve ordered selection across an include.</summary>
    /// <param name="sequenceInInclude">Places the sequence in the included document.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ClosedCatalogSupportsSingleInclude(bool sequenceInInclude)
    {
        const string root = "https://type-table.test/root.xsd";
        const string library = "https://type-table.test/lib/types.xsd";
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var rootSchema = XElement.Parse(Pair(First + Second, First + Second));
        var librarySchema = new XElement(xs + "schema", rootSchema.Attributes());
        foreach (var component in rootSchema.Elements(xs + (sequenceInInclude ? "element" : "complexType")).ToArray())
        {
            component.Remove();
            librarySchema.Add(component);
        }
        rootSchema.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "lib/types.xsd")));
        var catalog = new Dictionary<string, string> { [root] = rootSchema.ToString(), [library] = librarySchema.ToString() };
        const string xml = "<root><item kind='1'>42</item><item kind='2'>93.7</item></root>";

        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = scalar.Value!;
        var scalarAssessment = scalarSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, scalarAssessment.Outcome);
        using var scalarDocument = scalarAssessment.Value!;
        Assert.Equal("42", scalarDocument.ReadScalar(0).StringValue);
        Assert.Equal("93.7", scalarDocument.ReadScalar(1).StringValue);
        var invalid = scalarSession.Assess("<root><item kind='1'>42</item><item kind='1'>93.7</item></root>", Context);
        Assert.Equal(NativeSchemaOutcome.Invalid, invalid.Outcome);
        Assert.Null(invalid.Value);

        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        using var nodeSession = node.Value!;
        var nodeAssessment = nodeSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, nodeAssessment.Outcome);
        using var nodeDocument = nodeAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(nodeDocument.ExportXml())));

        librarySchema.SetAttributeValue(XNamespace.Xmlns + "extra", "urn:different");
        catalog[library] = librarySchema.ToString();
        using (var withLibraryPrefix = NativeSchemaSession.Create(root, catalog, Options).Value!)
        {
            var assessment = withLibraryPrefix.Assess(xml, Context);
            Assert.Equal(NativeSchemaOutcome.Valid, assessment.Outcome);
            assessment.Value!.Dispose();
        }

        rootSchema.SetAttributeValue(XNamespace.Xmlns + "extra", "urn:conflict");
        catalog[root] = rootSchema.ToString();
        var shadowed = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, shadowed.Outcome);
        using (var session = shadowed.Value!)
        {
            var assessment = session.Assess(xml, Context);
            Assert.Equal(NativeSchemaOutcome.Valid, assessment.Outcome);
            using var document = assessment.Value!;
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
        }

        librarySchema.Attribute(XNamespace.Xmlns + "extra")!.Remove();
        catalog[library] = librarySchema.ToString();
        var isolated = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, isolated.Outcome);
        using (var session = isolated.Value!)
        {
            var assessment = session.Assess(xml, Context);
            Assert.Equal(NativeSchemaOutcome.Valid, assessment.Outcome);
            assessment.Value!.Dispose();
        }
        rootSchema.Attribute(XNamespace.Xmlns + "extra")!.Remove();
        catalog[root] = rootSchema.ToString();
        librarySchema.SetAttributeValue("xmlns", "");
        catalog[library] = librarySchema.ToString();
        var explicitEmptyDefault = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, explicitEmptyDefault.Outcome);
        using (var session = explicitEmptyDefault.Value!)
        {
            var assessment = session.Assess(xml, Context);
            Assert.Equal(NativeSchemaOutcome.Valid, assessment.Outcome);
            assessment.Value!.Dispose();
        }
        librarySchema.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "../root.xsd")));
        catalog[library] = librarySchema.ToString();
        var cycle = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, cycle.Outcome);
        using var cycleSession = cycle.Value!;
        var cycleAssessment = cycleSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, cycleAssessment.Outcome);
        cycleAssessment.Value!.Dispose();
    }

    /// <summary>The facades reuse shared, repeated and cyclic includes within the document limit.</summary>
    [Fact]
    public void ClosedCatalogSupportsBoundedIncludeChain()
    {
        const string root = "https://type-table.test/root.xsd";
        const string middle = "https://type-table.test/lib/middle.xsd";
        const string leaf = "https://type-table.test/lib/leaf.xsd";
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var rootSchema = XElement.Parse(Pair(First + Second, First + Second));
        var declaration = rootSchema.Element(xs + "element")!;
        declaration.Remove();
        XElement Include(string location) => new(xs + "include", new XAttribute("schemaLocation", location));
        var middleSchema = new XElement(xs + "schema", rootSchema.Attributes(), Include("leaf.xsd"));
        foreach (var type in rootSchema.Elements(xs + "complexType").ToArray())
        {
            type.Remove();
            middleSchema.Add(type);
        }
        var leafSchema = new XElement(xs + "schema", rootSchema.Attributes(), declaration);
        rootSchema.AddFirst(Include("lib/middle.xsd"));
        var catalog = new Dictionary<string, string>
        {
            [root] = rootSchema.ToString(), [middle] = middleSchema.ToString(), [leaf] = leafSchema.ToString()
        };
        const string xml = "<root><item kind='1'>42</item><item kind='2'>93.7</item></root>";

        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = scalar.Value!;
        var scalarResult = scalarSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, scalarResult.Outcome);
        using var scalarDocument = scalarResult.Value!;
        Assert.Equal("93.7", scalarDocument.ReadScalar(1).StringValue);

        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        using var nodeSession = node.Value!;
        var nodeResult = nodeSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, nodeResult.Outcome);
        using var nodeDocument = nodeResult.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(nodeDocument.ExportXml())));

        rootSchema.AddFirst(Include("lib/leaf.xsd"));
        middleSchema.Element(xs + "include")!.Remove();
        catalog[root] = rootSchema.ToString();
        catalog[middle] = middleSchema.ToString();

        var siblings = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, siblings.Outcome);
        using var siblingSession = siblings.Value!;
        var siblingAssessment = siblingSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, siblingAssessment.Outcome);
        using var siblingDocument = siblingAssessment.Value!;
        Assert.Equal("93.7", siblingDocument.ReadScalar(1).StringValue);

        var siblingNode = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, siblingNode.Outcome);
        using var siblingNodeSession = siblingNode.Value!;
        var siblingNodeAssessment = siblingNodeSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, siblingNodeAssessment.Outcome);
        using var siblingNodeDocument = siblingNodeAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(siblingNodeDocument.ExportXml())));

        const string branch = "https://type-table.test/lib/branch.xsd";
        var branchSchema = new XElement(xs + "schema", rootSchema.Attributes());
        var baseType = middleSchema.Elements(xs + "complexType").Single(type => (string?)type.Attribute("name") == "Base");
        baseType.Remove();
        branchSchema.Add(baseType);
        middleSchema.AddFirst(Include("branch.xsd"));
        catalog[middle] = middleSchema.ToString();
        catalog[branch] = branchSchema.ToString();

        var fourDocuments = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, fourDocuments.Outcome);
        using var fourDocumentSession = fourDocuments.Value!;
        var fourDocumentAssessment = fourDocumentSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, fourDocumentAssessment.Outcome);
        using var fourDocumentResult = fourDocumentAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(fourDocumentResult.ExportXml())));

        var capacityCatalog = new Dictionary<string, string>(catalog);
        var parent = XElement.Parse(catalog[branch]);
        var parentUri = branch;
        for (var index = 5; index <= 8; index++)
        {
            var file = $"capacity-{index}.xsd";
            parent.AddFirst(Include(file));
            capacityCatalog[parentUri] = parent.ToString();
            parentUri = $"https://type-table.test/lib/{file}";
            parent = new XElement(xs + "schema", rootSchema.Attributes());
            capacityCatalog[parentUri] = parent.ToString();
        }

        var atCapacity = NativeSchemaSession.Create(root, capacityCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, atCapacity.Outcome);
        using var capacitySession = atCapacity.Value!;
        var capacityAssessment = capacitySession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, capacityAssessment.Outcome);
        using var capacityDocument = capacityAssessment.Value!;
        Assert.Equal("93.7", capacityDocument.ReadScalar(1).StringValue);

        parent.AddFirst(Include("excess.xsd"));
        capacityCatalog[parentUri] = parent.ToString();
        capacityCatalog["https://type-table.test/lib/excess.xsd"] = new XElement(xs + "schema", rootSchema.Attributes()).ToString();
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, capacityCatalog, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(root, capacityCatalog, Options).Outcome);

        leafSchema.AddFirst(Include("branch.xsd"));
        catalog[leaf] = leafSchema.ToString();
        var shared = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, shared.Outcome);
        using var sharedSession = shared.Value!;
        var sharedAssessment = sharedSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, sharedAssessment.Outcome);
        using var sharedDocument = sharedAssessment.Value!;
        Assert.Equal("93.7", sharedDocument.ReadScalar(1).StringValue);

        branchSchema.AddFirst(Include("../root.xsd"));
        catalog[branch] = branchSchema.ToString();
        var cycle = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, cycle.Outcome);
        using var cycleSession = cycle.Value!;
        var cycleAssessment = cycleSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, cycleAssessment.Outcome);
        cycleAssessment.Value!.Dispose();
        branchSchema.Element(xs + "include")!.Remove();
        catalog[branch] = branchSchema.ToString();

        rootSchema.AddFirst(Include("./lib/leaf.xsd"));
        catalog[root] = rootSchema.ToString();
        var repeated = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, repeated.Outcome);
        using var repeatedSession = repeated.Value!;
        var repeatedAssessment = repeatedSession.Assess(xml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, repeatedAssessment.Outcome);
        using var repeatedDocument = repeatedAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(repeatedDocument.ExportXml())));

        rootSchema.AddFirst(Include("root.xsd"));
        rootSchema.AddFirst(Include("missing.xsd"));
        catalog[root] = rootSchema.ToString();
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, catalog, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(root, catalog, Options).Outcome);
    }

    /// <summary>Local alternatives can use distinct attribute types from direct foreign simple-type imports.</summary>
    [Fact]
    public void CatalogSupportsDirectSimpleTypeImport()
    {
        const string root = "https://type-table.test/root.xsd";
        const string library = "https://type-table.test/kinds.xsd";
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var schema = XElement.Parse(Pair(First + Second, First + Second));
        schema.SetAttributeValue(XNamespace.Xmlns + "f", "urn:kinds");
        schema.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:kinds"),
            new XAttribute("schemaLocation", "kinds.xsd")));
        schema.Descendants(xs + "attribute").Single().SetAttributeValue("type", "f:Kind");
        const string types = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:kinds'>" +
            "<xs:simpleType name='Kind'><xs:restriction base='xs:integer'><xs:maxInclusive value='2'/>" +
            "</xs:restriction></xs:simpleType></xs:schema>";
        var catalog = new Dictionary<string, string> { [root] = schema.ToString(), [library] = types };
        const string valid = "<root><item kind='1'>42</item><item kind='02'>fallback</item></root>";
        const string invalid = "<root><item kind='1'>42</item><item kind='3'>fallback</item></root>";

        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = scalar.Value!;
        var scalarAssessment = scalarSession.Assess(valid, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, scalarAssessment.Outcome);
        using var scalarDocument = scalarAssessment.Value!;
        Assert.Equal("fallback", scalarDocument.ReadScalar(1).StringValue);
        var rejected = scalarSession.Assess(invalid, Context);
        Assert.Equal(NativeSchemaOutcome.Invalid, rejected.Outcome);
        Assert.Null(rejected.Value);

        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        using var nodeSession = node.Value!;
        var nodeAssessment = nodeSession.Assess(valid, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, nodeAssessment.Outcome);
        using var nodeDocument = nodeAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(valid), XElement.Parse(nodeDocument.ExportXml())));

        const string definitions = "https://type-table.test/definitions/kinds.xsd";
        var splitLibrary = XElement.Parse(types);
        var foreignType = splitLibrary.Element(xs + "simpleType")!;
        foreignType.Remove();
        var definitionSchema = new XElement(xs + "schema", splitLibrary.Attributes(), foreignType);
        splitLibrary.Add(new XElement(xs + "include", new XAttribute("schemaLocation", "definitions/kinds.xsd")));
        var splitCatalog = new Dictionary<string, string>(catalog)
        {
            [library] = splitLibrary.ToString(),
            [definitions] = definitionSchema.ToString()
        };
        var split = NativeSchemaSession.Create(root, splitCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, split.Outcome);
        using var splitSession = split.Value!;
        var splitAssessment = splitSession.Assess(valid, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, splitAssessment.Outcome);
        using var splitDocument = splitAssessment.Value!;
        Assert.Equal("fallback", splitDocument.ReadScalar(1).StringValue);
        Assert.Equal(NativeSchemaOutcome.Invalid, splitSession.Assess(invalid, Context).Outcome);

        const string baseUri = "https://type-table.test/base.xsd";
        var transitiveLibrary = XElement.Parse(types);
        transitiveLibrary.SetAttributeValue(XNamespace.Xmlns + "b", "urn:base");
        transitiveLibrary.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:base"),
            new XAttribute("schemaLocation", "base.xsd")));
        transitiveLibrary.Descendants(xs + "restriction").Single().SetAttributeValue("base", "b:Base");
        const string baseSchema = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:base'>" +
            "<xs:simpleType name='Base'><xs:restriction base='xs:integer'><xs:minInclusive value='1'/>" +
            "</xs:restriction></xs:simpleType></xs:schema>";
        var transitiveCatalog = new Dictionary<string, string>(catalog)
        {
            [library] = transitiveLibrary.ToString(),
            [baseUri] = baseSchema
        };
        var transitive = NativeSchemaNodeDataSession.Create(root, transitiveCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, transitive.Outcome);
        using var transitiveSession = transitive.Value!;
        var transitiveAssessment = transitiveSession.Assess(valid, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, transitiveAssessment.Outcome);
        transitiveAssessment.Value!.Dispose();
        Assert.Equal(NativeSchemaOutcome.Invalid,
            transitiveSession.Assess(valid.Replace("kind='02'", "kind='0'", StringComparison.Ordinal), Context).Outcome);

        const string terminalUri = "https://type-table.test/terminal.xsd";
        var extension = XElement.Parse(baseSchema);
        extension.SetAttributeValue(XNamespace.Xmlns + "t", "urn:terminal");
        extension.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:terminal"),
            new XAttribute("schemaLocation", "terminal.xsd")));
        var extensionRestriction = extension.Descendants(xs + "restriction").Single();
        extensionRestriction.SetAttributeValue("base", "t:Terminal");
        extensionRestriction.RemoveNodes();
        transitiveCatalog[baseUri] = extension.ToString();
        transitiveCatalog[terminalUri] = baseSchema.Replace("urn:base", "urn:terminal", StringComparison.Ordinal)
            .Replace("name='Base'", "name='Terminal'", StringComparison.Ordinal);

        var longer = NativeSchemaSession.Create(root, transitiveCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, longer.Outcome);
        using var longerSession = longer.Value!;
        var longerAssessment = longerSession.Assess(valid, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, longerAssessment.Outcome);
        longerAssessment.Value!.Dispose();
        Assert.Equal(NativeSchemaOutcome.Invalid,
            longerSession.Assess(valid.Replace("kind='02'", "kind='0'", StringComparison.Ordinal), Context).Outcome);

        transitiveLibrary.SetAttributeValue(XNamespace.Xmlns + "t", "urn:terminal");
        transitiveCatalog[library] = transitiveLibrary.ToString();
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, transitiveCatalog, Options).Outcome);
        transitiveLibrary.Attribute(XNamespace.Xmlns + "t")!.Remove();
        transitiveCatalog[library] = transitiveLibrary.ToString();

        const string siblingUri = "https://type-table.test/tree-sibling.xsd";
        var branchingRoot = XElement.Parse(catalog[root]);
        branchingRoot.SetAttributeValue(XNamespace.Xmlns + "s", "urn:sibling");
        branchingRoot.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:sibling"),
            new XAttribute("schemaLocation", "tree-sibling.xsd")));
        branchingRoot.Descendants(xs + "attribute").Single().Parent!.Add(
            new XElement(xs + "attribute", new XAttribute("name", "extra"), new XAttribute("type", "s:Base")));
        var branchingCatalog = new Dictionary<string, string>(transitiveCatalog)
        {
            [root] = branchingRoot.ToString(),
            [siblingUri] = baseSchema.Replace("urn:base", "urn:sibling", StringComparison.Ordinal)
                .Replace("value='1'", "value='5'", StringComparison.Ordinal)
        };
        var branching = NativeSchemaSession.Create(root, branchingCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, branching.Outcome);
        using var branchingSession = branching.Value!;
        var branchingXml = valid.Replace("kind='02'", "kind='02' extra='5'", StringComparison.Ordinal);
        var branchingAssessment = branchingSession.Assess(branchingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, branchingAssessment.Outcome);
        branchingAssessment.Value!.Dispose();
        Assert.Equal(NativeSchemaOutcome.Invalid,
            branchingSession.Assess(branchingXml.Replace("extra='5'", "extra='4'", StringComparison.Ordinal), Context).Outcome);

        transitiveLibrary.SetAttributeValue(XNamespace.Xmlns + "s", "urn:sibling");
        branchingCatalog[library] = transitiveLibrary.ToString();
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, branchingCatalog, Options).Outcome);
        transitiveLibrary.Attribute(XNamespace.Xmlns + "s")!.Remove();
        branchingCatalog[library] = transitiveLibrary.ToString();

        var sharedBase = XElement.Parse(branchingCatalog[siblingUri]);
        sharedBase.SetAttributeValue(XNamespace.Xmlns + "b", "urn:base");
        sharedBase.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:base"),
            new XAttribute("schemaLocation", "base.xsd")));
        sharedBase.Descendants(xs + "restriction").Single().SetAttributeValue("base", "b:Base");
        branchingCatalog[siblingUri] = sharedBase.ToString();

        var sharedGraph = NativeSchemaNodeDataSession.Create(root, branchingCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, sharedGraph.Outcome);
        using var sharedGraphSession = sharedGraph.Value!;
        var sharedGraphAssessment = sharedGraphSession.Assess(branchingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, sharedGraphAssessment.Outcome);
        using var sharedGraphDocument = sharedGraphAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(branchingXml), XElement.Parse(sharedGraphDocument.ExportXml())));

        var repeatedBaseImport = new XElement(xs + "import", new XAttribute("namespace", "urn:base"),
            new XAttribute("schemaLocation", "./base.xsd"));
        sharedBase.AddFirst(repeatedBaseImport);
        branchingCatalog[siblingUri] = sharedBase.ToString();

        var repeatedGraph = NativeSchemaSession.Create(root, branchingCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, repeatedGraph.Outcome);
        using var repeatedGraphSession = repeatedGraph.Value!;
        var repeatedGraphAssessment = repeatedGraphSession.Assess(branchingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, repeatedGraphAssessment.Outcome);
        repeatedGraphAssessment.Value!.Dispose();

        repeatedBaseImport.SetAttributeValue("namespace", "urn:wrong");
        branchingCatalog[siblingUri] = sharedBase.ToString();
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(root, branchingCatalog, Options).Outcome);
        repeatedBaseImport.SetAttributeValue("namespace", "urn:base");
        branchingCatalog[siblingUri] = sharedBase.ToString();

        var cyclicBase = XElement.Parse(branchingCatalog[baseUri]);
        cyclicBase.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:sibling"),
            new XAttribute("schemaLocation", "tree-sibling.xsd")));
        branchingCatalog[baseUri] = cyclicBase.ToString();
        var cyclicImports = NativeSchemaSession.Create(root, branchingCatalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, cyclicImports.Outcome);
        using var cyclicImportSession = cyclicImports.Value!;
        var cyclicImportAssessment = cyclicImportSession.Assess(branchingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, cyclicImportAssessment.Outcome);
        cyclicImportAssessment.Value!.Dispose();

        cyclicBase.SetAttributeValue(XNamespace.Xmlns + "s", "urn:sibling");
        cyclicBase.Descendants(xs + "restriction").Single().SetAttributeValue("base", "s:Base");
        branchingCatalog[baseUri] = cyclicBase.ToString();
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, branchingCatalog, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(root, branchingCatalog, Options).Outcome);

        var leaked = XElement.Parse(catalog[root]);
        leaked.SetAttributeValue(XNamespace.Xmlns + "b", "urn:base");
        leaked.Descendants(xs + "attribute").Single().SetAttributeValue("type", "b:Base");
        transitiveCatalog[root] = leaked.ToString();
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, transitiveCatalog, Options).Outcome);

        definitionSchema.SetAttributeValue("targetNamespace", "urn:wrong");
        splitCatalog[definitions] = definitionSchema.ToString();
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaNodeDataSession.Create(root, splitCatalog, Options).Outcome);

        catalog[library] = types.Replace("</xs:schema>", "<xs:complexType name='Foreign'/></xs:schema>",
            StringComparison.Ordinal);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, catalog, Options).Outcome);

        const string limits = "https://type-table.test/limits.xsd";
        schema.SetAttributeValue(XNamespace.Xmlns + "l", "urn:limits");
        schema.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:limits"),
            new XAttribute("schemaLocation", "limits.xsd")));
        schema.Descendants(xs + "attribute").Single().Parent!.Add(
            new XElement(xs + "attribute", new XAttribute("name", "limit"), new XAttribute("type", "l:Kind")));
        catalog[root] = schema.ToString();
        catalog[library] = types;
        catalog[limits] = types.Replace("urn:kinds", "urn:limits", StringComparison.Ordinal)
            .Replace("maxInclusive value='2'", "minInclusive value='5'", StringComparison.Ordinal);

        var siblings = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, siblings.Outcome);
        using var siblingSession = siblings.Value!;
        const string both = "<root><item kind='1' limit='5'>42</item><item kind='02' limit='6'>fallback</item></root>";
        var siblingAssessment = siblingSession.Assess(both, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, siblingAssessment.Outcome);
        using var siblingDocument = siblingAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(both), XElement.Parse(siblingDocument.ExportXml())));
        var invalidLimit = siblingSession.Assess(both.Replace("limit='6'", "limit='4'", StringComparison.Ordinal), Context);
        Assert.Equal(NativeSchemaOutcome.Invalid, invalidLimit.Outcome);
        Assert.Null(invalidLimit.Value);

        for (var index = 3; index <= 7; index++)
        {
            var file = $"kind-{index}.xsd";
            var ns = $"urn:kind:{index}";
            schema.AddFirst(new XElement(xs + "import", new XAttribute("namespace", ns),
                new XAttribute("schemaLocation", file)));
            catalog[$"https://type-table.test/{file}"] = types.Replace("urn:kinds", ns, StringComparison.Ordinal);
        }

        schema.SetAttributeValue(XNamespace.Xmlns + "seventh", "urn:kind:7");
        schema.Descendants(xs + "attribute").Single(attribute => (string?)attribute.Attribute("name") == "kind")
            .Parent!.Add(new XElement(xs + "attribute", new XAttribute("name", "last"),
                new XAttribute("type", "seventh:Kind")));
        catalog[root] = schema.ToString();
        var atCapacity = NativeSchemaSession.Create(root, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, atCapacity.Outcome);
        using var capacitySession = atCapacity.Value!;
        const string capacityXml = "<root><item kind='1' limit='5' last='2'>42</item><item kind='02'>fallback</item></root>";
        var capacityAssessment = capacitySession.Assess(capacityXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, capacityAssessment.Outcome);
        capacityAssessment.Value!.Dispose();
        var invalidLast = capacitySession.Assess(capacityXml.Replace("last='2'", "last='3'", StringComparison.Ordinal), Context);
        Assert.Equal(NativeSchemaOutcome.Invalid, invalidLast.Outcome);
        Assert.Null(invalidLast.Value);

        var mixed = new Dictionary<string, string>
        {
            [library] = types
        };
        var mixedSchema = XElement.Parse(schema.ToString());
        foreach (var directive in mixedSchema.Elements(xs + "import").Where(import =>
            (string?)import.Attribute("namespace") != "urn:kinds").ToArray())
            directive.Remove();
        mixedSchema.Descendants(xs + "attribute").Single(attribute => (string?)attribute.Attribute("name") == "last").Remove();
        mixedSchema.Descendants(xs + "attribute").Single(attribute => (string?)attribute.Attribute("name") == "limit")
            .SetAttributeValue("type", "Limit");
        mixedSchema.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "included.xsd")));
        mixed[root] = mixedSchema.ToString();
        const string included = "https://type-table.test/included.xsd";
        const string includedSchema = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns:f='urn:kinds'>" +
            "<xs:simpleType name='Limit'><xs:restriction base='xs:integer'><xs:minInclusive value='5'/>" +
            "</xs:restriction></xs:simpleType></xs:schema>";
        mixed[included] = includedSchema;
        var mixedResult = NativeSchemaNodeDataSession.Create(root, mixed, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, mixedResult.Outcome);
        using var mixedSession = mixedResult.Value!;
        var mixedAssessment = mixedSession.Assess(both, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, mixedAssessment.Outcome);
        mixedAssessment.Value!.Dispose();

        const string sibling = "https://type-table.test/sibling.xsd";
        mixedSchema.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "sibling.xsd")));
        mixedSchema.Descendants(xs + "attribute").Single(attribute => (string?)attribute.Attribute("name") == "limit")
            .Parent!.Add(new XElement(xs + "attribute", new XAttribute("name", "tail"), new XAttribute("type", "Tail")));
        mixed[root] = mixedSchema.ToString();
        mixed[sibling] = includedSchema.Replace("name='Limit'", "name='Tail'", StringComparison.Ordinal)
            .Replace("minInclusive value='5'", "maxInclusive value='9'", StringComparison.Ordinal);
        var mixedSiblings = NativeSchemaSession.Create(root, mixed, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, mixedSiblings.Outcome);
        using var mixedSiblingSession = mixedSiblings.Value!;
        var siblingXml = both.Replace("limit='5'", "limit='5' tail='9'", StringComparison.Ordinal);
        var mixedSiblingAssessment = mixedSiblingSession.Assess(siblingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, mixedSiblingAssessment.Outcome);
        mixedSiblingAssessment.Value!.Dispose();
        Assert.Equal(NativeSchemaOutcome.Invalid,
            mixedSiblingSession.Assess(siblingXml.Replace("tail='9'", "tail='10'", StringComparison.Ordinal), Context).Outcome);

        mixedSchema.Elements(xs + "include").Single(edge => (string?)edge.Attribute("schemaLocation") == "sibling.xsd")
            .Remove();
        mixed[root] = mixedSchema.ToString();
        var includeSource = XElement.Parse(includedSchema);
        includeSource.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "./sibling.xsd")));
        mixed[included] = includeSource.ToString();

        var mixedNested = NativeSchemaNodeDataSession.Create(root, mixed, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, mixedNested.Outcome);
        using var mixedNestedSession = mixedNested.Value!;
        var mixedNestedAssessment = mixedNestedSession.Assess(siblingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, mixedNestedAssessment.Outcome);
        using var mixedNestedDocument = mixedNestedAssessment.Value!;
        Assert.True(XNode.DeepEquals(XElement.Parse(siblingXml), XElement.Parse(mixedNestedDocument.ExportXml())));

        mixedSchema.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "sibling.xsd")));
        mixed[root] = mixedSchema.ToString();
        var sharedInclude = NativeSchemaSession.Create(root, mixed, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, sharedInclude.Outcome);
        using var sharedIncludeSession = sharedInclude.Value!;
        var sharedIncludeAssessment = sharedIncludeSession.Assess(siblingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, sharedIncludeAssessment.Outcome);
        sharedIncludeAssessment.Value!.Dispose();

        var siblingSource = XElement.Parse(mixed[sibling]);
        siblingSource.AddFirst(new XElement(xs + "include", new XAttribute("schemaLocation", "included.xsd")));
        mixed[sibling] = siblingSource.ToString();
        var cyclicInclude = NativeSchemaNodeDataSession.Create(root, mixed, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, cyclicInclude.Outcome);
        using var cyclicIncludeSession = cyclicInclude.Value!;
        var cyclicIncludeAssessment = cyclicIncludeSession.Assess(siblingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, cyclicIncludeAssessment.Outcome);
        cyclicIncludeAssessment.Value!.Dispose();

        var repeatedImport = new XElement(xs + "import", new XAttribute("namespace", "urn:kinds"),
            new XAttribute("schemaLocation", "./kinds.xsd"));
        mixedSchema.AddFirst(repeatedImport);
        mixed[root] = mixedSchema.ToString();
        var repeatedImportResult = NativeSchemaSession.Create(root, mixed, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, repeatedImportResult.Outcome);
        using var repeatedImportSession = repeatedImportResult.Value!;
        var repeatedImportAssessment = repeatedImportSession.Assess(siblingXml, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, repeatedImportAssessment.Outcome);
        repeatedImportAssessment.Value!.Dispose();

        repeatedImport.SetAttributeValue("namespace", "urn:wrong");
        mixed[root] = mixedSchema.ToString();
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(root, mixed, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaNodeDataSession.Create(root, mixed, Options).Outcome);
        repeatedImport.Remove();
        mixed[root] = mixedSchema.ToString();

        mixed[included] = includeSource.ToString().Replace("xs:integer", "f:Kind", StringComparison.Ordinal)
            .Replace("value=\"5\"", "value=\"1\"", StringComparison.Ordinal);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, mixed, Options).Outcome);

        schema.AddFirst(new XElement(xs + "import", new XAttribute("namespace", "urn:kind:8"),
            new XAttribute("schemaLocation", "kind-8.xsd")));
        catalog[root] = schema.ToString();
        catalog["https://type-table.test/kind-8.xsd"] = types.Replace("urn:kinds", "urn:kind:8", StringComparison.Ordinal);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, catalog, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(root, catalog, Options).Outcome);
    }

    private static string Pair(string first, string second, string attributes = "") =>
        Schema(first).Replace("</xs:sequence>",
            $"<xs:element name='item' type='Base' {attributes}>{second}</xs:element></xs:sequence>",
            StringComparison.Ordinal);

}
