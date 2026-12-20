// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Binds qualified integer selectors to restricted decimal message sequences.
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
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record MessageShape(XElement Basis, XElement Required, XElement Message, XElement? Wrapper);
    private NativeDecimalSchema? requiredMessage;
    private bool messageSeries;
    internal NativeDecimalSchema? RequiredMessagePlan => requiredMessage;

    private static MessageShape? FindDecimalMessage(XElement schema, XElement[] declarations,
        Dictionary<XName, XElement> definitions, string ns, string form, string attributeForm)
    {
        if (ns.Length == 0 || form != "qualified" || attributeForm != "qualified" ||
            definitions.Count != 2 || declarations.Length is < 1 or > 2 ||
            Elements(schema).Count != declarations.Length + 2 || schema.Attribute("defaultAttributes") is not null ||
            declarations.Count(e => e.Attribute("type") is not null) != 1) return null;
        var message = declarations.Single(e => e.Attribute("type") is not null);
        var wrapper = declarations.FirstOrDefault(e => e != message);
        foreach (var required in definitions.Values)
        {
            if (NamedSequenceRestriction(required) is not { } restriction ||
                restriction.Attribute("base") is null ||
                !definitions.TryGetValue(ResolveTypeName(restriction, "base"), out var basis) ||
                Elements(basis) is not [var sequence, var attribute] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var child] || child.Name != Xs + "element" ||
                child.Attribute("type") is null || ResolveTypeName(child) != Xs + "decimal" ||
                attribute.Name != Xs + "attribute") continue;
            return new MessageShape(basis, required, message, wrapper);
        }
        return null;
    }

    private static NativeDecimalSchema CompileMessageRestriction(MessageShape shape, NativeDeclaration root,
        NativeDecimalSchema basis, NativeNumericLimits limits)
    {
        Attributes(shape.Basis, "name");
        Attributes(shape.Required, "name");
        var content = Single(shape.Required, "complexContent");
        Attributes(content);
        var restriction = Single(content, "restriction");
        Attributes(restriction, "base");
        var sequence = Single(restriction, "sequence");
        Attributes(sequence);
        var child = Single(sequence, "element");
        Attributes(child, "name", "type", "minOccurs", "maxOccurs");
        var original = Elements(shape.Basis);
        Attributes(original[0]);
        Attributes(Single(original[0], "element"), "name", "type", "minOccurs", "maxOccurs");
        Attributes(original[1], "name", "type");
        Require(basis.Children is [{ MinOccurs: 0, MaxOccurs: 1 or int.MaxValue }] &&
            basis.AttributeUses is [{ MinOccurs: 0, Type.IsInteger: true }] &&
            basis.AttributeUses[0].NamespaceUri == root.NamespaceUri &&
            Elements(child).Count == 0 && child.Attribute("type") is not null &&
            ResolveTypeName(child) == Xs + "decimal" && Occurs(child, "minOccurs", 1) == 1,
            "Expected an optional decimal sequence and qualified integer selector.", NativeDecimalUnsupportedReason.DeclarationShape);
        var field = basis.Children[0];
        Check(Name(child) == field.Name, "The restricted decimal particle must retain its name.");
        var maximum = SequenceMaximum(child, true);
        Check(maximum >= 1 && maximum <= field.MaxOccurs, "Invalid restricted decimal maximum.");
        Require(maximum == field.MaxOccurs, "Changing the decimal maximum is outside this profile.");
        var type = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: basis.Root.ExpandedName,
            derivationBase: basis.Root.Type, isComplexRestriction: true);
        var particle = ElementDeclaration(child, field.Name, field.Type, 1, maximum, field.NamespaceUri);
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, 1, 1, root.NamespaceUri),
            [particle], [], limits) { NestedProfile = true, AttributeUses = basis.AttributeUses };
    }

    private static NativeDecimalSchema BindMessageAlternative(XElement declaration, XElement alternative,
        NativeDecimalSchema fallback, Func<XName, NativeDecimalSchema> resolve)
    {
        Attributes(declaration, "name", "type");
        Attributes(alternative, "test", "type");
        Require(Elements(alternative).Count == 0 && alternative.Attribute("type") is not null &&
            alternative.Attribute("test") is { Value.Length: <= 256 }, "Expected a tested message restriction.");
        var target = resolve(ResolveTypeName(alternative));
        var test = Collapse(alternative.Attribute("test")!.Value);
        var parts = test.Split('=');
        Require(parts.Length == 2 && parts[0].StartsWith('@') && parts[1].Trim(' ') == "1" &&
            ReferenceEquals(target.Root.Type.DerivationBase, fallback.Root.Type) &&
            fallback.AttributeUses is [var use] &&
            ResolveIdentityConstraintName(alternative, unionStep: parts[0][1..].TrimEnd(' ')) == use.ExpandedName,
            "Expected equality to one on the qualified integer attribute.", NativeDecimalUnsupportedReason.AssertionGrammar);
        return target;
    }

    private static NativeDecimalSchema CompileMessageSeries(XElement complex, NativeDeclaration root,
        NativeDecimalSchema message, NativeNumericLimits limits)
    {
        Attributes(complex.Parent!, "name");
        Attributes(complex);
        var sequence = Single(complex, "sequence");
        Attributes(sequence);
        var reference = Single(sequence, "element");
        Attributes(reference, "ref", "minOccurs", "maxOccurs");
        Require(Elements(reference).Count == 0 && reference.Attribute("ref") is not null &&
            ResolveTypeName(reference, "ref") == message.Root.ExpandedName &&
            Occurs(reference, "minOccurs", 1) == 1, "Expected a single required message reference.");
        var use = new NativeDeclaration(message.Root.Name, message.Root.Type, 1, ScopedMaximum(reference),
            message.Root.NamespaceUri, referencedDeclaration: message.Root) { Container = message };
        return new NativeDecimalSchema(root, [use], [], limits) { NestedProfile = true, messageSeries = true };
    }

    private NativeDecimalSchema? SelectMessage(XElement element)
    {
        if (requiredMessage is null) return null;
        Require(element.Attribute(Xsi + "type") is null, "Message type overrides are outside the profile.",
            NativeDecimalUnsupportedReason.ValueType);
        var value = element.Attribute(AttributeUses[0].ExpandedName);
        if (value is null) return null;
        // Both types validate the same integer. Only positive lexical representations of one select the restriction.
        var text = Collapse(value.Value).AsSpan();
        if (text.StartsWith("+")) text = text[1..];
        return text.TrimStart('0').SequenceEqual("1") ? requiredMessage : null;
    }
}
