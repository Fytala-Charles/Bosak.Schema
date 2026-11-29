// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies typed simple-type assertion facets through owned sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 29-11-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Tests bounded integer and string assertion values and source authority.</summary>
public sealed class NativeAtomicAssertionTests
{
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string body, string bindings = "") =>
        $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' {bindings}>{body}</xs:schema>";

    private static string Type(string name, string basis, string facets) =>
        $"<xs:simpleType name='{name}'><xs:restriction base='{basis}'>{facets}</xs:restriction></xs:simpleType>";

    private static string Assertion(string test) => $"<xs:assertion test=\"{test}\"/>";

    /// <summary>Both facades evaluate exact signed integers across inherited and local facets.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LargeIntegerRemainsExact(bool data)
    {
        const string value = "-100000000000000000000000000000000000001";
        var source = Schema(Type("Base", "xs:integer", Assertion("$value mod 2 eq -1")) +
            Type("Derived", "Base", Assertion("$value eq " + value)) + "<xs:element name='r' type='Derived'/>");
        const string valid = "<r> " + value + " </r>";
        const string invalid = "<r>-100000000000000000000000000000000000002</r>";
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(source, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var owner = compiled.Value!;
            var rejected = owner.Assess(invalid, Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, rejected.Outcome);
            Assert.Null(rejected.Value);
            using var good = owner.Assess(valid, Context).Value!;
            Assert.Equal(value, good.ReadElement([]).IntegerValue.ToString());
            Assert.Equal(valid, good.ExportXml());
        }
        else
        {
            var compiled = NativeSchemaSession.Create(source, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var owner = compiled.Value!;
            var rejected = owner.Assess(invalid, Context);
            Assert.Equal(NativeSchemaOutcome.Invalid, rejected.Outcome);
            Assert.Null(rejected.Value);
            using var good = owner.Assess(valid, Context).Value!;
            Assert.Equal(value, good.ReadRootScalar().IntegerValue.ToString());
            Assert.Equal(valid, good.ExportXml());
            good.Dispose();
            Assert.Throws<ObjectDisposedException>(() => good.ReadRootScalar());
        }
    }

    /// <summary>String operations retain original whitespace, quoting and function bindings.</summary>
    [Fact]
    public void StringPredicatesRetainScope()
    {
        var source = Schema(Type("Base", "xs:string", Assertion("f:normalize-space($value) = '𐐀''x'")) +
            Type("Derived", "Base", Assertion("f:ends-with($value, '''x ')")) +
            "<xs:element name='r' type='Derived'/>", "xmlns:f='http://www.w3.org/2005/xpath-functions'");
        var compiled = NativeSchemaSession.Create(source, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
        using var owner = compiled.Value!;
        using var good = owner.Assess("<r> 𐐀'x </r>", Context).Value!;
        Assert.Equal(" 𐐀'x ", good.ReadRootScalar().StringValue);
        Assert.Equal(NativeSchemaOutcome.Invalid, owner.Assess("<r>𐐀'x</r>", Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(
            source.Replace("http://www.w3.org/2005/xpath-functions", "urn:wrong", StringComparison.Ordinal), Options).Outcome);
    }

    /// <summary>Native facts preserve type authority and invalid inputs publish no documents.</summary>
    [Fact]
    public void RetainsCanonicalTypeAndRejectsInvalidEnumeration()
    {
        var source = Schema(Type("Base", "xs:integer", Assertion("$value mod 2 = 0")) +
            Type("Derived", "Base", "<xs:minInclusive value='2'/>") + "<xs:element name='r' type='Derived'/>");
        var opened = NativeNodeDataCore.Create(source, Options);
        Assert.Equal(NativeOutcome.Valid, opened.Outcome);
        using var core = opened.Value!;
        var bad = core.Assess("<r>3</r>", DateTimeOffset.UnixEpoch, 0);
        Assert.Equal(NativeOutcome.Invalid, bad.Outcome);
        Assert.Null(bad.Value);
        Assert.Equal(NativeOutcome.Invalid, core.Assess("<r>0</r>", DateTimeOffset.UnixEpoch, 0).Outcome);
        using var good = core.Assess("<r>2</r>", DateTimeOffset.UnixEpoch, 0).Value!;
        var fact = Assert.Single(good.Assessment.ElementFacts);
        Assert.Equal("Derived", fact.NativeType.Name);
        Assert.Equal("Base", fact.NativeType.DerivationBase!.Name);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(good.Assessment.Origin, atom.TypeEvidence.OriginalAssessment);
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(
            source.Replace("<xs:minInclusive value='2'/>", "<xs:enumeration value='3'/>", StringComparison.Ordinal), Options).Outcome);
    }

    /// <summary>Unsupported grammar and expression budgets are distinct from invalid instances.</summary>
    [Fact]
    public void GrammarCapacityAndCancellationStayExplicit()
    {
        string With(string facet) => Schema(Type("T", "xs:integer", facet) + "<xs:element name='r' type='T'/>");
        Assert.Equal(NativeSchemaOutcome.Invalid, NativeSchemaSession.Create(With("<xs:assertion/>"), Options).Outcome);
        foreach (var test in new[] { ". eq 2", "$value mod 0 = 2", "$value + 1 = 2", "$value eq " + new string('1', 513) })
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(With(Assertion(test)), Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(
            With(string.Concat(Enumerable.Repeat(Assertion("$value eq 2"), 9))), Options).Outcome);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => NativeSchemaSession.Create(With(Assertion("$value eq 2")), Options, cancellation.Token));
    }
}
