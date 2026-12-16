// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests interleaved all extensions and skip wildcard namespace unions.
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
public sealed class InterleaveExtensionTests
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
    [InlineData("PopenContent/s3_4_1v10")]
    [InlineData("Open/open047")]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Assess(Schema(id), item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    /// <summary>Checks combined all members in arbitrary order with lax content.</summary>
    /// <param name="body">Content of the derived type.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<z>1</z><extra/><y>2</y><x>3</x>", true)]
    [InlineData("<z>1</z><extra/><y>2</y>", false)]
    [InlineData("<x>1</x><z>bad</z><y>3</y>", false)]
    [InlineData("<extra/><z>1</z><y>2</y><x>bad</x>", false)]
    public void Members(string body, bool valid) =>
        Assess(Schema("PopenContent/s3_4_1v10"), $"<a:root xmlns:a='a'><p>{body}</p></a:root>", valid);

    /// <summary>Checks the union and precedence of reachable local declarations over skip.</summary>
    /// <param name="body">Sequence with interleaved leaves.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<x xmlns='http://open.com/'/><a/><x/><a/><b>23</b><d/>", true)]
    [InlineData("<a/><x xmlns='http://disallowed.com/'/>", false)]
    [InlineData("<a/><x xmlns='urn:other'/><b>bad</b>", false)]
    [InlineData("<a/><b>2147483648</b>", false)]
    [InlineData("<a/><b xmlns='http://open.com/'>bad</b><c/>", true)]
    [InlineData("<a/><d/><b>bad</b>", true)]
    [InlineData("<b>23</b><x/>", false)]
    public void NamespaceUnion(string body, bool valid) =>
        Assess(Schema("Open/open047"), $"<doc>{body}</doc>", valid);

    /// <summary>Checks overlap, disjoint sets and an empty exclusion set.</summary>
    [Fact]
    public void SetDifference()
    {
        var schema = Schema("Open/open047");
        const string xml = "<doc><a/><x xmlns='http://disallowed.com/'/></doc>";
        Assess(schema.Replace("namespace=\"http://open.com/\"", "namespace=\"http://open.com/ http://disallowed.com/\""), xml, true);
        var disjoint = schema.Replace("namespace=\"http://open.com/\"", "namespace=\"urn:other\"");
        Assess(disjoint, xml, false);
        Assess(disjoint, "<doc><a/><x xmlns='http://open.com/'/></doc>", false);
    }

    /// <summary>Checks both sides of the shared child budget.</summary>
    [Fact]
    public void Limits()
    {
        var schema = Schema("Open/open047");
        var rows = string.Concat(Enumerable.Repeat("<a/><extra/>", 8));
        Assess(schema, $"<doc>{rows}</doc>", true);
        Assess(schema, $"<doc>{rows}<a/></doc>", true, unsupported: true);
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Assess(string schema, string xml, bool valid, bool unsupported = false)
    {
        const string root = "https://example.org/interleave.xsd";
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
