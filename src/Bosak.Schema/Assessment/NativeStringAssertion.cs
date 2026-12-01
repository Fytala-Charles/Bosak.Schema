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
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

namespace Bosak.Schema;

internal sealed class NativeStringAssertion(string literal, bool normalize, bool suffix, bool negate)
{
    internal static NativeStringAssertion Compile(string expression)
    {
        var tokens = NativeAssertionLexer.Tokenize(expression);
        int position = 0;
        bool Take(string token)
        {
            if (position == tokens.Count || tokens[position].Kind == "string" || tokens[position].Text != token)
                return false;
            position++;
            return true;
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
        foreach (var _ in value.EnumerateRunes()) budget.Tick();
        if (normalize) value = NativeCalendarParser.Collapse(value);
        return suffix ? value.EndsWith(literal, StringComparison.Ordinal) :
            string.Equals(value, literal, StringComparison.Ordinal) != negate;
    }

    private static void Need(bool condition) => NativeDecimalSchema.Require(condition,
        "String assertion grammar is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
}
