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
//                      | Charles Korthout | 0.7   | 10-12-2026     | Verify the suffix boundary for named all groups                                           |
//                      | Charles Korthout | 0.8   | 10-12-2026     | Verify overlapping lax suffix attribution and declaration lookup                        |
//                      | Charles Korthout | 0.9   | 10-12-2026     | Verify wildcard placement and attribution in named all interleave.                      |
//                      | Charles Korthout | 0.10  | 10-12-2026     | Verify nested interleaved extension and child facts through both facades.                |
//                      | Charles Korthout | 0.11  | 10-12-2026     | Verify closed restriction under its nested owner through both facades.                   |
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
    /// <summary>Assesses an interleaved extension declared on a singleton local sequence member.</summary>
    /// <param name="children">Children of the local member.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<z>3</z><extra>leaf</extra><y>2</y><x>1</x>", "Valid")]
    [InlineData("<z>3</z><extra>leaf</extra><y>2</y>", "Invalid")]
    [InlineData("<z>bad</z><extra>leaf</extra><y>2</y><x>1</x>", "Invalid")]
    [InlineData("<z>3</z><extra><unexpected/></extra><y>2</y><x>1</x>", "Unsupported")]
    public void NestedInterleavedAllExtension(string children, string expected)
        => AssertNestedDerivedAll(children, expected, restriction: false);

    /// <summary>Assesses the closed content of a nested restriction of an interleaved all group.</summary>
    /// <param name="children">Children of the local member.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<y>2</y><x>1</x>", "Valid")]
    [InlineData("<y>2</y><extra>leaf</extra><x>1</x>", "Invalid")]
    [InlineData("<x>1</x><y>2</y><extra>leaf</extra>", "Invalid")]
    [InlineData("<x>1</x><x>2</x><y>2</y>", "Invalid")]
    [InlineData("<y>2</y>", "Invalid")]
    [InlineData("<y>2</y><x>bad</x>", "Invalid")]
    public void NestedClosedAllRestriction(string children, string expected)
        => AssertNestedDerivedAll(children, expected, restriction: true);

    private static void AssertNestedDerivedAll(string children, string expected, bool restriction)
    {
        const string interleavedExtension = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base">
                <xs:openContent mode="suffix"><xs:any processContents="lax"/></xs:openContent>
                <xs:all><xs:element name="x" type="xs:integer"/><xs:element name="y" type="xs:integer"/></xs:all>
              </xs:complexType>
              <xs:complexType name="Derived">
                <xs:complexContent><xs:extension base="Base">
                  <xs:openContent mode="interleave"><xs:any processContents="lax"/></xs:openContent>
                  <xs:all><xs:element name="z" type="xs:integer"/></xs:all>
                </xs:extension></xs:complexContent>
              </xs:complexType>
              <xs:element name="root">
                <xs:complexType><xs:sequence><xs:element name="local" type="Derived"/></xs:sequence></xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var schema = restriction
            ? interleavedExtension
                .Replace("""<xs:openContent mode="interleave"><xs:any processContents="lax"/></xs:openContent>""", "", StringComparison.Ordinal)
                .Replace("mode=\"suffix\"", "mode=\"interleave\"", StringComparison.Ordinal)
                .Replace("xs:extension", "xs:restriction", StringComparison.Ordinal)
                .Replace("""<xs:element name="z" type="xs:integer"/>""",
                    """<xs:element name="x" type="xs:integer"/><xs:element name="y" type="xs:integer"/>""",
                    StringComparison.Ordinal)
            : interleavedExtension;
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<root><local>{children}</local></root>";
        var compiled = NativeSchemaSession.Create(schema, options);
        var dataCompiled = NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal("Valid", compiled.Outcome.ToString());
        Assert.Equal("Valid", dataCompiled.Outcome.ToString());
        using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(dataCompiled.Value);
        var assessed = session.Assess(xml, context);
        var dataAssessed = dataSession.Assess(xml, context);
        using var document = assessed.Value;
        using var dataDocument = dataAssessed.Value;
        Assert.Equal(expected, assessed.Outcome.ToString());
        Assert.Equal(expected, dataAssessed.Outcome.ToString());
        if (expected == "Valid")
        {
            var original = XElement.Parse(xml);
            Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml())));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml())));
            Assert.Equal(restriction ? 2 : 3, Assert.Single(dataDocument.ReadElementItems([0, 0])).IntegerValue);
            Assert.Equal(1, Assert.Single(dataDocument.ReadElementItems([0, restriction ? 1 : 3])).IntegerValue);
            if (!restriction)
                Assert.Equal("leaf", Assert.Single(dataDocument.ReadElementItems([0, 1])).StringValue);
        }
    }

    /// <summary>Checks the boundary between required all members and a lax suffix.</summary>
    /// <param name="children">Children of the instance root.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="wildcardNamespace">The namespace constraint on the lax suffix.</param>
    [Theory]
    [InlineData("<y>2</y><x>1</x>", "Valid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><t:extra/><t:known>3</t:known>", "Valid", "urn:open-all")]
    [InlineData("<x>1</x><t:extra/><y>2</y>", "Invalid", "urn:open-all")]
    [InlineData("<t:extra/><x>1</x><y>2</y>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><t:extra/>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><x>3</x>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><t:extra/><x>3</x>", "Invalid", "urn:open-all")]
    [InlineData("<x>bad</x><y>2</y><t:extra/>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><t:known>bad</t:known>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><extra/>", "Invalid", "urn:open-all")]
    [InlineData("<y>2</y><x>1</x><x>untyped</x><y>untyped</y>", "Valid", "##any")]
    [InlineData("<x>1</x><x>2</x><y>3</y>", "Invalid", "##any")]
    [InlineData("<t:extra/><x>1</x><y>2</y>", "Invalid", "##any")]
    [InlineData("<x>bad</x><y>2</y><x>1</x>", "Invalid", "##any")]
    [InlineData("<x>1</x><y>2</y><x>untyped</x><t:known>3</t:known>", "Valid", "##any")]
    [InlineData("<x>1</x><y>2</y><x>untyped</x><t:known>bad</t:known>", "Invalid", "##any")]
    [InlineData("<t:x>1</t:x><t:y>2</t:y><t:x>true</t:x>", "Valid", "qualified")]
    [InlineData("<t:x>1</t:x><t:y>2</t:y><t:x>3</t:x>", "Invalid", "qualified")]
    public void NamedOpenAllSuffix(string children, string expected, string wildcardNamespace)
        => AssertNamedOpenAll(children, expected, wildcardNamespace, """ mode="suffix" """);

    /// <summary>Checks the priority of unused all members over interleaved lax content.</summary>
    /// <param name="children">Children of the instance root.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="wildcardNamespace">The namespace constraint on the lax wildcard.</param>
    /// <param name="explicitMode">Whether to specify interleave explicitly.</param>
    [Theory]
    [InlineData("<t:extra/><y>2</y><t:known>3</t:known><x>1</x><t:end/>", "Valid", "urn:open-all", true)]
    [InlineData("<y>2</y><extra/><x>1</x>", "Valid", "##any", false)]
    [InlineData("<x>1</x><x>untyped</x><y>2</y>", "Valid", "##any", true)]
    [InlineData("<x>1</x><t:extra/>", "Invalid", "##any", true)]
    [InlineData("<x>1</x><extra/><y>2</y>", "Invalid", "urn:open-all", true)]
    [InlineData("<x>1</x><t:known>bad</t:known><y>2</y>", "Invalid", "##any", true)]
    [InlineData("<t:x>1</t:x><t:x>true</t:x><t:y>2</t:y>", "Valid", "qualified", true)]
    [InlineData("<t:x>1</t:x><t:x>3</t:x><t:y>2</t:y>", "Invalid", "qualified", true)]
    [InlineData("<t:x>true</t:x><t:x>1</t:x><t:y>2</t:y>", "Invalid", "qualified", true)]
    public void NamedOpenAllInterleave(string children, string expected, string wildcardNamespace, bool explicitMode)
        => AssertNamedOpenAll(children, expected, wildcardNamespace, explicitMode ? """ mode="interleave" """ : "");

    private static void AssertNamedOpenAll(string children, string expected, string wildcardNamespace, string modeAttribute)
    {
        var qualified = wildcardNamespace == "qualified";
        var wildcard = qualified ? "##any" : wildcardNamespace;
        var form = qualified ? "qualified" : "unqualified";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:open-all"
                       targetNamespace="urn:open-all" elementFormDefault="{form}">
              <xs:complexType name="OpenAll">
                <xs:openContent{modeAttribute}>
                  <xs:any namespace="{wildcard}" processContents="lax"/>
                </xs:openContent>
                <xs:all>
                  <xs:element name="x" type="xs:integer"/>
                  <xs:element name="y" type="xs:integer"/>
                </xs:all>
              </xs:complexType>
              <xs:element name="root" type="t:OpenAll"/>
              <xs:element name="known" type="xs:integer"/>
              <xs:element name="x" type="xs:boolean"/>
            </xs:schema>
            """;
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<t:root xmlns:t=\"urn:open-all\">{children}</t:root>";
        var compiled = NativeSchemaSession.Create(schema, options);
        var dataCompiled = NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal("Valid", compiled.Outcome.ToString());
        Assert.Equal("Valid", dataCompiled.Outcome.ToString());
        using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(dataCompiled.Value);
        var result = session.Assess(xml, context);
        var dataResult = dataSession.Assess(xml, context);
        using var document = result.Value;
        using var dataDocument = dataResult.Value;
        Assert.Equal(expected, result.Outcome.ToString());
        Assert.Equal(expected, dataResult.Outcome.ToString());
        if (expected == "Valid")
        {
            var original = XElement.Parse(xml);
            Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml())));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml())));
        }
    }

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
