// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 December 2026
// PURPOSE              : Checks fixed union comparison and document identity for IDREFS values.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks fixed union comparison and document identity for IDREFS values.</summary>
public sealed class FixedIdRefsUnionTests
{
    private static NativeResult<NativeDecimalSchema> Compile(string value,
        string members = "xs:gYearMonth xs:IDREFS xs:long", string constraint = "fixed") =>
        NativeDecimalSchema.Compile($"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" {constraint}="{value}">
                <xs:simpleType><xs:union memberTypes="{members}"/></xs:simpleType>
              </xs:element>
            </xs:schema>
            """, new(256, 256), default, 1024);

    /// <summary>Distinguishes ordered list mismatches from unresolved matching references.</summary>
    [Fact]
    public void ListComparisonPrecedesIdentity()
    {
        var compiled = Compile("a b");
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        foreach (var text in new[] { "a b c", "a", "b a", "a c", "123", "2001-02" })
        {
            var result = plan.Assess($"<root>{text}</root>");
            Assert.Equal(NativeOutcome.Invalid, result.Outcome);
            Assert.Contains("differs from the fixed value", result.Diagnostic);
        }
        var unresolved = plan.Assess("<root> a  b </root>");
        Assert.Equal(NativeOutcome.Invalid, unresolved.Outcome);
        Assert.Contains("no element binding", unresolved.Diagnostic);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess("<root/>").Outcome);
    }

    /// <summary>Uses the chosen member and preserves the fixed numeric and calendar value spaces.</summary>
    [Fact]
    public void AtomicMembers()
    {
        Assert.Equal(NativeOutcome.Valid, Compile("42").Value!.Assess("<root>+0042</root>").Outcome);
        Assert.Equal(NativeOutcome.Valid, Compile("2001-02").Value!.Assess("<root>2001-02</root>").Outcome);
        Assert.Equal(NativeOutcome.Valid, Compile("abc", "xs:string xs:IDREFS").Value!.Assess("<root>abc</root>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, Compile("abc", "xs:IDREFS xs:string").Value!.Assess("<root>abc</root>").Outcome);
    }

    /// <summary>Retains the boundaries for defaults, ID membership and invalid literals.</summary>
    [Fact]
    public void ConstraintGuards()
    {
        Assert.Equal(NativeOutcome.Unsupported, Compile("a b", constraint: "default").Outcome);
        Assert.Equal(NativeOutcome.Unsupported, Compile("a", "xs:ID xs:IDREFS").Outcome);
        Assert.Equal(NativeOutcome.Unsupported, Compile("a", "xs:IDREFS xs:IDREFS").Outcome);
        Assert.Equal(NativeOutcome.Invalid, Compile("!").Outcome);
    }
}
