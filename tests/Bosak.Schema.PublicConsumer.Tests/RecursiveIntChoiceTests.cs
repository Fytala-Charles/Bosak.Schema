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
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================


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

    /// <summary>Distinguishes invalid values from capacity refusals and permits reuse.</summary>
    [Fact]
    public void Reuse()
    {
        using var scalar = NativeSchemaSession.Create(Root, Catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Root, Catalog, Options).Value!;
        foreach (var (body, expected) in new[]
        {
            ("<item>2147483648</item>", NativeSchemaOutcome.Invalid),
            (string.Concat(Enumerable.Repeat("<bundle/>", 16)), NativeSchemaOutcome.Unsupported),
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
