// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check ID and IDREF assertions on supplied and defaulted attributes.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks assertions against supplied and defaulted identity attributes.</summary>
public sealed class IdentityAttributeAssertionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="ids">
            <xs:attribute name="id_attr" type="xs:ID" default="zxc"/>
            <xs:attribute name="idref_attr" type="xs:IDREF" default="zxc"/>
            <xs:assert test="//@id_attr = 'zxc'"/>
            <xs:assert test="//@idref_attr = 'zxc'"/>
          </xs:complexType>
          <xs:element name="root" type="ids"/>
        </xs:schema>
        """;

    /// <summary>Checks normalized comparisons and lexical export in both sessions.</summary>
    /// <param name="explicitId">Whether the input supplies its ID.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Defaults(bool explicitId)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var xml = explicitId ? "<root id_attr=' zxc '/>" : "<root/>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("zxc", a.ReadAttribute(1).Value.StringValue);
        Assert.Equal("zxc", b.ReadAttribute([], "", "idref_attr").StringValue);
        var expected = XElement.Parse(xml);
        if (!explicitId) expected.SetAttributeValue("id_attr", "zxc");
        expected.SetAttributeValue("idref_attr", "zxc");
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(b.ExportXml())));
    }

    /// <summary>Distinguishes assertion failures from unresolved references.</summary>
    /// <param name="id">Expected ID literal.</param>
    /// <param name="reference">Expected reference literal.</param>
    /// <param name="xml">Instance under assessment.</param>
    /// <param name="expected">Expected public verdict.</param>
    [Theory]
    [InlineData("abc", "zxc", "<root/>", NativeSchemaOutcome.Invalid)]
    [InlineData("zxc", "abc", "<root/>", NativeSchemaOutcome.Invalid)]
    [InlineData("abc", "zxc", "<root id_attr='abc'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("abc", "abc", "<root id_attr='abc' idref_attr='abc'/>", NativeSchemaOutcome.Valid)]
    [InlineData("zxc", "zxc", "<root id_attr='abc' idref_attr='abc'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("zxc", "zxc", "<root><child/></root>", NativeSchemaOutcome.Invalid)]
    public void Verdicts(string id, string reference, string xml, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace("@id_attr = 'zxc'", $"@id_attr = '{id}'")
            .Replace("@idref_attr = 'zxc'", $"@idref_attr = '{reference}'");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Checks unsupported expressions and owner shapes.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("//@id_attr", "//@other")]
    [InlineData("//@id_attr", "//@idref_attr")]
    [InlineData("//@id_attr", "string(//@id_attr)")]
    [InlineData("default=\"zxc\"", "")]
    [InlineData("name=\"root\"", "name=\"root\" nillable=\"true\"")]
    public void Refusals(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
