// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 November 2026
// PURPOSE              : Verifies bounded instance type selection through public owned facades.
// SPECIAL NOTES        : Public consumer tests without internal or friend access.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 25-11-2026     | Reconcile measured compound admissions without editing original fixtures |
//                      | Charles Korthout | 0.3   | 02-12-2026     | Verify atomic instance-type selection through unfaceted unions                         |
//                      | Charles Korthout | 0.4   | 02-12-2026     | Verify list overrides, typed items, and restriction blocking                             |
//                      | Charles Korthout | 0.5   | 02-12-2026     | Verify nested union selection, facets, and list-valued results                           |
//                      | Charles Korthout | 0.6   | 02-12-2026     | Verify integer-family overrides on decimal elements                                     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Verifies selected restrictions through both public owned facades.</summary>
public sealed class NativeInstanceTypeConsumerTests
{
    private static NativeSchemaSessionOptions Options() => new(256,256,1024,65536,1,32,1,256,256);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch,0);
    private static string Text(NativeScalarValue value) => value.Kind switch
    {
        NativeScalarKind.String => value.StringValue,
        NativeScalarKind.Boolean => value.BooleanValue ? "true" : "false",
        NativeScalarKind.Integer => value.IntegerValue.ToString(CultureInfo.InvariantCulture),
        _ => value.DecimalValue.ToInvariantString(256)
    };
    /// <summary>Gets the concrete proposal payloads, separately for each public owned facade.</summary>
    /// <returns>Proposed identity, payload and facade choice.</returns>
    public static IEnumerable<object[]> Cases()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","InstanceTypes","cases.json")));
        foreach(var row in data.RootElement.GetProperty("rows").EnumerateArray())
            if(row.TryGetProperty("schema",out _))foreach(var nodeData in new[]{false,true})yield return [row.GetProperty("id").GetString()!,row.GetRawText(),nodeData];
    }
    /// <summary>Both owned facades enforce selected types and complete request failures without partial output.</summary>
    /// <param name="id">Original proposed identity.</param>
    /// <param name="payload">Schema, instance and bounded expected result.</param>
    /// <param name="nodeData">Selects the fixed data facade.</param>
    [Theory][MemberData(nameof(Cases))]
    public void ProposalPayloads_ExecuteActualNativeSelection(string id,string payload,bool nodeData)
    {
        Assert.StartsWith("XT-",id);using var data=JsonDocument.Parse(payload);var row=data.RootElement;var schema=row.GetProperty("schema").GetString()!;var xml=row.GetProperty("instance").GetString()!;var expected=id is "XT-029" or "XT-047"?new[]{"Valid"}:row.GetProperty("proposedAssessment").GetString()!.Split('/');var compile=id=="XT-051"?"Valid":row.GetProperty("expectedCompile").GetString();var path=row.TryGetProperty("path",out var pathRow)?pathRow.EnumerateArray().Select(n=>n.GetInt32()).ToArray():new[]{0};
        NativeScalarValue? detached=null;
        if(nodeData)
        {
            var created=NativeSchemaNodeDataSession.Create(schema,Options());Assert.Equal(compile,created.Outcome.ToString());if(created.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(created.Value);return;}using var session=created.Value!;var result=session.Assess(xml,Context);Assert.Equal(expected[0],result.Outcome.ToString());
            if(result.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(result.Value);if(expected.Length>1)Assert.Equal(expected[1],Assert.Single(result.Diagnostics).UnsupportedReason.ToString());return;}
            using var document=result.Value!;detached=document.ReadElement(System.Collections.Immutable.ImmutableArray.CreateRange(path));var exported=document.ExportXml();Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(exported)));var text=Text(detached);document.Dispose();using var reopened=session.Assess(exported,Context).Value!;Assert.Equal(text,Text(reopened.ReadElement(System.Collections.Immutable.ImmutableArray.CreateRange(path))));
        }
        else
        {
            var created=NativeSchemaSession.Create(schema,Options());Assert.Equal(compile,created.Outcome.ToString());if(created.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(created.Value);return;}using var session=created.Value!;var result=session.Assess(xml,Context);Assert.Equal(expected[0],result.Outcome.ToString());
            if(result.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(result.Value);if(expected.Length>1)Assert.Equal(expected[1],Assert.Single(result.Diagnostics).UnsupportedReason.ToString());return;}
            using var document=result.Value!;Assert.Equal(1,document.ScalarCount);detached=document.ReadScalar(0);var exported=document.ExportXml();Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(exported)));var text=Text(detached);document.Dispose();using var reopened=session.Assess(exported,Context).Value!;Assert.Equal(text,Text(reopened.ReadScalar(0)));
        }
        Assert.NotNull(detached);Assert.NotEmpty(Text(detached));
    }

    /// <summary>Checks atomic, list, and union member overrides while preserving the original element controls.</summary>
    /// <param name="declared">The union type declared on the element.</param>
    /// <param name="requested">The instance-specified type.</param>
    /// <param name="block">The element's explicit block setting.</param>
    /// <param name="value">The element content.</param>
    /// <param name="nested">Whether to assess a local element.</param>
    /// <param name="outcome">The expected assessment outcome.</param>
    [Theory]
    [InlineData("Inner", "xs:integer", "", "7", false, NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "xs:unsignedByte", "", "7", true, NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "xs:unsignedByte", "substitution", "7", false, NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "xs:unsignedByte", "", "256", true, NativeSchemaOutcome.Invalid)]
    [InlineData("Outer", "xs:integer", "restriction", "7", false, NativeSchemaOutcome.Invalid)]
    [InlineData("Faceted", "xs:integer", "", "7", false, NativeSchemaOutcome.Invalid)]
    [InlineData("ViaFaceted", "xs:integer", "", "7", true, NativeSchemaOutcome.Invalid)]
    [InlineData("Outer", "xs:date", "", "2026-12-02", false, NativeSchemaOutcome.Invalid)]
    [InlineData("WithList", "Numbers", "", "7", false, NativeSchemaOutcome.Valid)]
    [InlineData("WithList", "Numbers", "", "", false, NativeSchemaOutcome.Valid)]
    [InlineData("WithList", "Pair", "", "8 7", true, NativeSchemaOutcome.Valid)]
    [InlineData("WithList", "Pair", "", "7", true, NativeSchemaOutcome.Invalid)]
    [InlineData("WithList", "Numbers", "restriction", "7 8", false, NativeSchemaOutcome.Invalid)]
    [InlineData("Outer", "Inner", "", "7", false, NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "Inner", "restriction", "7", false, NativeSchemaOutcome.Invalid)]
    [InlineData("Outer", "Faceted", "", "7", false, NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "Faceted", "", "8", false, NativeSchemaOutcome.Invalid)]
    [InlineData("MixedOuter", "Mixed", "", "8 7", true, NativeSchemaOutcome.Valid)]
    public void UnionMemberOverride(string declared, string requested, string block, string value,
        bool nested, NativeSchemaOutcome outcome)
    {
        const string schemaNamespace = "http://www.w3.org/2001/XMLSchema";
        const string instanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";
        var declaration = $"<xs:element name='value' type='{declared}' block='{block}'/>";
        var schema = $"""
            <xs:schema xmlns:xs="{schemaNamespace}">
              <xs:simpleType name="Inner"><xs:union memberTypes="xs:integer xs:boolean"/></xs:simpleType>
              <xs:simpleType name="Outer"><xs:union memberTypes="xs:string Inner"/></xs:simpleType>
              <xs:simpleType name="Faceted"><xs:restriction base="Inner">
                <xs:enumeration value="7"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="ViaFaceted"><xs:union memberTypes="xs:string Faceted"/></xs:simpleType>
              <xs:simpleType name="Numbers"><xs:list itemType="xs:integer"/></xs:simpleType>
              <xs:simpleType name="WithList"><xs:union memberTypes="xs:string Numbers"/></xs:simpleType>
              <xs:simpleType name="Pair"><xs:restriction base="Numbers">
                <xs:length value="2"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="Mixed"><xs:union memberTypes="xs:boolean Numbers"/></xs:simpleType>
              <xs:simpleType name="MixedOuter"><xs:union memberTypes="xs:string Mixed"/></xs:simpleType>
              {declaration}
              <xs:element name="r"><xs:complexType><xs:sequence>
                {declaration}
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var instance = $"<value xmlns:xs='{schemaNamespace}' xmlns:xsi='{instanceNamespace}' xsi:type='{requested}'>{value}</value>";
        if (nested) instance = $"<r>{instance}</r>";

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 1, 32, maxTypedResultAtoms: 2, 256, 256);
        var scalar = NativeSchemaSession.Create(schema, options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(schema, options);
        using var dataSession = data.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var scalarResult = scalarSession.Assess(instance, Context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(instance, Context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            if (requested is "Numbers" or "Pair" or "Mixed")
            {
                var scalarItems = nested ? scalarDocument.ReadScalarItems(0) : scalarDocument.ReadRootItems();
                var dataItems = dataDocument.ReadElementItems(nested ? [0] : []);
                var expectedValues = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Assert.All(scalarItems, item => Assert.Equal(NativeScalarKind.Integer, item.Kind));
                Assert.All(dataItems, item => Assert.Equal(NativeScalarKind.Integer, item.Kind));
                Assert.Equal(expectedValues, scalarItems.Select(Text));
                Assert.Equal(expectedValues, dataItems.Select(Text));
                return;
            }

            var scalarValue = nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
            var dataValue = dataDocument.ReadElement(nested ? [0] : []);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal(value, Text(scalarValue));
            Assert.Equal(value, Text(dataValue));
        }
    }

    /// <summary>Checks integer selection, original blocking, and exact decimal fixed values.</summary>
    /// <param name="requested">The instance-specified integer type.</param>
    /// <param name="attributes">The declaration's additional attributes.</param>
    /// <param name="value">The original lexical value.</param>
    /// <param name="nested">Whether to assess a local element.</param>
    /// <param name="outcome">The expected assessment outcome.</param>
    [Theory]
    [InlineData("integer", "", "7", false, NativeSchemaOutcome.Valid)]
    [InlineData("unsignedByte", "", "255", true, NativeSchemaOutcome.Valid)]
    [InlineData("unsignedByte", "", "256", true, NativeSchemaOutcome.Invalid)]
    [InlineData("integer", "", "7.0", false, NativeSchemaOutcome.Invalid)]
    [InlineData("integer", "block='restriction'", "7", true, NativeSchemaOutcome.Invalid)]
    [InlineData("integer", "fixed='7.00'", "7", true, NativeSchemaOutcome.Valid)]
    [InlineData("integer", "fixed='7.5'", "7", false, NativeSchemaOutcome.Invalid)]
    public void IntegerOverrideOfDecimal(string requested, string attributes, string value, bool nested,
        NativeSchemaOutcome outcome)
    {
        const string schemaNamespace = "http://www.w3.org/2001/XMLSchema";
        const string instanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";
        var declaration = $"<xs:element name='value' type='xs:decimal' {attributes}/>";
        var schema = $"""
            <xs:schema xmlns:xs="{schemaNamespace}">
              {declaration}
              <xs:element name="r"><xs:complexType><xs:sequence>
                {declaration}
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var instance = $"<value xmlns:xs='{schemaNamespace}' xmlns:xsi='{instanceNamespace}' xsi:type='xs:{requested}'>{value}</value>";
        if (nested) instance = $"<r>{instance}</r>";

        var scalar = NativeSchemaSession.Create(schema, Options());
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(schema, Options());
        using var dataSession = data.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var scalarResult = scalarSession.Assess(instance, Context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(instance, Context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var scalarValue = nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
            var dataValue = dataDocument.ReadElement(nested ? [0] : []);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal(value, Text(scalarValue));
            Assert.Equal(value, Text(dataValue));
        }
    }
}
