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
//                      | Charles Korthout | 0.2  | 01-12-2026     | Exercise independent global substitution member assessment                               |
//                      | Charles Korthout | 0.3  | 01-12-2026     | Verify closed sequence substitution and shared occurrence bounds                         |
//                      | Charles Korthout | 0.4  | 01-12-2026     | Verify shared substitution particle identity in choice and all                           |
//                      | Charles Korthout | 0.5  | 01-12-2026     | Verify separate substitution and restricted instance type controls                       |
//                      | Charles Korthout | 0.6  | 01-12-2026     | Test schema block defaults, source agreement and local atomic overrides                  |
//                      | Charles Korthout | 0.7  | 01-12-2026     | Verify direct restriction member facets and block filtering                              |
//                      | Charles Korthout | 0.8   | 02-12-2026     | Verify transitive member restrictions through both catalog facades                       |
//                      | Charles Korthout | 0.9   | 02-12-2026     | Verify affiliation closure and target-head blocking                                      |
//                      | Charles Korthout | 0.10  | 02-12-2026     | Verify multiple heads, order, and converging substitution paths                          |
//                      | Charles Korthout | 0.11  | 02-12-2026     | Verify inline member restrictions, blocking, and inherited facets                       |
//                      | Charles Korthout | 0.12  | 02-12-2026     | Distinguish final affiliation exclusions from particle blocking                           |
//                      | Charles Korthout | 0.13  | 02-12-2026     | Verify integer-family substitution for decimal heads                                     |
//                      | Charles Korthout | 0.14  | 02-12-2026     | Verify schema-wide blocking and declaration override precedence                          |
//                      | Charles Korthout | 0.15  | 02-12-2026     | Verify empty affiliation lists and ordinary type selection                               |
//                      | Charles Korthout | 0.16  | 02-12-2026     | Verify list restriction ancestry and substitution item transport                        |
//                      | Charles Korthout | 0.17  | 02-12-2026     | Verify union restriction ancestry and selected atomic values                            |
//                      | Charles Korthout | 0.18  | 02-12-2026     | Verify unfaceted union membership and facet boundaries                                |
//                      | Charles Korthout | 0.19  | 02-12-2026     | Verify explicit substitution controls on list and union heads                           |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Verifies global element references through both owned facades.</summary>
public sealed class NativeGlobalElementReferencesConsumerTests
{
 private static NativeSchemaSessionOptions Options=>new(256,256,16384,65536,2,256,1,256,1024);
 /// <summary>Gets reference cases across facades and context timezones.</summary><returns>Authored payloads.</returns>
 public static IEnumerable<object[]> Cases(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","GlobalElementReferences","case-plan.json")));foreach(var r in d.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})foreach(int zone in new[]{-840,0,840})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data,zone];}
 private static void Value(NativeScalarValue value,JsonElement row)
 {
  Assert.Equal(row.GetProperty("kind").GetString(),value.Kind.ToString());var expected=row.GetProperty("value").GetString();
  switch(value.Kind){case NativeScalarKind.Decimal:Assert.Equal(expected,value.DecimalValue.ToInvariantString(1024));break;case NativeScalarKind.String:Assert.Equal(expected,value.StringValue);break;case NativeScalarKind.Boolean:Assert.Equal(expected=="true",value.BooleanValue);break;case NativeScalarKind.Integer:Assert.Equal(expected,value.IntegerValue.ToString(CultureInfo.InvariantCulture));break;case NativeScalarKind.Date:Assert.Equal(2000,value.DateValue.Year);Assert.Equal(1,value.DateValue.Month);Assert.Equal(2,value.DateValue.Day);Assert.Equal(0,value.DateValue.TimezoneOffsetMinutes);break;default:Assert.Fail("Unexpected scalar kind.");break;}
 }
 /// <summary>Checks compilation, assessment and original scalar values.</summary><param name="id">Case.</param><param name="json">Payload.</param><param name="data">Facade.</param><param name="zone">Context timezone.</param>
 [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data,int zone)
 {
  using var d=JsonDocument.Parse(json);var r=d.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("proposedCompile").GetString();var outcome=r.GetProperty("proposedAssessment").GetString();var values=r.GetProperty("values").EnumerateArray().ToArray();var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,zone);
  if(data){var c=NativeSchemaNodeDataSession.Create(schema,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;foreach(var v in values)Value(document.ReadElement(v.GetProperty("path").EnumerateArray().Select(x=>x.GetInt32()).ToImmutableArray()),v);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
  else{var c=NativeSchemaSession.Create(schema,Options);Assert.True(compile==c.Outcome.ToString(),id+":compile:"+c.Outcome+":"+JsonSerializer.Serialize(c.Diagnostics));using var s=c.Value;if(s is null)return;var a=s.Assess(xml,context);Assert.True(outcome==a.Outcome.ToString(),id+":assessment:"+a.Outcome);using var document=a.Value;if(document is null)return;var root=r.GetProperty("hasRootScalar").GetBoolean();Assert.Equal(root,document.HasRootScalar);Assert.Equal(root?0:values.Length,document.ScalarCount);for(int i=0;i<values.Length;i++)Value(root?document.ReadRootScalar():document.ReadScalar(i),values[i]);Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(document.ExportXml())));}
 }

    private const string MemberSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="member" substitutionGroup="head"/>
          <xs:element name="head" type="xs:boolean" fixed="true" abstract="true"/>
        </xs:schema>
        """;

    /// <summary>Assesses the member under its own name and the head's declared simple type.</summary>
    /// <param name="xml">Original element to assess.</param>
    /// <param name="outcome">Expected assessment.</param>
    [Theory]
    [InlineData("<member>false</member>", NativeSchemaOutcome.Valid)]
    [InlineData("<member>text</member>", NativeSchemaOutcome.Invalid)]
    [InlineData("<head>true</head>", NativeSchemaOutcome.Invalid)]
    public void MemberUsesHeadTypeAndOwnDeclaration(string xml, NativeSchemaOutcome outcome)
    {
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(MemberSchema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(MemberSchema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            Assert.Equal(NativeScalarKind.Boolean, scalarDocument.ReadRootScalar().Kind);
            Assert.Equal(NativeScalarKind.Boolean, dataDocument.ReadElement([]).Kind);
            Assert.False(scalarDocument.ReadRootScalar().BooleanValue);
            Assert.False(dataDocument.ReadElement([]).BooleanValue);
        }
        else
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
    }

    /// <summary>Checks missing heads, head reference admission and competing sequence names.</summary>
    /// <param name="extra">Root declaration using a head particle, when present.</param>
    /// <param name="headExists">Whether the closed schema provides the head.</param>
    /// <param name="outcome">Expected schema compilation result.</param>
    [Theory]
    [InlineData("", false, NativeSchemaOutcome.Invalid)]
    [InlineData("<xs:element name='r'><xs:complexType><xs:sequence><xs:element ref='head'/></xs:sequence></xs:complexType></xs:element>", true, NativeSchemaOutcome.Valid)]
    [InlineData("<xs:element name='r'><xs:complexType><xs:sequence><xs:element ref='head' minOccurs='0'/><xs:element ref='member'/></xs:sequence></xs:complexType></xs:element>", true, NativeSchemaOutcome.Unsupported)]
    public void MemberAffiliationBoundaries(string extra, bool headExists, NativeSchemaOutcome outcome)
    {
        var schema = MemberSchema.Replace("</xs:schema>", extra + "</xs:schema>", StringComparison.Ordinal);
        if (!headExists)
            schema = schema.Replace("substitutionGroup=\"head\"", "substitutionGroup=\"missing\"", StringComparison.Ordinal);
        var scalar = NativeSchemaSession.Create(schema, Options);
        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(outcome, scalar.Outcome);
        Assert.Equal(outcome, data.Outcome);
        using var scalarSession = scalar.Value;
        using var dataSession = data.Value;
        Assert.Equal(outcome == NativeSchemaOutcome.Valid, scalarSession is not null);
        Assert.Equal(outcome == NativeSchemaOutcome.Valid, dataSession is not null);
    }

    /// <summary>Checks head and member occurrences and the matched declaration's fixed value.</summary>
    /// <param name="children">Original child XML.</param>
    /// <param name="outcome">Expected assessment.</param>
    [Theory]
    [InlineData("<member>false</member><head>true</head>", NativeSchemaOutcome.Valid)]
    [InlineData("<member>false</member><head>true</head><member>false</member>", NativeSchemaOutcome.Invalid)]
    [InlineData("<member>true</member>", NativeSchemaOutcome.Invalid)]
    [InlineData("<head>false</head>", NativeSchemaOutcome.Invalid)]
    [InlineData("<other>false</other>", NativeSchemaOutcome.Invalid)]
    public void SequenceReferencesMatchDirectMembers(string children, NativeSchemaOutcome outcome)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="head" type="xs:boolean" fixed="true"/>
              <xs:element name="member" type="xs:boolean" substitutionGroup="head" fixed="false"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head" maxOccurs="2"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = "<r>" + children + "</r>";
        var scalar = NativeSchemaSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            Assert.Equal(2, scalarDocument.ScalarCount);
            Assert.False(scalarDocument.ReadScalar(0).BooleanValue);
            Assert.True(scalarDocument.ReadScalar(1).BooleanValue);
            Assert.False(dataDocument.ReadElement([0]).BooleanValue);
            Assert.True(dataDocument.ReadElement([1]).BooleanValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(dataDocument.ExportXml())));
        }
        else
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
    }

    /// <summary>Checks member substitution under existing choice and all cardinality rules.</summary>
    /// <param name="all">Selects all instead of choice.</param>
    /// <param name="children">Original child XML.</param>
    /// <param name="outcome">Expected assessment.</param>
    [Theory]
    [InlineData(true, "<other>true</other><member>false</member>", NativeSchemaOutcome.Valid)]
    [InlineData(true, "<member>false</member><head>true</head><other>true</other>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, "<other>true</other>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, "<member>true</member><other>true</other>", NativeSchemaOutcome.Invalid)]
    [InlineData(false, "<head>true</head><member>false</member>", NativeSchemaOutcome.Valid)]
    [InlineData(false, "<member>false</member><other>true</other>", NativeSchemaOutcome.Invalid)]
    [InlineData(false, "<member>false</member><head>true</head><member>false</member>", NativeSchemaOutcome.Invalid)]
    public void ChoiceAndAllTrackTheMatchedParticle(bool all, string children, NativeSchemaOutcome outcome)
    {
        var compositor = all ? "all" : "choice";
        var maximum = all ? 1 : 2;
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="head" type="xs:boolean" fixed="true"/>
              <xs:element name="member" type="xs:boolean" substitutionGroup="head" fixed="false"/>
              <xs:element name="r"><xs:complexType><xs:{compositor}>
                <xs:element ref="head" maxOccurs="{maximum}"/>
                <xs:element name="other" type="xs:boolean"/>
              </xs:{compositor}></xs:complexType></xs:element>
            </xs:schema>
            """;
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = "<r>" + children + "</r>";
        var scalar = NativeSchemaSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            Assert.Equal(2, scalarDocument.ScalarCount);
            Assert.True(scalarDocument.ReadScalar(0).BooleanValue);
            Assert.False(scalarDocument.ReadScalar(1).BooleanValue);
            Assert.True(dataDocument.ReadElement([0]).BooleanValue);
            Assert.False(dataDocument.ReadElement([1]).BooleanValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(dataDocument.ExportXml())));
        }
        else
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
    }

    /// <summary>Rejects two particles that can both attribute the same original member name.</summary>
    /// <param name="compositor">Choice or all.</param>
    [Theory]
    [InlineData("choice")]
    [InlineData("all")]
    public void ChoiceAndAllRejectCompetingSubstitutionNames(string compositor)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="head" type="xs:boolean"/>
              <xs:element name="member" type="xs:boolean" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:{compositor}>
                <xs:element ref="head"/>
                <xs:element ref="member"/>
              </xs:{compositor}></xs:complexType></xs:element>
            </xs:schema>
            """;
        var scalar = NativeSchemaSession.Create(schema, Options);
        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, data.Outcome);
        Assert.Null(scalar.Value);
        Assert.Null(data.Value);
    }
    private const string Xsi = "http://www.w3.org/2001/XMLSchema-instance";
    private const string Xsd = "http://www.w3.org/2001/XMLSchema";

    /// <summary>Checks block flags on the canonical global declaration through both facades.</summary>
    /// <param name="block">Original block lexical value.</param>
    /// <param name="instance">Original instance.</param>
    /// <param name="outcome">Expected assessment.</param>
    [Theory]
    [InlineData("substitution", "<r><member>x</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("substitution", "<member>x</member>", NativeSchemaOutcome.Valid)]
    [InlineData("restriction", "<r><member>x</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData(" restriction  substitution ", "<r><member>x</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("substitution", "<r><head xmlns:xsi='" + Xsi + "' xsi:type='D'>x</head></r>", NativeSchemaOutcome.Valid)]
    [InlineData("extension", "<r><head xmlns:xsi='" + Xsi + "' xsi:type='D'>x</head></r>", NativeSchemaOutcome.Valid)]
    [InlineData("restriction", "<r><head xmlns:xsi='" + Xsi + "' xsi:type='D'>x</head></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("#all", "<head xmlns:xsi='" + Xsi + "' xmlns:xs='" + Xsd + "' xsi:type='xs:string'>x</head>", NativeSchemaOutcome.Valid)]
    [InlineData("#all", "<head xmlns:xsi='" + Xsi + "' xsi:type='D'>x</head>", NativeSchemaOutcome.Invalid)]
    public void GlobalBlockControlsParticleAndTypeSubstitution(string block, string instance, NativeSchemaOutcome outcome)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="D"><xs:restriction base="xs:string">
                <xs:pattern value="x"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="xs:string" block="{block}"/>
              <xs:element name="member" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(instance, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(instance, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var nested = XElement.Parse(instance).HasElements;
            Assert.Equal("x", (nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar()).StringValue);
            Assert.Equal("x", dataDocument.ReadElement(nested ? [0] : []).StringValue);
        }
        else
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
    }

    /// <summary>Checks the syntax and supported declaration boundary for block.</summary>
    /// <param name="schema">Schema to compile.</param>
    /// <param name="outcome">Expected compile classification.</param>
    [Theory]
    [InlineData("<xs:schema xmlns:xs='" + Xsd + "'><xs:element name='r' type='xs:string' block='#all restriction'/></xs:schema>", NativeSchemaOutcome.Invalid)]
    [InlineData("<xs:schema xmlns:xs='" + Xsd + "'><xs:element name='r' type='xs:anyType' block='#all'/></xs:schema>", NativeSchemaOutcome.Valid)]
    public void GlobalBlockGrammarAndScope(string schema, NativeSchemaOutcome outcome)
    {
        var scalar = NativeSchemaSession.Create(schema, Options);
        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(outcome, scalar.Outcome);
        Assert.Equal(outcome, data.Outcome);
        using var scalarSession = scalar.Value;
        using var dataSession = data.Value;
    }
    /// <summary>Applies an include's agreed default and declaration override through both catalog facades.</summary>
    /// <param name="includedDefault">Block default in the included schema document.</param>
    /// <param name="explicitEmpty">Whether the head clears the inherited block.</param>
    /// <param name="compile">Expected compilation.</param>
    /// <param name="assessment">Expected assessment if compilation succeeds.</param>
    [Theory]
    [InlineData(" substitution ", false, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Invalid)]
    [InlineData("substitution", true, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Valid)]
    [InlineData("", false, NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported)]
    public void CatalogBlockDefaultsAndExplicitEmptyOverride(string includedDefault, bool explicitEmpty,
        NativeSchemaOutcome compile, NativeSchemaOutcome assessment)
    {
        const string rootUri = "https://example.test/root.xsd";
        const string root = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="substitution">
              <xs:include schemaLocation="members.xsd"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var explicitBlock = explicitEmpty ? " block=''" : "";
        var included = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="{includedDefault}">
              <xs:element name="head" type="xs:string"{explicitBlock}/>
              <xs:element name="member" substitutionGroup="head"/>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [rootUri] = root,
            ["https://example.test/members.xsd"] = included
        };

        var scalar = NativeSchemaSession.Create(rootUri, catalog, Options);
        using var scalarSession = scalar.Value;
        Assert.Equal(compile, scalar.Outcome);
        var data = NativeSchemaNodeDataSession.Create(rootUri, catalog, Options);
        using var dataSession = data.Value;
        Assert.Equal(compile, data.Outcome);
        if (compile == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarSession);
            Assert.NotNull(dataSession);
            const string xml = "<r><member>x</member></r>";
            var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
            var scalarResult = scalarSession.Assess(xml, context);
            using var scalarDocument = scalarResult.Value;
            var dataResult = dataSession.Assess(xml, context);
            using var dataDocument = dataResult.Value;
            Assert.Equal(assessment, scalarResult.Outcome);
            Assert.Equal(assessment, dataResult.Outcome);
        }
        else
        {
            Assert.Null(scalarSession);
            Assert.Null(dataSession);
        }
    }

    /// <summary>Preserves the local atomic declaration's explicit restricted override control.</summary>
    /// <param name="localBlock">Explicit local block attribute value.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("", NativeSchemaOutcome.Valid)]
    [InlineData("restriction", NativeSchemaOutcome.Invalid)]
    public void LocalAtomicBlockControlsRestrictedOverride(string localBlock, NativeSchemaOutcome expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="substitution">
              <xs:simpleType name="D"><xs:restriction base="xs:string">
                <xs:pattern value="x"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element name="local" type="xs:string" block="{localBlock}"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string xml = "<r><local xmlns:xsi='" + Xsi + "' xsi:type='D'>x</local></r>";
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(expected, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(expected, dataResult.Outcome);
    }

    /// <summary>Admits a restriction default on a schema declaring only a string element.</summary>
    [Fact]
    public void RestrictionBlockDefaultAllowsSchemaCompilation()
    {
        const string schema = "<xs:schema xmlns:xs='" + Xsd + "' blockDefault='restriction'><xs:element name='r' type='xs:string'/></xs:schema>";
        var scalar = NativeSchemaSession.Create(schema, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        using var dataSession = data.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
    }

    /// <summary>Checks direct restriction substitution and independent member validation.</summary>
    /// <param name="compositor">Supported reference compositor.</param>
    /// <param name="block">Block setting on the head declaration.</param>
    /// <param name="xml">Original instance.</param>
    /// <param name="outcome">Expected assessment.</param>
    [Theory]
    [InlineData("sequence", "", "<r><small>5</small></r>", NativeSchemaOutcome.Valid)]
    [InlineData("all", "", "<r><small>5</small></r>", NativeSchemaOutcome.Valid)]
    [InlineData("choice", "", "<r><small>5</small></r>", NativeSchemaOutcome.Valid)]
    [InlineData("sequence", "", "<r><small>6</small></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("all", "restriction", "<r><small>5</small></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("choice", "restriction", "<r><same>6</same></r>", NativeSchemaOutcome.Valid)]
    [InlineData("sequence", "restriction", "<small>5</small>", NativeSchemaOutcome.Valid)]
    [InlineData("sequence", "", "<r><head>6</head></r>", NativeSchemaOutcome.Valid)]
    public void DirectRestrictedMembersPreserveTheirOwnFacets(string compositor, string block, string xml,
        NativeSchemaOutcome outcome)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="Small"><xs:restriction base="xs:integer">
                <xs:maxInclusive value="5"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="xs:integer" block="{block}"/>
              <xs:element name="small" type="Small" substitutionGroup="head"/>
              <xs:element name="same" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:{compositor}>
                <xs:element ref="head"/>
              </xs:{compositor}></xs:complexType></xs:element>
            </xs:schema>
            """;
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var original = XElement.Parse(xml);
            var nested = original.HasElements;
            var scalarValue = nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
            var dataValue = dataDocument.ReadElement(nested ? [0] : []);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
            Assert.Equal(original.Value, dataValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
        }
        else
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
    }
    /// <summary>Checks member facets and head blocking over a recorded restriction chain.</summary>
    /// <param name="block">The head's block value.</param>
    /// <param name="xml">Original instance.</param>
    /// <param name="outcome">Expected assessment.</param>
    [Theory]
    [InlineData("", "<r><member>4</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("", "<r><member>6</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<r><member>1</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "<r><member>4</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "<member>4</member>", NativeSchemaOutcome.Valid)]
    [InlineData("restriction", "<r><head>6</head></r>", NativeSchemaOutcome.Valid)]
    public void AtomicRestrictionChainsInSubstitutionGroups(string block, string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/chain.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="Floor"><xs:restriction base="xs:integer">
                <xs:minInclusive value="2"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="Window"><xs:restriction base="Floor">
                <xs:maxInclusive value="5"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="xs:integer" block="{block}"/>
              <xs:element name="member" type="Window" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome != NativeSchemaOutcome.Valid)
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
            return;
        }

        Assert.NotNull(scalarDocument);
        Assert.NotNull(dataDocument);
        var original = XElement.Parse(xml);
        var nested = original.HasElements;
        var scalarValue = nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
        var dataValue = dataDocument.ReadElement(nested ? [0] : []);
        Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
        Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
        Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
        Assert.Equal(original.Value, dataValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Checks transitive affiliations and applies blocking to the referenced head.</summary>
    /// <param name="block">The outer head's blocking setting.</param>
    /// <param name="xml">The document under assessment.</param>
    /// <param name="outcome">The expected assessment outcome.</param>
    [Theory]
    [InlineData("", "<outer><leaf>4</leaf></outer>", NativeSchemaOutcome.Valid)]
    [InlineData("", "<outer><leaf>6</leaf></outer>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<inner><leaf>4</leaf></inner>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "<outer><leaf>4</leaf></outer>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "<outer><peer>6</peer></outer>", NativeSchemaOutcome.Valid)]
    [InlineData("substitution", "<outer><leaf>4</leaf></outer>", NativeSchemaOutcome.Invalid)]
    [InlineData("substitution", "<leaf>4</leaf>", NativeSchemaOutcome.Valid)]
    public void TransitiveSubstitutionAffiliations(string block, string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/affiliations.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="Bounded"><xs:restriction base="xs:integer">
                <xs:maxInclusive value="5"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="xs:integer" block="{block}"/>
              <xs:element name="middle" type="Bounded" substitutionGroup="head" block="substitution"/>
              <xs:element name="leaf" substitutionGroup="middle"/>
              <xs:element name="peer" substitutionGroup="head"/>
              <xs:element name="outer"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name="inner"><xs:complexType><xs:sequence>
                <xs:element ref="middle"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, dataResult.Outcome);

        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var original = XElement.Parse(xml);
            var scalarValue = original.HasElements ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
            var dataValue = dataDocument.ReadElement(original.HasElements ? [0] : []);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal(original.Value, dataValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
        }
    }

    /// <summary>Rejects affiliation paths that cannot terminate at a declared head.</summary>
    /// <param name="head">The second element's affiliation target.</param>
    [Theory]
    [InlineData("first")]
    [InlineData("missing")]
    public void InvalidSubstitutionAffiliationPaths(string head)
    {
        const string uri = "https://example.test/invalid-affiliations.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="first" type="xs:integer" substitutionGroup="second"/>
              <xs:element name="second" type="xs:integer" substitutionGroup="{head}"/>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(uri, catalog, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaNodeDataSession.Create(uri, catalog, Options).Outcome);
    }

    /// <summary>Checks ordered head inheritance and matching through multiple affiliation paths.</summary>
    /// <param name="heads">The head names in lexical order.</param>
    /// <param name="memberType">The optional explicit member type attribute.</param>
    /// <param name="xml">The instance, or an empty string when schema compilation should refuse.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("left right", "", "<t:outer xmlns:t='urn:heads'><t:leaf>4</t:leaf></t:outer>", NativeSchemaOutcome.Valid)]
    [InlineData("left right", "", "<t:outer xmlns:t='urn:heads'><t:leaf>6</t:leaf></t:outer>", NativeSchemaOutcome.Invalid)]
    [InlineData("left right left", "", "<t:second xmlns:t='urn:heads'><t:leaf>4</t:leaf></t:second>", NativeSchemaOutcome.Valid)]
    [InlineData("left&#x9;right", "", "<t:second xmlns:t='urn:heads'><t:leaf>4</t:leaf></t:second>", NativeSchemaOutcome.Valid)]
    [InlineData("right left", "", "", NativeSchemaOutcome.Unsupported)]
    [InlineData("right left", "type='t:Bounded'", "<t:second xmlns:t='urn:heads'><t:leaf>4</t:leaf></t:second>", NativeSchemaOutcome.Valid)]
    [InlineData("left missing", "", "", NativeSchemaOutcome.Invalid)]
    [InlineData("left cycle", "", "", NativeSchemaOutcome.Invalid)]
    public void MultipleSubstitutionHeads(string heads, string memberType, string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/multiple-heads.xsd";
        var qualifiedHeads = string.Join(' ', heads.Split(' ').Select(head => "t:" + head.Replace("&#x9;", "&#x9;t:", StringComparison.Ordinal)));
        var cycle = heads.EndsWith("cycle", StringComparison.Ordinal)
            ? "<xs:element name='cycle' type='xs:integer' substitutionGroup='t:leaf'/>"
            : "";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:heads" targetNamespace="urn:heads">
              <xs:simpleType name="Bounded"><xs:restriction base="xs:integer">
                <xs:maxInclusive value="5"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="top" type="xs:integer"/>
              <xs:element name="left" type="t:Bounded" substitutionGroup="t:top"/>
              <xs:element name="right" type="xs:integer" substitutionGroup="t:top"/>
              <xs:element name="leaf" {memberType} substitutionGroup="{qualifiedHeads}"/>
              {cycle}
              <xs:element name="outer"><xs:complexType><xs:sequence>
                <xs:element ref="t:top"/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name="second"><xs:complexType><xs:sequence>
                <xs:element ref="t:right"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        if (xml.Length == 0)
        {
            Assert.Equal(outcome, scalar.Outcome);
            Assert.Equal(outcome, data.Outcome);
            return;
        }

        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            Assert.Equal("4", scalarDocument.ReadScalar(0).IntegerValue.ToString(CultureInfo.InvariantCulture));
            Assert.Equal("4", dataDocument.ReadElement([0]).IntegerValue.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>Checks that an inline restriction supplies the member type and facets.</summary>
    /// <param name="block">The first head's blocking setting.</param>
    /// <param name="secondaryType">The second head's declared type.</param>
    /// <param name="xml">The instance, or an empty string when compilation should refuse.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("", "xs:integer", "<r><member>4</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("", "xs:integer", "<r><member>1</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "xs:integer", "<r><member>6</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "xs:integer", "<r><member>4</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "xs:integer", "<member>4</member>", NativeSchemaOutcome.Valid)]
    [InlineData("", "xs:string", "", NativeSchemaOutcome.Unsupported)]
    public void InlineSubstitutionMemberType(string block, string secondaryType, string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/inline-member.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="Floor"><xs:restriction base="xs:integer">
                <xs:minInclusive value="2"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="Floor" block="{block}"/>
              <xs:element name="second" type="{secondaryType}"/>
              <xs:element name="member" substitutionGroup="head second">
                <xs:simpleType><xs:restriction base="Floor">
                  <xs:maxInclusive value="5"/>
                </xs:restriction></xs:simpleType>
              </xs:element>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        if (xml.Length == 0)
        {
            Assert.Equal(outcome, scalar.Outcome);
            Assert.Equal(outcome, data.Outcome);
            return;
        }

        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var nested = XElement.Parse(xml).HasElements;
            var scalarValue = nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
            var dataValue = dataDocument.ReadElement(nested ? [0] : []);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal("4", scalarValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
        }
    }

    /// <summary>Checks direct affiliation exclusions and independent transitive particle matching.</summary>
    /// <param name="headAttributes">The final or block attribute on the top head.</param>
    /// <param name="leafHead">The direct affiliation target for the restriction-derived leaf.</param>
    /// <param name="outcome">The expected schema or instance outcome.</param>
    /// <param name="schemaValid">Whether the schema should compile.</param>
    [Theory]
    [InlineData("final='restriction'", "head", NativeSchemaOutcome.Invalid, false)]
    [InlineData("final='#all'", "head", NativeSchemaOutcome.Invalid, false)]
    [InlineData("final='extension restriction'", "head", NativeSchemaOutcome.Invalid, false)]
    [InlineData("final='substitution'", "head", NativeSchemaOutcome.Invalid, false)]
    [InlineData("final='extension'", "head", NativeSchemaOutcome.Valid, true)]
    [InlineData("final=''", "head", NativeSchemaOutcome.Valid, true)]
    [InlineData("final='restriction'", "middle", NativeSchemaOutcome.Valid, true)]
    [InlineData("block='restriction'", "head", NativeSchemaOutcome.Invalid, true)]
    public void ElementFinalExcludesDirectAffiliations(string headAttributes, string leafHead, NativeSchemaOutcome outcome, bool schemaValid)
    {
        const string uri = "https://example.test/element-final.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:simpleType name="Bounded"><xs:restriction base="xs:integer">
                <xs:maxInclusive value="5"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="xs:integer" {headAttributes}/>
              <xs:element name="middle" substitutionGroup="head"/>
              <xs:element name="leaf" type="Bounded" substitutionGroup="{leafHead}"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string xml = "<r><leaf>4</leaf></r>";
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        var schemaOutcome = schemaValid ? NativeSchemaOutcome.Valid : outcome;
        Assert.Equal(schemaOutcome, scalar.Outcome);
        Assert.Equal(schemaOutcome, data.Outcome);
        if (!schemaValid) return;

        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
    }

    /// <summary>Checks integer-family substitution under a decimal head.</summary>
    /// <param name="memberType">The integer-family type of the member.</param>
    /// <param name="headAttributes">The head's optional restriction controls.</param>
    /// <param name="value">The member's lexical value.</param>
    /// <param name="outcome">The expected instance or schema outcome.</param>
    /// <param name="schemaValid">Whether the schema should compile.</param>
    [Theory]
    [InlineData("integer", "", "255", NativeSchemaOutcome.Valid, true)]
    [InlineData("integer", "", "255.0", NativeSchemaOutcome.Invalid, true)]
    [InlineData("unsignedByte", "", "255", NativeSchemaOutcome.Valid, true)]
    [InlineData("unsignedByte", "", "256", NativeSchemaOutcome.Invalid, true)]
    [InlineData("unsignedByte", "block='restriction'", "255", NativeSchemaOutcome.Invalid, true)]
    [InlineData("unsignedByte", "final='restriction'", "255", NativeSchemaOutcome.Invalid, false)]
    public void IntegerSubstitutionUnderDecimalHead(string memberType, string headAttributes, string value,
        NativeSchemaOutcome outcome, bool schemaValid)
    {
        const string uri = "https://example.test/decimal-head.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="head" type="xs:decimal" {headAttributes}/>
              <xs:element name="member" type="xs:{memberType}" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        var schemaOutcome = schemaValid ? NativeSchemaOutcome.Valid : outcome;
        Assert.Equal(schemaOutcome, scalar.Outcome);
        Assert.Equal(schemaOutcome, data.Outcome);
        if (!schemaValid) return;

        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<r><member>{value}</member></r>";
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var scalarValue = scalarDocument.ReadScalar(0);
            var dataValue = dataDocument.ReadElement([0]);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal(value, scalarValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
        }
    }

    /// <summary>Checks inherited block flags and explicit overrides for admitted element routes.</summary>
    /// <param name="defaultValue">The schema block default.</param>
    /// <param name="elementBlock">The explicit block value when supplied.</param>
    /// <param name="xml">The document under assessment.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("restriction", null, "<r><member>x</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", null, "<r><peer>x</peer></r>", NativeSchemaOutcome.Valid)]
    [InlineData("#all", null, "<r><peer>x</peer></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("extension restriction", "", "<r><member>x</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("extension", null, "<r><member>x</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("restriction", null, "<r><head xsi:type='D'>x</head></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("restriction", "", "<r><head xsi:type='D'>x</head></r>", NativeSchemaOutcome.Valid)]
    [InlineData("restriction", null, "<unconstrained xsi:type='xs:string'>x</unconstrained>", NativeSchemaOutcome.Invalid)]
    [InlineData("#all", "", "<unconstrained xsi:type='xs:string'>x</unconstrained>", NativeSchemaOutcome.Valid)]
    [InlineData("#all", null, "<unconstrained xsi:type='xs:anyType'/>", NativeSchemaOutcome.Valid)]
    public void SchemaBlockDefaultAppliesToAdmittedRoutes(string defaultValue, string? elementBlock,
        string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/block-default.xsd";
        var explicitBlock = elementBlock is null ? "" : $"block='{elementBlock}'";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="{defaultValue}">
              <xs:simpleType name="D"><xs:restriction base="xs:string">
                <xs:pattern value="x"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="xs:string" {explicitBlock}/>
              <xs:element name="member" type="D" substitutionGroup="head"/>
              <xs:element name="peer" substitutionGroup="head"/>
              <xs:element name="unconstrained" type="xs:anyType" {explicitBlock}/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        xml = xml.Insert(xml.IndexOfAny([' ', '>']), $" xmlns:xs='{Xsd}' xmlns:xsi='{Xsi}'");
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
    }

    /// <summary>Checks that an empty head list leaves the ordinary type and particle rules in force.</summary>
    /// <param name="list">The empty or whitespace-only QName list.</param>
    /// <param name="xml">The document under assessment.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("", "<standalone>3</standalone>", NativeSchemaOutcome.Valid)]
    [InlineData(" &#x9;&#xD;&#xA; ", "<standalone>three</standalone>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<r><standalone>3</standalone></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData(" &#x9; ", "<unconstrained extra='value'><unknown/></unconstrained>", NativeSchemaOutcome.Valid)]
    [InlineData("", "<inline>3</inline>", NativeSchemaOutcome.Valid)]
    [InlineData("", "<inline>4</inline>", NativeSchemaOutcome.Invalid)]
    public void EmptySubstitutionHeadList(string list, string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/empty-head-list.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="head" type="xs:integer"/>
              <xs:element name="member" substitutionGroup="head"/>
              <xs:element name="standalone" type="xs:integer" substitutionGroup="{list}"/>
              <xs:element name="unconstrained" substitutionGroup="{list}"/>
              <xs:element name="inline" substitutionGroup="{list}">
                <xs:simpleType><xs:restriction base="xs:integer">
                  <xs:maxInclusive value="3"/>
                </xs:restriction></xs:simpleType>
              </xs:element>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
    }

    /// <summary>Checks list restriction ancestry, member facets, and item transport.</summary>
    /// <param name="memberBase">The member type's direct named base.</param>
    /// <param name="blockDefault">The schema block default.</param>
    /// <param name="xml">The input instance, or an empty string for a compile-only control.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("Minimum", "", "<r><member>3 4</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("Minimum", "", "<r><member>3</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Minimum", "", "<r><member>3 4 5</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Minimum", "restriction", "<r><member>3 4</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Minimum", "restriction", "<member>3 4</member>", NativeSchemaOutcome.Valid)]
    [InlineData("Unrelated", "", "", NativeSchemaOutcome.Unsupported)]
    public void ListRestrictionsInSubstitutionGroups(string memberBase, string blockDefault, string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/list-restriction-substitution.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="{blockDefault}">
              <xs:simpleType name="Numbers"><xs:list itemType="xs:integer"/></xs:simpleType>
              <xs:simpleType name="Unrelated"><xs:list itemType="xs:integer"/></xs:simpleType>
              <xs:simpleType name="Minimum"><xs:restriction base="Numbers">
                <xs:minLength value="2"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="Window"><xs:restriction base="{memberBase}">
                <xs:maxLength value="2"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="Numbers"/>
              <xs:element name="member" type="Window" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 16384, 65536, 2, 256, maxTypedResultAtoms: 2, 256, 1024);
        var scalar = NativeSchemaSession.Create(uri, catalog, options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, options);
        using var dataSession = data.Value;
        var schemaOutcome = xml.Length == 0 ? outcome : NativeSchemaOutcome.Valid;
        Assert.Equal(schemaOutcome, scalar.Outcome);
        Assert.Equal(schemaOutcome, data.Outcome);
        if (xml.Length == 0) return;

        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var nested = XElement.Parse(xml).HasElements;
            var scalarItems = nested ? scalarDocument.ReadScalarItems(0) : scalarDocument.ReadRootItems();
            var dataItems = dataDocument.ReadElementItems(nested ? [0] : []);
            Assert.Equal(new[] { "3", "4" }, scalarItems.Select(item => item.IntegerValue.ToString(CultureInfo.InvariantCulture)));
            Assert.Equal(scalarItems.Select(item => item.IntegerValue), dataItems.Select(item => item.IntegerValue));
        }
    }

    /// <summary>Checks union restrictions and the atomic member selected during assessment.</summary>
    /// <param name="memberType">The declared type of the substitution member.</param>
    /// <param name="blockDefault">The schema block default.</param>
    /// <param name="xml">The input instance, or an empty string for a compile-only control.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("Digits", "", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("Digits", "", "<r><member>4</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Digits", "", "<r><member>true</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Digits", "restriction", "<r><member>3</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Digits", "restriction", "<member>3</member>", NativeSchemaOutcome.Valid)]
    [InlineData("Separate", "", "", NativeSchemaOutcome.Unsupported)]
    [InlineData("xs:integer", "", "", NativeSchemaOutcome.Valid)]
    public void UnionRestrictionsInSubstitutionGroups(string memberType, string blockDefault, string xml,
        NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/union-restriction-substitution.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="{blockDefault}">
              <xs:simpleType name="Value"><xs:union memberTypes="xs:integer xs:boolean"/></xs:simpleType>
              <xs:simpleType name="Separate"><xs:union memberTypes="xs:integer xs:boolean"/></xs:simpleType>
              <xs:simpleType name="Allowed"><xs:restriction base="Value">
                <xs:enumeration value="3"/>
                <xs:enumeration value="true"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="Digits"><xs:restriction base="Allowed">
                <xs:pattern value="[0-9]+"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="Value"/>
              <xs:element name="member" type="{memberType}" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        var schemaOutcome = xml.Length == 0 ? outcome : NativeSchemaOutcome.Valid;
        Assert.Equal(schemaOutcome, scalar.Outcome);
        Assert.Equal(schemaOutcome, data.Outcome);
        if (xml.Length == 0) return;

        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var nested = XElement.Parse(xml).HasElements;
            var scalarValue = nested ? scalarDocument.ReadScalar(0) : scalarDocument.ReadRootScalar();
            var dataValue = dataDocument.ReadElement(nested ? [0] : []);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal("3", scalarValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
        }
    }

    /// <summary>Checks membership paths through unions and the facets that close those paths.</summary>
    /// <param name="headType">The head's declared type.</param>
    /// <param name="memberType">The member's declared type.</param>
    /// <param name="blockDefault">The schema block default.</param>
    /// <param name="xml">The input instance, or an empty string for a compile-only control.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData("Inner", "xs:integer", "", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "xs:unsignedByte", "", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("EmptyRestriction", "xs:integer", "", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData("Outer", "xs:unsignedByte", "", "<r><member>256</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Outer", "xs:unsignedByte", "restriction", "<r><member>3</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData("Faceted", "xs:integer", "", "", NativeSchemaOutcome.Unsupported)]
    [InlineData("InheritedFacet", "xs:integer", "", "", NativeSchemaOutcome.Unsupported)]
    [InlineData("ViaFaceted", "xs:integer", "", "", NativeSchemaOutcome.Unsupported)]
    [InlineData("Outer", "xs:date", "", "", NativeSchemaOutcome.Unsupported)]
    public void UnionMembershipInSubstitutionGroups(string headType, string memberType, string blockDefault,
        string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/union-membership-substitution.xsd";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="{blockDefault}">
              <xs:simpleType name="Inner"><xs:union memberTypes="xs:integer xs:boolean"/></xs:simpleType>
              <xs:simpleType name="Outer"><xs:union memberTypes="xs:string Inner"/></xs:simpleType>
              <xs:simpleType name="EmptyRestriction"><xs:restriction base="Inner"/></xs:simpleType>
              <xs:simpleType name="Faceted"><xs:restriction base="Inner">
                <xs:enumeration value="3"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="InheritedFacet"><xs:restriction base="Faceted"/></xs:simpleType>
              <xs:simpleType name="ViaFaceted"><xs:union memberTypes="xs:string Faceted"/></xs:simpleType>
              <xs:element name="head" type="{headType}"/>
              <xs:element name="member" type="{memberType}" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        var schemaOutcome = xml.Length == 0 ? outcome : NativeSchemaOutcome.Valid;
        Assert.Equal(schemaOutcome, scalar.Outcome);
        Assert.Equal(schemaOutcome, data.Outcome);
        if (xml.Length == 0) return;

        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
        if (outcome == NativeSchemaOutcome.Valid)
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            var scalarValue = scalarDocument.ReadScalar(0);
            var dataValue = dataDocument.ReadElement([0]);
            Assert.Equal(NativeScalarKind.Integer, scalarValue.Kind);
            Assert.Equal(NativeScalarKind.Integer, dataValue.Kind);
            Assert.Equal("3", scalarValue.IntegerValue.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(scalarValue.IntegerValue, dataValue.IntegerValue);
        }
    }

    /// <summary>Checks explicit controls on list- and union-typed substitution heads.</summary>
    /// <param name="listHead">Whether the head type is a list.</param>
    /// <param name="headAttributes">The explicit attributes on the head.</param>
    /// <param name="schemaDefault">The schema block default.</param>
    /// <param name="xml">The instance, or an empty string when compilation should fail.</param>
    /// <param name="outcome">The expected outcome.</param>
    [Theory]
    [InlineData(true, "block='restriction'", "", "<r><member>3</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, "block='restriction'", "", "<r><peer>3</peer></r>", NativeSchemaOutcome.Valid)]
    [InlineData(false, "block='restriction'", "", "<r><member>3</member></r>", NativeSchemaOutcome.Invalid)]
    [InlineData(false, "block=''", "#all", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData(true, "final='restriction'", "", "", NativeSchemaOutcome.Invalid)]
    [InlineData(false, "final='#all'", "", "", NativeSchemaOutcome.Invalid)]
    [InlineData(true, "final='extension'", "", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    [InlineData(false, "final='extension'", "", "<r><member>3</member></r>", NativeSchemaOutcome.Valid)]
    public void ExplicitSubstitutionControlsOnCompoundHeads(bool listHead, string headAttributes, string schemaDefault,
        string xml, NativeSchemaOutcome outcome)
    {
        const string uri = "https://example.test/compound-head-controls.xsd";
        var typeDefinition = listHead
            ? "<xs:list itemType='xs:integer'/>"
            : "<xs:union memberTypes='xs:integer xs:boolean'/>";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" blockDefault="{schemaDefault}">
              <xs:simpleType name="Base">{typeDefinition}</xs:simpleType>
              <xs:simpleType name="Digits"><xs:restriction base="Base">
                <xs:pattern value="[0-9]+"/>
              </xs:restriction></xs:simpleType>
              <xs:element name="head" type="Base" {headAttributes}/>
              <xs:element name="member" type="Digits" substitutionGroup="head"/>
              <xs:element name="peer" substitutionGroup="head"/>
              <xs:element name="r"><xs:complexType><xs:sequence>
                <xs:element ref="head"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal) { [uri] = schema };
        var scalar = NativeSchemaSession.Create(uri, catalog, Options);
        using var scalarSession = scalar.Value;
        var data = NativeSchemaNodeDataSession.Create(uri, catalog, Options);
        using var dataSession = data.Value;
        var schemaOutcome = xml.Length == 0 ? outcome : NativeSchemaOutcome.Valid;
        Assert.Equal(schemaOutcome, scalar.Outcome);
        Assert.Equal(schemaOutcome, data.Outcome);
        if (xml.Length == 0) return;

        Assert.NotNull(scalarSession);
        Assert.NotNull(dataSession);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalarResult = scalarSession.Assess(xml, context);
        using var scalarDocument = scalarResult.Value;
        var dataResult = dataSession.Assess(xml, context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, dataResult.Outcome);
    }
}
