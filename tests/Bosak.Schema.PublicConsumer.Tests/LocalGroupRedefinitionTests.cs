// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check attribute group redefinitions and inherited fixed integer uses.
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

/// <summary>Exercises no-namespace group redefinitions using closed catalogs.</summary>
public sealed class LocalGroupRedefinitionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.test/entry.xsd";
    private const string First = "https://example.test/first.xsd";
    private const string Second = "https://example.test/second.xsd";

    private static string Wrap(string body) =>
        $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>{body}</xs:schema>";

    private static Dictionary<string, string> Pair(bool extend) => new()
    {
        [Root] = Wrap((extend ? """
            <xs:redefine schemaLocation="first.xsd">
              <xs:attributeGroup name="numbers">
                <xs:attributeGroup ref="numbers"/><xs:attribute name="extra" type="xs:int"/>
              </xs:attributeGroup>
            </xs:redefine>
            """ : "<xs:include schemaLocation='first.xsd'/>") + """
            <xs:redefine schemaLocation="second.xsd">
              <xs:attributeGroup name="record">
                <xs:attributeGroup ref="record"/><xs:attributeGroup ref="numbers"/>
              </xs:attributeGroup>
            </xs:redefine>
            <xs:element name="root" type="Row"/>
            <xs:complexType name="Row"><xs:attributeGroup ref="record"/></xs:complexType>
            """),
        [First] = Wrap("""
            <xs:attributeGroup name="numbers">
              <xs:attribute name="a" type="xs:int" use="required"/>
            </xs:attributeGroup>
            """),
        [Second] = Wrap("""
            <xs:attributeGroup name="record" xmlns:t="http://www.w3.org/2001/XMLSchema">
              <xs:attribute name="b" type="t:int"/>
            </xs:attributeGroup>
            """)
    };

    /// <summary>Combines both libraries and retains the original attribute types.</summary>
    /// <param name="extend">Whether the first library is itself redefined.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LinkedGroups(bool extend)
    {
        var files = Pair(extend);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = extend ? "<root a='1' b='+02' extra='3'/>" : "<root a='1' b='+02'/>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(1, (int)b.ReadAttribute([], "", "a").IntegerValue);
        Assert.Equal(2, (int)b.ReadAttribute([], "", "b").IntegerValue);
        if (extend) Assert.Equal(3, (int)b.ReadAttribute([], "", "extra").IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        foreach (var bad in new[] { "<root/>", "<root a='x'/>", "<root a='1' b='x'/>", "<root a='1' extra='x'/>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(bad, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(bad, Context).Outcome);
        }
    }

    /// <summary>Checks fixed integer equality on an inherited child attribute.</summary>
    /// <param name="extend">Whether to append an optional local use.</param>
    /// <param name="explicitType">Whether to declare the optional use as a string.</param>
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void FixedUse(bool extend, bool explicitType)
    {
        var note = explicitType ? "<xs:attribute name='note' type='xs:string'/>" : "<xs:attribute name='note'/>";
        var files = new Dictionary<string, string>
        {
            [Root] = Wrap($"""
                <xs:redefine schemaLocation="first.xsd"><xs:attributeGroup name="number">
                  <xs:attributeGroup ref="number"/>{(extend ? note : "")}
                </xs:attributeGroup></xs:redefine>
                <xs:element name="root"><xs:complexType><xs:sequence>
                  <xs:element name="item"><xs:complexType><xs:attributeGroup ref="number"/></xs:complexType></xs:element>
                </xs:sequence></xs:complexType></xs:element>
                """),
            [First] = Wrap("""
                <xs:attributeGroup name="number"><xs:attribute name="a" type="xs:int" fixed="12"/></xs:attributeGroup>
                """)
        };
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = extend ? "<root><item a='+012' note=' keep '/></root>" : "<root><item a='+012'/></root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(12, (int)b.ReadAttribute([0], "", "a").IntegerValue);
        if (extend) Assert.Equal(" keep ", b.ReadAttribute([0], "", "note").StringValue);
        var bad = xml.Replace("+012", "13");
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(bad, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(bad, Context).Outcome);
    }

    /// <summary>Requires the first include to provide the extension group directly.</summary>
    [Fact]
    public void MissingFirstInclude()
    {
        var files = Pair(false);
        files.Remove(First);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Root, files, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
    }

    /// <summary>Refuses missing or repeated catalog targets.</summary>
    /// <param name="repeat">Whether both directives target the same document.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IncompleteCatalog(bool repeat)
    {
        var files = Pair(true);
        if (repeat) files[Root] = files[Root].Replace("second.xsd", "first.xsd");
        else files.Remove(Second);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Root, files, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
    }
}
