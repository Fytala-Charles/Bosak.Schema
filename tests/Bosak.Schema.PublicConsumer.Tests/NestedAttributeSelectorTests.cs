// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Verify two-step attribute selectors on repeated global rows.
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
//                      | Charles Korthout | 0.2   | 16-12-2026     | Check mixed text and derived attribute references with both session types.              |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks nested attribute key references in both public sessions.</summary>
public sealed class NestedAttributeSelectorTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static string Schema(string maximum) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element ref="row" maxOccurs="{maximum}"/>
          </xs:sequence></xs:complexType>
          <xs:key name="k"><xs:selector xpath=".//row"/><xs:field xpath="id"/></xs:key>
          <xs:keyref name="ref" refer="k"><xs:selector xpath=".//row/link"/><xs:field xpath="@target"/></xs:keyref>
          </xs:element>
          <xs:element name="row" type="Row"/>
          <xs:complexType name="Row"><xs:sequence>
            <xs:element name="link" type="Link"/><xs:element name="id" type="xs:string"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Link"><xs:attribute name="other" type="xs:string"/>
            <xs:attribute name="target" type="xs:string"/></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks forward references, missing fields and duplicate key values.</summary>
    /// <param name="maximum">Maximum row count in the schema.</param>
    [Theory]
    [InlineData("3")]
    [InlineData("unbounded")]
    public void Scope(string maximum)
    {
        var schema = Schema(maximum);
        const string rows = "<root><row><link target='y'/><id>x</id></row><row><link target='x'/><id>y</id></row></root>";
        Assess(schema, rows, true);
        Assess(schema, rows.Replace("target='y'", "target='z' other='y'"), false);
        Assess(schema, rows.Replace("target='y'", "other='z'"), true);
        Assess(schema, rows.Replace("target='y'", "target=''"), false);
        Assess(schema, rows.Replace("target='y'", "target='x'").Replace(">y<", ">x<"), false);
        Assess(schema, rows.Replace("<link target='x'/>", ""), false);
    }

    /// <summary>Distinguishes the declared row limit from the assessment capacity.</summary>
    [Fact]
    public void RowLimits()
    {
        static string Rows(int count) => "<root>" + string.Concat(Enumerable.Range(1, count)
            .Select(i => $"<row><link target='{i}'/><id>{i}</id></row>")) + "</root>";
        Assess(Schema("3"), Rows(4), false);
        Assess(Schema("unbounded"), Rows(16), true);
        Assess(Schema("unbounded"), Rows(17), true, unsupported: true);
    }

    /// <summary>Checks that unsupported selector shapes never fall back to a partial match.</summary>
    /// <param name="step">Original path or field.</param>
    /// <param name="replacement">Unbound or unsupported expression.</param>
    [Theory]
    [InlineData(".//row/link", ".//row/link/more")]
    [InlineData(".//row/link", ".//different/link")]
    [InlineData(".//row/link", ".//row/id")]
    [InlineData("@target", "@missing")]
    [InlineData("@target", "target")]
    public void OutsideProfile(string step, string replacement)
    {
        var schema = Schema("3").Replace(step, replacement);
        var scalar = NativeSchemaSession.Create(schema, Options);
        var node = NativeSchemaNodeDataSession.Create(schema, Options);
        using var session = scalar.Value;
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Outcome);
    }

    /// <summary>Checks the unchanged upstream case with a derived attribute selected by xsi:type.</summary>
    [Fact]
    public void OriginalMixedExtension()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json");
        using var request = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(path));
        var group = request.RootElement.EnumerateArray().Single(g =>
            g.GetProperty("id").GetString() == "MS-IdentityConstraint2006-07-15/idH034");
        var schema = group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
        Assess(schema, group.GetProperty("cases")[0].GetProperty("instance").GetString()!, true);
    }

    /// <summary>Checks mixed text, absence, extension blocking and per-row type selection.</summary>
    /// <param name="maximum">Maximum row count in the schema.</param>
    [Theory]
    [InlineData("3")]
    [InlineData("unbounded")]
    public void MixedExtension(string maximum)
    {
        var schema = Schema(maximum).Replace("name=\"Link\">", "name=\"Link\" mixed=\"true\">");
        const string rows = "<root xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'>" +
            "<row><link other='z' target='b'>different</link><id>a</id></row>" +
            "<row><link>absent</link><id>b</id></row></root>";
        Assess(schema, rows, true);
        Assess(schema, rows.Replace("target='b'>different", "target='z'>b"), false);
        Assess(schema, rows.Replace("different", "<unexpected/>"), false);
        schema = schema.Replace("<xs:attribute name=\"target\"", """
            </xs:complexType><xs:complexType name="Extra" mixed="true">
            <xs:complexContent><xs:extension base="Link"><xs:attribute name="target"
            """).Replace("type=\"xs:string\"/></xs:complexType>",
                "type=\"xs:string\"/></xs:extension></xs:complexContent></xs:complexType>");
        var instance = rows.Replace("target=", "xsi:type='Extra' target=");
        Assess(schema, instance, true);
        Assess(schema, instance.Replace("target='b'", "target='z'"), false);
        Assess(schema, rows, false);
        Assess(schema, instance.Replace("Extra", "Row"), false);
        Assess(schema.Replace("type=\"Link\"", "type=\"Link\" block=\"extension\""), instance, false);
        Assess(schema.Replace("type=\"Link\"", "type=\"Extra\""), rows, true);
    }

    /// <summary>Checks the mixed scalar budget independently of the schema maximum.</summary>
    [Fact]
    public void MixedCapacity()
    {
        var schema = Schema("unbounded").Replace("name=\"Link\">", "name=\"Link\" mixed=\"true\">");
        static string Rows(int count) => "<root>" + string.Concat(Enumerable.Range(1, count)
            .Select(i => $"<row><link target='{i}'>text</link><id>{i}</id></row>")) + "</root>";
        Assess(schema, Rows(8), true);
        Assess(schema, Rows(9), true, unsupported: true);
    }

    private static void Assess(string schema, string xml, bool valid, bool unsupported = false)
    {
        const string root = "https://example.org/nested-reference.xsd";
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
