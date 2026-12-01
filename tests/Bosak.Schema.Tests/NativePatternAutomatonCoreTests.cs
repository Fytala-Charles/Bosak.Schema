// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 November 2026
// PURPOSE              : Verifies isolated bounded pattern matching and native original string assessment.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 01-12-2026     | Verify digit escapes in positive and negative character classes                          |
//                      | Charles Korthout | 0.3   | 01-12-2026     | Exercise XSD word and nonword Unicode categories                                         |
//                      | Charles Korthout | 0.4   | 01-12-2026     | Exercise XML name and nondigit escape boundaries                                         |
//                      | Charles Korthout | 0.5   | 01-12-2026     | Verify Unicode category matches, complements and syntax                                  |
//                      | Charles Korthout | 0.6   | 01-12-2026     | Verify block admission and retain bounded pattern refusal                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Bosak.Schema;
using Xunit;
namespace Bosak.Schema.Tests.Patterns;
/// <summary>Verifies finite pattern automaton matching.</summary>
public sealed class NativePatternAutomatonCoreTests
{
    /// <summary>Nullable epsilon loops terminate and supplementary characters remain single scalars.</summary>
    [Theory][InlineData("()*","",true)][InlineData("(a|aa)*b","aaaaab",true)][InlineData("(a|aa)*b","aaaaa",false)][InlineData(".","\U00010400",true)][InlineData(".","e\u0301",false)]
    public void PureAutomaton(string pattern,string input,bool expected)
    {var compiled=NativePattern.Compile(pattern,new(default));Assert.Equal(expected,compiled.Match(input,new(default)));}
    /// <summary>Checks category membership when a digit escape participates in a character class.</summary>
    /// <param name="pattern">Bounded character class.</param>
    /// <param name="input">Single Unicode scalar to match.</param>
    /// <param name="expected">Expected class membership.</param>
    [Theory]
    [InlineData(@"[\dA-Z]", "\U0001D7CF", true)]
    [InlineData(@"[\dA-Z]", "B", true)]
    [InlineData(@"[\dA-Z]", "\u00B2", false)]
    [InlineData(@"[^\d]", "\u0661", false)]
    [InlineData(@"[^\d]", "\u00B2", true)]
    public void DigitEscapeInCharacterClass(string pattern, string input, bool expected)
    {
        var compiled = NativePattern.Compile(pattern, new(default));
        Assert.Equal(expected, compiled.Match(input, new(default)));
    }
    /// <summary>Checks XSD word and nonword membership for representative Unicode categories.</summary>
    /// <param name="pattern">Word escape or a character class containing its complement.</param>
    /// <param name="input">Single Unicode scalar to match.</param>
    /// <param name="expected">Expected class membership.</param>
    [Theory]
    [InlineData(@"\w", "\U00010400", true)]
    [InlineData(@"\w", "\u0301", true)]
    [InlineData(@"\w", "\u00B2", true)]
    [InlineData(@"\w", "\U0001F600", true)]
    [InlineData(@"\w", "_", false)]
    [InlineData(@"\w", "\u00A0", false)]
    [InlineData(@"\w", "\u200D", false)]
    [InlineData(@"[\W]", "_", true)]
    [InlineData(@"[\W]", "\u00A0", true)]
    [InlineData(@"[\W]", "\u200D", true)]
    [InlineData(@"[\W]", "\U0001F600", false)]
    public void WordEscapeCategories(string pattern, string input, bool expected)
    {
        var compiled = NativePattern.Compile(pattern, new(default));
        Assert.Equal(expected, compiled.Match(input, new(default)));
    }
    /// <summary>Checks name productions and complements across XML scalar boundaries.</summary>
    /// <param name="pattern">Bounded pattern containing an escape.</param>
    /// <param name="input">Single Unicode scalar to match.</param>
    /// <param name="expected">Expected class membership.</param>
    [Theory]
    [InlineData(@"\i", ":", true)]
    [InlineData(@"\i", "0", false)]
    [InlineData(@"\i", "\U000EFFFF", true)]
    [InlineData(@"\i", "\U000F0000", false)]
    [InlineData(@"[\I]", ":", false)]
    [InlineData(@"[\I]", "0", true)]
    [InlineData(@"\c", ":", true)]
    [InlineData(@"\c", "0", true)]
    [InlineData(@"\c", "\u0301", true)]
    [InlineData(@"\c", " ", false)]
    [InlineData(@"[\C]", "-", false)]
    [InlineData(@"[\C]", " ", true)]
    [InlineData(@"\D", "1", false)]
    [InlineData(@"\D", "\u0661", false)]
    [InlineData(@"\D", "\U0001D7CF", false)]
    [InlineData(@"\D", "\u00B2", true)]
    public void NameAndNondigitEscapeCategories(string pattern, string input, bool expected)
    {
        var compiled = NativePattern.Compile(pattern, new(default));
        Assert.Equal(expected, compiled.Match(input, new(default)));
    }

    /// <summary>Checks category membership across broad and narrow classes.</summary>
    /// <param name="pattern">General category escape or class.</param>
    /// <param name="input">Single Unicode scalar.</param>
    /// <param name="expected">Expected match result.</param>
    [Theory]
    [InlineData(@"\p{Lu}", "\U00010400", true)]
    [InlineData(@"\p{Lu}", "a", false)]
    [InlineData(@"\p{M}", "\u0301", true)]
    [InlineData(@"\p{N}", "\u00B2", true)]
    [InlineData(@"\p{Nd}", "\u00B2", false)]
    [InlineData(@"\p{P}", "_", true)]
    [InlineData(@"\p{Pi}", "\u2018", true)]
    [InlineData(@"\p{Pf}", "\u2019", true)]
    [InlineData(@"\p{Z}", "\u2029", true)]
    [InlineData(@"\p{S}", "\U0001F600", true)]
    [InlineData(@"\p{C}", "\u0378", true)]
    [InlineData(@"\p{Cn}", "\u200D", false)]
    [InlineData(@"[\p{L}\p{Nd}]", "\U0001D7CF", true)]
    [InlineData(@"[\P{L}]", "a", false)]
    [InlineData(@"[\P{L}]", "\U0001F600", true)]
    public void GeneralCategoryMembership(string pattern, string input, bool expected)
    {
        var compiled = NativePattern.Compile(pattern, new(default));
        Assert.Equal(expected, compiled.Match(input, new(default)));
    }

    /// <summary>Checks malformed category syntax and the block capability boundary.</summary>
    /// <param name="pattern">General category or block pattern.</param>
    /// <param name="expected">Expected invalid or unsupported classification.</param>
    [Theory]
    [InlineData(@"\pL", "Invalid")]
    [InlineData(@"\p{L", "Invalid")]
    [InlineData(@"\p{LuX}", "Invalid")]
    [InlineData(@"\p{Cs}", "Invalid")]
    [InlineData(@"\p{Is}", "Invalid")]
    [InlineData(@"\p{IsBasic_Latin}", "Invalid")]
    [InlineData(@"[a-\p{L}]", "Invalid")]
    public void GeneralCategorySyntax(string pattern, string expected)
    {
        var error = Assert.Throws<NativeProfileException>(() => NativePattern.Compile(pattern, new(default)));
        Assert.Equal(expected, error.Outcome.ToString());
    }

    /// <summary>Checks block ranges, historical names, and subtraction over scalar classes.</summary>
    /// <param name="pattern">Bounded block or subtraction expression.</param>
    /// <param name="input">Single Unicode scalar.</param>
    /// <param name="expected">Expected match result.</param>
    [Theory]
    [InlineData(@"\p{IsBasicLatin}", "\u007F", true)]
    [InlineData(@"\p{IsBasicLatin}", "\u0080", false)]
    [InlineData(@"\P{IsLatin-1Supplement}", "\u00FF", false)]
    [InlineData(@"\P{IsLatin-1Supplement}", "\u0100", true)]
    [InlineData(@"\p{IsEmoticons}", "\U0001F600", true)]
    [InlineData(@"\p{IsGreek}", "\u03B1", true)]
    [InlineData(@"\p{IsCombiningMarksforSymbols}", "\u20D0", true)]
    [InlineData(@"\p{IsPrivateUse}", "\U0010FFFD", true)]
    [InlineData(@"\P{IsPrivateUse}", "\U0010FFFD", false)]
    [InlineData(@"\p{IsbasicLatin}", "\u0080", true)]
    [InlineData(@"\P{IsUnknownBlock}", "\n", true)]
    [InlineData(@"[\p{IsBasicLatin}-[\p{L}]]", "7", true)]
    [InlineData(@"[\p{IsBasicLatin}-[\p{L}]]", "A", false)]
    [InlineData(@"[^a-[b]]", "b", false)]
    [InlineData(@"[^a-[b]]", "c", true)]
    [InlineData(@"[a-z-[a-z-[b]]]", "b", true)]
    [InlineData(@"[a-z-[a-z-[b]]]", "c", false)]
    [InlineData(@"[a--[a]]", "-", true)]
    [InlineData(@"[\--[a]]", "-", true)]
    public void BlockAndSubtractionMembership(string pattern, string input, bool expected)
    {
        var compiled = NativePattern.Compile(pattern, new(default));
        Assert.Equal(expected, compiled.Match(input, new(default)));
    }

    /// <summary>Rejects malformed subtraction and bounds recursive matching work.</summary>
    /// <param name="pattern">Expression with missing or misplaced class members.</param>
    [Theory]
    [InlineData("[-[a]]")]
    [InlineData("[a-[]]")]
    [InlineData("[a-[b]c]")]
    [InlineData("[a-[b]")]
    public void MalformedSubtraction(string pattern)
    {
        var error = Assert.Throws<NativeProfileException>(() => NativePattern.Compile(pattern, new(default)));
        Assert.Equal(NativeOutcome.Invalid, error.Outcome);
    }

    /// <summary>Checks exact nesting and shared scalar matching limits.</summary>
    [Fact]
    public void SubtractionLimits()
    {
        var bounded = "[b]";
        for (int i = 0; i < 8; i++) bounded = "[a-" + bounded + "]";
        var pattern = NativePattern.Compile(bounded, new(default));
        var error = Assert.Throws<NativeProfileException>(() => NativePattern.Compile("[a-" + bounded + "]", new(default)));
        Assert.Equal(NativeDecimalUnsupportedReason.RepresentationCapacity, error.UnsupportedReason);

        var budget = new NativePatternBudget(default);
        Assert.False(pattern.Match("a", budget));
        Assert.False(pattern.Match("b", new(default)));
        error = Assert.Throws<NativeProfileException>(() => pattern.Match("a", new(default, budget.Consumed - 1)));
        Assert.Equal(NativeDecimalUnsupportedReason.RepresentationCapacity, error.UnsupportedReason);
    }
}
