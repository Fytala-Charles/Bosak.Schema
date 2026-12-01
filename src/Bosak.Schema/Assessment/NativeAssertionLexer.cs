// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 01 December 2026
// PURPOSE              : Tokenizes the bounded assertion expression grammar.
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

internal static class NativeAssertionLexer
{
    internal sealed record Token(string Kind, string Text);

    internal static List<Token> Tokenize(string expression)
    {
        Need(expression.Length <= 512, true);
        var tokens = new List<Token>();
        for (var index = 0; index < expression.Length;)
        {
            var c = expression[index];
            if (c is ' ' or '\t' or '\r' or '\n') { index++; continue; }
            var start = index++;
            if (c is '\'' or '"')
            {
                var text = new System.Text.StringBuilder(); var closed = false;
                while (index < expression.Length)
                {
                    var next = expression[index++];
                    if (next != c) { text.Append(next); continue; }
                    if (index < expression.Length && expression[index] == c) { text.Append(c); index++; continue; }
                    closed = true; break;
                }
                Need(closed); tokens.Add(new("string", text.ToString()));
            }
            else if (c is >= '0' and <= '9')
            {
                while (index < expression.Length && expression[index] is >= '0' and <= '9') index++;
                tokens.Add(new("integer", expression[start..index]));
            }
            else if (char.IsAsciiLetter(c) || c is '$' or '_')
            {
                while (index < expression.Length && (char.IsAsciiLetterOrDigit(expression[index]) || expression[index] is '_' or ':' or '-')) index++;
                tokens.Add(new("word", expression[start..index]));
            }
            else
            {
                Need(c is '.' or '(' or ')' or ',' or '=' or '!' or '+' or '-');
                if (c == '!') { Need(index < expression.Length && expression[index] == '='); index++; }
                tokens.Add(new("symbol", expression[start..index]));
            }
            Need(tokens.Count <= 128, true);
        }
        return tokens;
    }

    private static void Need(bool condition, bool capacity = false) => NativeDecimalSchema.Require(condition,
        capacity ? "Assertion expression capacity exceeded." : "Assertion grammar is outside the profile.",
        capacity ? NativeDecimalUnsupportedReason.RepresentationCapacity : NativeDecimalUnsupportedReason.AssertionGrammar);
}
