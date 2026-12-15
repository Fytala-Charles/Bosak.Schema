// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Verifies bounded conditional-inclusion version boundaries through both native facades.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 28-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 14-12-2026     | Verify empty availability lists through both compilation routes and facades.            |
//                      | Charles Korthout | 0.3   | 14-12-2026     | Exercise required attribute comparisons after conditional inclusion.                     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Checks bounded version-condition filtering and original typed reads through both facades.</summary>
public sealed class NativeConditionalInclusionConsumerTests
{
    /// <summary>Gets authored original inputs through both owned facades.</summary><returns>Case payload and facade selector.</returns>
    public static IEnumerable<object[]> Cases(){using var p=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","ConditionalInclusion","cases.json")));foreach(var r in p.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data];}
    private static string Text(NativeScalarValue v)=>v.Kind switch{NativeScalarKind.Duration or NativeScalarKind.YearMonthDuration or NativeScalarKind.DayTimeDuration=>v.DurationMonths.ToString(CultureInfo.InvariantCulture)+":"+v.DurationSeconds.ToInvariantString(1024),NativeScalarKind.Float=>FloatingText(v.FloatValue),NativeScalarKind.Double=>FloatingText(v.DoubleValue),NativeScalarKind.Integer=>v.IntegerValue.ToString(CultureInfo.InvariantCulture),NativeScalarKind.Decimal=>v.DecimalValue.ToInvariantString(1024),NativeScalarKind.Boolean=>v.BooleanValue?"true":"false",NativeScalarKind.GYear or NativeScalarKind.GYearMonth or NativeScalarKind.GMonth or NativeScalarKind.GMonthDay or NativeScalarKind.GDay=>v.GregorianValue,NativeScalarKind.Date=>DateText(v),NativeScalarKind.DateTime or NativeScalarKind.Time or NativeScalarKind.DateTimeStamp=>v.CalendarValue.ToInvariantString(1024),NativeScalarKind.AnyUri=>v.UriValue,NativeScalarKind.QName=>"{"+v.QNameValue.NamespaceUri+"}"+v.QNameValue.LocalName,NativeScalarKind.HexBinary or NativeScalarKind.Base64Binary=>Convert.ToHexString(v.BinaryValue.AsSpan()),_=>v.StringValue};
    private static string FloatingText(double number)=>double.IsNaN(number)?"NaN":double.IsPositiveInfinity(number)?"INF":double.IsNegativeInfinity(number)?"-INF":number==0?(BitConverter.DoubleToInt64Bits(number)<0?"-0":"0"):number.ToString("R",CultureInfo.InvariantCulture);
    private static string FloatingText(float number)=>float.IsNaN(number)?"NaN":float.IsPositiveInfinity(number)?"INF":float.IsNegativeInfinity(number)?"-INF":number==0?(BitConverter.SingleToInt32Bits(number)<0?"-0":"0"):number.ToString("R",CultureInfo.InvariantCulture);
    private static string DateText(NativeScalarValue v){var d=v.DateValue;var z=d.TimezoneOffsetMinutes;return d.Year.ToString("D4",CultureInfo.InvariantCulture)+"-"+d.Month.ToString("D2",CultureInfo.InvariantCulture)+"-"+d.Day.ToString("D2",CultureInfo.InvariantCulture)+(z is null?"":z==0?"Z":(z<0?"-":"+")+(Math.Abs(z.Value)/60).ToString("D2",CultureInfo.InvariantCulture)+":"+(Math.Abs(z.Value)%60).ToString("D2",CultureInfo.InvariantCulture));}
    private static void Check(ImmutableArray<NativeScalarValue> values,JsonElement read){var expected=read.GetProperty("expected").EnumerateArray().Select(v=>v.GetString()).ToArray();Assert.Equal(expected.Length,values.Length);if(expected.Length==0)return;Assert.All(values,v=>Assert.Equal(read.GetProperty("kind").GetString(),v.Kind.ToString()));Assert.Equal(expected,values.Select(Text));}
    /// <summary>Complete bounded assessment precedes original reads and export.</summary>
    /// <param name="id">Stable contract.</param><param name="json">Original payload.</param><param name="data">Facade selector.</param>
    [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data)
    {
        using var p=JsonDocument.Parse(json);var r=p.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("compile").GetString();var outcome=r.GetProperty("outcome").GetString();var options=new NativeSchemaSessionOptions(r.TryGetProperty("digits",out var digits)?digits.GetInt32():256,r.TryGetProperty("scale",out var scale)?scale.GetInt32():256,r.GetProperty("maxString").GetInt32(),65536,2,256,16,256,1024);Dictionary<string,string>? catalog=r.TryGetProperty("catalog",out var catalogRows)?catalogRows.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!):null;var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,0);string exported;
        if(data){var c=(catalog is null?NativeSchemaNodeDataSession.Create(schema,options):NativeSchemaNodeDataSession.Create(schema,catalog,options));Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;foreach(var expected in r.GetProperty("nilStates").EnumerateArray())Assert.Equal(expected.GetProperty("nilled").GetBoolean(),d.IsNilled(expected.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray()));foreach(var read in r.GetProperty("reads").EnumerateArray()){var path=read.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray();Check(read.GetProperty("target").GetString()=="attribute"?d.ReadAttributeItems(path,read.GetProperty("namespace").GetString()!,read.GetProperty("name").GetString()!):d.ReadElementItems(path),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        else{var c=(catalog is null?NativeSchemaSession.Create(schema,options):NativeSchemaSession.Create(schema,catalog,options));Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;Assert.Equal(r.GetProperty("rootNilled").GetBoolean(),d.IsRootNilled);Assert.Equal(r.GetProperty("rootScalar").GetBoolean(),d.HasRootScalar);if(r.TryGetProperty("attributeCount",out var count))Assert.Equal(count.GetInt32(),d.AttributeCount+d.DescendantAttributeCount);foreach(var read in r.GetProperty("reads").EnumerateArray()){if(read.TryGetProperty("nodeDataOnly",out var only)&&only.GetBoolean())continue;var root=read.GetProperty("path").GetArrayLength()==0;var index=read.GetProperty("index").GetInt32();Check(read.GetProperty("target").GetString()=="attribute"?(root?d.ReadAttributeItems(index):d.ReadDescendantAttributeItems(index)):(root?d.ReadRootItems():d.ReadScalarItems(index)),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        Assert.True(XNode.DeepEquals(XElement.Parse(xml,LoadOptions.PreserveWhitespace),XElement.Parse(exported,LoadOptions.PreserveWhitespace)),id+":XML");
    }

    /// <summary>Assesses retention and exclusion for empty availability lists.</summary>
    /// <param name="condition">Version conditions on the probe element.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("vc:typeAvailable=''", "Valid")]
    [InlineData("vc:facetAvailable=' &#9; '", "Valid")]
    [InlineData("vc:typeUnavailable=''", "Invalid")]
    [InlineData("vc:facetUnavailable=' &#10; '", "Invalid")]
    [InlineData("vc:typeAvailable='' vc:minVersion='1.2'", "Invalid")]
    [InlineData("vc:facetUnavailable='' vc:minVersion='1.1'", "Invalid")]
    public void EmptyAvailabilityList(string condition, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:vc="http://www.w3.org/2007/XMLSchema-versioning">
              <xs:element name="keep" type="xs:string"/>
              <xs:element name="probe" type="xs:string" {condition}/>
            </xs:schema>
            """;
        const string schemaUri = "https://example.test/availability.xsd";
        const string xml = "<probe>text</probe>";
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [schemaUri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        foreach (var useCatalog in new[] { false, true })
        {
            var scalar = useCatalog ? NativeSchemaSession.Create(schemaUri, catalog, options) : NativeSchemaSession.Create(schema, options);
            var node = useCatalog ? NativeSchemaNodeDataSession.Create(schemaUri, catalog, options) : NativeSchemaNodeDataSession.Create(schema, options);
            Assert.Equal("Valid", scalar.Outcome.ToString());
            Assert.Equal("Valid", node.Outcome.ToString());
            using var scalarSession = scalar.Value!;
            using var nodeSession = node.Value!;
            var scalarResult = scalarSession.Assess(xml, context);
            var nodeResult = nodeSession.Assess(xml, context);
            using var scalarDocument = scalarResult.Value;
            using var nodeDocument = nodeResult.Value;
            Assert.Equal(expected, scalarResult.Outcome.ToString());
            Assert.Equal(expected, nodeResult.Outcome.ToString());
        }
    }

    /// <summary>Checks required attribute comparisons after version filtering on both facades.</summary>
    /// <param name="test">Assertion expression.</param>
    /// <param name="attributes">Instance attributes.</param>
    /// <param name="expected">Expected assessment or compilation refusal.</param>
    [Theory]
    [InlineData("@x > 300", "x='304'", "Valid")]
    [InlineData("@x > 300", "x='204'", "Invalid")]
    [InlineData("@x > 300", "x='300' y='301'", "Invalid")]
    [InlineData("@x > 300", "x=' 3.01e2 ' y='bad'", "Valid")]
    [InlineData("@x > 300", "x='bad'", "Invalid")]
    [InlineData("@x > 300", "x='NaN'", "Invalid")]
    [InlineData("@x > 300", "y='304'", "Invalid")]
    [InlineData("@x>0", "x='.01'", "Valid")]
    [InlineData("@y > 300", "x='304' y='304'", "Unsupported")]
    [InlineData("@x >= 300", "x='300'", "Unsupported")]
    [InlineData("@x > 1000000", "x='304'", "Unsupported")]
    public void RequiredAttributeComparison(string test, string attributes, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:vc="http://www.w3.org/2007/XMLSchema-versioning">
              <xs:element name="temp" vc:typeAvailable="">
                <xs:complexType>
                  <xs:sequence vc:facetAvailable=""/>
                  <xs:attribute name="x" use="required"/>
                  <xs:attribute name="y" use="optional"/>
                  <xs:assert test="{test}" vc:minVersion="1.1" vc:facetAvailable=""/>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        const string schemaUri = "https://example.test/comparison.xsd";
        var xml = $"<temp {attributes}/>";
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [schemaUri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        foreach (var useCatalog in new[] { false, true })
        {
            var scalar = useCatalog ? NativeSchemaSession.Create(schemaUri, catalog, options) : NativeSchemaSession.Create(schema, options);
            var node = useCatalog ? NativeSchemaNodeDataSession.Create(schemaUri, catalog, options) : NativeSchemaNodeDataSession.Create(schema, options);
            if (expected == "Unsupported")
            {
                Assert.Equal(expected, scalar.Outcome.ToString());
                Assert.Equal(expected, node.Outcome.ToString());
                continue;
            }
            Assert.Equal("Valid", scalar.Outcome.ToString());
            Assert.Equal("Valid", node.Outcome.ToString());
            using var scalarSession = scalar.Value!;
            using var nodeSession = node.Value!;
            var scalarResult = scalarSession.Assess(xml, context);
            var nodeResult = nodeSession.Assess(xml, context);
            using var scalarDocument = scalarResult.Value;
            using var nodeDocument = nodeResult.Value;
            Assert.Equal(expected, scalarResult.Outcome.ToString());
            Assert.Equal(expected, nodeResult.Outcome.ToString());
        }
    }
}
