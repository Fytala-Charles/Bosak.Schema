// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check named and grouped fixed integer assessment in both public sessions.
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

/// <summary>Checks omission, supplied values and export across repeated named and grouped owners.</summary>
public sealed class NamedGroupedFixedIntegerTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string uses, bool grouped = false, bool named = true) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          {(grouped ? $"<xs:attributeGroup name='g'>{uses}</xs:attributeGroup>" : "")}
          {(named ? "<xs:complexType name='T'>" : "<xs:element name='root'><xs:complexType>")}
            {(grouped ? "<xs:attributeGroup ref='g'/>" : uses)}
          </xs:complexType>
          {(named ? "<xs:element name='root' type='T'/>" : "</xs:element>")}
        </xs:schema>
        """;

    private const string Fixed = "<xs:attribute name='code' type='xs:int' fixed='+037'/>";

    /// <summary>Checks augmented and original lexical values on root owners.</summary>
    /// <param name="grouped">Whether to reference a group.</param>
    /// <param name="named">Whether to name the owner type.</param>
    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void RootValues(bool grouped, bool named)
    {
        var schema = Schema(Fixed, grouped, named);
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var xml in new[] { "<root/>", "<root code='0037'/>" })
        {
            using var a = scalar.Assess(xml, Context).Value;
            using var b = node.Assess(xml, Context).Value;
            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.Equal(37, (int)a.ReadAttribute(0).Value.IntegerValue);
            Assert.Equal(37, (int)b.ReadAttribute([], "", "code").IntegerValue);
            var expected = XElement.Parse(xml.Replace("<root/>", "<root code='+037'/>"));
            Assert.True(XNode.DeepEquals(expected, XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(expected, XElement.Parse(b.ExportXml())));
        }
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
        var xml = $"<root {attributes}/>";
        Assert.Equal(expected, scalar.Assess(xml, Context).Outcome);
        Assert.Equal(expected, node.Assess(xml, Context).Outcome);
    }
}
