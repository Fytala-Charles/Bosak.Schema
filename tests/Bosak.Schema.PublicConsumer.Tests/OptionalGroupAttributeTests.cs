// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Verify optional implicit group attributes on source and package consumers.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercise optional attribute groups through both public creation routes.</summary>
public sealed class OptionalGroupAttributeTests
{
    private const string Member = "<xs:attribute name='code'/>";
    private const string Use = "<xs:attributeGroup ref='G'/>";
    private const string Group = "<xs:attributeGroup name='G'>" + Member + "</xs:attributeGroup>";
    private const string Extension = "<xs:simpleContent><xs:extension base='xs:string'>" + Use +
        "</xs:extension></xs:simpleContent>";
    private const string Schema = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" +
        "<xs:complexType name='Label'>" + Extension + "</xs:complexType>" +
        "<xs:element name='root' type='Label'/>" + Group + "</xs:schema>";
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 1, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Preserves supplied text, omits absent uses and rejects undeclared attributes.</summary>
    /// <param name="catalog">Whether the group is in an included document.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadValues(bool catalog)
    {
        const string uri = "https://example.test/root.xsd";
        var files = new Dictionary<string, string>
        {
            [uri] = Schema.Replace(Group, "").Replace("<xs:complexType", "<xs:include schemaLocation='group.xsd'/><xs:complexType"),
            ["https://example.test/group.xsd"] = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" + Group + "</xs:schema>"
        };
        using var scalar = (catalog ? NativeSchemaSession.Create(uri, files, Options) : NativeSchemaSession.Create(Schema, Options)).Value;
        using var node = (catalog ? NativeSchemaNodeDataSession.Create(uri, files, Options) : NativeSchemaNodeDataSession.Create(Schema, Options)).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var value in new[] { "  a  b  ", "", null })
        {
            var xml = value == null ? "<root>v</root>" : $"<root code='{value}'>v</root>";
            using var first = scalar.Assess(xml, Context).Value;
            using var second = node.Assess(xml, Context).Value;
            Assert.NotNull(first);
            Assert.NotNull(second);
            Assert.Equal(value == null ? 0 : 1, first.AttributeCount);
            if (value == null) continue;
            var attr = first.ReadAttribute(0);
            Assert.Equal("code", attr.LocalName);
            Assert.Empty(attr.NamespaceUri);
            Assert.Equal(value, attr.Value.StringValue);
            Assert.Equal(value, second.ReadAttribute([], "", "code").StringValue);
        }
        const string invalid = "<root other='x'/>";
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(invalid, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(invalid, Context).Outcome);
    }

    /// <summary>Refuses declarations outside the implicit group profile.</summary>
    /// <param name="suffix">Additional attributes or members on the group declaration.</param>
    [Theory]
    [InlineData("use='required'")]
    [InlineData("form='qualified'")]
    [InlineData("fixed='x'")]
    [InlineData("default='x'")]
    [InlineData("inheritable='true'")]
    [InlineData("type='xs:anySimpleType'")]
    [InlineData("/><xs:attribute name='other' type='xs:string'")]
    public void Excluded(string suffix) =>
        Refused(Schema.Replace(Member, $"<xs:attribute name='code' {suffix}/>"));

    /// <summary>Retains the original public refusal for the equivalent direct local omission.</summary>
    [Fact]
    public void DirectOmission() => Refused(Schema.Replace(Group, "").Replace(Use, Member));

    private static void Refused(string schema)
    {
        var s = NativeSchemaSession.Create(schema, Options);
        var n = NativeSchemaNodeDataSession.Create(schema, Options);
        using var a = s.Value;
        using var b = n.Value;
        Assert.Equal(NativeSchemaOutcome.Unsupported, s.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, n.Outcome);
        Assert.Null(a);
        Assert.Null(b);
        Assert.Equal("BSK-NATIVE-SCHEMA-UNSUPPORTED", Assert.Single(s.Diagnostics).Code);
        Assert.Equal("BSK-NATIVE-SCHEMA-UNSUPPORTED", Assert.Single(n.Diagnostics).Code);
    }
}
