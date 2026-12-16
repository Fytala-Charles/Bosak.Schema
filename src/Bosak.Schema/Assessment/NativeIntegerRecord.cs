// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Compiles bounded integer record alternatives and conditional equality assertions.
// SPECIAL NOTES        : Part of the bounded native XSD 1.1 assessment engine.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record ConditionalEquality(XName Attribute, string Value, ImmutableArray<(int Left, int Right)> Pairs);
    private ImmutableArray<ConditionalEquality> conditionalEqualities = [];

    private static readonly Lazy<Regex> ConditionalFields = new(static () => new Regex(
        """\Aif\s*\((?<condition>[^()]+)\)\s*then\s*\((?<fields>[^()]+)\)\s*else\s+true\(\)\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private static bool PositiveField(XElement field) =>
        field.Name == Xs + "element" && field.Attribute("type") is not null &&
        ResolveTypeName(field) == Xs + "positiveInteger" && Elements(field).Count == 0 &&
        field.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type");

    private static bool IntegerRecordBase(XElement type) =>
        Elements(type) is [var sequence, var attribute] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is { Count: 3 } fields && fields.All(PositiveField) &&
        attribute.Name == Xs + "attribute" && attribute.Attribute("type") is not null &&
        ResolveTypeName(attribute) == Xs + "string" && Collapse((string?)attribute.Attribute("use") ?? "") == "required";

    private static string RecordLiteral(string test, XName selector)
    {
        var match = InheritedAttributeEquality.Match(test);
        Require(match.Success && match.Groups["name"].Value == selector.LocalName,
            "Expected equality on the required record attribute.", NativeDecimalUnsupportedReason.AssertionGrammar);
        return match.Groups["value"].Value;
    }

    private static ConditionalEquality BindConditionalFields(XElement assertion, XName selector,
        ImmutableArray<NativeDeclaration> fields, string assertionNamespace)
    {
        Attributes(assertion, "test");
        var test = (string?)assertion.Attribute("test") ?? "";
        Require(assertion.Name == Xs + "assert" && Elements(assertion).Count == 0 && test.Length <= 512 &&
            AssertionNamespace(assertion, "", assertionNamespace).Length == 0,
            "Expected an unqualified conditional assertion.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var match = ConditionalFields.Value.Match(test.Trim());
        Require(match.Success, "Expected a conditional with a true fallback.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var literal = RecordLiteral(match.Groups["condition"].Value, selector);
        var comparisons = Collapse(match.Groups["fields"].Value).Split(" and ", StringSplitOptions.None);
        Require(comparisons.Length is >= 1 and <= 3,
            "Expected one to three field comparisons.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var offsets = fields.Select((field, index) => (field.Name, index)).ToDictionary(pair => pair.Name, pair => pair.index);
        var pairs = ImmutableArray.CreateBuilder<(int, int)>(comparisons.Length);
        foreach (var comparison in comparisons)
        {
            var names = comparison.Split('=', StringSplitOptions.TrimEntries);
            Require(names.Length == 2 && offsets.ContainsKey(names[0]) && offsets.ContainsKey(names[1]),
                "Equality must compare declared singleton children.", NativeDecimalUnsupportedReason.AssertionGrammar);
            pairs.Add((offsets[names[0]], offsets[names[1]]));
        }
        return new ConditionalEquality(selector, literal, pairs.MoveToImmutable());
    }

    private void CheckConditionalFields(XElement element, int first, ImmutableArray<NativeElementState>.Builder states)
    {
        foreach (var rule in conditionalEqualities)
        {
            if ((string?)element.Attribute(rule.Attribute) != rule.Value) continue;
            foreach (var (left, right) in rule.Pairs)
                Check(states[first + left].IntegerValue is { } value && value == states[first + right].IntegerValue,
                    "Conditional integer equality failed.");
        }
    }
}
