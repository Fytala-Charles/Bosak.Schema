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
}
