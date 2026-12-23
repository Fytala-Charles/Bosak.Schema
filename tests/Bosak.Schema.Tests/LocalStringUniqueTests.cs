// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Verify local self-field uniqueness with instance-selected string values.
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

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks an unqualified local self field on a repeated sequence.</summary>
public sealed class LocalStringUniqueTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:q" xmlns="urn:q">
          <xs:element name="root">
            <xs:complexType><xs:sequence maxOccurs="unbounded">
              <xs:element name="v" type="xs:anySimpleType"/>
            </xs:sequence></xs:complexType>
            <xs:unique name="Distinct"><xs:selector xpath="./v"/><xs:field xpath="."/></xs:unique>
          </xs:element>
        </xs:schema>
        """;

    private static NativeSchemaSessionOptions Options => new(256, 256, 16384, 65536, 2, 256, 16, 256, 1024);
    private static string Document(params string[] values) =>
        "<q:root xmlns:q='urn:q' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' " +
        "xmlns:t='http://www.w3.org/2001/XMLSchema'>" +
        string.Concat(values.Select(text => $"<v xsi:type='t:string'>{text}</v>")) + "</q:root>";

    /// <summary>Verifies the duplicate diagnostic and distinct declared and effective type identities.</summary>
    [Fact]
    public void ComparesSelectedStringsWithoutReplacingTheDeclaration()
    {
        var plan = NativeDecimalSchema.Compile(Schema, new(256, 256), maxStringCharacters: 1024).Value!;
        var result = plan.Assess(Document("3.0", "4", "3.0"));
        Assert.Equal(NativeOutcome.Invalid, result.Outcome);
        Assert.Equal("Duplicate string identity-constraint value.", result.Diagnostic);
        using var owner = NativeNodeDataCore.Create(Schema, Options).Value!;
        using var assessment = owner.Assess(Document("3.0", "3.00"), DateTimeOffset.UnixEpoch, 0).Value!;
        var facts = assessment.Assessment.ElementFacts;
        Assert.Equal(3, facts.Length);
        Assert.Same(facts[1].NativeDeclaration, facts[2].NativeDeclaration);
        Assert.Equal("anySimpleType", facts[1].NativeDeclaration.Type.Name);
        Assert.Equal("string", facts[1].NativeType.Name);
        Assert.Same(facts[1].NativeType, facts[2].NativeType);
        var item = Assert.Single(facts[1].ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("3.0", item.Value.StringValue);
        Assert.Same(facts[1].Type, item.TypeEvidence.ActualType);
        Assert.Same(assessment.Assessment.Origin, item.TypeEvidence.OriginalAssessment);
    }
}
