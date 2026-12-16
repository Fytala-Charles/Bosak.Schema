// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests field cardinality and selected child types in paired identity rows.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 16-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercises the original catalogs and isolated controls through both session types.</summary>
public sealed class RepeatedChildFieldTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the unchanged original instance against both public sessions.</summary>
    [Fact]
    public void Original()
    {
        const string id = "MS-IdentityConstraint2006-07-15/idH006";
        Assess(Schema(id), Group(id).GetProperty("cases")[0].GetProperty("instance").GetString()!, false);
    }

    private static string Rows(bool complex, string? field, string maximum = "unbounded")
    {
        var item = complex
            ? $"""<xs:element name="pid" maxOccurs="{maximum}"><xs:complexType><xs:attribute name="p" type="xs:string"/></xs:complexType></xs:element>"""
            : $"""<xs:element name="pid" type="xs:string" maxOccurs="{maximum}"/>""";
        var constraints = field is null ? "" : $"""
            <xs:key name="k"><xs:selector xpath="kid"/><xs:field xpath="@val"/></xs:key>
            <xs:keyref name="r" refer="k"><xs:selector xpath="uid"/><xs:field xpath="{field}"/></xs:keyref>
            """;
        return $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element ref="uid" maxOccurs="unbounded"/>
                <xs:element ref="kid" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>{constraints}</xs:element>
              <xs:element name="uid"><xs:complexType><xs:sequence>{item}</xs:sequence>
                <xs:attribute name="val" type="xs:string"/><xs:attribute name="other" type="xs:string"/>
              </xs:complexType></xs:element>
              <xs:element name="kid"><xs:complexType><xs:attribute name="val" type="xs:string"/></xs:complexType></xs:element>
            </xs:schema>
            """;
    }

    /// <summary>Checks that only singleton string fields can match an atomic key.</summary>
    /// <param name="children">Selected field nodes.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<pid/>", true)]
    [InlineData("<pid>x</pid>", true)]
    [InlineData("<pid> x </pid>", false)]
    [InlineData("<pid>x</pid><pid>x</pid>", false)]
    [InlineData("<pid/><pid>x</pid>", false)]
    [InlineData("", false)]
    public void Cardinality(string children, bool valid) =>
        Assess(Rows(false, "pid"), $"<root><uid>{children}</uid><kid val=''/><kid val='x'/></root>", valid);

    /// <summary>Checks complex fields separately from their attributes and string values.</summary>
    [Fact]
    public void ComplexField()
    {
        const string xml = "<root><uid val='wrong' other='x'><pid p='x'/></uid><kid val=''/><kid val='x'/></root>";
        Assess(Rows(true, null), xml, true);
        Assess(Rows(true, "pid"), xml, false);
        Assess(Rows(true, "@other"), xml, true);
        Assess(Rows(true, "@val"), xml, false);
    }

    /// <summary>Checks the declared child limit separately from the combined assessment limit.</summary>
    /// <param name="complex">Whether the leaf has empty complex content.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Capacity(bool complex)
    {
        var schema = Rows(complex, null);
        var eight = string.Concat(Enumerable.Repeat("<pid/>", 8));
        var xml = $"<root><uid>{eight}</uid><uid>{eight}</uid><kid val='x'/></root>";
        Assess(schema, xml, true);
        Assess(Rows(complex, null, "7"), xml, false);
        Assess(schema, xml.Replace("<kid", "<uid><pid/></uid><kid"), true, unsupported: true);
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Assess(string schema, string xml, bool valid, bool unsupported = false)
    {
        const string root = "https://example.org/child-fields.xsd";
        var catalog = new Dictionary<string, string> { [root] = schema };
        foreach (var direct in new[] { false, true })
        {
            var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
            var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
            using var session = scalar.Value;
            using var nodes = node.Value;
            var compile = NativeSchemaOutcome.Valid;
            Assert.True(compile == scalar.Outcome, $"Direct={direct}, {string.Join(", ", scalar.Diagnostics.Select(d => d.Message))}");
            Assert.Equal(compile, node.Outcome);
            var first = session!.Assess(xml, Context);
            var second = nodes!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = unsupported ? NativeSchemaOutcome.Unsupported : valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.True(expected == first.Outcome, string.Join(", ", first.Diagnostics.Select(d => d.Message)));
            Assert.True(expected == second.Outcome, string.Join(", ", second.Diagnostics.Select(d => d.Message)));
        }
    }
}
