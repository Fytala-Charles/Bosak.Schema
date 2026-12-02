// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 01 December 2026
// PURPOSE              : Evaluates bounded predicates over typed integer list items.
// SPECIAL NOTES        : Part of bounded native simple-content validation.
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

using System.Collections.Immutable;
using System.Numerics;

namespace Bosak.Schema;

internal sealed class NativeIntegerListAssertion(string comparison, BigInteger expected, BigInteger? divisor)
{
    internal static NativeIntegerListAssertion Compile(string expression, NativeNumericLimits limits)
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

        string Comparison()
        {
            Need(position < tokens.Count && tokens[position].Kind != "string");
            var operation = tokens[position++].Text;
            Need(operation is "eq" or "ne" or "lt" or "le" or "gt" or "ge" or "=" or "!=");
            return operation;
        }

        BigInteger Integer()
        {
            bool negative = Take("-");
            if (!negative) Take("+");
            Need(position < tokens.Count && tokens[position].Kind == "integer");
            var text = tokens[position++].Text;
            var value = NativeIntegerFacets.ParseValue(text, limits, NativeOutcome.Invalid);
            return negative ? -value : value;
        }

        if (Take("count"))
        {
            Need(Take("(") && Take("$value") && Take(")"));
            var operation = Comparison();
            var expected = Integer();
            Need(position == tokens.Count);
            return new(operation, expected, null);
        }

        Need(Take("every") && position < tokens.Count && tokens[position].Kind == "word");
        var variable = tokens[position++].Text;
        Need(variable.StartsWith('$') && NativeInterchangeParser.IsXmlName(variable[1..]) && variable != "$value");
        Need(Take("in"));
        if (Take("data")) Need(Take("(") && Take("$value") && Take(")"));
        else Need(Take("$value"));
        Need(Take("satisfies"));
        bool grouped = Take("(");
        Need(Take(variable) && Take("mod"));
        var divisor = Integer();
        var comparison = Comparison();
        var remainder = Integer();
        Need((!grouped || Take(")")) && position == tokens.Count);
        return new(comparison, remainder, divisor);
    }

    internal bool Evaluate(ImmutableArray<NativeElementState> items, CancellationToken token)
    {
        if (divisor is null) return Matches(new BigInteger(items.Length));
        foreach (var item in items)
        {
            token.ThrowIfCancellationRequested();
            if (divisor.Value.IsZero || item.IntegerValue is not { } value || !Matches(value % divisor.Value))
                return false;
        }
        return true;
    }

    private bool Matches(BigInteger value) => comparison switch
    {
        "eq" or "=" => value == expected,
        "ne" or "!=" => value != expected,
        "lt" => value < expected,
        "le" => value <= expected,
        "gt" => value > expected,
        "ge" => value >= expected,
        _ => false
    };

    private static void Need(bool condition) => NativeDecimalSchema.Require(condition,
        "Integer list assertion grammar is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
}
