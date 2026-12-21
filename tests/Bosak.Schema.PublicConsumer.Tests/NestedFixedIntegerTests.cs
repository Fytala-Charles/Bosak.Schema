// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check fixed integer synthesis and lexical export on anonymous child elements.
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

/// <summary>Checks omission, supplied values and export across repeated anonymous owners.</summary>
public sealed class NestedFixedIntegerTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string uses, bool grouped = false) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          {(grouped ? $"<xs:attributeGroup name='g'>{uses}</xs:attributeGroup>" : "")}
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="row" maxOccurs="2"><xs:complexType>
              {(grouped ? "<xs:attributeGroup ref='g'/>" : uses)}
            </xs:complexType></xs:element>
          </xs:sequence></xs:complexType></xs:element>
        </xs:schema>
        """;

    private const string Fixed = "<xs:attribute name='code' type='xs:int' fixed='+037'/>";

    /// <summary>Supplies the missing value only on its owner and preserves an equivalent original spelling.</summary>
    /// <param name="grouped">Whether to reference an attribute group.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RepeatedOwners(bool grouped)
    {
        var schema = Schema(Fixed, grouped);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<root><row code='0037'/><!--keep--><row/></root>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(37, (int)a.ReadDescendantAttribute(1).Value.IntegerValue);
        Assert.Equal(37, (int)b.ReadAttribute([1], "", "code").IntegerValue);
        var expected = XElement.Parse(xml.Replace("<row/>", "<row code='+037'/>"));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(expected, XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks required uses, invalid input and excluded fixed constraints.</summary>
    /// <param name="uses">Local declarations.</param>
    /// <param name="attributes">Supplied attributes.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(Fixed, "code='38'", NativeSchemaOutcome.Invalid)]
    [InlineData(Fixed, "code='bad'", NativeSchemaOutcome.Invalid)]
    [InlineData(Fixed, "other='37'", NativeSchemaOutcome.Invalid)]
    [InlineData("<xs:attribute name='code' type='xs:int' fixed='37' use='required'/>", "", NativeSchemaOutcome.Invalid)]
    [InlineData(Fixed + "<xs:attribute name='other' type='xs:int' fixed='5'/>", "", NativeSchemaOutcome.Unsupported)]
    [InlineData(Fixed + "<xs:attribute name='a' type='xs:string'/><xs:attribute name='b' type='xs:string'/><xs:attribute name='c' type='xs:string'/>", "", NativeSchemaOutcome.Unsupported)]
    public void Boundaries(string uses, string attributes, NativeSchemaOutcome expected)
    {
        var schema = Schema(uses);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<root><row {attributes}/></root>";
        Assert.Equal(expected, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(expected, node.Assess(xml, Context).Outcome);
    }
}
