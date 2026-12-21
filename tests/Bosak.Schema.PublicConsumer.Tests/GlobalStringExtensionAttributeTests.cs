// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check global attribute references on string extensions.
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

/// <summary>Checks a global attribute on a named string extension.</summary>
public sealed class GlobalStringExtensionAttributeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:m="urn:metadata">
          <xs:complexType name="Text" META>
            <xs:simpleContent><xs:extension base="xs:string">
              <xs:attribute ref="code"/>
            </xs:extension></xs:simpleContent>
          </xs:complexType>
          <xs:element name="root" type="Text"/>
          <xs:attribute name="code" TYPE/>
        </xs:schema>
        """;

    /// <summary>Checks optional presence, lexical values, namespace isolation and XML export.</summary>
    /// <param name="type">Optional type on the global declaration.</param>
    /// <param name="metadata">Foreign attributes on the complex type.</param>
    [Theory]
    [InlineData("", "")]
    [InlineData("", "m:code='label'")]
    [InlineData("", "xmlns:a='bar' a:attr='test' m:name='other'")]
    [InlineData("type='xs:anySimpleType'", "m:code='label'")]
    [InlineData("type='xs:string'", "m:code='label'")]
    public void ReadValues(string type, string metadata)
    {
        const string uri = "https://example.org/ref.xsd";
        var schema = Schema.Replace("TYPE", type).Replace("META", metadata);
        var catalog = new Dictionary<string, string> { [uri] = schema };
        foreach (var direct in new[] { true, false })
        {
            using var scalar = (direct ? NativeSchemaSession.Create(schema, Options) :
                NativeSchemaSession.Create(uri, catalog, Options)).Value;
            using var node = (direct ? NativeSchemaNodeDataSession.Create(schema, Options) :
                NativeSchemaNodeDataSession.Create(uri, catalog, Options)).Value;
            Assert.NotNull(scalar);
            Assert.NotNull(node);
            foreach (var value in new[] { null, "", " 01 " })
            {
                var attribute = value is null ? "" : $" code='{value}'";
                var xml = $"<root{attribute}> text </root>";
                using var a = scalar.Assess(xml, Context).Value;
                using var b = node.Assess(xml, Context).Value;
                Assert.NotNull(a);
                Assert.NotNull(b);
                Assert.Equal(value is null ? 0 : 1, a.AttributeCount);
                Assert.Equal(" text ", b.ReadElement([]).StringValue);
                if (value is not null)
                {
                    Assert.Equal(value, a.ReadAttribute(0).Value.StringValue);
                    Assert.Equal(value, b.ReadAttribute([], "", "code").StringValue);
                }
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
            }
        }
    }

    /// <summary>Checks that metadata does not permit extra content.</summary>
    /// <param name="xml">Invalid instance.</param>
    [Theory]
    [InlineData("<root other='x'/>")]
    [InlineData("<root xmlns:m='urn:metadata' m:code='label'/>")]
    [InlineData("<root><child/></root>")]
    public void InvalidInstance(string xml)
    {
        var schema = Schema.Replace("TYPE", "").Replace("META", "m:code='label'");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
    }

    /// <summary>Checks that reserved metadata still goes through schema validation.</summary>
    /// <param name="metadata">Unsupported complex type attribute.</param>
    [Theory]
    [InlineData("other='x'")]
    [InlineData("xs:other='x'")]
    [InlineData("xml:lang='en'")]
    [InlineData("xmlns:i='http://www.w3.org/2001/XMLSchema-instance' i:other='x'")]
    public void Boundaries(string metadata)
    {
        var schema = Schema.Replace("TYPE", "").Replace("META", metadata);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
