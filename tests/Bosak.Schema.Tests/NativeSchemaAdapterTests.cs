// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 November 2026
// PURPOSE              : Qualifies native assessment issuance and host lifetimes through real Core sessions.
// SPECIAL NOTES        : Internal Core 1.81.2 adapter; finite profile only, no public native factory.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-11-2026     | Implement internal native decimal Core adapter                                                 |
//                      | Charles Korthout | 0.2   | 15-11-2026     | Qualify remaining bounded admission, expiry and failure-cleanup controls                    |
//                      | Charles Korthout | 0.3   | 07-12-2026     | Verify declaration-free root provenance and patterned string assessment.                  |
//                      | Charles Korthout | 0.4   | 07-12-2026     | Verify constraint owner, selected scalar type and nested refusal.                         |
//                      | Charles Korthout | 0.5   | 07-12-2026     | Verify schema-supplied text, original-node identity and bounded export retry.            |
//                      | Charles Korthout | 0.6   | 08-12-2026     | Qualify default application on empty optional mixed validation roots.                    |
//                      | Charles Korthout | 0.7   | 08-12-2026     | Verify direct anySimpleType identity and lexical-only default retention.                |
//                      | Charles Korthout | 0.8   | 08-12-2026     | Verify unbounded optional-ID reference identity and assessment limits.                  |
//                      | Charles Korthout | 0.9   | 08-12-2026     | Prove schema-supplied ID binding, collision and detached export.                          |
//                      | Charles Korthout | 0.10  | 08-12-2026     | Verify a root-owned ID default resolves its child reference.                            |
//                      | Charles Korthout | 0.11  | 08-12-2026     | Verify paired ID and IDREF defaults in either declaration order.                        |
//                      | Charles Korthout | 0.12  | 08-12-2026     | Verify schema-supplied IDREFS item identity, bindings and export.                        |
//                      | Charles Korthout | 0.13  | 08-12-2026     | Verify multiple nested ID defaults and their original owner.                            |
//                      | Charles Korthout | 0.14  | 08-12-2026     | Verify supplied fixed text and original named mixed type identity.                      |
//                      | Charles Korthout | 0.15  | 08-12-2026     | Apply schema-supplied fixed text on the qualified empty named mixed root.                |
//                      | Charles Korthout | 0.16  | 08-12-2026     | Verify named complex choice branch identity, bounds and fixed attribute.                 |
//                      | Charles Korthout | 0.17  | 08-12-2026     | Verify implicit anySimpleType identity and fixed attribute comparison.                   |
//                      | Charles Korthout | 0.18  | 08-12-2026     | Verify omitted implicit fixed attribute type and qualified export.                       |
//                      | Charles Korthout | 0.19  | 08-12-2026     | Verify grouped choice attribute ownership and global reference identity.                |
//                      | Charles Korthout | 0.20  | 08-12-2026     | Verify implicit grouped and direct attribute types through both facades.                |
//                      | Charles Korthout | 0.21  | 08-12-2026     | Verify grouped implicit omission and detached child export.                             |
//                      | Charles Korthout | 0.22  | 08-12-2026     | Verify the bounded purchase-order maximum and validity checks.                          |
//                      | Charles Korthout | 0.23  | 08-12-2026     | Verify preserved unbounded occurrence and two-item assessment capacity.                  |
//                      | Charles Korthout | 0.24  | 08-12-2026     | Verify omitted country values on both original address owners.                          |
//                      | Charles Korthout | 0.25  | 15-12-2026     | Verify direct and extended anySimpleType text and untypedAtomic type identity.           |
//                      | Charles Korthout | 0.26  | 20-12-2026     | Verify canonical implicit choice attribute types and untypedAtomic values.               |
//                      | Charles Korthout | 0.27  | 21-12-2026     | Verify imported choice declarations and canonical implicit type identity.               |
//                      | Charles Korthout | 0.28  | 21-12-2026     | Verify supplied fixed integers retain the anonymous owner's declaration and path.       |
//                      | Charles Korthout | 0.29  | 21-12-2026     | Verify provenance for repeated named owners with a group.                                |
//                      | Charles Korthout | 0.30  | 21-12-2026     | Verify repeated substitution and local scalar declaration identity.                      |
//                      | Charles Korthout | 0.31  | 21-12-2026     | Verify identity default provenance after attribute assertion evaluation.                 |
//                      | Charles Korthout | 0.32  | 21-12-2026     | Check repeated QName attribute facts and original owner paths.                           |
//                      | Charles Korthout | 0.33  | 21-12-2026     | Verify inherited attribute and derived text identities for paired assertions.            |
//                      | Charles Korthout | 0.34  | 21-12-2026     | Verify referenced global attribute declaration and canonical anySimpleType identity.     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Bosak.XPath.Api;
using Bosak.XPath.Api.Schema;
using Bosak.XPath.Core.Schema;
using Bosak.XPath.Core.Xdm;
using Bosak.XPath.Providers.Xml;
using Bosak.XPath.Runtime.Vm;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Qualifies native assessment issuance and host lifetimes through real Core sessions.</summary>
public sealed class NativeSchemaAdapterTests
{
    private static SchemaQueryLimits Limits => new(1, 4, 1, 256, 256);
    private static readonly Episode Context = new(new DateTimeOffset(2026, 11, 15, 12, 0, 0, TimeSpan.Zero), 60);

    /// <summary>Checks reference identity, ID validation, and the capacity boundary.</summary>
    [Fact]
    public void UnboundedOptionalIdReference_PreservesGlobalDeclaration()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="doc"><xs:complexType><xs:sequence>
                <xs:element ref="para" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name="para"><xs:complexType><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="id" type="xs:ID"/>
              </xs:extension></xs:simpleContent></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string instance = "<doc><para/><para id='p2'/></doc>";
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var target = Assert.Single(plan.Roots, root => root.Root.Name == "para").Root;
        var particle = Assert.Single(plan.Children);
        Assert.Same(target, particle.CanonicalDeclaration);
        Assert.Equal(int.MaxValue, particle.MaxOccurs);
        var provider = new NativeSchemaProvider(plan);
        using var session = Session(provider);
        using var input = Input(instance);
        var result = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Valid, result.Status);
        var originalDeclaration = provider.ResolveElementDeclaration(new("", "para"), default).Value;
        Assert.All(result.ElementFacts.Skip(1), fact => Assert.Same(originalDeclaration, fact.Declaration));

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        var cases = new[]
        {
            (instance, NativeSchemaOutcome.Valid),
            ("<doc/>", NativeSchemaOutcome.Invalid),
            ("<doc><para id='p'/><para id='p'/></doc>", NativeSchemaOutcome.Invalid),
            ("<doc><para id='bad id'/></doc>", NativeSchemaOutcome.Invalid),
            ("<doc>" + string.Concat(Enumerable.Repeat("<para/>", 16)) + "</doc>", NativeSchemaOutcome.Valid),
            ("<doc>" + string.Concat(Enumerable.Repeat("<para/>", 17)) + "</doc>", NativeSchemaOutcome.Unsupported)
        };
        foreach (var (xml, expected) in cases)
        {
            var a = native.Assess(xml, context);
            var b = data.Assess(xml, context);
            using var nativeDocument = a.Value;
            using var dataDocument = b.Value;
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
        }
    }

    /// <summary>Checks that omitted ID defaults bind to their original child in both facades.</summary>
    [Fact]
    public void ReferencedChildIdDefault_ParticipatesInValidationRootUniqueness()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="doc"><xs:complexType><xs:sequence>
                <xs:element ref="para" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name="para"><xs:complexType><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="id" type="xs:ID" default=" para001 "/>
              </xs:extension></xs:simpleContent></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string positive = "<doc><para/><!--keep--><para id='para002'/></doc>";
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var target = Assert.Single(plan.Roots, root => root.Root.Name == "para");
        var declaration = Assert.Single(target.AttributeUses);
        var provider = new NativeSchemaProvider(plan);
        using var session = Session(provider);
        using var input = Input(positive);
        var result = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Valid, result.Status);
        var fact = result.DescendantAttributeFacts[0];
        Assert.Same(declaration, fact.NativeDeclaration);
        Assert.Equal(0, Assert.Single(fact.OwnerElementPath));
        Assert.Equal(" para001 ", fact.SchemaSpecifiedText);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(provider.TypeComponent(declaration.Type), atom.TypeEvidence.ActualType);
        Assert.DoesNotContain("para001", input.Root.ToXmlString());

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[] { "<doc><para/><para id='para001'/></doc>", "<doc><para/><para/></doc>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var a = native.Assess(positive, context);
        var b = data.Assess(positive, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("para001", nativeDocument!.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("para001", dataDocument!.ReadAttribute([0], "", "id").StringValue);
        var expected = XElement.Parse("<doc><para id=' para001 '/><!--keep--><para id='para002'/></doc>");
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport)));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport)));
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    /// <summary>Verifies that a root-owned ID default resolves a child reference and exports on the root.</summary>
    [Fact]
    public void NamedRootIdDefault_BindsChildReference()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="ids"><xs:sequence>
                <xs:element name="ref" type="xs:IDREF"/>
              </xs:sequence><xs:attribute name="id" type="xs:ID" default="zxc"/></xs:complexType>
              <xs:element name="root" type="ids"/>
            </xs:schema>
            """;
        const string matching = "<root><!--keep--><ref>zxc</ref></root>";
        using var fixture = new NodeData.Fixture(schema, matching);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.AttributeFacts);
        Assert.Empty(fact.OwnerElementPath);
        Assert.Equal("zxc", fact.SchemaSpecifiedText);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fixture.Provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", "ID"), default).Value,
            atom.TypeEvidence.ActualType);
        Assert.DoesNotContain("id=", fixture.Input.Root.ToXmlString());

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var (xml, expected) in new[]
        {
            ("<root><ref>abc</ref></root>", NativeSchemaOutcome.Invalid),
            ("<root id='abc'><ref>zxc</ref></root>", NativeSchemaOutcome.Invalid),
            ("<root id='abc'><ref>abc</ref></root>", NativeSchemaOutcome.Valid),
            ("<root/>", NativeSchemaOutcome.Invalid)
        })
        {
            var a = native.Assess(xml, context);
            var b = data.Assess(xml, context);
            using var nativeControl = a.Value;
            using var dataControl = b.Value;
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
        }
        var aMatch = native.Assess(matching, context);
        var bMatch = data.Assess(matching, context);
        using var nativeDocument = aMatch.Value;
        using var dataDocument = bMatch.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, aMatch.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, bMatch.Outcome);
        Assert.Equal("zxc", nativeDocument!.ReadAttribute(0).Value.StringValue);
        Assert.Equal("zxc", dataDocument!.ReadAttribute([], "", "id").StringValue);
        var expectedExport = XElement.Parse("<root id='zxc'><!--keep--><ref>zxc</ref></root>");
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        Assert.True(XNode.DeepEquals(expectedExport, XElement.Parse(nativeExport)));
        Assert.True(XNode.DeepEquals(expectedExport, XElement.Parse(dataExport)));
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    /// <summary>Checks root-owned ID and IDREF defaults in either declaration order.</summary>
    /// <param name="reverse">Whether the IDREF is declared before the ID.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamedEmptyRootIdentityDefaults_BindAndExport(bool reverse)
    {
        const string id = "<xs:attribute name='id' type='xs:ID' default=' zxc '/>";
        const string reference = "<xs:attribute name='ref' type='xs:IDREF' default='zxc'/>";
        var attributes = reverse ? reference + id : id + reference;
        var schema = $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="ids">{{attributes}}</xs:complexType>
              <xs:element name="root" type="ids"/>
            </xs:schema>
            """;
        const string matching = "<root><!--keep--></root>";
        using var fixture = new NodeData.Fixture(schema, matching);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        Assert.Equal(2, fixture.Assessment.AttributeFacts.Length);
        Assert.DoesNotContain("zxc", fixture.Input.Root.ToXmlString());
        foreach (var fact in fixture.Assessment.AttributeFacts)
        {
            Assert.Empty(fact.OwnerElementPath);
            var expectedType = fact.NativeDeclaration.Name == "id" ? "ID" : "IDREF";
            var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
            Assert.Same(fixture.Provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", expectedType), default).Value,
                atom.TypeEvidence.ActualType);
        }

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var xml in new[] { "<root id='other'/>", "<root ref='other'/>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(xml, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(xml, context).Outcome);
        }
        var a = native.Assess(matching, context);
        var b = data.Assess(matching, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal(2, nativeDocument!.AttributeCount);
        Assert.Equal("zxc", nativeDocument.ReadAttribute(0).Value.StringValue);
        Assert.Equal("zxc", nativeDocument.ReadAttribute(1).Value.StringValue);
        Assert.Equal("zxc", dataDocument!.ReadAttribute([], "", "id").StringValue);
        Assert.Equal("zxc", dataDocument.ReadAttribute([], "", "ref").StringValue);
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        foreach (var exported in new[] { nativeExport, dataExport })
        {
            var root = XElement.Parse(exported);
            Assert.Equal(" zxc ", (string?)root.Attribute("id"));
            Assert.Equal("zxc", (string?)root.Attribute("ref"));
            Assert.Equal("keep", Assert.IsType<XComment>(Assert.Single(root.Nodes())).Value);
        }
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    /// <summary>Checks schema-supplied IDREFS items, root bindings, and detached export.</summary>
    [Fact]
    public void EmptyRootIdRefsDefault_RetainsListItemsAndLexicalForm()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType>
                <xs:attribute name="id" type="xs:ID"/>
                <xs:attribute name="refs" type="xs:IDREFS" default=" abc   abc "/>
              </xs:complexType></xs:element>
            </xs:schema>
            """;
        const string matching = "<root id='abc'><!--keep--></root>";
        using var fixture = new NodeData.Fixture(schema, matching, atoms: 16);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.AttributeFacts, f => f.NativeDeclaration.Name == "refs");
        Assert.Empty(fact.OwnerElementPath);
        Assert.Equal(" abc   abc ", fact.SchemaSpecifiedText);
        var typed = fact.ReadTypedValue(default).Value;
        Assert.True(typed.IsList);
        var declared = fixture.Provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", "IDREFS"), default).Value;
        var itemType = fixture.Provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", "IDREF"), default).Value;
        Assert.Same(declared, typed.GoverningType);
        Assert.Equal(2, typed.AtomicItems.Count());
        Assert.All(typed.AtomicItems, item =>
        {
            Assert.Equal("abc", item.Value.StringValue);
            Assert.Same(itemType, item.TypeEvidence.ActualType);
        });
        Assert.DoesNotContain("refs=", fixture.Input.Root.ToXmlString());

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[] { "<root/>", "<root id='abc' refs='abc missing'/>", "<root id='abc' refs=''/>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var a = native.Assess(matching, context);
        var b = data.Assess(matching, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal(new[] { "abc", "abc" }, nativeDocument!.ReadAttributeItems(1).Select(value => value.StringValue));
        Assert.Equal(new[] { "abc", "abc" }, dataDocument!.ReadAttributeItems([], "", "refs").Select(value => value.StringValue));
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        var expected = XElement.Parse("<root id='abc' refs=' abc   abc '><!--keep--></root>");
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport)));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport)));
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    /// <summary>Verifies nested ID default ownership, binding, collision and detached export.</summary>
    [Fact]
    public void NamedNestedIdDefaults_BindReferencesOnOriginalOwner()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="IDs"><xs:sequence>
                <xs:element name="first" type="xs:IDREF"/>
                <xs:element name="second" type="xs:IDREF"/>
              </xs:sequence>
                <xs:attribute name="id1" type="xs:ID" default=" abc "/>
                <xs:attribute name="id2" type="xs:ID" default="xyz"/>
              </xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="owner" type="IDs" maxOccurs="2"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string owner = "<owner><first>abc</first><second>xyz</second></owner>";
        const string matching = "<root>" + owner + "</root>";
        using var fixture = new NodeData.Fixture(schema, matching);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        Assert.Equal(2, fixture.Assessment.DescendantAttributeFacts.Length);
        Assert.DoesNotContain("id1=", fixture.Input.Root.ToXmlString());
        var idType = fixture.Provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", "ID"), default).Value;
        Assert.All(fixture.Assessment.DescendantAttributeFacts, fact =>
        {
            Assert.Equal(0, Assert.Single(fact.OwnerElementPath));
            Assert.Same(fact.NativeDeclaration, fact.NativeDeclaration.CanonicalDeclaration);
            Assert.Same(idType, Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems).TypeEvidence.ActualType);
        });

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[]
        {
            matching.Replace(">abc<", ">missing<", StringComparison.Ordinal),
            matching.Replace("<owner>", "<owner id1='other'>", StringComparison.Ordinal),
            "<root>" + owner + owner + "</root>"
        })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var a = native.Assess(matching, context);
        var b = data.Assess(matching, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("abc", nativeDocument!.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("xyz", nativeDocument.ReadDescendantAttribute(1).Value.StringValue);
        Assert.Equal("abc", dataDocument!.ReadAttribute([0], "", "id1").StringValue);
        Assert.Equal("xyz", dataDocument.ReadAttribute([0], "", "id2").StringValue);
        var expected = XElement.Parse(matching.Replace("<owner>", "<owner id1=' abc ' id2='xyz'>", StringComparison.Ordinal));
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport)));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport)));
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    private const string NamedMixedFixedSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:m" xmlns:m="urn:m">
          <xs:complexType name="CT" mixed="true"><xs:sequence>
            <xs:element name="a" type="xs:byte" minOccurs="0"/>
          </xs:sequence></xs:complexType>
          <xs:element name="e" type="m:CT" fixed="abc"/>
        </xs:schema>
        """;

    /// <summary>Checks that a named mixed type governs supplied fixed content.</summary>
    [Fact]
    public void NamedMixedFixedValue_PreservesGoverningType()
    {
        const string supplied = "<e xmlns='urn:m'>a<!--keep-->b<![CDATA[c]]></e>";
        using var fixture = new NodeData.Fixture(NamedMixedFixedSchema, supplied);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.ElementFacts);
        Assert.Same(fixture.Provider.ResolveType(new("urn:m", "CT"), default).Value, fact.Type);
        Assert.Same(fixture.Provider.ResolveElementDeclaration(new("urn:m", "e"), default).Value, fact.Declaration);
        Assert.Null(fact.SchemaSpecifiedText);
        var item = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("untypedAtomic", item.Value.SchemaTypeName);
        Assert.Equal("abc", item.Value.StringValue);

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(NamedMixedFixedSchema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(NamedMixedFixedSchema, options).Value!;
        foreach (var (xml, expected) in new[]
        {
            ("<e xmlns='urn:m'>abd</e>", NativeSchemaOutcome.Invalid),
            ("<e xmlns='urn:m'>a<a xmlns=''>1</a>bc</e>", NativeSchemaOutcome.Invalid),
            ("<e xmlns='urn:m'> </e>", NativeSchemaOutcome.Invalid)
        })
        {
            Assert.Equal(expected, native.Assess(xml, context).Outcome);
            Assert.Equal(expected, data.Assess(xml, context).Outcome);
        }
        var a = native.Assess(supplied, context);
        var b = data.Assess(supplied, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("abc", nativeDocument!.ReadRootScalar().StringValue);
        Assert.Equal("abc", dataDocument!.ReadElement([]).StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(supplied), XElement.Parse(nativeDocument.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(supplied), XElement.Parse(dataDocument.ExportXml())));
    }

    /// <summary>Checks that named mixed fixed text is applied while the captured node stays intact.</summary>
    /// <param name="instance">An instance without character or element children.</param>
    /// <param name="expectedExport">The expected XML after application.</param>
    [Theory]
    [InlineData("<e xmlns='urn:m'/>", "<e xmlns='urn:m'>abc</e>")]
    [InlineData("<e xmlns='urn:m'><!--keep--><?keep yes?></e>", "<e xmlns='urn:m'><!--keep--><?keep yes?>abc</e>")]
    [InlineData("<e xmlns='urn:m'><![CDATA[]]></e>", "<e xmlns='urn:m'><![CDATA[]]>abc</e>")]
    public void NamedMixedFixedValue_AppliesToEmptyContent(string instance, string expectedExport)
    {
        using var fixture = new NodeData.Fixture(NamedMixedFixedSchema, instance);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.ElementFacts);
        Assert.Same(fixture.Provider.ResolveType(new("urn:m", "CT"), default).Value, fact.Type);
        Assert.Equal("abc", fact.SchemaSpecifiedText);
        Assert.True(XNode.DeepEquals(XElement.Parse(instance), XElement.Parse(fixture.Input.Root.ToXmlString())));

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(NamedMixedFixedSchema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(NamedMixedFixedSchema, options).Value!;
        var a = native.Assess(instance, context);
        var b = data.Assess(instance, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("abc", nativeDocument!.ReadRootScalar().StringValue);
        Assert.Equal("abc", dataDocument!.ReadElement([]).StringValue);
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        var expected = XElement.Parse(expectedExport);
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport)));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport)));
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    /// <summary>Checks a required choice branch with a named empty complex type and fixed attribute.</summary>
    [Fact]
    public void SingleComplexChoice_PreservesChildTypeAndFixedAttribute()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:c"
                xmlns:c="urn:c" elementFormDefault="qualified" attributeFormDefault="qualified">
              <xs:complexType name="Branch">
                <xs:attribute name="att" type="xs:string" use="required" fixed="37"/>
              </xs:complexType>
              <xs:element name="doc"><xs:complexType><xs:choice>
                <xs:element name="elem" type="c:Branch"/>
              </xs:choice></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string matching = "<c:doc xmlns:c='urn:c'><c:elem c:att='37'/></c:doc>";
        using var fixture = new NodeData.Fixture(schema, matching);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        Assert.Same(fixture.Provider.ResolveType(new("urn:c", "Branch"), default).Value,
            fixture.Assessment.ElementFacts[1].Type);
        var fact = Assert.Single(fixture.Assessment.DescendantAttributeFacts);
        Assert.Equal(0, Assert.Single(fact.OwnerElementPath));
        Assert.Equal("att", fact.NativeDeclaration.Name);
        Assert.Equal("urn:c", fact.NativeDeclaration.NamespaceUri);

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[]
        {
            matching.Replace("'37'", "'36'", StringComparison.Ordinal),
            "<c:doc xmlns:c='urn:c'><c:elem/></c:doc>",
            "<c:doc xmlns:c='urn:c'/>",
            "<c:doc xmlns:c='urn:c'><c:elem c:att='37'/><c:elem c:att='37'/></c:doc>"
        })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var a = native.Assess(matching, context);
        var b = data.Assess(matching, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("37", nativeDocument!.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("37", dataDocument!.ReadAttribute([0], "urn:c", "att").StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(matching), XElement.Parse(nativeDocument.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(matching), XElement.Parse(dataDocument.ExportXml())));
    }

    /// <summary>Checks the logical particle bound independently of XML reader capacity.</summary>
    [Fact]
    public void RepeatedScalarChoice_LogicalMaximum()
    {
        Assert.True(NativeDecimalSchema.WithinTerminalChoiceBounds(1000, 1, 1000));
        Assert.False(NativeDecimalSchema.WithinTerminalChoiceBounds(1001, 1, 1000));
    }

    /// <summary>Checks the inherited declaration and separate derived atomic content type.</summary>
    [Fact]
    public void SimpleContentAssertionPair_Provenance()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="item"><xs:complexType><xs:simpleContent><xs:restriction base="Label">
                <xs:assertion test="contains($value, 'Bob''s')"/>
                <xs:assert test="@index"/>
              </xs:restriction></xs:simpleContent></xs:complexType></xs:element>
              <xs:complexType name="Label"><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="index" type="xs:int"/>
              </xs:extension></xs:simpleContent></xs:complexType>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var use = Assert.Single(Assert.Single(plan.Roots).AttributeUses);
        Assert.Equal(0, use.MinOccurs);
        Assert.Same(use, use.CanonicalDeclaration);
        var provider = new NativeSchemaProvider(plan);
        using var session = Session(provider);
        using var input = Input("<item index='0'>Bob's label</item>");
        var result = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Valid, result.Status);
        var fact = Assert.Single(result.AttributeFacts);
        Assert.Same(use, fact.NativeDeclaration);
        Assert.Equal("int", fact.NativeType.Name);
        var derived = Assert.Single(result.ElementFacts).NativeType;
        Assert.Equal("Label", derived.DerivationBase!.Name);
        Assert.Same(derived.DerivationBase.ContentType, derived.ContentType!.DerivationBase);
        Assert.NotSame(derived.DerivationBase.ContentType, derived.ContentType);
    }

    /// <summary>Checks declaration and type identity across aliased QName values.</summary>
    [Fact]
    public void QNameAttributeAssertion_Provenance()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="child" maxOccurs="unbounded"><xs:complexType>
                  <xs:attribute name="n" type="xs:QName" use="required"/>
                  <xs:assert test="@n eq xs:QName('xs:element')"/>
                </xs:complexType></xs:element>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string xml = """
            <root xmlns:p="http://www.w3.org/2001/XMLSchema"><child n="p:element"/>
              <child xmlns:q="http://www.w3.org/2001/XMLSchema" n="q:element"/></root>
            """;
        using var f = new NodeData.Fixture(schema, xml);
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var facts = f.Assessment.DescendantAttributeFacts;
        Assert.Equal(2, facts.Length);
        Assert.Same(facts[0].NativeDeclaration, facts[1].NativeDeclaration);
        Assert.Same(facts[0].Type, facts[1].Type);
        for (var index = 0; index < facts.Length; index++)
        {
            Assert.Equal("QName", facts[index].NativeType.Name);
            Assert.Equal(index, Assert.Single(facts[index].OwnerElementPath));
            Assert.Equal(index + 1, facts[index].OwnerElementIndex);
            Assert.Null(facts[index].SchemaSpecifiedText);
        }
    }

    /// <summary>Checks default provenance and original input after both identity assertions.</summary>
    [Fact]
    public void IdentityAttributeAssertion_Provenance()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="pair">
                <xs:attribute name="link" type="xs:IDREF" default="item"/>
                <xs:attribute name="key" type="xs:ID" default="item"/>
                <xs:assert test="//@key='item'"/>
                <xs:assert test="//@link='item'"/>
              </xs:complexType>
              <xs:element name="root" type="pair"/>
            </xs:schema>
            """;
        using var f = new NodeData.Fixture(schema, "<root key='item'/>");
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var facts = f.Assessment.AttributeFacts;
        Assert.Equal(2, facts.Length);
        var link = Assert.Single(facts, fact => fact.NativeDeclaration.Name == "link");
        Assert.Equal("IDREF", link.NativeType.Name);
        Assert.Equal("item", link.SchemaSpecifiedText);
        Assert.Null(Assert.Single(facts, fact => fact.NativeDeclaration.Name == "key").SchemaSpecifiedText);
        Assert.DoesNotContain("link", f.Input.Root.ToXmlString());
    }

    /// <summary>Checks canonical identity across substitution, head and local occurrences.</summary>
    [Fact]
    public void RepeatedScalarChoice_Identity()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:t" xmlns:t="urn:t">
              <xs:element name="head" type="xs:boolean"/>
              <xs:element name="v" substitutionGroup="t:head" type="xs:boolean"/>
              <xs:element name="r"><xs:complexType><xs:choice maxOccurs="4">
                <xs:element name="v" type="xs:int"/><xs:element ref="t:head"/>
              </xs:choice></xs:complexType></xs:element>
            </xs:schema>
            """;
        using var f = new NodeData.Fixture(schema,
            "<t:r xmlns:t='urn:t'><t:v>true</t:v><v>42</v><t:head>0</t:head><t:v>1</t:v></t:r>");
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var facts = f.Assessment.ElementFacts;
        Assert.Equal(5, facts.Length);
        Assert.Same(facts[1].NativeDeclaration, facts[4].NativeDeclaration);
        Assert.NotSame(facts[1].NativeDeclaration, facts[3].NativeDeclaration);
        Assert.Equal("v", facts[1].NativeDeclaration.Name);
        Assert.Equal("urn:t", facts[1].NativeDeclaration.NamespaceUri);
        Assert.Equal("", facts[2].NativeDeclaration.NamespaceUri);
        Assert.Equal("int", facts[2].NativeType.Name);
        Assert.Equal("head", facts[3].NativeDeclaration.Name);
        Assert.Equal("boolean", facts[4].NativeType.Name);
    }

    /// <summary>Checks declaration identity and source provenance on two occurrences.</summary>
    [Fact]
    public void NamedGroupedFixedInteger_Provenance()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:attributeGroup name="g"><xs:attribute name="n" type="xs:int" fixed="-042"/></xs:attributeGroup>
              <xs:complexType name="T"><xs:attributeGroup ref="g"/></xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="row" maxOccurs="2" type="T"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        using var f = new NodeData.Fixture(schema, "<root><row/><row n='-42'/></root>");
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var facts = f.Assessment.DescendantAttributeFacts;
        Assert.Equal(2, facts.Length);
        Assert.Same(facts[1].NativeDeclaration, facts[0].NativeDeclaration);
        Assert.Same(facts[1].Declaration, facts[0].Declaration);
        Assert.Same(facts[1].Type, facts[0].Type);
        Assert.Equal("-042", facts[0].SchemaSpecifiedText);
        Assert.Null(facts[1].SchemaSpecifiedText);
        Assert.DoesNotContain("-042", f.Input.Root.ToXmlString());
        for (var index = 0; index < facts.Length; index++)
        {
            Assert.Equal(index + 1, facts[index].OwnerElementIndex);
            Assert.Equal(index, Assert.Single(facts[index].OwnerElementPath));
            Assert.Equal("int", facts[index].NativeType.Name);
        }
    }

    /// <summary>Checks declaration identity and source provenance on two occurrences.</summary>
    [Fact]
    public void NestedFixedInteger_Provenance()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="row" maxOccurs="2"><xs:complexType>
                  <xs:attribute name="n" type="xs:int" fixed="-042"/>
                </xs:complexType></xs:element>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        using var f = new NodeData.Fixture(schema, "<root><row/><row n='-42'/></root>");
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var facts = f.Assessment.DescendantAttributeFacts;
        Assert.Equal(2, facts.Length);
        Assert.Same(facts[1].NativeDeclaration, facts[0].NativeDeclaration);
        Assert.Same(facts[1].Declaration, facts[0].Declaration);
        Assert.Same(facts[1].Type, facts[0].Type);
        Assert.Equal("-042", facts[0].SchemaSpecifiedText);
        Assert.Null(facts[1].SchemaSpecifiedText);
        Assert.DoesNotContain("-042", f.Input.Root.ToXmlString());
        for (var index = 0; index < facts.Length; index++)
        {
            Assert.Equal(index + 1, facts[index].OwnerElementIndex);
            Assert.Equal(index, Assert.Single(facts[index].OwnerElementPath));
            Assert.Equal("int", facts[index].NativeType.Name);
        }
    }

    /// <summary>Distinguishes the imported declaration from a same-named local use.</summary>
    [Fact]
    public void ImportedChoiceAttribute_CanonicalDeclaration()
    {
        const string root = "https://example.test/main.xsd";
        var files = new Dictionary<string, string>
        {
            [root] = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:a"
                    xmlns:a="urn:a" xmlns:b="urn:b" elementFormDefault="qualified" attributeFormDefault="qualified">
                  <xs:import namespace="urn:b" schemaLocation="b.xsd"/>
                  <xs:attributeGroup name="g"><xs:attribute name="v"/><xs:attribute ref="b:v"/></xs:attributeGroup>
                  <xs:element name="doc"><xs:complexType><xs:choice>
                    <xs:element name="item"><xs:complexType><xs:attributeGroup ref="a:g"/></xs:complexType></xs:element>
                  </xs:choice></xs:complexType></xs:element>
                </xs:schema>
                """,
            ["https://example.test/b.xsd"] = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:b">
                  <xs:attribute name="v"/>
                </xs:schema>
                """
        };
        var assembly = NativeDecimalSchema.AssembleCatalog(root, files, default).Value!;
        using var f = new NodeData.Fixture(assembly.Text,
            "<a:doc xmlns:a='urn:a' xmlns:b='urn:b'><a:item a:v='one' b:v='two'/></a:doc>",
            importedTypeNamespaces: assembly.SimpleTypeNamespaces);
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var facts = f.Assessment.DescendantAttributeFacts;
        var local = Assert.Single(facts, a => a.NativeDeclaration.NamespaceUri == "urn:a");
        var imported = Assert.Single(facts, a => a.NativeDeclaration.NamespaceUri == "urn:b");
        Assert.Same(f.Provider.ResolveAttributeDeclaration(new("urn:b", "v"), default).Value, imported.Declaration);
        Assert.NotSame(local.Declaration, imported.Declaration);
        Assert.Same(f.Provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", "anySimpleType"), default).Value, imported.Type);
        Assert.Same(local.Type, imported.Type);
        Assert.Equal("untypedAtomic", Assert.Single(imported.ReadTypedValue(default).Value.AtomicItems).Value.SchemaTypeName);
    }

    /// <summary>Checks implicit choice attributes share their canonical type across owners.</summary>
    [Fact]
    public void ImplicitChoiceAttribute_CanonicalTypes()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:attributeGroup name="common"><xs:attribute name="code" use="required"/></xs:attributeGroup>
              <xs:complexType name="Row"><xs:attribute name="code" use="required"/></xs:complexType>
              <xs:element name="doc"><xs:complexType>
                <xs:choice><xs:element name="row" type="Row"/></xs:choice>
                <xs:attributeGroup ref="common"/>
              </xs:complexType></xs:element>
            </xs:schema>
            """;
        const string xs = "http://www.w3.org/2001/XMLSchema";
        using var fixture = new NodeData.Fixture(schema, "<doc code=' 01 '><row code=' 02 '/></doc>");
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var parent = Assert.Single(fixture.Assessment.AttributeFacts);
        var child = Assert.Single(fixture.Assessment.DescendantAttributeFacts);
        Assert.NotSame(parent.NativeDeclaration, child.NativeDeclaration);
        Assert.Equal(0, Assert.Single(child.OwnerElementPath));
        foreach (var fact in new[] { parent, child })
        {
            Assert.Same(fixture.Provider.ResolveType(new(xs, "anySimpleType"), default).Value, fact.Type);
            var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
            Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
            Assert.Same(fixture.Provider.ResolveType(new(xs, "untypedAtomic"), default).Value, atom.TypeEvidence.ActualType);
            Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
            Assert.Equal(fact.OwnerElementPath.IsEmpty ? " 01 " : " 02 ", atom.Value.StringValue);
        }
    }

    /// <summary>Checks global reference identity and typed value evidence with foreign metadata.</summary>
    /// <param name="type">Optional explicit type on the declaration.</param>
    [Theory]
    [InlineData("")]
    [InlineData("type='xs:anySimpleType'")]
    public void GlobalStringExtensionAttribute(string type)
    {
        const string xs = "http://www.w3.org/2001/XMLSchema";
        var schema = $"""
            <xs:schema xmlns:xs="{xs}" xmlns:m="urn:metadata">
              <xs:element name="root" type="Text"/>
              <xs:attribute name="code" {type}/>
              <xs:complexType name="Text" m:label="code"><xs:simpleContent>
                <xs:extension base="xs:string"><xs:attribute ref="code"/></xs:extension>
              </xs:simpleContent></xs:complexType>
            </xs:schema>
            """;
        using var fixture = new NodeData.Fixture(schema, "<root code=' 01 '>body</root>");
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.AttributeFacts);
        Assert.Same(fixture.Provider.ResolveAttributeDeclaration(new("", "code"), default).Value, fact.Declaration);
        Assert.Same(fixture.Provider.ResolveType(new(xs, "anySimpleType"), default).Value, fact.Type);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(fixture.Provider.ResolveType(new(xs, "untypedAtomic"), default).Value, atom.TypeEvidence.ActualType);
        Assert.Equal(" 01 ", atom.Value.StringValue);
    }

    /// <summary>Checks implicit anySimpleType identity, supplied equality and XDM projection.</summary>
    [Fact]
    public void ImplicitFixedAttribute_PreservesAnySimpleType()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:c"
                xmlns:c="urn:c" elementFormDefault="qualified" attributeFormDefault="qualified">
              <xs:complexType name="Branch">
                <xs:attribute name="att" use="required" fixed="37"/>
              </xs:complexType>
              <xs:element name="doc"><xs:complexType><xs:choice>
                <xs:element name="elem" type="c:Branch"/>
              </xs:choice></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string matching = "<c:doc xmlns:c='urn:c'><c:elem c:att='37'/></c:doc>";
        const string xs = "http://www.w3.org/2001/XMLSchema";
        using var fixture = new NodeData.Fixture(schema, matching);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.DescendantAttributeFacts);
        Assert.Equal(0, Assert.Single(fact.OwnerElementPath));
        Assert.Same(fixture.Provider.ResolveType(new(xs, "anySimpleType"), default).Value, fact.Type);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
        Assert.Same(fixture.Provider.ResolveType(new(xs, "untypedAtomic"), default).Value, atom.TypeEvidence.ActualType);

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[]
        {
            matching.Replace("'37'", "'36'", StringComparison.Ordinal),
            matching.Replace("'37'", "'037'", StringComparison.Ordinal),
            matching.Replace(" c:att='37'", "", StringComparison.Ordinal)
        })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var a = native.Assess(matching, context);
        var b = data.Assess(matching, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("37", nativeDocument!.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("37", dataDocument!.ReadAttribute([0], "urn:c", "att").StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(matching), XElement.Parse(nativeDocument.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(matching), XElement.Parse(dataDocument.ExportXml())));
    }

    /// <summary>Checks qualified detached export and reassessment of an omitted fixed attribute.</summary>
    /// <param name="instance">An instance that omits its optional fixed attribute.</param>
    [Theory]
    [InlineData("<c:doc xmlns:c='urn:c'><c:elem><!--keep--></c:elem></c:doc>")]
    [InlineData("<doc xmlns='urn:c'><elem><!--keep--></elem></doc>")]
    public void ImplicitOptionalFixedAttribute_ExportsQualifiedValue(string instance)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:c"
                xmlns:c="urn:c" elementFormDefault="qualified" attributeFormDefault="qualified">
              <xs:complexType name="Branch">
                <xs:attribute name="att" fixed="37"/>
              </xs:complexType>
              <xs:element name="doc"><xs:complexType><xs:choice>
                <xs:element name="elem" type="c:Branch"/>
              </xs:choice></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string xs = "http://www.w3.org/2001/XMLSchema";
        using var fixture = new NodeData.Fixture(schema, instance);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        var fact = Assert.Single(fixture.Assessment.DescendantAttributeFacts);
        Assert.Equal(0, Assert.Single(fact.OwnerElementPath));
        Assert.Equal("37", fact.SchemaSpecifiedText);
        Assert.Same(fixture.Provider.ResolveType(new(xs, "anySimpleType"), default).Value, fact.Type);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
        Assert.DoesNotContain("att=", fixture.Input.Root.ToXmlString());

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        var a = native.Assess(instance, context);
        var b = data.Assess(instance, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal("37", nativeDocument!.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("37", dataDocument!.ReadAttribute([0], "urn:c", "att").StringValue);
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        foreach (var exported in new[] { nativeExport, dataExport })
        {
            var owner = Assert.Single(XElement.Parse(exported).Elements());
            var attribute = Assert.Single(owner.Attributes(), attribute => !attribute.IsNamespaceDeclaration);
            Assert.Equal(XName.Get("att", "urn:c"), attribute.Name);
            Assert.Equal("37", attribute.Value);
            Assert.Equal("keep", Assert.IsType<XComment>(Assert.Single(owner.Nodes())).Value);
        }
        var reopenedNative = native.Assess(nativeExport, context);
        var reopenedData = data.Assess(dataExport, context);
        using var reopenedNativeDocument = reopenedNative.Value;
        using var reopenedDataDocument = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }

    /// <summary>Checks ownership of grouped fixed attributes and both global references under a choice.</summary>
    [Fact]
    public void GroupedComplexChoice_PreservesGroupAndGlobalReferences() => AssertGroupedComplexChoice(implicitTypes: false);

    /// <summary>Checks canonical implicit types without losing the group and reference identities.</summary>
    [Fact]
    public void GroupedComplexChoice_PreservesImplicitAnySimpleType() => AssertGroupedComplexChoice(implicitTypes: true);

    /// <summary>Checks omitted grouped fixed values on the original child and after detached export.</summary>
    [Fact]
    public void GroupedComplexChoice_ExportsOmittedImplicitFixedValue() =>
        AssertGroupedComplexChoice(implicitTypes: true, omitFixed: true);

    private static void AssertGroupedComplexChoice(bool implicitTypes, bool omitFixed = false)
    {
        const string explicitSchema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:c" xmlns:c="urn:c">
              <xs:attribute name="ga1" type="xs:integer"/>
              <xs:attribute name="ga2" type="xs:integer"/>
              <xs:attributeGroup name="G">
                <xs:attribute name="fixed" form="qualified" type="xs:string" fixed="abc"/>
                <xs:attribute name="other" type="xs:string"/>
              </xs:attributeGroup>
              <xs:complexType name="Branch">
                <xs:attribute name="local1" type="xs:string"/>
                <xs:attribute name="local2" type="xs:string"/>
                <xs:attributeGroup ref="c:G"/>
                <xs:attribute ref="c:ga2"/>
              </xs:complexType>
              <xs:element name="doc"><xs:complexType><xs:choice>
                <xs:element name="elem" form="qualified" type="c:Branch"/>
              </xs:choice><xs:attribute ref="c:ga1"/></xs:complexType></xs:element>
            </xs:schema>
            """;
        var schema = implicitTypes ? explicitSchema.Replace(" type=\"xs:string\"", "", StringComparison.Ordinal) : explicitSchema;
        const string matching = "<c:doc xmlns:c='urn:c' c:ga1='17'><c:elem c:ga2='23' c:fixed='abc' local1='text' other='more'><!--keep--></c:elem></c:doc>";
        var instance = omitFixed ? matching.Replace(" c:fixed='abc'", "", StringComparison.Ordinal) : matching;
        using var fixture = new NodeData.Fixture(schema, instance);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        Assert.Same(fixture.Provider.ResolveType(new("urn:c", "Branch"), default).Value,
            fixture.Assessment.ElementFacts[1].Type);
        var root = Assert.Single(fixture.Assessment.AttributeFacts);
        Assert.Same(fixture.Provider.ResolveAttributeDeclaration(new("urn:c", "ga1"), default).Value, root.Declaration);
        Assert.Empty(root.OwnerElementPath);
        var child = Assert.Single(fixture.Assessment.DescendantAttributeFacts, fact => fact.NativeDeclaration.Name == "ga2");
        Assert.Same(fixture.Provider.ResolveAttributeDeclaration(new("urn:c", "ga2"), default).Value, child.Declaration);
        Assert.Equal(0, Assert.Single(child.OwnerElementPath));
        var grouped = Assert.Single(fixture.Assessment.DescendantAttributeFacts, fact => fact.NativeDeclaration.Name == "fixed");
        Assert.Equal(0, Assert.Single(grouped.OwnerElementPath));
        Assert.Same(grouped.NativeDeclaration, grouped.NativeDeclaration.CanonicalDeclaration);
        Assert.Equal("abc", grouped.NativeDeclaration.ValueConstraint!.LexicalForm);
        Assert.Equal(omitFixed ? "abc" : null, grouped.SchemaSpecifiedText);
        if (omitFixed) Assert.DoesNotContain("fixed=", fixture.Input.Root.ToXmlString());
        if (implicitTypes)
        {
            const string xsd = "http://www.w3.org/2001/XMLSchema";
            var nominal = fixture.Provider.ResolveType(new(xsd, "anySimpleType"), default).Value;
            var projected = fixture.Provider.ResolveType(new(xsd, "untypedAtomic"), default).Value;
            foreach (var fact in fixture.Assessment.DescendantAttributeFacts.Where(f => f.NativeDeclaration.Name != "ga2"))
            {
                Assert.Same(nominal, fact.Type);
                Assert.Same(projected, Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems).TypeEvidence.ActualType);
            }
        }

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[]
        {
            matching.Replace("'abc'", "'unequal'", StringComparison.Ordinal),
            matching.Replace("'17'", "'bad'", StringComparison.Ordinal),
            matching.Replace("'23'", "'bad'", StringComparison.Ordinal)
        })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var a = native.Assess(instance, context);
        var b = data.Assess(instance, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal(17, (int)nativeDocument!.ReadAttribute(0).Value.IntegerValue);
        Assert.Equal(23, (int)dataDocument!.ReadAttribute([0], "urn:c", "ga2").IntegerValue);
        Assert.Equal("abc", dataDocument.ReadAttribute([0], "urn:c", "fixed").StringValue);
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        if (omitFixed)
        {
            foreach (var exported in new[] { nativeExport, dataExport })
            {
                var rootElement = XElement.Parse(exported);
                var owner = Assert.Single(rootElement.Elements());
                Assert.Null(rootElement.Attribute(XName.Get("fixed", "urn:c")));
                Assert.Equal("abc", (string?)owner.Attribute(XName.Get("fixed", "urn:c")));
                Assert.Equal("23", (string?)owner.Attribute(XName.Get("ga2", "urn:c")));
                Assert.Equal("text", (string?)owner.Attribute("local1"));
                Assert.Equal("more", (string?)owner.Attribute("other"));
                Assert.Equal("keep", Assert.IsType<XComment>(Assert.Single(owner.Nodes())).Value);
            }
            var reopenedNative = native.Assess(nativeExport, context);
            var reopenedData = data.Assess(dataExport, context);
            using var reopenedNativeDocument = reopenedNative.Value;
            using var reopenedDataDocument = reopenedData.Value;
            Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
            Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
        }
        else
        {
            Assert.True(XNode.DeepEquals(XElement.Parse(matching), XElement.Parse(nativeExport)));
            Assert.True(XNode.DeepEquals(XElement.Parse(matching), XElement.Parse(dataExport)));
        }
    }

    /// <summary>Checks the full finite purchase-order budget and rejects a third item.</summary>
    [Fact]
    public void BoundedPurchaseOrder_PreservesBothAddressesAndTwoItems() =>
        AssertPurchaseOrderItemCapacity(unbounded: false);

    /// <summary>Checks the preserved unbounded declaration and two-item assessment capacity.</summary>
    [Fact]
    public void UnboundedPurchaseOrder_RetainsOccurrenceAndAssessmentCapacity() =>
        AssertPurchaseOrderItemCapacity(unbounded: true);

    /// <summary>Checks schema-supplied country values on both original address owners.</summary>
    [Fact]
    public void PurchaseOrderFixedCountry_ExportsEachOriginalAddress() =>
        AssertPurchaseOrderItemCapacity(unbounded: true, omitCountries: true);

    private static void AssertPurchaseOrderItemCapacity(bool unbounded, bool omitCountries = false)
    {
        const string finiteSchema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="purchaseOrder" type="Order"/>
              <xs:element name="comment" type="xs:string"/>
              <xs:complexType name="Order"><xs:sequence>
                <xs:element name="shipTo" type="Address"/><xs:element name="billTo" type="Address"/>
                <xs:element ref="comment" minOccurs="0"/><xs:element name="items" type="Items"/>
              </xs:sequence><xs:attribute name="orderDate" type="xs:date"/></xs:complexType>
              <xs:complexType name="Address"><xs:sequence>
                <xs:element name="name" type="xs:string"/><xs:element name="street" type="xs:string"/>
                <xs:element name="city" type="xs:string"/><xs:element name="state" type="xs:string"/>
                <xs:element name="zip" type="xs:decimal"/>
              </xs:sequence><xs:attribute name="country" type="xs:NMTOKEN" fixed="US"/></xs:complexType>
              <xs:complexType name="Items"><xs:sequence>
                <xs:element name="item" minOccurs="0" maxOccurs="2"><xs:complexType><xs:sequence>
                  <xs:element name="productName" type="xs:string"/>
                  <xs:element name="quantity"><xs:simpleType><xs:restriction base="xs:positiveInteger">
                    <xs:maxExclusive value="100"/>
                  </xs:restriction></xs:simpleType></xs:element>
                  <xs:element name="USPrice" type="xs:decimal"/><xs:element ref="comment" minOccurs="0"/>
                  <xs:element name="shipDate" type="xs:date" minOccurs="0"/>
                </xs:sequence><xs:attribute name="partNum" type="SKU" use="required"/></xs:complexType></xs:element>
              </xs:sequence></xs:complexType>
              <xs:simpleType name="SKU"><xs:restriction base="xs:string">
                <xs:pattern value="[0-9]{3}-[A-Z]{2}"/>
              </xs:restriction></xs:simpleType>
            </xs:schema>
            """;
        var schema = unbounded
            ? finiteSchema.Replace("maxOccurs=\"2\"", "maxOccurs=\"unbounded\"", StringComparison.Ordinal)
            : finiteSchema;
        if (omitCountries)
            schema = schema.Replace("fixed=\"US\"", "fixed=\" US \"", StringComparison.Ordinal);
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var items = Assert.Single(compiled.Value!.Children[3].Container!.Children);
        Assert.Equal(unbounded ? int.MaxValue : 2, items.MaxOccurs);
        const string address = "<name>N</name><street>S</street><city>C</city><state>ST</state><zip>1</zip>";
        const string item = "<item partNum='123-AB'><productName>P</productName><quantity>1</quantity><USPrice>2</USPrice><comment>i</comment><shipDate>2026-12-08</shipDate></item>";
        const string prefix = "<purchaseOrder orderDate='2026-12-08'><shipTo country='US'>" + address +
            "</shipTo><billTo country='US'>" + address + "</billTo><comment>order</comment><items>";
        const string suffix = "</items></purchaseOrder>";
        const string supplied = prefix + item + item + suffix;
        var instance = omitCountries ? supplied.Replace(" country='US'", "", StringComparison.Ordinal) : supplied;
        if (omitCountries)
        {
            using var fixture = new NodeData.Fixture(schema, instance);
            Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
            var countries = fixture.Assessment.DescendantAttributeFacts.Where(fact => fact.NativeDeclaration.Name == "country").ToArray();
            Assert.Equal(2, countries.Length);
            Assert.Same(countries[0].NativeDeclaration, countries[1].NativeDeclaration);
            for (var index = 0; index < countries.Length; index++)
            {
                Assert.Equal(index, Assert.Single(countries[index].OwnerElementPath));
                Assert.Equal(" US ", countries[index].SchemaSpecifiedText);
            }
            Assert.DoesNotContain("country=", fixture.Input.Root.ToXmlString());
        }

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        foreach (var invalid in new[]
        {
            instance.Replace("<quantity>1</quantity>", "<quantity>100</quantity>", StringComparison.Ordinal),
            supplied.Replace("country='US'", "country='CA'", StringComparison.Ordinal)
        })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, native.Assess(invalid, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, data.Assess(invalid, context).Outcome);
        }
        var overflow = prefix + item + item + item + suffix;
        var overflowOutcome = unbounded ? NativeSchemaOutcome.Unsupported : NativeSchemaOutcome.Invalid;
        Assert.Equal(overflowOutcome, native.Assess(overflow, context).Outcome);
        Assert.Equal(overflowOutcome, data.Assess(overflow, context).Outcome);
        var a = native.Assess(instance, context);
        var b = data.Assess(instance, context);
        using var nativeDocument = a.Value;
        using var dataDocument = b.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, a.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, b.Outcome);
        Assert.Equal(21, nativeDocument!.ScalarCount);
        Assert.Equal("P", dataDocument!.ReadElement([3, 1, 0]).StringValue);
        var nativeExport = nativeDocument.ExportXml();
        var dataExport = dataDocument.ExportXml();
        if (omitCountries)
        {
            Assert.Equal("US", nativeDocument.ReadDescendantAttribute(0).Value.StringValue);
            Assert.Equal("US", nativeDocument.ReadDescendantAttribute(1).Value.StringValue);
            Assert.Equal("US", dataDocument.ReadAttribute([0], "", "country").StringValue);
            Assert.Equal("US", dataDocument.ReadAttribute([1], "", "country").StringValue);
            var expected = XElement.Parse(supplied.Replace("country='US'", "country=' US '", StringComparison.Ordinal));
            Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport)));
            Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport)));
            var reopenedNative = native.Assess(nativeExport, context);
            var reopenedData = data.Assess(dataExport, context);
            using var reopenedNativeDocument = reopenedNative.Value;
            using var reopenedDataDocument = reopenedData.Value;
            Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
            Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
        }
        else
        {
            Assert.True(XNode.DeepEquals(XElement.Parse(instance), XElement.Parse(nativeExport)));
            Assert.True(XNode.DeepEquals(XElement.Parse(instance), XElement.Parse(dataExport)));
        }
    }

    /// <summary>Verifies preserved text and distinct declared and actual type components.</summary>
    /// <param name="extended">Whether a complex extension supplies the declared type.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnySimpleProjection(bool extended)
    {
        const string xs = "http://www.w3.org/2001/XMLSchema";
        var definition = extended
            ? "<xs:complexType name='Value'><xs:simpleContent><xs:extension base='xs:anySimpleType'>" +
              "<xs:attribute name='kind' type='xs:string'/></xs:extension></xs:simpleContent></xs:complexType>"
            : "";
        var type = extended ? "Value" : "xs:anySimpleType";
        var schema = $"<xs:schema xmlns:xs='{xs}'>{definition}<xs:element name='root' type='{type}'/></xs:schema>";
        using var fixture = new NodeData.Fixture(schema, "<root>  001.0  </root>");
        var fact = Assert.Single(fixture.Assessment.ElementFacts);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fixture.Provider.ResolveType(extended ? new("", "Value") : new(xs, "anySimpleType"), default).Value, fact.Type);
        Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(fixture.Provider.ResolveType(new(xs, "untypedAtomic"), default).Value, atom.TypeEvidence.ActualType);
        Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
        Assert.Equal("  001.0  ", atom.Value.StringValue);
    }

    /// <summary>Checks direct anySimpleType declaration identity and the assessment boundary.</summary>
    [Fact]
    public void DirectAnySimpleType_RetainsLexicalDefaultAndCanonicalType()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"/>
              <xs:element name="E" type="xs:anySimpleType" default="alpha"/>
            </xs:schema>
            """;
        const string xs = "http://www.w3.org/2001/XMLSchema";
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        var declaration = Assert.Single(plan.Roots, root => root.Root.Name == "E").Root;
        Assert.Same(plan.LaxAttributeType, declaration.Type);
        Assert.Equal("alpha", declaration.ValueConstraint!.LexicalForm);
        Assert.Null(declaration.ValueConstraint.Text);
        var provider = new NativeSchemaProvider(plan);
        Assert.Same(provider.TypeComponent(declaration.Type), provider.ResolveType(new(xs, "anySimpleType"), default).Value);
        Assert.Equal(SchemaResultKind.Supported, provider.ResolveElementDeclaration(new("", "E"), default).Kind);

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        var nativeRoot = native.Assess("<root/>", context);
        var dataRoot = data.Assess("<root/>", context);
        using var nativeDocument = nativeRoot.Value;
        using var dataDocument = dataRoot.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, nativeRoot.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, dataRoot.Outcome);
        foreach (var xml in new[] { "<E/>", "<E>other</E>", "<root><E/></root>" })
        {
            Assert.Equal(NativeSchemaOutcome.Unsupported, native.Assess(xml, context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Unsupported, data.Assess(xml, context).Outcome);
        }
    }

    /// <summary>Checks schema-supplied mixed text without changing the assessed node or its children.</summary>
    [Fact]
    public void MixedFixedValue_PreservesCapturedIdentity() => AssertMixedSchemaValuePreservesCapture("fixed");

    /// <summary>Checks that the default is schema-supplied while the captured node stays intact.</summary>
    [Fact]
    public void MixedDefaultValue_PreservesCapturedIdentity() => AssertMixedSchemaValuePreservesCapture("default");

    private static void AssertMixedSchemaValuePreservesCapture(string constraint)
    {
        var schema = $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" {{constraint}}="abc">
                <xs:complexType mixed="true"><xs:sequence minOccurs="0">
                  <xs:element name="e1"/><xs:element name="e2"/>
                </xs:sequence></xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var provider = new NativeSchemaProvider(compiled.Value!);
        using var session = Session(provider);
        using var input = Input("<root><!--keep--><?keep yes?></root>");
        var root = input.Root;
        var rawXml = root.ToXmlString();
        var result = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Valid, result.Status);
        Assert.Same(root, result.ValidatedRoot);
        var facts = Assert.Single(result.ElementFacts);
        Assert.Same(provider.RootDeclaration, facts.Declaration);
        Assert.Equal("abc", facts.SchemaSpecifiedText);
        var atom = Assert.Single(facts.ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
        Assert.Equal("abc", atom.Value.StringValue);
        Assert.Equal("abc", root.StringValue);
        Assert.Equal(rawXml, root.ToXmlString());
        var exported = NativeBoundedTextWriter.Export(input, 1024, default);
        Assert.True(XNode.DeepEquals(XElement.Parse("<root><!--keep--><?keep yes?>abc</root>"), XElement.Parse(exported)));
        Assert.Throws<NotSupportedException>(() => NativeBoundedTextWriter.Export(input, 8, default));
        Assert.Equal(rawXml, root.ToXmlString());
        Assert.Equal(exported, NativeBoundedTextWriter.Export(input, 1024, default));
    }

    /// <summary>Checks that a global self constraint follows its declaring element and actual type.</summary>
    /// <param name="category">The identity-constraint category.</param>
    [Theory]
    [InlineData("key")]
    [InlineData("unique")]
    public void SelfIdentityConstraint_UsesOwningDeclaration(string category)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"/>
              <xs:element name="owner">
                <xs:{category} name="self"><xs:selector xpath="."/><xs:field xpath="."/></xs:{category}>
              </xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var plan = compiled.Value!;
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<root/>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<owner>text</owner>").Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess("<root><owner/></root>").Outcome);

        const string typed = """
            <owner xmlns:xs="http://www.w3.org/2001/XMLSchema"
                   xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:type="xs:string"/>
            """;
        var assessment = plan.Assess(typed);
        Assert.Equal(NativeOutcome.Valid, assessment.Outcome);
        var state = Assert.Single(assessment.Value!.Elements);
        Assert.Same(plan.Roots.Single(owner => owner.Root.Name == "owner").Root, state.Declaration);
        Assert.True(state.Declaration!.Type.IsAnyType);
        Assert.Same(plan.StringType, state.GoverningType);
        Assert.Equal("", state.StringValue);
    }

    /// <summary>Checks type assignment and declaration absence on a type-only validation root.</summary>
    /// <param name="instance">The root XML.</param>
    /// <param name="expected">The expected assessment status.</param>
    [Theory]
    [InlineData("""<item xmlns:t="urn:types" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:type="t:Test">1</item>""", SchemaAssessmentStatus.Valid)]
    [InlineData("""<item xmlns:t="urn:types" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:type="t:Test">3</item>""", SchemaAssessmentStatus.Invalid)]
    [InlineData("""<item xmlns:t="urn:types" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:type="t:Missing">1</item>""", SchemaAssessmentStatus.Invalid)]
    [InlineData("<item>1</item>", SchemaAssessmentStatus.Unsupported)]
    public void TypeOnlyRoot_KeepsNamedTypeAndNoDeclaration(string instance, SchemaAssessmentStatus expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:types">
              <xs:simpleType name="Test">
                <xs:restriction base="xs:string"><xs:pattern value="1|2"/></xs:restriction>
              </xs:simpleType>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var provider = new NativeSchemaProvider(compiled.Value!);
        Assert.Equal(SchemaResultKind.NotFound, provider.ResolveElementDeclaration(new("", "item"), default).Kind);
        using var session = Session(provider);
        using var input = Input(instance);
        var result = Assess(session, input);
        Assert.Equal(expected, result.Status);
        if (expected != SchemaAssessmentStatus.Valid)
        {
            Assert.Empty(result.Facts);
            return;
        }

        var facts = Assert.Single(result.Facts);
        Assert.Null(facts.Declaration);
        Assert.Same(provider.ResolveType(new("urn:types", "Test"), default).Value, facts.Type);
        using var snapshot = Open(session, input, result);
        session.Run([snapshot], operation =>
        {
            var value = operation.ReadTypedValue(snapshot, facts.ReadTypedValue(default).Value).Value;
            Assert.Equal("1", value.StringValue);
            Assert.True(SchemaAtomics.TryGetProvenance(value, out var provenance));
            Assert.Same(facts.Type, provenance!.ActualType);
            Assert.Equal(XdmValueKind.String, value.Kind);
            Assert.NotEqual("untypedAtomic", value.SchemaTypeName);
            return 0;
        });
    }

    /// <summary>Runs native structural assessment and an actual scalar identity session.</summary>
    [Fact]
    public void AssessAndRun_RealNativeDecimal_PreservesOriginalAuthorityAndValue()
    {
        var provider = Provider();
        using var session = Session(provider);
        using var input = Input();
        var result = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Valid, result.Status);
        Assert.True(result.IsComplete);
        Assert.Same(session.Environment, session.Advisor!.QueryEnvironment);
        var root = result.ValidatedRoot!;
        Assert.True(root.HasNoTypedValue);
        Assert.True(root.IsComplexType);
        Assert.False(root.IsNilled);
        Assert.Null(root.SchemaTypeAnnotation);
        Assert.True(session.Advisor.OwnsNode(root, result.Facts[0], input, result.Origin));
        var scalar = result.Facts[^1].ReadTypedValue(default).Value;
        Assert.True(session.Advisor.OwnsTypedValue(scalar, input, result.Origin));
        using var snapshot = Open(session, input, result);
        var detached = new NativeSessionRunner(session).Run([snapshot], operation =>
        {
            var read = operation.ReadTypedValue(snapshot, scalar);
            Assert.Equal(SchemaResultKind.Supported, read.Kind);
            var evaluated = operation.Evaluate(new EvaluationContext().WithVariable("value", read.Value));
            Assert.True(SchemaAtomics.TryGetProvenance(evaluated, out var provenance));
            Assert.Same(result.Origin, provenance!.OriginalAssessment);
            Assert.Same(provider.DecimalType, provenance.DeclaredType);
            Assert.Same(provider.DecimalType, provenance.ActualType);
            return evaluated.ExactDecimalValue.ToInvariantString(256);
        });
        Assert.Equal("1", detached);
        var export = XDocument.Parse(root.ToXmlString());
        export.Root!.RemoveAll();
        var children = 0;
        foreach (var child in root.Children(XdmNodeKind.Element)) { Assert.True(child.IsNode); children++; }
        Assert.Equal(3, children);
    }

    /// <summary>Checks engine atomization receives the original element-only root state.</summary>
    [Fact]
    public void Atomize_ElementOnlyRoot_ThrowsFoty0012()
    {
        using var session = Session(Provider());
        using var input = Input();
        var result = Assess(session, input);
        using var snapshot = Open(session, input, result);
        session.Run([snapshot], operation =>
        {
            var error = Assert.Throws<InvalidOperationException>(() =>
                XPath31Expression.Compile("data(.)").Evaluate(operation.GetRoot(snapshot)).GetEffectiveBooleanValue());
            Assert.StartsWith("FOTY0012:", error.Message, StringComparison.Ordinal);
            Assert.Equal("FOTY0012", Assert.Throws<XPathErrorException>(() => operation.GetRoot(snapshot).TypedValue).CodeLocalName);
            return 0;
        });
        Assert.Equal("FOTY0012", result.Facts[0].ReadTypedValue(default).DiagnosticCode);
    }

    /// <summary>Checks invalid and unsupported outcomes never expose validated roots.</summary>
    /// <param name="xml">The captured instance.</param>
    /// <param name="expected">The expected Core assessment status.</param>
    [Theory]
    [InlineData("<order><tax>1</tax></order>", SchemaAssessmentStatus.Invalid)]
    [InlineData("<order><amount>1</amount><amount>2</amount><tax>-1</tax></order>", SchemaAssessmentStatus.Invalid)]
    [InlineData("<order flag='x'><amount>1</amount><amount>2</amount><tax>1</tax></order>", SchemaAssessmentStatus.Unsupported)]
    public void Assess_NonvalidNativeInput_PublishesNoRoot(string xml, SchemaAssessmentStatus expected)
    {
        using var session = Session(Provider());
        using var input = Input(xml);
        var result = Assess(session, input);
        Assert.Equal(expected, result.Status);
        Assert.Null(result.ValidatedRoot);
        Assert.Null(result.Evidence);
        Assert.Single(result.Diagnostics);
        Assert.False(input.IsAssessed);
    }

    /// <summary>Checks component handles authenticate actual membership rather than a copied authority.</summary>
    [Fact]
    public void Authority_OwnedAndForeignComponents_AnswersOrRefusesExplicitly()
    {
        var provider = Provider();
        var foreign = Provider();
        Assert.Same(provider.DecimalType, provider.ResolveType(new("http://www.w3.org/2001/XMLSchema", "decimal"), default).Value);
        Assert.Same(provider.RootDeclaration, provider.ResolveElementDeclaration(new("", "order"), default).Value);
        Assert.Equal(SchemaResultKind.NotFound, provider.ResolveElementDeclaration(new("", "tax"), default).Kind);
        Assert.True(provider.IsSameComponent(provider.DecimalType, provider.DecimalType, default).Value);
        Assert.False(provider.IsSameComponent(provider.DecimalType, provider.RootDeclaration, default).Value);
        Assert.False(provider.Owns(foreign.DecimalType));
        Assert.False(provider.Owns(new CopiedComponent(provider)));
        Assert.Throws<ArgumentException>(() => provider.IsSameComponent(provider.DecimalType, foreign.DecimalType, default));
        Assert.Equal(SchemaResultKind.Unsupported, provider.IsDerivedFrom(provider.DecimalType, provider.DecimalType, default).Kind);
        Assert.Equal(SchemaResultKind.Unsupported, provider.IsAffiliatedWith(provider.RootDeclaration, provider.RootDeclaration, default).Kind);
        Assert.Equal(SchemaResultKind.Unsupported, provider.GetComponentClosure(provider.RootDeclaration, default).Kind);
        Assert.Equal(SchemaResultKind.Unsupported, provider.ResolveType(new("", "anonymous"), default).Kind);
    }

    /// <summary>Checks advisor issuance is bound to exact facts, node, input and assessment origin.</summary>
    [Fact]
    public void Advisor_CopiedOrCrossBoundEvidence_RefusesWithoutForeignGetters()
    {
        var provider = Provider();
        using var session = Session(provider);
        using var otherSession = Session(provider);
        using var input = Input();
        using var other = Input();
        var result = Assess(session, input);
        var facts = result.Facts[^1];
        var value = facts.ReadTypedValue(default).Value;
        Assert.False(otherSession.Advisor!.OwnsAssessment(result.Origin));
        Assert.False(otherSession.Advisor.OwnsNodeFacts(facts));
        Assert.False(session.Advisor!.OwnsNode(input.Root, facts, input, result.Origin));
        Assert.False(input.OwnsNode(new NativeSessionNode(input, new XDocumentNode(new XElement("forged")))));
        Assert.False(session.Advisor.OwnsTypedValue(value, other, result.Origin));
        Assert.False(session.Advisor.OwnsTypedValue(value, input, null));
        Assert.False(session.Advisor.OwnsNodeFacts(new CopiedFacts()));
        var forged = new NativeSchemaProvider.Facts(input, input.ElementNodes[^1],
            (NativeSchemaProvider.Origin)result.Origin, provider.DecimalType, provider.RootDeclaration,
            new NativeElementState(ProviderSchema().Children[0], null));
        Assert.False(session.Advisor.OwnsNodeFacts(forged));
        Assert.False(session.Advisor.OwnsNode(input.ElementNodes[^1], forged, input, result.Origin));
        using var snapshot = Open(session, input, result);
        session.Run([snapshot], operation =>
        {
            Assert.Throws<ArgumentException>(() => operation.ReadTypedValue(snapshot, new CopiedValue()));
            return 0;
        });
    }

    /// <summary>Checks unsupported captured environments and foreign inputs are refused before getters.</summary>
    [Fact]
    public void BindAndAssess_ForeignObjects_RefuseBeforeGetters()
    {
        var provider = Provider();
        Assert.Equal(SchemaResultKind.Unsupported, provider.Bind(new ForeignEnvironment(), default).Kind);
        using var session = Session(provider);
        var result = session.Advisor!.Assess(new(new ForeignInput(), SchemaAssessmentMode.Strict, null, null, Context, null), default);
        Assert.Equal(SchemaAssessmentStatus.Unsupported, result.Status);
        Assert.Null(result.ValidatedRoot);
        Assert.Equal(SchemaResultKind.Unsupported, SchemaQuerySession.CompileXPath("$value", Limits,
            new CompileOptions { Namespaces = new Dictionary<string, string> { ["custom"] = "urn:custom" } }, provider).Kind);
    }

    /// <summary>Checks original evidence cannot be rewritten by reassessment or a new advisor.</summary>
    [Fact]
    public void Assess_AlreadyAssessedInput_RefusesAndPreservesOriginalFacts()
    {
        var provider = Provider();
        using var session = Session(provider);
        using var other = Session(provider);
        using var input = Input();
        var original = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Unsupported, Assess(session, input).Status);
        Assert.Equal(SchemaAssessmentStatus.Unsupported, Assess(other, input).Status);
        Assert.True(session.Advisor!.OwnsAssessment(original.Origin));
        Assert.False(other.Advisor!.OwnsAssessment(original.Origin));
        Assert.Same(original.Facts[0].Declaration, provider.RootDeclaration);
    }

    /// <summary>Checks unimplemented compatibility returns no handoff even for equal schema text.</summary>
    [Fact]
    public void OpenCompatibleSnapshot_IndependentEqualSchemas_ReturnsUnsupportedWithoutView()
    {
        using var source = Session(Provider());
        using var target = Session(Provider());
        using var input = Input();
        var result = Assess(source, input);
        using var snapshot = Open(source, input, result);
        var compatible = target.OpenCompatibleSnapshot(snapshot);
        Assert.Equal(SchemaCompatibilityDecision.Unsupported, compatible.Decision);
        Assert.Null(compatible.Snapshot);
        Assert.True(source.Advisor!.OwnsAssessment(result.Origin));
    }

    /// <summary>Checks deferred values and nodes refuse access when the host owner closes.</summary>
    [Fact]
    public void Dispose_InputOwner_RevokesBorrowedNodesFactsAndDeferredValues()
    {
        using var session = Session(Provider());
        var input = Input();
        var result = Assess(session, input);
        var facts = result.Facts[^1];
        var typed = facts.ReadTypedValue(default).Value;
        var cursor = typed.AtomicItems.GetEnumerator();
        var root = result.ValidatedRoot!;
        var nodes = root.Children(XdmNodeKind.Element).GetEnumerator();
        input.Dispose();
        Assert.False(session.Advisor!.OwnsAssessment(result.Origin));
        Assert.False(session.Advisor.OwnsNodeFacts(facts));
        Assert.Throws<ObjectDisposedException>(() => root.StringValue);
        Assert.Throws<ObjectDisposedException>(() => facts.Type);
        Assert.Throws<ObjectDisposedException>(() => cursor.MoveNext());
        Assert.Throws<ObjectDisposedException>(() => nodes.MoveNext());
        Assert.True(input.ResourcesReleased);
    }

    /// <summary>Checks drain cancellation does not release a resource retained by raw asynchronous work.</summary>
    /// <returns>The completion of the deterministic lifetime control.</returns>
    [Fact]
    public async Task RunAsync_CanceledDrainWait_RetainsHostResourcesUntilRawCompletion()
    {
        using var session = Session(Provider());
        using var input = Input();
        var result = Assess(session, input);
        var snapshot = Open(session, input, result);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var raw = session.RunAsync([snapshot], async _ =>
        {
            started.SetResult();
            await release.Task;
            return 7;
        });
        await started.Task;
        session.Dispose();
        snapshot.Dispose();
        input.Dispose();
        Assert.False(input.ResourcesReleased);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        try
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => session.DrainAsync(cancelled.Token));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => input.DrainAsync(cancelled.Token));
            Assert.False(input.ResourcesReleased);
        }
        finally { release.SetResult(); }
        Assert.Equal(7, await raw);
        await session.DrainAsync();
        await input.DrainAsync();
        Assert.True(input.ResourcesReleased);
        Assert.Equal(0, input.ActiveLeases);
    }

    /// <summary>Checks unsupported modes, diagnostic budgets and pre-canceled native assessment.</summary>
    [Fact]
    public void Assess_ModesBudgetsAndCancellation_RefusesOrThrowsWithoutPartialSuccess()
    {
        var provider = Provider();
        using var session = Session(provider);
        using var input = Input();
        var request = new SchemaAssessmentRequest(input, SchemaAssessmentMode.Lax, null, null, Context, new(1, 1));
        var refused = session.Advisor!.Assess(request, default);
        Assert.Equal(SchemaAssessmentStatus.Unsupported, refused.Status);
        Assert.True(refused.DiagnosticsTruncated);
        Assert.Empty(refused.Diagnostics);
        Assert.Null(refused.ValidatedRoot);
        Assert.Throws<ArgumentException>(() => session.Advisor.Assess(request with { Limits = new(0, 1) }, default));
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Assert.Throws<OperationCanceledException>(() => session.Advisor.Assess(request, cancelled.Token));
        Assert.False(input.IsAssessed);
        Assert.Equal(0, input.ActiveLeases);
        Assert.Equal(SchemaResultKind.Unsupported, session.Advisor.ConstructSimpleValue(XdmValue.FromInteger(1), provider.DecimalType, Context, default).Kind);
    }

    private static NativeDecimalSchema ProviderSchema() => NativeDecimalSchema.Compile(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TestData", "Schemas", "native-decimal.xsd")), new(256, 256)).Value!;

    /// <summary>Checks complete container adapters expire with raw work while copied payloads survive.</summary>
    [Fact]
    public void ReadTypedContainer_RawOperationEnds_ExpiresBorrowedAdapterOnly()
    {
        using var session = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        using var snapshot = Open(session, input, assessment);
        var result = session.Run([snapshot], operation =>
        {
            var read = operation.ReadTypedContainer(snapshot, assessment.Facts[^1].ReadTypedValue(default).Value);
            Assert.Equal(SchemaResultKind.Supported, read.Kind);
            Assert.False(read.Value.IsList);
            var item = Assert.Single(read.Value.AtomicItems);
            Assert.Same(assessment.Origin, item.TypeEvidence.OriginalAssessment);
            return (Container: read.Value, Plain: item.Value.ExactDecimalValue);
        });
        Assert.Equal("1", result.Plain.ToInvariantString(256));
        Assert.Throws<ObjectDisposedException>(() => result.Container.GoverningType);
        Assert.NotNull(assessment.Facts[^1].Type);
    }

    /// <summary>Checks registered scalar provenance expires on snapshot close without closing its host owner.</summary>
    [Fact]
    public void Dispose_Snapshot_ExpiresScalarReceiptButKeepsProviderOwnerAlive()
    {
        using var session = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        var snapshot = Open(session, input, assessment);
        var result = session.Run([snapshot], operation =>
        {
            var scalar = operation.ReadTypedValue(snapshot, assessment.Facts[^1].ReadTypedValue(default).Value).Value;
            Assert.True(SchemaAtomics.TryGetProvenance(scalar, out var provenance));
            return (Scalar: scalar, Provenance: provenance!);
        });
        snapshot.Dispose();
        Assert.False(SchemaAtomics.TryGetProvenance(result.Scalar, out _));
        Assert.Throws<ObjectDisposedException>(() => result.Provenance.DeclaredType);
        Assert.True(session.Advisor!.OwnsAssessment(assessment.Origin));
        Assert.Equal(0, input.ActiveLeases);
        Assert.NotEmpty(input.Root.ToXmlString());
    }

    /// <summary>Checks exact supplied scale is admitted at the query ceiling and refused one beyond.</summary>
    [Fact]
    public void ReadTypedValue_ScaleBoundary_AdmitsExactValueAndRefusesExcess()
    {
        using var session = SchemaQuerySession.CompileXPath("$value", new SchemaQueryLimits(1, 4, 1, 10, 2), assessor: Provider()).Value;
        using var exact = Input("<order><amount>1</amount><amount>2</amount><tax>1.23</tax></order>");
        var assessment = Assess(session, exact);
        using (var snapshot = Open(session, exact, assessment))
            Assert.Equal("1.23", session.Run([snapshot], operation => operation.ReadTypedValue(snapshot,
                assessment.Facts[^1].ReadTypedValue(default).Value).Value.ExactDecimalValue.ToInvariantString(256)));
        using var excess = Input("<order><amount>1</amount><amount>2</amount><tax>1.234</tax></order>");
        var other = Assess(session, excess);
        using var beyond = Open(session, excess, other);
        session.Run([beyond], operation =>
        {
            Assert.Throws<NotSupportedException>(() => operation.ReadTypedValue(beyond, other.Facts[^1].ReadTypedValue(default).Value));
            return 0;
        });
    }

    /// <summary>Checks missing membership and foreign/closed snapshots with actual native inputs.</summary>
    [Fact]
    public void Run_ForeignOrClosedNativeAdmission_RejectsBeforeCallback()
    {
        using var session = Session(Provider());
        using var foreign = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        var snapshot = Open(session, input, assessment);
        var called = false;
        Assert.Throws<ArgumentException>(() => foreign.Run([snapshot], _ => called = true));
        session.Run([], operation =>
        {
            Assert.Throws<ArgumentException>(() => operation.ReadTypedValue(snapshot, assessment.Facts[^1].ReadTypedValue(default).Value));
            return 0;
        });
        snapshot.Dispose();
        Assert.Throws<ObjectDisposedException>(() => session.Run([snapshot], _ => called = true));
        Assert.False(called);
        Assert.Equal(0, input.ActiveLeases);
    }

    /// <summary>Checks a pre-canceled host runner never invokes work and remains usable.</summary>
    [Fact]
    public void Run_PreCanceled_LeavesGateAndAdmissionUsable()
    {
        using var session = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        using var snapshot = Open(session, input, assessment);
        var runner = new NativeSessionRunner(session);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var called = false;
        Assert.Throws<OperationCanceledException>(() => runner.Run([snapshot], _ => called = true, cancellation.Token));
        Assert.False(called);
        Assert.Equal(6, runner.Run([snapshot], _ => 6));
    }

    /// <summary>Checks asynchronous callback failure releases the shared sequential runner gate.</summary>
    /// <returns>The completion of the asynchronous failure control.</returns>
    [Fact]
    public async Task RunAsync_CallbackFault_ReleasesGateAfterActualCompletion()
    {
        using var session = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        using var snapshot = Open(session, input, assessment);
        var runner = new NativeSessionRunner(session);
        await Assert.ThrowsAsync<InvalidOperationException>(() => runner.RunAsync<int>([snapshot],
            _ => Task.FromException<int>(new InvalidOperationException("async control"))));
        Assert.Equal(9, await runner.RunAsync([snapshot], _ => Task.FromResult(9)));
        Assert.Equal(1, input.ActiveLeases);
    }

    /// <summary>Checks host leases reject cancellation and dispose exactly once.</summary>
    [Fact]
    public void Enter_LeaseCancellationAndDoubleDispose_KeepsBalancedOwnership()
    {
        using var input = Input();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.Throws<OperationCanceledException>(() => input.Enter(cancellation.Token));
        Assert.Equal(0, input.ActiveLeases);
        var lease = input.Enter(default);
        Assert.Equal(1, input.ActiveLeases);
        lease.Dispose();
        lease.Dispose();
        Assert.Equal(0, input.ActiveLeases);
        Assert.Throws<ObjectDisposedException>(() => lease.ThrowIfUnavailable(default));
    }

    /// <summary>Checks invalid/default lookup names reject as arguments instead of null dereferences.</summary>
    [Fact]
    public void Resolve_DefaultExpandedName_RejectsInvalidArgument()
    {
        var provider = Provider();
        Assert.Throws<ArgumentException>(() => provider.ResolveElementDeclaration(default, default));
        Assert.Throws<ArgumentException>(() => provider.ResolveType(default, default));
        Assert.Throws<ArgumentException>(() => provider.ResolveAttributeDeclaration(default, default));
    }

    /// <summary>Checks overlapping work on the same admitted input refuses without leaking a lease.</summary>
    /// <returns>The completion of the deterministic concurrency control.</returns>
    [Fact]
    public async Task Run_OverlappingSameInput_RefusesAndKeepsOriginalAdmissionUsable()
    {
        using var session = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        using var snapshot = Open(session, input, assessment);
        var runner = new NativeSessionRunner(session);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var raw = runner.RunAsync([snapshot], async _ => { started.SetResult(); await release.Task; return 1; });
        await started.Task;
        using var cancelledWait = new CancellationTokenSource();
        cancelledWait.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => raw.WaitAsync(cancelledWait.Token));
        try { Assert.Throws<NotSupportedException>(() => runner.Run([snapshot], _ => 2)); }
        finally { release.SetResult(); }
        Assert.Equal(1, await raw);
        Assert.Equal(1, input.ActiveLeases);
        Assert.Equal(3, runner.Run([snapshot], _ => 3));
    }

    /// <summary>Checks the engine applies its numeric admission capacity to real native values.</summary>
    [Fact]
    public void ReadTypedValue_RealNativeValueBeyondQueryCapacity_Refuses()
    {
        var provider = Provider();
        using var session = SchemaQuerySession.CompileXPath("$value", new SchemaQueryLimits(1, 4, 1, 3, 2), assessor: provider).Value;
        using var input = Input("<order><amount>1</amount><amount>2</amount><tax>1234</tax></order>");
        var assessment = Assess(session, input);
        Assert.Equal(SchemaAssessmentStatus.Valid, assessment.Status);
        using var snapshot = Open(session, input, assessment);
        session.Run([snapshot], operation =>
        {
            Assert.Throws<NotSupportedException>(() => operation.ReadTypedValue(snapshot, assessment.Facts[^1].ReadTypedValue(default).Value));
            return 0;
        });
        Assert.Equal(1, input.ActiveLeases);
    }

    /// <summary>Checks cancellation during episode capture cannot publish partial assessment.</summary>
    [Fact]
    public void Assess_CancellationDuringEpisodeCapture_ThrowsAndReleasesLease()
    {
        using var session = Session(Provider());
        using var input = Input();
        using var cancellation = new CancellationTokenSource();
        var request = new SchemaAssessmentRequest(input, SchemaAssessmentMode.Strict, null, null, new CancelingEpisode(cancellation), null);
        Assert.Throws<OperationCanceledException>(() => session.Advisor!.Assess(request, cancellation.Token));
        Assert.False(input.IsAssessed);
        Assert.Equal(0, input.ActiveLeases);
    }

    /// <summary>Checks an operation fault releases the sequential host gate.</summary>
    [Fact]
    public void Run_CallbackFault_ReleasesRunnerGateAndKeepsSnapshotUsable()
    {
        using var session = Session(Provider());
        using var input = Input();
        var assessment = Assess(session, input);
        using var snapshot = Open(session, input, assessment);
        var runner = new NativeSessionRunner(session);
        Assert.Throws<InvalidOperationException>(() => runner.Run<int>([snapshot], _ => throw new InvalidOperationException("control")));
        Assert.Equal(4, runner.Run([snapshot], _ => 4));
    }

    /// <summary>Checks actual native scalar-cache and snapshot admission quotas.</summary>
    [Fact]
    public void OpenAndRead_RealNativeQuotaBoundaries_RefuseWithoutLeakingAdmissions()
    {
        var provider = Provider();
        using var session = SchemaQuerySession.CompileXPath("$value", new SchemaQueryLimits(1, 1, 1, 256, 256), assessor: provider).Value;
        using var input = Input();
        using var other = Input();
        var assessment = Assess(session, input);
        var second = Assess(session, other);
        using var snapshot = Open(session, input, assessment);
        Assert.Throws<InvalidOperationException>(() => session.OpenSnapshot(other, other, second.Origin));
        Assert.Equal(0, other.ActiveLeases);
        session.Run([snapshot], operation =>
        {
            Assert.Equal(SchemaResultKind.Supported, operation.ReadTypedValue(snapshot, assessment.Facts[1].ReadTypedValue(default).Value).Kind);
            Assert.Throws<NotSupportedException>(() => operation.ReadTypedValue(snapshot, assessment.Facts[2].ReadTypedValue(default).Value));
            return 0;
        });
    }

    /// <summary>Checks malformed and DTD capture failures precede native assessment.</summary>
    /// <param name="xml">The capture input.</param>
    /// <param name="outcome">The expected refusal kind.</param>
    [Theory]
    [InlineData("<order", (int)NativeOutcome.Invalid)]
    [InlineData("<!DOCTYPE order><order/>", (int)NativeOutcome.Unsupported)]
    public void Capture_InvalidOrUnsupportedXml_PublishesNoInput(string xml, int outcome)
    {
        var result = NativeSchemaInput.Capture(xml);
        Assert.Equal((NativeOutcome)outcome, result.Outcome);
        Assert.Null(result.Value);
    }
    private static NativeSchemaProvider Provider() => new(ProviderSchema());
    private static NativeSchemaInput Input(string? xml = null) => NativeSchemaInput.Capture(xml ??
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TestData", "Schemas", "native-decimal.xml"))).Value!;
    private static SchemaQuerySession Session(NativeSchemaProvider provider)
    {
        var result = SchemaQuerySession.CompileXPath("$value", Limits, assessor: provider);
        Assert.True(result.Kind == SchemaResultKind.Supported, result.DiagnosticCode);
        return result.Value;
    }
    private static NativeSchemaProvider.Assessment Assess(SchemaQuerySession session, NativeSchemaInput input) =>
        (NativeSchemaProvider.Assessment)session.Advisor!.Assess(new(input, SchemaAssessmentMode.Strict, null, null, Context, null), default);
    private static SchemaQuerySnapshot Open(SchemaQuerySession session, NativeSchemaInput input, NativeSchemaProvider.Assessment assessment)
    {
        var result = session.OpenSnapshot(input, input, assessment.Origin);
        Assert.True(result.Kind == SchemaResultKind.Supported, result.DiagnosticCode);
        return result.Value;
    }
    private sealed record Episode(DateTimeOffset CurrentDateTime, int ImplicitTimezoneOffsetMinutes) : ISchemaAssessmentEpisode;
    private sealed class CancelingEpisode(CancellationTokenSource cancellation) : ISchemaAssessmentEpisode
    {
        public DateTimeOffset CurrentDateTime { get { cancellation.Cancel(); return Context.CurrentDateTime; } }
        public int ImplicitTimezoneOffsetMinutes => Context.ImplicitTimezoneOffsetMinutes;
    }
    private sealed class CopiedComponent(ISchemaAuthority authority) : ISchemaComponentHandle
    {
        public ISchemaAuthority Authority => authority;
    }
    private sealed class CopiedFacts : ISchemaNodeFacts
    {
        public ISchemaComponentHandle Type => throw new InvalidOperationException("Foreign getter.");
        public ISchemaComponentHandle? Declaration => throw new InvalidOperationException("Foreign getter.");
        public ISchemaAssessmentOrigin Origin => throw new InvalidOperationException("Foreign getter.");
        public bool HasNoTypedValue => throw new InvalidOperationException("Foreign getter.");
        public bool IsNilled => throw new InvalidOperationException("Foreign getter.");
        public SchemaResult<ISchemaTypedValue> ReadTypedValue(CancellationToken cancellationToken) => throw new InvalidOperationException("Foreign getter.");
    }
    private sealed class CopiedValue : ISchemaTypedValue
    {
        public ISchemaComponentHandle GoverningType => throw new InvalidOperationException("Foreign getter.");
        public bool IsList => throw new InvalidOperationException("Foreign getter.");
        public IEnumerable<SchemaAtomicItem> AtomicItems => throw new InvalidOperationException("Foreign getter.");
        public bool TryGetSingleAtomic(out SchemaAtomicItem item) => throw new InvalidOperationException("Foreign getter.");
    }
    private sealed class ForeignInput : ISchemaAssessmentInput
    {
        public IXdmNode Root => throw new InvalidOperationException("Foreign getter.");
        public ISchemaSourceBinding Source => throw new InvalidOperationException("Foreign getter.");
        public ISchemaSnapshotBinding Snapshot => throw new InvalidOperationException("Foreign getter.");
        public void ThrowIfUnavailable(CancellationToken cancellationToken) => throw new InvalidOperationException("Foreign getter.");
        public bool OwnsNode(IXdmNode node) => throw new InvalidOperationException("Foreign getter.");
    }
    private sealed class ForeignEnvironment : IQuerySemanticEnvironment
    {
        public QueryHostLanguage HostLanguage => throw new InvalidOperationException("Foreign getter.");
        public string HostVersion => throw new InvalidOperationException("Foreign getter.");
        public Uri XdmSpecificationRevision => throw new InvalidOperationException("Foreign getter.");
        public string BehaviorProfile => throw new InvalidOperationException("Foreign getter.");
        public IQueryStaticContext StaticContext => throw new InvalidOperationException("Foreign getter.");
        public string DescriptorFormatVersion => throw new InvalidOperationException("Foreign getter.");
        public string StaticContextFingerprint => throw new InvalidOperationException("Foreign getter.");
    }
}
