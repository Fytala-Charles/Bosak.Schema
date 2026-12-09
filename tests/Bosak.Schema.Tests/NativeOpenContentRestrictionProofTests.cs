// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies the base identity and wildcard subset of an open-content restriction.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 08-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================|
//                      | Charles Korthout | 0.2   | 08-12-2026     | Verify the original redefine base has no public name.                                  |
//                      | Charles Korthout | 0.3   | 09-12-2026     | Use the shared private complex-type base in the redefine proof.                          |
// ===========================================================================================================================================================
using Bosak.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies the actual base type and wildcard subset of a named restriction.</summary>
public sealed class NativeOpenContentRestrictionProofTests
{
    private static string Schema(string restrictedNamespace) => $$"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="basis">
            <xs:openContent><xs:any namespace="##other" processContents="lax"/></xs:openContent>
            <xs:sequence/>
          </xs:complexType>
          <xs:complexType name="restricted">
            <xs:complexContent>
              <xs:restriction base="basis">
                <xs:openContent mode="suffix"><xs:any namespace="{{restrictedNamespace}}" processContents="lax"/></xs:openContent>
                <xs:sequence/>
              </xs:restriction>
            </xs:complexContent>
          </xs:complexType>
          <xs:element name="doc" type="restricted"/>
        </xs:schema>
        """;

    /// <summary>Checks that the governing type retains the original named base.</summary>
    [Fact]
    public void RestrictedTypeRetainsBaseIdentity()
    {
        var compiled = NativeDecimalSchema.Compile(Schema("urn:allowed"), new(256, 256), maxStringCharacters: 1024);
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        var basis = plan.NamedTypes.Single(type => type.Name == "basis");
        var restricted = plan.NamedTypes.Single(type => type.Name == "restricted");
        var result = plan.Assess("<doc><extra xmlns='urn:allowed'>content</extra></doc>");
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        Assert.Same(restricted, result.Value!.Elements[0].GoverningType);
        Assert.True(restricted.IsComplexRestriction);
        Assert.Same(basis, restricted.DerivationBase);
    }

    /// <summary>Checks that a restriction cannot widen the base wildcard.</summary>
    [Fact]
    public void RestrictedTypeRejectsNamespaceOutsideBase()
    {
        var compiled = NativeDecimalSchema.Compile(Schema("##local"), new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Invalid, compiled.Outcome);
    }

    /// <summary>Checks that the original component is reachable through derivation and stays anonymous.</summary>
    [Fact]
    public void RedefineBindsSelfBaseToAnonymousOriginal()
    {
        const string entryUri = "https://example.test/entry.xsd";
        const string targetUri = "https://example.test/target.xsd";
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [entryUri] = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
                  <xs:redefine schemaLocation="target.xsd">
                    <xs:complexType name="beta">
                      <xs:complexContent><xs:restriction base="beta"><xs:sequence/></xs:restriction></xs:complexContent>
                    </xs:complexType>
                  </xs:redefine>
                  <xs:defaultOpenContent mode="suffix" appliesToEmpty="true">
                    <xs:any namespace="urn:allowed" processContents="lax"/>
                  </xs:defaultOpenContent>
                  <xs:element name="doc" type="beta"/>
                </xs:schema>
                """,
            [targetUri] = """
                <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
                  <xs:complexType name="beta">
                    <xs:openContent><xs:any namespace="##other" processContents="lax"/></xs:openContent>
                    <xs:sequence/>
                  </xs:complexType>
                </xs:schema>
                """
        };
        var assembled = NativeDecimalSchema.AssembleCatalog(entryUri, catalog, default);
        Assert.True(assembled.Outcome == NativeOutcome.Valid, assembled.Diagnostic);
        var schema = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(schema.Text, new(256, 256), default, 1024,
            schema.SimpleTypeNamespaces, schema.ChameleonOrigins, schema.RedefinedComplexBase);
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        var derived = Assert.Single(plan.NamedTypes.Where(type => type.Name == "beta"));
        var original = derived.DerivationBase;
        Assert.NotNull(original);
        Assert.Null(original.Name);
        Assert.DoesNotContain(original, plan.NamedTypes);
        Assert.True(derived.IsComplexRestriction);
        var result = plan.Assess("<doc><extra xmlns='urn:allowed'/></doc>");
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        Assert.Same(derived, result.Value!.Elements[0].GoverningType);
    }
}
