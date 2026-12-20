// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check owner-local string keys, shared types and dynamic document budgets.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks local string keys across repeated owners and shared types.</summary>
public sealed class LocalStringKeyScopeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="store" type="Store"/>
          <xs:complexType name="Store"><xs:sequence>
            <xs:element name="page" type="Page" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Page"><xs:sequence>
            <xs:element name="group" type="Group" minOccurs="0" maxOccurs="11">
              <xs:key name="rows"><xs:selector xpath="row"/><xs:field xpath="@id"/></xs:key>
            </xs:element>
            <xs:element name="list" type="List" minOccurs="0"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Group"><xs:sequence>
            <xs:element name="row" type="Row" minOccurs="0" maxOccurs="11"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Row"><xs:sequence>
            <xs:element name="list" type="List" minOccurs="0" maxOccurs="11">
              <xs:key name="items"><xs:selector xpath="item"/><xs:field xpath="@code"/></xs:key>
            </xs:element>
          </xs:sequence><xs:attribute name="id" type="xs:string"/></xs:complexType>
          <xs:complexType name="List"><xs:sequence>
            <xs:element name="item" type="Item" minOccurs="0" maxOccurs="2"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="Item"><xs:attribute name="code" type="xs:string"/></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Only the nested list requires item codes. Values may repeat in separate groups.</summary>
    [Fact]
    public void SharedType()
    {
        const string group = "<group><row id=''><list><item code=' x '/><item code='x'/></list></row></group>";
        var xml = $"<store><page>{group}{group}<list><item/><item/></list></page></store>";
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("", b.ReadAttribute([0, 0, 0], "", "id").StringValue);
        Assert.Throws<ArgumentOutOfRangeException>(() => b.ReadAttribute([0, 0, 0, 0, 0], "", "code"));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks missing and duplicate values and document limits in both sessions.</summary>
    [Fact]
    public void Boundaries()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var rows in new[] { "<row/>", "<row id=''/><row id=''/>",
            "<row id='x'><list><item/></list></row>",
            "<row id='x'><list><item code='a'/><item code='a'/></list></row>" })
            Check($"<page><group>{rows}</group></page>", NativeSchemaOutcome.Invalid);
        Check("<page>" + string.Concat(Enumerable.Repeat("<group/>", 11)) + "</page>", NativeSchemaOutcome.Valid);
        Check("<page>" + string.Concat(Enumerable.Repeat("<group/>", 12)) + "</page>", NativeSchemaOutcome.Invalid);
        Check(string.Concat(Enumerable.Repeat("<page/>", 63)), NativeSchemaOutcome.Valid);
        Check(string.Concat(Enumerable.Repeat("<page/>", 64)), NativeSchemaOutcome.Unsupported);

        void Check(string pages, NativeSchemaOutcome expected)
        {
            var xml = $"<store>{pages}</store>";
            var a = scalar.Assess(xml, Context);
            var b = node.Assess(xml, Context);
            using var first = a.Value;
            using var second = b.Value;
            Assert.Equal(expected, a.Outcome);
            Assert.Equal(expected, b.Outcome);
        }
    }

    /// <summary>Rejects selector paths outside the single-step profile.</summary>
    [Fact]
    public void DescendantSelector()
    {
        var schema = Schema.Replace("xpath=\"row\"", "xpath=\".//row\"");
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
