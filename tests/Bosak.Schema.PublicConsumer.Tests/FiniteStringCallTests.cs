// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests namespace-aware string calls and mixed integer assertions on finite sequences.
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
public sealed class FiniteStringCallTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Message = "Assert/assert_011";
    private const string Bill = "Assert/assert_004";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(Message)]
    [InlineData(Bill)]
    public void Original(string id)
    {
        var item = Group(id).GetProperty("cases")[0];
        Assert.Equal("valid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, true);
    }

    /// <summary>Checks exact string values and XPath literal escaping.</summary>
    /// <param name="text">Element text.</param>
    /// <param name="literal">XPath literal.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("hello", "'hello'", true)]
    [InlineData("Hello", "'hello'", false)]
    [InlineData("hello ", "'hello'", false)]
    [InlineData("", "''", true)]
    [InlineData("a'b", "'a''b'", true)]
    [InlineData("a&quot;b", "&quot;a&quot;&quot;b&quot;", true)]
    [InlineData("he<!--split-->llo", "'hello'", true)]
    public void Text(string text, string literal, bool valid) =>
        Check(Message, $"<X xmlns='http://xyz'><message>{text}</message></X>", valid, "'hello'", literal);

    /// <summary>Checks expanded names, namespace inheritance and empty selections.</summary>
    /// <param name="name">Name inside string().</param>
    /// <param name="setting">Local XPath namespace declaration.</param>
    /// <param name="literal">Expected string.</param>
    /// <param name="valid">Expected validity or null for a refused schema.</param>
    [Theory]
    [InlineData("message", "", "hello", false)]
    [InlineData("message", "", "", true)]
    [InlineData("message", "xpathDefaultNamespace='##local'", "hello", false)]
    [InlineData("message", "xpathDefaultNamespace='##targetNamespace'", "hello", true)]
    [InlineData("m:message", "xmlns:m='http://xyz'", "hello", true)]
    [InlineData("m:message", "xmlns:m='urn:other'", "hello", false)]
    [InlineData("m:message", "", "hello", null)]
    [InlineData("other", "xpathDefaultNamespace='##targetNamespace'", "", true)]
    public void Names(string name, string setting, string literal, bool? valid)
    {
        var schema = Schema(Message).Replace("xpathDefaultNamespace=\"##targetNamespace\"", setting, StringComparison.Ordinal)
            .Replace("string(message) = 'hello'", $"string({name}) = '{literal}'", StringComparison.Ordinal);
        Assess(schema, "<X xmlns='http://xyz'><message>hello</message></X>", valid);
    }

    /// <summary>Requires both the prefix and the exact price for each plan.</summary>
    /// <param name="customer">Optional customer identifier.</param>
    /// <param name="plan">Selected plan.</param>
    /// <param name="rent">Price text.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("XYZTelecom", "A", "500", true)]
    [InlineData("XYZTelecom123", "B", "+0650", true)]
    [InlineData("XYZTelecom1", "C", "1000", true)]
    [InlineData("xyzTelecom", "A", "500", false)]
    [InlineData(" XYZTelecom", "B", "650", false)]
    [InlineData(null, "C", "1000", false)]
    [InlineData("", "A", "500", false)]
    [InlineData("XYZTelecom", "B", "500", false)]
    [InlineData("XYZTelecom", "D", "500", false)]
    [InlineData("XYZTelecom", "A", "500.0", false)]
    [InlineData("XYZTelecom", "A", "50000000000000000000000000000000000", false)]
    public void Pricing(string? customer, string plan, string rent, bool valid)
    {
        var attribute = customer is null ? "" : $" custId='{customer}'";
        Check(Bill, $"<phonebill{attribute}><plan>{plan}</plan><rent>{rent}</rent></phonebill>", valid);
    }

    /// <summary>Rejects undeclared attributes, open calls and multiple string operands.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="source">Fragment to change.</param>
    /// <param name="replacement">Unsupported expression or declaration.</param>
    [Theory]
    [InlineData(Bill, "@custId", "@missing")]
    [InlineData(Bill, "starts-with", "ends-with")]
    [InlineData(Bill, "'XYZTelecom')", "'XYZTelecom'")]
    [InlineData(Message, "string(message)", "string(message/text())")]
    [InlineData(Message, "name=\"message\"", "name=\"message\" maxOccurs=\"2\"")]
    [InlineData(Message, "'hello'", "'hello')")]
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

    private static void Assess(string schema, string xml, bool? valid)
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
            var expected = valid.Value ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.True(expected == first.Outcome, string.Join(", ", first.Diagnostics.Select(d => d.Message)));
            Assert.True(expected == second.Outcome, string.Join(", ", second.Diagnostics.Select(d => d.Message)));
        }
    }
}
