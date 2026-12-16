// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Compiles bounded assertion facets over typed dates and evaluates XPath comparisons.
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
//                      | Charles Korthout | 0.2   | 15-12-2026     | Preserve typed dates when the comparison explicitly constructs a date.                   |
//                      | Charles Korthout | 0.3   | 15-12-2026     | Compare typed dates strictly against the assessment date.                               |
//                      | Charles Korthout | 0.4   | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Bosak.XPath.Core.Xdm;

namespace Bosak.Schema;

internal sealed class NativeDateAssertion(string operation, XPathDateTime literal = default, bool useCurrentDate = false)
{
    private const string Prefix = @"[A-Za-z_][A-Za-z0-9._-]*";
    private const string Space = @"[ \r\n\t]*";
    private const string Gap = @"[ \r\n\t]+";
    private const RegexOptions Options = RegexOptions.NonBacktracking | RegexOptions.CultureInvariant;
    private static readonly Lazy<Regex> Castability = new(static () => new Regex(
        @"\A(?<operand>\$value|\.)" + Gap + "castable" + Gap + "as" + Gap + "(?<prefix>" + Prefix + @"):date\z", Options));
    private static readonly Lazy<Regex> CurrentComparison = new(static () => new Regex(
        @"\A\$value" + Gap + "(?<op>lt|gt)" + Gap + "current-date" + Space + @"\(" + Space + @"\)\z", Options));
    private static readonly Lazy<Regex> Comparison = new(static () => new Regex(
        @"\A(?<left>\$value|(?<constructor>" + Prefix + "):date" + Space + @"\(" + Space +
        @"(?:\$value|(?<invalid>concat" + Space + @"\(" + Space + "string" + Space + @"\(" + Space + @"\$value" + Space +
        @"\)" + Space + "," + Space + """(?:'[!?#]+'|"[!?#]+")""" + Space + @"\)))" + Space + @"\))" +
        Gap + "(?<op>lt|le|gt|ge|eq|ne)" + Gap + "(?<prefix>" + Prefix + "):date" + Space +
        @"\(" + Space + """(?:'(?<date>[^']*)'|"(?<date>[^"]*)")""" + Space + @"\)\z", Options));

    private static Match Parse(string expression)
    {
        // Both productions require a prefixed date type or constructor.
        if (!expression.Contains(":date", StringComparison.Ordinal)) return Match.Empty;
        var test = expression.Trim(' ', '\t', '\r', '\n');
        var cast = Castability.Value.Match(test);
        return cast.Success ? cast : Comparison.Value.Match(test);
    }

    internal static void ValidateOriginalBindings(XElement facet)
    {
        if ((string?)facet.Attribute("test") is not { Length: <= 512 } test) return;
        var match = Parse(test);
        if (match.Success) CheckBindings(facet, match);
    }

    private static void CheckBindings(XElement facet, Match match)
    {
        foreach (var group in new[] { "prefix", "constructor" })
            if (match.Groups[group].Success)
                NativeDecimalSchema.Require(facet.GetNamespaceOfPrefix(match.Groups[group].Value)?.NamespaceName ==
                    "http://www.w3.org/2001/XMLSchema", "Expected an XML Schema date constructor.",
                    NativeDecimalUnsupportedReason.AssertionGrammar);
    }

    internal static NativeDateAssertion Compile(XElement facet, int maxCharacters)
    {
        var test = (string?)facet.Attribute("test") ??
            throw new NativeProfileException(NativeOutcome.Invalid, "Date assertion test required.");
        NativeDecimalSchema.Require(test.Length <= 512, "Date assertion expression capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var current = CurrentComparison.Value.Match(test.Trim(' ', '\t', '\r', '\n'));
        if (current.Success) return new(current.Groups["op"].Value, useCurrentDate: true);
        var match = Parse(test);
        NativeDecimalSchema.Require(match.Success, "Unsupported date assertion expression.",
            NativeDecimalUnsupportedReason.AssertionGrammar);
        CheckBindings(facet, match);
        // No context item is available. Appending a non-date character also guarantees a dynamic error.
        if (match.Groups["operand"].Success)
            return new(match.Groups["operand"].Value == "$value" ? "true" : "false");
        var text = match.Groups["date"].Value;
        NativeDecimalSchema.Require(text.Length <= maxCharacters, "Date assertion literal capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        try
        {
            var date = NativeDateParser.Parse(text);
            return match.Groups["invalid"].Success ? new("false") : new(match.Groups["op"].Value, date);
        }
        catch (NativeProfileException error) when (error.Outcome == NativeOutcome.Invalid)
        {
            return new("false");
        }
    }

    internal static XPathDateTime CurrentDate(NativePatternBudget budget)
    {
        NativeDecimalSchema.Require(budget.CurrentDateTime.HasValue, "Current date requires an assessment episode.",
            NativeDecimalUnsupportedReason.ValueType);
        var now = budget.CurrentDateTime.GetValueOrDefault();
        return new XPathDateTime(now.Year, now.Month, now.Day, 0, 0, 0, 0, (int)now.Offset.TotalMinutes, true);
    }

    internal bool Accepts(XPathDateTime value, NativePatternBudget budget)
    {
        budget.Tick();
        if (operation is "true" or "false") return operation == "true";
        var left = NativeDateFacets.Key(value);
        var right = NativeDateFacets.Key(useCurrentDate ? CurrentDate(budget) : literal);
        NativeDecimalSchema.Require(left.Zoned == right.Zoned || budget.ImplicitTimezoneMinutes.HasValue,
            "Mixed timezone comparison needs an assessment episode.", NativeDecimalUnsupportedReason.ValueType);
        var offset = budget.ImplicitTimezoneMinutes.GetValueOrDefault();
        var comparison = (left.Minutes - (left.Zoned ? 0 : offset)).CompareTo(right.Minutes - (right.Zoned ? 0 : offset));
        return operation switch
        {
            "lt" => comparison < 0,
            "le" => comparison <= 0,
            "gt" => comparison > 0,
            "ge" => comparison >= 0,
            "eq" => comparison == 0,
            "ne" => comparison != 0,
            _ => throw new InvalidOperationException()
        };
    }
}
