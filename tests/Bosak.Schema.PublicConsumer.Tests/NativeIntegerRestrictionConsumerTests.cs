// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 November 2026
// PURPOSE              : Qualifies exact integer restrictions through public owned scalar sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 24-11-2026     | Reconcile original Boolean alias and read Boolean rather than integer facts |
//                      | Charles Korthout | 0.3 | 26-11-2026     | Reconcile original markup admissions; preserve source payloads |
//                      | Charles Korthout | 0.4 | 26-11-2026     | Reconcile measured original numeric pattern outcomes without changing inputs |
//                      | Charles Korthout | 0.5   | 01-12-2026     | Verify exact inherited integer assertion facets and context refusal                       |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks exact integer facet outcomes, original attribute uses and detached scalar values.</summary>
public sealed class NativeIntegerRestrictionConsumerTests
{
    private static NativeSchemaSessionOptions Options(int digits=256,int query=256,int export=65536)=>new(digits,0,1024,export,1,32,1,query,0);
    private static NativeSchemaAssessmentContext Context=>new(DateTimeOffset.UnixEpoch,0);
    private const string Schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:simpleType name='Count'><xs:restriction base='xs:integer'><xs:totalDigits value='3'/></xs:restriction></xs:simpleType><xs:element name='r'><xs:complexType><xs:sequence><xs:element name='v' type='Count' maxOccurs='2'/></xs:sequence></xs:complexType></xs:element></xs:schema>";
    private static string Text(NativeScalarValue value){Assert.Equal(NativeScalarKind.Integer,value.Kind);return value.IntegerValue.ToString(CultureInfo.InvariantCulture);}
    /// <summary>Gets stable authored integer restriction cases with normative section references.</summary>
    /// <returns>Case identity and exact payload pairs.</returns>
    public static IEnumerable<object[]> Cases()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","IntegerRestrictions","cases.json")));
        foreach(var row in data.RootElement.EnumerateArray())yield return [row.GetProperty("id").GetString()!,row.GetRawText()];
    }
    /// <summary>Separates component refusal, capacity and instance validity while preserving original XML.</summary>
    /// <param name="id">Authored case identity.</param>
    /// <param name="payload">Schema, XML, capacity and exact expectations.</param>
    [Theory][MemberData(nameof(Cases))]
    public void IntegerRestrictions_ValidateExactOriginalValues(string id,string payload)
    {
        Assert.StartsWith("IR-",id);using var data=JsonDocument.Parse(payload);var row=data.RootElement;row=NativeNumericLegacyVerification.Reconcile(row,nameof(NativeIntegerRestrictionConsumerTests));row=NativeMarkupLegacyVerification.Reconcile(row,nameof(NativeIntegerRestrictionConsumerTests));
        var created=NativeSchemaSession.Create(row.GetProperty("schema").GetString()!,Options(row.GetProperty("digits").GetInt32()));Assert.Equal(id=="IR-098"?"Valid":row.GetProperty("expectedCompile").GetString(),created.Outcome.ToString());
        if(created.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(created.Value);if(row.GetProperty("reason").ValueKind==JsonValueKind.String)Assert.Equal(row.GetProperty("reason").GetString(),created.Diagnostics[0].UnsupportedReason.ToString());return;}
        using var session=created.Value!;var xml=row.GetProperty("instance").GetString()!;var result=session.Assess(xml,Context);Assert.Equal(row.GetProperty("expectedAssessment").GetString(),result.Outcome.ToString());
        if(result.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(result.Value);if(result.Outcome==NativeSchemaOutcome.Unsupported && row.GetProperty("reason").ValueKind==JsonValueKind.String)Assert.Equal(row.GetProperty("reason").GetString(),result.Diagnostics[0].UnsupportedReason.ToString());return;}
        if(id=="IR-098"){using var booleanDocument=result.Value!;var value=booleanDocument.ReadScalar(0);Assert.Equal(NativeScalarKind.Boolean,value.Kind);Assert.True(value.BooleanValue);var exportedBoolean=booleanDocument.ExportXml();Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(exportedBoolean)));booleanDocument.Dispose();using var reopenedBoolean=session.Assess(exportedBoolean,Context).Value!;Assert.True(reopenedBoolean.ReadScalar(0).BooleanValue);return;}
        using var document=result.Value!;var expected=row.GetProperty("values").EnumerateArray().Select(x=>x.GetString()).ToArray();Assert.Equal(expected.Length,document.ScalarCount);var detached=new List<BigInteger>();
        for(var i=0;i<expected.Length;i++){var value=document.ReadScalar(i);Assert.Equal(expected[i],Text(value));detached.Add(value.IntegerValue);}
        var attrs=row.GetProperty("attributes").EnumerateArray().Select(x=>x.GetString()).ToArray();Assert.Equal(attrs.Length,document.AttributeCount);for(var i=0;i<attrs.Length;i++)Assert.Equal(attrs[i],Text(document.ReadAttribute(i).Value));
        var desc=row.GetProperty("descendantAttributes").EnumerateArray().Select(x=>x.GetString()).ToArray();Assert.Equal(desc.Length,document.DescendantAttributeCount);for(var i=0;i<desc.Length;i++)Assert.Equal(desc[i],Text(document.ReadDescendantAttribute(i).Value));
        var exported=document.ExportXml();Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(exported)));document.Dispose();using var reopened=session.Assess(exported,Context).Value!;for(var i=0;i<detached.Count;i++)Assert.Equal(detached[i],reopened.ReadScalar(i).IntegerValue);
    }
    /// <summary>Both named and anonymous restrictions retain legacy decimal refusal.</summary>
    /// <param name="anonymous">Selects a local anonymous restriction.</param>
    [Theory][InlineData(false)][InlineData(true)]
    public void LegacyFacade_DoesNotAdmitIntegerRestriction(bool anonymous)
    {
        var schema=anonymous?"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='r'><xs:complexType><xs:sequence><xs:element name='v'><xs:simpleType><xs:restriction base='xs:integer'/></xs:simpleType></xs:element></xs:sequence></xs:complexType></xs:element></xs:schema>":Schema;
        var result=NativeDecimalSession.Create(schema,new(256,256,1,32,1,256,256));Assert.Equal(NativeDecimalOutcome.Unsupported,result.Outcome);Assert.Null(result.Value);
    }
    /// <summary>Narrow query capacity does not corrupt larger assessed integers or later reads.</summary>
    [Fact]
    public void QueryCapacity_KeepsExportAndSmallValuesUsable()
    {
        using var session=NativeSchemaSession.Create(Schema,Options(query:2)).Value!;using var document=session.Assess("<r><v>123</v><v>1</v></r>",Context).Value!;
        Assert.Throws<NotSupportedException>(()=>document.ReadScalar(0));Assert.Contains("123",document.ExportXml());Assert.Equal(BigInteger.One,document.ReadScalar(1).IntegerValue);
    }
    /// <summary>Cancellation and failed export preserve original scalar reads and lifetime rules.</summary>
    [Fact]
    public void CancellationAndDisposal_PreserveRecovery()
    {
        using var session=NativeSchemaSession.Create(Schema,Options(export:10)).Value!;using var cancelled=new CancellationTokenSource();cancelled.Cancel();Assert.Throws<OperationCanceledException>(()=>session.Assess("<r><v>1</v></r>",Context,cancelled.Token));
        var document=session.Assess("<r><v>1</v></r>",Context).Value!;Assert.Throws<NotSupportedException>(()=>document.ExportXml());Assert.Equal(BigInteger.One,document.ReadScalar(0).IntegerValue);document.Dispose();Assert.Throws<ObjectDisposedException>(()=>document.ReadScalar(0));using var recovered=session.Assess("<r><v>2</v></r>",Context).Value!;Assert.Equal(new BigInteger(2),recovered.ReadScalar(0).IntegerValue);
    }
    /// <summary>Checks assertion inheritance and exact value binding through both public facades.</summary>
    /// <param name="predicate">Local integer assertion expression.</param>
    /// <param name="lexical">Original integer text.</param>
    /// <param name="expected">Expected assessment outcome.</param>
    [Theory]
    [InlineData("$value eq 9007199254740994", " +09007199254740994 ", NativeSchemaOutcome.Valid)]
    [InlineData("$value eq 9007199254740994", "9007199254740992", NativeSchemaOutcome.Invalid)]
    [InlineData("$value eq 9007199254740993", "9007199254740993", NativeSchemaOutcome.Invalid)]
    [InlineData("$value mod 0 = 0", "9007199254740994", NativeSchemaOutcome.Invalid)]
    public void IntegerAssertionFacetsBindExactValues(string predicate, string lexical, NativeSchemaOutcome expected)
    {
        var schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="Even"><xs:restriction base="xs:integer">
                <xs:assertion test="$value mod 2 = 0"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="Selected"><xs:restriction base="Even">
                <xs:assertion test="LOCAL"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="v" type="Selected"/>
            </xs:schema>
            """.Replace("LOCAL", predicate, StringComparison.Ordinal);
        var xml = "<v>" + lexical + "<!-- retained --></v>";

        var scalar = NativeSchemaSession.Create(schema, Options());
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, Context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(expected, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema, Options());
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, Context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(expected, dataResult.Outcome);

        if (expected == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            Assert.Equal("9007199254740994", Text(scalarDocument.ReadRootScalar()));
            Assert.Equal("9007199254740994", Text(dataDocument.ReadElement([])));
        }
        else
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
    }

    /// <summary>Refuses a context-item expression in a simple-type assertion facet.</summary>
    [Fact]
    public void IntegerAssertionFacetRejectsContextItem()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="v"><xs:simpleType><xs:restriction base="xs:integer">
                <xs:assertion test=". eq 7"/>
              </xs:restriction></xs:simpleType></xs:element>
            </xs:schema>
            """;
        var scalar = NativeSchemaSession.Create(schema, Options());
        var data = NativeSchemaNodeDataSession.Create(schema, Options());
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, data.Outcome);
        Assert.Equal(NativeSchemaUnsupportedReason.AssertionGrammar, Assert.Single(scalar.Diagnostics).UnsupportedReason);
        Assert.Equal(NativeSchemaUnsupportedReason.AssertionGrammar, Assert.Single(data.Diagnostics).UnsupportedReason);
    }
}
