// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests XPath cast namespaces and integer list uniqueness in simple type assertions.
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
public sealed class CastAndListAssertionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Cast = "Assert/assert-simple003";
    private const string List = "Assert/assert-simple005";
    private const string Xsd = "http://www.w3.org/2001/XMLSchema";
    private const string Default = "xpathDefaultNamespace=\"" + Xsd + "\"";
    private const string Distinct = "count($value) eq count(distinct-values($value))";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using direct and catalog compilation in both sessions.</summary>
    /// <param name="id">Original assertion group.</param>
    /// <param name="index">Instance within the group.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Cast, 0, false)]
    [InlineData(Cast, 1, true)]
    [InlineData(List, 0, false)]
    [InlineData(List, 1, true)]
    public void Original(string id, int index, bool valid)
    {
        var item = Group(id).GetProperty("cases")[index];
        Assert.Equal(valid ? "valid" : "invalid", item.GetProperty("expected").GetString());
        Check(id, item.GetProperty("instance").GetString()!, valid);
    }

    /// <summary>Checks the effective XPath namespace independently of XML prefixes.</summary>
    /// <param name="target">Cast expression type name.</param>
    /// <param name="schemaDefault">Schema XPath default namespace.</param>
    /// <param name="localDefault">Facet override or null for inheritance.</param>
    /// <param name="valid">Expected validity or null for unsupported compilation.</param>
    [Theory]
    [InlineData("double", Xsd, null, true)]
    [InlineData("double", Xsd, "##local", null)]
    [InlineData("double", Xsd, "urn:other", null)]
    [InlineData("double", "urn:other", Xsd, true)]
    [InlineData("double", "urn:other", null, null)]
    [InlineData("xs:double", "urn:other", null, true)]
    [InlineData("unknown:double", Xsd, null, null)]
    [InlineData("integer", Xsd, null, false)]
    public void Namespace(string target, string schemaDefault, string? localDefault, bool? valid)
    {
        var schema = Schema(Cast).Replace("<xs:schema ", $"<xs:schema xpathDefaultNamespace='{schemaDefault}' ")
            .Replace("as double", "as " + target)
            .Replace(Default, localDefault is null ? "" : $"xpathDefaultNamespace='{localDefault}'");
        Assess(schema, "<outer><n>10e4</n></outer>", valid);
    }

    /// <summary>Exercises value equality across spellings without sharing state across lists.</summary>
    /// <param name="text">Second list.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData("", true)]
    [InlineData("  ", true)]
    [InlineData("1", true)]
    [InlineData("1 2 3", true)]
    [InlineData("+2 02", false)]
    [InlineData("-0 0", false)]
    [InlineData("1 2 3 1", false)]
    [InlineData("123456789012345678901234567890 123456789012345678901234567891", true)]
    [InlineData("1\t2\n002", false)]
    [InlineData("1 bad", false)]
    public void Values(string text, bool valid) =>
        Check(List, $"<outer><list>1 2</list><list>{text}</list></outer>", valid);

    /// <summary>Checks expression boundaries and namespace-specific annotation handling.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    /// <param name="valid">Expected validity or null for unsupported compilation.</param>
    [Theory]
    [InlineData(Distinct, "count ( $value ) eq count ( distinct-values ( $value ) )", false)]
    [InlineData(Distinct, "count($value) ne count(distinct-values($value))", null)]
    [InlineData(Distinct, "count('$value') eq count(distinct-values($value))", null)]
    [InlineData(Distinct, Distinct + " or true()", null)]
    [InlineData("saxon:message", "message", null)]
    [InlineData("saxon:message", "saxon:other", null)]
    [InlineData("http://saxon.sf.net/", "urn:other", null)]
    [InlineData("The list of values contains duplicates", "{error()}", false)]
    [InlineData("saxon:message=\"The list of values contains duplicates\"", "", false)]
    public void Boundaries(string before, string after, bool? valid) =>
        Check(List, "<list>1 01</list>", valid, before, after);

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
        const string root = "https://example.org/assertion.xsd";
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
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }
}
