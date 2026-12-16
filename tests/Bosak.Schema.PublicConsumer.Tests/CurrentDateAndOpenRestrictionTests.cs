// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests strict date assertion facets and closed or empty open-content restrictions.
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
public sealed class CurrentDateAndOpenRestrictionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    private static string DateSchema(string expression) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="d"><xs:simpleType><xs:restriction base="xs:date">
            <xs:assertion test="{expression}"/>
          </xs:restriction></xs:simpleType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks original instances at the historical dates and after the list dates.</summary>
    /// <param name="id">Original group identifier.</param>
    [Theory]
    [InlineData("Assert/assert_032")]
    [InlineData("Assert/assert_034")]
    [InlineData("Assert/assert-simple001")]
    [InlineData("Open/open014")]
    [InlineData("Open/open020")]
    public void Original(string id)
    {
        var item = Group(id).GetProperty("cases")[0];
        var expected = item.GetProperty("expected").GetString() == "valid";
        foreach (var year in new[] { 1970, 2001, 2026 })
        {
            var date = new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero);
            Assess(Schema(id), item.GetProperty("instance").GetString()!,
                id == "Assert/assert_034" && year < 2009 || expected, context: new(date, 0));
        }
    }

    /// <summary>Checks date equality, explicit zones and the implicit timezone for local dates.</summary>
    /// <param name="op">Strict date operator.</param>
    /// <param name="value">Input date.</param>
    /// <param name="offset">Implicit timezone in minutes.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("lt", "2000-12-31", 60, true)]
    [InlineData("lt", "2001-01-01", 60, false)]
    [InlineData("gt", "2001-01-01", 60, false)]
    [InlineData("gt", "2001-01-02", 60, true)]
    [InlineData("lt", "2001-01-01", 120, true)]
    [InlineData("gt", "2001-01-01", 0, true)]
    [InlineData("gt", "2001-01-01Z", 120, true)]
    [InlineData("lt", "2001-01-01+02:00", -600, true)]
    [InlineData("lt", "2001-01-01+01:00", 0, false)]
    [InlineData("gt", "2001-02-29", 60, false)]
    public void Dates(string op, string value, int offset, bool valid)
    {
        var now = new DateTimeOffset(2001, 1, 1, 0, 30, 0, TimeSpan.FromHours(1));
        Assess(DateSchema($" $value  {op} current-date ( ) "), $"<d>{value}</d>", valid, context: new(now, offset));
    }

    /// <summary>Checks that successive calls on each session see their own assessment date.</summary>
    [Fact]
    public void Reuse()
    {
        var schema = DateSchema("$value lt current-date()");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        foreach (var delta in new[] { 0, 1, 0 })
        {
            var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch.AddDays(delta), 0);
            var expected = delta == 1 ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            var a = scalar.Assess("<d>1970-01-01</d>", context);
            var b = nodes.Assess("<d>1970-01-01</d>", context);
            using var document = a.Value;
            using var tree = b.Value;
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
        }
    }

    /// <summary>Rejects expressions outside the strict date profile.</summary>
    /// <param name="expression">Unsupported XPath expression.</param>
    [Theory]
    [InlineData("$value lt current-dateTime()")]
    [InlineData("$value gt current-date(1)")]
    [InlineData("$value eq current-date()")]
    [InlineData("$value lt current-date() or true()")]
    public void Unsupported(string expression) => Assess(DateSchema(expression), "<d/>", null);

    private const string Extra = "<e xmlns='http://open.com/'>42</e>";

    /// <summary>Checks removed declarations, text and the remaining wildcard namespaces.</summary>
    /// <param name="id">Original group identifier.</param>
    /// <param name="body">Element body.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("Open/open014", "<a/>", true)]
    [InlineData("Open/open014", "", false)]
    [InlineData("Open/open014", "<a/>" + Extra, false)]
    [InlineData("Open/open014", "<a/><b/>", false)]
    [InlineData("Open/open014", "<a/><a/>", false)]
    [InlineData("Open/open020", "", true)]
    [InlineData("Open/open020", "  " + Extra, true)]
    [InlineData("Open/open020", Extra + "text", false)]
    [InlineData("Open/open020", "<a/>", false)]
    [InlineData("Open/open020", "<e xmlns='urn:outside'/>", false)]
    public void Restriction(string id, string body, bool valid) => Assess(Schema(id), $"<doc>{body}</doc>", valid);

    /// <summary>Checks both wildcard modes at and beyond the assessment ceiling.</summary>
    /// <param name="mode">Allowed wildcard mode.</param>
    [Theory]
    [InlineData("interleave")]
    [InlineData("suffix")]
    public void EmptyLimit(string mode)
    {
        var schema = Schema("Open/open020").Replace("mode=\"interleave\"", $"mode=\"{mode}\"");
        var body = string.Concat(Enumerable.Repeat(Extra, 16));
        Assess(schema, $"<doc>{body}</doc>", true);
        Assess(schema, $"<doc>{body}{Extra}</doc>", true, unsupported: true);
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
