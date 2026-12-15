// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 November 2026
// PURPOSE              : Compiles bounded Unicode-scalar pattern automata with explicit work accounting.
// SPECIAL NOTES        : Internal finite native profile; no Core adapter or full XSD 1.1 conformance claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 22-11-2026     | Prototype bounded string patterns and per-assessment accounting |
//                      | Charles Korthout | 0.3   | 22-11-2026     | Adopt qualified bounded native string patterns |
//                      | Charles Korthout | 0.4   | 24-11-2026     | Share schema base-literal pattern work and cancellation across date types |
//                      | Charles Korthout | 0.5   | 25-11-2026     | Preserve bounded list/union types and ordered selected member facts |
//                      | Charles Korthout | 0.6 | 26-11-2026     | Admit digit escapes only for already validated numeric lexical alphabets |
//                      | Charles Korthout | 0.7   | 01-12-2026     | Match XSD digit escapes against Unicode decimal digits                                   |
//                      | Charles Korthout | 0.8   | 01-12-2026     | Support XSD word and nonword escapes                                                     |
//                      | Charles Korthout | 0.9   | 01-12-2026     | Support the remaining XSD multi-character escapes                                        |
//                      | Charles Korthout | 0.10  | 01-12-2026     | Support Unicode general categories and complements                                       |
//                      | Charles Korthout | 0.11  | 01-12-2026     | Support bounded nested character-class subtraction                                      |
//                      | Charles Korthout | 0.12  | 01-12-2026     | Support Unicode block names and their complements                                         |
//                      | Charles Korthout | 0.13  | 15-12-2026     | Carry the episode timezone through bounded scalar validation.                            |
//                      | Charles Korthout | 0.14  | 15-12-2026     | Carry the fixed assessment instant alongside the implicit timezone.                     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Collections.Immutable;
using System.Globalization;
using System.Text;
namespace Bosak.Schema;

internal sealed class NativePatternBudget(CancellationToken token, int limit = 4_194_304)
{
    internal DateTimeOffset? CurrentDateTime { get; init; }
    internal int? ImplicitTimezoneMinutes { get; init; }
    private int consumed;
    internal int Consumed => Volatile.Read(ref consumed);
    private int compoundAttempts;
    internal void CompoundAttempt()
    {
        Tick();
        NativeDecimalSchema.Require(++compoundAttempts <= 4096, "Compound attempt budget exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
    }
    internal void Tick()
    {
        token.ThrowIfCancellationRequested();
        NativePattern.Capacity(consumed < limit);
        consumed++;
    }
}
internal sealed class NativePatternCompilation(CancellationToken token)
{
    private readonly NativePatternBudget matchingBudget = new(token);
    internal NativePatternBudget MatchingBudget => matchingBudget;
    internal int States { get; private set; }
    internal void Check() => token.ThrowIfCancellationRequested();
    internal void Reserve(int states)
    { Check(); NativePattern.Capacity(states <= 1024 - States); States += states; }
}
internal sealed class NativePattern
{
    internal static void Capacity(bool value) => NativeDecimalSchema.Require(value,
        "Pattern representation/work capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
    private static void Valid(bool value)
    { if (!value) throw new NativeProfileException(NativeOutcome.Invalid, "Malformed bounded XSD pattern.", NativeDecimalUnsupportedReason.ValueType); }
    private enum MemberKind
    {
        Range, Space, NonSpace, DecimalDigit, NonDecimalDigit, Word, NonWord,
        NameStart, NonNameStart, NameCharacter, NonNameCharacter, Category, NonCategory,
        Block, NonBlock, LegacyPrivateUseBlock, NonLegacyPrivateUseBlock
    }

    private sealed record Member(int Low, int High, MemberKind Kind = MemberKind.Range, int CategoryMask = 0)
    { internal bool Single => Kind == MemberKind.Range && Low == High; }
    private sealed record Set(ImmutableArray<Member> Members, bool Negative = false, Set? Excluded = null)
    {
        internal bool Match(Rune rune, NativePatternBudget budget)
        {
            bool found = false;
            foreach (var member in Members)
            {
                budget.Tick();
                bool matches = member.Kind switch
                {
                    MemberKind.Space => rune.Value is 0x20 or 9 or 10 or 13,
                    MemberKind.NonSpace => rune.Value is not (0x20 or 9 or 10 or 13),
                    MemberKind.DecimalDigit => Rune.IsDigit(rune),
                    MemberKind.NonDecimalDigit => !Rune.IsDigit(rune),
                    MemberKind.NameStart => NativeInterchangeParser.IsXmlNameStart(rune.Value, allowColon: true),
                    MemberKind.NonNameStart => !NativeInterchangeParser.IsXmlNameStart(rune.Value, allowColon: true),
                    MemberKind.NameCharacter => NativeInterchangeParser.IsXmlNameCharacter(rune.Value, allowColon: true),
                    MemberKind.NonNameCharacter => !NativeInterchangeParser.IsXmlNameCharacter(rune.Value, allowColon: true),
                    MemberKind.Category => (member.CategoryMask & CategoryBit(Rune.GetUnicodeCategory(rune))) != 0,
                    MemberKind.NonCategory => (member.CategoryMask & CategoryBit(Rune.GetUnicodeCategory(rune))) == 0,
                    MemberKind.Block => rune.Value >= member.Low && rune.Value <= member.High,
                    MemberKind.NonBlock => rune.Value < member.Low || rune.Value > member.High,
                    MemberKind.LegacyPrivateUseBlock => IsLegacyPrivateUse(rune.Value),
                    MemberKind.NonLegacyPrivateUseBlock => !IsLegacyPrivateUse(rune.Value),
                    MemberKind.Word => IsWord(rune),
                    MemberKind.NonWord => !IsWord(rune),
                    _ => rune.Value >= member.Low && rune.Value <= member.High
                };
                if (matches)
                { found = true; break; }
            }
            return (Negative ? !found : found) && !(Excluded?.Match(rune, budget) ?? false);
        }

        private static bool IsLegacyPrivateUse(int value) => value is
            >= 0xE000 and <= 0xF8FF or >= 0xF0000 and <= 0xFFFFD or >= 0x100000 and <= 0x10FFFD;

        // XSD word characters comprise the Unicode Letter, Mark, Number and Symbol categories.
        private static bool IsWord(Rune rune) => Rune.GetUnicodeCategory(rune) is
            >= UnicodeCategory.UppercaseLetter and <= UnicodeCategory.OtherNumber
            or >= UnicodeCategory.MathSymbol and <= UnicodeCategory.OtherSymbol;
    }
    private static int CategoryBit(UnicodeCategory category) => 1 << (int)category;

    private static int CategoryRange(UnicodeCategory first, UnicodeCategory last) =>
        (CategoryBit(last) - CategoryBit(first)) | CategoryBit(last);

    private abstract record Tree;
    private sealed record Empty : Tree;
    private sealed record Atom(Set Characters) : Tree;
    private sealed record Sequence(ImmutableArray<Tree> Items) : Tree;
    private sealed record Alternative(ImmutableArray<Tree> Items) : Tree;
    private sealed record Repeat(Tree Item, int Minimum, int Maximum) : Tree;
    private sealed record State(Set? Characters, int Next, int Other = -1);
    private readonly ImmutableArray<State> states;
    private readonly int start;
    internal int StateCount => states.Length;
    private NativePattern(ImmutableArray<State> states, int start) { this.states = states; this.start = start; }
    internal static NativePattern Compile(string expression, NativePatternCompilation compilation, bool numericAlphabet = false)
    {
        compilation.Check(); Capacity(expression.Length <= 256);
        var parser = new Parser(expression, compilation, numericAlphabet); var tree = parser.Parse();
        var states = new List<State>(128) { new(null, -1) }; // State0 is the sole accept state.
        int Emit(State state) { compilation.Check(); Capacity(states.Count < 128); states.Add(state); return states.Count - 1; }
        int Build(Tree node, int next)
        {
            compilation.Check();
            switch (node)
            {
                case Empty: return next;
                case Atom atom: return Emit(new(atom.Characters, next));
                case Sequence sequence:
                    for (int i = sequence.Items.Length - 1; i >= 0; i--) next = Build(sequence.Items[i], next);
                    return next;
                case Alternative alternative:
                    var entries = alternative.Items.Select(item => Build(item, next)).ToArray();
                    int entry = entries[^1];
                    for (int i = entries.Length - 2; i >= 0; i--) entry = Emit(new(null, entries[i], entry));
                    return entry;
                case Repeat repeat:
                    if (repeat.Maximum < 0)
                    {
                        int split = Emit(new(null, -1, next)); int body = Build(repeat.Item, split);
                        states[split] = new(null, body, next); next = split;
                    }
                    else for (int i = repeat.Minimum; i < repeat.Maximum; i++) next = Emit(new(null, Build(repeat.Item, next), next));
                    for (int i = 0; i < repeat.Minimum; i++) next = Build(repeat.Item, next);
                    return next;
                default: throw new InvalidOperationException("Unknown pattern tree.");
            }
        }
        int first = Build(tree, 0); compilation.Reserve(states.Count);
        return new(states.ToImmutableArray(), first);
    }
    internal bool Match(string text, NativePatternBudget budget)
    {
        bool[] Closure(IEnumerable<int> seeds)
        {
            var visited = new bool[states.Length]; var stack = new Stack<int>(seeds);
            while (stack.TryPop(out int index))
            {
                budget.Tick(); if (visited[index]) continue; visited[index] = true;
                var state = states[index];
                if (index != 0 && state.Characters is null)
                { if (state.Next >= 0) stack.Push(state.Next); if (state.Other >= 0) stack.Push(state.Other); }
            }
            return visited;
        }
        var active = Closure([start]);
        foreach (var rune in text.EnumerateRunes())
        {
            var next = new List<int>(states.Length);
            for (int i = 1; i < states.Length; i++)
            {
                budget.Tick();
                if (!active[i] || states[i].Characters is not { } set) continue;
                if (set.Match(rune, budget)) next.Add(states[i].Next);
            }
            if (next.Count == 0) return false;
            active = Closure(next);
        }
        return active[0];
    }
    private sealed class Parser(string text, NativePatternCompilation compilation, bool numericAlphabet)
    {
        private int index, atoms, depth;
        private char Current => index < text.Length ? text[index] : '\0';
        private bool Take(char value) { if (Current != value || index == text.Length) return false; index++; return true; }
        internal Tree Parse() { var result = Or(); Valid(index == text.Length); return result; }
        private Tree Or()
        {
            var values = ImmutableArray.CreateBuilder<Tree>(); values.Add(Branch());
            while (Take('|')) values.Add(Branch());
            return values.Count == 1 ? values[0] : new Alternative(values.ToImmutable());
        }
        private Tree Branch()
        {
            var values = ImmutableArray.CreateBuilder<Tree>();
            while (index < text.Length && Current is not ')' and not '|')
            {
                compilation.Check(); var value = Unit();
                if (Take('?')) value = new Repeat(value, 0, 1);
                else if (Take('*')) value = new Repeat(value, 0, -1);
                else if (Take('+')) value = new Repeat(value, 1, -1);
                else if (Take('{'))
                {
                    int minimum = Number(); int maximum = minimum;
                    if (Take(',')) maximum = Current == '}' ? -1 : Number();
                    Valid(Take('}') && (maximum < 0 || minimum <= maximum)); value = new Repeat(value, minimum, maximum);
                }
                Valid(Current is not '?' and not '*' and not '+' and not '{'); values.Add(value);
            }
            return values.Count switch { 0 => new Empty(), 1 => values[0], _ => new Sequence(values.ToImmutable()) };
        }
        private int Number()
        {
            Valid(Current is >= '0' and <= '9'); int value = 0;
            while (Current is >= '0' and <= '9') { compilation.Check(); value = value * 10 + text[index++] - '0'; Capacity(value <= 16); }
            return value;
        }
        private Tree Unit()
        {
            Capacity(++atoms <= 64); compilation.Check();
            if (Take('(')) { Capacity(++depth <= 8); var value = Or(); Valid(Take(')')); depth--; return value; }
            if (Take('.')) return new Atom(new([new(10, 10), new(13, 13)], true));
            if (Take('[')) return new Atom(Class());
            Valid(Current is not ')' and not ']' and not '?' and not '*' and not '+' and not '{' and not '}');
            return new Atom(new([Character().Value]));
        }
        private readonly record struct Part(Member Value, bool RawDash = false);
        private Part Character()
        {
            compilation.Check(); Valid(index < text.Length);
            if (Take('\\'))
            {
                Valid(index < text.Length); char code = text[index++];
                if (numericAlphabet && code == 'd') return new(new(0x30, 0x39));
                if (numericAlphabet && code == 'p' && text.AsSpan(index).StartsWith("{Nd}", StringComparison.Ordinal)) { index += 4; return new(new(0x30, 0x39)); }
                var kind = code switch
                {
                    'd' => MemberKind.DecimalDigit,
                    'D' => MemberKind.NonDecimalDigit,
                    'w' => MemberKind.Word,
                    'W' => MemberKind.NonWord,
                    'i' => MemberKind.NameStart,
                    'I' => MemberKind.NonNameStart,
                    'c' => MemberKind.NameCharacter,
                    'C' => MemberKind.NonNameCharacter,
                    's' => MemberKind.Space,
                    'S' => MemberKind.NonSpace,
                    _ => MemberKind.Range
                };
                if (kind != MemberKind.Range) return new(new(0, 0, kind));
                if (code is 'p' or 'P') return Category(code == 'P');
                int value = code switch { 'n' => 10, 'r' => 13, 't' => 9, _ => code };
                Valid("nrt\\|.-^?*+{}()[]".Contains(code)); return new(new(value, value));
            }
            Valid(Current is not '[' and not ']');
            Valid(Rune.TryGetRuneAt(text, index, out var rune)); index += rune.Utf16SequenceLength;
            return new(new(rune.Value, rune.Value), rune.Value == '-');
        }
        private Part Category(bool complement)
        {
            Valid(Take('{'));
            int end = text.IndexOf('}', index);
            Valid(end >= 0);
            var name = text.AsSpan(index, end - index);
            index = end + 1;

            int mask = name switch
            {
                "L" => CategoryRange(UnicodeCategory.UppercaseLetter, UnicodeCategory.OtherLetter),
                "Lu" => CategoryBit(UnicodeCategory.UppercaseLetter),
                "Ll" => CategoryBit(UnicodeCategory.LowercaseLetter),
                "Lt" => CategoryBit(UnicodeCategory.TitlecaseLetter),
                "Lm" => CategoryBit(UnicodeCategory.ModifierLetter),
                "Lo" => CategoryBit(UnicodeCategory.OtherLetter),
                "M" => CategoryRange(UnicodeCategory.NonSpacingMark, UnicodeCategory.EnclosingMark),
                "Mn" => CategoryBit(UnicodeCategory.NonSpacingMark),
                "Mc" => CategoryBit(UnicodeCategory.SpacingCombiningMark),
                "Me" => CategoryBit(UnicodeCategory.EnclosingMark),
                "N" => CategoryRange(UnicodeCategory.DecimalDigitNumber, UnicodeCategory.OtherNumber),
                "Nd" => CategoryBit(UnicodeCategory.DecimalDigitNumber),
                "Nl" => CategoryBit(UnicodeCategory.LetterNumber),
                "No" => CategoryBit(UnicodeCategory.OtherNumber),
                "P" => CategoryRange(UnicodeCategory.ConnectorPunctuation, UnicodeCategory.OtherPunctuation),
                "Pc" => CategoryBit(UnicodeCategory.ConnectorPunctuation),
                "Pd" => CategoryBit(UnicodeCategory.DashPunctuation),
                "Ps" => CategoryBit(UnicodeCategory.OpenPunctuation),
                "Pe" => CategoryBit(UnicodeCategory.ClosePunctuation),
                "Pi" => CategoryBit(UnicodeCategory.InitialQuotePunctuation),
                "Pf" => CategoryBit(UnicodeCategory.FinalQuotePunctuation),
                "Po" => CategoryBit(UnicodeCategory.OtherPunctuation),
                "Z" => CategoryRange(UnicodeCategory.SpaceSeparator, UnicodeCategory.ParagraphSeparator),
                "Zs" => CategoryBit(UnicodeCategory.SpaceSeparator),
                "Zl" => CategoryBit(UnicodeCategory.LineSeparator),
                "Zp" => CategoryBit(UnicodeCategory.ParagraphSeparator),
                "S" => CategoryRange(UnicodeCategory.MathSymbol, UnicodeCategory.OtherSymbol),
                "Sm" => CategoryBit(UnicodeCategory.MathSymbol),
                "Sc" => CategoryBit(UnicodeCategory.CurrencySymbol),
                "Sk" => CategoryBit(UnicodeCategory.ModifierSymbol),
                "So" => CategoryBit(UnicodeCategory.OtherSymbol),
                "C" => CategoryBit(UnicodeCategory.Control) | CategoryBit(UnicodeCategory.Format) |
                    CategoryBit(UnicodeCategory.PrivateUse) | CategoryBit(UnicodeCategory.OtherNotAssigned),
                "Cc" => CategoryBit(UnicodeCategory.Control),
                "Cf" => CategoryBit(UnicodeCategory.Format),
                "Co" => CategoryBit(UnicodeCategory.PrivateUse),
                "Cn" => CategoryBit(UnicodeCategory.OtherNotAssigned),
                _ => 0
            };
            if (mask == 0 && name.Length > 2 && name.StartsWith("Is", StringComparison.Ordinal) &&
                name[2..].IndexOfAnyExcept("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-") < 0)
                return Block(name[2..], complement);
            Valid(mask != 0);
            return new(new(0, 0, complement ? MemberKind.NonCategory : MemberKind.Category, mask));
        }

        private static Part Block(ReadOnlySpan<char> name, bool complement)
        {
            if (name.SequenceEqual("PrivateUse"))
                return new(new(0, 0, complement ? MemberKind.NonLegacyPrivateUseBlock : MemberKind.LegacyPrivateUseBlock));
            if (NativeUnicodeBlocks.TryGet(name, out var range))
                return new(new(range.Low, range.High, complement ? MemberKind.NonBlock : MemberKind.Block));

            // Both forms of an unknown block escape match every scalar under the XSD default.
            return new(new(0, 0x10FFFF, MemberKind.Block));
        }

        private bool SubtractionAhead => Current == '-' && index + 1 < text.Length && text[index + 1] == '[';

        private Set Class()
        {
            bool negative = Take('^');
            var members = ImmutableArray.CreateBuilder<Member>();
            while (index < text.Length && Current != ']' && !SubtractionAhead)
            {
                compilation.Check();
                var first = Character();
                if (first.Value.Single && Current == '-' && index + 1 < text.Length &&
                    text[index + 1] != ']' && !SubtractionAhead &&
                    !text.AsSpan(index).StartsWith("--[", StringComparison.Ordinal))
                {
                    index++;
                    var last = Character();
                    Valid(last.Value.Single && !first.RawDash && !last.RawDash && first.Value.Low <= last.Value.Low);
                    members.Add(new(first.Value.Low, last.Value.Low));
                }
                else members.Add(first.Value);
                Capacity(members.Count <= 16);
            }

            Valid(members.Count != 0);
            Set? excluded = null;
            if (SubtractionAhead)
            {
                Capacity(++depth <= 8);
                index += 2;
                excluded = Class();
                depth--;
            }

            Valid(Take(']'));
            return new(members.ToImmutable(), negative, excluded);
        }
    }
}
