// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks recursive model groups, temporal union assertions and inline all interleave.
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
public sealed class GroupAndUnionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Retains the five original W3C instance verdicts.</summary>
    /// <param name="id">Original selection group.</param>
    /// <param name="index">Index within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("Override/over007", 0, false)]
    [InlineData("Assert/assert-simple006", 0, false)]
    [InlineData("Assert/assert-simple006", 1, true)]
    [InlineData("Open/open008", 0, false)]
    [InlineData("Open/open008", 1, true)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks that recursion uses the replacement at every depth.</summary>
    /// <param name="children">Content of the outer section.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<head/>", true)]
    [InlineData("<head/><section nr='1.1'><head>child</head></section><section nr='1.2'><head/></section>", true)]
    [InlineData("<head/><section nr='2'><head/><section nr='3'><head/></section></section>", true)]
    [InlineData("<head/><foot/>", false)]
    [InlineData("<head/><section nr='1.1'><head/><foot/></section>", false)]
    [InlineData("<head/><section><head/></section>", false)]
    [InlineData("<head/><section nr='bad'><head/></section>", false)]
    [InlineData("<head/><hhh/>", false)]
    [InlineData("", false)]
    public void RecursiveGroup(string children, bool valid) =>
        Check("Override/over007", $"<section nr='1'>{children}</section>", valid);

    /// <summary>Checks the typed year after dateTime parsing and union member selection.</summary>
    /// <param name="value">Input date or dateTime.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("2008-02-29", true)]
    [InlineData(" 2008-02-29Z ", true)]
    [InlineData("2008-01-01T00:00:00+14:00", true)]
    [InlineData("2008-02-30", false)]
    [InlineData("2007-12-31T24:00:00", true)]
    [InlineData("2008-12-31T24:00:00Z", false)]
    [InlineData("2009-01-01", false)]
    [InlineData("-2008-01-01", false)]
    public void YearPrefix(string value, bool valid) =>
        Check("Assert/assert-simple006", $"<outer><value>{value}</value></outer>", valid);

    /// <summary>Checks another prefix, zero padding and sequence-wide evaluation.</summary>
    [Fact]
    public void DifferentPrefix()
    {
        Check("Assert/assert-simple006", "<outer><value>0001-01-01</value><value>0099-01-01T12:00:00</value></outer>",
            true, "'2008'", "'00'");
        Check("Assert/assert-simple006", "<outer><value>0001-01-01</value><value>0100-01-01</value></outer>",
            false, "'2008'", "'00'");
    }

    /// <summary>Checks per-name occurrence counts across interleaved lax elements.</summary>
    /// <param name="children">Input in document order.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<a/>", true)]
    [InlineData("<c/><a/><b/><a/>", true)]
    [InlineData("<x xmlns='http://open.com/'/><a/><b/><y xmlns='http://open.com/'/><a/>", true)]
    [InlineData("<c/><b/>", false)]
    [InlineData("<a/><b/><a/><a/>", false)]
    [InlineData("<a/><b/><x xmlns='http://open.com/'/><b/>", false)]
    [InlineData("<a/><x xmlns='http://closed.com/'/>", false)]
    [InlineData("<a/><x/>", false)]
    public void Interleave(string children, bool valid) =>
        Check("Open/open008", $"<doc>{children}</doc>", valid);

    /// <summary>Refuses unresolved groups, unsupported expressions and overlapping wildcards.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Unsupported fragment.</param>
    [Theory]
    [InlineData("Override/over007", "ref=\"g\"", "ref=\"unresolved\"")]
    [InlineData("Override/over007", "ref=\"section\"", "ref=\"other\"")]
    [InlineData("Assert/assert-simple006", "'2008'", "'2008-'")]
    [InlineData("Assert/assert-simple006", "starts-with", "ends-with")]
    [InlineData("Open/open008", "http://open.com/", "##any")]
    [InlineData("Open/open008", "maxOccurs=\"2\"", "maxOccurs=\"3\"")]
    public void Refusal(string id, string before, string after) => Check(id, "", null, before, after);

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null)
    {
        var group = Group(id);
        var root = group.GetProperty("rootUri").GetString()!;
        var catalog = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        if (before is not null)
        {
            Assert.Contains(before, catalog[root], StringComparison.Ordinal);
            catalog[root] = catalog[root].Replace(before, after, StringComparison.Ordinal);
        }
        foreach (var direct in catalog.Count == 1 ? new[] { false, true } : new[] { false })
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
            var expected = valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }
}
