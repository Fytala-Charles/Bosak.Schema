// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests temporal and chapter fallback types under inherited attribute selection.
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
public sealed class InheritedTypeDefaultTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));

    private const string Temporal = "CTA/cta0014";
    private const string Chapter = "CTA/cta0009";
    private const string DefaultType = """<xs:alternative type="xs:gYearMonth"/>""";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the unchanged original W3C cases through both loading paths.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="index">Index within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Temporal, 0, false)]
    [InlineData(Temporal, 1, true)]
    [InlineData(Chapter, 0, false)]
    [InlineData(Chapter, 1, true)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks that the default applies only when no temporal test matches.</summary>
    /// <param name="xml">Document to assess.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<when>2010-10</when>", true)]
    [InlineData("<when>2010-10-16</when>", false)]
    [InlineData("<when>2010-13</when>", false)]
    [InlineData("<event><when>2010-10</when></event>", true)]
    [InlineData("<event type='other'><when>12:34:56</when></event>", false)]
    [InlineData("<doc type='date'><event><when>2010-10-16</when></event></doc>", true)]
    [InlineData("<doc type='date'><event><when>2010-10</when></event></doc>", false)]
    [InlineData("<doc type='date'><event type='time'><when>12:12:12</when></event></doc>", true)]
    [InlineData("<doc type='date'><event type='other'><when>2010-10-16</when></event></doc>", false)]
    [InlineData("<doc><event type='date'><when>2010-10-16</when></event><event><when>2010-10</when></event></doc>", true)]
    public void TemporalSelection(string xml, bool valid) => Check(Temporal, xml, valid);

    /// <summary>Distinguishes explicit defaults from the original union.</summary>
    [Fact]
    public void UnionFallback()
    {
        Check(Temporal, "<when>2010-10-16</when>", true, DefaultType, "");
        Check(Temporal, "<doc><event><when>2010-10-16</when></event></doc>", true, DefaultType, "");
        Check(Temporal, "", null, DefaultType, "<xs:alternative type='xs:string'/>");
        Check(Temporal, "", null, DefaultType, "<xs:alternative test='true()' type='xs:gYearMonth'/>");
    }

    /// <summary>Checks selection on a single reference owner and the implicit anyType fallback.</summary>
    /// <param name="xml">Document to assess.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<doc lang='de'><chap><de/></chap></doc>", true)]
    [InlineData("<doc lang='fr'><chap><fr/></chap></doc>", true)]
    [InlineData("<doc lang='de'><chap><fr/></chap></doc>", false)]
    [InlineData("<doc lang='de'><chap/></doc>", false)]
    [InlineData("<doc lang='nl'><chap><other>text</other></chap></doc>", true)]
    [InlineData("<doc><chap/></doc>", true)]
    [InlineData("<chap><other/></chap>", true)]
    [InlineData("<doc lang='de'><chap lang='fr'><fr/></chap></doc>", false)]
    [InlineData("<doc lang='de'><chap lang='other'><other/></chap><chap><de/></chap></doc>", true)]
    [InlineData("<doc lang='de'><chap><de/></chap><chap><fr/></chap></doc>", false)]
    public void ChapterSelection(string xml, bool valid) => Check(Chapter, xml, valid);

    /// <summary>Preserves the error fallback and validates a physical selector on its chosen branch.</summary>
    [Fact]
    public void ChapterOverrides()
    {
        var schema = Schema(Chapter);
        var end = schema.LastIndexOf("</xs:element>", StringComparison.Ordinal);
        var error = schema.Insert(end, "<xs:alternative type='xs:error'/>");
        Assess(error, "<doc><chap/></doc>", false);
        Assess(error, "<doc lang='de'><chap><de/></chap></doc>", true);
        var branches = schema.IndexOf("<xs:alternative", StringComparison.Ordinal);
        var declared = schema[..branches] + schema[branches..].Replace("</xs:sequence>", "</xs:sequence><xs:attribute name='lang'/>");
        Assess(declared, "<doc lang='de'><chap lang='fr'><fr/></chap><chap><de/></chap></doc>", true);
        Assess(declared, "<doc lang='de'><chap lang='fr'><de/></chap></doc>", false);
    }

    /// <summary>Checks the bounds of undeclared chapter content.</summary>
    /// <param name="content">Fallback content outside the supported shape.</param>
    [Theory]
    [InlineData("<a/><b/>")]
    [InlineData("<a><b/></a>")]
    [InlineData("<chap/>")]
    public void FallbackLimit(string content) =>
        Assess(Schema(Chapter), $"<doc><chap>{content}</chap></doc>", true, unsupported: true);

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null)
    {
        var schema = Schema(id);
        if (before is not null)
        {
            Assert.Contains(before, schema, StringComparison.Ordinal);
            schema = schema.Replace(before, after, StringComparison.Ordinal);
        }
        Assess(schema, xml, valid);
    }

    private static void Assess(string schema, string xml, bool? valid, bool unsupported = false)
    {
        const string root = "https://example.org/alternatives.xsd";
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
            var first = session!.Assess(xml, Context);
            var second = nodes!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = unsupported ? NativeSchemaOutcome.Unsupported : valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }
}
