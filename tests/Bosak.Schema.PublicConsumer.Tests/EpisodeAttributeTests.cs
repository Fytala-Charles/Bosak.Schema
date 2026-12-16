// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests fixed assessment dates and presence checks on simple-content attributes.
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
public sealed class EpisodeAttributeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string DateCase = "assertion/d4_3_15ii11";
    private const string Atomic = "assertion/d4_3_15ii19";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(DateCase)]
    [InlineData(Atomic)]
    public void Original(string id)
    {
        var item = Group(id).GetProperty("cases")[0];
        Assert.Equal("invalid", item.GetProperty("expected").GetString());
        var xml = item.GetProperty("instance").GetString()!;
        Assess(Schema(id), xml, false, new NativeSchemaAssessmentContext(new DateTimeOffset(2001, 1, 1, 0, 0, 0, TimeSpan.Zero), 0));
        Assess(Schema(id), xml, id == DateCase);
    }

    /// <summary>Compares local midnights with explicit and implicit timezone offsets.</summary>
    /// <param name="value">Optional date.</param>
    /// <param name="offset">Current date offset in minutes.</param>
    /// <param name="zone">Implicit offset in minutes.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(null, 0, 0, false)]
    [InlineData("1969-12-31", 0, 0, false)]
    [InlineData("1970-01-01", 0, 0, true)]
    [InlineData("1970-01-02", 0, 0, true)]
    [InlineData("1970-01-01", 0, 60, false)]
    [InlineData("1970-01-01", 60, 60, true)]
    [InlineData("1970-01-01Z", 0, 840, true)]
    [InlineData("1970-01-01+01:00", 0, -60, false)]
    [InlineData("1970-01-01-01:00", -60, 0, true)]
    [InlineData("1970-01-01Z", -60, 0, false)]
    [InlineData("1970-01-02+14:00", -840, 0, false)]
    [InlineData("1970-02-29", 0, 0, false)]
    [InlineData("10000-01-01", 0, 0, true)]
    public void Dates(string? value, int offset, int zone, bool valid)
    {
        var now = new DateTimeOffset(1970, 1, 1, 23, 59, 59, TimeSpan.FromMinutes(offset));
        var attr = value is null ? "" : $" date='{value}'";
        Assess(Schema(DateCase), $"<root{attr}><ele>text</ele></root>", valid, new NativeSchemaAssessmentContext(now, zone));
    }

    /// <summary>Uses the supplied episode independently for successive assessments.</summary>
    [Fact]
    public void Reuse()
    {
        const string xml = "<root date='1970-01-01'><ele>text</ele></root>";
        using var scalar = NativeSchemaSession.Create(Schema(DateCase), Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema(DateCase), Options).Value!;
        foreach (var day in new[] { 0, 1, 0 })
        {
            var episode = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch.AddDays(day), 0);
            var expected = day == 0 ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            var first = scalar.Assess(xml, episode);
            var second = node.Assess(xml, episode);
            using var document = first.Value;
            using var tree = second.Value;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }

    /// <summary>Tests node presence independently of the attribute text.</summary>
    /// <param name="basis">Simple-content base.</param>
    /// <param name="attribute">Optional attribute XML.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("string", "", false)]
    [InlineData("string", " attr=''", true)]
    [InlineData("string", " attr='false'", true)]
    [InlineData("anyAtomicType", "", false)]
    [InlineData("anyAtomicType", " attr=''", true)]
    [InlineData("anyAtomicType", " attr='0'", true)]
    [InlineData("anyAtomicType", " attr='value' other='x'", false)]
    public void Presence(string basis, string attribute, bool valid) =>
        Check(Atomic, $"<root{attribute}>text</root>", valid, "xs:anyAtomicType", "xs:" + basis);

    /// <summary>Retains the full textual value without guessing the primitive type.</summary>
    /// <param name="text">Element text.</param>
    [Theory]
    [InlineData("001.50")]
    [InlineData(" true ")]
    [InlineData("")]
    public void Readback(string text)
    {
        using var session = NativeSchemaNodeDataSession.Create(Schema(Atomic), Options).Value!;
        using var document = session.Assess($"<root attr=''>{text}</root>", Context).Value!;
        Assert.Equal(text, Assert.Single(document.ReadElementItems([])).StringValue);
        Assert.Equal("", Assert.Single(document.ReadAttributeItems([], "", "attr")).StringValue);
    }

    /// <summary>Rejects unsupported bindings and expressions.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="source">Fragment to change.</param>
    /// <param name="replacement">Unsupported expression.</param>
    [Theory]
    [InlineData(DateCase, "@date", "@other")]
    [InlineData(DateCase, " le ", " ge ")]
    [InlineData(DateCase, "current-date()", "current-dateTime()")]
    [InlineData(DateCase, "xs:date", "xs:string")]
    [InlineData(Atomic, "@attr", "@other")]
    [InlineData(Atomic, "@attr", "not(@attr)")]
    [InlineData(Atomic, "xs:string", "xs:integer")]
    public void Refusal(string id, string source, string replacement) => Check(id, "", null, source, replacement);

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

    private static void Assess(string schema, string xml, bool? valid, NativeSchemaAssessmentContext? episode = null)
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
            var first = session!.Assess(xml, episode ?? Context);
            var second = nodes!.Assess(xml, episode ?? Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.True(expected == first.Outcome, string.Join(", ", first.Diagnostics.Select(d => d.Message)));
            Assert.True(expected == second.Outcome, string.Join(", ", second.Diagnostics.Select(d => d.Message)));
        }
    }
}
