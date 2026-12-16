// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Compiles numeric parent alternatives over repeated attribute-only child records.
// SPECIAL NOTES        : Part of the bounded native XSD 1.1 assessment engine.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record NumericRecordSource(XElement Use, XElement Parent, XElement Child);
    private sealed record NumericRecordTable(XName Selector, int Upper, NativeDecimalSchema? Positive, NativeDecimalSchema? Zero)
    {
        internal NativeDecimalSchema? Select(XElement element)
        {
            if (element.Attribute(Selector) is not { } attribute) return null;
            // Each branch validates this same xs:int attribute. Invalid text still fails on the fallback.
            if (!int.TryParse(Collapse(attribute.Value), NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var value)) return null;
            return value == 0 ? Zero : value > 0 && value < Upper ? Positive : null;
        }
    }

    private NumericRecordTable? numericRecords;
    internal NativeDecimalSchema? PositiveRecordPlan => numericRecords?.Positive;
    internal NativeDecimalSchema? ZeroRecordPlan => numericRecords?.Zero;

    private static readonly Lazy<Regex> NumericRecordTest = new(static () => new Regex(
        """\A@(?<name>[A-Za-z_][A-Za-z0-9._-]*)\s*(?:=\s*0|<\s*(?<upper>[1-9][0-9]*)\s+and\s+@(?<other>[A-Za-z_][A-Za-z0-9._-]*)\s*>\s*0)\z""",
        RegexOptions.NonBacktracking | RegexOptions.CultureInvariant));

    private static NumericRecordSource? FindNumericRecords(XElement schema, XElement[] declarations,
        Dictionary<XName, XElement> definitions, string defaultForm, string attributeForm)
    {
        if (defaultForm != "unqualified" || attributeForm != "unqualified" ||
            schema.Attribute("defaultAttributes") is not null || declarations is not [var entry] ||
            definitions.Count is < 2 or > 5 || Elements(schema).Count != definitions.Count + 1 ||
            Elements(entry) is not [var owner] || owner.Name != Xs + "complexType" ||
            Elements(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var use] || use.Name != Xs + "element" || use.Attribute("type") is null ||
            !definitions.TryGetValue(ResolveTypeName(use), out var parent) ||
            Elements(parent) is not [var group, var selector] || group.Name != Xs + "sequence" ||
            selector.Name != Xs + "attribute" || selector.Attribute("type") is null || ResolveTypeName(selector) != Xs + "int" ||
            Elements(group) is not [var field] || field.Name != Xs + "element" || field.Attribute("type") is null ||
            Collapse((string?)field.Attribute("minOccurs") ?? "") != "0" ||
            !definitions.TryGetValue(ResolveTypeName(field), out var child) ||
            Elements(child) is not [var first, var second] || first.Name != Xs + "attribute" || second.Name != Xs + "attribute" ||
            first.Attribute("type") is null || ResolveTypeName(first) != Xs + "string" ||
            second.Attribute("type") is null || (ResolveTypeName(second) != Xs + "string" && ResolveTypeName(second) != Xs + "anySimpleType"))
            return null;
        return new NumericRecordSource(use, parent, child);
    }

    private static NativeDecimalSchema CompileNumericRecord(NumericRecordSource source, XElement complex,
        NativeDeclaration root, NativeNumericLimits limits, Func<XName, NativeDecimalSchema> resolve,
        Func<XElement[], ImmutableArray<NativeDeclaration>> compileUses)
    {
        ImmutableArray<NativeDeclaration> Uses(params XElement[] members)
        {
            foreach (var member in members)
            {
                Attributes(member, "name", "type");
                Require(member.Name == Xs + "attribute" && member.Attribute("type") is not null && Elements(member).Count == 0,
                    "Expected optional typed attributes.", NativeDecimalUnsupportedReason.Attributes);
            }
            return compileUses(members);
        }

        NativeDeclaration Child(XElement sequence, int minimum)
        {
            Attributes(sequence);
            var field = Single(sequence, "element");
            Attributes(field, "name", "type", "minOccurs", "maxOccurs");
            var maximum = SequenceMaximum(field, true);
            Require(Elements(field).Count == 0 && Occurs(field, "minOccurs", 1) == minimum && maximum >= 1,
                "Unexpected child record occurrence.", NativeDecimalUnsupportedReason.DeclarationShape);
            var target = resolve(ResolveTypeName(field));
            return ElementDeclaration(field, Name(field), target.Root.Type, minimum, maximum, "", target);
        }

        if (complex == source.Use.Parent!.Parent)
        {
            Attributes(complex);
            Attributes(source.Use.Parent!);
            Attributes(source.Use, "name", "type", "maxOccurs");
            var maximum = SequenceMaximum(source.Use, true);
            var fallback = resolve(ResolveTypeName(source.Use));
            var selector = fallback.AttributeUses.Single().ExpandedName;
            NativeDecimalSchema? positive = null, zero = null;
            var upper = 0;
            Require(maximum >= 1 && Elements(source.Use).Count <= 2,
                "Expected one parent particle with at most two alternatives.", NativeDecimalUnsupportedReason.DeclarationShape);
            foreach (var alternative in Elements(source.Use))
            {
                Attributes(alternative, "test", "type");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(alternative.Name == Xs + "alternative" && Elements(alternative).Count == 0 &&
                    alternative.Attribute("type") is not null && test.Length <= 256,
                    "Expected a named numeric alternative.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var match = NumericRecordTest.Value.Match(test.Trim());
                var branch = resolve(ResolveTypeName(alternative));
                Require(match.Success && match.Groups["name"].Value == selector.LocalName &&
                    ReferenceEquals(branch.Root.Type.DerivationBase, fallback.Root.Type),
                    "Expected a numeric test and direct restriction.", NativeDecimalUnsupportedReason.AssertionGrammar);
                if (match.Groups["upper"].Success)
                {
                    Require(positive is null && match.Groups["other"].Value == selector.LocalName &&
                        int.TryParse(match.Groups["upper"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out upper) &&
                        !branch.Root.Type.EmptyContent, "Expected one positive interval with required children.",
                        NativeDecimalUnsupportedReason.AssertionGrammar);
                    positive = branch;
                }
                else
                {
                    Require(zero is null && branch.Root.Type.EmptyContent,
                        "Expected one empty restriction at zero.", NativeDecimalUnsupportedReason.AssertionGrammar);
                    zero = branch;
                }
            }
            var use = ElementDeclaration(source.Use, Name(source.Use), fallback.Root.Type, 1, maximum, "", fallback);
            return new NativeDecimalSchema(root, [use], [], limits)
                { NestedProfile = true, numericRecords = new NumericRecordTable(selector, upper, positive, zero) };
        }

        Attributes(complex, "name");
        var members = Elements(complex);
        if (complex == source.Child)
        {
            var empty = new NativeType(root.Type.Name, false, root.Type.NamespaceUri) { EmptyContent = true };
            root = new NativeDeclaration(root.Name, empty, 1, 1, root.NamespaceUri);
            return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, AttributeUses = Uses(members.ToArray()) };
        }
        if (complex == source.Parent)
            return new NativeDecimalSchema(root, [Child(members[0], 0)], [], limits)
                { NestedProfile = true, AttributeUses = Uses(members[1]) };

        var content = Single(complex, "complexContent");
        Attributes(content);
        var restriction = Single(content, "restriction");
        Attributes(restriction, "base");
        var baseName = ResolveTypeName(restriction, "base");
        var basis = resolve(baseName);
        var parts = Elements(restriction);
        ImmutableArray<NativeDeclaration> children = [];
        ImmutableArray<NativeDeclaration> uses;
        if (basis.Root.Type.EmptyContent)
        {
            Require(baseName == ResolveTypeName(source.Parent.Element(Xs + "sequence")!.Element(Xs + "element")!) &&
                parts.Count == 2 && IsAnySimpleType(basis.AttributeUses[1].Type) &&
                parts[0].Attribute("type") is not null && ResolveTypeName(parts[0]) == Xs + "string" &&
                parts[1].Attribute("type") is not null && ResolveTypeName(parts[1]) == Xs + "date",
                "Child restriction requires string and date attributes.", NativeDecimalUnsupportedReason.Attributes);
            uses = Uses(parts.ToArray());
        }
        else
        {
            Require(baseName == ResolveTypeName(source.Use) && parts.Count is 1 or 2 &&
                parts[^1].Attribute("type") is not null && ResolveTypeName(parts[^1]) == Xs + "int",
                "Parent restriction must preserve the selector.", NativeDecimalUnsupportedReason.Attributes);
            uses = Uses(parts[^1]);
            if (parts.Count == 2)
            {
                Require(parts[0].Name == Xs + "sequence", "Expected a restricted sequence.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var child = Child(parts[0], 1);
                var original = basis.Children.Single();
                Require(child.ExpandedName == original.ExpandedName && child.MaxOccurs <= original.MaxOccurs &&
                    ReferenceEquals(child.Type.DerivationBase, original.Type),
                    "Required children must restrict the original particle.", NativeDecimalUnsupportedReason.ValueType);
                children = [child];
            }
        }
        Require(uses.Select(a => a.ExpandedName).SequenceEqual(basis.AttributeUses.Select(a => a.ExpandedName)),
            "Restriction must retain the original attributes.", NativeDecimalUnsupportedReason.Attributes);
        var derived = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, baseName: baseName,
            derivationBase: basis.Root.Type, isComplexRestriction: true) { EmptyContent = children.IsEmpty };
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, 1, 1, root.NamespaceUri), children, [], limits)
            { NestedProfile = true, AttributeUses = uses };
    }
}
