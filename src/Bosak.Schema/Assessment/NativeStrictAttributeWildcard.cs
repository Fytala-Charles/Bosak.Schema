// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 November 2026
// PURPOSE              : Compiles and validates bounded strict attribute wildcard constraints.
// SPECIAL NOTES        : Internal bounded strict-only wildcard profile; original global declarations retain authority.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 26-11-2026     | Enforce bounded namespace/QName exclusions and schema consistency.                         |
//                      | Charles Korthout | 0.3   | 26-11-2026     | Retain strict wildcard metadata on finite sequence owners.                               |
//                      | Charles Korthout | 0.4   | 26-11-2026     | Retain strict wildcard plans on bounded all/choice roots.                                 |
//                      | Charles Korthout | 0.5   | 26-11-2026     | Admit strict wildcard attributes on qualified finite mixed sequence owners.               |
//                      | Charles Korthout | 0.6   | 27-11-2026     | Admit bounded empty-owner lax attributes with root-only partial projection.                |
//                      | Charles Korthout | 0.7   | 27-11-2026     | Skip matched empty-owner extras without applying global validation or declarations.      |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.8 | 28-11-2026 | Retain original strict suffix source members alongside attribute tails. |
//                      | Charles Korthout | 0.9   | 03-12-2026     | Match a literal relative target namespace without normalization                         |
//                      | Charles Korthout | 0.10  | 15-12-2026     | Retain the original xml:lang attribute on qualified empty child owners.                  |
//                      | Charles Korthout | 0.11  | 15-12-2026     | Allow lax extras on recursive owners with qualified partial projection.                  |
//                      | Charles Korthout | 0.12  | 15-12-2026     | Allow a single relative namespace name on bounded enclosing interleave.                  |
//                      | Charles Korthout | 0.13  | 19-12-2026     | Recognize bounded relative tokens in positive empty-owner skip lists.                    |
//                      | Charles Korthout | 0.14  | 20-12-2026     | Preserve untyped attributes on bounded local wildcard owners.                            |
//                      | Charles Korthout | 0.15  | 23-12-2026     | Recognize supplied namespace tokens in named strict attribute exclusion lists.           |
//                      | Charles Korthout | 0.16  | 23-12-2026     | Resolve repeated element wildcard exclusions in their original namespace context.        |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed record NativeStrictAttributeWildcard(string Mode, string TargetNamespace, ImmutableHashSet<string> Namespaces)
{
    internal ImmutableHashSet<XName> DisallowedNames { get; init; } = ImmutableHashSet<XName>.Empty;
    internal bool DisallowDefined { get; init; }
    internal bool IsLax { get; init; }
    internal bool IsSkip { get; init; }
    internal bool Allows(string ns) => Mode == "##any" || (Mode == "##other" ? ns.Length != 0 && ns != TargetNamespace : Mode == "not" ? !Namespaces.Contains(ns) : Namespaces.Contains(ns));
    internal bool AllowsName(XName name, bool defined) => Allows(name.NamespaceName) && !DisallowedNames.Contains(name) && !(DisallowDefined && defined);
}

internal sealed partial class NativeDecimalSchema
{
    private static (XElement[] Uses, NativeStrictAttributeWildcard? Wildcard, XElement[] Assertions) CompileContentWildcardTail(XElement complex, string targetNamespace)
    {
        var members = StrictSuffixContentMembers(complex);
        var uses = members.Skip(1).TakeWhile(IsAttributeUseMember).ToArray();
        var rest = members.Skip(1 + uses.Length).ToArray();
        var source = rest.FirstOrDefault()?.Name == Xs + "anyAttribute" ? rest[0] : null;
        var assertions = rest.Skip(source is null ? 0 : 1).ToArray();
        if (source is not null)
            Require((members[0].Name == Xs + "sequence" || members[0].Name == Xs + "all" || members[0].Name == Xs + "choice") && Elements(members[0]).Count != 0 && (!ReadMixedContent(complex) || members[0].Name == Xs + "sequence") && assertions.Length == 0,
                "Wildcard requires a supported direct nonempty compositor without assertions.", NativeDecimalUnsupportedReason.DeclarationShape);
        return (uses, source is null ? null : CompileStrictAttributeWildcard(source, targetNamespace), assertions);
    }

    private static bool IsImportedAttributeExclusion(XElement source, string token) =>
        source.Name == Xs + "anyAttribute" && source.Parent is { } type && type.Name == Xs + "complexType" &&
        type.Parent is { } schema && schema.Name == Xs + "schema" &&
        Elements(type) is [var wildcard] && wildcard == source && IsAttributeImportNamespace(token) &&
        schema.Elements(Xs + "attribute").Select(a => a.Annotation<NativeImportedTypeNamespace>()?.NamespaceUri)
            .OfType<string>().Distinct(StringComparer.Ordinal).ToArray() is [var first, var second] &&
        (first == token || second == token);

    private static NativeStrictAttributeWildcard CompileStrictAttributeWildcard(XElement source, string targetNamespace, bool allowLax = false,
        bool allowRelativeName = false, bool allowRelativeSkipList = false, bool repeatedElement = false)
    {
        if (repeatedElement)
            Attributes(source, "notNamespace", "notQName", "processContents", "minOccurs", "maxOccurs");
        else
            Attributes(source, "namespace", "notNamespace", "notQName", "processContents");
        Require(Elements(source).Count == 0, "Wildcard children are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        var process = Collapse((string?)source.Attribute("processContents") ?? "strict");
        Require(process == "strict" || allowLax && (process is "lax" or "skip"), "Wildcard process mode is outside this owner profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        Check(source.Attribute("namespace") is null || source.Attribute("notNamespace") is null, "namespace and notNamespace cannot coexist.");
        var negative = source.Attribute("notNamespace") is not null;
        var text = Collapse((string?)source.Attribute(negative ? "notNamespace" : "namespace") ?? "##any");
        var tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (negative) Check(tokens.Length != 0, "A negative namespace set must not be empty.");
        Require(tokens.Length is >= 1 and <= 8 && tokens.All(t => t.Length <= 256), "Attribute wildcard namespace capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (!negative && (text is "##any" or "##other")) return CompleteStrictNameExclusions(source, new(text, targetNamespace, ImmutableHashSet<string>.Empty) { IsLax = process == "lax", IsSkip = process == "skip" });
        var relativeNames = repeatedElement || allowRelativeName && tokens.Length == 1 ||
            allowRelativeSkipList && process == "skip" && !negative && source.Attribute("notQName") is null;
        var namespaces = ImmutableHashSet.CreateBuilder<string>(StringComparer.Ordinal);
        foreach (var token in tokens)
        {
            if (token == "##targetNamespace") namespaces.Add(targetNamespace);
            else if (token == "##local") namespaces.Add("");
            else
            {
                Require(!token.StartsWith("##", StringComparison.Ordinal) &&
                    (token == targetNamespace || Uri.TryCreate(token, UriKind.Absolute, out _) ||
                        negative && process == "strict" && IsImportedAttributeExclusion(source, token) ||
                        relativeNames && char.IsAsciiLetter(token[0]) &&
                        token.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')),
                    "Namespace token is outside the bounded wildcard profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                namespaces.Add(token);
            }
        }
        return CompleteStrictNameExclusions(source, new(negative ? "not" : "enumeration", targetNamespace, namespaces.ToImmutable()) { IsLax = process == "lax", IsSkip = process == "skip" });
    }

    private static NativeStrictAttributeWildcard CompleteStrictNameExclusions(XElement source, NativeStrictAttributeWildcard wildcard)
    {
        var tokens = Collapse((string?)source.Attribute("notQName") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Require(tokens.Length <= 8 && tokens.All(t => t.Length <= 256), "Attribute wildcard QName capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var names = ImmutableHashSet.CreateBuilder<XName>();
        var defined = false;
        foreach (var token in tokens)
        {
            if (token == "##defined") { defined = true; continue; }
            var parts = token.Split(':');
            Check(parts.Length is 1 or 2 && parts.All(p => p.Length != 0), "Invalid excluded QName.");
            try { foreach (var part in parts) XmlConvert.VerifyNCName(part); }
            catch (XmlException) { throw new NativeProfileException(NativeOutcome.Invalid, "Invalid excluded QName."); }
            var ns = parts.Length == 1 ? source.GetDefaultNamespace().NamespaceName : source.GetNamespaceOfPrefix(parts[0])?.NamespaceName;
            Check(ns is not null, "Unbound excluded QName prefix.");
            Check(wildcard.Allows(ns!), "Excluded QName namespace must be allowed by the wildcard.");
            names.Add(XName.Get(parts[^1], ns!));
        }
        return wildcard with { DisallowedNames = names.ToImmutable(), DisallowDefined = defined };
    }

    private bool childAttributeWildcards;

    private static bool IsWildcardChildGroup(XElement group)
    {
        if (group.Name != Xs + "sequence" && group.Name != Xs + "choice") return false;
        var branches = Elements(group);
        if (group.Name == Xs + "sequence" ? branches.Count != 1 : branches.Count is < 2 or > 8) return false;
        return branches.All(child => child.Name == Xs + "element" && child.Attribute("name") is not null &&
            child.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "form") &&
            Elements(child) is [var type] && type.Name == Xs + "complexType" &&
            type.Attributes().All(a => a.IsNamespaceDeclaration) &&
            Elements(type) is [var wildcard] && wildcard.Name == Xs + "anyAttribute");
    }

    private static XElement? WildcardChildGroup(XElement schema)
    {
        if (schema.Elements().Any(e => e.Name != Xs + "attribute" && e.Name != Xs + "element") ||
            schema.Elements(Xs + "element").ToArray() is not [var root] ||
            root.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
            Elements(root) is not [var type] || type.Name != Xs + "complexType" ||
            type.Attributes().Any(a => !a.IsNamespaceDeclaration) || Elements(type) is not [var group] ||
            !IsWildcardChildGroup(group)) return null;
        return group;
    }

    private void ProjectPartialWildcardRoot(XElement root, ImmutableArray<NativeElementState>.Builder states,
        ImmutableArray<NativeElementState>.Builder attributes)
    {
        if ((childAttributeWildcards || xmlLanguageSequence) && attributes.Any(a => a.Declaration is null))
        {
            var text = childAttributeWildcards ? root.Value : states[0].StringValue;
            Require(!childAttributeWildcards || text!.Length <= maxStringCharacters, "Partial root string capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            states[0] = states[0] with
            {
                StringValue = text,
                EffectiveType = NamedTypes.Single(t => t.IsAnyType),
                ActualAtomicType = UntypedAtomicType!
            };
        }
    }

    private void AssessStrictAttributeExtras(XElement element, NativeDecimalSchema plan,
        ImmutableArray<NativeElementState>.Builder attributes, ImmutableArray<int> path, int ownerIndex,
        CancellationToken token, NativePatternBudget patternBudget)
    {
        var extras = element.Attributes().Where(a => !IsAdmittedInstanceAttribute(a) && !plan.AttributeUses.Any(u => u.ExpandedName == a.Name)).ToArray();
        foreach (var attribute in extras)
        {
            token.ThrowIfCancellationRequested();
            var defined = GlobalAttributeDeclarations.Any(d => d.ExpandedName == attribute.Name);
            Check(plan.AttributeWildcard is { } wildcard && wildcard.AllowsName(attribute.Name, defined), "Attribute does not match the strict wildcard.");
            if (plan.AttributeWildcard!.IsSkip || !defined && plan.AttributeWildcard.IsLax)
            {
                Require(recursiveIdGroup || path.IsEmpty && ownerIndex == 0 ||
                    path.Length == 1 && (childAttributeWildcards || xmlLanguageSequence && attribute.Name == XmlLanguage), "Unvalidated attribute beneath a strict ancestor awaits projection.", NativeDecimalUnsupportedReason.DeclarationShape);
                Require(attribute.Value.Length <= maxStringCharacters!.Value, "Lax attribute string capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                attributes.Add(new NativeElementState(null, null, StringValue: attribute.Value) { EffectiveType = LaxAttributeType!, ActualAtomicType = UntypedAtomicType!, OriginalName = attribute.Name, OwnerElementPath = path, OwnerElementIndex = ownerIndex });
            }
            else Check(defined, "Strict wildcard attribute has no global declaration.");
        }
        if (plan.AttributeWildcard?.IsSkip == true) return;
        foreach (var declaration in GlobalAttributeDeclarations)
        {
            token.ThrowIfCancellationRequested();
            if (extras.FirstOrDefault(a => a.Name == declaration.ExpandedName) is { } attribute)
                attributes.Add(AssessAttributeValue(attribute.Value, declaration, patternBudget, element) with { OwnerElementPath = path, OwnerElementIndex = ownerIndex });
        }
    }
}
