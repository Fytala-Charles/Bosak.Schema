// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 01 December 2026
// PURPOSE              : Resolves scalar ranges from the embedded Unicode block table.
// SPECIAL NOTES        : Bounded native XSD pattern matching.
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

using System.Collections.Frozen;
using System.Globalization;

namespace Bosak.Schema;

internal static class NativeUnicodeBlocks
{
    private static readonly FrozenDictionary<string, (int Low, int High)> Ranges = Load();

    internal static bool TryGet(ReadOnlySpan<char> name, out (int Low, int High) range) =>
        Ranges.TryGetValue(name.ToString(), out range);

    private static FrozenDictionary<string, (int Low, int High)> Load()
    {
        using var stream = typeof(NativeUnicodeBlocks).Assembly.GetManifestResourceStream("Bosak.Schema.Unicode.Blocks.txt")
            ?? throw new InvalidOperationException("The Unicode block table is missing from this build.");
        using var reader = new StreamReader(stream);
        var ranges = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } line)
        {
            if (line.Length == 0 || line[0] == '#') continue;
            var separator = line.IndexOf(';');
            var dots = line.IndexOf("..", StringComparison.Ordinal);
            var low = int.Parse(line.AsSpan(0, dots), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            var high = int.Parse(line.AsSpan(dots + 2, separator - dots - 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            var name = string.Concat(line[(separator + 1)..].Where(c => !char.IsWhiteSpace(c) && c != '_'));
            ranges.Add(name, (low, high));
        }
        ranges.Add("Greek", ranges["GreekandCoptic"]);
        ranges.Add("CombiningMarksforSymbols", ranges["CombiningDiacriticalMarksforSymbols"]);
        return ranges.ToFrozenDictionary(StringComparer.Ordinal);
    }
}
