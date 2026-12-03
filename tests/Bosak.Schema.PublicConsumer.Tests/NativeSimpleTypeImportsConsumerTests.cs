// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Verifies closed imports of actual foreign named simple-type components.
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
//                      | Charles Korthout | 0.3   | 03-12-2026     | Verify the unchanged location-free import and lexical namespace                           |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies foreign named simple-type imports through both owned facades.</summary>
public sealed class NativeSimpleTypeImportsConsumerTests
{
 private static NativeSchemaSessionOptions Options=>new(256,256,16384,65536,2,256,1,256,1024);
 /// <summary>Gets reference cases across facades and context timezones.</summary><returns>Authored payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","SimpleTypeImports","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
 private static void Value(NativeScalarValue value,JsonElement row)
 {
  Assert.Equal(row.GetProperty("kind").GetString(),value.Kind.ToString());var expected=row.GetProperty("value").GetString();
  switch(value.Kind){case NativeScalarKind.Decimal:Assert.Equal(expected,value.DecimalValue.ToInvariantString(1024));break;case NativeScalarKind.String:Assert.Equal(expected,value.StringValue);break;case NativeScalarKind.Boolean:Assert.Equal(expected=="true",value.BooleanValue);break;case NativeScalarKind.Integer:Assert.Equal(expected,value.IntegerValue.ToString(CultureInfo.InvariantCulture));break;case NativeScalarKind.Date:Assert.Equal(2000,value.DateValue.Year);Assert.Equal(1,value.DateValue.Month);Assert.Equal(2,value.DateValue.Day);Assert.Equal(0,value.DateValue.TimezoneOffsetMinutes);break;default:Assert.Fail("Unexpected scalar kind.");break;}
 }
 /// <summary>Checks compilation, assessment and original scalar values.</summary><param name="id">Case.</param><param name="json">Payload.</param><param name="data">Facade.</param><param name="zone">Context timezone.</param>
 [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data,int zone)
 {
  using var d=JsonDocument.Parse(json);var r=d.RootElement;r=NativeMarkupLegacyVerification.Reconcile(r,nameof(NativeSimpleTypeImportsConsumerTests));var rootUri=r.GetProperty("rootUri").GetString()!;var catalog=r.GetProperty("documents").EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!,StringComparer.Ordinal);var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();var values=r.GetProperty("values").EnumerateArray().ToArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);
  if(data){var c=NativeSchemaNodeDataSession.Create(rootUri,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;foreach(var v in values)Value(document.ReadElement(v.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray()),v);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=NativeSchemaSession.Create(rootUri,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;var root=r.GetProperty("hasRootScalar").GetBoolean();Assert.Equal(root,document.HasRootScalar);Assert.Equal(root?0:values.Length,document.ScalarCount);for(int i=0;i<values.Length;i++)Value(root?document.ReadRootScalar():document.ReadScalar(i),values[i]);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }

 /// <summary>Validates the original schE4 input and checks literal namespace matching.</summary>
 /// <param name="data">Whether to use the node-data facade.</param>
 /// <param name="valid">Whether to use the original instance or a different namespace.</param>
 [Theory]
 [InlineData(false, true)]
 [InlineData(false, false)]
 [InlineData(true, true)]
 [InlineData(true, false)]
 public void LocationFreeImport(bool data, bool valid)
 {
  const string uri = "https://catalog.test/schE4.xsd";
  var path = Path.Combine(AppContext.BaseDirectory, "TestData", "LocationFreeImports");
  var catalog = new Dictionary<string, string> { [uri] = File.ReadAllText(Path.Combine(path, "schE4.xsd")) };
  var xml = File.ReadAllText(Path.Combine(path, "schE4.xml"));
  if (!valid) xml = xml.Replace("xmlns:a=\"ns-a\"", "xmlns:a=\"ns-b\"", StringComparison.Ordinal);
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
   if (valid) Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document!.ExportXml())));
   else Assert.Null(document);
  }
  else
  {
   var compiled = NativeSchemaSession.Create(uri, catalog, Options);
   Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
   using var session = compiled.Value!;
   var result = session.Assess(xml, context);
   Assert.Equal(expected, result.Outcome);
   using var document = result.Value;
   if (valid) Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(document!.ExportXml())));
   else Assert.Null(document);
  }
 }
}
