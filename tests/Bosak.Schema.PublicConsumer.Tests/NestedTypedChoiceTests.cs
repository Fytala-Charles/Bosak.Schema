// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Verify nested typed choices in both public assessment sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 19-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks nested typed choices through both public sessions.</summary>
public sealed class NestedTypedChoiceTests
{
    private const string Number = "<xs:element name='num' type='xs:int'/>";
    private const string Schema = """
        <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns='particles' targetNamespace='particles'>
          <xs:group name='G'><xs:choice>
            <xs:choice><xs:element name='date' type='xs:date'/><xs:element name='marked' type='xs:boolean'/></xs:choice>
            <xs:choice><xs:element name='num' type='xs:int'/></xs:choice>
          </xs:choice></xs:group>
          <xs:element name='a'><xs:complexType><xs:group ref='G'/></xs:complexType></xs:element>
        </xs:schema>
        """;
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Checks typed values, original text, namespace matching and invalid selections.</summary>
    /// <param name="catalog">Whether to use catalog creation.</param>
    /// <param name="ns">Namespace of the global element and group.</param>
    [Theory]
    [InlineData(false, "particles")]
    [InlineData(true, "particles")]
    [InlineData(false, "urn:particles")]
    [InlineData(true, "urn:particles")]
    public void Assess(bool catalog, string ns)
    {
        const string uri = "https://example.test/choice.xsd";
        var schema = Schema.Replace("particles", ns);
        var files = new Dictionary<string, string> { [uri] = schema };
        using var scalar = (catalog ? NativeSchemaSession.Create(uri, files, Options) : NativeSchemaSession.Create(schema, Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(uri, files, Options) : NativeSchemaNodeDataSession.Create(schema, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var (child, kind) in new[] {
            ("<date>2000-02-29</date>", NativeScalarKind.Date),
            ("<marked>1</marked>", NativeScalarKind.Boolean),
            ("<num>-2147483648</num>", NativeScalarKind.Integer) })
        {
            var xml = $"<p:a xmlns:p='{ns}'>{child}</p:a>";
            using var a = scalar.Assess(xml, Context).Value;
            using var b = node.Assess(xml, Context).Value;
            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.Equal(1, a.ScalarCount);
            foreach (var value in new[] { a.ReadScalar(0), b.ReadElement([0]) })
            {
                Assert.Equal(kind, value.Kind);
                if (kind == NativeScalarKind.Boolean) Assert.True(value.BooleanValue);
                if (kind == NativeScalarKind.Integer) Assert.Equal(int.MinValue, value.IntegerValue);
                if (kind == NativeScalarKind.Date)
                {
                    Assert.Equal(2000, value.DateValue.Year);
                    Assert.Equal(2, value.DateValue.Month);
                    Assert.Equal(29, value.DateValue.Day);
                }
            }
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        }
        foreach (var children in new[] { "", "<marked>true</marked><num>123</num>", "<num>1</num><num>2</num>",
            "<date>2001-02-29</date>", "<marked>yes</marked>", "<num>2147483648</num>", "<p:num>1</p:num>", "<other/>" })
        {
            var xml = $"<p:a xmlns:p='{ns}'>{children}</p:a>";
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
        }
    }

    /// <summary>Checks exclusions and duplicate alternatives across distinct inner groups.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("ref='G'", "ref='G' minOccurs='0'")]
    [InlineData("ref='G'", "ref='G' maxOccurs='2'")]
    [InlineData("ref='G'", "ref='missing'")]
    [InlineData("<xs:choice>" + Number, "<xs:choice minOccurs='0'>" + Number)]
    [InlineData("<xs:choice>" + Number, "<xs:choice maxOccurs='2'>" + Number)]
    [InlineData(Number, "<xs:choice>" + Number + "</xs:choice>")]
    [InlineData(Number, "")]
    [InlineData(Number, "<xs:any/>")]
    [InlineData("type='xs:int'", "type='xs:int' minOccurs='0'")]
    [InlineData("type='xs:int'", "type='xs:int' maxOccurs='2'")]
    [InlineData("type='xs:int'", "type='xs:int' fixed='1'")]
    [InlineData("name='num'", "name='date'", NativeSchemaOutcome.Invalid)]
    public void Boundary(string before, string after, NativeSchemaOutcome expected = NativeSchemaOutcome.Unsupported)
    {
        var schema = Schema.Replace(before, after);
        var scalar = NativeSchemaSession.Create(schema, Options);
        var node = NativeSchemaNodeDataSession.Create(schema, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }

    /// <summary>Checks the combined leaf budget across both inner choices.</summary>
    /// <param name="count">Total alternatives.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void CombinedCapacity(int count, NativeSchemaOutcome expected) =>
        Boundary(Number, string.Concat(Enumerable.Range(0, count - 2)
            .Select(i => $"<xs:element name='n{i}' type='xs:string'/>")), expected);
}
