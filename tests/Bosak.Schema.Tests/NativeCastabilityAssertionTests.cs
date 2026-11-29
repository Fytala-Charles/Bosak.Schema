// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies bounded string castability and native capacity outcomes.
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

/// <summary>Checks typed string castability without replacing the original typed value.</summary>
public sealed class NativeCastabilityAssertionTests
{
    private const string Xsd = "http://www.w3.org/2001/XMLSchema";
    private static NativeSchemaSessionOptions Options(int digits = 256) => new(digits, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Type(string test) =>
        $"<xs:simpleType name='T'><xs:restriction base='xs:string'><xs:assertion test=\"{test}\"/></xs:restriction></xs:simpleType>";

    private static string Schema(string body, string bindings = "") =>
        $"<xs:schema xmlns:xs='{Xsd}' {bindings}>{body}</xs:schema>";

    /// <summary>Valid casts keep the original string and malformed lexicals fail the predicate.</summary>
    /// <param name="target">Bounded cast target.</param><param name="text">Original element text.</param><param name="valid">Expected predicate result.</param>
    [Theory]
    [InlineData("integer", "  +42  ", true)]
    [InlineData("integer", "9223372036854775808", true)]
    [InlineData("integer", "-100000000000000000000000000000000000001", true)]
    [InlineData("integer", "42.0", false)]
    [InlineData("integer", "1e2", false)]
    [InlineData("double", "93.7", true)]
    [InlineData("double", "INF", true)]
    [InlineData("double", "+INF", true)]
    [InlineData("double", "-INF", true)]
    [InlineData("double", "NaN", true)]
    [InlineData("double", "nan", false)]
    [InlineData("double", "1e999", true)]
    [InlineData("double", "", false)]
    public void CastabilityKeepsTheString(string target, string text, bool valid)
    {
        var source = Schema(Type("$value castable as t:" + target) + "<xs:element name='r' type='T'/>", $"xmlns:t='{Xsd}'");
        var scalar = NativeSchemaSession.Create(source, Options());
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        using var scalarOwner = scalar.Value!;
        var node = NativeSchemaNodeDataSession.Create(source, Options());
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        using var nodeOwner = node.Value!;
        var xml = $"<r>{text}</r>";
        var scalarResult = scalarOwner.Assess(xml, Context);
        var nodeResult = nodeOwner.Assess(xml, Context);
        var expected = valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
        Assert.Equal(expected, scalarResult.Outcome);
        Assert.Equal(expected, nodeResult.Outcome);
        using var scalarDoc = scalarResult.Value;
        using var nodeDoc = nodeResult.Value;
        if (valid)
        {
            Assert.Equal(text, scalarDoc!.ReadRootScalar().StringValue);
            Assert.Equal(text, nodeDoc!.ReadElement([]).StringValue);
            Assert.Equal(xml, scalarDoc.ExportXml());
        }
        else
        {
            Assert.Null(scalarDoc);
            Assert.Null(nodeDoc);
        }
    }

    /// <summary>Implementation capacities propagate through the facet without publishing a document.</summary>
    [Fact]
    public void CapacityIsDistinctFromFalse()
    {
        var source = Schema(Type("$value castable as xs:integer") + "<xs:element name='r' type='T'/>");
        using var owner = NativeSchemaSession.Create(source, Options(3)).Value!;
        var outside = owner.Assess("<r>1234</r>", Context);
        Assert.Equal(NativeSchemaOutcome.Unsupported, outside.Outcome);
        Assert.Null(outside.Value);
        Assert.Equal(NativeSchemaOutcome.Invalid, owner.Assess("<r>12.3</r>", Context).Outcome);
        using var valid = owner.Assess("<r>123</r>", Context).Value!;
        Assert.Equal("123", valid.ReadRootScalar().StringValue);

        source = Schema(Type("$value castable as xs:double") + "<xs:element name='r' type='T'/>");
        using var floating = NativeSchemaNodeDataSession.Create(source, Options()).Value!;
        var capacity = floating.Assess("<r>" + new string('0', 257) + "</r>", Context);
        Assert.Equal(NativeSchemaOutcome.Unsupported, capacity.Outcome);
        Assert.Null(capacity.Value);
    }

    /// <summary>Targets resolve against their original schema source and restricted grammar.</summary>
    [Fact]
    public void OriginalBindingsAndTargetGrammarAreEnforced()
    {
        const string root = "https://castability.test/root.xsd";
        const string child = "https://castability.test/child.xsd";
        var catalog = new Dictionary<string, string>
        {
            [root] = Schema("<xs:include schemaLocation='child.xsd'/><xs:element name='r' type='T'/>", $"xmlns:p='{Xsd}'"),
            [child] = Schema(Type("$value castable as p:integer"))
        };
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(root, catalog, Options()).Outcome);
        catalog[child] = Schema(Type("$value castable as p:integer"), $"xmlns:p='{Xsd}'");
        var compiled = NativeSchemaSession.Create(root, catalog, Options());
        Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
        using var owner = compiled.Value!;
        using var valid = owner.Assess("<r>42</r>", Context).Value!;
        Assert.Equal("42", valid.ReadRootScalar().StringValue);

        foreach (var test in new[] { "$value castable as xs:decimal", "$value castable as xs:integer?", ". castable as xs:integer" })
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(
                Schema(Type(test) + "<xs:element name='r' type='T'/>"), Options()).Outcome);
    }
}
