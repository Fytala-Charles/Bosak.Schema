// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 December 2026
// PURPOSE              : Checks recursive model group references and assessment limits.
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

/// <summary>Checks repeating references to the original qualified root.</summary>
public sealed class RecursiveRootGroupTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:r"
                   xmlns="urn:r" elementFormDefault="qualified">
          <xs:simpleType name="Label"><xs:restriction base="xs:string"/></xs:simpleType>
          <xs:element name="item" type="Tree"/>
          <xs:attribute name="label" type="Label"/>
          <xs:group name="children"><xs:sequence>
            <xs:element ref="item" minOccurs="0" maxOccurs="unbounded"/>
          </xs:sequence></xs:group>
          <xs:complexType name="Tree"><xs:group ref="children"/><xs:attributeGroup ref="fields"/></xs:complexType>
          <xs:attributeGroup name="fields"><xs:attribute ref="label" use="optional"/></xs:attributeGroup>
        </xs:schema>
        """;

    private static NativeDecimalSchema Compile(string schema = Schema)
    {
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        return result.Value!;
    }

    private static string Document(string children) =>
        $"""<item xmlns="urn:r" xmlns:r="urn:r" r:label="top">{children}</item>""";

    /// <summary>Checks optional qualified attributes and content at every level.</summary>
    [Fact]
    public void RepeatedChildren()
    {
        var plan = Compile();
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Document("")).Outcome);
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Document("<item/><item r:label='child'><item/></item>")).Outcome);
        foreach (var body in new[] { "<item xmlns=''/>", "<item><other/></item>", "<item label='x'/>", "<item>text</item>" })
            Assert.Equal(NativeOutcome.Invalid, plan.Assess(Document(body)).Outcome);
    }

    /// <summary>Checks the aggregate element budget and depth independently.</summary>
    [Fact]
    public void Capacity()
    {
        var plan = Compile();
        var children = string.Concat(Enumerable.Repeat("<item/>", 14));
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Document($"<item>{children}</item>")).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(Document($"<item>{children}</item><item/>")).Outcome);
        Assert.Equal(NativeOutcome.Unsupported, plan.Assess(Document("<item><item><item/></item></item>")).Outcome);
    }

    /// <summary>Preserves singleton occurrence and enumeration checks.</summary>
    [Fact]
    public void Singleton()
    {
        var single = Schema.Replace("unbounded", "1").Replace(" use=\"optional\"", "").Replace("base=\"xs:string\"/>",
            "base=\"xs:string\"><xs:enumeration value=\"top\"/></xs:restriction>");
        var plan = Compile(single);
        Assert.Equal(NativeOutcome.Valid, plan.Assess(Document("<item/>")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Document("<item/><item/>")).Outcome);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess(Document("<item r:label='other'/>")).Outcome);
    }
}
