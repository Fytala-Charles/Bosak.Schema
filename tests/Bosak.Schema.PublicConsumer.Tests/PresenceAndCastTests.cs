// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests attribute presence and integer casts in repeated local type alternatives.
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
public sealed class PresenceAndCastTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Presence = "TypeAlternativeTests/s3_12v08";
    private const string Numeric = "TypeAlternativeTests/s3_12v10";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(Presence)]
    [InlineData(Numeric)]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Check(id, item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    /// <summary>Checks attribute node presence before branch-specific content validation.</summary>
    /// <param name="children">Repeated local entries.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<child>text</child>", true)]
    [InlineData("<child type1='false' type2='0'>text</child>", true)]
    [InlineData("<child type1='false'>true</child>", true)]
    [InlineData("<child type1='false'>2</child>", false)]
    [InlineData("<child type2='false'>2147483647</child>", true)]
    [InlineData("<child type2='1'>2147483648</child>", false)]
    [InlineData("<child type2='1'>false</child>", false)]
    [InlineData("<child type1='wrong' type2='true'>text</child>", false)]
    [InlineData("<child type1='true' type2='true'><x/></child>", false)]
    [InlineData("<child type2='true'>1</child><child>text</child><child type1='0'>no</child>", false)]
    [InlineData("", false)]
    public void Flags(string children, bool valid) => Check(Presence, Wrap(Presence, children), valid);

    /// <summary>Checks integer conversion, fallback and restriction failures.</summary>
    /// <param name="left">First optional value.</param>
    /// <param name="right">Second optional value.</param>
    /// <param name="content">Dimension text.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("2", "1", "lrectangle", true)]
    [InlineData("2", "1", "square", false)]
    [InlineData("+01", " 1 ", "square", true)]
    [InlineData("+01", "1", "other", false)]
    [InlineData("-1", "-2", "lrectangle", true)]
    [InlineData("2147483647", "-2147483648", "other", false)]
    [InlineData("2147483648", "1", "other", true)]
    [InlineData("1", "-2147483649", "other", true)]
    [InlineData("1.0", "1", "other", true)]
    [InlineData("2", "1.1", "other", true)]
    [InlineData("bad", "bad", "other", true)]
    [InlineData("1", "2", "other", true)]
    [InlineData(null, "2", "other", true)]
    [InlineData("2", null, "other", true)]
    [InlineData(null, null, "other", true)]
    public void Casts(string? left, string? right, string content, bool valid)
    {
        var length = left is null ? "" : $" length='{left}'";
        var width = right is null ? "" : $" width='{right}'";
        Check(Numeric, Wrap(Numeric, $"<dimension{length}{width}>{content}</dimension>"), valid);
    }

    /// <summary>Distinguishes declared bounds from assessment capacity.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="row">A valid entry.</param>
    [Theory]
    [InlineData(Presence, "<child type1='0'>true</child>")]
    [InlineData(Numeric, "<dimension length='1' width='1'>square</dimension>")]
    public void Capacity(string id, string row)
    {
        string Doc(int size) => Wrap(id, string.Concat(Enumerable.Repeat(row, size)));
        Check(id, Doc(2), true, "unbounded", "2");
        Check(id, Doc(3), false, "unbounded", "2");
        Check(id, Doc(16), true);
        Assess(Schema(id), Doc(17), true, unsupported: true);
    }

    /// <summary>Refuses undeclared selectors, inconsistent operands and unsupported casts.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="source">Fragment to change.</param>
    /// <param name="replacement">Unsupported expression.</param>
    [Theory]
    [InlineData(Presence, "@type1 and @type2", "@type1 or @type2")]
    [InlineData(Presence, "@type1", "@missing")]
    [InlineData(Presence, "@type1 and @type2", "@type1 and @type1")]
    [InlineData(Numeric, "cast as xs:int", "cast as xs:float")]
    [InlineData(Numeric, "xs:int(@length)", "xs:int(@width)")]
    [InlineData(Numeric, "@width", "@missing")]
    public void Refusal(string id, string source, string replacement) => Check(id, "", null, source, replacement);

    private static string Wrap(string id, string content)
    {
        var name = id == Presence ? "root" : "shape";
        return $"<n:{name} xmlns:n='tns'>{content}</n:{name}>";
    }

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
            var first = session!.Assess(xml, Context);
            var second = nodes!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = unsupported ? NativeSchemaOutcome.Unsupported : valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.True(expected == first.Outcome, string.Join(", ", first.Diagnostics.Select(d => d.Message)));
            Assert.True(expected == second.Outcome, string.Join(", ", second.Diagnostics.Select(d => d.Message)));
        }
    }
}
