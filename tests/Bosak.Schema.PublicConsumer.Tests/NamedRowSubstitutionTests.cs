// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests named identity rows and selection by actual substitution member name.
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
public sealed class NamedRowSubstitutionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    private const string Id = "MS-IdentityConstraint2006-07-15/idH029";

    /// <summary>Checks the unchanged original instance against both public sessions.</summary>
    [Fact]
    public void Original() => Assess(Schema(Id), Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!, true);

    private static string Rows(string selector, string maximum = "unbounded") => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element ref="head" maxOccurs="{maximum}"/>
            <xs:element ref="target" maxOccurs="{maximum}"/>
          </xs:sequence></xs:complexType>
            <xs:key name="k"><xs:selector xpath="target"/><xs:field xpath="@id"/></xs:key>
            <xs:keyref name="r" refer="k"><xs:selector xpath="{selector}"/><xs:field xpath="@link"/></xs:keyref>
          </xs:element>
          <xs:element name="member" substitutionGroup="head" type="Row"/>
          <xs:element name="head" type="Row"/>
          <xs:complexType name="Row"><xs:attribute name="link" type="xs:string"/></xs:complexType>
          <xs:element name="target"><xs:complexType><xs:attribute name="id" type="xs:string"/></xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks that substitution affects sequence matching and preserves actual selector names.</summary>
    /// <param name="selector">Direct or descendant selector.</param>
    /// <param name="selectMember">Whether the member is selected.</param>
    [Theory]
    [InlineData("head", false)]
    [InlineData(".//head", false)]
    [InlineData("member", true)]
    [InlineData(".//member", true)]
    public void Selectors(string selector, bool selectMember)
    {
        var schema = Rows(selector);
        Assess(schema, "<root><head link='x'/><member link='y'/><target id='x'/></root>", !selectMember);
        Assess(schema, "<root><member link='y'/><head link='x'/><target id='y'/></root>", selectMember);
        Assess(schema, "<root><member link='y'/><target id='x'/></root>", !selectMember);
        Assess(schema, "<root><member/><target id='x'/></root>", true);
        Assess(schema, "<root><member/><target id='x'/><target id='x'/></root>", false);
    }

    /// <summary>Checks the shared particle maximum and the unbounded assessment ceiling.</summary>
    [Fact]
    public void SharedMaximum()
    {
        const string pair = "<head/><member/>";
        var finite = Rows("head", "2");
        Assess(finite, $"<root>{pair}<target id='a'/></root>", true);
        Assess(finite, $"<root>{pair}<head/><target id='a'/></root>", false);
        var eight = string.Concat(Enumerable.Repeat(pair, 4));
        Assess(Rows("head"), $"<root>{eight}<target id='a'/></root>", true);
        Assess(Rows("head"), $"<root>{eight}<member/><target id='a'/></root>", true, unsupported: true);
    }

    /// <summary>Checks that the member retains the declared string attribute in node data.</summary>
    [Fact]
    public void MemberAttribute()
    {
        using var session = NativeSchemaNodeDataSession.Create(Rows("head"), Options).Value!;
        using var tree = session.Assess("<root><member link=' y '/><target id='x'/></root>", Context).Value!;
        Assert.Equal(" y ", tree.ReadAttributeItems([0], "", "link").Single().StringValue);
    }

    /// <summary>Checks that a different named type cannot substitute by structural similarity.</summary>
    [Fact]
    public void DifferentType()
    {
        var schema = Rows("head").Replace("substitutionGroup=\"head\" type=\"Row\"",
            "substitutionGroup=\"head\" type=\"Other\"").Replace("</xs:schema>",
            """<xs:complexType name="Other"><xs:attribute name="link" type="xs:string"/></xs:complexType></xs:schema>""");
        var result = NativeSchemaSession.Create(schema, Options);
        using var session = result.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, result.Outcome);
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Assess(string schema, string xml, bool valid, bool unsupported = false)
    {
        const string root = "https://example.org/named-rows.xsd";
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
