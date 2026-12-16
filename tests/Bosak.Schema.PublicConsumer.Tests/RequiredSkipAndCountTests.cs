// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests inherited count assertions and descendant exclusions on required skip wildcards.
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
public sealed class RequiredSkipAndCountTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Count = "Assert/assert_010";
    private const string Skip = "Assert/assert009";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(Count)]
    [InlineData(Skip)]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Check(id, item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    /// <summary>Checks base attribute presence and the derived direct child condition.</summary>
    /// <param name="flag">Optional attribute.</param>
    /// <param name="size">Direct children.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("YES", 0, false)]
    [InlineData("YES", 1, true)]
    [InlineData("YES", 2, true)]
    [InlineData("NO", 0, true)]
    [InlineData("NO", 1, true)]
    [InlineData("yes", 1, false)]
    [InlineData("YES ", 1, false)]
    [InlineData("maybe", 1, false)]
    [InlineData(null, 1, false)]
    public void Flags(string? flag, int size, bool valid)
    {
        var attr = flag is null ? "" : $" mustUnderstand='{flag}'";
        Check(Count, $"<message{attr}>{string.Concat(Enumerable.Repeat("<body/>", size))}</message>", valid);
    }

    /// <summary>Preserves literal whitespace and doubled delimiters.</summary>
    /// <param name="literal">XPath literal.</param>
    /// <param name="flag">XML value.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("'a  b'", "a  b", true)]
    [InlineData("'a  b'", "a b", false)]
    [InlineData("'it''s'", "it&apos;s", true)]
    [InlineData("&quot;ON&quot;", "ON", true)]
    public void Literal(string literal, string flag, bool valid) =>
        Check(Count, $"<message mustUnderstand='{flag}'><body/></message>", valid, "'YES'", literal);

    /// <summary>Checks all skipped descendants by expanded name.</summary>
    /// <param name="content">Child XML.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("", false)]
    [InlineData("<a/>", true)]
    [InlineData("<disallowed/>", false)]
    [InlineData("<a><b><disallowed/></b></a>", false)]
    [InlineData("<a/><b><disallowed/></b>", false)]
    [InlineData("<disallowed xmlns='urn:other'/>", true)]
    [InlineData("<a>disallowed<!--disallowed--></a>", true)]
    [InlineData("<a><Disallowed/></a>", true)]
    public void Descendants(string content, bool valid) => Check(Skip, $"<doc>{content}</doc>", valid);

    /// <summary>Checks an explicit XPath namespace.</summary>
    /// <param name="content">Child XML.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<disallowed/>", true)]
    [InlineData("<a><disallowed xmlns='urn:x'/></a>", false)]
    public void Names(string content, bool valid) =>
        Check(Skip, $"<doc>{content}</doc>", valid, "test=\"not(.//disallowed)\"", "xmlns:p='urn:x' test='not(.//p:disallowed)'");

    /// <summary>Distinguishes a declared maximum from the subtree assessment limit.</summary>
    [Fact]
    public void Capacity()
    {
        string Doc(int count) => "<doc>" + string.Concat(Enumerable.Repeat("<a/>", count)) + "</doc>";
        Check(Skip, Doc(1), true, "unbounded", "1");
        Check(Skip, Doc(2), false, "unbounded", "1");
        Check(Skip, Doc(63), true);
        Assess(Schema(Skip), Doc(64), true, unsupported: true);
    }

    /// <summary>Refuses excessive depth, excessive text and attributes on skipped descendants.</summary>
    /// <param name="content">Child XML.</param>
    [Theory]
    [InlineData("<a><b><c><d><e/></d></c></b></a>")]
    [InlineData("<a><b att='1'/></a>")]
    [InlineData("<a>LONG</a>")]
    public void Shape(string content) => Assess(Schema(Skip),
        "<doc>" + content.Replace("LONG", new string('x', 1025), StringComparison.Ordinal) + "</doc>", true, unsupported: true);

    /// <summary>Checks skipped element paths and aggregate untyped string values.</summary>
    [Fact]
    public void Readback()
    {
        const string xml = "<doc><a>pre<b>middle</b>post</a><c>last</c></doc>";
        using var session = NativeSchemaNodeDataSession.Create(Schema(Skip), Options).Value!;
        using var tree = session.Assess(xml, Context).Value!;
        Assert.Equal("premiddlepost", Assert.Single(tree.ReadElementItems([0])).StringValue);
        Assert.Equal("middle", Assert.Single(tree.ReadElementItems([0, 0])).StringValue);
        Assert.Equal("last", Assert.Single(tree.ReadElementItems([1])).StringValue);
    }

    /// <summary>Rejects unmatched bindings and excluded expressions.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="source">Fragment to change.</param>
    /// <param name="replacement">Unsupported expression.</param>
    [Theory]
    [InlineData(Count, "./body", "./wrong")]
    [InlineData(Count, "@mustUnderstand = 'NO'", "@wrong = 'NO'")]
    [InlineData(Count, "gt 0", "gt 1")]
    [InlineData(Skip, ".//disallowed", ".//p:disallowed")]
    [InlineData(Skip, ".//disallowed", ".//*")]
    [InlineData(Skip, "unbounded", "2")]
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
