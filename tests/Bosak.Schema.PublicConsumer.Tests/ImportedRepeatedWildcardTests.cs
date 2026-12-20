// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check strict repeated wildcard imports and namespace identity.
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

/// <summary>Checks strict wildcard resolution across two supplied libraries.</summary>
public sealed class ImportedRepeatedWildcardTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.org/root.xsd";
    private const string Remote = "https://example.org/remote.xsd";
    private const string Local = "<xs:import schemaLocation='local.xsd'/>";
    private const string Foreign = "<xs:import namespace='urn:remote' schemaLocation='remote.xsd'/>";

    private static Dictionary<string, string> Catalog(bool reverse = false) => new()
    {
        [Root] = $"""
            <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:entry'>
              {(reverse ? Foreign + Local : Local + Foreign)}
              <xs:element name='foo'><xs:complexType><xs:sequence>
                <xs:any namespace='{(reverse ? "urn:remote ##local" : "##local urn:remote")}' maxOccurs='10'/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name='b' type='xs:string'/>
            </xs:schema>
            """,
        ["https://example.org/local.xsd"] =
            "<s:schema xmlns:s='http://www.w3.org/2001/XMLSchema'><s:element name='bar'/></s:schema>",
        [Remote] = """
            <s:schema xmlns:s='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:remote'>
              <s:element name='foo'/><s:element name='b' type='s:string'/>
            </s:schema>
            """
    };

    private static string Document(string children) =>
        $"<a:foo xmlns:a='urn:entry' xmlns:x='urn:remote'>{children}</a:foo>";

    /// <summary>Preserves child positions at the ceiling regardless of import and list order.</summary>
    /// <param name="reverse">Whether to reverse both schema orders.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadSequence(bool reverse)
    {
        var files = Catalog(reverse);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = Document("<bar>local</bar><x:foo>remote</x:foo>" +
            string.Concat(Enumerable.Range(2, 8).Select(i => $"<x:b>row{i}</x:b>")));
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        for (int i = 2; i < 10; i++)
        {
            Assert.Equal($"row{i}", a.ReadScalar(i).StringValue);
            Assert.Equal($"row{i}", b.ReadElement([i]).StringValue);
        }
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Rejects absent declarations, wrong namespaces, mixed text and occurrence violations.</summary>
    [Fact]
    public void RejectChildren()
    {
        var files = Catalog();
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var children in new[] { "", "<a:b/>", "<b/>", "<x:bar/>", "<bar/>text", "<x:b><bar/></x:b>",
                     "<bar/><x:missing/>", string.Concat(Enumerable.Repeat("<bar/>", 11)) })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(Document(children), Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(Document(children), Context).Outcome);
        }
    }

    /// <summary>Checks closed catalog resolution and finite admission limits.</summary>
    [Fact]
    public void CheckCatalog()
    {
        var files = Catalog();
        files[Root] = files[Root].Replace("'10'", "'11'");
        Check(NativeSchemaOutcome.Unsupported);
        files = Catalog();
        files[Remote] = files[Remote].Replace("urn:remote", "urn:other");
        Check(NativeSchemaOutcome.Invalid);
        files = Catalog();
        files[Remote] = files[Remote].Replace("name='b'", "name='foo'");
        Check(NativeSchemaOutcome.Invalid);
        files.Remove(Remote);
        Check(NativeSchemaOutcome.Unsupported);

        void Check(NativeSchemaOutcome expected)
        {
            Assert.Equal(expected, NativeSchemaSession.Create(Root, files, Options).Outcome);
            Assert.Equal(expected, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
        }
    }
}
