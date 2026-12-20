// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check qualified two-field keys and descendant wildcard selection.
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

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks two-field string keys over a qualified table with a single child per owner.</summary>
public sealed class QualifiedRowKeyTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.org/table.xsd";

    private static string Schema(string selector, string attribute, bool qualified) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:table"
                   xmlns:p="urn:table" elementFormDefault="qualified"
                   attributeFormDefault="{(qualified ? "qualified" : "unqualified")}">
          <xs:element name="root">
            <xs:complexType><xs:sequence><xs:element ref="p:item" maxOccurs="unbounded"/></xs:sequence></xs:complexType>
            <xs:key name="pair"><xs:selector xpath="{selector}"/>
              <xs:field xpath="{attribute}"/><xs:field xpath="p:value"/>
            </xs:key>
          </xs:element>
          <xs:element name="item" type="p:record"/>
          <xs:complexType name="record">
            <xs:sequence><xs:element name="value" type="xs:string"/></xs:sequence>
            <xs:attribute name="code" type="xs:string"/>
          </xs:complexType>
        </xs:schema>
        """;

    private static string Item(string code, string value) =>
        $"<item {code}><value>{value}</value></item>";

    /// <summary>Checks the selector scope and qualified and local attribute matches.</summary>
    /// <param name="selector">Descendant selector.</param>
    /// <param name="field">Attribute field.</param>
    /// <param name="qualified">Whether the declared attribute is qualified.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(".//p:*", "@code", false, NativeSchemaOutcome.Invalid)]
    [InlineData(".//*", "@*", false, NativeSchemaOutcome.Invalid)]
    [InlineData(".//p:item", "@p:*", true, NativeSchemaOutcome.Valid)]
    [InlineData(".//p:item", "@p:code", true, NativeSchemaOutcome.Valid)]
    [InlineData(".//p:item", "@code", false, NativeSchemaOutcome.Valid)]
    [InlineData(".//p:item", "@*", false, NativeSchemaOutcome.Valid)]
    public void Scope(string selector, string field, bool qualified, NativeSchemaOutcome expected) =>
        Check(Schema(selector, field, qualified), Item(qualified ? "q:code='x'" : "code='x'", "1"), expected);

    /// <summary>Checks pair uniqueness, exact string values, completeness and table limits.</summary>
    [Fact]
    public void Pairs()
    {
        var schema = Schema(".//p:item", "@p:*", true);
        var first = Item("q:code='a'", "1");
        Check(schema, first + first, NativeSchemaOutcome.Invalid);
        Check(schema, first + Item("q:code='b'", "1"), NativeSchemaOutcome.Valid);
        Check(schema, first + Item("q:code='a'", " 1 "), NativeSchemaOutcome.Valid);
        Check(schema, first + Item("", "2"), NativeSchemaOutcome.Invalid);
        Check(schema, Item("code='a'", "2"), NativeSchemaOutcome.Invalid);
        var full = string.Concat(Enumerable.Range(0, 16).Select(i => Item($"q:code='{i}'", "1")));
        Check(schema, full, NativeSchemaOutcome.Valid);
        Check(schema, full + first, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Refuses unrelated namespace and path shapes before assessment.</summary>
    [Fact]
    public void Refuse()
    {
        foreach (var path in new[] { "@xs:*", "@code", "@p:other", "@p:code/p:other", "@p:*|@code" })
            Check(Schema(".//p:item", path, true), "", null);
        Check(Schema(".//p:item/p:value", "@p:*", true), "", null);
    }

    private static void Check(string schema, string content, NativeSchemaOutcome? expected)
    {
        var files = new Dictionary<string, string> { [Root] = schema };
        var xml = $"<root xmlns='urn:table' xmlns:q='urn:table'>{content}</root>";
        foreach (var direct in new[] { false, true })
        {
            var a = direct ? NativeSchemaSession.Create(schema, Options) : NativeSchemaSession.Create(Root, files, Options);
            var b = direct ? NativeSchemaNodeDataSession.Create(schema, Options) : NativeSchemaNodeDataSession.Create(Root, files, Options);
            using var scalar = a.Value;
            using var node = b.Value;
            var compile = expected.HasValue ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Unsupported;
            Assert.Equal(compile, a.Outcome);
            Assert.Equal(compile, b.Outcome);
            if (!expected.HasValue) continue;
            var first = scalar!.Assess(xml, Context);
            var second = node!.Assess(xml, Context);
            using var document = first.Value;
            using var tree = second.Value;
            Assert.Equal(expected.Value, first.Outcome);
            Assert.Equal(expected.Value, second.Outcome);
        }
    }
}
