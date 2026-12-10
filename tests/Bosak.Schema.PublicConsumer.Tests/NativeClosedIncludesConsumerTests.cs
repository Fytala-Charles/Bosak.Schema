// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Verifies explicit closed-catalog schema inclusion through both owned facades.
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
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.3   | 08-12-2026     | Check explicit lax suffix isolation across an include.                                  |
//                      | Charles Korthout | 0.4   | 08-12-2026     | Replay original document-scoped suffix cases and controls.                              |
//                      | Charles Korthout | 0.5   | 08-12-2026     | Verify original override fixtures and competing default scopes.                         |
//                      | Charles Korthout | 0.6   | 08-12-2026     | Verify repeated integer typing, occurrence capacity and original override.              |
//                      | Charles Korthout | 0.7   | 08-12-2026     | Verify direct integer-facet override and preserved prefix scope.                        |
//                      | Charles Korthout | 0.8   | 08-12-2026     | Verify global date override and repeated reference outcomes.                            |
//                      | Charles Korthout | 0.9   | 08-12-2026     | Verify recursive section assessment and both occurrence budgets.                        |
//                      | Charles Korthout | 0.10  | 08-12-2026     | Verify finite complex and NOTATION choice branches and owner paths.                     |
//                      | Charles Korthout | 0.11  | 08-12-2026     | Verify unbounded NOTATION choice selection and assessment limits.                        |
//                      | Charles Korthout | 0.12  | 08-12-2026     | Replay original NOTATION override fixtures and branch controls.                         |
//                      | Charles Korthout | 0.13  | 08-12-2026     | Verify the original lax interleave base and its namespace boundaries.                    |
//                      | Charles Korthout | 0.14  | 08-12-2026     | Verify source default narrowing on an empty open-content restriction.                  |
//                      | Charles Korthout | 0.15  | 08-12-2026     | Replay the original redefine and the derived wildcard boundaries.                      |
//                      | Charles Korthout | 0.16  | 08-12-2026     | Verify original attribute-group redefine and its effective uses.                        |
//                      | Charles Korthout | 0.17  | 08-12-2026     | Verify the original integer enumeration redefine and its facets.                        |
//                      | Charles Korthout | 0.18  | 08-12-2026     | Verify chained enumeration redefine at both roots and facet levels.                     |
//                      | Charles Korthout | 0.19  | 09-12-2026     | Verify bounded strict catalog choice and original child paths.                            |
//                      | Charles Korthout | 0.20  | 09-12-2026     | Verify string minLength redefine through both strict wildcard declarations.               |
//                      | Charles Korthout | 0.21  | 09-12-2026     | Verify chameleon anyType projection and sequence narrowing.                               |
//                      | Charles Korthout | 0.22  | 09-12-2026     | Verify chameleon recursion, qualified attributes and original owner paths.                |
//                      | Charles Korthout | 0.23  | 09-12-2026     | Verify chameleon child-path assertions and the independent node ceiling.                  |
//                      | Charles Korthout | 0.24  | 09-12-2026     | Verify strict wildcard restriction with a bounded foreign global import.                 |
//                      | Charles Korthout | 0.25  | 09-12-2026     | Verify a leading element and no-namespace global in a wildcard restriction.               |
//                      | Charles Korthout | 0.26  | 09-12-2026     | Verify nested leaf choices and namespace identity across reciprocal imports.              |
//                      | Charles Korthout | 0.27  | 10-12-2026     | Verify string key and reference unions over the bounded lax recursive structure.          |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies closed schema includes through both owned facades.</summary>
public sealed class NativeClosedIncludesConsumerTests
{
 private static NativeSchemaSessionOptions Options=>new(256,256,16384,65536,2,256,1,256,1024);
 /// <summary>Gets reference cases across facades and context timezones.</summary><returns>Authored payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","ClosedIncludes","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
 private static void Value(NativeScalarValue value,JsonElement row)
 {
  Assert.Equal(row.GetProperty("kind").GetString(),value.Kind.ToString());var expected=row.GetProperty("value").GetString();
  switch(value.Kind){case NativeScalarKind.Decimal:Assert.Equal(expected,value.DecimalValue.ToInvariantString(1024));break;case NativeScalarKind.String:Assert.Equal(expected,value.StringValue);break;case NativeScalarKind.Boolean:Assert.Equal(expected=="true",value.BooleanValue);break;case NativeScalarKind.Integer:Assert.Equal(expected,value.IntegerValue.ToString(CultureInfo.InvariantCulture));break;case NativeScalarKind.Date:Assert.Equal(2000,value.DateValue.Year);Assert.Equal(1,value.DateValue.Month);Assert.Equal(2,value.DateValue.Day);Assert.Equal(0,value.DateValue.TimezoneOffsetMinutes);break;default:Assert.Fail("Unexpected scalar kind.");break;}
 }
 /// <summary>Checks compilation, assessment and original scalar values.</summary><param name="id">Case.</param><param name="json">Payload.</param><param name="data">Facade.</param><param name="zone">Context timezone.</param>
 [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data,int zone)
 {
  using var d=JsonDocument.Parse(json);var r=d.RootElement;r=NativeMarkupLegacyVerification.Reconcile(r,nameof(NativeClosedIncludesConsumerTests));var rootUri=r.GetProperty("rootUri").GetString()!;var catalog=r.GetProperty("documents").EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!,StringComparer.Ordinal);var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();var values=r.GetProperty("values").EnumerateArray().ToArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);
  if(data){var c=NativeSchemaNodeDataSession.Create(rootUri,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;foreach(var v in values)Value(document.ReadElement(v.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray()),v);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=NativeSchemaSession.Create(rootUri,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;var root=r.GetProperty("hasRootScalar").GetBoolean();Assert.Equal(root,document.HasRootScalar);Assert.Equal(root?0:values.Length,document.ScalarCount);for(int i=0;i<values.Length;i++)Value(root?document.ReadRootScalar():document.ReadScalar(i),values[i]);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }
 /// <summary>Catalog texts are owned after creation and the legacy overload has no resolver.</summary><param name="data">Facade.</param>
 [Theory][InlineData(false)][InlineData(true)]public void CatalogOwnership(bool data)
 {
  var root="https://catalog.test/root.xsd";var schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:include schemaLocation='types.xsd'/><xs:element name='r' type='D'/></xs:schema>";var catalog=new Dictionary<string,string>{{root,schema},{"https://catalog.test/types.xsd","<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:simpleType name='D'><xs:restriction base='xs:decimal'/></xs:simpleType></xs:schema>"}};var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,0);
  if(data){Assert.Equal(NativeSchemaOutcome.Unsupported,NativeSchemaNodeDataSession.Create(schema,Options).Outcome);using var session=NativeSchemaNodeDataSession.Create(root,catalog,Options).Value!;catalog.Clear();using var document=session.Assess("<r>1.23</r>",context).Value!;Assert.Equal("1.23",document.ReadElement([]).DecimalValue.ToInvariantString(256));}
  else{Assert.Equal(NativeSchemaOutcome.Unsupported,NativeSchemaSession.Create(schema,Options).Outcome);using var session=NativeSchemaSession.Create(root,catalog,Options).Value!;catalog.Clear();using var document=session.Assess("<r>1.23</r>",context).Value!;Assert.Equal("1.23",document.ReadRootScalar().DecimalValue.ToInvariantString(256));}
 }
 /// <summary>Pre-cancelled assembly publishes no session.</summary><param name="data">Facade.</param>
 [Theory][InlineData(false)][InlineData(true)]public void Cancellation(bool data){using var cancel=new CancellationTokenSource();cancel.Cancel();var catalog=new Dictionary<string,string>();if(data)Assert.ThrowsAny<OperationCanceledException>(()=>NativeSchemaNodeDataSession.Create("https://catalog.test/root.xsd",catalog,Options,cancel.Token));else Assert.ThrowsAny<OperationCanceledException>(()=>NativeSchemaSession.Create("https://catalog.test/root.xsd",catalog,Options,cancel.Token));}
 /// <summary>Required catalog API arguments retain explicit null refusal.</summary><param name="data">Facade.</param>
 [Theory][InlineData(false)][InlineData(true)]public void NullArguments(bool data){if(data){Assert.Throws<ArgumentNullException>(()=>NativeSchemaNodeDataSession.Create(null!,new Dictionary<string,string>(),Options));Assert.Throws<ArgumentNullException>(()=>NativeSchemaNodeDataSession.Create("https://catalog.test/root.xsd",null!,Options));}else{Assert.Throws<ArgumentNullException>(()=>NativeSchemaSession.Create(null!,new Dictionary<string,string>(),Options));Assert.Throws<ArgumentNullException>(()=>NativeSchemaSession.Create("https://catalog.test/root.xsd",null!,Options));}}


 /// <summary>Checks that a named suffix accepts only matching children under its owner.</summary>
 /// <param name="instance">Document with a matching or excluded child.</param>
 /// <param name="expected">Expected assessment outcome.</param>
 [Theory]
 [InlineData("<doc><a><extra xmlns='urn:open'>text</extra></a><b/></doc>", "Valid")]
 [InlineData("<doc><a/><b/></doc>", "Valid")]
 [InlineData("<doc><a/><b><extra xmlns='urn:open'/></b></doc>", "Invalid")]
 [InlineData("<doc><a><extra/></a><b/></doc>", "Invalid")]
 public void ExplicitNamedLaxSuffix(string instance, string expected)
 {
     const string rootUri = "https://example.test/main.xsd";
     var catalog = new Dictionary<string, string>(StringComparer.Ordinal)
     {
         [rootUri] = """
             <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
               <xs:include schemaLocation="included.xsd"/>
               <xs:element name="doc">
                 <xs:complexType mixed="true">
                   <xs:sequence>
                     <xs:element name="a" type="alpha"/>
                     <xs:element name="b" type="beta"/>
                   </xs:sequence>
                 </xs:complexType>
               </xs:element>
               <xs:complexType name="alpha">
                 <xs:openContent mode="suffix">
                   <xs:any namespace="urn:open" processContents="lax"/>
                 </xs:openContent>
                 <xs:sequence/>
               </xs:complexType>
             </xs:schema>
             """,
         ["https://example.test/included.xsd"] = """
             <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
               <xs:complexType name="beta"><xs:sequence/></xs:complexType>
             </xs:schema>
             """
     };
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var compiled = NativeSchemaSession.Create(rootUri, catalog, Options);
     Assert.True(compiled.Outcome.ToString() == "Valid", JsonSerializer.Serialize(compiled.Diagnostics));
     using var session = compiled.Value!;
     var result = session.Assess(instance, context);
     using var document = result.Value;
     Assert.True(result.Outcome.ToString() == expected, JsonSerializer.Serialize(result.Diagnostics));

     var compiledData = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
     Assert.True(compiledData.Outcome.ToString() == "Valid", JsonSerializer.Serialize(compiledData.Diagnostics));
     using var dataSession = compiledData.Value!;
     var dataResult = dataSession.Assess(instance, context);
     using var dataDocument = dataResult.Value;
     Assert.True(dataResult.Outcome.ToString() == expected, JsonSerializer.Serialize(dataResult.Diagnostics));
     if (dataDocument is not null)
         Assert.True(XNode.DeepEquals(XElement.Parse(instance), XElement.Parse(dataDocument.ExportXml())));
 }

 /// <summary>Provides the pinned upstream pair and document ownership controls.</summary>
 /// <returns>Schema catalog, original instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> DocumentScopedSuffixCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "DocumentScopedOpenContent", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     foreach (var request in payload.RootElement.EnumerateArray())
     {
         foreach (var instance in request.GetProperty("cases").EnumerateArray())
         {
             var id = instance.GetProperty("id").GetString()!;
             var expected = id is "Open/open040/open040.v1.xml" or "root-default-no-extra" or
                 "include-no-default-no-extra" or "inline-no-default-no-extra" or "inline-root-default-both" or
                 "included-default-beta-only" or "both-sources-default-both" or "alpha-explicit-suffix-alpha-only"
                 ? "Valid" : "Invalid";
             yield return [id, request.GetRawText(), instance.GetProperty("instance").GetString()!, expected];
         }

         if (request.GetProperty("original").GetBoolean())
         {
             yield return ["root-suffix-after-sequence", request.GetRawText(),
                 "<doc><a/><b/><extra xmlns='http://open.com/'/></doc>", "Valid"];
             yield return ["root-suffix-before-sequence-end", request.GetRawText(),
                 "<doc><a/><extra xmlns='http://open.com/'/><b/></doc>", "Invalid"];
         }
     }
 }

 /// <summary>Verifies source ownership and suffix order through both public facades.</summary>
 /// <param name="id">Case identifier.</param>
 /// <param name="request">Pinned schema catalog.</param>
 /// <param name="instance">Document to assess.</param>
 /// <param name="expected">Expected assessment outcome.</param>
 [Theory]
 [MemberData(nameof(DocumentScopedSuffixCases))]
 [MemberData(nameof(DirectOverrideCases))]
 [MemberData(nameof(IntegerFacetOverrideCases))]
 [MemberData(nameof(GlobalDateOverrideCases))]
 [MemberData(nameof(RecursiveSectionCases))]
 [MemberData(nameof(FiniteNotationChoiceCases))]
 [MemberData(nameof(UnboundedNotationChoiceCases))]
 [MemberData(nameof(DirectNotationOverrideCases))]
 [MemberData(nameof(EmptySequenceInterleaveCases))]
 [MemberData(nameof(RestrictedDefaultSuffixCases))]
 [MemberData(nameof(DirectRedefineCases))]
 [MemberData(nameof(DirectAttributeGroupRedefineCases))]
 [MemberData(nameof(DirectIntegerEnumerationRedefineCases))]
 [MemberData(nameof(ChainedIntegerRedefineCases))]
 public void DocumentScopedSuffix(string id, string request, string instance, string expected)
 {
     using var payload = JsonDocument.Parse(request);
     var root = payload.RootElement;
     var rootUri = root.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(root);
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var compiled = NativeSchemaSession.Create(rootUri, catalog, Options);
     Assert.True(compiled.Outcome.ToString() == "Valid", id + ": " + JsonSerializer.Serialize(compiled.Diagnostics));
     using var session = compiled.Value!;
     var result = session.Assess(instance, context);
     using var document = result.Value;
     Assert.True(result.Outcome.ToString() == expected, id + ": " + JsonSerializer.Serialize(result.Diagnostics));

     var compiledData = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
     Assert.True(compiledData.Outcome.ToString() == "Valid", id + ": " + JsonSerializer.Serialize(compiledData.Diagnostics));
     using var dataSession = compiledData.Value!;
     var dataResult = dataSession.Assess(instance, context);
     using var dataDocument = dataResult.Value;
     Assert.True(dataResult.Outcome.ToString() == expected, id + ": " + JsonSerializer.Serialize(dataResult.Diagnostics));
     if (dataDocument is not null)
         Assert.True(XNode.DeepEquals(XElement.Parse(instance), XElement.Parse(dataDocument.ExportXml())));
 }

 /// <summary>Provides original override fixtures and controls that distinguish replacement and default scope.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> DirectOverrideCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideOpenContent", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var original = requests["Open/open043"];
     foreach (var instance in original.GetProperty("cases").EnumerateArray())
     {
         var expected = instance.GetProperty("expected").GetString() == "valid" ? "Valid" : "Invalid";
         yield return [instance.GetProperty("id").GetString()!, original.GetRawText(),
             instance.GetProperty("instance").GetString()!, expected];
     }

     const string entryExtra = "<doc><a/><b><extra xmlns='http://open.com/'/></b></doc>";
     var rootUri = original.GetProperty("rootUri").GetString()!;
     var originalCatalog = ReadCatalog(original);
     yield return ["override-entry-default-beta-extra", original.GetRawText(), entryExtra, "Invalid"];
     var targetDefault = requests["override-target-default-beta"];
     yield return ["override-target-default-beta-extra", targetDefault.GetRawText(),
         targetDefault.GetProperty("cases")[0].GetProperty("instance").GetString()!, "Valid"];
     yield return ["override-target-default-entry-namespace-beta", targetDefault.GetRawText(), entryExtra, "Invalid"];

     var oldChildCase = requests["include-without-replacement-old-beta"];
     var targetUri = originalCatalog.Keys.Single(uri => uri != rootUri);
     originalCatalog[targetUri] = ReadCatalog(oldChildCase)[targetUri];
     var oldInstance = oldChildCase.GetProperty("cases")[0].GetProperty("instance").GetString()!;
     var replacementRequest = JsonSerializer.Serialize(new { rootUri, documents = originalCatalog });
     yield return ["override-replaces-required-child", replacementRequest, "<doc><a/><b/></doc>", "Valid"];
     yield return ["override-removes-old-child", replacementRequest, oldInstance, "Invalid"];

     var unmatchedEntry = XElement.Parse(originalCatalog[rootUri]);
     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     unmatchedEntry.Element(xs + "override")!.Element(xs + "complexType")!.SetAttributeValue("name", "unmatched");
     originalCatalog[rootUri] = unmatchedEntry.ToString(SaveOptions.DisableFormatting);
     var unmatchedRequest = JsonSerializer.Serialize(new { rootUri, documents = originalCatalog });
     yield return ["override-ignores-unmatched-replacement", unmatchedRequest, oldInstance, "Valid"];
 }

 private static Dictionary<string, string> ReadCatalog(JsonElement request) =>
     request.GetProperty("documents").EnumerateObject()
         .ToDictionary(item => item.Name, item => item.Value.GetString()!, StringComparer.Ordinal);

 /// <summary>Provides the materialized unbounded shape and the original override instances.</summary>
 /// <returns>Schema catalog, instance and expected outcome.</returns>
 public static IEnumerable<object[]> RepeatedIntegerCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideTypedSequence", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     foreach (var name in new[] { "transformed-include-unbounded", "Override/over012" })
     {
         var request = requests[name];
         foreach (var item in request.GetProperty("cases").EnumerateArray())
         {
             var id = item.GetProperty("id").GetString()!;
             var expected = id.EndsWith("/valid", StringComparison.Ordinal) || id.EndsWith(".v01.xml", StringComparison.Ordinal)
                 ? "Valid" : "Invalid";
             yield return [id, request.GetRawText(), item.GetProperty("instance").GetString()!, expected];
         }

         const string valid = "<para><year>2010</year><month>05</month><day>11</day></para>";
         const string invalid = "<para><year>2011</year><month>May</month><day>12</day></para>";
         yield return [name + "/later-invalid", request.GetRawText(), "<doc>" + valid + invalid + "</doc>", "Invalid"];
         yield return [name + "/five", request.GetRawText(), "<doc>" + string.Concat(Enumerable.Repeat(valid, 5)) + "</doc>", "Valid"];
         yield return [name + "/six", request.GetRawText(), "<doc>" + string.Concat(Enumerable.Repeat(valid, 6)) + "</doc>", "Unsupported"];
     }
 }

 /// <summary>Checks typed values and the assessment limit for repeated integer triples.</summary>
 /// <param name="id">Case identifier.</param>
 /// <param name="request">Schema catalog.</param>
 /// <param name="instance">Document to assess.</param>
 /// <param name="expected">Expected assessment outcome.</param>
 [Theory]
 [MemberData(nameof(RepeatedIntegerCases))]
 public void RepeatedIntegerSequence(string id, string request, string instance, string expected)
 {
     using var payload = JsonDocument.Parse(request);
     var root = payload.RootElement;
     var rootUri = root.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(root);
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var compiled = NativeSchemaSession.Create(rootUri, catalog, Options);
     Assert.True(compiled.Outcome.ToString() == "Valid", id + ": " + JsonSerializer.Serialize(compiled.Diagnostics));
     using var session = compiled.Value!;
     var result = session.Assess(instance, context);
     using var document = result.Value;
     Assert.True(result.Outcome.ToString() == expected, id + ": " + JsonSerializer.Serialize(result.Diagnostics));

     var compiledData = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
     Assert.True(compiledData.Outcome.ToString() == "Valid", id + ": " + JsonSerializer.Serialize(compiledData.Diagnostics));
     using var dataSession = compiledData.Value!;
     var dataResult = dataSession.Assess(instance, context);
     using var dataDocument = dataResult.Value;
     Assert.True(dataResult.Outcome.ToString() == expected, id + ": " + JsonSerializer.Serialize(dataResult.Diagnostics));
     if (expected != "Valid")
     {
         Assert.Null(document);
         Assert.Null(dataDocument);
         return;
     }

     var parsed = XElement.Parse(instance);
     var owners = parsed.Elements("para").Count();
     string[] values = ["2010", "5", "11"];
     Assert.Equal(owners * values.Length, document!.ScalarCount);
     for (var owner = 0; owner < owners; owner++)
         for (var index = 0; index < values.Length; index++)
         {
             var scalar = document.ReadScalar(owner * values.Length + index);
             var byPath = dataDocument!.ReadElement([owner, index]);
             Assert.Equal(NativeScalarKind.Integer, scalar.Kind);
             Assert.Equal(NativeScalarKind.Integer, byPath.Kind);
             Assert.Equal(values[index], scalar.IntegerValue.ToString(CultureInfo.InvariantCulture));
             Assert.Equal(scalar.IntegerValue, byPath.IntegerValue);
         }
     Assert.True(XNode.DeepEquals(parsed, XElement.Parse(dataDocument!.ExportXml())));
 }

 /// <summary>Provides integer-bound instances for direct overrides and a shadowed-prefix control.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> IntegerFacetOverrideCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideIntegerFacet", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var original = requests["Override/over028"];
     foreach (var item in original.GetProperty("cases").EnumerateArray())
     {
         var expected = item.GetProperty("expected").GetString() == "valid" ? "Valid" : "Invalid";
         yield return [item.GetProperty("id").GetString()!, original.GetRawText(),
             item.GetProperty("instance").GetString()!, expected];
     }

     foreach (var item in requests["include-materialized-replacement"].GetProperty("cases").EnumerateArray().Skip(2))
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/below", StringComparison.Ordinal) || id.EndsWith("/signed-padded-bound", StringComparison.Ordinal)
             ? "Valid" : "Invalid";
         yield return [id.Replace("include-materialized-replacement", "direct-override", StringComparison.Ordinal),
             original.GetRawText(), item.GetProperty("instance").GetString()!, expected];
     }

     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var rootUri = original.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(original);
     var targetUri = catalog.Keys.Single(uri => uri != rootUri);
     var entry = XElement.Parse(catalog[rootUri]);
     var directive = entry.Element(xs + "override")!;
     directive.SetAttributeValue(XNamespace.Xmlns + "base", xs.NamespaceName);
     directive.Descendants(xs + "restriction").Single().SetAttributeValue("base", "base:integer");
     catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
     var target = XElement.Parse(catalog[targetUri]);
     target.SetAttributeValue(XNamespace.Xmlns + "base", "urn:target-shadow");
     catalog[targetUri] = target.ToString(SaveOptions.DisableFormatting);
     var request = JsonSerializer.Serialize(new { rootUri, documents = catalog });
     yield return ["override-shadowed-prefix-at-bound", request, "<newSize>16</newSize>", "Valid"];
     yield return ["override-shadowed-prefix-above-bound", request, "<newSize>18</newSize>", "Invalid"];
 }

 /// <summary>Provides the original global date override and repeated-reference controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> GlobalDateOverrideCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideGlobalDate", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var original = requests["Override/over004"];
     var request = original.GetRawText();
     foreach (var item in original.GetProperty("cases").EnumerateArray())
     {
         var expected = item.GetProperty("expected").GetString() == "valid" ? "Valid" : "Invalid";
         yield return [item.GetProperty("id").GetString()!, request,
             item.GetProperty("instance").GetString()!, expected];
     }

     const string materialized = "include-materialized-global-unbounded";
     foreach (var item in requests[materialized].GetProperty("cases").EnumerateArray().Skip(2))
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/two-valid", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id.Replace(materialized, "direct-global-override", StringComparison.Ordinal),
             request, item.GetProperty("instance").GetString()!, expected];
     }

     yield return ["direct-global-override-root-valid", request, "<para>2001-01-01</para>", "Valid"];
     yield return ["direct-global-override-root-zoned", request, "<para>2001-01-01Z</para>", "Invalid"];
 }

 /// <summary>Provides the original and materialized recursive section fixtures and limit controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> RecursiveSectionCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideRecursiveSection", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     foreach (var name in new[] { "include-materialized-recursive", "Override/over006" })
     {
         var group = requests[name];
         var request = group.GetRawText();
         foreach (var item in group.GetProperty("cases").EnumerateArray())
         {
             var id = item.GetProperty("id").GetString()!;
             var expected = id.EndsWith("/valid", StringComparison.Ordinal) || id.EndsWith(".v01.xml", StringComparison.Ordinal)
                 ? "Valid" : "Invalid";
             yield return [id, request, item.GetProperty("instance").GetString()!, expected];
         }

         const string start = "<section nr='1.25'><head>Title</head>";
         const string end = "</section>";
         var leaf = start + end;
         yield return [name + "/leaf", request, leaf, "Valid"];
         yield return [name + "/three-levels", request, start + start + leaf + end + end, "Valid"];
         yield return [name + "/four-levels", request, start + start + start + leaf + end + end + end, "Unsupported"];
         yield return [name + "/sixteen-owners", request, start + string.Concat(Enumerable.Repeat(leaf, 15)) + end, "Valid"];
         yield return [name + "/seventeen-owners", request, start + string.Concat(Enumerable.Repeat(leaf, 16)) + end, "Unsupported"];
         yield return [name + "/later-missing-attribute", request,
             start + leaf + "<section><head>Later</head></section>" + end, "Invalid"];
         yield return [name + "/later-invalid-decimal", request,
             start + leaf + "<section nr='NaN'><head>Later</head></section>" + end, "Invalid"];
     }
 }

 /// <summary>Provides materialized finite choice fixtures and exclusive-selection controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> FiniteNotationChoiceCases()
 {
     var group = NotationChoiceRequest();
     var request = group.GetRawText();
     foreach (var item in group.GetProperty("cases").EnumerateArray())
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/valid", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id, request, item.GetProperty("instance").GetString()!, expected];
     }

     const string record = "<para nota='foo'><year>2010</year><month>05</month><day>11</day></para>";
     yield return ["notation-choice-scalar", request, "<doc><bezzle>bez</bezzle></doc>", "Valid"];
     yield return ["notation-choice-invalid-scalar", request, "<doc><bezzle>baz</bezzle></doc>", "Invalid"];
     yield return ["notation-choice-mixed-branches", request, "<doc>" + record + "<bezzle>bez</bezzle></doc>", "Invalid"];
     yield return ["notation-choice-reverse-mixed-branches", request, "<doc><bezzle>bez</bezzle>" + record + "</doc>", "Invalid"];
     yield return ["notation-choice-max-two", request, "<doc>" + record + record + record + "</doc>", "Invalid"];
     yield return ["notation-choice-required-branch", request, "<doc/>", "Invalid"];
 }

 /// <summary>Checks that repeated records retain their own NOTATION attribute owners.</summary>
 [Fact]
 public void FiniteNotationChoiceRetainsAttributeOwners()
 {
     var group = NotationChoiceRequest();
     var rootUri = group.GetProperty("rootUri").GetString()!;
     var xml = group.GetProperty("cases")[1].GetProperty("instance").GetString()!;
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var compiled = NativeSchemaSession.Create(rootUri, ReadCatalog(group), Options);
     Assert.True(compiled.Outcome.ToString() == "Valid", JsonSerializer.Serialize(compiled.Diagnostics));
     using var session = compiled.Value!;
     var assessed = session.Assess(xml, context);
     Assert.True(assessed.Outcome.ToString() == "Valid", JsonSerializer.Serialize(assessed.Diagnostics));
     using var document = assessed.Value!;
     Assert.Equal(2, document.DescendantAttributeCount);
     Assert.Equal("foo", document.ReadDescendantAttribute(0).Value.QNameValue.LocalName);
     Assert.Equal("bez", document.ReadDescendantAttribute(1).Value.QNameValue.LocalName);

     var compiledData = NativeSchemaNodeDataSession.Create(rootUri, ReadCatalog(group), Options);
     Assert.True(compiledData.Outcome.ToString() == "Valid", JsonSerializer.Serialize(compiledData.Diagnostics));
     using var dataSession = compiledData.Value!;
     var assessedData = dataSession.Assess(xml, context);
     Assert.True(assessedData.Outcome.ToString() == "Valid", JsonSerializer.Serialize(assessedData.Diagnostics));
     using var data = assessedData.Value!;
     Assert.Equal("foo", data.ReadAttribute([0], "", "nota").QNameValue.LocalName);
     Assert.Equal("bez", data.ReadAttribute([1], "", "nota").QNameValue.LocalName);
 }

 private static JsonElement NotationChoiceRequest(string id = "materialized-all-finite-para")
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "OverrideNotationChoice", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     return payload.RootElement.EnumerateArray().Single(row =>
         row.GetProperty("id").GetString() == id).Clone();
 }

 /// <summary>Provides the materialized unbounded choice and assessment-limit controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> UnboundedNotationChoiceCases()
 {
     var group = NotationChoiceRequest("materialized-all-replacements");
     var request = group.GetRawText();
     foreach (var item in group.GetProperty("cases").EnumerateArray())
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/valid", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id, request, item.GetProperty("instance").GetString()!, expected];
     }

     const string record = "<para nota='foo'><year>2010</year><month>05</month><day>11</day></para>";
     var five = string.Concat(Enumerable.Repeat(record, 5));
     yield return ["unbounded-notation-choice-five", request, "<doc>" + five + "</doc>", "Valid"];
     yield return ["unbounded-notation-choice-six", request, "<doc>" + five + record + "</doc>", "Unsupported"];
     yield return ["unbounded-notation-choice-late-invalid-notation", request,
         "<doc>" + record + record.Replace("'foo'", "'baz'", StringComparison.Ordinal) + "</doc>", "Invalid"];
     yield return ["unbounded-notation-choice-scalar", request, "<doc><bezzle>bez</bezzle></doc>", "Valid"];
     yield return ["unbounded-notation-choice-mixed", request, "<doc>" + record + "<bezzle>bez</bezzle></doc>", "Invalid"];
     yield return ["unbounded-notation-choice-reverse-mixed", request, "<doc><bezzle>bez</bezzle>" + record + "</doc>", "Invalid"];
     yield return ["unbounded-notation-choice-scalar-maximum", request,
         "<doc><bezzle>bez</bezzle><bezzle>foo</bezzle></doc>", "Invalid"];
 }

 /// <summary>Provides original multi-declaration override fixtures and direct-choice controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> DirectNotationOverrideCases()
 {
     var group = NotationChoiceRequest("Override/over015");
     var request = group.GetRawText();
     foreach (var item in group.GetProperty("cases").EnumerateArray())
     {
         var expected = item.GetProperty("expected").GetString() == "valid" ? "Valid" : "Invalid";
         yield return [item.GetProperty("id").GetString()!, request,
             item.GetProperty("instance").GetString()!, expected];
     }

     foreach (var control in UnboundedNotationChoiceCases().Skip(2))
         yield return ["direct-" + (string)control[0], request, control[2], control[3]];
 }

 /// <summary>Provides the unmodified included base and wildcard namespace controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> EmptySequenceInterleaveCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineOpenContent", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var group = requests["include-original-base"];
     var request = group.GetRawText();
     foreach (var item in group.GetProperty("cases").EnumerateArray())
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/valid", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id, request, item.GetProperty("instance").GetString()!, expected];
     }

     foreach (var item in requests["include-normalized-base"].GetProperty("cases").EnumerateArray().Skip(2))
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/beta-other", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id.Replace("include-normalized-base", "include-original-base", StringComparison.Ordinal),
             request, item.GetProperty("instance").GetString()!, expected];
     }

     yield return ["include-original-base/two-foreign-children", request,
         "<doc><a/><b><x xmlns='urn:one'>one</x><y xmlns='urn:two'>two</y></b></doc>", "Valid"];
 }

 /// <summary>Provides the materialized restriction and its source default controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> RestrictedDefaultSuffixCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineOpenContent", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var group = requests["materialized-restriction-with-default"];
     var rootUri = group.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(group);
     var targetUri = catalog.Keys.Single(uri => uri != rootUri);
     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var target = XElement.Parse(ReadCatalog(requests["include-original-base"])[targetUri]);
     var basis = target.Elements(xs + "complexType").Single(type => (string?)type.Attribute("name") == "beta");
     basis.SetAttributeValue("name", "betaBase");
     catalog[targetUri] = target.ToString(SaveOptions.DisableFormatting);
     var request = JsonSerializer.Serialize(new { rootUri, documents = catalog });

     foreach (var item in group.GetProperty("cases").EnumerateArray())
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/valid", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id, request, item.GetProperty("instance").GetString()!, expected];
     }

     const string allowed = "<doc><a/><b><extra xmlns='http://open.com/'/></b></doc>";
     yield return ["restricted-default-rejects-unrelated-namespace", request,
         "<doc><a/><b><extra xmlns='urn:other'/></b></doc>", "Invalid"];
     yield return ["restricted-default-rejects-local-namespace", request, "<doc><a/><b><extra/></b></doc>", "Invalid"];
     yield return ["restricted-default-root-suffix", request,
         "<doc><a/><b/><extra xmlns='http://open.com/'/></doc>", "Valid"];

     var entry = XElement.Parse(catalog[rootUri]);
     entry.Element(xs + "defaultOpenContent")!.SetAttributeValue("appliesToEmpty", "false");
     catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
     var closed = JsonSerializer.Serialize(new { rootUri, documents = catalog });
     yield return ["restricted-default-excludes-empty", closed, allowed, "Invalid"];
     yield return ["restricted-default-excludes-empty-valid", closed, "<doc><a/><b/></doc>", "Valid"];
 }

 /// <summary>Provides the unchanged redefine fixtures and declaring-default controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> DirectRedefineCases()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineOpenContent", "cases.json");
     using var payload = JsonDocument.Parse(File.ReadAllText(path));
     var original = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
     var request = original.GetRawText();
     foreach (var item in original.GetProperty("cases").EnumerateArray())
     {
         var expected = item.GetProperty("expected").GetString() == "valid" ? "Valid" : "Invalid";
         yield return [item.GetProperty("id").GetString()!, request,
             item.GetProperty("instance").GetString()!, expected];
     }

     yield return ["direct-redefine-other-namespace", request, "<doc><a/><b><extra xmlns='urn:other'/></b></doc>", "Invalid"];
     yield return ["direct-redefine-local-namespace", request, "<doc><a/><b><extra/></b></doc>", "Invalid"];
     yield return ["direct-redefine-root-suffix", request, "<doc><a/><b/><extra xmlns='http://open.com/'/></doc>", "Valid"];

     var rootUri = original.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(original);
     var targetUri = catalog.Keys.Single(uri => uri != rootUri);
     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var entry = XElement.Parse(catalog[rootUri]);
     var entryDefault = entry.Element(xs + "defaultOpenContent")!;
     var target = XElement.Parse(catalog[targetUri]);
     var targetDefault = new XElement(entryDefault);
     targetDefault.Element(xs + "any")!.SetAttributeValue("namespace", "urn:target");
     target.AddFirst(targetDefault);
     entryDefault.SetAttributeValue("appliesToEmpty", "false");
     catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
     catalog[targetUri] = target.ToString(SaveOptions.DisableFormatting);
     var competingDefaults = JsonSerializer.Serialize(new { rootUri, documents = catalog });
     yield return ["direct-redefine-target-default-alpha", competingDefaults,
         "<doc><a><extra xmlns='urn:target'/></a><b/></doc>", "Valid"];
     yield return ["direct-redefine-keeps-beta-closed", competingDefaults,
         "<doc><a/><b><extra xmlns='urn:target'/></b></doc>", "Invalid"];
     yield return ["direct-redefine-entry-excludes-empty", competingDefaults,
         "<doc><a/><b><extra xmlns='http://open.com/'/></b></doc>", "Invalid"];
 }

 /// <summary>Provides the original attribute-group redefine and attribute value controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> DirectAttributeGroupRedefineCases()
 {
     using var payload = ReadAttributeGroupRedefineRequests();
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var original = requests["MS-AttributeGroup2006-07-15/attgC037"];
     var request = original.GetRawText();
     var originalCase = original.GetProperty("cases")[0];
     yield return [originalCase.GetProperty("id").GetString()!, request,
         originalCase.GetProperty("instance").GetString()!, "Valid"];

     const string materialized = "materialized-original-and-added-groups";
     foreach (var item in requests[materialized].GetProperty("cases").EnumerateArray().Skip(1))
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/all-five", StringComparison.Ordinal) || id.EndsWith("/unrelated-root", StringComparison.Ordinal)
             ? "Valid" : "Invalid";
         yield return [id.Replace(materialized, "direct-attribute-group-redefine", StringComparison.Ordinal),
             request, item.GetProperty("instance").GetString()!, expected];
     }

     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var rootUri = original.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(original);
     var targetUri = catalog.Keys.Single(uri => uri != rootUri);
     var entry = XElement.Parse(catalog[rootUri]);
     entry.SetAttributeValue(XNamespace.Xmlns + "original", "urn:entry-shadow");
     var target = XElement.Parse(catalog[targetUri]);
     target.SetAttributeValue(XNamespace.Xmlns + "original", xs.NamespaceName);
     target.Descendants(xs + "attribute").First().SetAttributeValue("type", "original:int");
     catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
     catalog[targetUri] = target.ToString(SaveOptions.DisableFormatting);
     var shadowed = JsonSerializer.Serialize(new { rootUri, documents = catalog });
     yield return ["direct-attribute-group-redefine-original-prefix", shadowed, "<doc att='7' foo1='234'/>", "Valid"];
     yield return ["direct-attribute-group-redefine-original-prefix-invalid", shadowed, "<doc att='bad'/>", "Invalid"];
 }

 /// <summary>Checks that distinct uses of the same name remain a schema error.</summary>
 [Fact]
 public void DirectAttributeGroupRedefineRejectsConflictingUses()
 {
     using var payload = ReadAttributeGroupRedefineRequests();
     var original = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
     var rootUri = original.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(original);
     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var entry = XElement.Parse(catalog[rootUri]);
     entry.Elements(xs + "attributeGroup").Single().Elements(xs + "attribute").First().SetAttributeValue("name", "att");
     catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
     var scalar = NativeSchemaSession.Create(rootUri, catalog, Options);
     var data = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
     Assert.Equal("Invalid", scalar.Outcome.ToString());
     Assert.Equal("Invalid", data.Outcome.ToString());
     Assert.Null(scalar.Value);
     Assert.Null(data.Value);
 }

 private static JsonDocument ReadAttributeGroupRedefineRequests()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineAttributeGroup", "cases.json");
     return JsonDocument.Parse(File.ReadAllText(path));
 }

 /// <summary>Provides the original integer enumeration redefine and boundary controls.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> DirectIntegerEnumerationRedefineCases()
 {
     using var payload = ReadIntegerEnumerationRedefineRequests();
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var original = requests["MS-SimpleType2006-07-15/stZ032"];
     var request = original.GetRawText();
     var originalCase = original.GetProperty("cases")[0];
     yield return [originalCase.GetProperty("id").GetString()!, request,
         originalCase.GetProperty("instance").GetString()!, "Invalid"];

     const string materialized = "relative-materialized-derived";
     foreach (var item in requests[materialized].GetProperty("cases").EnumerateArray().Skip(1))
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/included", StringComparison.Ordinal) || id.EndsWith("/lexically-equivalent", StringComparison.Ordinal)
             ? "Valid" : "Invalid";
         yield return [id.Replace(materialized, "direct-integer-redefine", StringComparison.Ordinal),
             request, item.GetProperty("instance").GetString()!, expected];
     }
 }

 /// <summary>Checks that redefinition cannot add an enumeration value outside the original base.</summary>
 [Fact]
 public void DirectIntegerRedefineRejectsWidening()
 {
     using var payload = ReadIntegerEnumerationRedefineRequests();
     var original = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
     var rootUri = original.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(original);
     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var entry = XElement.Parse(catalog[rootUri]);
     entry.Element(xs + "redefine")!.Descendants(xs + "enumeration").Single().SetAttributeValue("value", "3");
     catalog[rootUri] = entry.ToString(SaveOptions.DisableFormatting);
     var scalar = NativeSchemaSession.Create(rootUri, catalog, Options);
     var data = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
     Assert.Equal("Invalid", scalar.Outcome.ToString());
     Assert.Equal("Invalid", data.Outcome.ToString());
     Assert.Null(scalar.Value);
     Assert.Null(data.Value);
 }

 private static JsonDocument ReadIntegerEnumerationRedefineRequests()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineIntegerEnumeration", "cases.json");
     return JsonDocument.Parse(File.ReadAllText(path));
 }

 /// <summary>Provides the unchanged chained redefine and final-type controls for both roots.</summary>
 /// <returns>Schema catalog, instance and expected validation outcome.</returns>
 public static IEnumerable<object[]> ChainedIntegerRedefineCases()
 {
     using var payload = ReadIntegerChainRedefineRequests();
     var requests = payload.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("id").GetString()!);
     var original = requests["MS-SimpleType2006-07-15/stZ034"];
     var request = original.GetRawText();
     var originalCase = original.GetProperty("cases")[0];
     yield return [originalCase.GetProperty("id").GetString()!, request,
         originalCase.GetProperty("instance").GetString()!, "Invalid"];

     const string materialized = "nested-anonymous-restrictions";
     foreach (var item in requests[materialized].GetProperty("cases").EnumerateArray().Skip(1))
     {
         var id = item.GetProperty("id").GetString()!;
         var expected = id.EndsWith("/entry-accepts-equivalent-three", StringComparison.Ordinal) ||
             id.EndsWith("/included-root-accepts-three", StringComparison.Ordinal) ? "Valid" : "Invalid";
         yield return [id.Replace(materialized, "chained-integer-redefine", StringComparison.Ordinal),
             request, item.GetProperty("instance").GetString()!, expected];
     }
 }

 /// <summary>Checks facet narrowing at each level and the closed-catalog cycle guard.</summary>
 /// <param name="scenario">The change applied to the original catalog.</param>
 /// <param name="expected">Expected compilation outcome.</param>
 [Theory]
 [InlineData("outer-widens-middle", "Invalid")]
 [InlineData("middle-widens-original", "Invalid")]
 [InlineData("cycle", "Unsupported")]
 public void ChainedIntegerRedefineRejectsInvalidComposition(string scenario, string expected)
 {
     using var payload = ReadIntegerChainRedefineRequests();
     var original = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
     var rootUri = original.GetProperty("rootUri").GetString()!;
     var catalog = ReadCatalog(original);
     var middleUri = catalog.Keys.Single(uri => uri.EndsWith("stZ033_2.xsd", StringComparison.Ordinal));
     var changedUri = scenario == "outer-widens-middle" ? rootUri : middleUri;
     XNamespace xs = "http://www.w3.org/2001/XMLSchema";
     var source = XElement.Parse(catalog[changedUri]);
     var directive = source.Element(xs + "redefine")!;
     if (scenario == "cycle")
         directive.SetAttributeValue("schemaLocation", new Uri(rootUri).Segments[^1]);
     else
         directive.Descendants(xs + "enumeration").First().SetAttributeValue("value",
             scenario == "outer-widens-middle" ? "1" : "4");
     catalog[changedUri] = source.ToString(SaveOptions.DisableFormatting);

     var scalar = NativeSchemaSession.Create(rootUri, catalog, Options);
     var data = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
     Assert.Equal(expected, scalar.Outcome.ToString());
     Assert.Equal(expected, data.Outcome.ToString());
     Assert.Null(scalar.Value);
     Assert.Null(data.Value);
 }

 private static JsonDocument ReadIntegerChainRedefineRequests()
 {
     var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineIntegerChain", "cases.json");
     return JsonDocument.Parse(File.ReadAllText(path));
 }

 private const string StrictChoiceRootUri = "https://strict-choice.test/root.xsd";
 private const string StrictChoiceMemberUri = "https://strict-choice.test/member.xsd";
 private const string StrictChoiceFirst = "<first><number>123</number><flag>true</flag></first>";
 private const string StrictChoiceSecond = "<second><flag>true</flag><number>456</number></second>";

 /// <summary>Checks strict catalog resolution and complete validation of each declared child.</summary>
 /// <param name="children">Children selected by the wildcard.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData(StrictChoiceFirst + StrictChoiceSecond, NativeSchemaOutcome.Valid)]
 [InlineData(StrictChoiceSecond + StrictChoiceFirst + StrictChoiceSecond, NativeSchemaOutcome.Valid)]
 [InlineData(StrictChoiceFirst + "<unknown/>", NativeSchemaOutcome.Invalid)]
 [InlineData(StrictChoiceFirst + "<second xmlns='urn:wrong'/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<first><number>bad</number><flag>true</flag></first>", NativeSchemaOutcome.Invalid)]
 [InlineData("<second><flag>bad</flag><number>1</number></second>", NativeSchemaOutcome.Invalid)]
 [InlineData("<second><number>1</number><flag>true</flag></second>", NativeSchemaOutcome.Invalid)]
 [InlineData("<first><number>1</number></first>", NativeSchemaOutcome.Invalid)]
 [InlineData("", NativeSchemaOutcome.Invalid)]
 [InlineData("<root>" + StrictChoiceFirst + "</root>", NativeSchemaOutcome.Unsupported)]
 public void AssessesStrictRepeatedCatalogChoice(string children, NativeSchemaOutcome expected) =>
     CheckStrictRepeatedCatalogChoice(StrictChoiceCatalog(qualified: true), children, NativeSchemaOutcome.Valid, expected);

 /// <summary>Checks that complex wildcard children consume two scalar slots each.</summary>
 /// <param name="count">Number of declared wildcard children.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData(8, NativeSchemaOutcome.Valid)]
 [InlineData(9, NativeSchemaOutcome.Unsupported)]
 public void BoundsStrictRepeatedCatalogChoice(int count, NativeSchemaOutcome expected) =>
     AssessesStrictRepeatedCatalogChoice(string.Concat(Enumerable.Repeat(StrictChoiceFirst, count)), expected);

 /// <summary>Checks that an include ID must be an NCName in the strict choice profile.</summary>
 [Fact]
 public void RefusesInvalidStrictChoiceIncludeId() =>
     CheckStrictRepeatedCatalogChoice(StrictChoiceCatalog(qualified: true, includeId: "bad id"),
         StrictChoiceFirst, NativeSchemaOutcome.Invalid, NativeSchemaOutcome.Invalid);

 /// <summary>Checks original scalar paths and order across the local and included global declarations.</summary>
 /// <param name="qualified">Whether the catalog declares a target namespace.</param>
 [Theory]
 [InlineData(false)]
 [InlineData(true)]
 public void PreservesStrictRepeatedCatalogChoiceReadback(bool qualified)
 {
     var catalog = StrictChoiceCatalog(qualified);
     var xml = StrictChoiceInstance(StrictChoiceSecond + StrictChoiceFirst, qualified);
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     using var scalarSession = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     using var nodeSession = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     var scalar = scalarSession.Assess(xml, context);
     var node = nodeSession.Assess(xml, context);
     Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
     Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
     using var scalarDocument = scalar.Value!;
     using var nodeDocument = node.Value!;
     Assert.Equal(4, scalarDocument.ScalarCount);
     Assert.True(scalarDocument.ReadScalar(0).BooleanValue);
     Assert.Equal(456, scalarDocument.ReadScalar(1).IntegerValue);
     Assert.Equal(123, scalarDocument.ReadScalar(2).IntegerValue);
     Assert.True(scalarDocument.ReadScalar(3).BooleanValue);
     Assert.True(nodeDocument.ReadElement([0, 0]).BooleanValue);
     Assert.Equal(456, nodeDocument.ReadElement([0, 1]).IntegerValue);
     Assert.Equal(123, nodeDocument.ReadElement([1, 0]).IntegerValue);
     Assert.True(nodeDocument.ReadElement([1, 1]).BooleanValue);
     var original = XElement.Parse(xml);
     Assert.True(XNode.DeepEquals(original, XElement.Parse(scalarDocument.ExportXml())));
     Assert.True(XNode.DeepEquals(original, XElement.Parse(nodeDocument.ExportXml())));
 }

 private static Dictionary<string, string> StrictChoiceCatalog(bool qualified, string includeId = "include1")
 {
     var ns = qualified ? """ targetNamespace="urn:strict" xmlns="urn:strict" elementFormDefault="qualified" """ : "";
     return new(StringComparer.Ordinal)
     {
         [StrictChoiceRootUri] = $$"""
             <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"{{ns}}>
               <xs:include id="{{includeId}}" schemaLocation="member.xsd">
                 <xs:annotation id="note1"><xs:appinfo/><xs:documentation source="note"/></xs:annotation>
               </xs:include>
               <xs:complexType name="First"><xs:sequence minOccurs="1">
                 <xs:element name="number" type="xs:int"/><xs:element name="flag" type="xs:boolean"/>
               </xs:sequence></xs:complexType>
               <xs:element name="first" type="First"/>
               <xs:element name="root"><xs:complexType><xs:choice maxOccurs="unbounded">
                 <xs:any namespace="##any" processContents="strict"/>
               </xs:choice></xs:complexType></xs:element>
             </xs:schema>
             """,
         [StrictChoiceMemberUri] = $$"""
             <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"{{ns}}>
               <xs:complexType name="Second"><xs:sequence minOccurs="1">
                 <xs:element name="flag" type="xs:boolean"/><xs:element name="number" type="xs:int"/>
               </xs:sequence></xs:complexType>
               <xs:element name="second" type="Second"/>
             </xs:schema>
             """
     };
 }

 private static string StrictChoiceInstance(string children, bool qualified) =>
     qualified ? $"<root xmlns='urn:strict'>{children}</root>" : $"<root>{children}</root>";

 private static void CheckStrictRepeatedCatalogChoice(Dictionary<string, string> catalog, string children,
     NativeSchemaOutcome compile, NativeSchemaOutcome expected)
 {
     var scalar = NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options);
     var node = NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options);
     Assert.Equal(compile, scalar.Outcome);
     Assert.Equal(compile, node.Outcome);
     using var scalarSession = scalar.Value;
     using var nodeSession = node.Value;
     if (compile != NativeSchemaOutcome.Valid) return;
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var xml = StrictChoiceInstance(children, qualified: true);
     var scalarAssessment = scalarSession!.Assess(xml, context);
     var nodeAssessment = nodeSession!.Assess(xml, context);
     using var scalarDocument = scalarAssessment.Value;
     using var nodeDocument = nodeAssessment.Value;
     Assert.Equal(expected, scalarAssessment.Outcome);
     Assert.Equal(expected, nodeAssessment.Outcome);
 }


 private static Dictionary<string, string> StringMinLengthRedefineCatalog() => new(StringComparer.Ordinal)
 {
     [StrictChoiceRootUri] = """
         <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns="urn:redefine"
                    targetNamespace="urn:redefine" elementFormDefault="qualified">
           <xs:redefine schemaLocation="member.xsd">
             <xs:simpleType name="Bounded">
               <xs:restriction base="Bounded"><xs:minLength value="4"/></xs:restriction>
             </xs:simpleType>
           </xs:redefine>
           <xs:element name="local" type="Bounded"/>
           <xs:element name="root"><xs:complexType><xs:choice maxOccurs="unbounded">
             <xs:any namespace="##any" processContents="strict"/>
           </xs:choice></xs:complexType></xs:element>
         </xs:schema>
         """,
     [StrictChoiceMemberUri] = """
         <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns="urn:redefine"
                    targetNamespace="urn:redefine" elementFormDefault="qualified">
           <xs:simpleType name="Bounded"><xs:restriction base="xs:string"/></xs:simpleType>
           <xs:element name="included" type="Bounded"/>
         </xs:schema>
         """
 };

 /// <summary>Checks the effective string facet through both original declarations.</summary>
 /// <param name="children">Children selected by the strict wildcard.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<included>abcd</included><local>1234</local>", NativeSchemaOutcome.Valid)]
 [InlineData("<local>123</local><included>abcd</included>", NativeSchemaOutcome.Invalid)]
 [InlineData("<local>1234</local><included>abc</included>", NativeSchemaOutcome.Invalid)]
 [InlineData("<included>a&#x1F600;bc</included>", NativeSchemaOutcome.Valid)]
 [InlineData("<included>a&#x1F600;b</included>", NativeSchemaOutcome.Invalid)]
 [InlineData("<unknown>abcd</unknown>", NativeSchemaOutcome.Invalid)]
 [InlineData("<included xmlns='urn:wrong'>abcd</included>", NativeSchemaOutcome.Invalid)]
 [InlineData("<included><child/></included>", NativeSchemaOutcome.Invalid)]
 [InlineData("", NativeSchemaOutcome.Invalid)]
 public void AssessesStringMinLengthRedefineChoice(string children, NativeSchemaOutcome expected) =>
     CheckStringMinLengthRedefineChoice(children, expected);

 /// <summary>Checks that string wildcard children each consume one scalar slot.</summary>
 /// <param name="count">Number of declared wildcard children.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData(16, NativeSchemaOutcome.Valid)]
 [InlineData(17, NativeSchemaOutcome.Unsupported)]
 public void BoundsStringMinLengthRedefineChoice(int count, NativeSchemaOutcome expected) =>
     CheckStringMinLengthRedefineChoice(string.Concat(Enumerable.Repeat("<included>abcd</included>", count)), expected);

 /// <summary>Checks typed reads and physical order from the original local and included declarations.</summary>
 [Fact]
 public void PreservesStringMinLengthRedefineChoiceReadback()
 {
     var catalog = StringMinLengthRedefineCatalog();
     const string xml = "<root xmlns='urn:redefine'><included>abcd</included><local>1234</local></root>";
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     using var scalarSession = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     using var nodeSession = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     var scalar = scalarSession.Assess(xml, context);
     var node = nodeSession.Assess(xml, context);
     Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
     Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
     using var scalars = scalar.Value!;
     using var nodes = node.Value!;
     Assert.Equal(2, scalars.ScalarCount);
     Assert.Equal("abcd", scalars.ReadScalar(0).StringValue);
     Assert.Equal("1234", scalars.ReadScalar(1).StringValue);
     Assert.Equal("abcd", nodes.ReadElement([0]).StringValue);
     Assert.Equal("1234", nodes.ReadElement([1]).StringValue);
     Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(scalars.ExportXml())));
     Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(nodes.ExportXml())));
 }

 private static void CheckStringMinLengthRedefineChoice(string children, NativeSchemaOutcome expected)
 {
     var catalog = StringMinLengthRedefineCatalog();
     var xml = $"<root xmlns='urn:redefine'>{children}</root>";
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     using var scalarSession = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     using var nodeSession = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     var scalar = scalarSession.Assess(xml, context);
     var node = nodeSession.Assess(xml, context);
     using var scalars = scalar.Value;
     using var nodes = node.Value;
     Assert.Equal(expected, scalar.Outcome);
     Assert.Equal(expected, node.Outcome);
 }


 private const string ChameleonRestrictionRoot = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:chameleon"
                targetNamespace="urn:chameleon" elementFormDefault="qualified">
       <xs:include schemaLocation="member.xsd"/>
       <xs:element name="doc" type="t:Derived"/>
       <xs:complexType name="Derived"><xs:complexContent><xs:restriction base="t:Base">
         <xs:sequence><xs:element name="first"/><xs:element name="second"/></xs:sequence>
       </xs:restriction></xs:complexContent></xs:complexType>
     </xs:schema>
     """;

 private const string ChameleonRestrictionSource = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified">
       <xs:complexType name="Base"><xs:sequence>
         <xs:element name="first" maxOccurs="5"/><xs:element name="second" maxOccurs="5"/>
       </xs:sequence></xs:complexType>
     </xs:schema>
     """;

 /// <summary>Checks projected child names, order and singleton occurrence in the derived type.</summary>
 /// <param name="children">Children in the derived validation root.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<first/><second/>", NativeSchemaOutcome.Valid)]
 [InlineData("<first/><first/><second/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<second/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<second/><first/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<first xmlns=''/><second/>", NativeSchemaOutcome.Invalid)]
 public void AssessesChameleonAnyTypeRestriction(string children, NativeSchemaOutcome expected) =>
     CheckChameleonAnyTypeRestriction(ChameleonRestrictionRoot, ChameleonRestrictionSource, children,
         NativeSchemaOutcome.Valid, expected);

 /// <summary>Checks the unchanged occurrence range on the projected base itself.</summary>
 /// <param name="count">Number of first particles.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData(0, NativeSchemaOutcome.Invalid)]
 [InlineData(5, NativeSchemaOutcome.Valid)]
 [InlineData(6, NativeSchemaOutcome.Invalid)]
 public void AssessesProjectedChameleonBaseOccurrences(int count, NativeSchemaOutcome expected)
 {
     const string root = """
         <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:chameleon"
                    targetNamespace="urn:chameleon" elementFormDefault="qualified">
           <xs:include schemaLocation="member.xsd"/>
           <xs:element name="doc" type="t:Base"/>
         </xs:schema>
         """;
     var children = string.Concat(Enumerable.Repeat("<first/>", count)) + "<second/>";
     CheckChameleonAnyTypeRestriction(root, ChameleonRestrictionSource, children, NativeSchemaOutcome.Valid, expected);
 }

 /// <summary>Checks that the derived sequence cannot widen, omit, or reorder a base particle.</summary>
 /// <param name="particles">Derived sequence content.</param>
 [Theory]
 [InlineData("<xs:element name='first' maxOccurs='6'/><xs:element name='second'/>")]
 [InlineData("<xs:element name='first' minOccurs='0'/><xs:element name='second'/>")]
 [InlineData("<xs:element name='second'/>")]
 [InlineData("<xs:element name='second'/><xs:element name='first'/>")]
 public void RefusesInvalidChameleonAnyTypeRestrictions(string particles)
 {
     var root = ChameleonRestrictionRoot.Replace("<xs:element name=\"first\"/><xs:element name=\"second\"/>",
         particles, StringComparison.Ordinal);
     CheckChameleonAnyTypeRestriction(root, ChameleonRestrictionSource, "<first/><second/>",
         NativeSchemaOutcome.Invalid, NativeSchemaOutcome.Invalid);
 }

 /// <summary>Checks that the bounded projection does not promote unqualified library particles.</summary>
 [Fact]
 public void RefusesUnqualifiedChameleonAnyTypeBase()
 {
     var source = ChameleonRestrictionSource.Replace("elementFormDefault=\"qualified\"",
         "elementFormDefault=\"unqualified\"", StringComparison.Ordinal);
     CheckChameleonAnyTypeRestriction(ChameleonRestrictionRoot, source, "<first/><second/>",
         NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
 }

 private static void CheckChameleonAnyTypeRestriction(string root, string source, string children,
     NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
 {
     var catalog = new Dictionary<string, string>(StringComparer.Ordinal)
         { [StrictChoiceRootUri] = root, [StrictChoiceMemberUri] = source };
     var scalar = NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options);
     var node = NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options);
     Assert.Equal(expectedCompile, scalar.Outcome);
     Assert.Equal(expectedCompile, node.Outcome);
     using var scalarSession = scalar.Value;
     using var nodeSession = node.Value;
     if (expectedCompile != NativeSchemaOutcome.Valid) return;

     var xml = $"<doc xmlns='urn:chameleon'>{children}</doc>";
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var scalarAssessment = scalarSession!.Assess(xml, context);
     var nodeAssessment = nodeSession!.Assess(xml, context);
     using var scalarDocument = scalarAssessment.Value;
     using var nodeDocument = nodeAssessment.Value;
     Assert.Equal(expected, scalarAssessment.Outcome);
     Assert.Equal(expected, nodeAssessment.Outcome);
     if (expected != NativeSchemaOutcome.Valid) return;

     var original = XElement.Parse(xml);
     Assert.True(XNode.DeepEquals(original, XElement.Parse(scalarDocument!.ExportXml())));
     Assert.True(XNode.DeepEquals(original, XElement.Parse(nodeDocument!.ExportXml())));
 }


 private const string ChameleonRecursiveRoot = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns="urn:recursive"
                targetNamespace="urn:recursive" elementFormDefault="qualified">
       <xs:include schemaLocation="member.xsd"/>
     </xs:schema>
     """;

 private const string ChameleonRecursiveSource = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified">
       <xs:element name="root" type="Recursive"/>
       <xs:complexType name="Recursive"><xs:group ref="children"/><xs:attributeGroup ref="attributes"/></xs:complexType>
       <xs:attributeGroup name="attributes"><xs:attribute ref="answer"/></xs:attributeGroup>
       <xs:attribute name="answer" type="Answer"/>
       <xs:simpleType name="Answer"><xs:restriction base="xs:string">
         <xs:enumeration value="yes"/><xs:enumeration value="no"/>
       </xs:restriction></xs:simpleType>
       <xs:group name="children"><xs:sequence><xs:element ref="root" minOccurs="0"/></xs:sequence></xs:group>
     </xs:schema>
     """;

 /// <summary>Checks projected recursive names and independent attribute validation at each owner.</summary>
 /// <param name="instance">Document with the optional recursive child.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<t:root/>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:root t:answer='no'/>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:root t:answer='maybe'/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:root><t:root t:answer='maybe'/></t:root>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:root><t:root answer='yes'/></t:root>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:root><t:root/><t:root/></t:root>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:root><t:other/></t:root>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:root><root/></t:root>", NativeSchemaOutcome.Invalid)]
 public void AssessesChameleonRecursiveGroup(string instance, NativeSchemaOutcome expected) =>
     CheckChameleonRecursiveGroup(ChameleonRecursiveSource, instance, NativeSchemaOutcome.Valid, expected);

 /// <summary>Checks the existing depth bound for the projected singleton reference.</summary>
 /// <param name="depth">Number of recursive elements including the document root.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData(3, NativeSchemaOutcome.Valid)]
 [InlineData(4, NativeSchemaOutcome.Unsupported)]
 public void BoundsChameleonRecursiveGroup(int depth, NativeSchemaOutcome expected)
 {
     var instance = string.Concat(Enumerable.Repeat("<t:root>", depth)) +
         string.Concat(Enumerable.Repeat("</t:root>", depth));
     AssessesChameleonRecursiveGroup(instance, expected);
 }

 /// <summary>Checks that projection keeps the recursive declaration limited to a singleton child.</summary>
 [Fact]
 public void RefusesWiderChameleonRecursiveGroup()
 {
     var source = ChameleonRecursiveSource.Replace("minOccurs=\"0\"", "minOccurs=\"0\" maxOccurs=\"2\"",
         StringComparison.Ordinal);
     CheckChameleonRecursiveGroup(source, "<t:root/>", NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
 }

 /// <summary>Checks the qualified attributes at the root and recursive owner paths.</summary>
 [Fact]
 public void PreservesChameleonRecursiveGroupReadback()
 {
     const string xml = "<t:root xmlns:t='urn:recursive' t:answer='yes'><t:root t:answer='no'/></t:root>";
     var catalog = ChameleonRecursiveCatalog(ChameleonRecursiveSource);
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     using var scalarSession = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     using var nodeSession = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options).Value);
     var scalar = scalarSession.Assess(xml, context);
     var node = nodeSession.Assess(xml, context);
     Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
     Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
     using var scalars = scalar.Value!;
     using var nodes = node.Value!;
     Assert.Equal("yes", scalars.ReadAttribute(0).Value.StringValue);
     Assert.Equal("no", scalars.ReadDescendantAttribute(0).Value.StringValue);
     Assert.Equal("yes", nodes.ReadAttribute([], "urn:recursive", "answer").StringValue);
     Assert.Equal("no", nodes.ReadAttribute([0], "urn:recursive", "answer").StringValue);
     Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(scalars.ExportXml())));
     Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(nodes.ExportXml())));
 }

 private static Dictionary<string, string> ChameleonRecursiveCatalog(string source) =>
     new(StringComparer.Ordinal) { [StrictChoiceRootUri] = ChameleonRecursiveRoot, [StrictChoiceMemberUri] = source };

 private static void CheckChameleonRecursiveGroup(string source, string instance,
     NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
 {
     var catalog = ChameleonRecursiveCatalog(source);
     var scalar = NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options);
     var node = NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options);
     Assert.Equal(expectedCompile, scalar.Outcome);
     Assert.Equal(expectedCompile, node.Outcome);
     using var scalarSession = scalar.Value;
     using var nodeSession = node.Value;
     if (expectedCompile != NativeSchemaOutcome.Valid) return;

     var xml = instance.Insert("<t:root".Length, " xmlns:t='urn:recursive'");
     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var scalarAssessment = scalarSession!.Assess(xml, context);
     var nodeAssessment = nodeSession!.Assess(xml, context);
     using var scalars = scalarAssessment.Value;
     using var nodes = nodeAssessment.Value;
     Assert.Equal(expected, scalarAssessment.Outcome);
     Assert.Equal(expected, nodeAssessment.Outcome);
 }


 private const string ChameleonAssertionRoot = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:assertion"
                targetNamespace="urn:assertion" elementFormDefault="qualified">
       <xs:include schemaLocation="member.xsd"/>
       <xs:element name="doc"><xs:complexType><xs:sequence>
         <xs:element ref="t:temp" minOccurs="0" maxOccurs="unbounded"/>
       </xs:sequence></xs:complexType></xs:element>
     </xs:schema>
     """;

 private const string ChameleonAssertionSource = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified"
                xpathDefaultNamespace="##targetNamespace">
       <xs:element name="temp"><xs:complexType>
         <xs:sequence><xs:element ref="temp" minOccurs="0" maxOccurs="unbounded"/></xs:sequence>
         <xs:assert test="empty(temp/temp/temp)"/>
       </xs:complexType></xs:element>
     </xs:schema>
     """;

 /// <summary>Checks assertion validation and structural outcomes in the projected namespace.</summary>
 /// <param name="children">Recursive children under the document element.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("", NativeSchemaOutcome.Valid)]
 [InlineData("<temp><temp/><temp><temp/></temp></temp><temp/>", NativeSchemaOutcome.Valid)]
 [InlineData("<temp><temp><temp><temp/></temp></temp></temp>", NativeSchemaOutcome.Invalid)]
 [InlineData("<temp/><temp><temp><temp><temp/></temp></temp></temp>", NativeSchemaOutcome.Invalid)]
 [InlineData("<temp><other/></temp>", NativeSchemaOutcome.Invalid)]
 [InlineData("<temp><temp xmlns='urn:wrong'/></temp>", NativeSchemaOutcome.Invalid)]
 [InlineData("<temp>text</temp>", NativeSchemaOutcome.Invalid)]
 public void AssessesChameleonRecursiveAssertion(string children, NativeSchemaOutcome expected) =>
     CheckChameleonRecursiveAssertion(ChameleonAssertionSource, $"<doc xmlns='urn:assertion'>{children}</doc>",
         NativeSchemaOutcome.Valid, expected);

 /// <summary>Checks the same total recursive node bound under either selected catalog root.</summary>
 /// <param name="root">Selected document element name.</param>
 /// <param name="count">Number of recursive elements including a recursive root.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("doc", 16, NativeSchemaOutcome.Valid)]
 [InlineData("doc", 17, NativeSchemaOutcome.Unsupported)]
 [InlineData("temp", 16, NativeSchemaOutcome.Valid)]
 [InlineData("temp", 17, NativeSchemaOutcome.Unsupported)]
 public void BoundsChameleonRecursiveAssertion(string root, int count, NativeSchemaOutcome expected)
 {
     var children = string.Concat(Enumerable.Repeat("<temp/>", root == "temp" ? count - 1 : count));
     CheckChameleonRecursiveAssertion(ChameleonAssertionSource, $"<{root} xmlns='urn:assertion'>{children}</{root}>",
         NativeSchemaOutcome.Valid, expected);
 }

 /// <summary>Checks the scoped source namespace and child-path assertion syntax.</summary>
 /// <param name="original">Original schema text.</param>
 /// <param name="replacement">Out-of-profile schema text.</param>
 [Theory]
 [InlineData("##targetNamespace", "##local")]
 [InlineData("empty(temp/temp/temp)", "empty(temp/temp)")]
 public void RefusesUnsupportedChameleonRecursiveAssertion(string original, string replacement)
 {
     var source = ChameleonAssertionSource.Replace(original, replacement, StringComparison.Ordinal);
     CheckChameleonRecursiveAssertion(source, "<doc xmlns='urn:assertion'/>",
         NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
 }

 private static void CheckChameleonRecursiveAssertion(string source, string xml,
     NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected) =>
     CheckClosedCatalog(ChameleonAssertionRoot, source, xml, expectedCompile, expected);

 private static void CheckClosedCatalog(string root, string? source, string xml,
     NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
 {
     var catalog = new Dictionary<string, string>(StringComparer.Ordinal)
         { [StrictChoiceRootUri] = root };
     if (source is not null) catalog.Add(StrictChoiceMemberUri, source);
     var scalar = NativeSchemaSession.Create(StrictChoiceRootUri, catalog, Options);
     var node = NativeSchemaNodeDataSession.Create(StrictChoiceRootUri, catalog, Options);
     Assert.Equal(expectedCompile, scalar.Outcome);
     Assert.Equal(expectedCompile, node.Outcome);
     using var scalarSession = scalar.Value;
     using var nodeSession = node.Value;
     if (expectedCompile != NativeSchemaOutcome.Valid) return;

     var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
     var scalarAssessment = scalarSession!.Assess(xml, context);
     var nodeAssessment = nodeSession!.Assess(xml, context);
     using var scalars = scalarAssessment.Value;
     using var nodes = nodeAssessment.Value;
     Assert.Equal(expected, scalarAssessment.Outcome);
     Assert.Equal(expected, nodeAssessment.Outcome);
     if (expected != NativeSchemaOutcome.Valid) return;

     var original = XElement.Parse(xml);
     Assert.True(XNode.DeepEquals(original, XElement.Parse(scalars!.ExportXml())));
     Assert.True(XNode.DeepEquals(original, XElement.Parse(nodes!.ExportXml())));
 }

 private const string ForeignWildcardRoot = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:wildcard-root"
                xmlns:f="urn:wildcard-foreign" targetNamespace="urn:wildcard-root">
       <xs:import namespace="urn:wildcard-foreign" schemaLocation="member.xsd"/>
       <xs:complexType name="Base"><xs:sequence><xs:any namespace="##other"/></xs:sequence></xs:complexType>
       <xs:complexType name="Restricted"><xs:complexContent><xs:restriction base="t:Base">
         <xs:sequence><xs:element ref="f:item"/></xs:sequence>
       </xs:restriction></xs:complexContent></xs:complexType>
       <xs:element name="doc"><xs:complexType><xs:choice>
         <xs:element name="body" type="t:Restricted"/>
       </xs:choice></xs:complexType></xs:element>
       <xs:element name="item"/>
       <xs:element name="baseDoc" type="t:Base"/>
     </xs:schema>
     """;

 private const string ForeignWildcardSource = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:f="urn:wildcard-foreign"
                targetNamespace="urn:wildcard-foreign">
       <xs:complexType name="WildcardTail"><xs:sequence>
         <xs:any/><xs:element name="tail" maxOccurs="5"/>
       </xs:sequence></xs:complexType>
       <xs:element name="item"/>
       <xs:element name="unprojected" type="f:Record"/>
       <xs:complexType name="Record">
         <xs:sequence><xs:element name="one"/><xs:element name="two"/></xs:sequence>
         <xs:attribute name="flag"/>
       </xs:complexType>
     </xs:schema>
     """;

 /// <summary>Checks assessment and XML round-trip for the foreign wildcard restriction.</summary>
 /// <param name="children">Instance children in the restricted sequence.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<f:item/>", NativeSchemaOutcome.Valid)]
 [InlineData("", NativeSchemaOutcome.Invalid)]
 [InlineData("<f:item/><f:item/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:item/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<f:unprojected/>", NativeSchemaOutcome.Invalid)]
 public void AssessesClosedForeignWildcardRestriction(string children, NativeSchemaOutcome expected)
 {
     var xml = $"<t:doc xmlns:t='urn:wildcard-root' xmlns:f='urn:wildcard-foreign'><body>{children}</body></t:doc>";
     CheckClosedCatalog(ForeignWildcardRoot, ForeignWildcardSource, xml, NativeSchemaOutcome.Valid, expected);
 }

 /// <summary>Checks invalid occurrence widening in the named restriction.</summary>
 [Fact]
 public void RejectsWidenedForeignWildcardRestriction()
 {
     var root = ForeignWildcardRoot.Replace("ref=\"f:item\"", "ref=\"f:item\" minOccurs=\"0\"", StringComparison.Ordinal);
     CheckClosedCatalog(root, ForeignWildcardSource, "<doc/>", NativeSchemaOutcome.Invalid, NativeSchemaOutcome.Invalid);
 }

 /// <summary>Checks refusal when assessment needs a declaration omitted from the bounded projection.</summary>
 /// <param name="xml">Document using the omitted declaration as root or as a strict wildcard child.</param>
 [Theory]
 [InlineData("<f:unprojected xmlns:f='urn:wildcard-foreign'/>")]
 [InlineData("<t:baseDoc xmlns:t='urn:wildcard-root' xmlns:f='urn:wildcard-foreign'><f:unprojected/></t:baseDoc>")]
 public void RefusesOmittedForeignWildcardDeclaration(string xml) =>
     CheckClosedCatalog(ForeignWildcardRoot, ForeignWildcardSource, xml,
         NativeSchemaOutcome.Valid, NativeSchemaOutcome.Unsupported);

 private const string NoNamespaceWildcardRoot = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:wildcard-root"
                targetNamespace="urn:wildcard-root">
       <xs:import schemaLocation="member.xsd"/>
       <xs:complexType name="Base"><xs:sequence>
         <xs:element name="head"/><xs:any/>
       </xs:sequence></xs:complexType>
       <xs:complexType name="Restricted"><xs:complexContent><xs:restriction base="t:Base">
         <xs:sequence>
           <xs:element name="head"/>
           <xs:choice minOccurs="1" maxOccurs="1"><xs:element ref="tail"/></xs:choice>
         </xs:sequence>
       </xs:restriction></xs:complexContent></xs:complexType>
       <xs:element name="doc"><xs:complexType><xs:choice>
         <xs:element name="body" type="t:Restricted"/>
       </xs:choice></xs:complexType></xs:element>
       <xs:element name="tail"/>
       <xs:element name="baseDoc" type="t:Base"/>
     </xs:schema>
     """;

 private const string NoNamespaceWildcardSource = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
       <xs:element name="tail"/>
     </xs:schema>
     """;

 /// <summary>Checks presence, ordering and expanded-name matching in the restricted sequence.</summary>
 /// <param name="children">Instance children in the restricted sequence.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<head/><tail/>", NativeSchemaOutcome.Valid)]
 [InlineData("<tail/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<head/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<tail/><head/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<head/><tail/><tail/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<head/><t:tail/>", NativeSchemaOutcome.Invalid)]
 public void AssessesNoNamespaceWildcardRestriction(string children, NativeSchemaOutcome expected)
 {
     var xml = $"<t:doc xmlns:t='urn:wildcard-root'><body>{children}</body></t:doc>";
     CheckClosedCatalog(NoNamespaceWildcardRoot, NoNamespaceWildcardSource, xml, NativeSchemaOutcome.Valid, expected);
 }

 /// <summary>Checks direct selection of the named base or the imported global.</summary>
 /// <param name="xml">Document using either declaration.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<t:baseDoc xmlns:t='urn:wildcard-root'><head/><tail/></t:baseDoc>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:baseDoc xmlns:t='urn:wildcard-root'><head/></t:baseDoc>", NativeSchemaOutcome.Invalid)]
 [InlineData("<tail/>", NativeSchemaOutcome.Valid)]
 [InlineData("<unknown/>", NativeSchemaOutcome.Invalid)]
 public void AssessesNoNamespaceWildcardRoots(string xml, NativeSchemaOutcome expected) =>
     CheckClosedCatalog(NoNamespaceWildcardRoot, NoNamespaceWildcardSource, xml, NativeSchemaOutcome.Valid, expected);

 /// <summary>Checks that additional declarations in the imported source require separate support.</summary>
 [Fact]
 public void RefusesAdditionalNoNamespaceWildcardGlobal()
 {
     var source = NoNamespaceWildcardSource.Replace("</xs:schema>", "<xs:element name='other'/></xs:schema>",
         StringComparison.Ordinal);
     CheckClosedCatalog(NoNamespaceWildcardRoot, source, "<tail/>",
         NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
 }

 private const string ReciprocalChoiceRoot = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:choice-root"
                xmlns:f="urn:choice-foreign" targetNamespace="urn:choice-root" elementFormDefault="qualified">
       <xs:import namespace="urn:choice-foreign" schemaLocation="member.xsd"/>
       <xs:complexType name="A"><xs:choice>
         <xs:element name="first"/><xs:element name="second"/>
       </xs:choice></xs:complexType>
       <xs:element name="doc"><xs:complexType><xs:sequence>
         <xs:element name="head"/><xs:element name="body" type="t:A"/>
       </xs:sequence></xs:complexType></xs:element>
       <xs:element name="wild" type="f:A"/>
     </xs:schema>
     """;

 private const string ReciprocalChoiceSource = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:choice-root"
                targetNamespace="urn:choice-foreign">
       <xs:import namespace="urn:choice-root" schemaLocation="root.xsd"/>
       <xs:element name="alias" type="t:A"/>
       <xs:element name="record"><xs:complexType>
         <xs:attribute name="label" type="xs:string"/><xs:attribute name="count" type="xs:int"/>
       </xs:complexType></xs:element>
       <xs:complexType name="A"><xs:choice>
         <xs:any namespace="urn:choice-foreign" processContents="lax"/>
       </xs:choice></xs:complexType>
     </xs:schema>
     """;

 /// <summary>Checks nested choice validation and original expanded-name matching.</summary>
 /// <param name="children">Children of the named choice owner.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<t:first/>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:second/>", NativeSchemaOutcome.Valid)]
 [InlineData("<f:first/>", NativeSchemaOutcome.Invalid)]
 [InlineData("", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:first/><t:second/>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:first><t:second/></t:first>", NativeSchemaOutcome.Unsupported)]
 public void AssessesReciprocalNamedChoice(string children, NativeSchemaOutcome expected) =>
     CheckReciprocalChoice($"<t:doc><t:head/><t:body>{children}</t:body></t:doc>", expected);

 /// <summary>Checks that the alias and imported wildcard use their respective named types.</summary>
 /// <param name="xml">Document using either projected declaration.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<f:alias><t:first/></f:alias>", NativeSchemaOutcome.Valid)]
 [InlineData("<f:alias><f:first/></f:alias>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:wild><f:unknown/></t:wild>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:wild><t:first/></t:wild>", NativeSchemaOutcome.Invalid)]
 [InlineData("<t:wild><f:alias><t:first/></f:alias></t:wild>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:wild><f:record label='ok' count='17'/></t:wild>", NativeSchemaOutcome.Valid)]
 [InlineData("<t:wild><f:record count='bad'/></t:wild>", NativeSchemaOutcome.Invalid)]
 [InlineData("<f:record f:count='17'/>", NativeSchemaOutcome.Invalid)]
 public void AssessesReciprocalImportedChoice(string xml, NativeSchemaOutcome expected) =>
     CheckReciprocalChoice(xml, expected);

 private static void CheckReciprocalChoice(string xml, NativeSchemaOutcome expected)
 {
     var closing = xml.IndexOf('>');
     var insertion = xml[closing - 1] == '/' ? closing - 1 : closing;
     var instance = xml.Insert(insertion, " xmlns:t='urn:choice-root' xmlns:f='urn:choice-foreign'");
     CheckClosedCatalog(ReciprocalChoiceRoot, ReciprocalChoiceSource, instance, NativeSchemaOutcome.Valid, expected);
 }

 private const string NestedLaxIdentitySchema = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:lax-identity"
                targetNamespace="urn:lax-identity" elementFormDefault="qualified">
       <xs:element name="root">
         <xs:complexType><xs:sequence>
           <xs:element name="keys"><xs:complexType><xs:sequence>
             <xs:any processContents="lax" maxOccurs="unbounded"/>
           </xs:sequence></xs:complexType></xs:element>
           <xs:element name="lookup" type="xs:string" minOccurs="0" maxOccurs="unbounded"/>
         </xs:sequence></xs:complexType>
         <xs:key name="ids"><xs:selector xpath=".//t:keys/t:a/*/t:b|.//t:keys/t:a/*/*/t:b|.//t:keys/t:a/*/t:b"/>
           <xs:field xpath="@id"/></xs:key>
         <xs:keyref name="refs" refer="t:ids"><xs:selector xpath=".//t:lookup|./t:lookup|./t:lookup"/>
           <xs:field xpath="."/></xs:keyref>
       </xs:element>
       <xs:element name="b"><xs:complexType>
         <xs:sequence><xs:element ref="t:b" minOccurs="0"/></xs:sequence>
         <xs:attribute name="id" type="xs:string"/>
       </xs:complexType></xs:element>
     </xs:schema>
     """;

 /// <summary>Checks key values, union deduplication and lax recursive declaration lookup.</summary>
 /// <param name="keys">Content captured by the lax wildcard.</param>
 /// <param name="references">String reference elements after the wildcard owner.</param>
 /// <param name="expected">Expected assessment result.</param>
 [Theory]
 [InlineData("<a><a><b id='x'><b id='y'/></b></a></a>", "<lookup>x</lookup><lookup>y</lookup>", NativeSchemaOutcome.Valid)]
 [InlineData("<a><a><b id='x'/></a></a>", "<lookup>x</lookup><lookup>x</lookup>", NativeSchemaOutcome.Valid)]
 [InlineData("<a/>", "", NativeSchemaOutcome.Valid)]
 [InlineData("<a/>", "<lookup>x</lookup>", NativeSchemaOutcome.Invalid)]
 [InlineData("<a><a><b id='x'><b id='x'/></b></a></a>", "", NativeSchemaOutcome.Invalid)]
 [InlineData("<a><a><b/></a></a>", "", NativeSchemaOutcome.Invalid)]
 [InlineData("<a><a><b xmlns='urn:foreign' id='x'/></a></a>", "<lookup>x</lookup>", NativeSchemaOutcome.Invalid)]
 [InlineData("<a><lookup>x</lookup></a>", "", NativeSchemaOutcome.Unsupported)]
 public void AssessesNestedLaxIdentity(string keys, string references, NativeSchemaOutcome expected) =>
     CheckClosedCatalog(NestedLaxIdentitySchema, null,
         $"<root xmlns='urn:lax-identity'><keys>{keys}</keys>{references}</root>",
         NativeSchemaOutcome.Valid, expected);

 /// <summary>Checks refusal of a selector outside the bounded child-path grammar.</summary>
 [Fact]
 public void RefusesNestedLaxIdentityInteriorDescendantStep()
 {
     var source = NestedLaxIdentitySchema.Replace("t:a/*/t:b", "t:a//t:b", StringComparison.Ordinal);
     CheckClosedCatalog(source, null, "<root/>", NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
 }

}
