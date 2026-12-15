// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Verifies mixed original aggregate strings and independently typed children.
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
//                      | Charles Korthout | 0.3   | 07-12-2026     | Verify text, empty content and rejection of element children on both facades.            |
//                      | Charles Korthout | 0.4   | 07-12-2026     | Verify exact fixed text and excluded augmentation under mixed overrides.                 |
//                      | Charles Korthout | 0.5   | 07-12-2026     | Verify group-level optionality and ordered singleton children.                           |
//                      | Charles Korthout | 0.6   | 07-12-2026     | Verify exact supplied text on fixed optional mixed sequence roots.                       |
//                      | Charles Korthout | 0.7   | 07-12-2026     | Verify fixed value reads, detached export and reassessment in both facades.              |
//                      | Charles Korthout | 0.8   | 08-12-2026     | Qualify default application on empty optional mixed validation roots.                    |
//                      | Charles Korthout | 0.9   | 14-12-2026     | Check finite mixed type alternatives, typed reads, fallback and refusal boundaries.      |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies mixed sequence content through both owned public facades.</summary>
public sealed class NativeMixedSequencesConsumerTests
{
 private const string AlternativeSchema = """
     <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:titles" targetNamespace="urn:titles">
       <xs:element name="root"><xs:complexType><xs:sequence>
         <xs:element name="title" type="t:base" maxOccurs="5">
           <xs:alternative test="@type='text'" type="t:text"/>
           <xs:alternative test="@type='number'" type="t:number"/>
           <xs:alternative test="@type='mixed'" type="t:both"/>
           <xs:alternative type="t:base"/>
         </xs:element>
       </xs:sequence></xs:complexType></xs:element>
       <xs:complexType name="base" mixed="true"><xs:attribute name="type" type="xs:anySimpleType"/></xs:complexType>
       <xs:complexType name="text"><xs:simpleContent><xs:restriction base="t:base">
         <xs:simpleType><xs:restriction base="xs:string"/></xs:simpleType>
       </xs:restriction></xs:simpleContent></xs:complexType>
       <xs:complexType name="number"><xs:simpleContent><xs:restriction base="t:base">
         <xs:simpleType><xs:restriction base="xs:integer"/></xs:simpleType>
       </xs:restriction></xs:simpleContent></xs:complexType>
       <xs:complexType name="both"><xs:simpleContent><xs:restriction base="t:base">
         <xs:simpleType><xs:union memberTypes="xs:integer xs:string"/></xs:simpleType>
       </xs:restriction></xs:simpleContent></xs:complexType>
     </xs:schema>
     """;

 /// <summary>Checks per-occurrence selection and inherited selector attributes through both public facades.</summary>
 /// <param name="children">Input title elements in document order.</param>
 /// <param name="expected">Expected assessment outcome.</param>
 /// <param name="kinds">Expected string or integer values in document order.</param>
 [Theory]
 [InlineData("<title type='text'>007</title><title type='number'>007</title><title type='mixed'>42</title><title type='mixed'>D413</title><title>news</title>", NativeSchemaOutcome.Valid, "SIISS")]
 [InlineData("<title type='other'>007</title><title type=' number '>7</title>", NativeSchemaOutcome.Valid, "SS")]
 [InlineData("<title type='number'>1.2</title>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title type='number'/>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title type='text'>ok</title><title type='number'>bad</title>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title><x/></title>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title type='mixed'><x/></title>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title extra='no'/>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title/><title/><title/><title/><title/><title/>", NativeSchemaOutcome.Invalid, "")]
 [InlineData("<title xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='t:base'/>", NativeSchemaOutcome.Unsupported, "")]
 public void MixedAlternativeValues(string children, NativeSchemaOutcome expected, string kinds)
 {
  CheckMixedAlternatives(AlternativeSchema, children, expected, kinds);
 }

 /// <summary>Verifies first-match ordering when two branches have identical tests.</summary>
 [Fact]
 public void MixedAlternativeFirstMatch()
 {
  CheckMixedAlternatives(AlternativeSchema.Replace("@type='number'", "@type='text'", StringComparison.Ordinal),
      "<title type='text'>noninteger</title>", NativeSchemaOutcome.Valid, "S");
 }

 /// <summary>Checks that unsupported tables refuse compilation.</summary>
 /// <param name="source">Original input fragment.</param>
 /// <param name="replacement">Out-of-profile replacement.</param>
 [Theory]
 [InlineData("maxOccurs=\"5\"", "maxOccurs=\"unbounded\"")]
 [InlineData("@type='text'", "@other='text'")]
 [InlineData("xs:integer xs:string", "xs:string xs:integer")]
 [InlineData("alternative type=\"t:base\"", "alternative type=\"t:text\"")]
 [InlineData("restriction base=\"t:base\"", "restriction base=\"t:number\"")]
 public void MixedAlternativeRefusal(string source, string replacement)
 {
  CheckMixedAlternatives(AlternativeSchema.Replace(source, replacement, StringComparison.Ordinal), "", null, "");
 }

 private static void CheckMixedAlternatives(string schema, string children, NativeSchemaOutcome? expected, string kinds)
 {
  const string uri = "https://example.test/titles.xsd";
  var sources = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
  var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var xml = $"<t:root xmlns:t='urn:titles'>{children}</t:root>";
  foreach (var catalog in new[] { false, true })
  {
   var scalar = catalog ? NativeSchemaSession.Create(uri, sources, options) : NativeSchemaSession.Create(schema, options);
   var data = catalog ? NativeSchemaNodeDataSession.Create(uri, sources, options) : NativeSchemaNodeDataSession.Create(schema, options);
   using var session = scalar.Value;
   using var dataSession = data.Value;
   var compile = expected is null ? NativeSchemaOutcome.Unsupported : NativeSchemaOutcome.Valid;
   Assert.Equal(compile, scalar.Outcome);
   Assert.Equal(compile, data.Outcome);
   if (expected is null) continue;
   var assessed = session!.Assess(xml, context);
   var node = dataSession!.Assess(xml, context);
   using var document = assessed.Value;
   using var tree = node.Value;
   Assert.Equal(expected, assessed.Outcome);
   Assert.Equal(expected, node.Outcome);
   if (expected != NativeSchemaOutcome.Valid) continue;
   var original = XElement.Parse(xml);
   Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml())));
   Assert.True(XNode.DeepEquals(original, XElement.Parse(tree!.ExportXml())));
   var attributeIndex = 0;
   foreach (var (element, index) in original.Elements().Select((element, index) => (element, index)))
   {
    foreach (var value in new[] { Assert.Single(document.ReadScalarItems(index)), Assert.Single(tree.ReadElementItems([index])) })
    {
     if (kinds[index] == 'I')
     {
      Assert.Equal(NativeScalarKind.Integer, value.Kind);
      Assert.Equal(System.Numerics.BigInteger.Parse(element.Value, CultureInfo.InvariantCulture), value.IntegerValue);
     }
     else Assert.Equal(element.Value, value.StringValue);
    }
    if (element.Attribute("type") is { } selector)
    {
     Assert.Equal(selector.Value, Assert.Single(document.ReadDescendantAttributeItems(attributeIndex++)).StringValue);
     Assert.Equal(selector.Value, Assert.Single(tree.ReadAttributeItems([index], "", "type")).StringValue);
    }
   }
  }
 }

 /// <summary>Validates text and empty content against a named mixed type with no particles.</summary>
 /// <param name="xml">The instance XML.</param>
 /// <param name="expected">The expected assessment outcome.</param>
 /// <param name="text">The original character value for valid instances.</param>
 [Theory]
 [InlineData("<root>alpha <![CDATA[beta]]></root>", NativeSchemaOutcome.Valid, "alpha beta")]
 [InlineData("<root/>", NativeSchemaOutcome.Valid, "")]
 [InlineData("<root>alpha <child/> beta</root>", NativeSchemaOutcome.Invalid, null)]
 public void ParticleFreeNamedMixed(string xml, NativeSchemaOutcome expected, string? text)
 {
  const string schema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root" type="Text"/>
        <xs:complexType name="Text" mixed="true"/>
      </xs:schema>
      """;
  AssessMixedRoot(schema, xml, expected, text);
 }

 /// <summary>Checks fixed character content under a named mixed override from anyType.</summary>
 /// <param name="content">The supplied root content.</param>
 /// <param name="expected">The expected assessment outcome.</param>
 /// <param name="text">The original character value for valid instances.</param>
 [Theory]
 [InlineData("alpha <![CDATA[beta]]>", NativeSchemaOutcome.Valid, "alpha beta")]
 [InlineData("alpha  beta", NativeSchemaOutcome.Invalid, null)]
 [InlineData("alpha <child/>beta", NativeSchemaOutcome.Invalid, null)]
 [InlineData("<!-- no supplied value -->", NativeSchemaOutcome.Unsupported, null)]
 public void ParticleFreeNamedMixedFixedOverride(string content, NativeSchemaOutcome expected, string? text)
 {
  const string schema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root" fixed="alpha beta"/>
        <xs:complexType name="Text" mixed="true"/>
      </xs:schema>
      """;
  var xml = $"""<root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:type="Text">{content}</root>""";
  AssessMixedRoot(schema, xml, expected, text);
 }

 /// <summary>Checks that a mixed sequence is optional as a group.</summary>
 /// <param name="xml">The instance XML.</param>
 /// <param name="expected">The expected assessment outcome.</param>
 /// <param name="text">The character value of a valid root.</param>
 [Theory]
 [InlineData("<root/>", NativeSchemaOutcome.Valid, "")]
 [InlineData("<root>text</root>", NativeSchemaOutcome.Valid, "text")]
 [InlineData("<root>a<e1/>b<e2/>c</root>", NativeSchemaOutcome.Valid, "abc")]
 [InlineData("<root><e1/></root>", NativeSchemaOutcome.Invalid, null)]
 [InlineData("<root><e2/><e1/></root>", NativeSchemaOutcome.Invalid, null)]
 [InlineData("<root><e1/><e2/><e1/><e2/></root>", NativeSchemaOutcome.Invalid, null)]
 public void OptionalMixedSequence(string xml, NativeSchemaOutcome expected, string? text)
 {
  const string schema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root">
          <xs:complexType mixed="true">
            <xs:sequence minOccurs="0">
              <xs:element name="e1"/>
              <xs:element name="e2"/>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:schema>
      """;
  AssessMixedRoot(schema, xml, expected, text);
 }

 /// <summary>Compares supplied characters with a fixed value on an optional mixed sequence.</summary>
 /// <param name="xml">The instance XML.</param>
 /// <param name="expected">The expected assessment outcome.</param>
 /// <param name="text">The original character value for valid instances.</param>
 [Theory]
 [InlineData("<root>a<!-- preserved -->b<![CDATA[c]]></root>", NativeSchemaOutcome.Valid, "abc")]
 [InlineData("<root>abd</root>", NativeSchemaOutcome.Invalid, null)]
 [InlineData("<root> abc </root>", NativeSchemaOutcome.Invalid, null)]
 [InlineData("<root>a<e1/>b<e2/>c</root>", NativeSchemaOutcome.Invalid, null)]
 public void OptionalMixedSequenceFixedValue(string xml, NativeSchemaOutcome expected, string? text)
 {
  AssessMixedRoot(FixedMixedSequenceSchema, xml, expected, text);
 }

 /// <summary>Reads and exports schema-supplied fixed content through both facades.</summary>
 /// <param name="xml">The original instance.</param>
 /// <param name="expectedExport">The expected XML after application of the fixed value.</param>
 [Theory]
 [InlineData("<root/>", "<root>abc</root>")]
 [InlineData("<root><!--keep--><?keep data?></root>", "<root><!--keep--><?keep data?>abc</root>")]
 [InlineData("<root><![CDATA[]]></root>", "<root><![CDATA[]]>abc</root>")]
 public void OptionalMixedSequenceAppliesFixedValue(string xml, string expectedExport) =>
  AssertAppliesMixedValue(FixedMixedSequenceSchema, xml, expectedExport);

 /// <summary>Exports the mixed-root default when character and element children are absent.</summary>
 /// <param name="xml">The original instance.</param>
 /// <param name="expectedExport">The expected XML after application of the default.</param>
 [Theory]
 [InlineData("<root/>", "<root>abc</root>")]
 [InlineData("<root><!--keep--><?keep data?></root>", "<root><!--keep--><?keep data?>abc</root>")]
 [InlineData("<root><![CDATA[]]></root>", "<root><![CDATA[]]>abc</root>")]
 public void OptionalMixedSequenceAppliesDefaultValue(string xml, string expectedExport) =>
  AssertAppliesMixedValue(DefaultMixedSequenceSchema, xml, expectedExport);

 /// <summary>Preserves supplied content and checks particle order under a mixed-root default.</summary>
 /// <param name="xml">The supplied instance.</param>
 /// <param name="expected">The assessment outcome.</param>
 /// <param name="text">The mixed string value for a valid instance.</param>
 [Theory]
 [InlineData("<root>other</root>", NativeSchemaOutcome.Valid, "other")]
 [InlineData("<root> </root>", NativeSchemaOutcome.Valid, " ")]
 [InlineData("<root>before<e1/>between<e2/>after</root>", NativeSchemaOutcome.Valid, "beforebetweenafter")]
 [InlineData("<root><e1/></root>", NativeSchemaOutcome.Invalid, null)]
 [InlineData("<root><e2/><e1/></root>", NativeSchemaOutcome.Invalid, null)]
 public void OptionalMixedSequenceDefaultWithSuppliedContent(string xml, NativeSchemaOutcome expected, string? text) =>
  AssessMixedRoot(DefaultMixedSequenceSchema, xml, expected, text);

 private static void AssertAppliesMixedValue(string schema, string xml, string expectedExport)
 {
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var native = NativeSchemaSession.Create(schema, Options);
  var data = NativeSchemaNodeDataSession.Create(schema, Options);
  Assert.Equal(NativeSchemaOutcome.Valid, native.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
  using var nativeSession = native.Value!;
  using var dataSession = data.Value!;
  var assessedNative = nativeSession.Assess(xml, context);
  var assessedData = dataSession.Assess(xml, context);
  Assert.Equal(NativeSchemaOutcome.Valid, assessedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, assessedData.Outcome);
  using var nativeDocument = assessedNative.Value!;
  using var dataDocument = assessedData.Value!;
  Assert.Equal("abc", nativeDocument.ReadRootScalar().StringValue);
  Assert.Equal("abc", dataDocument.ReadElement([]).StringValue);
  var nativeExport = nativeDocument.ExportXml();
  var dataExport = dataDocument.ExportXml();
  Assert.True(XNode.DeepEquals(XElement.Parse(expectedExport), XElement.Parse(nativeExport)));
  Assert.True(XNode.DeepEquals(XElement.Parse(expectedExport), XElement.Parse(dataExport)));
  var reopenedNative = nativeSession.Assess(nativeExport, context);
  var reopenedData = dataSession.Assess(dataExport, context);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedNative.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, reopenedData.Outcome);
  using var reopenedNativeDocument = reopenedNative.Value!;
  using var reopenedDataDocument = reopenedData.Value!;
  Assert.Equal("abc", reopenedNativeDocument.ReadRootScalar().StringValue);
  Assert.Equal("abc", reopenedDataDocument.ReadElement([]).StringValue);
 }

 private static readonly string DefaultMixedSequenceSchema = FixedMixedSequenceSchema.Replace("fixed=", "default=", StringComparison.Ordinal);

 private const string FixedMixedSequenceSchema = """
      <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
        <xs:element name="root" fixed="abc">
          <xs:complexType mixed="true">
            <xs:sequence minOccurs="0">
              <xs:element name="e1"/>
              <xs:element name="e2"/>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:schema>
      """;

 private static void AssessMixedRoot(string schema, string xml, NativeSchemaOutcome expected, string? text)
 {
  var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
  var native = NativeSchemaSession.Create(schema, Options);
  var data = NativeSchemaNodeDataSession.Create(schema, Options);
  Assert.Equal(NativeSchemaOutcome.Valid, native.Outcome);
  Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
  using var nativeSession = native.Value!;
  using var dataSession = data.Value!;
  var nativeAssessment = nativeSession.Assess(xml, context);
  var dataAssessment = dataSession.Assess(xml, context);
  Assert.Equal(expected, nativeAssessment.Outcome);
  Assert.Equal(expected, dataAssessment.Outcome);
  using var nativeDocument = nativeAssessment.Value;
  using var dataDocument = dataAssessment.Value;
  if (text is null)
  {
   Assert.Null(nativeDocument);
   Assert.Null(dataDocument);
   return;
  }
  Assert.Equal(text, nativeDocument!.ReadRootScalar().StringValue);
  Assert.Equal(text, dataDocument!.ReadElement([]).StringValue);
  Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(nativeDocument.ExportXml())));
  Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(dataDocument.ExportXml())));
 }

 private static NativeSchemaSessionOptions Options=>new(256,256,1024,65536,2,256,1,256,1024);
 /// <summary>Gets original authored nil/empty cases on both facades and three context zones.</summary><returns>Payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","MixedSequences","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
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
  using var d=JsonDocument.Parse(json);var r=d.RootElement;r=NativeMarkupLegacyVerification.Reconcile(r,nameof(NativeMixedSequencesConsumerTests));var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();var values=r.GetProperty("values").EnumerateArray().ToArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);var catalog=r.TryGetProperty("documents",out var inventory)?inventory.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!,StringComparer.Ordinal):null;
  if(data){var c=catalog is null?NativeSchemaNodeDataSession.Create(schema,Options):NativeSchemaNodeDataSession.Create(r.GetProperty("rootUri").GetString()!,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;Assert.Equal(r.GetProperty("isRootNilled").GetBoolean(),document.IsNilled([]));foreach(var v in values){var path=v.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray();Assert.Equal(v.GetProperty("nilled").GetBoolean(),document.IsNilled(path));Value(document.ReadElement(path),v);}Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=catalog is null?NativeSchemaSession.Create(schema,Options):NativeSchemaSession.Create(r.GetProperty("rootUri").GetString()!,catalog,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;Assert.Equal(r.GetProperty("hasRootScalar").GetBoolean(),document.HasRootScalar);Assert.Equal(r.GetProperty("isRootNilled").GetBoolean(),document.IsRootNilled);Assert.Equal(r.GetProperty("scalarCount").GetInt32(),document.ScalarCount);var scalarIndex=0;foreach(var v in values)Value(v.GetProperty("path").GetArrayLength()==0?document.ReadRootScalar():document.ReadScalar(scalarIndex++),v);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }
}
