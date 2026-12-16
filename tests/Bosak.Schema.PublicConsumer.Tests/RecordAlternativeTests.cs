// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests lexical selection of an inline extension on repeated records.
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
public sealed class RecordAlternativeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private const string Id = "CTA/cta0008";
    private const string Base = "<Title>T</Title><Date>2020</Date>";
    private const string Tail = "<ISBN>123</ISBN><Publisher>P</Publisher>";
    private const string Book = "<Publication kind='book'>" + Base + Tail + "</Publication>";
    private const string Other = "<Publication>" + Base + "</Publication>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks both original publication documents.</summary>
    /// <param name="index">Index within the original group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void Original(int index, bool valid)
    {
        var item = Group(Id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(Id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks case and whitespace sensitivity on each record.</summary>
    /// <param name="kind">Selector attribute value.</param>
    /// <param name="extended">Whether the extension fields are supplied.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("book", true, true)]
    [InlineData("book", false, false)]
    [InlineData("Book", false, true)]
    [InlineData("Book", true, false)]
    [InlineData("book ", false, true)]
    [InlineData("book ", true, false)]
    [InlineData("", false, true)]
    public void Selection(string kind, bool extended, bool valid)
    {
        var record = $"<Publication kind='{kind}'>{Base}{(extended ? Tail : "")}</Publication>";
        Check(Id, $"<Example>{Book}{record}{Other}</Example>", valid);
    }

    /// <summary>Checks sequence order and inherited scalar validation.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<Date>", "<Author>A</Author><Author>B</Author><Date>", true)]
    [InlineData("2020", "never", false)]
    [InlineData("</Date>", "</Date><Author>A</Author>", false)]
    [InlineData("<Title>T</Title>", "", false)]
    [InlineData("<ISBN>123</ISBN>", "", false)]
    [InlineData(Tail, "<Publisher>P</Publisher><ISBN>1</ISBN>", false)]
    [InlineData(" kind='book'", "", false)]
    [InlineData(" kind='book'", " kind='book' extra='x'", false)]
    public void Contents(string before, string after, bool valid) =>
        Check(Id, $"<Example>{Book.Replace(before, after, StringComparison.Ordinal)}</Example>", valid);

    /// <summary>Counts appended and inherited leaves together across siblings.</summary>
    /// <param name="authors">Additional values in the selected branch.</param>
    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    public void Capacity(int authors)
    {
        var values = string.Concat(Enumerable.Repeat("<Author>A</Author>", authors));
        var record = Book.Replace("<Date>", values + "<Date>", StringComparison.Ordinal);
        Check(Id, $"<Example>{Other}{record}</Example>", true, overLimit: authors == 11);
    }

    /// <summary>Checks finite occurrence limits on both levels.</summary>
    /// <param name="body">Publication elements.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Book, true)]
    [InlineData(Other + Book, false)]
    [InlineData("<Publication><Title>T</Title><Author>A</Author><Author>B</Author><Date>2020</Date></Publication>", false)]
    public void Finite(string body, bool valid) => Check(Id, $"<Example>{body}</Example>", valid,
        "maxOccurs=\"unbounded\"", "maxOccurs=\"1\"");

    /// <summary>Rejects extensions and expressions outside the admitted shape.</summary>
    /// <param name="before">Original schema text.</param>
    /// <param name="after">Replacement text.</param>
    [Theory]
    [InlineData("@kind", "@unknown")]
    [InlineData("@kind = 'book'", "exists(@kind)")]
    [InlineData("base=\"PublicationType\"", "base=\"Other\"")]
    [InlineData("name=\"ISBN\"", "name=\"Title\"")]
    public void Refusal(string before, string after) => Check(Id, "", null, before, after);

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null, bool overLimit = false)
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
            var expected = overLimit ? NativeSchemaOutcome.Unsupported : valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }
}
