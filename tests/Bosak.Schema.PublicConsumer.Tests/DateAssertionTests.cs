// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks date assertions, episode timezones and candidate rejection through both facades.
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
//                      | Charles Korthout | 0.2   | 15-12-2026     | Cover date type overrides, constructor bindings and timezone preservation.               |
//                      | Charles Korthout | 0.3   | 16-12-2026     | Exercise concurrent comparison and castability pattern reuse.                           |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks assertion semantics with both public sessions.</summary>
public sealed class DateAssertionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private const string Root = "https://example.org/date.xsd";

    /// <summary>Checks original assertion failures and ordered union fallback.</summary>
    /// <param name="id">Original assertion group.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("assert-simple007", NativeSchemaOutcome.Invalid)]
    [InlineData("assert-simple008", NativeSchemaOutcome.Invalid)]
    [InlineData("assert_033", NativeSchemaOutcome.Valid)]
    public void Original(string id, NativeSchemaOutcome expected)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json");
        using var request = JsonDocument.Parse(File.ReadAllBytes(path));
        var trial = request.RootElement.EnumerateArray().Single(t => t.GetProperty("id").GetString() == $"Assert/{id}");
        var root = trial.GetProperty("rootUri").GetString()!;
        var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        var xml = trial.GetProperty("cases")[0].GetProperty("instance").GetString()!;
        foreach (var direct in new[] { true, false }) Assess(root, catalog, xml, expected, direct);
    }

    private static (string Root, Dictionary<string, string> Catalog, JsonElement Cases) DateOverride()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json");
        using var request = JsonDocument.Parse(File.ReadAllBytes(path));
        var group = request.RootElement.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "Override/over010");
        return (group.GetProperty("rootUri").GetString()!,
            group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!, group.GetProperty("cases").Clone());
    }

    /// <summary>Applies only the replacement assertion to every occurrence in the original sequence.</summary>
    [Fact]
    public void OriginalDateOverride()
    {
        var (root, catalog, cases) = DateOverride();
        Assert.Equal(2, cases.GetArrayLength());
        foreach (var item in cases.EnumerateArray())
            Assess(root, catalog, item.GetProperty("instance").GetString()!,
                item.GetProperty("expected").GetString() == "valid" ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid, false);
        Assess(root, catalog, "<doc><para>2011-01-01</para><para>2010-01-01</para></doc>", NativeSchemaOutcome.Invalid, false);
        Assess(root, catalog, "<doc><para>2010-01-02</para><para>2011-01-01</para></doc>", NativeSchemaOutcome.Valid, false);
    }

    /// <summary>Rejects missing targets and constructors without a valid source binding.</summary>
    /// <param name="before">Original text in the replacement.</param>
    /// <param name="after">Unsupported replacement text.</param>
    [Theory]
    [InlineData("futureDate", "missing")]
    [InlineData("xs:date($value)", "missing:date($value)")]
    [InlineData("xs:date($value)", "xs:dateTime($value)")]
    public void UnsupportedDateOverride(string before, string after)
    {
        var (root, catalog, _) = DateOverride();
        catalog[root] = catalog[root].Replace(before, after, StringComparison.Ordinal);
        AssertUnsupported(root, catalog);
    }

    private static string Schema(string tests) => $"""
        <x:schema xmlns:x="http://www.w3.org/2001/XMLSchema">
          <x:element name="d"><x:simpleType><x:restriction base="x:date">{tests}</x:restriction></x:simpleType></x:element>
        </x:schema>
        """;

    /// <summary>Checks that parallel compilers keep date bindings and assessment results isolated.</summary>
    [Fact]
    public void ParallelDatePatterns()
    {
        Parallel.For(0, 12, i =>
        {
            var expression = (i % 3) switch
            {
                0 => "$value castable as x:date",
                1 => "$value gt x:date('2010-01-01')",
                _ => "$value lt current-date()"
            };
            var catalog = new Dictionary<string, string> { [Root] = Schema($"<x:assertion test=\"{expression}\"/>") };
            var expected = i % 3 == 0 ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assess(Root, catalog, "<d>2000-02-29</d>", expected, direct: i % 2 == 0);
        });
    }

    /// <summary>Checks each date comparison and the implicit timezone on either operand.</summary>
    /// <param name="test">Assertion expression.</param>
    /// <param name="value">Input date.</param>
    /// <param name="offset">Implicit timezone in minutes.</param>
    /// <param name="valid">Whether the assertion succeeds.</param>
    [Theory]
    [InlineData("$value lt x:date('2010-01-01')", "2010-01-01", 0, false)]
    [InlineData("$value lt x:date('2010-01-01')", "2009-12-31", 0, true)]
    [InlineData("$value lt x:date('2010-01-01')", "2010-01-01Z", -60, true)]
    [InlineData("$value lt x:date('2010-01-01')", "2010-01-01Z", 60, false)]
    [InlineData("$value gt x:date('2010-01-01Z')", "2010-01-01", -60, true)]
    [InlineData("$value le x:date('2010-01-01Z')", "2010-01-01", 0, true)]
    [InlineData("$value ge x:date('2010-01-01')", "2009-12-31", 0, false)]
    [InlineData("$value eq x:date('2010-01-01+01:00')", "2010-01-01", 60, true)]
    [InlineData("$value ne x:date('2010-01-01Z')", "2010-01-01Z", 840, false)]
    [InlineData("$value castable as x:date", "2000-02-29", 0, true)]
    [InlineData(". castable as x:date", "2000-02-29", 0, false)]
    [InlineData("$value eq x:date('2001-02-29')", "2000-02-29", 0, false)]
    [InlineData("x:date($value) gt x:date('2010-01-01')", "2010-01-01", 0, false)]
    [InlineData("x:date ( $value ) gt x:date('2010-01-01')", "2010-01-01Z", 60, true)]
    [InlineData("x:date($value) eq x:date('2010-01-01Z')", "2010-01-01", 0, true)]
    [InlineData("x:date($value) lt x:date('2010-01-01Z')", "2010-01-01+01:00", -60, true)]
    public void Comparison(string test, string value, int offset, bool valid)
    {
        var catalog = new Dictionary<string, string> { [Root] = Schema($"<x:assertion test=\"{test}\"/>") };
        Assess(Root, catalog, $"<d>{value}</d>", valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid, false, offset);
    }

    /// <summary>Refuses unfamiliar expressions and excessive effective predicate counts.</summary>
    /// <param name="expression">Expression inside the test attribute.</param>
    /// <param name="count">Number of assertions.</param>
    [Theory]
    [InlineData("$value lt missing:date('2000-01-01')", 1)]
    [InlineData("$value lt x:dateTime('2000-01-01')", 1)]
    [InlineData("$value castable as x:date", 9)]
    [InlineData("missing:date($value) gt x:date('2010-01-01')", 1)]
    [InlineData("x:date($value) gt current-date()", 1)]
    public void Unsupported(string expression, int count)
    {
        var schema = Schema(string.Concat(Enumerable.Repeat($"<x:assertion test=\"{expression}\"/>", count)));
        var catalog = new Dictionary<string, string> { [Root] = schema };
        AssertUnsupported(Root, catalog);
    }

    private static void AssertUnsupported(string root, Dictionary<string, string> catalog)
    {
        var scalar = NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        var node = NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Outcome);
    }

    private static void Assess(string root, Dictionary<string, string> catalog, string xml,
        NativeSchemaOutcome expected, bool direct, int offset = 0)
    {
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, offset);
        var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
        using var session = scalar.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
        using var nodes = node.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        var result = session!.Assess(xml, context);
        using var value = result.Value;
        var data = nodes!.Assess(xml, context);
        using var nodeValue = data.Value;
        Assert.Equal(expected, result.Outcome);
        Assert.Equal(expected, data.Outcome);
    }
}
