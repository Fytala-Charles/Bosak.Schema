// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Verifies provided attribute value constraints through both owned facades.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 25-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 07-12-2026     | Verify typed reads and detached export for omitted optional fixed attributes.            |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies effective constraints on original typed attribute data.</summary>
public sealed class NativeAttributeValueConstraintsConsumerTests
{
 private static NativeSchemaSessionOptions Options=>new(256,256,16384,65536,2,256,1,256,1024);
 /// <summary>Reads and exports omitted fixed attributes through both facades.</summary>
 /// <param name="instance">A root with all or some fixed uses omitted.</param>
 /// <param name="integerLexical">Expected detached spelling of the integer.</param>
 [Theory]
 [InlineData("<root><!--keep--></root>", "123")]
 [InlineData("<root attr1='+0123'/>", "+0123")]
 public void OmittedOptionalFixedAttributes(string instance, string integerLexical)
 {
  const string schema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root"><xs:complexType>
          <xs:attribute name="attr1" type="xs:int" fixed="123"/>
          <xs:attribute name="attr2" type="xs:string" fixed="abc"/>
          <xs:attribute name="attr3" type="xs:boolean" fixed="true"/>
        </xs:complexType></xs:element>
      </xs:schema>
      """;
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var native = NativeSchemaSession.Create(schema, Options);
  var data = NativeSchemaNodeDataSession.Create(schema, Options);
  Assert.Equal(NativeSchemaOutcome.Valid, native.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
  using var nativeSession = native.Value!;
  using var dataSession = data.Value!;
  var assessedNative = nativeSession.Assess(instance, context);
  var assessedData = dataSession.Assess(instance, context);
  Assert.Equal(NativeSchemaOutcome.Valid, assessedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, assessedData.Outcome);
  using var nativeDocument = assessedNative.Value!;
  using var dataDocument = assessedData.Value!;
  Assert.Equal(3, nativeDocument.AttributeCount);
  Assert.Equal(123, (int)nativeDocument.ReadAttribute(0).Value.IntegerValue);
  Assert.Equal("abc", nativeDocument.ReadAttribute(1).Value.StringValue);
  Assert.True(nativeDocument.ReadAttribute(2).Value.BooleanValue);
  Assert.Equal(123, (int)dataDocument.ReadAttribute([], "", "attr1").IntegerValue);
  Assert.Equal("abc", dataDocument.ReadAttribute([], "", "attr2").StringValue);
  Assert.True(dataDocument.ReadAttribute([], "", "attr3").BooleanValue);
  var expected = XElement.Parse(instance);
  expected.SetAttributeValue("attr1", integerLexical);
  expected.SetAttributeValue("attr2", "abc");
  expected.SetAttributeValue("attr3", "true");
  var nativeExport = nativeDocument.ExportXml();
  var dataExport = dataDocument.ExportXml();
  Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport)));
  Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport)));
  var reopenedNative = nativeSession.Assess(nativeExport, context);
  var reopenedData = dataSession.Assess(dataExport, context);
  using var reopenedNativeDocument = reopenedNative.Value;
  using var reopenedDataDocument = reopenedData.Value;
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
  Assert.Equal(3, reopenedNativeDocument!.AttributeCount);
  Assert.True(reopenedDataDocument!.ReadAttribute([], "", "attr3").BooleanValue);
  var mismatch = nativeSession.Assess("<root attr1='124' attr2='abc' attr3='true'/>", context);
  Assert.Equal(NativeSchemaOutcome.Invalid, mismatch.Outcome);
 }

 /// <summary>Gets authored inputs on both facades and three context timezones.</summary><returns>Original case payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","AttributeValueConstraints","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
 private static void Value(NativeScalarValue value,JsonElement row)
 {
  Assert.Equal(row.GetProperty("expectedKind").GetString(),value.Kind.ToString());var expected=row.GetProperty("expectedValue").GetString();
  switch(value.Kind){case NativeScalarKind.Decimal:Assert.Equal(expected,value.DecimalValue.ToInvariantString(1024));break;case NativeScalarKind.String:Assert.Equal(expected,value.StringValue);break;case NativeScalarKind.Boolean:Assert.Equal(expected=="true",value.BooleanValue);break;case NativeScalarKind.Integer:Assert.Equal(expected,value.IntegerValue.ToString(CultureInfo.InvariantCulture));break;case NativeScalarKind.Date:var e=row.GetProperty("date");Assert.Equal(e.GetProperty("year").GetInt64(),value.DateValue.Year);Assert.Equal(e.GetProperty("month").GetInt32(),value.DateValue.Month);Assert.Equal(e.GetProperty("day").GetInt32(),value.DateValue.Day);Assert.Equal(e.GetProperty("timezone").GetInt32(),value.DateValue.TimezoneOffsetMinutes);break;default:Assert.Fail("Unexpected scalar kind.");break;}
 }
 /// <summary>Executes real compile/assessment/refusal and original typed attribute reads.</summary><param name="id">Case.</param><param name="json">Payload.</param><param name="data">Facade.</param><param name="zone">Context timezone.</param>
 [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data,int zone)
 {
  using var d=JsonDocument.Parse(json);var r=d.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();var present=r.GetProperty("expectAttribute").GetBoolean();var path=r.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);var catalog=r.TryGetProperty("documents",out var inventory)?inventory.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!,StringComparer.Ordinal):null;
  if(data){var c=catalog is null?NativeSchemaNodeDataSession.Create(schema,Options):NativeSchemaNodeDataSession.Create(r.GetProperty("rootUri").GetString()!,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;if(present)Value(document.ReadAttribute(path,r.GetProperty("namespace").GetString()!,r.GetProperty("name").GetString()!),r);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=catalog is null?NativeSchemaSession.Create(schema,Options):NativeSchemaSession.Create(r.GetProperty("rootUri").GetString()!,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;Assert.Equal(present?1:0,document.AttributeCount+document.DescendantAttributeCount);if(present)Value(path.IsEmpty?document.ReadAttribute(0).Value:document.ReadDescendantAttribute(0).Value,r);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }
}
