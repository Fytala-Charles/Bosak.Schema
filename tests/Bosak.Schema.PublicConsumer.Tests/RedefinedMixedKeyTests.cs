// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check inherited order, mixed content and nested key enforcement.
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

/// <summary>Checks mixed children, inherited order and root-scoped keys in a redefined table.</summary>
public sealed class RedefinedMixedKeyTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.test/entry.xsd";
    private const string Library = "https://example.test/base.xsd";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:redefine schemaLocation="base.xsd">
                <xs:complexType name="Record"><xs:complexContent><xs:extension base="Record">
                  <xs:sequence><xs:element name="note">
                    <xs:complexType mixed="true"><xs:attribute name="code" type="xs:string"/></xs:complexType>
                  </xs:element></xs:sequence>
                </xs:extension></xs:complexContent></xs:complexType>
              </xs:redefine>
              <xs:element name="root">
                <xs:complexType><xs:sequence><xs:element ref="item" maxOccurs="unbounded"/></xs:sequence></xs:complexType>
                <xs:key name="ids"><xs:selector xpath=".//item/note"/><xs:field xpath="@code"/></xs:key>
              </xs:element>
              <xs:element name="item" type="Record"/>
            </xs:schema>
            """,
        [Library] = """
            <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema">
              <s:complexType name="Record"><s:sequence>
                <s:element name="title" type="s:string"/>
              </s:sequence></s:complexType>
            </s:schema>
            """
    };

    private static string Row(string code) => $"<item><title>x</title><note code='{code}'> same </note></item>";

    /// <summary>Checks exact values and document order on both public sessions.</summary>
    [Fact]
    public void PreserveValues()
    {
        var files = Catalog();
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = "<root>" + Row("a") + Row(" a ") + "</root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("x", b.ReadElement([0, 0]).StringValue);
        Assert.Equal(" same ", b.ReadElement([1, 1]).StringValue);
        Assert.Equal(" a ", b.ReadAttribute([1, 1], "", "code").StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Distinguishes structural and key failures from finite and operational limits.</summary>
    [Fact]
    public void EnforceRows()
    {
        var files = Catalog();
        Check(Row("x") + Row("y") + Row("x"), NativeSchemaOutcome.Invalid);
        Check(Row("") + Row(""), NativeSchemaOutcome.Invalid);
        Check("<item><title/><note/></item>", NativeSchemaOutcome.Invalid);
        Check("<item><title/><note code=''/></item>", NativeSchemaOutcome.Valid);
        Check("<item><note code='x'/></item>", NativeSchemaOutcome.Invalid);
        Check("<item><note code='x'/><title/></item>", NativeSchemaOutcome.Invalid);
        Check("<item><title/></item>", NativeSchemaOutcome.Invalid);
        Check("<item><title/><note code='x'><other/></note></item>", NativeSchemaOutcome.Invalid);
        var full = string.Concat(Enumerable.Range(1, 8).Select(i => Row($"n{i}")));
        Check(full, NativeSchemaOutcome.Valid);
        Check(full + Row("n9"), NativeSchemaOutcome.Unsupported);
        files[Root] = files[Root].Replace("unbounded", "2");
        Check(Row("a") + Row("b") + Row("c"), NativeSchemaOutcome.Invalid);

        void Check(string body, NativeSchemaOutcome expected)
        {
            using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
            using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
            Assert.NotNull(scalar);
            Assert.NotNull(node);
            var xml = $"<root>{body}</root>";
            var first = scalar.Assess(xml, Context);
            var second = node.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            Assert.Equal(expected, first.Outcome);
            Assert.Equal(expected, second.Outcome);
        }
    }

    /// <summary>Refuses changes that would silently bypass the required key or base type.</summary>
    [Fact]
    public void RejectUnsupportedShapes()
    {
        var files = Catalog();
        var original = files[Root];
        foreach (var path in new[] { ".//item/other", ".//item/note/more", ".//note" })
        {
            files[Root] = original.Replace(".//item/note", path);
            Check();
        }
        files[Root] = original.Replace("@code", "@other");
        Check();
        files[Root] = original;
        files[Library] = files[Library].Replace("s:string", "s:integer");
        Check();

        void Check()
        {
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Root, files, Options).Outcome);
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
        }
    }
}
