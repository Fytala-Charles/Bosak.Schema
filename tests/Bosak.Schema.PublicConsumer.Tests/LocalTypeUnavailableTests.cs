// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check QName availability conditions on local attributes.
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

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks conditional inclusion of local attributes in both assessment sessions.</summary>
public sealed class LocalTypeUnavailableTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"
                   xmlns:vc="http://www.w3.org/2007/XMLSchema-versioning"
                   xmlns:other="urn:other">
          <xs:element name="record"><xs:complexType><xs:sequence/>
            <xs:attribute name="key" use="required" CONDITION/>
            <xs:attribute name="note" use="optional"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;
    private const string Uri = "https://example.org/conditional.xsd";

    /// <summary>Checks list quantification, namespace context and the remaining optional use.</summary>
    /// <param name="condition">Versioning metadata on the required attribute.</param>
    /// <param name="retained">Whether the key remains required.</param>
    [Theory]
    [InlineData("vc:typeUnavailable=' vc:list-of-QNames xs:integer '", true)]
    [InlineData("vc:typeUnavailable='xs:integer other:integer'", true)]
    [InlineData("vc:typeUnavailable='integer'", true)]
    [InlineData("vc:typeUnavailable='other:a other:b'", true)]
    [InlineData("vc:typeUnavailable='xs:string xs:decimal xs:integer xs:boolean'", false)]
    [InlineData("vc:typeUnavailable='xs:string&#x9;xs:string'", false)]
    [InlineData("vc:typeUnavailable=' '", false)]
    [InlineData("xmlns:b='http://www.w3.org/2001/XMLSchema' vc:typeUnavailable='b:integer'", false)]
    [InlineData("xmlns='http://www.w3.org/2001/XMLSchema' vc:typeUnavailable='integer'", false)]
    [InlineData("xmlns:other='http://www.w3.org/2001/XMLSchema' vc:typeUnavailable='other:integer'", false)]
    [InlineData("vc:minVersion='2.0' vc:typeUnavailable='other:t'", false)]
    public void Filter(string condition, bool retained)
    {
        var schema = Schema.Replace("CONDITION", condition);
        var catalog = new Dictionary<string, string> { [Uri] = schema };
        foreach (var direct in new[] { true, false })
        {
            using var scalar = (direct ? NativeSchemaSession.Create(schema, Options) :
                NativeSchemaSession.Create(Uri, catalog, Options)).Value;
            using var node = (direct ? NativeSchemaNodeDataSession.Create(schema, Options) :
                NativeSchemaNodeDataSession.Create(Uri, catalog, Options)).Value;
            Assert.NotNull(scalar);
            Assert.NotNull(node);
            foreach (var attributes in new[] { "", " note='b'", " key=''", " key='x' note='b'", " extra='1'" })
            {
                var xml = $"<record{attributes}/>";
                var valid = attributes.Contains("key=") == retained && !attributes.Contains("extra=");
                var expected = valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
                var left = scalar.Assess(xml, Context);
                var right = node.Assess(xml, Context);
                using var a = left.Value;
                using var b = right.Value;
                Assert.Equal(expected, left.Outcome);
                Assert.Equal(expected, right.Outcome);
                if (valid && attributes.Contains("note="))
                    Assert.Equal("b", b!.ReadAttribute([], "", "note").StringValue);
            }
        }
    }

    /// <summary>Checks unsupported names and independent controls after an unavailable name.</summary>
    /// <param name="condition">Unsupported condition.</param>
    [Theory]
    [InlineData("vc:typeUnavailable='other:a unbound:t'")]
    [InlineData("vc:typeUnavailable='other:a bad:t:x'")]
    [InlineData("vc:typeUnavailable='xs:date'")]
    [InlineData("vc:typeUnavailable='other:a' vc:typeAvailable='xs:integer'")]
    [InlineData("vc:typeunavailable='xs:integer'")]
    public void Refuse(string condition)
    {
        var schema = Schema.Replace("CONDITION", condition);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }

    /// <summary>Checks the list length and character limits.</summary>
    [Fact]
    public void Limits()
    {
        Filter($"vc:typeUnavailable='{string.Join(" ", Enumerable.Repeat("xs:string", 16))}'", false);
        Refuse($"vc:typeUnavailable='{string.Join(" ", Enumerable.Repeat("xs:string", 17))}'");
        Filter($"vc:typeUnavailable='{new string('a', 256)}'", true);
        Refuse($"vc:typeUnavailable='{new string('a', 257)}'");
    }
}
