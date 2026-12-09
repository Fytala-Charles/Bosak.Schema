// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 09 December 2026
// PURPOSE              : Bind and assess a bounded single-field root identity-constraint pair.
// SPECIAL NOTES        : Part of the native document-assessment profile.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 09-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record RootStringField(XName Selector, XName Name, bool IsAttribute);
    private sealed record RootStringIdentityPair(RootStringField Key, RootStringField Reference, bool IsKey);
    private RootStringIdentityPair? rootStringIdentityPair;

    private static void CompileRootStringIdentityPair(XElement element, XElement complex, XElement key,
        XElement reference, NativeDecimalSchema plan, string targetNamespace, HashSet<string> identityNames)
    {
        Attributes(element, "name");
        Attributes(complex);
        Attributes(key, "name", "id");
        Attributes(reference, "name", "id", "refer");
        Require(plan.extendedComplexCapacity is not null && plan.Children is [{ MaxOccurs: int.MaxValue }, { MaxOccurs: int.MaxValue }] &&
            complex.Parent?.Parent?.Attribute("xpathDefaultNamespace") is null,
            "The root string identity pair requires the bounded two-reference sequence and local XPath defaults.",
            NativeDecimalUnsupportedReason.DeclarationShape);

        var keyName = Name(key);
        Check(identityNames.Add(keyName) && identityNames.Add(Name(reference)), "Duplicate identity-constraint name.");
        Check(ResolveTypeName(reference, "refer") == XName.Get(keyName, targetNamespace),
            "Key reference must name the key or unique constraint on the root.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var constraint in new[] { key, reference })
        {
            if (constraint.Attribute("id") is not { } id) continue;
            var idValue = Collapse(id.Value);
            try { XmlConvert.VerifyNCName(idValue); }
            catch (XmlException)
            {
                throw new NativeProfileException(NativeOutcome.Invalid, "Invalid identity-constraint ID.");
            }
            Check(ids.Add(idValue), "Duplicate identity-constraint ID.");
        }

        // An unprefixed local XPath step can select no rows in a qualified sequence.
        // Match the declared local names to verify field shape even when the selector's namespace selects nothing.
        var keyField = BindRootStringField(key, plan.Children[1], plan.Children);
        var referenceField = BindRootStringField(reference, plan.Children[0], plan.Children);
        plan.rootStringIdentityPair = new(keyField, referenceField, key.Name == Xs + "key");
    }

    private static RootStringField BindRootStringField(XElement constraint, NativeDeclaration owner,
        ImmutableArray<NativeDeclaration> owners)
    {
        var members = Elements(constraint);
        Require(members is [_, _] && members[0].Name == Xs + "selector" && members[1].Name == Xs + "field",
            "The root string identity pair requires one selector and one field.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var selector = members[0];
        var field = members[1];
        var selectorName = ReadRootStringPath(selector, allowDescendant: true, out _);
        var fieldName = ReadRootStringPath(field, allowDescendant: false, out var isAttribute);
        var container = owner.Container!;
        Require(selectorName.LocalName == owner.Name &&
            owners.All(candidate => ReferenceEquals(candidate, owner) || candidate.ExpandedName != selectorName) &&
            owners.All(candidate => candidate.Container!.Children.All(child => child.ExpandedName != selectorName)),
            "The selector must select only its direct owner particle or an empty node set.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        Require(isAttribute
                ? container.AttributeUses[0].ExpandedName == fieldName
                : container.Children is [var terminal] && terminal.ExpandedName == fieldName,
            "The field must name the admitted string attribute or child.", NativeDecimalUnsupportedReason.DeclarationShape);
        return new(selectorName, fieldName, isAttribute);
    }

    private static XName ReadRootStringPath(XElement host, bool allowDescendant, out bool isAttribute)
    {
        Attributes(host, "xpath");
        Require(Elements(host).Count == 0 && host.Attribute("xpath") is { Value.Length: <= 256 },
            "Expected one bounded identity-constraint XPath step.", NativeDecimalUnsupportedReason.DeclarationShape);
        var token = Collapse(host.Attribute("xpath")!.Value);
        isAttribute = !allowDescendant && token.StartsWith('@');
        if (isAttribute) token = token[1..];
        else if (allowDescendant && token.StartsWith(".//", StringComparison.Ordinal)) token = token[3..];
        else if (token.StartsWith("./", StringComparison.Ordinal)) token = token[2..];
        if (token.Contains(':')) return ResolveIdentityConstraintName(host,
            allowDescendantSelector: allowDescendant, allowSelfStep: true);
        try { return XName.Get(XmlConvert.VerifyNCName(token)); }
        catch (Exception error) when (error is XmlException or ArgumentException)
        {
            throw new NativeProfileException(NativeOutcome.Unsupported, "Expected one identity-constraint name step.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
    }

    private void AssessRootStringIdentityPair(XElement[] nodes, CancellationToken token)
    {
        if (rootStringIdentityPair is not { } pair) return;
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var node in nodes)
        {
            token.ThrowIfCancellationRequested();
            if (node.Name != pair.Key.Selector) continue;
            var value = ReadRootStringIdentityValue(node, pair.Key);
            Check(value is not null || !pair.IsKey, "A selected key node has no field value.");
            if (value is not null) Check(keys.Add(value), "Duplicate identity-constraint value.");
        }

        foreach (var node in nodes)
        {
            token.ThrowIfCancellationRequested();
            if (node.Name != pair.Reference.Selector) continue;
            var value = ReadRootStringIdentityValue(node, pair.Reference);
            if (value is not null) Check(keys.Contains(value), "Key reference has no corresponding value.");
        }
    }

    private static string? ReadRootStringIdentityValue(XElement node, RootStringField field)
    {
        var child = field.IsAttribute ? null : node.Element(field.Name);
        Require(node.Attribute(Xsi + "type") is null && child?.Attribute(Xsi + "type") is null,
            "Instance type overrides on selected identity fields are outside the profile.",
            NativeDecimalUnsupportedReason.ValueType);
        return field.IsAttribute ? node.Attribute(field.Name)?.Value : child?.Value;
    }
}
