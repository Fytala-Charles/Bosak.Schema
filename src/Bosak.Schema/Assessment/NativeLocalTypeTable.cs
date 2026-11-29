// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 29 November 2026
// PURPOSE              : Compiles and selects bounded ordered local type alternatives.
// SPECIAL NOTES        : Internal native conditional type-assignment experiment.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 29-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 29-11-2026     | Support equivalent fixed-one local type tables.                                          |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed record NativeLocalTypeAlternative(XName Attribute, string Literal, NativeDecimalSchema Plan, string Test, XElement Source);

internal sealed class NativeLocalTypeTable(ImmutableArray<NativeLocalTypeAlternative> alternatives)
{
    internal bool IsEquivalentTo(NativeLocalTypeTable other) =>
        alternatives.Length == other.Entries.Length && alternatives.Zip(other.Entries).All(pair =>
            ReferenceEquals(pair.First.Plan, pair.Second.Plan) && pair.First.Test == pair.Second.Test &&
            SameExpressionContext(pair.First.Source, pair.Second.Source));

    private ImmutableArray<NativeLocalTypeAlternative> Entries => alternatives;

    private static bool SameExpressionContext(XElement left, XElement right)
    {
        static IEnumerable<(XName Name, string Value)> NamespaceBindings(XElement element) =>
            element.AncestorsAndSelf().SelectMany(owner => owner.Attributes().Where(attribute => attribute.IsNamespaceDeclaration))
                .DistinctBy(attribute => attribute.Name).OrderBy(attribute => attribute.Name.ToString(), StringComparer.Ordinal)
                .Select(attribute => (attribute.Name, attribute.Value));

        static IEnumerable<string> BaseDeclarations(XElement element) => element.AncestorsAndSelf()
            .Select(owner => (string?)owner.Attribute(XNamespace.Xml + "base")).OfType<string>();

        return left.BaseUri == right.BaseUri && BaseDeclarations(left).SequenceEqual(BaseDeclarations(right)) &&
            NamespaceBindings(left).SequenceEqual(NamespaceBindings(right));
    }

    internal NativeDecimalSchema? Select(XElement element)
    {
        foreach (var alternative in alternatives)
            if (string.Equals(element.Attribute(alternative.Attribute)?.Value, alternative.Literal, StringComparison.Ordinal))
                return alternative.Plan;
        return null;
    }
}

internal sealed partial class NativeDecimalSchema
{
    private static readonly Regex LocalSelector = new(
        """\A[ \t\r\n]*@(?<attribute>[A-Za-z_][A-Za-z0-9_.-]*)[ \t\r\n]*=[ \t\r\n]*(?<literal>'(?:[^']|'')*'|"(?:[^"]|"")*")[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    private static NativeLocalTypeTable CompileLocalTypeTable(
        IReadOnlyList<XElement> source, NativeDecimalSchema declared,
        IReadOnlyDictionary<XName, XElement> definitions, Func<XName, NativeDecimalSchema> resolve,
        CancellationToken cancellationToken)
    {
        Require(declared.Root.Type is { Name: not null, ContentType: { IsString: true, TextKind: NativeTextKind.String } } &&
            declared.AttributeWildcard is null,
            "Conditional type assignment requires a named bounded string simple-content base.", NativeDecimalUnsupportedReason.ValueType);
        Require(source.Count <= 4, "Local type alternative count exceeds four.", NativeDecimalUnsupportedReason.RepresentationCapacity);

        var alternatives = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>(source.Count);
        foreach (var item in source)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Attributes(item, "test", "type");
            Require(Elements(item).Count == 0 && item.Attribute("test") is not null,
                "Only explicitly tested named alternatives are admitted.", NativeDecimalUnsupportedReason.AssertionGrammar);
            Check(item.Attribute("type") is not null, "A named type alternative requires type.");

            var test = (string)item.Attribute("test")!;
            Require(test.Length <= 256, "Alternative expression capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var selector = LocalSelector.Match(test);
            Require(selector.Success, "Only unqualified attribute equality to a string literal is admitted.",
                NativeDecimalUnsupportedReason.AssertionGrammar);
            var literal = selector.Groups["literal"].Value;
            var quote = literal[..1];
            var attribute = XName.Get(selector.Groups["attribute"].Value);
            var value = literal[1..^1].Replace(quote + quote, quote, StringComparison.Ordinal);

            var targetName = ResolveTypeName(item);
            Check(definitions.ContainsKey(targetName), "Named complex alternative is absent from the schema.");
            var target = resolve(targetName);
            Check(ReferenceEquals(target.Root.Type, declared.Root.Type) ||
                ReferenceEquals(target.Root.Type.DerivationBase, declared.Root.Type),
                "Alternative type is not the declared type or its admitted direct restriction.");
            Require(target.Root.Type.ContentType is { IsString: true, TextKind: NativeTextKind.String } &&
                target.AttributeWildcard is null && target.AttributeUses.SequenceEqual(declared.AttributeUses),
                "Alternative changes the bounded content or original attribute model.", NativeDecimalUnsupportedReason.ValueType);
            alternatives.Add(new(attribute, value, target, test, item));
        }
        return new(alternatives.MoveToImmutable());
    }
}
