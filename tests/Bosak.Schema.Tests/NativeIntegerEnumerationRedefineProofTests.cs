// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 08 December 2026
// PURPOSE              : Verifies integer enumeration derivation through an anonymous redefine base.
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
// ===========================================================================================================================================================
using System.Text.Json;
using Bosak.Schema;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Verifies the anonymous original type under integer enumeration redefinition.</summary>
public sealed class NativeIntegerEnumerationRedefineProofTests
{
    /// <summary>Checks the relative namespace, hidden base, inherited value space and declared type.</summary>
    [Fact]
    public void IntegerEnumerationRedefineRetainsAnonymousOriginal()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineIntegerEnumeration", "cases.json");
        using var payload = JsonDocument.Parse(File.ReadAllText(path));
        var request = payload.RootElement.EnumerateArray().Single(row => row.GetProperty("original").GetBoolean());
        var rootUri = request.GetProperty("rootUri").GetString()!;
        var catalog = request.GetProperty("documents").EnumerateObject()
            .ToDictionary(item => item.Name, item => item.Value.GetString()!, StringComparer.Ordinal);
        var assembled = NativeDecimalSchema.AssembleCatalog(rootUri, catalog, default);
        Assert.True(assembled.Outcome == NativeOutcome.Valid, assembled.Diagnostic);
        var schema = assembled.Value!;
        var compiled = NativeDecimalSchema.Compile(schema.Text, new(256, 256), default, 1024,
            schema.SimpleTypeNamespaces, schema.ChameleonOrigins);
        Assert.True(compiled.Outcome == NativeOutcome.Valid, compiled.Diagnostic);
        var plan = compiled.Value!;
        var derived = Assert.Single(plan.NamedTypes.Where(type => type.Name == "B" && type.NamespaceUri == "foo"));
        var basis = derived.DerivationBase;
        Assert.NotNull(basis);
        Assert.Null(basis.Name);
        Assert.Equal("foo", basis.NamespaceUri);
        Assert.True(basis.IsInteger);
        Assert.Equal("int", basis.DerivationBase!.Name);
        Assert.DoesNotContain(basis, plan.NamedTypes);
        var accepted = plan.Assess("<a xmlns='foo'>+01</a>");
        Assert.True(accepted.Outcome == NativeOutcome.Valid, accepted.Diagnostic);
        Assert.Same(derived, Assert.Single(accepted.Value!.Elements).GoverningType);
        Assert.Equal(NativeOutcome.Invalid, plan.Assess("<a xmlns='foo'>2</a>").Outcome);
    }
}
