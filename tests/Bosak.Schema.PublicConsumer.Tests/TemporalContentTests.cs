// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests temporal type selection on global elements and substitution members.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercises the original catalogs and isolated controls through both session types.</summary>
public sealed class TemporalContentTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks all original instances through both session surfaces.</summary>
    /// <param name="id">Original group identifier.</param>
    [Theory]
    [InlineData("CTA/cta0040")]
    [InlineData("CTA/cta0041")]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Assess(Schema(id), item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    /// <summary>Checks that only the stamp declaration needs a zone, even when the member comes first.</summary>
    /// <param name="id">Original group identifier.</param>
    /// <param name="plain">Declaration allowing local times.</param>
    /// <param name="stamp">Declaration requiring a timezone.</param>
    [Theory]
    [InlineData("CTA/cta0040", "chap", "appendix")]
    [InlineData("CTA/cta0041", "appendix", "chap")]
    public void ActualDeclaration(string id, string plain, string stamp)
    {
        static string Row(string name, string zone) => $"<{name} type='dateTime'>2012-02-29T11:22:33{zone}</{name}>";
        var schema = Schema(id);
        var local = Row(plain, "");
        var zoned = Row(stamp, "+01:00");
        Assess(schema, local, true);
        Assess(schema, Row(stamp, ""), false);
        Assess(schema, $"<doc>{local}{zoned}{local}</doc>", true);
        Assess(schema, $"<doc>{zoned}{local}{Row(stamp, "")}</doc>", false);
        Assess(schema, "<doc/>", false);
        Assess(schema, "<doc><chap type='other'>text</chap><appendix/></doc>", true);
        Assess(schema, "<doc><chap type='other'><x/></chap></doc>", true, unsupported: true);
        var rows = string.Concat(Enumerable.Repeat(local + zoned, 8));
        Assess(schema, $"<doc>{rows}</doc>", true);
        Assess(schema, $"<doc>{rows}{local}</doc>", true, unsupported: true);
    }

    /// <summary>Checks named branch selection, value access and the finite occurrence bound.</summary>
    [Fact]
    public void NamedContent()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Stamp"><xs:simpleContent><xs:extension base="xs:dateTimeStamp">
                <xs:attribute name="type" type="xs:NCName"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:element name="entry"><xs:alternative test="@type='dateTime'" type="Stamp"/></xs:element>
              <xs:element name="doc"><xs:complexType><xs:sequence>
                <xs:element ref="entry" maxOccurs="2"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        const string row = "<entry type='dateTime'>2001-01-01T00:00:00Z</entry>";
        var xml = $"<doc>{row}{row}</doc>";
        Assess(schema, xml, true);
        Assess(schema, $"<doc>{row}{row}{row}</doc>", false);
        Assess(schema, row.Replace("Z", ""), false);
        Assess(schema.Replace("@type='dateTime'", "@type='date'"), row, null);
        using var session = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        using var tree = session.Assess(xml, Context).Value!;
        Assert.Equal(NativeScalarKind.DateTimeStamp, tree.ReadElementItems([1]).Single().Kind);
        Assert.Equal("dateTime", tree.ReadAttributeItems([0], "", "type").Single().StringValue);
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Assess(string schema, string xml, bool? valid, bool unsupported = false, NativeSchemaAssessmentContext? context = null)
    {
        const string root = "https://example.org/assertions.xsd";
        var catalog = new Dictionary<string, string> { [root] = schema };
        foreach (var direct in new[] { false, true })
        {
            var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
            var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
            using var session = scalar.Value;
            using var nodes = node.Value;
            var compile = valid is null ? NativeSchemaOutcome.Unsupported : NativeSchemaOutcome.Valid;
            Assert.Equal(compile, scalar.Outcome);
            Assert.Equal(compile, node.Outcome);
            if (valid is null) continue;
            var first = session!.Assess(xml, context ?? Context);
            var second = nodes!.Assess(xml, context ?? Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = unsupported ? NativeSchemaOutcome.Unsupported : valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.True(expected == first.Outcome, string.Join(", ", first.Diagnostics.Select(d => d.Message)));
            Assert.True(expected == second.Outcome, string.Join(", ", second.Diagnostics.Select(d => d.Message)));
        }
    }
}
