// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Verify fixed integer attribute groups in both public assessment sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 19-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks fixed integer uses through a local group and a projected identity redefine.</summary>
public sealed class FixedIntegerGroupTests
{
    private const string Uri = "https://example.test/entry.xsd";
    private const string Group = """
        <xs:attributeGroup name='details'>
          <xs:attribute name='code' type='xs:int' fixed='-42'/>
          <xs:attribute name='label' type='xs:string'/>
          <xs:attribute name='note' type='xs:string'/>
        </xs:attributeGroup>
        """;
    private const string Directive = """
        <xs:redefine schemaLocation='group.xsd'>
          <xs:attributeGroup name='details'><xs:attributeGroup ref='t:details'/></xs:attributeGroup>
        </xs:redefine>
        """;
    private static string Entry(string definition) => $$"""
        <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns:t='urn:test'
                   targetNamespace='urn:test' elementFormDefault='qualified'>
          {{definition}}
          <xs:element name='root'><xs:complexType><xs:choice>
            <xs:element name='item' type='t:Item'/>
          </xs:choice></xs:complexType></xs:element>
          <xs:complexType name='Item'><xs:attributeGroup ref='t:details'/></xs:complexType>
        </xs:schema>
        """;

    private static Dictionary<string, string> Files(string group) => new()
    {
        [Uri] = Entry(Directive),
        ["https://example.test/group.xsd"] =
            $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>{group}</xs:schema>"
    };

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Checks typed readback, augmented XML and failures in both sessions.</summary>
    /// <param name="catalog">Whether to project the group from a closed catalog.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Assess(bool catalog)
    {
        using var scalar = (catalog ? NativeSchemaSession.Create(Uri, Files(Group), Options)
            : NativeSchemaSession.Create(Entry(Group), Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(Uri, Files(Group), Options)
            : NativeSchemaNodeDataSession.Create(Entry(Group), Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        static string Xml(string attrs) => $"<t:root xmlns:t='urn:test'><t:item {attrs}/></t:root>";
        foreach (var attrs in new[] { "", "code='-042'", "label='example' note='text'" })
        {
            var xml = Xml(attrs);
            using var a = scalar.Assess(xml, Context).Value;
            using var b = node.Assess(xml, Context).Value;
            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.Equal(-42, a.ReadDescendantAttribute(0).Value.IntegerValue);
            Assert.Equal(-42, b.ReadAttribute([0], "", "code").IntegerValue);
            var expected = XElement.Parse(xml);
            var child = expected.Elements().Single();
            if (child.Attribute("code") is null) child.SetAttributeValue("code", "-42");
            Assert.True(XNode.DeepEquals(expected, XElement.Parse(a.ExportXml())), a.ExportXml());
            Assert.True(XNode.DeepEquals(expected, XElement.Parse(b.ExportXml())), b.ExportXml());
        }
        foreach (var attrs in new[] { "code='42'", "code='bad'", "t:code='-42'", "code='-42' t:code='-42'" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(Xml(attrs), Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(Xml(attrs), Context).Outcome);
        }
    }

    /// <summary>Checks the shape and fixed value at catalog compilation.</summary>
    /// <param name="replacement">Replacement for the integer constraint.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("", NativeSchemaOutcome.Unsupported)]
    [InlineData("fixed='-42' form='qualified'", NativeSchemaOutcome.Unsupported)]
    [InlineData("fixed='-42' use='required'", NativeSchemaOutcome.Unsupported)]
    [InlineData("fixed='2147483648'", NativeSchemaOutcome.Invalid)]
    public void Reject(string replacement, NativeSchemaOutcome expected)
    {
        var files = Files(Group.Replace("fixed='-42'", replacement));
        Assert.Equal(expected, NativeSchemaSession.Create(Uri, files, Options).Outcome);
        Assert.Equal(expected, NativeSchemaNodeDataSession.Create(Uri, files, Options).Outcome);
    }
}
