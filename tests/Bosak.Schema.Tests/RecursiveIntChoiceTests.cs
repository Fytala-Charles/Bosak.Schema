// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 December 2026
// PURPOSE              : Checks recursive local choices, int values and document limits.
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
//                      | Charles Korthout | 0.2   | 26-12-2026     | Check the shared 18-element limit and validate the last admitted leaf.                   |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks bounded recursive choices with a single int leaf.</summary>
public sealed class RecursiveIntChoiceTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="tree" type="Branch"/>
          <xs:complexType name="Branch">
            <xs:choice minOccurs="0" maxOccurs="unbounded">
              <xs:element name="number" type="xs:int"/>
              <xs:element name="group" type="Branch"/>
            </xs:choice>
          </xs:complexType>
        </xs:schema>
        """;

    private static NativeDecimalSchema Compile()
    {
        var result = NativeDecimalSchema.Compile(Schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        return result.Value!;
    }

    /// <summary>Preserves the local declaration and typed leaf order across siblings and levels.</summary>
    [Fact]
    public void LocalDeclarations()
    {
        var plan = Compile();
        Assert.Equal(NativeOutcome.Valid, plan.Assess("<tree/>").Outcome);
        var result = plan.Assess("<tree><number>-1</number><group><group><number>+02</number></group></group><number>3</number></tree>");
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        var states = result.Value!.Elements;
        Assert.Equal(new[] { "tree", "number", "group", "group", "number", "number" },
            states.Select(s => s.Declaration!.Name));
        Assert.Same(states[2].Declaration, states[3].Declaration);
        Assert.Same(states[0].Declaration!.Type, states[2].Declaration!.Type);
        Assert.Equal(new[] { -1, 2, 3 }, states.Where(s => s.IntegerValue.HasValue).Select(s => (int)s.IntegerValue!.Value));
    }

    /// <summary>Rejects undeclared content and int values outside their lexical or numeric range.</summary>
    [Fact]
    public void InvalidContent()
    {
        var plan = Compile();
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<tree extra='1'/>").Outcome);
        foreach (var content in new[] { "<tree/>", "<number extra='1'>0</number>", "<group>text</group>", "<group extra='1'/>",
            "<number>2147483648</number>", "<number>1.5</number>", "<number xmlns='urn:x'>1</number>" })
        {
            var result = plan.Assess($"<tree><group>{content}</group></tree>");
            Assert.True(result.Outcome == NativeOutcome.Invalid, $"{content} {result.Outcome} {result.Diagnostic}");
        }
    }

    /// <summary>Charges bundles and leaves to the same budget across all depths.</summary>
    [Fact]
    public void Limits()
    {
        var plan = Compile();
        var body = string.Concat(Enumerable.Repeat("<number>1</number>", 16));
        Assert.Equal(NativeOutcome.Valid, plan.Assess($"<tree><group>{body}</group></tree>").Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess($"<tree>{body}<number>2147483648</number></tree>").Outcome);
        foreach (var xml in new[] { $"<tree><group>{body}</group><group/></tree>",
            "<tree><group><group><group><number>1</number></group></group></group></tree>" })
        {
            var result = plan.Assess(xml);
            Assert.Equal(NativeOutcome.Unsupported, result.Outcome);
            Assert.Equal(NativeDecimalUnsupportedReason.RepresentationCapacity, result.UnsupportedReason);
        }
    }

    /// <summary>Leaves unrelated branch types and other occurrence ranges outside this profile.</summary>
    [Fact]
    public void OtherChoices()
    {
        foreach (var schema in new[] { Schema.Replace("xs:int", "xs:long"), Schema.Replace("unbounded", "2"),
            Schema.Replace("minOccurs=\"0\"", "minOccurs=\"1\"") })
            Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024).Outcome);
    }
}
