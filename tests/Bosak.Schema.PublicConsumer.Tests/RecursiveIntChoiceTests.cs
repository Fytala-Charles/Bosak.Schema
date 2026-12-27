// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 December 2026
// PURPOSE              : Checks recursive local choices, int values and document limits.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 26-12-2026     | Verify all 17 int leaves, session reuse and the public path boundary.                    |
//                      | Charles Korthout | 0.3   | 26-12-2026     | Check caller cancellation identity and node document reuse across path operations.       |
//                      | Charles Korthout | 0.4   | 26-12-2026     | Verify optional depth, shared limits and default JSON compatibility.                     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================


using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks the included recursive quantity choice with both public sessions.</summary>
public sealed class RecursiveIntChoiceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.test/main.xsd";
    private static readonly Dictionary<string, string> Catalog = new()
    {
        [Root] = """<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"><xs:include schemaLocation="items.xsd"/><xs:element name="quantity" type="Quantity"/></xs:schema>""",
        ["https://example.test/items.xsd"] = """<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"><xs:complexType name="Quantity"><xs:choice minOccurs="0" maxOccurs="unbounded"><xs:element name="bundle" type="Quantity"/><xs:element name="item" type="xs:int"/></xs:choice></xs:complexType></xs:schema>"""
    };

    /// <summary>Reads typed leaves before, within and after nested bundles and preserves the XML.</summary>
    [Fact]
    public void ReadValues()
    {
        using var scalar = NativeSchemaSession.Create(Root, Catalog, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<quantity><item>-1</item><bundle><bundle><item>+02</item></bundle></bundle><item>3</item></quantity>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(-1, (int)a.ReadScalar(0).IntegerValue);
        Assert.Equal(2, (int)a.ReadScalar(1).IntegerValue);
        Assert.Equal(3, (int)a.ReadScalar(2).IntegerValue);
        Assert.Equal(-1, (int)b.ReadElement([0]).IntegerValue);
        Assert.Equal(2, (int)b.ReadElement([1, 0, 0]).IntegerValue);
        Assert.Equal(3, (int)b.ReadElement([2]).IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Reads all admitted leaves individually with the original 16-atom query limit.</summary>
    [Fact]
    public void FullWidth()
    {
        using var scalar = NativeSchemaSession.Create(Root, Catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value!;
        var items = string.Concat(Enumerable.Range(0, 17).Select(i => $"<item>{i}</item>"));
        var xml = $"<quantity>{items}</quantity>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        for (var i = 0; i < 17; i++)
        {
            Assert.Equal(i, (int)a.ReadScalar(i).IntegerValue);
            Assert.Equal(i, (int)b.ReadElement([i]).IntegerValue);
            Assert.Equal(i, (int)Assert.Single(b.ReadElementItems([i])).IntegerValue);
        }
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks that optional depth remains local to each session and preserves width.</summary>
    [Fact]
    public void OptionalFourthStep()
    {
        var enabled = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024)
        {
            AllowFourStepPaths = true
        };
        using var scalar = NativeSchemaSession.Create(Root, Catalog, enabled).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Root, Catalog, enabled).Value!;
        using var original = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value!;
        const string xml = "<quantity><bundle><bundle><bundle><item>42</item></bundle></bundle></bundle></quantity>";
        Assert.Equal(NativeSchemaOutcome.Unsupported, original.Assess(xml, Context).Outcome);
        foreach (var refused in new[]
        {
            xml.Replace("<item>42</item>", "<bundle><item>42</item></bundle>"),
            "<quantity>" + string.Concat(Enumerable.Repeat("<item>0</item>", 18)) + "</quantity>"
        })
        {
            Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Assess(refused, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Unsupported, node.Assess(refused, Context).Outcome);
        }
        using var a = scalar.Assess(xml, Context).Value!;
        using var b = node.Assess(xml, Context).Value!;
        Assert.Equal(42, (int)a.ReadScalar(0).IntegerValue);
        Assert.False(b.IsNilled([0, 0, 0, 0]));
        Assert.Equal(42, (int)b.ReadElement([0, 0, 0, 0]).IntegerValue);
        Assert.Equal(42, (int)Assert.Single(b.ReadElementItems([0, 0, 0, 0])).IntegerValue);
        Assert.Throws<ArgumentOutOfRangeException>("elementPath", () => b.ReadElement([0, 0, 0, 0, 0]));
        Assert.Equal(NativeSchemaOutcome.Unsupported, original.Assess(xml, Context).Outcome);
    }

    /// <summary>Preserves the original JSON shape by default and round-trips the enabled flag.</summary>
    [Fact]
    public void OptionalPathJson()
    {
        var json = JsonSerializer.Serialize(Options);
        Assert.DoesNotContain("AllowFourStepPaths", json);
        Assert.False(JsonSerializer.Deserialize<NativeSchemaSessionOptions>(json)!.AllowFourStepPaths);
        var enabled = JsonSerializer.Deserialize<NativeSchemaSessionOptions>(json[..^1] + ""","AllowFourStepPaths":true}""")!;
        Assert.True(enabled.AllowFourStepPaths);
        Assert.True(JsonSerializer.Deserialize<NativeSchemaSessionOptions>(JsonSerializer.Serialize(enabled))!.AllowFourStepPaths);
    }

    /// <summary>Preserves the caller token and releases the session after cancelled reads.</summary>
    [Fact]
    public void CancelledPathReads()
    {
        using var session = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value!;
        const string xml = "<quantity><bundle><bundle><item>7</item></bundle></bundle></quantity>";
        using var doc = session.Assess(xml, Context).Value!;
        using var source = new CancellationTokenSource();
        source.Cancel();
        foreach (Action<CancellationToken> read in new Action<CancellationToken>[]
        {
            token => doc.IsNilled([0, 0, 0], token),
            token => doc.ReadElement([0, 0, 0], token),
            token => doc.ReadElementItems([0, 0, 0], token),
            token => doc.ReadAttribute([0, 0, 0], "", "absent", token),
            token => doc.ReadAttributeItems([0, 0, 0], "", "absent", token)
        })
        {
            var error = Assert.Throws<OperationCanceledException>(() => read(source.Token));
            Assert.Equal(source.Token, error.CancellationToken);
            Assert.Equal(7, (int)doc.ReadElement([0, 0, 0]).IntegerValue);
        }
    }

    /// <summary>Preserves the three-index path boundary across public node operations.</summary>
    [Fact]
    public void NodePathLimit()
    {
        using var session = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value!;
        const string xml = "<quantity><bundle><bundle><item>1</item></bundle></bundle></quantity>";
        using var doc = session.Assess(xml, Context).Value!;
        Assert.False(doc.IsNilled([0, 0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>("elementPath", () => doc.IsNilled([0, 0, 0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>("elementPath", () => doc.ReadElement([0, 0, 0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>("elementPath", () => doc.ReadElementItems([0, 0, 0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>("ownerElementPath", () => doc.ReadAttribute([0, 0, 0, 0], "", "id"));
        Assert.Throws<ArgumentOutOfRangeException>("ownerElementPath", () => doc.ReadAttributeItems([0, 0, 0, 0], "", "id"));
        Assert.Equal(1, (int)doc.ReadElement([0, 0, 0]).IntegerValue);
    }

    /// <summary>Distinguishes invalid values from capacity refusals and permits reuse.</summary>
    [Fact]
    public void Reuse()
    {
        using var scalar = NativeSchemaSession.Create(Root, Catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value!;
        foreach (var (body, expected) in new[]
        {
            ("<item>2147483648</item>", NativeSchemaOutcome.Invalid),
            (string.Concat(Enumerable.Repeat("<bundle/>", 16)), NativeSchemaOutcome.Valid),
            (string.Concat(Enumerable.Repeat("<bundle/>", 18)), NativeSchemaOutcome.Unsupported),
            ("<bundle><bundle><bundle><item>1</item></bundle></bundle></bundle>", NativeSchemaOutcome.Unsupported),
            ("<bundle><item>1</item></bundle>", NativeSchemaOutcome.Valid)
        })
        {
            var xml = $"<quantity>{body}</quantity>";
            var a = scalar.Assess(xml, Context);
            var b = node.Assess(xml, Context);
            using var first = a.Value;
            using var second = b.Value;
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
        }
    }
}
