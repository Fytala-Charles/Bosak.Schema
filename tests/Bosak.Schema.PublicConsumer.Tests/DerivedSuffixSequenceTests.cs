// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Tests repeated base particles in closed and suffix restrictions and extensions.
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
public sealed class DerivedSuffixSequenceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private static readonly JsonElement Request = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "FOLLOWUP73-REQUEST.json")));


    private const string Restricted = "Open/open015";
    private const string Extended = "Open/open028";

    private static JsonElement Group(string id) =>
        Request.EnumerateArray().Single(g => g.GetProperty("id").GetString() == id);

    /// <summary>Checks original instances using both loading paths and session types.</summary>
    /// <param name="id">Original case group.</param>
    [Theory]
    [InlineData(Restricted)]
    [InlineData(Extended)]
    public void Original(string id)
    {
        foreach (var item in Group(id).GetProperty("cases").EnumerateArray())
            Check(id, item.GetProperty("instance").GetString()!, item.GetProperty("expected").GetString() == "valid");
    }

    private const string Extra = "<extra xmlns='http://open.com/'>42</extra>";

    /// <summary>Checks declaration order, restricted members and suffix namespaces.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="content">Child XML.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(Restricted, "", false)]
    [InlineData(Restricted, "<a/>", true)]
    [InlineData(Restricted, "<a/>" + Extra + Extra, true)]
    [InlineData(Restricted, "<a/><a/>", false)]
    [InlineData(Restricted, "<a/><b/>", false)]
    [InlineData(Restricted, "<a/><c/>" + Extra, false)]
    [InlineData(Restricted, "<a/><extra/>", false)]
    [InlineData(Restricted, Extra + "<a/>", false)]
    [InlineData(Extended, "", false)]
    [InlineData(Extended, "<a/>", true)]
    [InlineData(Extended, "<a/><a/><a/><c/><d/>" + Extra, true)]
    [InlineData(Extended, "<a/><d/>" + Extra, true)]
    [InlineData(Extended, "<a/><b/><b/>", false)]
    [InlineData(Extended, "<a/><c/><b/>", false)]
    [InlineData(Extended, "<a/><d/><c/>", false)]
    [InlineData(Extended, "<a/><d/><d/>", false)]
    [InlineData(Extended, "<a/>" + Extra + "<d/>", false)]
    [InlineData(Extended, "<a/><b/><extra xmlns='urn:other'/>", false)]
    public void Order(string id, string content, bool valid) => Check(id, "<doc>" + content + "</doc>", valid);

    /// <summary>Retains finite maxima independently of the unbounded capacity.</summary>
    [Fact]
    public void Finite()
    {
        Check(Extended, "<doc><a/><a/><d/></doc>", true, "unbounded", "2");
        Check(Extended, "<doc><a/><a/><a/></doc>", false, "unbounded", "2");
        Check(Restricted, "<doc><a/><a/></doc>", false, "unbounded", "2");
    }

    /// <summary>Counts declared and open children together.</summary>
    /// <param name="id">Original case group.</param>
    /// <param name="prefix">Required children.</param>
    /// <param name="size">Number of suffix elements within capacity.</param>
    [Theory]
    [InlineData(Restricted, "<a/>", 15)]
    [InlineData(Extended, "<a/><a/><b/><c/><d/>", 11)]
    public void Capacity(string id, string prefix, int size)
    {
        string Doc(int count) => "<doc>" + prefix + string.Concat(Enumerable.Repeat(Extra, count)) + "</doc>";
        Check(id, Doc(size), true);
        Assess(Schema(id), Doc(size + 1), true, unsupported: true);
    }

    /// <summary>Applies the shared limit to a closed named base and its extension.</summary>
    /// <param name="extension">Whether to include the optional extension child.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Closed(bool extension)
    {
        var schema = System.Xml.Linq.XElement.Parse(Schema(Extended));
        System.Xml.Linq.XNamespace xs = schema.Name.Namespace;
        schema.Descendants(xs + "openContent").Single().Remove();
        if (!extension)
        {
            schema.Elements(xs + "complexType").Last().Remove();
            schema.Element(xs + "element")!.SetAttributeValue("type", "B");
        }
        var tail = extension ? "<d/>" : "";
        string Doc(int count) => "<doc>" + string.Concat(Enumerable.Repeat("<a/>", count)) + tail + "</doc>";
        var size = extension ? 15 : 16;
        Assess(schema.ToString(), Doc(size), true);
        Assess(schema.ToString(), Doc(size + 1), true, unsupported: true);
        Assess(schema.ToString(), "<doc><a/>" + Extra + "</doc>", false);
    }

    /// <summary>Checks the subset relationship of the derived wildcard.</summary>
    [Fact]
    public void NamespaceSubset()
    {
        var schema = System.Xml.Linq.XElement.Parse(Schema(Restricted));
        var wildcards = schema.Descendants(schema.Name.Namespace + "any").ToArray();
        wildcards[0].SetAttributeValue("namespace", "http://open.com/ urn:base");
        Assess(schema.ToString(), "<doc><a/>" + Extra + "</doc>", true);
        Assess(schema.ToString(), "<doc><a/><x xmlns='urn:base'/></doc>", false);
        wildcards[1].SetAttributeValue("namespace", "urn:outside");
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(schema.ToString(), Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaNodeDataSession.Create(schema.ToString(), Options).Outcome);
    }

    /// <summary>Checks the original element order and string values after assessment.</summary>
    [Fact]
    public void Readback()
    {
        var xml = "<doc><a>first</a><a>second</a><d>last</d>" + Extra + "</doc>";
        using var session = NativeSchemaNodeDataSession.Create(Schema(Extended), Options).Value!;
        using var tree = session.Assess(xml, Context).Value!;
        var expected = new[] { "first", "second", "last", "42" };
        for (var index = 0; index < expected.Length; index++)
            Assert.Equal(expected[index], Assert.Single(tree.ReadElementItems([index])).StringValue);
    }

    /// <summary>Refuses shapes outside the bounded sequence profile.</summary>
    /// <param name="source">Original schema fragment.</param>
    /// <param name="replacement">Excluded declaration.</param>
    [Theory]
    [InlineData("name=\"d\"", "name=\"b\"")]
    [InlineData("name=\"d\" minOccurs=\"0\"", "name=\"d\"")]
    [InlineData("name=\"b\" minOccurs=\"0\"", "name=\"b\"")]
    [InlineData("http://open.com/", "##any")]
    [InlineData("mode=\"suffix\"", "mode=\"interleave\"")]
    public void Refusal(string source, string replacement) => Check(Extended, "", null, source, replacement);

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
