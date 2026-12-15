// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Verifies original atomic member selection after a date assertion fails.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies which atomic type the union selected.</summary>
public sealed class DateAssertionProofTests
{
    /// <summary>Checks the date threshold and fallback to the last member.</summary>
    /// <param name="date">Date being assessed.</param>
    /// <param name="name">Name of the accepting member.</param>
    [Theory]
    [InlineData("2009-12-31", "MYDATE")]
    [InlineData("2010-01-01", "date")]
    [InlineData("2010-10-10", "date")]
    public void SelectedMember(string date, string name)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="Example"><xs:simpleType>
                <xs:union memberTypes="MYINT MYDATE xs:date"/>
              </xs:simpleType></xs:element>
              <xs:simpleType name="MYINT"><xs:restriction base="xs:int">
                <xs:assertion test="$value mod 2 = 0"/>
              </xs:restriction></xs:simpleType>
              <xs:simpleType name="MYDATE"><xs:restriction base="xs:date">
                <xs:assertion test="$value lt xs:date('2010-01-01')"/>
              </xs:restriction></xs:simpleType>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var result = compiled.Value!.Assess($"<Example>{date}</Example>");
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        Assert.Equal(name, Assert.Single(result.Value!.Elements).ActualAtomicType!.Name);
    }
}
