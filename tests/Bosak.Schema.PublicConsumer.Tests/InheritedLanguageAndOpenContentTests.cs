// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests inherited language selectors and explicit open content.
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
public sealed class InheritedLanguageAndOpenContentTests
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
    [InlineData("CTA/cta0010")]
    [InlineData("CTA/cta0011")]
    [InlineData("Open/open004")]
    [InlineData("Open/open031")]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Assess(Schema(id), item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    /// <summary>Checks chapter-local precedence and sibling isolation.</summary>
    [Fact]
    public void LocalOverride()
    {
        var schema = Schema("CTA/cta0010");
        const string first = "<chap lang='fr'><fr/></chap>";
        Assess(schema, $"<doc lang='de'>{first}<chap><de/></chap></doc>", true);
        Assess(schema, $"<doc lang='de'>{first}<chap><fr/></chap></doc>", false);
        Assess(schema, $"<doc>{first}<chap><fr/></chap></doc>", false);
        Assess(schema, "<doc lang='de'><chap lang=''><de/></chap></doc>", false);
    }

    /// <summary>Checks that the reference controls inheritance and retains language validation.</summary>
    [Fact]
    public void ReferenceUse()
    {
        var schema = Schema("CTA/cta0011");
        const string xml = "<doc lang='fr'><chap><fr/></chap></doc>";
        Assess(schema, xml, true);
        Assess(schema.Replace("inheritable=\"true\"", "inheritable=\"false\""), xml, false);
        Assess(schema, "<doc lang='de'><chap lang='fr'><fr/></chap></doc>", false);
        Assess(schema, "<doc lang='1'><chap><de/></chap></doc>", false);
        Assess(schema, "<doc><chap><fr/></chap></doc>", false);
    }

    private const string Extra = "<extra xmlns='http://open.com/'>42</extra>";

    /// <summary>Checks both sides of the explicit wildcard boundary.</summary>
    [Fact]
    public void Wildcard()
    {
        var closed = Schema("Open/open004");
        var extension = Schema("Open/open031");
        Assess(closed, "<doc><a/><c/></doc>", true);
        Assess(closed, $"<doc>{Extra}<a/></doc>", false);
        Assess(closed, "<doc><c/><a/></doc>", false);
        Assess(extension, $"<doc>{Extra}<a/>{Extra}<a/><c/>{Extra}</doc>", true);
        Assess(extension, $"<doc>{Extra}</doc>", false);
        Assess(extension, "<doc><a/><x xmlns='http://nonempty.com/'/></doc>", false);
        Assess(extension, "<doc><a/><c/><b/></doc>", false);
    }

    /// <summary>Checks assessment bounds on repeated chapters and interleaved children.</summary>
    /// <param name="id">Original group identifier.</param>
    /// <param name="row">Repeated child.</param>
    [Theory]
    [InlineData("CTA/cta0011", "<chap><fr/></chap>")]
    [InlineData("Open/open031", "<a/>")]
    public void Limits(string id, string row)
    {
        var schema = Schema(id);
        var start = id.StartsWith("CTA/", StringComparison.Ordinal) ? "<doc lang='fr'>" : "<doc>";
        var rows = string.Concat(Enumerable.Repeat(row, 16));
        Assess(schema, $"{start}{rows}</doc>", true);
        Assess(schema, $"{start}{rows}{row}</doc>", true, unsupported: true);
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
            Assert.True(compile == scalar.Outcome, $"Direct={direct}, {string.Join(", ", scalar.Diagnostics.Select(d => d.Message))}");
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
