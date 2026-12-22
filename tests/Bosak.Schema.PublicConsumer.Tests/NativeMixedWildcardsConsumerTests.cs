// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 November 2026
// PURPOSE              : Verifies mixed aggregates and independent strict wildcard values through both facades.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 15-12-2026     | Check repeated mixed lax extensions, typed reads and wildcard attribution.               |
//                      | Charles Korthout | 0.3   | 22-12-2026     | Verify mixed wildcard minima, competing names and capacity limits.                       |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Checks strict wildcard validity, original values and refusal before publication.</summary>
public sealed class NativeMixedWildcardsConsumerTests
{
    private const string MixedSeriesSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:orders" targetNamespace="urn:orders">
          <xs:element name="orders"><xs:complexType><xs:sequence>
            <xs:element name="item" type="t:item" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:complexType name="item"><xs:sequence>
            <xs:element name="address" type="t:base" maxOccurs="unbounded">
              <xs:alternative test="@region = 'us'" type="t:us"/>
              <xs:alternative test="@region = 'ca'" type="t:ca"/>
            </xs:element>
          </xs:sequence></xs:complexType>
          <xs:complexType name="base" mixed="true">
            <xs:sequence><xs:any processContents="lax" minOccurs="0" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="role"><xs:simpleType><xs:restriction base="xs:string">
              <xs:enumeration value="home"/><xs:enumeration value="work"/>
            </xs:restriction></xs:simpleType></xs:attribute>
            <xs:attribute name="region" type="t:region"/>
          </xs:complexType>
          <xs:simpleType name="region"><xs:restriction base="xs:string">
            <xs:enumeration value="us"/><xs:enumeration value="ca"/>
          </xs:restriction></xs:simpleType>
          <xs:complexType name="us" mixed="true"><xs:complexContent><xs:extension base="t:base">
            <xs:sequence><xs:element name="state" type="xs:string"/><xs:element name="zip" type="xs:int"/></xs:sequence>
          </xs:extension></xs:complexContent></xs:complexType>
          <xs:complexType name="ca" mixed="true"><xs:complexContent><xs:extension base="t:base">
            <xs:sequence><xs:element name="province" type="xs:string"/><xs:element name="postal">
              <xs:simpleType><xs:restriction base="xs:string"><xs:pattern value="([A-Z]\d){3}"/></xs:restriction></xs:simpleType>
            </xs:element></xs:sequence>
          </xs:extension></xs:complexContent></xs:complexType>
          <xs:element name="known" type="xs:int"/>
        </xs:schema>
        """;

    /// <summary>Checks competing particles, inherited attributes and repeated mixed alternatives.</summary>
    /// <param name="addresses">Item content assessed on both compilation routes and facades.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<address>text<unknown/></address>", NativeSchemaOutcome.Valid)]
    [InlineData("<address><t:known>123</t:known></address>", NativeSchemaOutcome.Valid)]
    [InlineData("<address><t:known>bad</t:known></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us'><t:known>bad</t:known><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us'><state/><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us'><zip>other</zip><state/><zip>1</zip></address>", NativeSchemaOutcome.Valid)]
    [InlineData("<address region='us'><state/><extra/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us'><state/><zip>1</zip><extra/></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us'><state/><zip>2147483648</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='ca'><province/><postal>123</postal></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='ca'><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us' role='other'><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='unknown'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='us'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address region='ca'><province/><postal>M1V4K9</postal></address><address region='us'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<address><a/><a/><a/><a/></address>", NativeSchemaOutcome.Valid)]
    [InlineData("<address><a/><a/><a/><a/><a/></address>", NativeSchemaOutcome.Unsupported)]
    [InlineData("<address/><address/><address/><address/><address/>", NativeSchemaOutcome.Unsupported)]
    [InlineData("<address xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='t:us'/>", NativeSchemaOutcome.Unsupported)]
    [InlineData("", NativeSchemaOutcome.Invalid)]
    public void MixedLaxSeries(string addresses, NativeSchemaOutcome expected) =>
        CheckMixedSeries(MixedSeriesSchema, $"<item>{addresses}</item>", expected);

    /// <summary>Checks declaration selection and original positions across two item owners.</summary>
    [Fact]
    public void MixedLaxSeriesReads() =>
        CheckMixedSeries(MixedSeriesSchema, """
            <item><address region="us" role="work">A<extra>X</extra>B<state>TX</state><zip>007</zip></address></item>
            <item><address region="ca" role="home"><province>ON</province><postal>M1V4K9</postal></address></item>
            """, NativeSchemaOutcome.Valid, checkValues: true);

    /// <summary>Checks wildcard attribution before a mixed extension becomes eligible.</summary>
    /// <param name="bounds">Wildcard occurrence attributes.</param>
    /// <param name="address">One local address.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("", "<address>text</address>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<address><street/></address>", NativeSchemaOutcome.Valid)]
    [InlineData("", "<address><street/><city/></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<address region='us'><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<address region='us'><state/><state/><zip>1</zip></address>", NativeSchemaOutcome.Valid)]
    [InlineData("", "<address region='us'><t:known>bad</t:known><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<address region='ca'><x/><province/><postal>M1V4K9</postal></address>", NativeSchemaOutcome.Valid)]
    [InlineData("minOccurs='2' maxOccurs='2'", "<address region='us'><x/><state/><zip>1</zip></address>", NativeSchemaOutcome.Invalid)]
    [InlineData("minOccurs='2' maxOccurs='2'", "<address region='us'><x/><state/><state/><zip>1</zip></address>", NativeSchemaOutcome.Valid)]
    [InlineData("minOccurs='4' maxOccurs='unbounded'", "<address><x/><x/><x/><x/></address>", NativeSchemaOutcome.Valid)]
    [InlineData("minOccurs='4' maxOccurs='unbounded'", "<address><x/><x/><x/><x/><x/></address>", NativeSchemaOutcome.Unsupported)]
    public void RequiredMixedPrefix(string bounds, string address, NativeSchemaOutcome expected) =>
        CheckMixedSeries(MixedSeriesSchema.Replace("minOccurs=\"0\" maxOccurs=\"unbounded\"", bounds, StringComparison.Ordinal),
            $"<item>{address}</item>", expected);

    /// <summary>Checks finite wildcard bounds before the required extension begins.</summary>
    /// <param name="prefix">Elements consumed by the base wildcard.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<x/>", NativeSchemaOutcome.Valid)]
    [InlineData("<x/><y/>", NativeSchemaOutcome.Invalid)]
    public void MixedLaxSeriesFinitePrefix(string prefix, NativeSchemaOutcome expected) =>
        CheckMixedSeries(MixedSeriesSchema.Replace("minOccurs=\"0\" maxOccurs=\"unbounded\"",
            "minOccurs=\"0\" maxOccurs=\"1\"", StringComparison.Ordinal),
            $"<item><address region='us'>{prefix}<state/><zip>1</zip></address></item>", expected);

    /// <summary>Counts all selected mixed values across repeated owners against the native limit.</summary>
    [Fact]
    public void MixedLaxSeriesAggregateLimit()
    {
        const string address = "<address region='us'><state/><zip>1</zip></address>";
        var item = $"<item>{address}{address}{address}</item>";
        CheckMixedSeries(MixedSeriesSchema, item + item, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Verifies refusal of unsupported selector and content shapes.</summary>
    /// <param name="before">Original schema fragment.</param>
    /// <param name="after">Replacement outside the bounded profile.</param>
    [Theory]
    [InlineData("@region", "@other")]
    [InlineData("@region = 'us'", "contains(@region,'us')")]
    [InlineData("type=\"t:us\"", "type=\"t:base\"")]
    [InlineData("processContents=\"lax\"", "processContents=\"skip\"")]
    [InlineData("minOccurs=\"0\"", "minOccurs=\"5\"")]
    [InlineData("minOccurs=\"0\" maxOccurs=\"unbounded\"", "minOccurs=\"2\" maxOccurs=\"1\"")]
    public void MixedLaxSeriesRefusal(string before, string after) =>
        CheckMixedSeries(MixedSeriesSchema.Replace(before, after, StringComparison.Ordinal), "", null);

    private static void CheckMixedSeries(string schema, string items, NativeSchemaOutcome? expected, bool checkValues = false)
    {
        const string uri = "https://example.test/orders.xsd";
        var sources = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<t:orders xmlns:t='urn:orders'>{items}</t:orders>";
        foreach (var catalog in new[] { false, true })
        {
            var scalar = catalog ? NativeSchemaSession.Create(uri, sources, options) : NativeSchemaSession.Create(schema, options);
            var data = catalog ? NativeSchemaNodeDataSession.Create(uri, sources, options) : NativeSchemaNodeDataSession.Create(schema, options);
            using var session = scalar.Value;
            using var nodeSession = data.Value;
            var compile = expected is null ? NativeSchemaOutcome.Unsupported : NativeSchemaOutcome.Valid;
            Assert.Equal(compile, scalar.Outcome);
            Assert.Equal(compile, data.Outcome);
            if (expected is null) continue;
            var assessed = session!.Assess(xml, context);
            var node = nodeSession!.Assess(xml, context);
            using var document = assessed.Value;
            using var tree = node.Value;
            Assert.Equal(expected, assessed.Outcome);
            Assert.Equal(expected, node.Outcome);
            if (expected != NativeSchemaOutcome.Valid) continue;
            var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
            Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml(), LoadOptions.PreserveWhitespace)));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(tree!.ExportXml(), LoadOptions.PreserveWhitespace)));
            if (!checkValues) continue;
            Assert.Equal("AXBTX007", Assert.Single(document.ReadScalarItems(0)).StringValue);
            Assert.Equal("X", Assert.Single(tree.ReadElementItems([0, 0, 0])).StringValue);
            Assert.Equal(7, Assert.Single(document.ReadScalarItems(3)).IntegerValue);
            Assert.Equal(7, Assert.Single(tree.ReadElementItems([0, 0, 2])).IntegerValue);
            Assert.Equal("M1V4K9", Assert.Single(document.ReadScalarItems(6)).StringValue);
            Assert.Equal("M1V4K9", Assert.Single(tree.ReadElementItems([1, 0, 1])).StringValue);
            Assert.Equal("work", Assert.Single(document.ReadDescendantAttributeItems(0)).StringValue);
            Assert.Equal("home", Assert.Single(tree.ReadAttributeItems([1, 0], "", "role")).StringValue);
            Assert.Equal("ca", Assert.Single(tree.ReadAttributeItems([1, 0], "", "region")).StringValue);
        }
    }

    /// <summary>Gets authored original inputs through both owned facades.</summary><returns>Case payload and facade selector.</returns>
    public static IEnumerable<object[]> Cases(){using var p=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","MixedWildcards","cases.json")));foreach(var r in p.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data];}
    private static string Text(NativeScalarValue v)=>v.Kind switch{NativeScalarKind.Integer=>v.IntegerValue.ToString(CultureInfo.InvariantCulture),NativeScalarKind.Decimal=>v.DecimalValue.ToInvariantString(1024),NativeScalarKind.Boolean=>v.BooleanValue?"true":"false",NativeScalarKind.Date=>v.DateValue.Year.ToString(CultureInfo.InvariantCulture)+"-"+v.DateValue.Month.ToString("D2",CultureInfo.InvariantCulture)+"-"+v.DateValue.Day.ToString("D2",CultureInfo.InvariantCulture)+(v.DateValue.TimezoneOffsetMinutes==0?"Z":""),NativeScalarKind.HexBinary=>Convert.ToHexString(v.BinaryValue.AsSpan()),_=>v.StringValue};
    private static void Check(ImmutableArray<NativeScalarValue> values,JsonElement read){var expected=read.GetProperty("expected").EnumerateArray().Select(v=>v.GetString()).ToArray();Assert.Equal(expected.Length,values.Length);if(expected.Length==0)return;Assert.All(values,v=>Assert.Equal(read.GetProperty("kind").GetString(),v.Kind.ToString()));Assert.Equal(expected,values.Select(Text));}
    /// <summary>Complete bounded assessment precedes original reads and export.</summary>
    /// <param name="id">Stable contract.</param><param name="json">Original payload.</param><param name="data">Facade selector.</param>
    [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data)
    {
        using var p=JsonDocument.Parse(json);var r=p.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("compile").GetString();var outcome=r.GetProperty("outcome").GetString();var options=new NativeSchemaSessionOptions(256,256,r.GetProperty("maxString").GetInt32(),65536,2,256,16,256,1024);var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,0);string exported;
        if(data){var c=NativeSchemaNodeDataSession.Create(schema,options);Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;if(r.GetProperty("rootScalar").GetBoolean())Assert.Equal(r.GetProperty("rootValue").GetString(),d.ReadElement([]).StringValue);foreach(var read in r.GetProperty("reads").EnumerateArray()){var path=read.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray();Check(read.GetProperty("target").GetString()=="attribute"?d.ReadAttributeItems(path,read.GetProperty("namespace").GetString()!,read.GetProperty("name").GetString()!):d.ReadElementItems(path),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        else{var c=NativeSchemaSession.Create(schema,options);Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;Assert.Equal(r.GetProperty("rootScalar").GetBoolean(),d.HasRootScalar);if(d.HasRootScalar)Assert.Equal(r.GetProperty("rootValue").GetString(),d.ReadRootScalar().StringValue);if(r.TryGetProperty("attributeCount",out var count))Assert.Equal(count.GetInt32(),d.AttributeCount+d.DescendantAttributeCount);foreach(var read in r.GetProperty("reads").EnumerateArray()){if(read.TryGetProperty("nodeDataOnly",out var only)&&only.GetBoolean())continue;var root=read.GetProperty("path").GetArrayLength()==0;var index=read.GetProperty("index").GetInt32();Check(read.GetProperty("target").GetString()=="attribute"?(root?d.ReadAttributeItems(index):d.ReadDescendantAttributeItems(index)):(root?d.ReadRootItems():d.ReadScalarItems(index)),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        Assert.True(XNode.DeepEquals(XElement.Parse(xml,LoadOptions.PreserveWhitespace),XElement.Parse(exported,LoadOptions.PreserveWhitespace)),id+":XML");
    }
}
