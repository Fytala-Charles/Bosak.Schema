// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 December 2026
// PURPOSE              : Checks global attribute libraries under strict wildcard validation.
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

/// <summary>Checks global attribute libraries under strict wildcard validation.</summary>
public sealed class BuiltinAttributeLibraryTests
{
    private static string Schema(int count = 44) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" finalDefault="restriction">
          <xs:attribute name="elapsed" id="a" type="xs:duration"/>
          <xs:attribute name="untyped" id="b"/>
          <xs:attribute name="asset" type="xs:ENTITY"/>
          <xs:attribute name="assets" type="xs:ENTITIES"/>
          {string.Concat(Enumerable.Range(4, count - 4).Select(n => $"<xs:attribute name='v{n}' type='xs:int'/>"))}
          <xs:element name="root" id="r"/>
          <xs:element name="row"><xs:complexType><xs:anyAttribute/></xs:complexType></xs:element>
        </xs:schema>
        """;

    private static NativeResult<NativeDecimalSchema> Compile(string schema) =>
        NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);

    /// <summary>Checks durations, implicit typing and strict attribute lookup at the capacity limit.</summary>
    [Fact]
    public void StrictLibrary()
    {
        var result = Compile(Schema(64));
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var plan = result.Value!;
        Assert.Equal(64, plan.GlobalAttributeDeclarations.Length);
        Assert.Equal("anySimpleType", plan.GlobalAttributeDeclarations[1].Type.Name);
        Assert.Same(plan.GlobalAttributeDeclarations[2].Type, plan.GlobalAttributeDeclarations[3].Type.ListItemType);
        foreach (var attribute in new[] { "elapsed='PT0S'", "elapsed='P1Y2M3DT1H'", "untyped='x'", "v63='7'" })
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<root><row {attribute}/></root>").Outcome);
        foreach (var attribute in new[] { "elapsed='P1Y2M3DT'", "unknown='x'", "v63='abc'" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<root><row {attribute}/></root>").Outcome);
        foreach (var attribute in new[] { "asset='logo'", "assets='logo icon'" })
            Assert.Equal(NativeOutcome.Unsupported, plan.Assess($"<root><row {attribute}/></root>").Outcome);
    }

    /// <summary>Checks schema ID uniqueness and guards against applying defaults to derived types.</summary>
    [Fact]
    public void MetadataAndLimits()
    {
        Assert.Equal(NativeOutcome.Invalid, Compile(Schema().Replace("id=\"r\"", "id='a'")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, Compile(Schema().Replace("id=\"a\"", "id='bad id'")).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema(65)).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, Compile(Schema().Replace("restriction", "#all")).Outcome);
        var named = Schema().Replace("</xs:schema>", "<xs:complexType name='Other'/></xs:schema>");
        Assert.Equal(NativeOutcome.Unsupported, Compile(named).Outcome);
    }
}
