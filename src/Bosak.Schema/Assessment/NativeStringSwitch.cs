// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Binds ordered string alternatives to restricted children and attribute uses.
// SPECIAL NOTES        : Part of the bounded native XSD 1.1 assessment engine.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record StringSwitchSource(XElement Basis, XElement Entry);
    internal sealed record StringBranch(XName Attribute, string Value, NativeDecimalSchema Plan);
    internal ImmutableArray<StringBranch> StringBranches { get; private init; } = [];

    private static StringSwitchSource? FindStringSwitch(XElement schema)
    {
        if (schema.Name != Xs + "schema" || schema.Attribute("targetNamespace") is null ||
            schema.Attribute("defaultAttributes") is not null ||
            (string?)schema.Attribute("elementFormDefault") != "qualified" ||
            ((string?)schema.Attribute("attributeFormDefault") ?? "unqualified") != "unqualified") return null;
        var types = schema.Elements(Xs + "complexType").Take(4).ToArray();
        var globals = schema.Elements(Xs + "element").Take(3).ToArray();
        if (types.Length != 3 || globals.Length is < 1 or > 2 ||
            schema.Elements().Count() != types.Length + globals.Length ||
            globals.Count(g => g.Attribute("type") is not null) != 1 ||
            types.Count(t => NamedSequenceRestriction(t) is not null) != 2) return null;
        var basis = types.Single(t => NamedSequenceRestriction(t) is null);
        if (Elements(basis) is not [var sequence, var first, var second] || sequence.Name != Xs + "sequence" ||
            Elements(sequence).Count != 2 || first.Name != Xs + "attribute" || second.Name != Xs + "attribute")
            return null;
        var entry = globals.Single(g => g.Attribute("type") is not null);
        if (globals.FirstOrDefault(e => e != entry) is { } wrapper &&
            (Elements(wrapper) is not [var owner] || owner.Name != Xs + "complexType" ||
             Elements(owner) is not [var group] || group.Name != Xs + "sequence" ||
             Elements(group) is not [var use] || use.Name != Xs + "element" || use.Attribute("ref") is null ||
             Occurs(use, "minOccurs", 1) != 1 || (string?)use.Attribute("maxOccurs") is not (null or "1") ||
             ResolveTypeName(use, "ref") != XName.Get(Name(entry), TargetNamespace(schema, true)))) return null;
        return new StringSwitchSource(basis, entry);
    }

    private static NativeDecimalSchema CompileSwitchRestriction(XElement complex, NativeDeclaration root,
        StringSwitchSource source, NativeDecimalSchema basis, NativeType text, NativeNumericLimits limits,
        Func<XElement[], ImmutableArray<NativeDeclaration>> compileUses)
    {
        Attributes(complex, "name");
        Attributes(source.Basis, "name");
        var members = Elements(source.Basis);
        Attributes(members[0]);
        foreach (var original in Elements(members[0])) Attributes(original, "name", "type", "minOccurs");
        foreach (var use in members.Skip(1)) Attributes(use, "name", "type");
        Require(basis.Children.Length == 2 && basis.Children.All(c => c.MinOccurs == 0 && c.MaxOccurs == 1 &&
            ReferenceEquals(c.Type, text) && c.NamespaceUri == root.NamespaceUri) &&
            basis.AttributeUses.Length == 2 && basis.AttributeUses.All(a =>
                a.NamespaceUri.Length == 0 && a.MinOccurs == 0 && ReferenceEquals(a.Type, text)),
            "Expected two optional string elements and attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
        var content = Single(complex, "complexContent");
        Attributes(content);
        var restriction = Single(content, "restriction");
        Attributes(restriction, "base");
        Require(ResolveTypeName(restriction, "base") == basis.Root.ExpandedName,
            "Expected a direct switch restriction.", NativeDecimalUnsupportedReason.DeclarationShape);
        var parts = Elements(restriction);
        Require(parts is [var group, var first, var second] && group.Name == Xs + "sequence" &&
            first.Name == Xs + "attribute" && second.Name == Xs + "attribute", "Expected a sequence and two uses.");
        Attributes(parts[0]);
        var field = Single(parts[0], "element");
        Attributes(field, "name", "type");
        Require(Elements(field).Count == 0 && ResolveTypeName(field) == Xs + "string", "Expected a string child.");
        var childName = Name(field);
        Check(basis.Children.Any(c => c.Name == childName), "Restriction adds an unknown child.");
        var prohibited = Collapse((string?)parts[2].Attribute("use") ?? "") == "prohibited";
        for (var i = 1; i <= 2; i++)
        {
            var use = parts[i];
            Require(Name(use) == basis.AttributeUses[i - 1].Name && Elements(use).Count == 0,
                "Switch restrictions must retain the original attribute order.");
            if (i == 2 && prohibited) Attributes(use, "name", "use");
            else
            {
                Attributes(use, "name", "type");
                Require(ResolveTypeName(use) == Xs + "string", "Expected an unqualified string attribute.");
            }
        }
        var type = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: basis.Root.ExpandedName,
            derivationBase: basis.Root.Type, isComplexRestriction: true) { HasProhibitedLocalAttribute = prohibited };
        var particle = ElementDeclaration(field, childName, text, 1, 1, root.NamespaceUri);
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, 1, 1, root.NamespaceUri),
            [particle], [], limits)
        {
            NestedProfile = true, AttributeUses = compileUses(prohibited ? [parts[1]] : [parts[1], parts[2]])
        };
    }

    private static ImmutableArray<StringBranch> BindStringBranches(XElement entry, NativeDecimalSchema fallback,
        Func<XName, NativeDecimalSchema> resolve)
    {
        Attributes(entry, "name", "type");
        Require(fallback.AttributeUses.Length == 2, "Expected a switch base type.");
        var attribute = fallback.AttributeUses[0].ExpandedName;
        var result = ImmutableArray.CreateBuilder<StringBranch>();
        foreach (var alternative in Elements(entry))
        {
            Attributes(alternative, "test", "type");
            Require(Elements(alternative).Count == 0 && alternative.Attribute("test") is { Value.Length: <= 256 } &&
                alternative.Attribute("type") is not null, "Expected a tested string alternative.");
            var expression = alternative.Attribute("test")!.Value.Trim(' ', '\t', '\r', '\n');
            var equal = expression.IndexOf('=');
            var literal = equal < 0 ? "" : expression[(equal + 1)..].TrimStart(' ', '\t', '\r', '\n');
            Require(literal.Length >= 2 && literal[0] == '\'' && literal[^1] == '\'' &&
                !literal[1..^1].Contains('\'') && Collapse(expression[..equal]) == "@" + attribute.LocalName,
                "Expected one string equality on the selector.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var branch = resolve(ResolveTypeName(alternative));
            Require(ReferenceEquals(branch.Root.Type.DerivationBase, fallback.Root.Type),
                "Alternative must restrict the declared type.", NativeDecimalUnsupportedReason.ValueType);
            result.Add(new StringBranch(attribute, literal[1..^1], branch));
        }
        return result.ToImmutable();
    }

    private NativeDecimalSchema? SelectStringBranch(XElement element)
    {
        if (StringBranches.IsEmpty) return null;
        Require(element.Attribute(Xsi + "type") is null, "Switch overrides are outside the profile.",
            NativeDecimalUnsupportedReason.ValueType);
        foreach (var branch in StringBranches)
            if ((string?)element.Attribute(branch.Attribute) == branch.Value) return branch.Plan;
        return null;
    }
}
