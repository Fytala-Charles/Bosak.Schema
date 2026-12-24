// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Checks expanded names, typed children and bounds in a named lax wildcard.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks expanded names, typed children and bounds in a named lax wildcard.</summary>
public sealed class NamedSequenceWildcardTests
{
    private const string Schema = """
        <schema xmlns="http://www.w3.org/2001/XMLSchema" targetNamespace="a" xmlns:p="a"
                elementFormDefault="qualified">
          <complexType name="T"><sequence>
            <any notNamespace="b c" notQName="p:a b p:c" processContents="lax" maxOccurs="unbounded"/>
          </sequence></complexType>
          <element name="a" type="integer"/>
          <element name="b" type="integer"/>
          <element name="c" type="integer"/>
          <element name="root" type="p:T"/>
        </schema>
        """;

    private static NativeDecimalSchema Compile(string xml)
    {
        var result = NativeDecimalSchema.Compile(xml, new(256, 256), default, 1024);
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        return result.Value!;
    }

    /// <summary>Checks canonical declaration identity, invalid children and the processing limit.</summary>
    [Fact]
    public void RequiredChildren()
    {
        var plan = Compile(Schema);
        const string child = "<b>1</b>";
        static string Wrap(string children) => $"<root xmlns='a'>{children}</root>";
        var result = plan.Assess(Wrap(child + "<u>text</u>"));
        Assert.Equal(NativeOutcome.Valid, result.Outcome);
        var global = plan.Roots.Single(r => r.Root.ExpandedName == XName.Get("b", "a")).Root;
        Assert.Same(global, result.Value!.Elements[1].Declaration);
        Assert.Null(result.Value.Elements[2].Declaration);
        foreach (var xml in new[] { "", "<a>1</a>", "<b>bad</b>", child + "<c>3</c>", "<u xmlns='b'/>" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess(Wrap(xml)).Outcome);
        var full = string.Concat(Enumerable.Repeat(child, 16));
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Wrap(full)).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(Wrap(full + child)).Outcome);
    }

    /// <summary>Checks default, inherited, rebound and unbound names at the wildcard.</summary>
    [Fact]
    public void ExclusionBindings()
    {
        const string xml = "<root xmlns='a'><b>1</b></root>";
        var explicitName = Schema.Replace("p:a b p:c", "p:b");
        Assert.Equal(NativeOutcome.Invalid, Compile(explicitName).Assess(xml).Outcome);
        var rebound = explicitName.Replace("<any ", "<any xmlns:p='other' ");
        Assert.Equal(NativeOutcome.Valid, Compile(rebound).Assess(xml).Outcome);
        var local = Schema.Replace("<any ", "<xs:any xmlns='a' xmlns:xs='http://www.w3.org/2001/XMLSchema' ");
        Assert.Equal(NativeOutcome.Invalid, Compile(local).Assess(xml).Outcome);
        foreach (var token in new[] { "missing:b", "p:b:b" })
            Assert.Equal(NativeOutcome.Invalid, NativeDecimalSchema.Compile(
                explicitName.Replace("p:b", token), new(256, 256), default, 1024).Outcome);
    }
}
