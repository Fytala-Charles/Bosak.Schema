// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies named empty restrictions that prohibit a local attribute.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 08-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 08-12-2026     | Exercise bounded repeated global choice references.                                      |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Verifies explicit attribute prohibition through both assessment facades.</summary>
public sealed class NativeProhibitedAttributeConsumerTests
{
    /// <summary>Assesses the base and restriction at the root and through a finite global reference.</summary>
    /// <param name="nested">Whether the instance uses the finite sequence.</param>
    /// <param name="instance">Document to assess.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(false, "<item xmlns='urn:probe'/>", NativeSchemaOutcome.Valid)]
    [InlineData(false, "<item xmlns='urn:probe' keyField='abc'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, "<root xmlns='urn:probe'><item/></root>", NativeSchemaOutcome.Valid)]
    [InlineData(true, "<root xmlns='urn:probe'><item keyField='abc'/></root>", NativeSchemaOutcome.Invalid)]
    [InlineData(false, "<original xmlns='urn:probe' keyField='abc'/>", NativeSchemaOutcome.Valid)]
    public void AssessesRestriction(bool nested, string instance, NativeSchemaOutcome expected) =>
        Check(Schema(nested, "optional"), NativeSchemaOutcome.Valid, instance, expected);

    /// <summary>A restriction cannot prohibit a required attribute.</summary>
    [Fact]
    public void RejectsProhibitingRequiredAttribute() =>
        Check(Schema(false, "required"), NativeSchemaOutcome.Invalid, "", NativeSchemaOutcome.Invalid);

    /// <summary>Checks repetition and assessment capacity on the original global reference.</summary>
    /// <param name="minimum">Minimum occurrence of the choice.</param>
    /// <param name="count">Number of matching children.</param>
    /// <param name="lastChild">An optional extra child.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(0, 0, "", NativeSchemaOutcome.Valid)]
    [InlineData(1, 0, "", NativeSchemaOutcome.Invalid)]
    [InlineData(1, 1, "", NativeSchemaOutcome.Valid)]
    [InlineData(1, 16, "", NativeSchemaOutcome.Valid)]
    [InlineData(1, 17, "", NativeSchemaOutcome.Unsupported)]
    [InlineData(1, 1, "<item keyField='abc'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(1, 1, "<original/>", NativeSchemaOutcome.Invalid)]
    public void AssessesRepeatedGlobalReference(int minimum, int count, string lastChild, NativeSchemaOutcome expected)
    {
        var wrapper = $"""
            <xs:element name="root">
              <xs:complexType><xs:choice minOccurs="{minimum}" maxOccurs="unbounded">
                <xs:element ref="t:item"/>
              </xs:choice></xs:complexType>
            </xs:element>
            """;
        var children = string.Concat(Enumerable.Repeat("<item/>", count));
        var instance = $"<root xmlns='urn:probe'>{children}{lastChild}</root>";
        Check(Schema(false, "optional", wrapper), NativeSchemaOutcome.Valid, instance, expected);
    }

    private static string Schema(bool nested, string use, string? customWrapper = null)
    {
        const string wrapper = """
            <xs:element name="root">
              <xs:complexType><xs:sequence><xs:element ref="t:item"/></xs:sequence></xs:complexType>
            </xs:element>
            """;
        return $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:probe" targetNamespace="urn:probe">
              <xs:complexType name="Base"><xs:attribute name="keyField" type="xs:string" use="{use}"/></xs:complexType>
              <xs:complexType name="Derived">
                <xs:complexContent><xs:restriction base="t:Base">
                  <xs:attribute name="keyField" use="prohibited"/>
                </xs:restriction></xs:complexContent>
              </xs:complexType>
              <xs:element name="item" type="t:Derived"/>
              <xs:element name="original" type="t:Base"/>
              {(customWrapper ?? (nested ? wrapper : ""))}
            </xs:schema>
            """;
    }

    private static void Check(string schema, NativeSchemaOutcome compile, string xml, NativeSchemaOutcome expected)
    {
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = NativeSchemaSession.Create(schema, options);
        var node = NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal(compile, scalar.Outcome);
        Assert.Equal(compile, node.Outcome);
        using var scalarSession = scalar.Value;
        using var nodeSession = node.Value;
        if (compile == NativeSchemaOutcome.Valid)
        {
            var scalarAssessment = scalarSession!.Assess(xml, context);
            var nodeAssessment = nodeSession!.Assess(xml, context);
            using var scalarDocument = scalarAssessment.Value;
            using var nodeDocument = nodeAssessment.Value;
            Assert.Equal(expected, scalarAssessment.Outcome);
            Assert.Equal(expected, nodeAssessment.Outcome);
        }
    }
}
