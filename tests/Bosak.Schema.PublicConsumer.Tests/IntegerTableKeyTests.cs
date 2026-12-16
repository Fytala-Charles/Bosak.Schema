// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests typed integer keys and references on qualified table rows.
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
public sealed class IntegerTableKeyTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));

    private const string Id = "MS-Additional2006-07-15/addB047";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the original cycle of integer references through both loading paths.</summary>
    [Fact]
    public void Original() =>
        Assess(Schema(Id), Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!, true);

    private static string Document(string rows) => $"<root xmlns='foo'><A>{rows}</A></root>";

    /// <summary>Checks integer equality, key presence and reference scope.</summary>
    /// <param name="rows">Qualified row fragments.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<part number='1' number2='01'/>", true)]
    [InlineData("<part number='1' number2='+2'/><part number='02' number2='1'/>", true)]
    [InlineData("<part number='0' number2='-0'/>", true)]
    [InlineData("<part number='-9'>text</part>", true)]
    [InlineData("<part number='12'/><part number='-12' number2='12'/>", true)]
    [InlineData("<part number='1'/><part number='01'/>", false)]
    [InlineData("<part number='0'/><part number='-0'/>", false)]
    [InlineData("<part number='1'/><part number2='1'/>", false)]
    [InlineData("<part number='1' number2='2'/>", false)]
    [InlineData("<part number='1.0'/>", false)]
    [InlineData("<part number='1' number2='x'/>", false)]
    [InlineData("<part/>", false)]
    [InlineData("", false)]
    public void Rows(string rows, bool valid)
    {
        var schema = Schema(Id);
        Assess(schema, Document(rows), valid);
        Assess(schema.Replace("unbounded", "3"), Document(rows), valid);
    }

    /// <summary>Separates declared occurrence violations from assessment capacity.</summary>
    /// <param name="max">Declared maximum.</param>
    /// <param name="count">Number of rows.</param>
    /// <param name="valid">Expected validity within capacity.</param>
    /// <param name="unsupported">Whether the representation limit applies.</param>
    [Theory]
    [InlineData("3", 3, true, false)]
    [InlineData("3", 4, false, false)]
    [InlineData("unbounded", 16, true, false)]
    [InlineData("unbounded", 17, false, true)]
    public void Limits(string max, int count, bool valid, bool unsupported)
    {
        var rows = string.Concat(Enumerable.Range(1, count).Select(i => $"<part number='{i}' number2='1'/>"));
        Assess(Schema(Id).Replace("unbounded", max), Document(rows), valid, unsupported);
    }

    /// <summary>Refuses selectors and fields outside the qualified row profile.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("xpath=\"r:part\"", "xpath=\"part\"")]
    [InlineData("xpath=\"@number2\"", "xpath=\"@other\"")]
    [InlineData("xpath=\"@number2\"", "xpath=\"number2\"")]
    [InlineData("xpath=\"r:part\"", "xpath=\"r:A\"")]
    public void OutsideProfile(string before, string after) =>
        Assess(Schema(Id).Replace(before, after), "<root/>", null);

    /// <summary>Checks independent field names and descendant selectors.</summary>
    [Fact]
    public void Renamed() =>
        Assess(Schema(Id).Replace("number2", "link").Replace("number", "code").Replace("xpath=\"r:part\"", "xpath=\".//r:part\""),
            Document("<part code='42' link='042'/>"), true);

    /// <summary>Checks that the key alone still requires every row to provide a distinct value.</summary>
    [Fact]
    public void KeyOnly()
    {
        var schema = System.Xml.Linq.XElement.Parse(Schema(Id));
        var rules = schema.Descendants().Where(x => x.Name.LocalName is "keyref" or "unique").ToArray();
        foreach (var rule in rules) rule.Remove();
        Assess(schema.ToString(), Document("<part number='1' number2='2'/>"), true);
        Assess(schema.ToString(), Document("<part number='1'/><part number='01'/>"), false);
        Assess(schema.ToString(), Document("<part number2='2'/>"), false);
    }

    /// <summary>Rejects uniqueness on an independent field outside this profile.</summary>
    [Fact]
    public void IndependentUnique()
    {
        var schema = System.Xml.Linq.XElement.Parse(Schema(Id));
        var unique = schema.Descendants().Single(x => x.Name.LocalName == "unique");
        unique.Elements().Single(x => x.Name.LocalName == "field").SetAttributeValue("xpath", "@number2");
        Assess(schema.ToString(), "<root/>", null);
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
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
            Assert.True(compile == scalar.Outcome, string.Join(", ", scalar.Diagnostics.Select(d => d.Message)));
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
