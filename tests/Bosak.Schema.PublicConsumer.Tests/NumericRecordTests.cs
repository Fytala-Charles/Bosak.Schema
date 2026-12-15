// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests numeric selection and attribute restrictions across repeated child records.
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
public sealed class NumericRecordTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP61-REQUEST.json")));

    private const string Id = "TypeAlternativeTests/s3_12ii02";
    private const string Start = "<t:root xmlns:t='http://xstest-tns'>";
    private const string End = "</t:root>";
    private const string Date = "<child DOB='2020-02-29'/>";
    private const string Text = "<child DOB='  not a date  '/>";
    private const string Dated = "<person numberOfChildren='2'>" + Date + "</person>";
    private const string Fallback = "<person numberOfChildren='5'>" + Text + "</person>";
    private const string Empty = "<person numberOfChildren='0'/>";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the upstream failure and the same document without its forbidden final child.</summary>
    /// <param name="removeChild">Whether to remove only the final child.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Original(bool removeChild)
    {
        var xml = Group(Id).GetProperty("cases")[0].GetProperty("instance").GetString()!;
        if (removeChild)
        {
            var start = xml.LastIndexOf("<person", StringComparison.Ordinal);
            var end = xml.IndexOf("</person>", start, StringComparison.Ordinal);
            xml = xml[..start] + Empty + xml[(end + "</person>".Length)..];
        }
        Check(Id, xml, removeChild);
    }

    /// <summary>Checks each parent selects independently and exposes the correct typed attributes.</summary>
    [Fact]
    public void Readback() => Check(Id, Start + Dated + Fallback + Empty + End, true, read: true);

    /// <summary>Checks the numeric interval, optional fields and empty restriction.</summary>
    /// <param name="body">Local parent records.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Empty, true)]
    [InlineData(Dated, true)]
    [InlineData(Fallback, true)]
    [InlineData(Fallback + Dated + Empty + Dated, true)]
    [InlineData("<person numberOfChildren='1'>" + Date + Date + "</person>", true)]
    [InlineData("<person numberOfChildren='4'><child/></person>", true)]
    [InlineData("<person numberOfChildren='4'>" + Text + "</person>", false)]
    [InlineData("<person numberOfChildren='  +01  '>" + Text + "</person>", false)]
    [InlineData("<person numberOfChildren='1'><child DOB='2021-02-29'/></person>", false)]
    [InlineData("<person numberOfChildren='1'/>", false)]
    [InlineData("<person numberOfChildren='-0'>" + Date + "</person>", false)]
    [InlineData("<person numberOfChildren='0'>" + Text + "</person>", false)]
    [InlineData("<person numberOfChildren='-1'>" + Text + "</person>", true)]
    [InlineData("<person>" + Text + "</person>", true)]
    [InlineData("<person numberOfChildren='6'/>", true)]
    [InlineData("<person numberOfChildren='oops'/>", false)]
    [InlineData("<person numberOfChildren='2147483648'/>", false)]
    [InlineData("<person><child unknown='x'/></person>", false)]
    [InlineData("", false)]
    public void Selection(string body, bool valid) => Check(Id, Start + body + End, valid);

    /// <summary>Limits parent and shared child counts independently.</summary>
    /// <param name="parents">Whether to repeat the parents.</param>
    /// <param name="count">Number of records at that level.</param>
    [Theory]
    [InlineData(true, 16)]
    [InlineData(true, 17)]
    [InlineData(false, 16)]
    [InlineData(false, 17)]
    public void Capacity(bool parents, int count)
    {
        var body = parents ? string.Concat(Enumerable.Repeat(Empty, count)) :
            Dated + "<person>" + string.Concat(Enumerable.Repeat(Text, count - 1)) + "</person>";
        Check(Id, Start + body + End, true, overLimit: count > 16);
    }

    /// <summary>Refuses incompatible selectors and child restrictions.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("and @numberOfChildren", "and @other")]
    [InlineData("@numberOfChildren = 0", "@numberOfChildren != 0")]
    [InlineData("type=\"xs:date\"", "type=\"xs:integer\"")]
    [InlineData("type=\"tns:childTypeDerived\"", "type=\"tns:childTypeBase\"")]
    public void Refusal(string before, string after) => Check(Id, "", null, before, after);

    private static void Check(string id, string xml, bool? valid, string? before = null, string? after = null, bool overLimit = false, bool read = false)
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
            if (!read) continue;
            Assert.Equal(NativeScalarKind.Date, document!.ReadDescendantAttributeItems(1).Single().Kind);
            Assert.Equal(NativeScalarKind.Date, tree!.ReadAttributeItems([0, 0], "", "DOB").Single().Kind);
            Assert.Equal("  not a date  ", document.ReadDescendantAttributeItems(3).Single().StringValue);
            Assert.Equal("  not a date  ", tree.ReadAttributeItems([1, 0], "", "DOB").Single().StringValue);
        }
    }
}
