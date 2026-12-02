// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Verifies bounded strict suffix validation through both owned native facades.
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
//                      | Charles Korthout | 0.2   | 02-12-2026     | Assess the unchanged open010 pair through both facades                                  |
//                      | Charles Korthout | 0.3   | 02-12-2026     | Assess the unchanged open011 and open012 fixtures through both facades                   |
//                      | Charles Korthout | 0.4   | 02-12-2026     | Verify mixed text and suffix matching in the open013 fixture                           |
//                      | Charles Korthout | 0.5   | 02-12-2026     | Verify the unchanged open007 interleave fixtures through both facades                 |
//                      | Charles Korthout | 0.6   | 02-12-2026     | Verify the unchanged named interleave fixture through both facades                       |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Checks bounded strict suffix validation and original typed reads through both facades.</summary>
public sealed class NativeStrictSuffixConsumerTests
{
    /// <summary>Gets authored original inputs through both owned facades.</summary><returns>Case payload and facade selector.</returns>
    public static IEnumerable<object[]> Cases(){using var p=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","StrictSuffix","cases.json")));foreach(var r in p.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data];}
    /// <summary>Assesses unchanged upstream open-content instances through both facades.</summary>
    /// <param name="schemaName">The upstream fixture schema name.</param>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the positive upstream instance.</param>
    [Theory]
    [InlineData("open010", false, true)]
    [InlineData("open010", false, false)]
    [InlineData("open010", true, true)]
    [InlineData("open010", true, false)]
    [InlineData("open011", false, true)]
    [InlineData("open011", false, false)]
    [InlineData("open011", true, true)]
    [InlineData("open011", true, false)]
    [InlineData("open012", false, true)]
    [InlineData("open012", false, false)]
    [InlineData("open012", true, true)]
    [InlineData("open012", true, false)]
    [InlineData("open013", false, true)]
    [InlineData("open013", false, false)]
    [InlineData("open013", true, true)]
    [InlineData("open013", true, false)]
    [InlineData("open007", false, true)]
    [InlineData("open007", false, false)]
    [InlineData("open007", true, true)]
    [InlineData("open007", true, false)]
    [InlineData("s3_4_1v03", false, true)]
    [InlineData("s3_4_1v03", false, false)]
    [InlineData("s3_4_1v03", true, true)]
    [InlineData("s3_4_1v03", true, false)]
    public void FrozenOpenContent(string schemaName, bool data, bool valid)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix");
        var schema = File.ReadAllText(Path.Combine(path, schemaName + ".xsd"));
        var instanceName = schemaName == "open011" ? "open010" : schemaName;
        var mixed = schemaName == "open013";
        var interleave = schemaName == "open007";
        var namedInterleave = schemaName == "s3_4_1v03";
        var suffix = namedInterleave ? ".xml" : valid || mixed ? ".v1.xml" : ".n1.xml";
        var xml = File.ReadAllText(Path.Combine(path, instanceName + suffix));
        if (namedInterleave && !valid) xml = xml.Replace("<p>", "<p>text", StringComparison.Ordinal);
        if (mixed && !valid) xml = xml.Replace("http://open.com/", "urn:outside", StringComparison.Ordinal);
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var expected = valid ? "Valid" : "Invalid";
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(schema, options);
            Assert.Equal("Valid", compiled.Outcome.ToString());
            using var session = Assert.IsType<NativeSchemaNodeDataSession>(compiled.Value);
            var result = session.Assess(xml, context);
            Assert.Equal(expected, result.Outcome.ToString());
            using var document = result.Value;
            if (valid && namedInterleave)
            {
                Assert.Equal("1", Assert.Single(document!.ReadElementItems([0, 0])).StringValue);
                Assert.True(XNode.DeepEquals(XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root,
                    XDocument.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace).Root));
            }
            else if (valid && interleave)
            {
                Assert.Equal("", Assert.Single(document!.ReadElementItems([0])).StringValue);
                Assert.Equal("", Assert.Single(document.ReadElementItems([13])).StringValue);
                Assert.True(XNode.DeepEquals(XElement.Parse(xml, LoadOptions.PreserveWhitespace),
                    XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && mixed)
            {
                var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
                Assert.Equal(original.Value, Assert.Single(document!.ReadElementItems([])).StringValue);
                Assert.True(XNode.DeepEquals(original, XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && schemaName != "open012")
            {
                Assert.Equal("1", Assert.Single(document!.ReadElementItems([0])).StringValue);
                Assert.Equal("1", Assert.Single(document.ReadElementItems([1])).StringValue);
            }
            else if (valid) Assert.NotNull(document);
            else Assert.Null(document);
        }
        else
        {
            var compiled = NativeSchemaSession.Create(schema, options);
            Assert.Equal("Valid", compiled.Outcome.ToString());
            using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
            var result = session.Assess(xml, context);
            Assert.Equal(expected, result.Outcome.ToString());
            using var document = result.Value;
            if (valid && namedInterleave)
            {
                Assert.Equal("1", Assert.Single(document!.ReadScalarItems(0)).StringValue);
                Assert.True(XNode.DeepEquals(XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root,
                    XDocument.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace).Root));
            }
            else if (valid && interleave)
            {
                Assert.Equal(14, document!.ScalarCount);
                Assert.True(XNode.DeepEquals(XElement.Parse(xml, LoadOptions.PreserveWhitespace),
                    XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && mixed)
            {
                var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
                Assert.Equal(original.Value, Assert.Single(document!.ReadRootItems()).StringValue);
                Assert.True(XNode.DeepEquals(original, XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && schemaName != "open012")
            {
                Assert.Equal("1", Assert.Single(document!.ReadScalarItems(0)).StringValue);
                Assert.Equal("1", Assert.Single(document.ReadScalarItems(1)).StringValue);
            }
            else if (valid) Assert.NotNull(document);
            else Assert.Null(document);
        }
    }

    private static string Text(NativeScalarValue v)=>v.Kind switch{NativeScalarKind.Duration or NativeScalarKind.YearMonthDuration or NativeScalarKind.DayTimeDuration=>v.DurationMonths.ToString(CultureInfo.InvariantCulture)+":"+v.DurationSeconds.ToInvariantString(1024),NativeScalarKind.Float=>FloatingText(v.FloatValue),NativeScalarKind.Double=>FloatingText(v.DoubleValue),NativeScalarKind.Integer=>v.IntegerValue.ToString(CultureInfo.InvariantCulture),NativeScalarKind.Decimal=>v.DecimalValue.ToInvariantString(1024),NativeScalarKind.Boolean=>v.BooleanValue?"true":"false",NativeScalarKind.GYear or NativeScalarKind.GYearMonth or NativeScalarKind.GMonth or NativeScalarKind.GMonthDay or NativeScalarKind.GDay=>v.GregorianValue,NativeScalarKind.Date=>DateText(v),NativeScalarKind.DateTime or NativeScalarKind.Time or NativeScalarKind.DateTimeStamp=>v.CalendarValue.ToInvariantString(1024),NativeScalarKind.AnyUri=>v.UriValue,NativeScalarKind.QName=>"{"+v.QNameValue.NamespaceUri+"}"+v.QNameValue.LocalName,NativeScalarKind.HexBinary or NativeScalarKind.Base64Binary=>Convert.ToHexString(v.BinaryValue.AsSpan()),_=>v.StringValue};
    private static string FloatingText(double number)=>double.IsNaN(number)?"NaN":double.IsPositiveInfinity(number)?"INF":double.IsNegativeInfinity(number)?"-INF":number==0?(BitConverter.DoubleToInt64Bits(number)<0?"-0":"0"):number.ToString("R",CultureInfo.InvariantCulture);
    private static string FloatingText(float number)=>float.IsNaN(number)?"NaN":float.IsPositiveInfinity(number)?"INF":float.IsNegativeInfinity(number)?"-INF":number==0?(BitConverter.SingleToInt32Bits(number)<0?"-0":"0"):number.ToString("R",CultureInfo.InvariantCulture);
    private static string DateText(NativeScalarValue v){var d=v.DateValue;var z=d.TimezoneOffsetMinutes;return d.Year.ToString("D4",CultureInfo.InvariantCulture)+"-"+d.Month.ToString("D2",CultureInfo.InvariantCulture)+"-"+d.Day.ToString("D2",CultureInfo.InvariantCulture)+(z is null?"":z==0?"Z":(z<0?"-":"+")+(Math.Abs(z.Value)/60).ToString("D2",CultureInfo.InvariantCulture)+":"+(Math.Abs(z.Value)%60).ToString("D2",CultureInfo.InvariantCulture));}
    private static void Check(ImmutableArray<NativeScalarValue> values,JsonElement read){var expected=read.GetProperty("expected").EnumerateArray().Select(v=>v.GetString()).ToArray();Assert.Equal(expected.Length,values.Length);if(expected.Length==0)return;Assert.All(values,v=>Assert.Equal(read.GetProperty("kind").GetString(),v.Kind.ToString()));Assert.Equal(expected,values.Select(Text));}
    /// <summary>Complete bounded assessment precedes original reads and export.</summary>
    /// <param name="id">Stable contract.</param><param name="json">Original payload.</param><param name="data">Facade selector.</param>
    [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data)
    {
        using var p=JsonDocument.Parse(json);var r=p.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("compile").GetString();var outcome=r.GetProperty("outcome").GetString();var options=new NativeSchemaSessionOptions(r.TryGetProperty("digits",out var digits)?digits.GetInt32():256,r.TryGetProperty("scale",out var scale)?scale.GetInt32():256,r.GetProperty("maxString").GetInt32(),65536,2,256,16,256,1024);var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,0);string exported;
        if(data){var c=NativeSchemaNodeDataSession.Create(schema,options);Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;foreach(var expected in r.GetProperty("nilStates").EnumerateArray())Assert.Equal(expected.GetProperty("nilled").GetBoolean(),d.IsNilled(expected.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray()));foreach(var read in r.GetProperty("reads").EnumerateArray()){var path=read.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray();Check(read.GetProperty("target").GetString()=="attribute"?d.ReadAttributeItems(path,read.GetProperty("namespace").GetString()!,read.GetProperty("name").GetString()!):d.ReadElementItems(path),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        else{var c=NativeSchemaSession.Create(schema,options);Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;Assert.Equal(r.GetProperty("rootNilled").GetBoolean(),d.IsRootNilled);Assert.Equal(r.GetProperty("rootScalar").GetBoolean(),d.HasRootScalar);if(r.TryGetProperty("attributeCount",out var count))Assert.Equal(count.GetInt32(),d.AttributeCount+d.DescendantAttributeCount);foreach(var read in r.GetProperty("reads").EnumerateArray()){if(read.TryGetProperty("nodeDataOnly",out var only)&&only.GetBoolean())continue;var root=read.GetProperty("path").GetArrayLength()==0;var index=read.GetProperty("index").GetInt32();Check(read.GetProperty("target").GetString()=="attribute"?(root?d.ReadAttributeItems(index):d.ReadDescendantAttributeItems(index)):(root?d.ReadRootItems():d.ReadScalarItems(index)),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        Assert.True(XNode.DeepEquals(XElement.Parse(xml,LoadOptions.PreserveWhitespace),XElement.Parse(exported,LoadOptions.PreserveWhitespace)),id+":XML");
    }
}
