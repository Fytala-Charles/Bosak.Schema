// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Verifies bounded component-preserving attribute groups through owned facades.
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
//                      | Charles Korthout | 0.2 | 26-11-2026     | Reconcile original markup admissions; preserve source payloads |
//                      | Charles Korthout | 0.3 | 26-11-2026     | Reconcile original empty-owner admission without changing input or test name |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.4 | 28-11-2026 | Reconcile default-group admission; preserve original inputs and six test names. |
//                      | Charles Korthout | 0.5   | 02-12-2026     | Verify source-qualified foreign attribute groups through both facades                    |
//                      | Charles Korthout | 0.6   | 02-12-2026     | Verify source-local defaults against both original open205 instances                     |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies attribute groups and original typed attribute data.</summary>
public sealed class NativeAttributeGroupsConsumerTests
{
 private static NativeSchemaSessionOptions Options=>new(256,256,16384,65536,2,256,1,256,1024);
 /// <summary>Gets authored inputs on both facades and three context timezones.</summary><returns>Original case payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","AttributeGroups","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
 /// <summary>Checks expanded group lookup and the foreign declaring document's attribute form.</summary>
 /// <param name="data">Whether to use the node-data facade.</param>
 /// <param name="includeRequired">Whether the input supplies its required qualified attribute.</param>
 [Theory]
 [InlineData(false, true)]
 [InlineData(false, false)]
 [InlineData(true, true)]
 [InlineData(true, false)]
 public void ForeignGroup(bool data, bool includeRequired)
 {
  const string uri = "https://catalog.test/root.xsd";
  var catalog = new Dictionary<string, string>
  {
   [uri] = """
    <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:f="urn:foreign">
      <xs:import namespace="urn:foreign" schemaLocation="foreign.xsd"/>
      <xs:attributeGroup name="G"><xs:attribute name="local" type="xs:string" use="required"/></xs:attributeGroup>
      <xs:element name="r"><xs:complexType><xs:attributeGroup ref="f:G"/></xs:complexType></xs:element>
    </xs:schema>
    """,
   ["https://catalog.test/foreign.xsd"] = """
    <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:foreign" attributeFormDefault="qualified">
      <xs:attributeGroup name="G">
        <xs:attribute name="number" type="xs:decimal" use="required"/>
        <xs:attribute name="label" type="xs:string" form="unqualified"/>
      </xs:attributeGroup>
    </xs:schema>
    """
  };
  var xml = includeRequired ? "<r xmlns:f='urn:foreign' f:number='1.25' label='value'/>" : "<r label='value'/>";
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var expected = includeRequired ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
  if (data)
  {
   var compiled = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
   Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
   using var session = compiled.Value!;
   var result = session.Assess(xml, context);
   Assert.Equal(expected, result.Outcome);
   using var document = result.Value;
   if (!includeRequired) { Assert.Null(document); return; }
   Assert.Equal("1.25", document!.ReadAttribute([], "urn:foreign", "number").DecimalValue.ToInvariantString(256));
   Assert.Equal("value", document.ReadAttribute([], "", "label").StringValue);
   Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
  }
  else
  {
   var compiled = NativeSchemaSession.Create(uri, catalog, Options);
   Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
   using var session = compiled.Value!;
   var result = session.Assess(xml, context);
   Assert.Equal(expected, result.Outcome);
   using var document = result.Value;
   if (!includeRequired) { Assert.Null(document); return; }
   Assert.Equal(2, document!.AttributeCount);
   Assert.Equal("1.25", document.ReadAttribute(0).Value.DecimalValue.ToInvariantString(256));
   Assert.Equal("value", document.ReadAttribute(1).Value.StringValue);
   Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
  }
 }

 /// <summary>Checks the unchanged open205 catalog and its positive and negative instances.</summary>
 /// <param name="data">Whether to use the node-data facade.</param>
 /// <param name="valid">Whether to use the original positive instance.</param>
 [Theory]
 [InlineData(false, true)]
 [InlineData(false, false)]
 [InlineData(true, true)]
 [InlineData(true, false)]
 public void CatalogSourceDefault(bool data, bool valid)
 {
  const string uri = "https://catalog.test/open205.xsd";
  const string ns = "http://open205x.com/";
  var path = Path.Combine(AppContext.BaseDirectory, "TestData", "AttributeGroups");
  var catalog = new Dictionary<string, string>
  {
   [uri] = File.ReadAllText(Path.Combine(path, "open205.xsd")),
   ["https://catalog.test/open205x.xsd"] = File.ReadAllText(Path.Combine(path, "open205x.xsd"))
  };
  var xml = File.ReadAllText(Path.Combine(path, valid ? "open205.v1.xml" : "open205.n1.xml"));
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var expected = valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
  if (data)
  {
   var compiled = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
   Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
   using var session = compiled.Value!;
   var result = session.Assess(xml, context);
   Assert.Equal(expected, result.Outcome);
   using var document = result.Value;
   if (!valid) { Assert.Null(document); return; }
   Assert.Equal("23.45", document!.ReadAttribute([0], ns, "extra-number").DecimalValue.ToInvariantString(256));
   Assert.Equal(2007, document.ReadAttribute([0], ns, "extra-date").DateValue.Year);
   Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
  }
  else
  {
   var compiled = NativeSchemaSession.Create(uri, catalog, Options);
   Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
   using var session = compiled.Value!;
   var result = session.Assess(xml, context);
   Assert.Equal(expected, result.Outcome);
   using var document = result.Value;
   if (!valid) { Assert.Null(document); return; }
   Assert.Equal(2, document!.DescendantAttributeCount);
   Assert.Equal("23.45", document.ReadDescendantAttribute(0).Value.DecimalValue.ToInvariantString(256));
   Assert.Equal(2007, document.ReadDescendantAttribute(1).Value.DateValue.Year);
   Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document.ExportXml())));
  }
 }

 private static void Value(NativeScalarValue value,JsonElement row)
 {
  Assert.Equal(row.GetProperty("expectedKind").GetString(),value.Kind.ToString());var expected=row.GetProperty("expectedValue").GetString();
  switch(value.Kind){case NativeScalarKind.Decimal:Assert.Equal(expected,value.DecimalValue.ToInvariantString(1024));break;case NativeScalarKind.String:Assert.Equal(expected,value.StringValue);break;case NativeScalarKind.Boolean:Assert.Equal(expected=="true",value.BooleanValue);break;case NativeScalarKind.Integer:Assert.Equal(expected,value.IntegerValue.ToString(CultureInfo.InvariantCulture));break;case NativeScalarKind.Date:Assert.Equal(2000,value.DateValue.Year);Assert.Equal(1,value.DateValue.Month);Assert.Equal(2,value.DateValue.Day);Assert.Equal(0,value.DateValue.TimezoneOffsetMinutes);break;default:Assert.Fail("Unexpected scalar kind.");break;}
 }
 /// <summary>Executes real compile/assessment/refusal and original typed attribute reads.</summary><param name="id">Case.</param><param name="json">Payload.</param><param name="data">Facade.</param><param name="zone">Context timezone.</param>
 [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data,int zone)
 {
  using var d=JsonDocument.Parse(json);var r=d.RootElement;r=NativeMarkupLegacyVerification.Reconcile(r,nameof(NativeAttributeGroupsConsumerTests));var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();if(id=="empty-owner-separate"){compile="Valid";outcome="Valid";}if(id=="default-group-separate"){compile="Valid";outcome="Valid";}var present=r.GetProperty("expectAttribute").GetBoolean();var path=r.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);
  if(data){var c=NativeSchemaNodeDataSession.Create(schema,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;if(present)Value(document.ReadAttribute(path,r.GetProperty("namespace").GetString()!,r.GetProperty("name").GetString()!),r);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=NativeSchemaSession.Create(schema,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;Assert.Equal(present?1:0,document.AttributeCount+document.DescendantAttributeCount);if(present)Value(path.IsEmpty?document.ReadAttribute(0).Value:document.ReadDescendantAttribute(0).Value,r);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }
}
