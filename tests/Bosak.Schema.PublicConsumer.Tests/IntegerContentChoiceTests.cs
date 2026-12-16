// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests integer content attributes and type selection on repeated local elements.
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
public sealed class IntegerContentChoiceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Asserted = "Assert/assert_014";
    private const string Choices = "CTA/typeAlternatives_002";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(Asserted)]
    [InlineData(Choices)]
    public void Original(string id)
    {
        var item = Group(id).GetProperty("cases")[0];
        Assert.Equal("valid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, true);
    }

    /// <summary>Checks the integer value and optional asserted attribute independently.</summary>
    /// <param name="content">Repeated element markup.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<x>1</x>", true)]
    [InlineData("<x a='-2'>-2147483648</x><x a='0'>2147483647</x>", true)]
    [InlineData("<x a='2'>1</x><x a='3'>2</x>", false)]
    [InlineData("<x a='-1'>2</x>", false)]
    [InlineData("<x a='2147483648'>1</x>", false)]
    [InlineData("<x a='2'>2147483648</x>", false)]
    [InlineData("<x a='2'>-2147483649</x>", false)]
    [InlineData("<x a='bad'>1</x>", false)]
    [InlineData("<x a='2'>1.5</x>", false)]
    [InlineData("", false)]
    public void AssertedAttribute(string content, bool valid) => Check(Asserted, $"<Example>{content}</Example>", valid);

    /// <summary>Checks exact selector spelling, the error default and selected content validity.</summary>
    /// <param name="content">Local elements with a global selector reference.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("<x kind='price'>1.5</x><x kind='quantity'>2</x><x kind='mesg'>text</x>", true)]
    [InlineData("<x kind='quantity'>-2147483648</x>", true)]
    [InlineData("<x kind='mesg'/>", true)]
    [InlineData("<x kind='quantity'>1.5</x>", false)]
    [InlineData("<x kind='quantity'>2147483648</x>", false)]
    [InlineData("<x kind='price'>1e5</x>", false)]
    [InlineData("<x kind='price'>text</x>", false)]
    [InlineData("<x kind='mesg'>first</x><x>second</x>", false)]
    [InlineData("<x kind='other'>text</x>", false)]
    [InlineData("<x kind=' price'>2</x>", false)]
    [InlineData("<x kind='Price'>2</x>", false)]
    [InlineData("<x kind='mesg'><child/></x>", false)]
    [InlineData("", false)]
    public void Selection(string content, bool valid) => Check(Choices, $"<Example>{content}</Example>", valid);

    /// <summary>Checks declared occurrence bounds independently of the assessment ceiling.</summary>
    /// <param name="id">Original group.</param>
    /// <param name="row">One valid element.</param>
    [Theory]
    [InlineData(Asserted, "<x a='4'>1</x>")]
    [InlineData(Choices, "<x kind='price'>1.5</x>")]
    public void Capacity(string id, string row)
    {
        string Document(int size) => "<Example>" + string.Concat(Enumerable.Repeat(row, size)) + "</Example>";
        Check(id, Document(2), true, "unbounded", "2");
        Check(id, Document(3), false, "unbounded", "2");
        Check(id, Document(16), true);
        Assess(Schema(id), Document(17), true, unsupported: true);
    }

    /// <summary>Refuses branches outside the closed three-type selection profile.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("xs:error", "xs:string")]
    [InlineData("@kind", "@unknown")]
    [InlineData("required", "optional")]
    [InlineData("@kind = 'quantity'", "contains(@kind, 'q')")]
    public void Refusal(string before, string after) => Check(Choices, "", null, before, after);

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
        const string root = "https://example.org/alternatives.xsd";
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
