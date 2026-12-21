// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 01 December 2026
// PURPOSE              : Compiles bounded predicates over the string-family typed value.
// SPECIAL NOTES        : Part of bounded native datatype validation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 01-12-2026     | Creation                                                                                |
//                      | Charles Korthout | 0.2   | 04-12-2026     | Evaluate bounded string castability predicates                                            |
//                      | Charles Korthout | 0.3   | 04-12-2026     | Restrict complex assertion facets to castability                                         |
//                      | Charles Korthout | 0.4   | 15-12-2026     | Check absent-context paths and prefix exclusions with codepoint length.                  |
//                      | Charles Korthout | 0.5   | 15-12-2026     | Evaluate strict codepoint length bounds and suffix exclusions with an upper bound.       |
//                      | Charles Korthout | 0.6   | 15-12-2026     | Resolve unprefixed cast targets in the effective XPath default namespace.                |
//                      | Charles Korthout | 0.7   | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      | Charles Korthout | 0.8   | 21-12-2026     | Compile literal containment for paired simple-content assertions.                        |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed class NativeStringAssertion(string literal, bool normalize, bool suffix, bool negate)
{
    private static readonly Lazy<Regex> AbsoluteComparison = new(static () => new Regex(
        """\A[ \t\r\n]*/[ \t\r\n]*[A-Za-z_][A-Za-z0-9._-]*[ \t\r\n]*=[ \t\r\n]*(?:'[^']*'|"[^"]*")[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));
    private bool ContainsLiteral { get; init; }

    internal static NativeStringAssertion CompileContains(string expression)
    {
        var tokens = NativeAssertionLexer.Tokenize(expression);
        Need(tokens is [{ Kind: "word", Text: "contains" }, { Kind: "symbol", Text: "(" },
            { Kind: "word", Text: "$value" }, { Kind: "symbol", Text: "," },
            { Kind: "string" }, { Kind: "symbol", Text: ")" }]);
        return new(tokens[4].Text, false, false, false) { ContainsLiteral = true };
    }

    private bool MissingContext { get; init; }
    private int? ExclusiveMinimum { get; init; }
    private int? MaxLength { get; init; }
    private static readonly Regex Castability = new(
        """\A[ \t\r\n]*\$value[ \t\r\n]+castable[ \t\r\n]+as[ \t\r\n]+(?:(?<prefix>[A-Za-z_][A-Za-z0-9._-]*):)?(?<target>integer|double)[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private enum CastTarget { None, Integer, Double }
    private readonly CastTarget castTarget;
    private readonly NativeNumericLimits numericLimits;
    private readonly int maxCharacters;

    private NativeStringAssertion(CastTarget target, NativeNumericLimits limits, int capacity)
        : this("", false, false, false)
    {
        castTarget = target;
        numericLimits = limits;
        maxCharacters = capacity;
    }

    internal static NativeStringAssertion Compile(XElement facet, string expression, NativeNumericLimits limits, int capacity,
        bool castabilityOnly, string defaultNamespace)
    {
        NativeDecimalSchema.Require(expression.Length <= 512, "Assertion expression capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var cast = Castability.Match(expression);
        if (cast.Success)
        {
            ValidateCastTarget(facet, cast, defaultNamespace);
            return new NativeStringAssertion(cast.Groups["target"].Value == "integer" ? CastTarget.Integer : CastTarget.Double,
                limits, capacity);
        }

        Need(!castabilityOnly);
        // A simple assertion has no context item, even if the instance has a matching root.
        if (expression.Contains('/') && AbsoluteComparison.Value.IsMatch(expression))
            return new("", false, false, false) { MissingContext = true };
        var tokens = NativeAssertionLexer.Tokenize(expression);
        int position = 0;
        bool Take(string token)
        {
            if (position == tokens.Count || tokens[position].Kind == "string" || tokens[position].Text != token)
                return false;
            position++;
            return true;
        }

        int ReadLengthBound(string comparison)
        {
            Need(Take("(") && Take("$value") && Take(")") && Take(comparison));
            Need(position < tokens.Count && tokens[position].Kind == "integer");
            Need(int.TryParse(tokens[position++].Text, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var length));
            return length;
        }

        if (Take("string-length"))
        {
            var minimum = ReadLengthBound("gt");
            Need(position == tokens.Count);
            return new("", false, false, false) { ExclusiveMinimum = minimum };
        }
        if (Take("not"))
        {
            Need(Take("("));
            var excludeSuffix = Take("ends-with");
            Need((excludeSuffix || Take("starts-with")) && Take("(") && Take("$value") && Take(","));
            Need(position < tokens.Count && tokens[position].Kind == "string");
            var excluded = tokens[position++].Text;
            Need(Take(")") && Take(")") && Take("and") && Take("(") && Take("string-length"));
            var maximum = ReadLengthBound("le");
            Need(Take(")") && position == tokens.Count);
            return new(excluded, false, excludeSuffix, false) { MaxLength = maximum };
        }

        bool suffix = Take("ends-with");
        if (suffix) Need(Take("("));
        bool normalize = !suffix && Take("normalize-space");
        if (normalize) Need(Take("("));
        Need(Take("$value"));
        if (normalize) Need(Take(")"));

        bool negate = false;
        if (suffix) Need(Take(","));
        else if (!Take("eq") && !Take("="))
        {
            Need(Take("ne") || Take("!="));
            negate = true;
        }

        Need(position < tokens.Count && tokens[position].Kind == "string");
        var literal = tokens[position++].Text;
        if (suffix) Need(Take(")"));
        Need(position == tokens.Count);
        return new(literal, normalize, suffix, negate);
    }

    internal bool Evaluate(string value, NativePatternBudget budget)
    {
        if (MissingContext) return false;
        var length = 0;
        foreach (var _ in value.EnumerateRunes())
        {
            budget.Tick();
            length++;
        }
        if (ContainsLiteral) return value.Contains(literal, StringComparison.Ordinal);
        if (ExclusiveMinimum is { } minimum) return length > minimum;
        if (MaxLength is { } maximum)
            return length <= maximum && !(suffix ? value.EndsWith(literal, StringComparison.Ordinal)
                : value.StartsWith(literal, StringComparison.Ordinal));
        if (castTarget != CastTarget.None) return EvaluateCast(value);
        if (normalize) value = NativeCalendarParser.Collapse(value);
        return suffix ? value.EndsWith(literal, StringComparison.Ordinal) :
            string.Equals(value, literal, StringComparison.Ordinal) != negate;
    }

    private bool EvaluateCast(string value)
    {
        try
        {
            if (castTarget == CastTarget.Integer)
                _ = NativeIntegerFacets.ParseValue(value, numericLimits, NativeOutcome.Invalid);
            else
                _ = NativeFloatingValue.Parse(value, NativeFloatingKind.Double, maxCharacters);
            return true;
        }
        catch (NativeProfileException error) when (error.Outcome == NativeOutcome.Invalid)
        {
            return false;
        }
    }

    internal static void ValidateOriginalCastTarget(XElement facet)
    {
        if ((string?)facet.Attribute("test") is not { Length: <= 512 } expression) return;
        var cast = Castability.Match(expression);
        if (cast.Success) ValidateCastTarget(facet, cast, NativeDecimalSchema.StringAssertionNamespace(facet));
    }

    private static void ValidateCastTarget(XElement facet, Match cast, string defaultNamespace)
    {
        var prefix = cast.Groups["prefix"];
        var ns = prefix.Success ? facet.GetNamespaceOfPrefix(prefix.Value)?.NamespaceName : defaultNamespace;
        Need(ns == "http://www.w3.org/2001/XMLSchema");
    }

    private static void Need(bool condition) => NativeDecimalSchema.Require(condition,
        "String assertion grammar is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
}
