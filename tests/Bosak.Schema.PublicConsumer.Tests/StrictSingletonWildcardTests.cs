// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check strict singleton wildcard assessment in both public sessions.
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

/// <summary>Checks strict singleton wildcard assessment in both public sessions.</summary>
public sealed class StrictSingletonWildcardTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string rule, string target = "urn:test") => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" {(target == "" ? "" : $"targetNamespace='{target}'")}>
          <xs:element name="n" type="xs:integer"/>
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:any {rule}/>
          </xs:sequence></xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Resolves the declared integer by expanded name and preserves its original spelling.</summary>
    /// <param name="rule">Wildcard attributes.</param>
    /// <param name="target">Namespace shared by the root and integer declaration.</param>
    [Theory]
    [InlineData("", "urn:test")]
    [InlineData("namespace='##targetNamespace'", "")]
    [InlineData("namespace='##targetNamespace'", "urn:test")]
    [InlineData("namespace='##local'", "")]
    [InlineData("namespace='urn:test' processContents='strict' minOccurs='1' maxOccurs='1'", "urn:test")]
    public void ReadInteger(string rule, string target)
    {
        var schema = Schema(rule, target);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<root xmlns='{target}'><!--before--><n>+0042</n></root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(42, (int)a.ReadScalar(0).IntegerValue);
        Assert.Equal(42, (int)b.ReadElement([0]).IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        scalar.Dispose();
        node.Dispose();
        Assert.Throws<ObjectDisposedException>(() => a.ReadScalar(0));
        Assert.Throws<ObjectDisposedException>(() => b.ReadElement([0]));
    }

    /// <summary>Rejects a missing declaration, wrong namespace, wrong content or malformed value.</summary>
    /// <param name="rule">Wildcard attributes.</param>
    /// <param name="content">Content of the wildcard owner.</param>
    [Theory]
    [InlineData("", "")]
    [InlineData("", "text")]
    [InlineData("", "text<n>5</n>")]
    [InlineData("", "<n>5</n><n>6</n>")]
    [InlineData("", "<n>bad</n>")]
    [InlineData("", "<n><n>5</n></n>")]
    [InlineData("", "<n xmlns='urn:other'>5</n>")]
    [InlineData("namespace='urn:test'", "<other/>")]
    [InlineData("namespace='##local'", "<n>5</n>")]
    [InlineData("namespace='urn:other'", "<n>5</n>")]
    [InlineData("namespace='##targetNamespace'", "<n xmlns=''>5</n>")]
    [InlineData("", "<root/>")]
    public void Reject(string rule, string content) => Check(rule, content, NativeSchemaOutcome.Invalid);

    /// <summary>Checks recursive owner matches at and beyond the four-level budget.</summary>
    [Fact]
    public void Recursion()
    {
        Check("", "<root><root><n>5</n></root></root>", NativeSchemaOutcome.Valid);
        Check("", "<root><root><root><n>5</n></root></root></root>", NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Refuses shapes outside the qualified strict singleton scope.</summary>
    /// <param name="rule">Unsupported wildcard attributes.</param>
    [Theory]
    [InlineData("namespace='urn:test urn:other'")]
    [InlineData("namespace='##other'")]
    [InlineData("notNamespace='urn:other'")]
    [InlineData("minOccurs='0'")]
    [InlineData("maxOccurs='2'")]
    public void Refuse(string rule)
    {
        var schema = Schema(rule);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }

    private static void Check(string rule, string content, NativeSchemaOutcome expected)
    {
        var schema = Schema(rule);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<root xmlns='urn:test'>{content}</root>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }
}
