// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check current-date comparisons against required date children.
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

/// <summary>Checks current-date comparisons on singleton date children in both sessions.</summary>
public sealed class CurrentDateChildAssertionTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root" type="rootType"/>
          <xs:complexType name="rootType">
            <xs:sequence><xs:element name="when" type="xs:date"/></xs:sequence>
            <xs:assert test="current-date() gt when"/>
          </xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks session reuse, date-only comparison and typed readback.</summary>
    [Fact]
    public void Reuse()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<root><when>2000-02-29</when></root>";
        var now = new DateTimeOffset(2000, 2, 29, 23, 59, 59, TimeSpan.Zero);
        foreach (var seconds in new[] { 0, 1, 0 })
        {
            var context = new NativeSchemaAssessmentContext(now.AddSeconds(seconds), 0);
            var expected = seconds == 0 ? NativeSchemaOutcome.Invalid : NativeSchemaOutcome.Valid;
            var left = scalar.Assess(xml, context);
            var right = node.Assess(xml, context);
            using var a = left.Value;
            using var b = right.Value;
            Assert.Equal(expected, left.Outcome);
            Assert.Equal(expected, right.Outcome);
            if (expected == NativeSchemaOutcome.Invalid) continue;
            Assert.Equal(29, a!.ReadScalar(0).DateValue.Day);
            Assert.Equal(2000, b!.ReadElement([0]).DateValue.Year);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        }
    }

    /// <summary>Checks explicit and implicit timezone offsets and invalid content.</summary>
    /// <param name="content">Root content.</param>
    /// <param name="offset">Implicit timezone in minutes.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<when>2000-03-01</when>", 120, NativeSchemaOutcome.Valid)]
    [InlineData("<when>2000-03-01</when>", 60, NativeSchemaOutcome.Invalid)]
    [InlineData("<when>2000-03-01+02:00</when>", -60, NativeSchemaOutcome.Valid)]
    [InlineData("<when>2000-03-01Z</when>", 120, NativeSchemaOutcome.Invalid)]
    [InlineData("<when>2000-03-02</when>", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("<when>2000-02-30</when>", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("", 0, NativeSchemaOutcome.Invalid)]
    [InlineData("<when>1999-01-01</when><when>1999-01-01</when>", 0, NativeSchemaOutcome.Invalid)]
    public void Boundaries(string content, int offset, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        var context = new NativeSchemaAssessmentContext(new DateTimeOffset(2000, 3, 1, 0, 30, 0, TimeSpan.FromHours(1)), offset);
        var xml = $"<root>{content}</root>";
        var left = scalar.Assess(xml, context);
        var right = node.Assess(xml, context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Rejects expression and particle shapes outside the supported comparison.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("gt when", "gt other")]
    [InlineData("gt when", "ge when")]
    [InlineData("current-date()", "current-dateTime()")]
    [InlineData("name=\"when\"", "name=\"when\" minOccurs=\"0\"")]
    [InlineData("name=\"when\"", "name=\"when\" maxOccurs=\"2\"")]
    [InlineData("name=\"when\"", "name=\"when\" nillable=\"true\"")]
    [InlineData("<xs:assert ", "<xs:assert xpathDefaultNamespace=\"urn:other\" ")]
    public void Refusals(string before, string after)
    {
        var schema = Schema.Replace(before, after);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
