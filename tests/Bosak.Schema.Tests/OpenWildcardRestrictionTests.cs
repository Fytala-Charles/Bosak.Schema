// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 24 December 2026
// PURPOSE              : Checks restrictions of a named zero-or-more lax wildcard.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 24-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks restrictions of a named zero-or-more lax wildcard.</summary>
public sealed class OpenWildcardRestrictionTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="B"><xs:sequence>
            <xs:any namespace="urn:a urn:b" processContents="lax" minOccurs="0" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType>
          <xs:complexType name="R"><xs:complexContent><xs:restriction base="B">
            <xs:openContent mode="interleave"><xs:any namespace="urn:a" processContents="lax"/></xs:openContent>
            <xs:sequence/>
          </xs:restriction></xs:complexContent></xs:complexType>
          <xs:element name="doc" type="R"/>
        </xs:schema>
        """;

    /// <summary>Checks base identity, narrowing, aliases and the assessment limit.</summary>
    [Fact]
    public void RestrictedSequence()
    {
        var result = NativeDecimalSchema.Compile(Schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        Assert.True(plan.Root.Type.IsComplexRestriction);
        Assert.Same(plan.NamedTypes.Single(t => t.Name == "B"), plan.Root.Type.DerivationBase);
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<doc/>").Outcome);
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<doc xmlns:a='urn:a'><a:x>42</a:x><y xmlns='urn:a'>97</y></doc>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<doc><x xmlns='urn:b'/></doc>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<doc><x/></doc>").Outcome);
        var full = string.Concat(Enumerable.Repeat("<a:x/>", 16));
        Assert.Equal(NativeOutcome.Valid, plan.Assess($"<doc xmlns:a='urn:a'>{full}</doc>").Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess($"<doc xmlns:a='urn:a'>{full}<a:x/></doc>").Outcome);
    }

    /// <summary>Rejects namespace widening and refuses other occurrence ranges.</summary>
    [Fact]
    public void RestrictionLimits()
    {
        static NativeOutcome Compile(string schema) =>
            NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024).Outcome;
        Assert.Equal(NativeOutcome.Invalid, Compile(Schema.Replace("urn:a urn:b", "urn:b")));
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema.Replace("unbounded", "1")));
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema.Replace("minOccurs=\"0\"", "minOccurs=\"1\"")));
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema.Replace("urn:a urn:b", "##any")));
    }
}
