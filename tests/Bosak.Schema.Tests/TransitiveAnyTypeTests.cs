// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 24 December 2026
// PURPOSE              : Checks actual declarations and limits for repeated inherited anyType members.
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

/// <summary>Checks actual declarations and limits for repeated inherited anyType members.</summary>
public sealed class TransitiveAnyTypeTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:test"
                   xmlns:t="urn:test" elementFormDefault="qualified">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element ref="t:head" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:element name="last" substitutionGroup="t:middle"/>
          <xs:element name="middle" substitutionGroup="t:head"/>
          <xs:element name="head"/>
        </xs:schema>
        """;

    private static NativeDecimalSchema Compile(string xml)
    {
        var result = NativeDecimalSchema.Compile(xml, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        return result.Value!;
    }

    private static string Wrap(string children) => $"<root xmlns='urn:test'>{children}</root>";

    /// <summary>Checks actual global declarations and shared type identity in document order.</summary>
    [Fact]
    public void ActualDeclarations()
    {
        var plan = Compile(Schema);
        var globals = plan.Roots.ToDictionary(p => p.Root.Name, p => p.Root);
        var result = plan.Assess(Wrap("<last/><head/><middle/><last/>"));
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        int index = 1;
        foreach (var name in new[] { "last", "head", "middle", "last" })
        {
            var state = result.Value!.Elements[index++];
            Assert.Same(globals[name], state.Declaration!.CanonicalDeclaration);
            if (name != "head") Assert.Same(globals[name], state.Declaration);
            Assert.Same(globals["head"].Type, state.GoverningType);
        }
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<last xmlns='urn:test'/>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Wrap("<last xmlns='urn:other'/>")).Outcome);
    }

    /// <summary>Distinguishes explicit maximum violations from processing limits.</summary>
    [Fact]
    public void OccurrenceLimits()
    {
        var plan = Compile(Schema);
        var full = string.Concat(Enumerable.Repeat("<last/>", 16));
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Wrap("")).Outcome);
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Wrap(full)).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(Wrap(full + "<middle/>")).Outcome);
        var finite = Compile(Schema.Replace("unbounded", "16"));
        Assert.Equal(NativeOutcome.Invalid, finite.Assess(Wrap(full + "<middle/>")).Outcome);
    }

    /// <summary>Checks head blocking and invalid affiliation graphs.</summary>
    [Fact]
    public void BlockAndCycle()
    {
        var blocked = Compile(Schema.Replace("name=\"head\"", "name='head' block='substitution'"));
        Assert.Equal(NativeOutcome.Valid, blocked.Assess(Wrap("<head/>")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, blocked.Assess(Wrap("<last/>")).Outcome);
        foreach (var target in new[] { "t:last", "t:absent" })
        {
            var xml = Schema.Replace("substitutionGroup=\"t:head\"", $"substitutionGroup='{target}'");
            Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.Compile(xml, new(256, 256), default, 1024).Outcome);
        }
    }

    /// <summary>Checks member value lookup through the public assessment session.</summary>
    [Fact]
    public void MemberValues()
    {
        const string uri = "https://example.test/entry.xsd";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var catalog = new Dictionary<string, string> { [uri] = Schema };
        using var session = NativeSchemaSession.Create(uri, catalog, options).Value!;
        using var result = session.Assess(Wrap("<last>two</last><middle>one</middle>"),
            new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0)).Value!;
        Assert.Equal("two", result.ReadScalarItems(0).Single().StringValue);
        Assert.Equal("one", result.ReadScalarItems(1).Single().StringValue);
    }
}
