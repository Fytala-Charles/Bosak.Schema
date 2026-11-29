// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Verifies inherited attributes and typed assertions on text restrictions.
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
using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks original declaration and value authority on attributed text restrictions.</summary>
public sealed class NativeAttributedTextRestrictionTests
{
    private const string Required = "<xs:attribute name='kind' type='xs:integer' use='required'/>";
    private const string Integer = "<xs:assertion test='$value castable as xs:integer'/>";
    private const string Double = "<xs:assertion test='$value castable as xs:double'/>";
    private static NativeSchemaSessionOptions Options => new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string use, string restriction, string elements, string bindings = "") =>
        "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' " + bindings + ">" +
        "<xs:complexType name='Base'><xs:simpleContent><xs:extension base='xs:string'>" + use +
        "</xs:extension></xs:simpleContent></xs:complexType>" +
        "<xs:complexType name='Derived'><xs:simpleContent><xs:restriction base='Base'>" + restriction +
        "</xs:restriction></xs:simpleContent></xs:complexType>" + elements + "</xs:schema>";

    /// <summary>Both facades preserve the typed string, validate the inherited integer attribute, and recover from failure.</summary>
    /// <param name="data">Selects the node-data facade.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InheritedAttributeAndTypedAssertionBothApply(bool data)
    {
        var source = Schema(Required, Integer, "<xs:element name='a' type='Derived'/>");
        const string valid = "<a kind='4'> +9223372036854775808 </a>";
        var invalid = new[] { "<a>42</a>", "<a kind='bad'>42</a>", "<a kind='4'>42.0</a>", "<a kind='4' extra='x'>42</a>" };
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(source, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var owner = compiled.Value!;
            foreach (var xml in invalid)
            {
                var rejected = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, rejected.Outcome);
                Assert.Null(rejected.Value);
            }
            using var good = owner.Assess(valid, Context).Value!;
            Assert.Equal(" +9223372036854775808 ", good.ReadElement([]).StringValue);
            Assert.Equal("4", good.ReadAttribute([], "", "kind").IntegerValue.ToString());
            Assert.True(XNode.DeepEquals(XElement.Parse(valid, LoadOptions.PreserveWhitespace),
                XElement.Parse(good.ExportXml(), LoadOptions.PreserveWhitespace)));
        }
        else
        {
            var compiled = NativeSchemaSession.Create(source, Options);
            Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
            using var owner = compiled.Value!;
            foreach (var xml in invalid)
            {
                var rejected = owner.Assess(xml, Context);
                Assert.Equal(NativeSchemaOutcome.Invalid, rejected.Outcome);
                Assert.Null(rejected.Value);
            }
            using var good = owner.Assess(valid, Context).Value!;
            Assert.Equal(" +9223372036854775808 ", good.ReadRootScalar().StringValue);
            Assert.Equal(1, good.AttributeCount);
            Assert.True(XNode.DeepEquals(XElement.Parse(valid, LoadOptions.PreserveWhitespace),
                XElement.Parse(good.ExportXml(), LoadOptions.PreserveWhitespace)));
            good.Dispose();
            Assert.Throws<ObjectDisposedException>(() => good.ExportXml());
        }
    }

    /// <summary>Base and restricted owners reference the same attribute declaration and distinct governing types.</summary>
    [Fact]
    public void KeepsOriginalAttributeDeclarationAndTypedFacts()
    {
        var source = Schema(Required, Double, "<xs:element name='base' type='Base'/><xs:element name='derived' type='Derived'/>");
        var compiled = NativeNodeDataCore.Create(source, Options);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        using var owner = compiled.Value!;
        using var basic = owner.Assess("<base kind='1'>not a number</base>", DateTimeOffset.UnixEpoch, 0).Value!;
        using var derived = owner.Assess("<derived kind='2'>93.7</derived>", DateTimeOffset.UnixEpoch, 0).Value!;
        Assert.Same(Assert.Single(basic.Assessment.AttributeFacts).Declaration, Assert.Single(derived.Assessment.AttributeFacts).Declaration);
        var baseFact = Assert.Single(basic.Assessment.ElementFacts);
        var fact = Assert.Single(derived.Assessment.ElementFacts);
        Assert.Equal("Derived", fact.NativeType.Name);
        Assert.Same(baseFact.NativeType, fact.NativeType.DerivationBase);
        Assert.NotSame(fact.Type, baseFact.Type);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(derived.Assessment.Origin, atom.TypeEvidence.OriginalAssessment);
    }

    /// <summary>A nested restricted owner retains qualified attribute uses and applies its own facet.</summary>
    [Fact]
    public void NestedRestrictionRetainsQualifiedUse()
    {
        var source = Schema(Required, Double, "<xs:element name='root'><xs:complexType><xs:sequence>" +
            "<xs:element name='n' type='Derived'/></xs:sequence></xs:complexType></xs:element>");
        var namespaced = source.Replace("name='kind'", "name='kind' form='qualified'", StringComparison.Ordinal)
            .Replace("<xs:schema ", "<xs:schema targetNamespace='urn:types' xmlns:t='urn:types' ", StringComparison.Ordinal)
            .Replace("base='Base'", "base='t:Base'", StringComparison.Ordinal)
            .Replace("type='Derived'", "type='t:Derived'", StringComparison.Ordinal);
        var compiled = NativeSchemaNodeDataSession.Create(namespaced, Options);
        Assert.Equal(NativeSchemaOutcome.Valid, compiled.Outcome);
        using var owner = compiled.Value!;
        const string valid = "<t:root xmlns:t='urn:types'><n t:kind='1'>93.7</n></t:root>";
        var assessed = owner.Assess(valid, Context);
        Assert.Equal(NativeSchemaOutcome.Valid, assessed.Outcome);
        using var document = assessed.Value!;
        Assert.Equal("93.7", document.ReadElement([0]).StringValue);
        Assert.Equal("1", document.ReadAttribute([0], "urn:types", "kind").IntegerValue.ToString());
        Assert.Equal(NativeSchemaOutcome.Invalid, owner.Assess(valid.Replace("93.7", "nan", StringComparison.Ordinal), Context).Outcome);
    }

    /// <summary>Unadmitted attribute constraints and typed assertion shapes are explicitly refused.</summary>
    [Fact]
    public void RefusesUnqualifiedAttributeChangesAndCapacity()
    {
        const string element = "<xs:element name='a' type='Derived'/>";
        foreach (var source in new[]
        {
            Schema(Required, Integer + "<xs:attribute name='kind' use='prohibited'/>", element),
            Schema("<xs:attribute name='kind' type='xs:integer' fixed='2'/>", Integer, element),
            Schema(Required, Integer, element).Replace("base='xs:string'", "base='xs:decimal'", StringComparison.Ordinal)
        })
            Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(source, Options).Outcome);

        using var owner = NativeSchemaSession.Create(Schema(Required, Integer, element), Options).Value!;
        var outside = owner.Assess("<a kind='1'>" + new string('1', 257) + "</a>", Context);
        Assert.Equal(NativeSchemaOutcome.Unsupported, outside.Outcome);
        Assert.Null(outside.Value);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => owner.Assess("<a kind='1'>1</a>", Context, cancellation.Token));
    }
}
