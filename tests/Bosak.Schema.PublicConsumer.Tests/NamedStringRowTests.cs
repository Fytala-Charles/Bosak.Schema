// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests optional string prefixes, repeated rows and closed catalog redefinition.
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
public sealed class NamedStringRowTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));

    private const string Id = "MS-IdentityConstraint2006-07-15/idH028";

    private static readonly JsonElement Original = Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == Id);
    private static readonly string Root = Original.GetProperty("rootUri").GetString()!;

    private static Dictionary<string, string> Catalog() =>
        Original.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;

    /// <summary>Checks the supplied original catalog and instance.</summary>
    [Fact]
    public void OriginalCatalog() =>
        Assess(Catalog(), Original.GetProperty("cases")[0].GetProperty("instance").GetString()!, true);

    /// <summary>Checks sequence order and lexical references to a later key.</summary>
    /// <param name="content">Reference row children.</param>
    /// <param name="keys">Key rows.</param>
    /// <param name="valid">Expected outcome.</param>
    [Theory]
    [InlineData("<iid>1</iid>", "<kid val='1'/>", true)]
    [InlineData("<hid>other</hid><iid>1</iid>", "<kid val='1'/>", true)]
    [InlineData("<hid>1</hid><iid>other</iid>", "<kid val='1'/>", false)]
    [InlineData("<iid>01</iid>", "<kid val='1'/>", false)]
    [InlineData("<iid>01</iid>", "<kid val='01'/><kid val='1'/>", true)]
    [InlineData("<iid/>", "<kid val=''/>", true)]
    [InlineData("<iid> a </iid>", "<kid val='a'/>", false)]
    [InlineData("<iid>1</iid>", "<kid val='1'/><kid val='1'/>", false)]
    [InlineData("<iid>1</iid>", "<kid/>", false)]
    [InlineData("<iid>1</iid>", "", false)]
    [InlineData("<hid>1</hid>", "<kid val='1'/>", false)]
    [InlineData("<iid>1</iid><hid>2</hid>", "<kid val='1'/>", false)]
    [InlineData("<hid/><hid/><iid>1</iid>", "<kid val='1'/>", false)]
    [InlineData("", "<kid val='1'/>", false)]
    public void Reference(string content, string keys, bool valid) =>
        Assess(Catalog(), $"<root><uid>{content}</uid>{keys}</root>", valid);

    /// <summary>Checks both repeated particle limits independently.</summary>
    /// <param name="references">Number of two-child rows.</param>
    /// <param name="keys">Number of key rows.</param>
    [Theory]
    [InlineData(8, 8)]
    [InlineData(9, 1)]
    [InlineData(1, 9)]
    public void Capacity(int references, int keys)
    {
        var rows = string.Concat(Enumerable.Repeat("<uid><hid/><iid>1</iid></uid>", references));
        var targets = string.Concat(Enumerable.Range(1, keys).Select(i => $"<kid val='{i}'/>"));
        Assess(Catalog(), $"<root>{rows}{targets}</root>", true, references > 8 || keys > 8);
    }

    /// <summary>Rejects unsupported original particles and reference fields.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("minOccurs=\"0\"", "minOccurs=\"1\"")]
    [InlineData("xpath=\"iid\"", "xpath=\"hid\"")]
    [InlineData("xpath=\"iid\"", "xpath=\"@missing\"")]
    [InlineData("name=\"hid\"", "name=\"iid\"")]
    [InlineData("name=\"hid\" type=\"xsd:string\"", "name=\"hid\" type=\"xsd:integer\"")]
    public void OutsideProfile(string before, string after)
    {
        var catalog = Catalog();
        var key = catalog.Single(p => p.Value.Contains(before, StringComparison.Ordinal)).Key;
        catalog[key] = catalog[key].Replace(before, after);
        Assess(catalog, "<root/>", null);
    }

    /// <summary>Checks the standalone derived type with both kinds of base binding.</summary>
    /// <param name="redefine">Whether to use catalog redefinition.</param>
    /// <param name="content">Original and appended children.</param>
    /// <param name="valid">Expected assessment.</param>
    [Theory]
    [InlineData(true, "<b/>", true)]
    [InlineData(true, "<a/><b/>", true)]
    [InlineData(true, "<a/>", false)]
    [InlineData(false, "<b/>", true)]
    [InlineData(false, "<a/><b/>", true)]
    [InlineData(false, "<a/>", false)]
    public void Standalone(bool redefine, string content, bool valid)
    {
        const string start = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>";
        var name = redefine ? "T" : "Base";
        var basis = $"<xs:complexType name='{name}'><xs:sequence><xs:element name='a' type='xs:string' minOccurs='0'/></xs:sequence></xs:complexType>";
        var extension = $"<xs:complexType name='T'><xs:complexContent><xs:extension base='{name}'><xs:sequence><xs:element name='b' type='xs:string'/></xs:sequence></xs:extension></xs:complexContent></xs:complexType>";
        var types = redefine ? $"<xs:redefine schemaLocation='base.xsd'>{extension}</xs:redefine>" : basis + extension;
        var catalog = new Dictionary<string, string> { [Root] = start + types + "<xs:element name='r' type='T'/></xs:schema>" };
        if (redefine) catalog[new Uri(new Uri(Root), "base.xsd").AbsoluteUri] = start + basis + "</xs:schema>";
        Assess(catalog, $"<r>{content}</r>", valid);
    }

    private static void Assess(Dictionary<string, string> catalog, string xml, bool? valid, bool unsupported = false)
    {
        foreach (var direct in catalog.Count == 1 ? new[] { false, true } : new[] { false })
        {
            var scalar = direct ? NativeSchemaSession.Create(catalog[Root], Options) : NativeSchemaSession.Create(Root, catalog, Options);
            var node = direct ? NativeSchemaNodeDataSession.Create(catalog[Root], Options) : NativeSchemaNodeDataSession.Create(Root, catalog, Options);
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
