// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check child wildcard identity and repeated choice processing.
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

/// <summary>Checks child wildcard identity, occurrence limits and typed values in both sessions.</summary>
public sealed class ChildAttributeWildcardTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.test/entry.xsd";
    private const string Lax = "<element name='lax'><complexType><anyAttribute processContents='lax'/></complexType></element>";
    private const string Skip = "<element name='skip'><complexType><anyAttribute processContents='skip' namespace='##other'/></complexType></element>";
    private const string Strict = "<element name='strict'><complexType><anyAttribute/></complexType></element>";

    private static Dictionary<string, string> Catalog(string maximum = "unbounded")
    {
        var group = maximum == "sequence" ? $"<sequence>{Lax}</sequence>" :
            $"<choice maxOccurs='{maximum}'>{Lax}{Skip}{Strict}</choice>";
        return new()
        {
            [Root] = $"""
                <schema xmlns="http://www.w3.org/2001/XMLSchema" targetNamespace="foo" elementFormDefault="qualified">
                  <import namespace="bar" schemaLocation="foreign.xsd"/>
                  <attribute name="a" type="integer"/>
                  <element name="root"><complexType>{group}</complexType></element>
                </schema>
                """,
            ["https://example.test/foreign.xsd"] = """
                <schema xmlns="http://www.w3.org/2001/XMLSchema" targetNamespace="bar">
                  <attribute name="a" type="integer"/>
                </schema>
                """
        };
    }

    private static string Xml(string content) => $"<root xmlns='foo' xmlns:f='foo' xmlns:b='bar'>{content}</root>";

    /// <summary>Keeps unvalidated and declared values on their original child through session disposal.</summary>
    /// <param name="maximum">Sequence or choice occurrence bound.</param>
    [Theory]
    [InlineData("sequence")]
    [InlineData("1")]
    [InlineData("unbounded")]
    public void ReadValues(string maximum)
    {
        var files = Catalog(maximum);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var repeated = maximum == "unbounded";
        var xml = Xml("  <lax b:a='-2' other=' raw ' f:a='1'/>" +
            (repeated ? "<skip b:a='bad'/><strict b:a='4'/><lax other='last'/>" : ""));
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("  ", a.ReadRootScalar().StringValue);
        Assert.Equal("  ", b.ReadElement([]).StringValue);
        Assert.Equal(0, a.AttributeCount);
        Assert.Equal(repeated ? 6 : 3, a.DescendantAttributeCount);
        var fields = Enumerable.Range(0, a.DescendantAttributeCount).Select(i => a.ReadDescendantAttribute(i)).ToArray();
        Assert.Equal(repeated ? new[] { 0, 0, 0, 1, 2, 3 } : new[] { 0, 0, 0 },
            fields.Select(field => Assert.Single(field.OwnerElementPath)));
        var raw = fields.Single(f => f.LocalName == "other" && f.OwnerElementPath[0] == 0);
        Assert.Equal(" raw ", raw.Value.StringValue);
        Assert.Equal(-2, (int)fields.Single(f => f.NamespaceUri == "bar" && f.OwnerElementPath[0] == 0).Value.IntegerValue);
        Assert.Equal(" raw ", b.ReadAttribute([0], "", "other").StringValue);
        Assert.Equal(-2, (int)b.ReadAttribute([0], "bar", "a").IntegerValue);
        Assert.Equal(1, (int)b.ReadAttribute([0], "foo", "a").IntegerValue);
        if (repeated)
        {
            Assert.Equal("bad", b.ReadAttribute([1], "bar", "a").StringValue);
            Assert.Equal(4, (int)b.ReadAttribute([2], "bar", "a").IntegerValue);
            Assert.Equal("last", b.ReadAttribute([3], "", "other").StringValue);
        }
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        scalar.Dispose();
        node.Dispose();
        Assert.Throws<ObjectDisposedException>(() => a.DescendantAttributeCount);
        Assert.Throws<ObjectDisposedException>(() => b.ReadAttribute([0], "", "other"));
        Assert.Equal(" raw ", raw.Value.StringValue);
    }

    /// <summary>Rejects invalid content and malformed known values even after untyped attributes.</summary>
    /// <param name="content">Child content to validate.</param>
    [Theory]
    [InlineData("")]
    [InlineData("<unknown/>")]
    [InlineData("<lax>text</lax>")]
    [InlineData("<strict other='x'/>")]
    [InlineData("<skip local='x'/>")]
    [InlineData("<skip f:a='1'/>")]
    [InlineData("<lax other='x' b:a='bad'/>")]
    [InlineData("<skip b:a='bad'/><strict b:a='bad'/>")]
    public void Reject(string content) => Check("unbounded", content, NativeSchemaOutcome.Invalid);

    /// <summary>Distinguishes declared maxima from runtime representation limits.</summary>
    [Fact]
    public void Limits()
    {
        Check("unbounded", new string(' ', 1025) + "<lax other='x'/>", NativeSchemaOutcome.Unsupported);
        var children = string.Concat(Enumerable.Repeat("<lax/>", 16));
        Check("16", children, NativeSchemaOutcome.Valid);
        Check("16", children + "<lax/>", NativeSchemaOutcome.Invalid);
        Check("unbounded", children + "<lax/>", NativeSchemaOutcome.Unsupported);
        var attributes = string.Concat(Enumerable.Range(1, 16).Select(i => $" a{i}='x'"));
        Check("unbounded", $"<lax{attributes} extra='x'/>", NativeSchemaOutcome.Unsupported);
        var four = string.Concat(Enumerable.Repeat($"<lax{attributes}/>", 4));
        Check("unbounded", four, NativeSchemaOutcome.Valid);
        Check("unbounded", four + "<lax a='x'/>", NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Refuses two branches with the same expanded name before dispatch.</summary>
    [Fact]
    public void AmbiguousChoice()
    {
        var files = Catalog();
        files[Root] = files[Root].Replace("name='skip'", "name='lax'");
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Root, files, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
    }

    private static void Check(string maximum, string content, NativeSchemaOutcome expected)
    {
        var files = Catalog(maximum);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var left = scalar.Assess(Xml(content), Context);
        var right = node.Assess(Xml(content), Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }
}
