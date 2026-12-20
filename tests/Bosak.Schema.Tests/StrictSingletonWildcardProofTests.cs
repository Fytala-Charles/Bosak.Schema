// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check declaration authority for strict wildcard matches.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Bosak.Schema.Tests.NodeData;
using Bosak.XPath.Core.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks declaration authority for strict wildcard matches.</summary>
public sealed class StrictSingletonWildcardProofTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:test">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:any namespace="##targetNamespace"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:element name="bar"/>
        </xs:schema>
        """;

    /// <summary>Retains the canonical implicit anyType declaration and untypedAtomic value.</summary>
    [Fact]
    public void DeclarationIdentity()
    {
        using var f = new Fixture(Schema, "<root xmlns='urn:test'><bar> raw </bar></root>");
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var fact = f.Input.FactsFor((NativeSessionNode)f.Element([0]))!;
        Assert.Same(f.Provider.ResolveElementDeclaration(new("urn:test", "bar"), default).Value, fact.Declaration);
        Assert.True(fact.NativeType.IsAnyType);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
        Assert.Equal(" raw ", atom.Value.StringValue);
        f.Input.Dispose();
        Assert.Throws<ObjectDisposedException>(() => fact.Declaration);
    }

    /// <summary>Does not publish any facts when strict lookup fails.</summary>
    [Fact]
    public void MissingDeclaration()
    {
        using var f = new Fixture(Schema, "<root xmlns='urn:test'><missing/></root>");
        Assert.Equal(SchemaAssessmentStatus.Invalid, f.Assessment.Status);
        Assert.False(f.Input.IsAssessed);
        Assert.Empty(f.Assessment.Facts);
    }
}
