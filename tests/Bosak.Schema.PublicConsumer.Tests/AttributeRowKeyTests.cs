// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests attribute keys and list references on repeated simple-content elements.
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
public sealed class AttributeRowKeyTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the unchanged original instances through direct and catalog sessions.</summary>
    /// <param name="id">Original group identifier.</param>
    [Theory]
    [InlineData("Id/id022")]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Assess(Schema(id), item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    /// <summary>Checks normalized Name keys, reference cardinality and forward lookup.</summary>
    /// <param name="rows">Selected rows in document order.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<para key='a' ref=' b '>first</para><para key=' b '/>", true)]
    [InlineData("<para key='a' ref='a'/>", true)]
    [InlineData("<para key='a'/><para key='A'/>", true)]
    [InlineData("<para key='a'/><para key=' a '/>", false)]
    [InlineData("<para key='a' ref='A'/>", false)]
    [InlineData("<para key='a' ref='a a'/>", false)]
    [InlineData("<para key='a' ref='  '/>", false)]
    [InlineData("<para ref='a'/>", false)]
    [InlineData("<para key='1'/>", false)]
    [InlineData("", false)]
    public void Reference(string rows, bool valid) => Assess(Schema("Id/id022"), $"<doc>{rows}</doc>", valid);

    /// <summary>Checks finite and unbounded repetition on inline string rows.</summary>
    /// <param name="maximum">Declared occurrence limit.</param>
    /// <param name="reference">Whether to include the key reference.</param>
    [Theory]
    [InlineData("3", true)]
    [InlineData("3", false)]
    [InlineData("unbounded", true)]
    [InlineData("unbounded", false)]
    public void Inline(string maximum, bool reference)
    {
        const string keyref = """<xs:keyref name="r" refer="k"><xs:selector xpath="line"/><xs:field xpath="@target"/></xs:keyref>""";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="rows"><xs:complexType><xs:sequence>
                <xs:element name="line" maxOccurs="{maximum}"><xs:complexType><xs:simpleContent>
                  <xs:extension base="xs:string">
                    <xs:attribute name="id" type="xs:string" use="required"/>
                    <xs:attribute name="target" type="xs:string"/>
                  </xs:extension>
                </xs:simpleContent></xs:complexType></xs:element>
              </xs:sequence></xs:complexType>
                <xs:key name="k"><xs:selector xpath="line"/><xs:field xpath="@id"/></xs:key>
                {(reference ? keyref : "")}
              </xs:element>
            </xs:schema>
            """;
        Assess(schema, "<rows><line id=' x '/><line id='x' target=' x '/></rows>", true);
        Assess(schema, "<rows><line id=' x ' target='x'/></rows>", !reference);
        Assess(schema, "<rows><line id='x'/><line id='x'/></rows>", false);
        Assess(schema, "<rows><line id='a'/><line id='b'/><line id='c'/><line id='d'/></rows>", maximum == "unbounded");
    }

    /// <summary>Checks the row ceiling and the scope of keys on a reused session.</summary>
    [Fact]
    public void LimitsAndReuse()
    {
        var schema = Schema("Id/id022");
        var rows = string.Concat(Enumerable.Range(0, 16).Select(i => $"<para key='k{i}' ref='k15'/>"));
        Assess(schema, $"<doc>{rows}</doc>", true);
        Assess(schema, $"<doc>{rows}<para key='extra'/></doc>", true, unsupported: true);
        using var session = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        using var tree = session.Assess($"<doc>{rows}</doc>", Context).Value!;
        Assert.Equal("k15", tree.ReadAttributeItems([0], "", "ref").Single().StringValue);
        Assert.Equal(NativeSchemaOutcome.Invalid, session.Assess("<doc><para key='a' ref='k15'/></doc>", Context).Outcome);
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Assess(string schema, string xml, bool valid, bool unsupported = false)
    {
        const string root = "https://example.org/row-keys.xsd";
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
