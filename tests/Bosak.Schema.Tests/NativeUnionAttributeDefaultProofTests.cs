// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies omitted union attributes and their original named members.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 08-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Xml.Linq;
using Bosak.Schema.Tests.NodeData;
using Bosak.XPath.Core.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies schema-supplied union attributes and detached export.</summary>
public sealed class NativeUnionAttributeDefaultProofTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="e" type="Child" maxOccurs="3"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:simpleType name="Bool"><xs:restriction base="xs:boolean"/></xs:simpleType>
          <xs:simpleType name="Int"><xs:restriction base="xs:int"/></xs:simpleType>
          <xs:simpleType name="Text"><xs:restriction base="xs:string"/></xs:simpleType>
          <xs:simpleType name="Union"><xs:union memberTypes="Bool Int Text"/></xs:simpleType>
          <xs:complexType name="Child"><xs:simpleContent><xs:extension base="xs:string">
            <xs:attribute name="a" type="Union" default="0"/>
            <xs:attribute name="b" type="Union" default="+5"/>
            <xs:attribute name="c" type="Union" default="abc"/>
          </xs:extension></xs:simpleContent></xs:complexType>
        </xs:schema>
        """;
    private const string Instance = "<root><e a='1'/><e><!--keep--></e></root>";

    /// <summary>Verifies component identity and the unaugmented captured tree.</summary>
    [Fact]
    public void CompiledDefaultsRetainNamedMemberAndCapturedOwner()
    {
        using var fixture = new Fixture(Schema, Instance);
        Assert.Equal(SchemaAssessmentStatus.Valid, fixture.Assessment.Status);
        Assert.Equal(6, fixture.Assessment.DescendantAttributeFacts.Length);
        var firstAttributes = fixture.Element([0]).Attributes().GetEnumerator();
        Assert.True(firstAttributes.MoveNext());
        Assert.False(firstAttributes.MoveNext());
        var secondAttributes = fixture.Element([1]).Attributes().GetEnumerator();
        Assert.False(secondAttributes.MoveNext());
        var names = new[] { "a", "b", "c" };
        var members = new[] { "Bool", "Int", "Text" };
        for (var index = 0; index < names.Length; index++)
        {
            var fact = fixture.Assessment.DescendantAttributeFacts[index + 3];
            Assert.Equal(1, Assert.Single(fact.OwnerElementPath));
            Assert.Equal(names[index], fact.NativeDeclaration.Name);
            Assert.Same(fact.NativeDeclaration, fact.NativeDeclaration.CanonicalDeclaration);
            Assert.Same(fact.NativeDeclaration, fixture.Assessment.DescendantAttributeFacts[index].NativeDeclaration);
            Assert.Same(fixture.Provider.ResolveType(new("", "Union"), default).Value, fact.Type);
            var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
            Assert.Same(fixture.Provider.ResolveType(new("", members[index]), default).Value, atom.TypeEvidence.ActualType);
            Assert.Same(fixture.Assessment.Origin, atom.TypeEvidence.OriginalAssessment);
        }
    }

    /// <summary>Verifies typed values and detached export on repeated child owners.</summary>
    [Fact]
    public void FacadesReadAndExportDefaultsAtEachOwner()
    {
        var options = new NativeSchemaSessionOptions(256, 256, 16384, 65536, 2, 256, 1, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var native = NativeSchemaSession.Create(Schema, options).Value!;
        using var data = NativeSchemaNodeDataSession.Create(Schema, options).Value!;
        var nativeResult = native.Assess(Instance, context);
        var dataResult = data.Assess(Instance, context);
        Assert.Equal(NativeSchemaOutcome.Valid, nativeResult.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, dataResult.Outcome);
        using var nativeDoc = nativeResult.Value!;
        using var dataDoc = dataResult.Value!;
        Assert.Equal(6, nativeDoc.DescendantAttributeCount);
        Assert.True(nativeDoc.ReadDescendantAttribute(0).Value.BooleanValue);
        Assert.False(nativeDoc.ReadDescendantAttribute(3).Value.BooleanValue);
        Assert.Equal(5, (int)nativeDoc.ReadDescendantAttribute(4).Value.IntegerValue);
        Assert.Equal("abc", nativeDoc.ReadDescendantAttribute(5).Value.StringValue);
        Assert.True(dataDoc.ReadAttribute([0], "", "a").BooleanValue);
        Assert.False(dataDoc.ReadAttribute([1], "", "a").BooleanValue);
        Assert.Equal(5, (int)dataDoc.ReadAttribute([1], "", "b").IntegerValue);
        Assert.Equal("abc", dataDoc.ReadAttribute([1], "", "c").StringValue);
        var expected = XElement.Parse("<root><e a='1' b='+5' c='abc'/><e a='0' b='+5' c='abc'><!--keep--></e></root>");
        var exportedNative = nativeDoc.ExportXml();
        var exportedData = dataDoc.ExportXml();
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(exportedNative)));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(exportedData)));
        var reopenedNative = native.Assess(exportedNative, context);
        var reopenedData = data.Assess(exportedData, context);
        using var reopenedNativeDoc = reopenedNative.Value;
        using var reopenedDataDoc = reopenedData.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
    }
}
