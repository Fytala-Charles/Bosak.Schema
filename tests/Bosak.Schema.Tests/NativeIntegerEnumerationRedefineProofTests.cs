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
//                      | Charles Korthout | 0.2   | 08-12-2026     | Verify anonymous base identity at both chained restriction levels.                      |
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

    /// <summary>Checks that both global roots share the final named type and retain both anonymous bases.</summary>
    [Fact]
    public void ChainedIntegerRedefineRetainsBothAnonymousBases()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "RedefineIntegerChain", "cases.json");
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
        var middle = derived.DerivationBase;
        Assert.NotNull(middle);
        var basis = middle.DerivationBase;
        Assert.NotNull(basis);
        Assert.NotSame(middle, basis);
        foreach (var anonymous in new[] { middle, basis })
        {
            Assert.Null(anonymous.Name);
            Assert.Equal("foo", anonymous.NamespaceUri);
            Assert.True(anonymous.IsInteger);
            Assert.DoesNotContain(anonymous, plan.NamedTypes);
        }
        Assert.Equal("int", basis.DerivationBase!.Name);
        foreach (var rootName in new[] { "b1", "b2" })
        {
            var accepted = plan.Assess($"<{rootName} xmlns='foo'>3</{rootName}>");
            Assert.True(accepted.Outcome == NativeOutcome.Valid, accepted.Diagnostic);
            Assert.Same(derived, Assert.Single(accepted.Value!.Elements).GoverningType);
        }
    }
}
