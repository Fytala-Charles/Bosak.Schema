// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 November 2026
// PURPOSE              : Qualifies bounded string assertions through both public owned session facades.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 01-12-2026     | Verify string assertion facets and typed whitespace through both facades                 |
//                      | Charles Korthout | 0.3   | 15-12-2026     | Exercise absent context and prefix checks with Unicode length boundaries.                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Qualifies string value/general equality, literals, namespaces and bounded refusal.</summary>
public sealed class NativeStringAssertionConsumerTests
{
    private static NativeSchemaSessionOptions Options(int strings=1024)=>new(256,256,strings,65536,1,32,1,256,256);
    private static NativeSchemaAssessmentContext Context=>new(DateTimeOffset.UnixEpoch,0);
    /// <summary>Checks codepoint length, negated prefixes, missing context and grammar limits.</summary>
    /// <param name="test">Assertion predicate.</param>
    /// <param name="text">Instance text.</param>
    /// <param name="expected">Assessment outcome or null for unsupported grammar.</param>
    [Theory]
    [InlineData("not(starts-with($value, '0')) and (string-length($value) le 2)", "10", NativeSchemaOutcome.Valid)]
    [InlineData("not(starts-with($value, '0')) and (string-length($value) le 2)", "01", NativeSchemaOutcome.Invalid)]
    [InlineData("not(starts-with($value, '0')) and (string-length($value) le 2)", "123", NativeSchemaOutcome.Invalid)]
    [InlineData("not(starts-with($value, '0')) and (string-length($value) le 2)", "\U0001F600x", NativeSchemaOutcome.Valid)]
    [InlineData("not(starts-with($value, 'x')) and (string-length($value) le 0)", "", NativeSchemaOutcome.Valid)]
    [InlineData("/root = 'present'", "present", NativeSchemaOutcome.Invalid)]
    [InlineData("/other = ''", "", NativeSchemaOutcome.Invalid)]
    [InlineData("/root/a = 'present'", "present", null)]
    [InlineData("not(starts-with($value, '0')) and (string-length($value) le 2) or true()", "0", null)]
    public void BoundedPredicates(string test, string text, NativeSchemaOutcome? expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:simpleType><xs:restriction base="xs:string">
                <xs:assertion test="{test}"/>
              </xs:restriction></xs:simpleType></xs:element>
            </xs:schema>
            """;
        var scalar = NativeSchemaSession.Create(schema, Options());
        var node = NativeSchemaNodeDataSession.Create(schema, Options());
        using var session = scalar.Value;
        using var nodes = node.Value;
        var compile = expected is null ? NativeSchemaOutcome.Unsupported : NativeSchemaOutcome.Valid;
        Assert.Equal(compile, scalar.Outcome);
        Assert.Equal(compile, node.Outcome);
        if (expected is null) return;
        var xml = $"<root>{text}</root>";
        var first = session!.Assess(xml, Context);
        var second = nodes!.Assess(xml, Context);
        using var document = first.Value;
        using var tree = second.Value;
        Assert.Equal(expected.Value, first.Outcome);
        Assert.Equal(expected.Value, second.Outcome);
    }

    /// <summary>Gets authored clause-mapped inputs for each owned facade.</summary>
    /// <returns>Stable identity, payload and facade selection.</returns>
    public static IEnumerable<object[]> Cases()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","StringAssertions","cases.json")));
        foreach(var row in data.RootElement.EnumerateArray())foreach(var dataFacade in new[]{false,true})yield return [row.GetProperty("id").GetString()!,row.GetRawText(),dataFacade];
    }
    /// <summary>Checks complete assessment before admitting original scalar values and detached export.</summary>
    /// <param name="id">Stable authored identity.</param>
    /// <param name="payload">Schema, instance, clauses and exact expectations.</param>
    /// <param name="dataFacade">Selects original-node atomization instead of the scalar facade.</param>
    [Theory][MemberData(nameof(Cases))]
    public void StringAssertions_AssessCompleteOriginalDocument(string id,string payload,bool dataFacade)
    {
        Assert.StartsWith("SA-",id);using var data=JsonDocument.Parse(payload);var row=data.RootElement;Assert.NotEmpty(row.GetProperty("clauses").EnumerateArray());
        var schema=row.GetProperty("schema").GetString()!;var xml=row.GetProperty("instance").GetString()!;var options=Options(row.GetProperty("maxStringCharacters").GetInt32());
        var expectedCompile=row.GetProperty("expectedCompile").GetString();var expectedAssessment=row.GetProperty("expectedAssessment").GetString();
        IDisposable? session=null;IDisposable? document=null;NativeScalarValue[] values=[];string? exported=null;
        try
        {
            if(dataFacade)
            {
                var created=NativeSchemaNodeDataSession.Create(schema,options);Assert.Equal(expectedCompile,created.Outcome.ToString());
                if(created.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(created.Value);CheckReason(created.Diagnostics,row);return;}
                session=created.Value!;var result=created.Value!.Assess(xml,Context);Assert.Equal(expectedAssessment,result.Outcome.ToString());
                if(result.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(result.Value);if(result.Outcome==NativeSchemaOutcome.Unsupported)CheckReason(result.Diagnostics,row);return;}
                document=result.Value!;values=row.GetProperty("values").EnumerateArray().Select((_,index)=>result.Value!.ReadElement([index])).ToArray();exported=result.Value!.ExportXml();
            }
            else
            {
                var created=NativeSchemaSession.Create(schema,options);Assert.Equal(expectedCompile,created.Outcome.ToString());
                if(created.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(created.Value);CheckReason(created.Diagnostics,row);return;}
                session=created.Value!;var result=created.Value!.Assess(xml,Context);Assert.Equal(expectedAssessment,result.Outcome.ToString());
                if(result.Outcome!=NativeSchemaOutcome.Valid){Assert.Null(result.Value);if(result.Outcome==NativeSchemaOutcome.Unsupported)CheckReason(result.Diagnostics,row);return;}
                document=result.Value!;Assert.Equal(row.GetProperty("values").GetArrayLength(),result.Value!.ScalarCount);values=Enumerable.Range(0,result.Value.ScalarCount).Select(index=>result.Value.ReadScalar(index)).ToArray();exported=result.Value.ExportXml();
            }
            Assert.True(XNode.DeepEquals(XElement.Parse(xml),XElement.Parse(exported!)));
        }
        finally{document?.Dispose();session?.Dispose();}
        var expected=row.GetProperty("values").EnumerateArray().ToArray();Assert.Equal(expected.Length,values.Length);
        for(var index=0;index<values.Length;index++){Assert.Equal(expected[index].GetProperty("kind").GetString(),values[index].Kind.ToString());Assert.Equal(expected[index].GetProperty("value").GetString(),values[index].Kind==NativeScalarKind.String?values[index].StringValue:values[index].DecimalValue.ToInvariantString(256));}
    }
    private static void CheckReason(System.Collections.Immutable.ImmutableArray<NativeSchemaDiagnostic> diagnostics,JsonElement row)=>Assert.Equal(row.GetProperty("reason").GetString(),Assert.Single(diagnostics).UnsupportedReason.ToString());
    /// <summary>Equality is culture independent and does not case-fold or normalize Unicode.</summary>
    /// <param name="culture">Culture used by the consumer thread.</param>
    [Theory][InlineData("tr-TR")][InlineData("en-US")]
    public void StringEquality_UsesCodepointSemantics(string culture)
    {
        var previous=CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(culture);
            const string schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='r'><xs:complexType><xs:sequence><xs:element name='v' type='xs:string'/></xs:sequence><xs:assert test=\"v eq 'I'\"/></xs:complexType></xs:element></xs:schema>";
            using var session=NativeSchemaSession.Create(schema,Options()).Value!;Assert.Equal(NativeSchemaOutcome.Invalid,session.Assess("<r><v>?</v></r>",Context).Outcome);using var good=session.Assess("<r><v>I</v></r>",Context).Value!;Assert.Equal("I",good.ReadScalar(0).StringValue);
        }
        finally{CultureInfo.CurrentCulture=previous;}
    }
    /// <summary>Failed assertions and cancellation publish no admission and preserve session recovery.</summary>
    /// <param name="nodeData">Selects the fixed original-node facade.</param>
    [Theory][InlineData(false)][InlineData(true)]
    public void FailedAssertion_LeavesSessionUsable(bool nodeData)
    {
        const string schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='r'><xs:complexType><xs:sequence><xs:element name='v' type='xs:string' maxOccurs='2'/></xs:sequence><xs:assert test=\"v eq 'A'\"/></xs:complexType></xs:element></xs:schema>";
        using var cancelled=new CancellationTokenSource();cancelled.Cancel();
        if(nodeData){using var session=NativeSchemaNodeDataSession.Create(schema,Options()).Value!;Assert.Throws<OperationCanceledException>(()=>session.Assess("<r><v>A</v></r>",Context,cancelled.Token));Assert.Null(session.Assess("<r><v>A</v><v>A</v></r>",Context).Value);using var doc=session.Assess("<r><v>A</v></r>",Context).Value!;Assert.Equal("A",doc.ReadElement([0]).StringValue);}
        else{using var session=NativeSchemaSession.Create(schema,Options()).Value!;Assert.Throws<OperationCanceledException>(()=>session.Assess("<r><v>A</v></r>",Context,cancelled.Token));var invalid=session.Assess("<r><v>A</v><v>A</v></r>",Context);Assert.Equal(NativeSchemaOutcome.Invalid,invalid.Outcome);Assert.Null(invalid.Value);using var doc=session.Assess("<r><v>A</v></r>",Context).Value!;Assert.Equal("A",doc.ReadScalar(0).StringValue);}
    }
    /// <summary>Checks value-only string assertions and original scalar projections in both facades.</summary>
    /// <param name="baseName">Built-in string-family base.</param>
    /// <param name="predicate">Local assertion expression.</param>
    /// <param name="text">Original text.</param>
    /// <param name="expectedValue">Expected typed value, or null for a rejected instance.</param>
    [Theory]
    [InlineData("string", "$value eq '100'", "100", "100")]
    [InlineData("string", "$value = '100'", " 100 ", null)]
    [InlineData("string", "normalize-space($value) = '100'", "\t 100 \n", "\t 100 \n")]
    [InlineData("token", "$value eq 'a b'", "\t a \t b \n", "a b")]
    [InlineData("string", "ends-with($value, 'xyz')", "xyZ", null)]
    [InlineData("string", "ends-with($value, '')", "anything", "anything")]
    [InlineData("string", "$value = 'can''t'", "can't", "can't")]
    [InlineData("string", "$value = 'forbidden'", "forbidden", null)]
    public void StringAssertionFacetsBindTypedValues(string baseName, string predicate, string text, string? expectedValue)
    {
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var schema = new XElement(xs + "schema", new XAttribute(XNamespace.Xmlns + "xs", xs.NamespaceName),
            new XElement(xs + "simpleType", new XAttribute("name", "Base"),
                new XElement(xs + "restriction", new XAttribute("base", $"xs:{baseName}"),
                    new XElement(xs + "assertion", new XAttribute("test", "normalize-space($value) ne 'forbidden'")))),
            new XElement(xs + "simpleType", new XAttribute("name", "Checked"),
                new XElement(xs + "restriction", new XAttribute("base", "Base"),
                    new XElement(xs + "assertion", new XAttribute("test", predicate)))),
            new XElement(xs + "element", new XAttribute("name", "v"), new XAttribute("type", "Checked")));
        var xml = new XElement("v", text, new XComment("retained")).ToString(SaveOptions.DisableFormatting);
        var expected = expectedValue is null ? NativeSchemaOutcome.Invalid : NativeSchemaOutcome.Valid;

        var scalar = NativeSchemaSession.Create(schema.ToString(), Options());
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(scalar.Value);
        var scalarResult = scalarSession.Assess(xml, Context);
        using var scalarDocument = scalarResult.Value;
        Assert.Equal(expected, scalarResult.Outcome);

        var data = NativeSchemaNodeDataSession.Create(schema.ToString(), Options());
        Assert.Equal(NativeSchemaOutcome.Valid, data.Outcome);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(data.Value);
        var dataResult = dataSession.Assess(xml, Context);
        using var dataDocument = dataResult.Value;
        Assert.Equal(expected, dataResult.Outcome);

        if (expectedValue is null)
        {
            Assert.Null(scalarDocument);
            Assert.Null(dataDocument);
        }
        else
        {
            Assert.NotNull(scalarDocument);
            Assert.NotNull(dataDocument);
            Assert.Equal(expectedValue, scalarDocument.ReadRootScalar().StringValue);
            Assert.Equal(expectedValue, dataDocument.ReadElement([]).StringValue);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml, LoadOptions.PreserveWhitespace),
                XElement.Parse(dataDocument.ExportXml(), LoadOptions.PreserveWhitespace)));
        }
    }
}
