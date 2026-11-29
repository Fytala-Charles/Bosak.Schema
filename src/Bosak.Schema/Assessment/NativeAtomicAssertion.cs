// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Compiles bounded typed simple-type assertion predicates.
// SPECIAL NOTES        : Part of bounded native datatype validation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 29-11-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.2   | 29-11-2026     | Compile bounded string castability assertions.                                          |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed class NativeAtomicAssertion
{
    private enum TextOperation { Equals, Normalize, EndsWith, CastInteger, CastDouble }

    private const string Space = @"[ \t\r\n]";
    private const string Equality = "(?:=|(?<![A-Za-z0-9_])eq(?![A-Za-z0-9_]))";
    private const string FunctionPrefix = @"(?:(?<prefix>[A-Za-z_][A-Za-z0-9_.-]*):)?";
    private const string Literal = """(?<literal>'(?:[^']|'')*'|"(?:[^"]|"")*")""";
    private static readonly Regex Integer = Expression(
        @"\$value(?:" + Space + "+mod" + Space + @"+(?<divisor>[+-]?[0-9]+))?" + Space + "*" + Equality +
        Space + @"*(?<number>[+-]?[0-9]+)");
    private static readonly Regex StringEquality = Expression(
        @"\$value" + Space + "*" + Equality + Space + "*" + Literal);
    private static readonly Regex NormalizedEquality = Expression(
        FunctionPrefix + "normalize-space" + Space + @"*\(" + Space + @"*\$value" + Space + @"*\)" +
        Space + "*" + Equality + Space + "*" + Literal);
    private static readonly Regex StringSuffix = Expression(
        FunctionPrefix + "ends-with" + Space + @"*\(" + Space + @"*\$value" + Space + "*," +
        Space + "*" + Literal + Space + @"*\)");
    private static readonly Regex Castable = Expression(
        @"\$value" + Space + "+castable" + Space + "+as" + Space + @"+(?<prefix>[A-Za-z_][A-Za-z0-9_.-]*):(?<target>integer|double)");
    private const string Functions = "http://www.w3.org/2005/xpath-functions";

    private readonly BigInteger integer;
    private readonly BigInteger? divisor;
    private readonly string? text;
    private readonly TextOperation operation;
    private readonly NativeNumericLimits numericLimits;
    private readonly int maxCharacters;

    private NativeAtomicAssertion(BigInteger integer, BigInteger? divisor)
    {
        this.integer = integer;
        this.divisor = divisor;
    }

    private NativeAtomicAssertion(string text, TextOperation operation)
    {
        this.text = text;
        this.operation = operation;
    }

    private NativeAtomicAssertion(TextOperation operation, NativeNumericLimits numericLimits, int maxCharacters)
    {
        this.operation = operation;
        this.numericLimits = numericLimits;
        this.maxCharacters = maxCharacters;
    }

    private static Regex Expression(string pattern) =>
        new(@"\A" + Space + "*" + pattern + Space + "*\\z", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    internal bool Accepts(BigInteger value) => (divisor is { } mod ? value % mod : value) == integer;

    internal bool Accepts(string value) => operation switch
    {
        TextOperation.Normalize => string.Equals(NativeCalendarParser.Collapse(value), text, StringComparison.Ordinal),
        TextOperation.EndsWith => value.EndsWith(text!, StringComparison.Ordinal),
        TextOperation.CastInteger or TextOperation.CastDouble => AcceptsCast(value),
        _ => string.Equals(value, text, StringComparison.Ordinal)
    };

    private bool AcceptsCast(string value)
    {
        try
        {
            if (operation == TextOperation.CastInteger)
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

    internal static NativeAtomicAssertion Compile(XElement facet, bool integerFamily, NativeNumericLimits limits, int maxCharacters)
    {
        NativeDecimalSchema.Attributes(facet, "test");
        NativeDecimalSchema.Require(NativeDecimalSchema.Elements(facet).Count == 0,
            "Assertion children are outside this profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var expression = (string?)facet.Attribute("test");
        if (expression is null || NativeCalendarParser.Collapse(expression).Length == 0)
            throw new NativeProfileException(NativeOutcome.Invalid, "Assertion test is required.");
        NativeDecimalSchema.Require(expression.Length <= 512, "Assertion expression capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (integerFamily)
        {
            var match = Integer.Match(expression);
            RequireGrammar(match.Success);
            var number = NativeIntegerFacets.ParseValue(match.Groups["number"].Value, limits, NativeOutcome.Invalid);
            BigInteger? divisor = match.Groups["divisor"].Success
                ? NativeIntegerFacets.ParseValue(match.Groups["divisor"].Value, limits, NativeOutcome.Invalid)
                : null;
            RequireGrammar(divisor != BigInteger.Zero);
            return new(number, divisor);
        }

        var textMatch = StringEquality.Match(expression);
        if (textMatch.Success) return Text(textMatch, TextOperation.Equals);
        textMatch = NormalizedEquality.Match(expression);
        if (textMatch.Success) return Text(textMatch, TextOperation.Normalize);
        textMatch = StringSuffix.Match(expression);
        if (textMatch.Success) return Text(textMatch, TextOperation.EndsWith);

        var cast = Castable.Match(expression);
        RequireGrammar(cast.Success);
        CheckCastTarget(facet, cast);
        return new(cast.Groups["target"].Value == "integer" ? TextOperation.CastInteger : TextOperation.CastDouble,
            limits, maxCharacters);

        NativeAtomicAssertion Text(Match match, TextOperation mode)
        {
            var prefix = match.Groups["prefix"];
            RequireGrammar(!prefix.Success || facet.GetNamespaceOfPrefix(prefix.Value)?.NamespaceName == Functions);
            var literal = match.Groups["literal"].Value;
            var quote = literal[..1];
            var text = literal[1..^1].Replace(quote + quote, quote, StringComparison.Ordinal);
            NativeDecimalSchema.Require(text.Length <= maxCharacters, "Assertion literal capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            return new(text, mode);
        }
    }

    internal static void CheckOriginalCastTarget(XElement facet)
    {
        if ((string?)facet.Attribute("test") is not { Length: <= 512 } expression)
            return;
        var cast = Castable.Match(expression);
        if (cast.Success) CheckCastTarget(facet, cast);
    }

    private static void CheckCastTarget(XElement facet, Match cast) =>
        RequireGrammar(facet.GetNamespaceOfPrefix(cast.Groups["prefix"].Value)?.NamespaceName == "http://www.w3.org/2001/XMLSchema");

    private static void RequireGrammar(bool admitted) =>
        NativeDecimalSchema.Require(admitted, "Typed assertion expression is outside the bounded grammar.",
            NativeDecimalUnsupportedReason.AssertionGrammar);
}

internal sealed partial class NativeDecimalSchema
{
    private sealed record CompiledAtomicAssertionFacet;

    internal static IEnumerable<XElement> OrdinaryRestrictionFacets(XElement restriction) =>
        Elements(restriction).Where(facet => facet.Annotation<CompiledAtomicAssertionFacet>() is null);

    private static ImmutableArray<NativeAtomicAssertion> PrepareAtomicAssertions(
        XElement restriction, NativeType? baseType, NativeNumericLimits limits, int? maxStringCharacters,
        NativePatternCompilation compilation)
    {
        var source = Elements(restriction).Where(facet => facet.Name == Xs + "assertion").ToArray();
        var inherited = baseType?.AtomicAssertions ?? [];
        if (source.Length == 0 && inherited.IsEmpty)
            return [];

        Require(maxStringCharacters is not null && baseType is { } type &&
            (type.IsInteger || type is { IsString: true, TextKind: NativeTextKind.String }),
            "Typed assertion base is outside the bounded integer and string profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        Require(inherited.Length + source.Length <= 8, "Effective assertion count exceeds eight.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (baseType!.IsInteger && !inherited.IsEmpty)
            foreach (var enumeration in Elements(restriction).Where(facet => facet.Name == Xs + "enumeration"))
            {
                compilation.Check();
                var lexical = (string?)enumeration.Attribute("value");
                if (lexical is null) continue;
                var value = NativeIntegerFacets.ParseValue(lexical, limits, NativeOutcome.Invalid);
                Check(inherited.All(assertion => assertion.Accepts(value)), "Enumeration violates a base assertion.");
            }

        var result = inherited.ToBuilder();
        foreach (var facet in source)
        {
            compilation.Check();
            result.Add(NativeAtomicAssertion.Compile(facet, baseType.IsInteger, limits, maxStringCharacters!.Value));
            facet.AddAnnotation(new CompiledAtomicAssertionFacet());
        }
        return result.ToImmutable();
    }
}
