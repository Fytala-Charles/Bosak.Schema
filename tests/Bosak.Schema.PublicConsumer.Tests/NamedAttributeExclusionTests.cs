// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks strict imported integer attributes and independent exclusions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks strict imported integer attributes and independent exclusions.</summary>
public sealed class NamedAttributeExclusionTests
{
    private const string Root = "https://example.test/entry.xsd";
    private const string Left = "https://example.test/left.xsd";
    private const string Right = "https://example.test/right.xsd";

    private static Dictionary<string, string> Catalog() => new()
    {
        [Root] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="entry"
                       xmlns:e="entry" xmlns:r="left">
              <xs:import namespace="left" schemaLocation="left.xsd"/>
              <xs:import namespace="right" schemaLocation="right.xsd"/>
              <xs:complexType name="Record">
                <xs:anyAttribute xmlns:r="right" notNamespace="left entry" notQName="r:blocked"/>
              </xs:complexType>
              <xs:attribute name="value" type="xs:integer"/>
              <xs:element name="doc" type="e:Record"/>
            </xs:schema>
            """,
        [Left] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="left">
              <xs:attribute name="value" type="xs:integer"/>
            </xs:schema>
            """,
        [Right] = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="right">
              <xs:attribute name="blocked" type="xs:integer"/>
              <xs:attribute name="value" type="xs:integer"/>
            </xs:schema>
            """
    };

    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);

    /// <summary>Checks both exclusions, strict validation, namespace aliases and lexical preservation.</summary>
    /// <param name="attributes">Instance attributes.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("", NativeSchemaOutcome.Valid)]
    [InlineData("x:value='+007'", NativeSchemaOutcome.Valid)]
    [InlineData("value='1'", NativeSchemaOutcome.Invalid)]
    [InlineData("e:value='1'", NativeSchemaOutcome.Invalid)]
    [InlineData("l:value='1'", NativeSchemaOutcome.Invalid)]
    [InlineData("x:blocked='1'", NativeSchemaOutcome.Invalid)]
    [InlineData("x:missing='1'", NativeSchemaOutcome.Invalid)]
    [InlineData("x:value='1.5'", NativeSchemaOutcome.Invalid)]
    [InlineData("x:value='1' x:blocked='1'", NativeSchemaOutcome.Invalid)]
    public void StrictAttributes(string attributes, NativeSchemaOutcome expected)
    {
        var files = Catalog();
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<e:doc xmlns:e='entry' xmlns:l='left' xmlns:x='right' {attributes}/>";
        var first = scalar!.Assess(xml, context);
        var second = node!.Assess(xml, context);
        using var a = first.Value;
        using var b = second.Value;
        Assert.Equal(expected, first.Outcome);
        Assert.Equal(expected, second.Outcome);
        if (expected != NativeSchemaOutcome.Valid || attributes.Length == 0) return;
        Assert.Equal(7, a!.ReadAttributeItems(0).Single().IntegerValue);
        Assert.Equal(7, b!.ReadAttributeItems([], "right", "value").Single().IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks closed libraries, exact namespace names and the strict-only boundary.</summary>
    /// <param name="change">Catalog variation.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("missing", NativeSchemaOutcome.Unsupported)]
    [InlineData("mismatch", NativeSchemaOutcome.Invalid)]
    [InlineData("duplicate", NativeSchemaOutcome.Invalid)]
    [InlineData("string", NativeSchemaOutcome.Unsupported)]
    [InlineData("unknown", NativeSchemaOutcome.Unsupported)]
    [InlineData("case", NativeSchemaOutcome.Unsupported)]
    [InlineData("lax", NativeSchemaOutcome.Unsupported)]
    [InlineData("skip", NativeSchemaOutcome.Unsupported)]
    [InlineData("positive", NativeSchemaOutcome.Unsupported)]
    public void Boundaries(string change, NativeSchemaOutcome expected)
    {
        var files = Catalog();
        switch (change)
        {
            case "missing": files.Remove(Left); break;
            case "mismatch": files[Right] = files[Right].Replace("right", "Right", StringComparison.Ordinal); break;
            case "duplicate": files[Right] = files[Right].Replace("blocked", "value", StringComparison.Ordinal); break;
            case "string": files[Right] = files[Right].Replace("xs:integer", "xs:string", StringComparison.Ordinal); break;
            case "unknown": files[Root] = files[Root].Replace("left entry", "absent entry", StringComparison.Ordinal); break;
            case "case": files[Root] = files[Root].Replace("left entry", "Left entry", StringComparison.Ordinal); break;
            case "lax" or "skip":
                files[Root] = files[Root].Replace("notQName=", $"processContents='{change}' notQName=", StringComparison.Ordinal);
                break;
            case "positive": files[Root] = files[Root].Replace("notNamespace=", "namespace=", StringComparison.Ordinal); break;
        }
        var scalar = NativeSchemaSession.Create(Root, files, Options);
        var node = NativeSchemaNodeDataSession.Create(Root, files, Options);
        using var a = scalar.Value;
        using var b = node.Value;
        Assert.Equal(expected, scalar.Outcome);
        Assert.Equal(expected, node.Outcome);
    }
}
