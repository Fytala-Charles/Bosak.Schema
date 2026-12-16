// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks parent integer assertions, Boolean selection and date attribute overrides.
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
public sealed class IntegerAndAttributeTests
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
    [InlineData("Assert/assert_013", 0, true)]
    [InlineData("Override/over005", 0, false)]
    [InlineData("Override/over005", 1, true)]
    [InlineData("VC/vc_007", 0, false)]
    [InlineData("VC/vc_007", 1, true)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Separates the parent bound from both local assertions and the built-in int bounds.</summary>
    /// <param name="value">Input integer.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("398", true)]
    [InlineData("399", false)]
    [InlineData("400", false)]
    [InlineData("498", false)]
    [InlineData("-2147483648", true)]
    [InlineData("-2147483650", false)]
    public void OwnerBound(string value, bool valid) =>
        Check("Assert/assert_013", $"<Example><even-number>{value}</even-number></Example>", valid,
            "even-number lt 500", "even-number lt 400");

    /// <summary>Checks missing dates, leap years, required children and repeated content.</summary>
    /// <param name="xml">Document to assess.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<doc><para/></doc>", false)]
    [InlineData("<doc code='2024-02-29'><para>one</para><para>two</para></doc>", true)]
    [InlineData("<doc code='2023-02-29'><para/></doc>", false)]
    [InlineData("<doc code='2024-02-29'/>", false)]
    public void Attribute(string xml, bool valid) => Check("Override/over005", xml, valid);

    /// <summary>Checks Boolean casting, error fallback, inherited value bounds and parity.</summary>
    /// <param name="xml">Document to assess.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<test v2='1'>2</test>", true)]
    [InlineData("<test v2=' true '>4</test>", true)]
    [InlineData("<test v2='false'>2</test>", false)]
    [InlineData("<test v2='0'>2</test>", false)]
    [InlineData("<test v2='bad'>2</test>", false)]
    [InlineData("<test>2</test>", false)]
    [InlineData("<test v2='true'>0</test>", false)]
    [InlineData("<test v2='true'>-2</test>", false)]
    [InlineData("<test v2='true'>3</test>", false)]
    [InlineData("<test v2='true' other='x'>2</test>", false)]
    public void Selector(string xml, bool valid) => Check("VC/vc_007", xml, valid);

    /// <summary>Checks that unsupported shapes cannot silently select a different plan.</summary>
    /// <param name="id">Source group.</param>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("VC/vc_007", "@v2 cast", "@absent cast")]
    [InlineData("VC/vc_007", "xs:error", "xs:string")]
    [InlineData("VC/vc_007", "as xs:boolean", "as xs:int")]
    [InlineData("Override/over005", "name=\"code\"", "name=\"other\"")]
    [InlineData("Override/over005", "xs:date", "xs:boolean")]
    [InlineData("Assert/assert_013", "even-number lt 500", "exists(even-number)")]
    [InlineData("Assert/assert_013", "even-number lt 500", "missing lt 500")]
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
