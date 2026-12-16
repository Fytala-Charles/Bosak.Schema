// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Tests declaration order and independent occurrence limits on paired identity constraints.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 16-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercises the original catalogs and isolated controls through both session types.</summary>
public sealed class PairedReferenceOrderTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP87-REQUEST.json")));

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks the original reference-first unique constraint in both session types.</summary>
    [Fact]
    public void Original()
    {
        const string id = "MS-IdentityConstraint2006-07-15/idH009";
        var item = Group(id).GetProperty("cases")[0];
        Assess(Schema(id), item.GetProperty("instance").GetString()!, true);
    }

    private static string Pair(string left, string right, string target = "unique", bool reverse = true)
    {
        var definition = $"""<xs:{target} name="k"><xs:selector xpath="kid"/><xs:field xpath="@val"/></xs:{target}>""";
        const string reference = """<xs:keyref name="r" refer="k"><xs:selector xpath="uid"/><xs:field xpath="@val"/></xs:keyref>""";
        return $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element ref="uid" maxOccurs="{left}"/>
                <xs:element ref="kid" maxOccurs="{right}"/>
              </xs:sequence></xs:complexType>
                {(reverse ? reference + definition : definition + reference)}
              </xs:element>
              <xs:element name="uid"><xs:complexType><xs:attribute name="val" type="xs:string"/></xs:complexType></xs:element>
              <xs:element name="kid"><xs:complexType><xs:attribute name="val" type="xs:string"/></xs:complexType></xs:element>
            </xs:schema>
            """;
    }

    /// <summary>Checks that each particle has its own occurrence count and series order.</summary>
    /// <param name="left">Reference maximum.</param>
    /// <param name="right">Target maximum.</param>
    [Theory]
    [InlineData("2", "3")]
    [InlineData("2", "unbounded")]
    [InlineData("unbounded", "3")]
    public void Independent(string left, string right)
    {
        var schema = Pair(left, right);
        const string refs = "<uid val='x'/><uid val='x'/>";
        const string targets = "<kid val='x'/><kid val='y'/><kid val='z'/>";
        Assess(schema, $"<root>{refs}{targets}</root>", true);
        Assess(schema, $"<root>{refs}<uid/>{targets}</root>", left == "unbounded");
        Assess(schema, $"<root>{refs}{targets}<kid/></root>", right == "unbounded");
        Assess(schema, $"<root>{targets}{refs}</root>", false);
        Assess(schema, $"<root>{targets}</root>", false);
    }

    /// <summary>Checks key and unique fields in both declaration orders.</summary>
    /// <param name="target">Constraint kind.</param>
    /// <param name="reverse">Whether the keyref comes first.</param>
    [Theory]
    [InlineData("key", true)]
    [InlineData("key", false)]
    [InlineData("unique", true)]
    [InlineData("unique", false)]
    public void Fields(string target, bool reverse)
    {
        var schema = Pair("1", "2", target, reverse);
        Assess(schema, "<root><uid/><kid/><kid/></root>", target == "unique");
        Assess(schema, "<root><uid val=''/><kid val=''/></root>", true);
        Assess(schema, "<root><uid val='x'/><kid val='X'/></root>", false);
        Assess(schema, "<root><uid/><kid val='x'/><kid val='x'/></root>", false);
    }

    /// <summary>Checks the assessment ceiling and the declared maximum at the same boundary.</summary>
    [Fact]
    public void Capacity()
    {
        var schema = Pair("unbounded", "unbounded");
        var refs = string.Concat(Enumerable.Repeat("<uid/>", 8));
        var targets = string.Concat(Enumerable.Repeat("<kid/>", 8));
        Assess(schema, $"<root>{refs}{targets}</root>", true);
        Assess(schema, $"<root>{refs}<uid/>{targets}</root>", true, unsupported: true);
        Assess(schema, $"<root>{refs}{targets}<kid/></root>", true, unsupported: true);
        Assess(Pair("8", "8"), $"<root>{refs}<uid/>{targets}</root>", false);
    }

    /// <summary>Checks unresolved references and duplicate constraint names before assessment.</summary>
    [Fact]
    public void Binding()
    {
        var schema = Pair("2", "2");
        foreach (var bad in new[] { schema.Replace("refer=\"k\"", "refer=\"missing\""),
            schema.Replace("name=\"r\"", "name=\"k\"") })
        {
            var result = NativeSchemaSession.Create(bad, Options);
            using var session = result.Value;
            Assert.Equal(NativeSchemaOutcome.Invalid, result.Outcome);
        }
    }

    private static string Schema(string id)
    {
        var group = Group(id);
        return group.GetProperty("documents").GetProperty(group.GetProperty("rootUri").GetString()!).GetString()!;
    }

    private static void Assess(string schema, string xml, bool valid, bool unsupported = false)
    {
        const string root = "https://example.org/paired-rows.xsd";
        var catalog = new Dictionary<string, string> { [root] = schema };
        foreach (var direct in new[] { false, true })
        {
            var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
            var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
            using var session = scalar.Value;
            using var nodes = node.Value;
            var compile = NativeSchemaOutcome.Valid;
            Assert.True(compile == scalar.Outcome, $"Direct={direct}, {string.Join(", ", scalar.Diagnostics.Select(d => d.Message))}");
            Assert.Equal(compile, node.Outcome);
            var first = session!.Assess(xml, Context);
            var second = nodes!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            var expected = unsupported ? NativeSchemaOutcome.Unsupported : valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
            Assert.True(expected == first.Outcome, string.Join(", ", first.Diagnostics.Select(d => d.Message)));
            Assert.True(expected == second.Outcome, string.Join(", ", second.Diagnostics.Select(d => d.Message)));
        }
    }
}
