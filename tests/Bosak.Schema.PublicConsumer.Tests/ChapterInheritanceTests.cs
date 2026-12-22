// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Check chapter defaults and inheritance in both public sessions.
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

/// <summary>Checks inline chapter defaults and inherited selector precedence.</summary>
public sealed class ChapterInheritanceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="doc"><xs:complexType>
            <xs:sequence><xs:element ref="chap" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute ref="lang" USE/>
          </xs:complexType></xs:element>
          <xs:element name="chap">
            <xs:alternative test="@lang='de'"><xs:complexType><xs:sequence>
              <xs:element name="de"/>
            </xs:sequence></xs:complexType></xs:alternative>
            <xs:alternative test="@lang='fr'"><xs:complexType><xs:sequence>
              <xs:element name="fr"/>
            </xs:sequence></xs:complexType></xs:alternative>
            <xs:alternative><xs:complexType><xs:sequence>
              <xs:element name="en"/>
            </xs:sequence></xs:complexType></xs:alternative>
          </xs:element>
          <xs:attribute name="lang" type="xs:language" GLOBAL/>
        </xs:schema>
        """;

    private static string Flag(string value) => value == "" ? "" : $"inheritable='{value}'";

    /// <summary>Checks each chapter against the selected branch and reads the first leaf.</summary>
    /// <param name="global">Declaration flag or empty for omission.</param>
    /// <param name="use">Reference flag or empty for omission.</param>
    /// <param name="content">Chapter content.</param>
    /// <param name="expected">Expected assessment.</param>
    [Theory]
    [InlineData("", "false", "<en>x</en>", NativeSchemaOutcome.Valid)]
    [InlineData("", "true", "<de>x</de>", NativeSchemaOutcome.Valid)]
    [InlineData("", "", "", NativeSchemaOutcome.Invalid)]
    [InlineData("", "", "<other/>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "", "<en/><en/>", NativeSchemaOutcome.Invalid)]
    [InlineData("", "", "<en xmlns='urn:other'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("true", "false", "<en>x</en>", NativeSchemaOutcome.Valid)]
    [InlineData("true", "0", "<de/>", NativeSchemaOutcome.Invalid)]
    [InlineData("1", "", "<de>x</de>", NativeSchemaOutcome.Valid)]
    [InlineData("true", "", "<en/>", NativeSchemaOutcome.Invalid)]
    [InlineData("false", "true", "<de>x</de>", NativeSchemaOutcome.Valid)]
    [InlineData("0", "1", "<en/>", NativeSchemaOutcome.Invalid)]
    [InlineData("false", "", "<en>x</en>", NativeSchemaOutcome.Valid)]
    public void Assess(string global, string use, string content, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace("GLOBAL", Flag(global)).Replace("USE", Flag(use));
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var xml = $"<doc lang='de'><chap>{content}</chap><chap>{content}</chap></doc>";
        var left = scalar.Assess(xml, Context);
        var right = node.Assess(xml, Context);
        using var a = left.Value;
        using var b = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
        if (expected != NativeSchemaOutcome.Valid) return;
        Assert.Equal("x", b!.ReadElement([0, 0]).StringValue);
        Assert.Equal("x", b.ReadElement([1, 0]).StringValue);
        Assert.Equal("de", b.ReadAttribute([], "", "lang").StringValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a!.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
    }

    /// <summary>Checks malformed flags and declarations outside the bounded selector profile.</summary>
    /// <param name="flag">Declaration flag.</param>
    /// <param name="type">Selector type.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData("yes", "language", NativeSchemaOutcome.Invalid)]
    [InlineData("true", "integer", NativeSchemaOutcome.Unsupported)]
    public void Refuse(string flag, string type, NativeSchemaOutcome expected)
    {
        var schema = Schema.Replace("GLOBAL", Flag(flag)).Replace("USE", Flag("false"))
            .Replace("xs:language", "xs:" + type);
        Assert.Equal(expected, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(expected, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
