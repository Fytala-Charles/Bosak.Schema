// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Verifies scalar element constraints against provided original values.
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
//                      | Charles Korthout | 0.2   | 07-12-2026     | Verify string root defaults and round-trip export through both facades.                  |
//                      | Charles Korthout | 0.3   | 07-12-2026     | Verify defaulted and supplied referenced children retain order on export.                |
//                      | Charles Korthout | 0.4   | 07-12-2026     | Verify floating value compatibility with selected bounds and lexical patterns.           |
//                      | Charles Korthout | 0.5   | 07-12-2026     | Verify floating defaults retain typed values and their lexical form on export. |
//                      | Charles Korthout | 0.6   | 07-12-2026     | Qualify compatible floating fixed values and preserve supplied-value checks.             |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies element value constraints through both owned public facades.</summary>
public sealed class NativeElementValueConstraintsConsumerTests
{
 /// <summary>Reads and exports default text on an empty string root through both facades.</summary>
 /// <param name="instance">The original instance.</param>
 /// <param name="value">The expected string value.</param>
 /// <param name="expectedExport">The expected detached export.</param>
 [Theory]
 [InlineData("<root/>", "0", "<root>0</root>")]
 [InlineData("<root><!--keep--><?keep yes?></root>", "0", "<root><!--keep--><?keep yes?>0</root>")]
 [InlineData("<root><![CDATA[]]></root>", "0", "<root><![CDATA[]]>0</root>")]
 [InlineData("<root>other</root>", "other", "<root>other</root>")]
 [InlineData("<root> </root>", " ", "<root> </root>")]
 public void StringRootDefault(string instance, string value, string expectedExport)
 {
  const string schema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root" type="xs:string" default="0"/>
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
  Assert.Equal(value, nativeDocument.ReadRootScalar().StringValue);
  Assert.Equal(value, dataDocument.ReadElement([]).StringValue);
  var nativeExport = nativeDocument.ExportXml();
  var dataExport = dataDocument.ExportXml();
  var expected = XElement.Parse(expectedExport, LoadOptions.PreserveWhitespace);
  Assert.True(XNode.DeepEquals(expected, XElement.Parse(nativeExport, LoadOptions.PreserveWhitespace)));
  Assert.True(XNode.DeepEquals(expected, XElement.Parse(dataExport, LoadOptions.PreserveWhitespace)));
  var reopenedNative = nativeSession.Assess(nativeExport, context);
  var reopenedData = dataSession.Assess(dataExport, context);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
  using var reopenedNativeDocument = reopenedNative.Value!;
  using var reopenedDataDocument = reopenedData.Value!;
  Assert.Equal(value, reopenedNativeDocument.ReadRootScalar().StringValue);
  Assert.Equal(value, reopenedDataDocument.ReadElement([]).StringValue);
 }

 /// <summary>Checks export and reassessment of supplied and defaulted references in sequence order.</summary>
 [Fact]
 public void ReferencedStringChildDefault()
 {
  const string schema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root">
          <xs:complexType><xs:sequence>
            <xs:element ref="fooTest" maxOccurs="2"/>
          </xs:sequence></xs:complexType>
        </xs:element>
        <xs:element name="fooTest" default="Hello">
          <xs:simpleType><xs:restriction base="xs:string"/></xs:simpleType>
        </xs:element>
      </xs:schema>
      """;
  const string instance = "<root><fooTest><!--keep--></fooTest><?keep yes?><fooTest>provided</fooTest></root>";
  const string expected = "<root><fooTest><!--keep-->Hello</fooTest><?keep yes?><fooTest>provided</fooTest></root>";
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
  Assert.Equal(2, nativeDocument.ScalarCount);
  Assert.Equal("Hello", nativeDocument.ReadScalar(0).StringValue);
  Assert.Equal("provided", nativeDocument.ReadScalar(1).StringValue);
  Assert.Equal("Hello", dataDocument.ReadElement([0]).StringValue);
  Assert.Equal("provided", dataDocument.ReadElement([1]).StringValue);
  var nativeExport = nativeDocument.ExportXml();
  var dataExport = dataDocument.ExportXml();
  Assert.True(XNode.DeepEquals(XElement.Parse(expected), XElement.Parse(nativeExport)));
  Assert.True(XNode.DeepEquals(XElement.Parse(expected), XElement.Parse(dataExport)));
  var reopenedNative = nativeSession.Assess(nativeExport, context);
  var reopenedData = dataSession.Assess(dataExport, context);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
  using var reopenedNativeDocument = reopenedNative.Value!;
  using var reopenedDataDocument = reopenedData.Value!;
  Assert.Equal("Hello", reopenedNativeDocument.ReadScalar(0).StringValue);
  Assert.Equal("Hello", reopenedDataDocument.ReadElement([0]).StringValue);
 }

 /// <summary>Checks an empty floating value constraint against the selected restriction.</summary>
 /// <param name="constraint">The attribute name on the element declaration.</param>
 /// <param name="lexical">The original lexical form of the constraint.</param>
 /// <param name="restriction">The facet on the selected type.</param>
 /// <param name="content">The supplied instance content.</param>
 /// <param name="expected">The expected assessment outcome.</param>
 [Theory]
 [InlineData("fixed", "-1", "<xs:minInclusive value='0'/>", "", NativeSchemaOutcome.Invalid)]
 [InlineData("fixed", "0", "<xs:minInclusive value='0'/>", "", NativeSchemaOutcome.Valid)]
 [InlineData("fixed", "1.0e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", "<!--keep--><?keep yes?>", NativeSchemaOutcome.Valid)]
 [InlineData("fixed", "1.0e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", "1.0E-2", NativeSchemaOutcome.Valid)]
 [InlineData("fixed", "0", "<xs:minInclusive value='0'/>", "1", NativeSchemaOutcome.Invalid)]
 [InlineData("fixed", "-1", "<xs:minInclusive value='0'/>", "0", NativeSchemaOutcome.Invalid)]
 [InlineData("default", "1.1e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", "", NativeSchemaOutcome.Invalid)]
 [InlineData("default", "1.0e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", "", NativeSchemaOutcome.Valid)]
 [InlineData("default", "1.0e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", "<!--keep--><?keep yes?>", NativeSchemaOutcome.Valid)]
 [InlineData("default", "1.0e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", " ", NativeSchemaOutcome.Invalid)]
 [InlineData("default", "1.1e-2", """<xs:pattern value="1[.]0[Ee]-2"/>""", "1.0e-2", NativeSchemaOutcome.Valid)]
 public void FloatingOverrideConstraint(string constraint, string lexical, string restriction,
     string content, NativeSchemaOutcome expected)
 {
  var schema = $$"""
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root">
          <xs:complexType><xs:sequence>
            <xs:element name="value" type="Base" {{constraint}}="{{lexical}}"/>
          </xs:sequence></xs:complexType>
        </xs:element>
        <xs:simpleType name="Base"><xs:restriction base="xs:float"/></xs:simpleType>
        <xs:simpleType name="Selected"><xs:restriction base="Base">{{restriction}}</xs:restriction></xs:simpleType>
      </xs:schema>
      """;
  var instance = $"""<root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"><value xsi:type="Selected">{content}</value></root>""";
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var native = NativeSchemaSession.Create(schema, Options);
  var data = NativeSchemaNodeDataSession.Create(schema, Options);
  Assert.Equal(NativeSchemaOutcome.Valid, native.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
  using var nativeSession = native.Value!;
  using var dataSession = data.Value!;
  var assessedNative = nativeSession.Assess(instance, context);
  var assessedData = dataSession.Assess(instance, context);
  using var nativeDocument = assessedNative.Value;
  using var dataDocument = assessedData.Value;
  Assert.Equal(expected, assessedNative.Outcome);
  Assert.Equal(expected, assessedData.Outcome);
  if (expected != NativeSchemaOutcome.Valid)
  {
   Assert.Null(nativeDocument);
   Assert.Null(dataDocument);
   return;
  }

  var expectedXml = XElement.Parse(instance);
  var expectedElement = expectedXml.Element("value")!;
  if (expectedElement.Value.Length == 0)
   expectedElement.Add(new XText(lexical));
  var expectedFloat = float.Parse(expectedElement.Value, CultureInfo.InvariantCulture);
  Assert.Equal(expectedFloat, nativeDocument!.ReadScalar(0).FloatValue);
  Assert.Equal(expectedFloat, dataDocument!.ReadElement([0]).FloatValue);
  var exportedNative = nativeDocument.ExportXml();
  var exportedData = dataDocument.ExportXml();
  Assert.True(XNode.DeepEquals(expectedXml, XElement.Parse(exportedNative)));
  Assert.True(XNode.DeepEquals(expectedXml, XElement.Parse(exportedData)));
  var reopenedNative = nativeSession.Assess(exportedNative, context);
  var reopenedData = dataSession.Assess(exportedData, context);
  using var reopenedNativeDocument = reopenedNative.Value;
  using var reopenedDataDocument = reopenedData.Value;
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
  Assert.Equal(expectedFloat, reopenedNativeDocument!.ReadScalar(0).FloatValue);
  Assert.Equal(expectedFloat, reopenedDataDocument!.ReadElement([0]).FloatValue);
 }

 private static NativeSchemaSessionOptions Options=>new(256,256,16384,65536,2,256,1,256,1024);
 /// <summary>Gets original authored nil/empty cases on both facades and three context zones.</summary><returns>Payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","ElementValueConstraints","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
 private static void Value(NativeScalarValue value,JsonElement row)
 {
  Assert.Equal(row.GetProperty("kind").GetString(),value.Kind.ToString());
  if(value.Kind==NativeScalarKind.Empty){Assert.Throws<InvalidOperationException>(()=>value.StringValue);Assert.Throws<InvalidOperationException>(()=>value.DecimalValue);Assert.Throws<InvalidOperationException>(()=>value.BooleanValue);Assert.Throws<InvalidOperationException>(()=>value.IntegerValue);Assert.Throws<InvalidOperationException>(()=>value.DateValue);}
  else if(value.Kind==NativeScalarKind.String)Assert.Equal(row.GetProperty("value").GetString(),value.StringValue);
  else if(value.Kind==NativeScalarKind.Integer)Assert.Equal(row.GetProperty("value").GetString(),value.IntegerValue.ToString(CultureInfo.InvariantCulture));
  else if(value.Kind==NativeScalarKind.Boolean)Assert.Equal(row.GetProperty("value").GetString()=="true",value.BooleanValue);
  else if(value.Kind==NativeScalarKind.Date){var e=row.GetProperty("date");Assert.Equal(e.GetProperty("year").GetInt64(),value.DateValue.Year);Assert.Equal(e.GetProperty("month").GetInt32(),value.DateValue.Month);Assert.Equal(e.GetProperty("day").GetInt32(),value.DateValue.Day);Assert.Equal(e.GetProperty("timezone").GetInt32(),value.DateValue.TimezoneOffsetMinutes);}
  else Assert.Equal(row.GetProperty("value").GetString(),value.DecimalValue.ToInvariantString(1024));
 }
 /// <summary>Checks actual compile/assessment outcomes, flags, values and original XML.</summary><param name="id">Case.</param><param name="json">Payload.</param><param name="data">Facade.</param><param name="zone">Context timezone.</param>
 [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data,int zone)
 {
  using var d=JsonDocument.Parse(json);var r=d.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();var values=r.GetProperty("values").EnumerateArray().ToArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);var catalog=r.TryGetProperty("documents",out var inventory)?inventory.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!,StringComparer.Ordinal):null;
  if(data){var c=catalog is null?NativeSchemaNodeDataSession.Create(schema,Options):NativeSchemaNodeDataSession.Create(r.GetProperty("rootUri").GetString()!,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;Assert.Equal(r.GetProperty("isRootNilled").GetBoolean(),document.IsNilled([]));foreach(var v in values){var path=v.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray();Assert.Equal(v.GetProperty("nilled").GetBoolean(),document.IsNilled(path));Value(document.ReadElement(path),v);}Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=catalog is null?NativeSchemaSession.Create(schema,Options):NativeSchemaSession.Create(r.GetProperty("rootUri").GetString()!,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;Assert.Equal(r.GetProperty("hasRootScalar").GetBoolean(),document.HasRootScalar);Assert.Equal(r.GetProperty("isRootNilled").GetBoolean(),document.IsRootNilled);Assert.Equal(r.GetProperty("scalarCount").GetInt32(),document.ScalarCount);for(int i=0;i<values.Length;i++)Value(values[i].GetProperty("path").GetArrayLength()==0?document.ReadRootScalar():document.ReadScalar(i),values[i]);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }
}
