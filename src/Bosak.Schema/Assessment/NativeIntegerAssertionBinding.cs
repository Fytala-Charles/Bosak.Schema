// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 November 2026
// PURPOSE              : Binds bounded integer assertions to native simple-content assessment.
// SPECIAL NOTES        : Internal bounded integer assertion engine; no public authority issuance or full XSD claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 21-11-2026     | Adopt bounded contextual integer assertion semantics |
//                      | Charles Korthout | 0.3  | 01-12-2026     | Bind integer assertion facets without a dynamic context item                             |
//                      | Charles Korthout | 0.4  | 01-12-2026     | Share assertion facet source and expression validation                                   |
//                      | Charles Korthout | 0.5  | 01-12-2026     | Bind assertions over admitted integer lists in simple content                            |
//                      | Charles Korthout | 0.6   | 04-12-2026     | Bind string castability in the facet scope                                                |
//                      | Charles Korthout | 0.7   | 04-12-2026     | Bind string castability in a complex restriction                                         |
//                      | Charles Korthout | 0.8   | 15-12-2026     | Share effective assertion namespaces between original and compiled string facets.        |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================


using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private ImmutableArray<NativeIntegerAssertion> integerAssertions = [];
    private ImmutableArray<NativeIntegerListAssertion> integerListAssertions = [];
    internal ImmutableArray<NativeIntegerAssertion> IntegerAssertions => integerAssertions;
    private static ImmutableArray<NativeIntegerAssertion> CompileIntegerAssertions(
        IEnumerable<XElement> elements, string targetNamespace, string defaultNamespace,
        NativeNumericLimits limits, CancellationToken token)
    {
        var result = ImmutableArray.CreateBuilder<NativeIntegerAssertion>();
        foreach (var element in elements)
        {
            token.ThrowIfCancellationRequested();
            Require(element.Name == Xs + "assert", "Expected bounded integer assertion.", NativeDecimalUnsupportedReason.AssertionGrammar);
            result.Add(CompileIntegerAssertion(element, targetNamespace, defaultNamespace, limits));
            Require(result.Count <= 8, "Effective integer assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        }
        return result.ToImmutable();
    }
    internal static NativeIntegerAssertion CompileIntegerAssertionFacet(XElement element, NativeNumericLimits limits)
    {
        RequireSimpleTypeAssertionFacet(element);
        var schema = element.Ancestors(Xs + "schema").FirstOrDefault();
        var target = Collapse((string?)schema?.Attribute("targetNamespace") ?? "");
        var defaultNamespace = schema is null ? "" : AssertionNamespace(schema, target, "");
        return CompileIntegerAssertion(element, target, defaultNamespace, limits, valueOnly: true);
    }

    private static NativeIntegerAssertion CompileIntegerAssertion(XElement element, string targetNamespace,
        string defaultNamespace, NativeNumericLimits limits, bool valueOnly = false)
    {
        var expression = ReadAssertionExpression(element);
        var namespaces = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
        namespaces["xml"] = XNamespace.Xml.NamespaceName;
        foreach (var scope in element.AncestorsAndSelf().Reverse())
            foreach (var attribute in scope.Attributes().Where(a => a.IsNamespaceDeclaration))
                namespaces[attribute.Name.LocalName == "xmlns" ? "" : attribute.Name.LocalName] = attribute.Value;
        return NativeIntegerAssertion.Compile(expression, limits, namespaces.ToImmutable(),
            AssertionNamespace(element, targetNamespace, defaultNamespace), element.BaseUri, valueOnly);
    }

    private static void RequireSimpleTypeAssertionFacet(XElement element) =>
        Require(element.Parent?.Parent?.Name == Xs + "simpleType",
            "Assertion facets require a simple-type restriction.", NativeDecimalUnsupportedReason.AssertionGrammar);

    private static string ReadAssertionExpression(XElement element)
    {
        Attributes(element, "test", "xpathDefaultNamespace");
        Require(Elements(element).Count == 0, "Assertion children are excluded.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var expression = (string?)element.Attribute("test");
        Require(expression is not null, "Assertion expression required.", NativeDecimalUnsupportedReason.AssertionGrammar);
        return expression!;
    }

    internal static NativeStringAssertion CompileStringAssertionFacet(XElement element, NativeNumericLimits limits, int capacity, bool complexCastability)
    {
        if (complexCastability)
            Require(element.Parent?.Name == Xs + "restriction" && element.Parent.Parent?.Name == Xs + "simpleContent",
                "Complex assertion facet must belong to a simple-content restriction.", NativeDecimalUnsupportedReason.AssertionGrammar);
        else
            RequireSimpleTypeAssertionFacet(element);
        var expression = ReadAssertionExpression(element);
        return NativeStringAssertion.Compile(element, expression, limits, capacity, complexCastability,
            StringAssertionNamespace(element));
    }

    internal static string StringAssertionNamespace(XElement element)
    {
        var schema = element.Ancestors(Xs + "schema").FirstOrDefault();
        var target = Collapse((string?)schema?.Attribute("targetNamespace") ?? "");
        var defaultNamespace = schema is null ? "" : AssertionNamespace(schema, target, "");
        return AssertionNamespace(element, target, defaultNamespace);
    }

    private static ImmutableArray<NativeIntegerListAssertion> CompileIntegerListAssertions(
        IReadOnlyCollection<XElement> elements, string targetNamespace, string defaultNamespace,
        NativeNumericLimits limits, CancellationToken token)
    {
        Require(elements.Count <= 8, "Integer list assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var assertions = ImmutableArray.CreateBuilder<NativeIntegerListAssertion>(elements.Count);
        foreach (var element in elements)
        {
            token.ThrowIfCancellationRequested();
            var expression = ReadAssertionExpression(element);
            _ = AssertionNamespace(element, targetNamespace, defaultNamespace);
            assertions.Add(NativeIntegerListAssertion.Compile(expression, limits));
        }
        return assertions.ToImmutable();
    }

    private void AssessSimpleContentAssertions(XElement element, NativeElementState state, CancellationToken token)
    {
        if (!integerAssertions.IsEmpty)
        {
            var context = new NativeIntegerAssertion.Context(element.Value, state.IntegerValue!.Value);
            foreach (var assertion in integerAssertions)
            {
                token.ThrowIfCancellationRequested();
                Check(assertion.Evaluate(context), "Integer assertion evaluated false or raised a dynamic/type error.");
            }
        }

        foreach (var assertion in integerListAssertions)
        {
            token.ThrowIfCancellationRequested();
            Check(state.IsListValue && assertion.Evaluate(state.Items, token),
                "Integer list assertion evaluated false or raised a dynamic/type error.");
        }
    }
}
