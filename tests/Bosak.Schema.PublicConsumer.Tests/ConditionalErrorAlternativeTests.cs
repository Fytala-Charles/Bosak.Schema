// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Check tested xs:error alternatives and fallback in both public sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks conditional errors and implicit defaults in ordered type alternatives.</summary>
public sealed class ConditionalErrorAlternativeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Text = """<xs:alternative test="@type='text'" type="t:Text"/>""";
    private const string Error = """<xs:alternative test="@type='number'" type="xs:error"/>""";
    private const string Default = """<xs:alternative type="t:Base"/>""";
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:t" xmlns:t="urn:t">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element name="title" type="t:Base" maxOccurs="5">TABLE</xs:element>
          </xs:sequence></xs:complexType></xs:element>
          <xs:complexType name="Base" mixed="true">
            <xs:attribute name="type" type="xs:anySimpleType"/>
          </xs:complexType>
          <xs:complexType name="Text"><xs:simpleContent><xs:restriction base="t:Base">
            <xs:simpleType><xs:restriction base="xs:string"/></xs:simpleType>
          </xs:restriction></xs:simpleContent></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks per-occurrence selection and ordering of identical tests.</summary>
    /// <param name="table">Ordered alternatives.</param>
    /// <param name="titles">Document children.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData(Text + Error, "<title type='text'>x</title><title type='number'>1</title>", NativeSchemaOutcome.Invalid)]
    [InlineData(Error + Text, "<title type='number'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(Text + Error + Default, "<title type='number'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(Text + Error, "<title type='Number'/><title type=' number '/><title/>", NativeSchemaOutcome.Valid)]
    [InlineData(Text + Error, "<title xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='t:Text'/>", NativeSchemaOutcome.Unsupported)]
    [InlineData(Text + Error, "<title type='text'>x</title>", NativeSchemaOutcome.Valid)]
    public void Assess(string table, string titles, NativeSchemaOutcome expected) =>
        Check(Schema.Replace("TABLE", table), titles, expected);

    /// <summary>Checks that later matching branches cannot override the first.</summary>
    [Fact]
    public void FirstMatch()
    {
        var named = Text.Replace("text", "number");
        const string title = "<title type='number'>X</title>";
        Check(Schema.Replace("TABLE", named + Error + Default), title, NativeSchemaOutcome.Valid);
        Check(Schema.Replace("TABLE", Error + named + Default), title, NativeSchemaOutcome.Invalid);
    }

    private static void Check(string schema, string titles, NativeSchemaOutcome expected)
    {
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<t:root xmlns:t='urn:t'>{titles}</t:root>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
        if (expected != NativeSchemaOutcome.Valid) return;
        var root = XElement.Parse(xml);
        var index = 0;
        foreach (var child in root.Elements())
            Assert.Equal(child.Value, b!.ReadElement([index++]).StringValue);
        Assert.True(XNode.DeepEquals(root, XElement.Parse(a!.ExportXml())));
        Assert.True(XNode.DeepEquals(root, XElement.Parse(b!.ExportXml())));
    }
}
