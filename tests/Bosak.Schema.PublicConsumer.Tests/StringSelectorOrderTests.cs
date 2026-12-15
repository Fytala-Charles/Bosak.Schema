// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests string key and reference selectors in either particle order.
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
public sealed class StringSelectorOrderTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));

    private const string Id = "MS-IdentityConstraint2006-07-15/idK005";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the original lexical string keys through both loading paths.</summary>
    [Fact]
    public void Original() =>
        Assess(Schema(Id), Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!, true);

    /// <summary>Checks string equality, key presence and selector order.</summary>
    /// <param name="keys">Key elements.</param>
    /// <param name="value">Reference text.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<uid val='1'/><uid val='01'/>", "01", true)]
    [InlineData("<uid val='1'/>", "1.0", false)]
    [InlineData("<uid val='1'/>", "01", false)]
    [InlineData("<uid val=' a '/>", "a", false)]
    [InlineData("<uid val=' a '/>", " a ", true)]
    [InlineData("<uid val=''/>", "", true)]
    [InlineData("<uid/>", "", false)]
    [InlineData("<uid val='a'/><uid val='a'/>", "a", false)]
    [InlineData("<uid val='a'/>", "A", false)]
    public void EitherOrder(string keys, string value, bool valid)
    {
        var schema = Schema(Id);
        var refs = $"<kid val='ignored'><elem>{value}</elem></kid>";
        Assess(schema, $"<root>{keys}{refs}{refs}</root>", valid);
        var reversed = schema.Replace("ref=\"uid\"", "ref=\"temp\"")
            .Replace("ref=\"kid\"", "ref=\"uid\"").Replace("ref=\"temp\"", "ref=\"kid\"");
        Assess(reversed, $"<root>{refs}{refs}{keys}</root>", valid);
    }

    /// <summary>Rejects selectors outside the paired owner profile.</summary>
    /// <param name="selector">Replacement reference selector.</param>
    [Theory]
    [InlineData(".//uid")]
    [InlineData(".//elem")]
    [InlineData(".//unknown")]
    public void UnsupportedSelector(string selector) =>
        Assess(Schema(Id).Replace(".//kid", selector).Replace("xpath=\"elem\"", "xpath=\"@val\""), "<root/>", null);

    /// <summary>Checks direct selectors and renamed global references.</summary>
    [Fact]
    public void Direct() =>
        Assess(Schema(Id).Replace(".//", "").Replace("uid", "entry").Replace("kid", "link"),
            "<root><entry val='x'/><link><elem>x</elem></link></root>", true);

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
