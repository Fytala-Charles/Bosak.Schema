// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests mixed empty restrictions and default suffixes on derived integer all groups.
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
public sealed class MixedAndDerivedAllTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Mixed = "Open/open021";
    private const string Restricted = "PopenContent/s3_4_1v05";
    private const string Extended = "PopenContent/s3_4_1v06";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(Mixed)]
    [InlineData(Restricted)]
    [InlineData(Extended)]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Check(id, item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    private const string Extra = "<extra xmlns='http://open.com/'>42</extra>";

    /// <summary>Checks mixed text and expanded names against the restricted wildcard.</summary>
    /// <param name="content">Mixed XML.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("", true)]
    [InlineData("text", true)]
    [InlineData(Extra, true)]
    [InlineData("first" + Extra + "middle" + Extra + "last", true)]
    [InlineData("<a/>", false)]
    [InlineData("<b/>", false)]
    [InlineData(Extra + "<c/>", false)]
    [InlineData("<extra/>", false)]
    [InlineData("<extra xmlns='urn:outside'/>", false)]
    public void MixedContent(string content, bool valid) => Check(Mixed, "<doc>" + content + "</doc>", valid);

    /// <summary>Requires all unordered integer members before entering the suffix.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="content">Unordered child XML.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Restricted, "<y>2</y><x>1</x>", true)]
    [InlineData(Restricted, "<x>1</x><y>2</y><extra/>", true)]
    [InlineData(Restricted, "<x>1</x><x>2</x><y>3</y>", false)]
    [InlineData(Restricted, "<extra/><x>1</x><y>2</y>", false)]
    [InlineData(Restricted, "<x>1</x><extra/><y>2</y>", false)]
    [InlineData(Restricted, "<x>1</x>", false)]
    [InlineData(Restricted, "<x>bad</x><y>2</y>", false)]
    [InlineData(Extended, "<z>3</z><y>2</y><x>1</x>", true)]
    [InlineData(Extended, "<z>3</z><x>1</x><y>2</y><extra/>", true)]
    [InlineData(Extended, "<x>1</x><y>2</y>", false)]
    [InlineData(Extended, "<x>1</x><y>2</y><z>3.1</z>", false)]
    [InlineData(Extended, "<z>3</z><z>3</z><y>2</y><x>1</x>", false)]
    [InlineData(Extended, "<x>1</x><extra/><z>3</z><y>2</y>", false)]
    public void Members(string id, string content, bool valid) => Check(id, Wrap(content), valid);

    /// <summary>Applies the default suffix separately to the outer sequence.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="members">Required group members.</param>
    [Theory]
    [InlineData(Restricted, "<y>2</y><x>1</x>")]
    [InlineData(Extended, "<z>3</z><x>1</x><y>2</y>")]
    public void Outer(string id, string members)
    {
        Check(id, Wrap(members + "<inner/>", "<outer/>"), true);
        Check(id, Wrap(members).Replace("<p>", "<outer/><p>", StringComparison.Ordinal), false);
    }

    /// <summary>Preserves the original mixed text including wildcard descendants.</summary>
    [Fact]
    public void Readback()
    {
        using var session = NativeSchemaNodeDataSession.Create(Schema(Mixed), Options).Value!;
        using var tree = session.Assess("<doc>first" + Extra + "last</doc>", Context).Value!;
        Assert.Equal("first42last", Assert.Single(tree.ReadElementItems([])).StringValue);
        Assert.Equal("42", Assert.Single(tree.ReadElementItems([0])).StringValue);
    }

    /// <summary>Counts both inner and outer wildcard values within the same assessment.</summary>
    [Fact]
    public void SharedBudget()
    {
        string Doc(int count) => Wrap("<x>1</x><y>2</y><z>3</z><inner/>", string.Concat(Enumerable.Repeat("<outer/>", count)));
        Check(Extended, Doc(12), true);
        Assess(Schema(Extended), Doc(13), true, unsupported: true);
    }

    /// <summary>Limits mixed aggregate text and open values.</summary>
    [Fact]
    public void MixedLimits()
    {
        string Doc(int count) => "<doc>" + string.Concat(Enumerable.Repeat(Extra, count)) + "</doc>";
        Check(Mixed, Doc(15), true);
        Assess(Schema(Mixed), Doc(16), true, unsupported: true);
        Assess(Schema(Mixed), "<doc>" + new string('x', 1025) + "</doc>", true, unsupported: true);
    }

    /// <summary>Refuses omitted required particles and incompatible derivation shapes.</summary>
    /// <param name="source">Original schema fragment.</param>
    /// <param name="replacement">Excluded declaration.</param>
    [Theory]
    [InlineData("minOccurs=\"0\" maxOccurs=\"unbounded\"", "maxOccurs=\"unbounded\"")]
    [InlineData("mixed=\"1\"", "mixed=\"0\"")]
    [InlineData("<xs:sequence/>", "<xs:sequence><xs:element name='a'/></xs:sequence>")]
    [InlineData("mode=\"interleave\"", "mode=\"none\"")]
    public void Refusal(string source, string replacement) => Check(Mixed, "", null, source, replacement);

    private static string Wrap(string content, string suffix = "") =>
        $"<n:root xmlns:n='a'><p>{content}</p>{suffix}</n:root>";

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
