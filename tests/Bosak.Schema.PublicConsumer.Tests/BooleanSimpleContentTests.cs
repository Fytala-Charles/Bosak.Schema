// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Verify named Boolean simple content, implicit attributes and global fixed values.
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

/// <summary>Verifies direct and multi-root Boolean simple content in both public sessions.</summary>
public sealed class BooleanSimpleContentTests
{
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string constraint, bool sibling = false) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:q" xmlns:q="urn:q">
          {(sibling ? "<xs:element name='root'/>" : "")}
          <xs:element name="E" type="q:Answer" {constraint}/>
          <xs:complexType name="Answer">
            <xs:simpleContent><xs:extension base="xs:boolean">
              <xs:attribute name="certainty"/>
            </xs:extension></xs:simpleContent>
          </xs:complexType>
        </xs:schema>
        """;

    /// <summary>Supplied content compares by value and empty content receives the fixed lexical form.</summary>
    /// <param name="sibling">Whether the schema also declares an implicit anyType root.</param>
    /// <param name="literal">Schema lexical form.</param>
    /// <param name="equivalent">An equivalent supplied lexical form.</param>
    /// <param name="expected">Expected typed Boolean.</param>
    [Theory]
    [InlineData(true, "true", "1", true)]
    [InlineData(false, "true", "1", true)]
    [InlineData(true, "0", "false", false)]
    [InlineData(false, "0", "false", false)]
    public void ReadsFixedValues(bool sibling, string literal, string equivalent, bool expected)
    {
        var schema = Schema($"fixed='{literal}'", sibling);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        foreach (var text in new[] { "", $"  {equivalent}  " })
        {
            var xml = $"<E xmlns='urn:q' certainty=' high '>{text}</E>";
            using var a = scalar.Assess(xml, Context).Value!;
            using var b = node.Assess(xml, Context).Value!;
            Assert.Equal(expected, a.ReadRootScalar().BooleanValue);
            Assert.Equal(expected, b.ReadElement([]).BooleanValue);
            Assert.Equal(" high ", a.ReadAttribute(0).Value.StringValue);
            Assert.Equal(" high ", b.ReadAttribute([], "", "certainty").StringValue);
            var exported = XElement.Parse(xml);
            if (text.Length == 0) exported.Value = literal;
            Assert.True(XNode.DeepEquals(exported, XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(exported, XElement.Parse(b.ExportXml())));
        }
        foreach (var text in new[] { expected ? "false" : "1", " ", "yes", "<child/>" })
        {
            var xml = $"<E xmlns='urn:q'>{text}</E>";
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(xml, Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(xml, Context).Outcome);
        }
    }

    /// <summary>Each declaration keeps its own fixed value when sharing one named type.</summary>
    [Fact]
    public void DistinguishesDeclarations()
    {
        var schema = Schema("fixed='true'").Replace("</xs:schema>",
            "<xs:element name='F' type='q:Answer' fixed='false'/></xs:schema>");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value!;
        using var a = scalar.Assess("<E xmlns='urn:q'/>", Context).Value!;
        using var b = node.Assess("<F xmlns='urn:q'/>", Context).Value!;
        Assert.True(a.ReadRootScalar().BooleanValue);
        Assert.False(b.ReadElement([]).BooleanValue);
    }

    /// <summary>Rejects invalid constraints even when an unrelated root would be selected.</summary>
    /// <param name="constraint">Global value constraint.</param>
    /// <param name="outcome">Expected compilation outcome.</param>
    [Theory]
    [InlineData("fixed='yes'", NativeSchemaOutcome.Invalid)]
    [InlineData("default='true'", NativeSchemaOutcome.Unsupported)]
    public void ChecksUnusedDeclarations(string constraint, NativeSchemaOutcome outcome)
    {
        var schema = Schema(constraint, true);
        Assert.Equal(outcome, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(outcome, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
