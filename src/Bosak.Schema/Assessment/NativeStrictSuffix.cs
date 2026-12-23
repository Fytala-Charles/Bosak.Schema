// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Validates bounded strict suffixes against original global scalar declarations.
// SPECIAL NOTES        : Internal bounded open-content plan; no full wildcard component or PSVI claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.4   | 02-12-2026     | Assess bounded explicit lax suffixes on empty sequences                                  |
//                      | Charles Korthout | 0.3   | 02-12-2026     | Admit explicit closed content on bounded sequences                                       |
//                      | Charles Korthout | 0.2   | 28-11-2026     | Refuse excluded instance type before declaration lookup                                  |
//                      | Charles Korthout | 0.1   | 28-11-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.5   | 02-12-2026     | Validate explicitly shadowed schema default open content                                 |
//                      | Charles Korthout | 0.6   | 02-12-2026     | Resolve appliesToEmpty for a bare empty sequence                                        |
//                      | Charles Korthout | 0.8   | 02-12-2026     | Share bounded wildcard child assessment with interleave                                |
//                      | Charles Korthout | 0.9   | 02-12-2026     | Reuse lax interleave wildcard compilation on named empty owners                        |
//                      | Charles Korthout | 0.10  | 03-12-2026     | Compile optional lax element wildcard particles                                         |
//                      | Charles Korthout | 0.7   | 02-12-2026     | Inherit the schema suffix on a bare mixed sequence                                     |
//                      | Charles Korthout | 0.8   | 06-12-2026     | Bind and project a required local skip particle.                                         |
//                      | Charles Korthout | 0.11  | 08-12-2026     | Resolve bounded source-document defaults before flattening includes.                      |
//                      | Charles Korthout | 0.12  | 08-12-2026     | Recognize overrides before a schema default suffix.                                     |
//                      | Charles Korthout | 0.13  | 08-12-2026     | Project a source default onto a bare empty complex-content restriction.                  |
//                      | Charles Korthout | 0.14  | 08-12-2026     | Share named empty interleave compilation with the original redefine base.               |
//                      | Charles Korthout | 0.15  | 09-12-2026     | Refuse wildcard lookup beyond the projected foreign declaration.                          |
//                      | Charles Korthout | 0.16  | 12-12-2026     | Project a source document lax suffix onto its sole inline all owner.                     |
//                      | Charles Korthout | 0.17  | 12-12-2026     | Project bounded source-default lax interleave onto inline sequences.                     |
//                      | Charles Korthout | 0.18  | 12-12-2026     | Keep sole inline date simple content closed under a lax schema suffix.                   |
//                      | Charles Korthout | 0.19 | 13-12-2026     | Bind one explicit QName exclusion on the qualified lax interleave owner.                 |
//                      | Charles Korthout | 0.20  | 13-12-2026     | Project document interleave onto a singleton sequence with a closed named empty child.    |
//                      | Charles Korthout | 0.21  | 13-12-2026     | Assess bounded skip suffix leaves before global declaration lookup.                       |
//                      | Charles Korthout | 0.22  | 14-12-2026     | Project named skip interleave and bind sibling exclusions to eligible particle names.    |
//                      | Charles Korthout | 0.23  | 15-12-2026     | Project interleave onto the enclosing type while preserving a strict integer suffix.     |
//                      | Charles Korthout | 0.24  | 15-12-2026     | Project default suffixes independently on enclosing and unordered integer groups.        |
//                      | Charles Korthout | 0.25  | 15-12-2026     | Retain skipped descendants and check expanded name exclusions on required wildcards.     |
//                      | Charles Korthout | 0.26  | 15-12-2026     | Apply the default suffix inside all derivations and on their enclosing sequence.         |
//                      | Charles Korthout | 0.27  | 16-12-2026     | Respect explicit open content on the base and empty extension.                          |
//                      | Charles Korthout | 0.28  | 19-12-2026     | Share the sibling exclusion set and compile bounded skip particles.                      |
//                      | Charles Korthout | 0.29  | 19-12-2026     | Resolve global numeric declarations and local integer types in lax tails.               |
//                      | Charles Korthout | 0.30  | 23-12-2026     | Compile a required repeating lax particle with explicit namespace and name exclusions.  |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Bosak.Schema;
internal sealed partial class NativeDecimalSchema
{
    private sealed record NativeSuffixOpenContent(NativeStrictAttributeWildcard NamespaceConstraint);
    private NativeSuffixOpenContent? StrictSuffix { get; set; }
    private static List<XElement> StrictSuffixContentMembers(XElement complex) => Elements(complex).Where(e => e.Name != Xs + "openContent").ToList();
    private bool nestedIntegerGroups;

    private static bool IsIntegerAllGroup(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        StrictSuffixContentMembers(type) is [var all] && all.Name == Xs + "all" &&
        all.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(all).Count > 0 &&
        Elements(all).All(IsRequiredIntegerMember);

    private static bool IsRequiredIntegerMember(XElement member) =>
        member.Name == Xs + "element" && member.Attribute("type") is not null &&
        ResolveTypeName(member) == Xs + "integer" && Elements(member).Count == 0 &&
        member.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type" || a.Name == "form");

    private static XElement? IntegerAllDerivation(XElement type)
    {
        if (type.Name != Xs + "complexType" || type.Attribute("name") is null ||
            Elements(type) is not [var content] || content.Name != Xs + "complexContent" ||
            Elements(content) is not [var step] || step.Name != Xs + "restriction" && step.Name != Xs + "extension" ||
            step.Attribute("base") is null || StrictSuffixContentMembers(step) is not [var group] ||
            group.Name != Xs + "all" || group.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            Elements(group).Count == 0 || !Elements(group).All(IsRequiredIntegerMember)) return null;
        return step;
    }

    private static XElement? FindIntegerGroupOwner(List<XElement> members)
    {
        var components = members.Where(m => m.Name != Xs + "defaultOpenContent").ToArray();
        if (components.Length is < 2 or > 3 ||
            components.Where(m => m.Name == Xs + "element").ToArray() is not [var root] ||
            Elements(root) is not [var owner] || owner.Name != Xs + "complexType" ||
            owner.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            owner.Element(Xs + "openContent") is { } outer && Collapse((string?)outer.Attribute("mode") ?? "") != "suffix" ||
            Elements(owner).Count > 2 || StrictSuffixContentMembers(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence).Count == 0 || !Elements(sequence).All(child =>
                child.Name == Xs + "element" && child.Attribute("type") is not null && Elements(child).Count == 0 &&
                child.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type" || a.Name == "form")))
            return null;

        if (components.Length == 3 && Elements(sequence) is [var use] &&
            (members[0].Name == Xs + "defaultOpenContent" || owner.Element(Xs + "openContent") is not null) &&
            components.FirstOrDefault(IsIntegerAllGroup) is { } basis &&
            components.FirstOrDefault(type => IntegerAllDerivation(type) is not null) is { } derived &&
            basis.Element(Xs + "openContent") is not null && derived.Parent is { } schema)
        {
            var ns = (string?)schema.Attribute("targetNamespace") ?? "";
            return ResolveTypeName(IntegerAllDerivation(derived)!, "base") == XName.Get(Name(basis), ns) &&
                ResolveTypeName(use) == XName.Get(Name(derived), ns) ? owner : null;
        }

        return components.All(type => type == root || IsIntegerAllGroup(type) ||
            IsStrictIntegerSuffix(type) && Elements(type.Element(Xs + "sequence")!).All(IsRequiredIntegerMember))
            ? owner : null;
    }

    private static void ProjectIntegerGroupSuffix(XElement component, XElement declaration)
    {
        var owner = component.Name == Xs + "element" ? component.Element(Xs + "complexType")! :
            IntegerAllDerivation(component) ?? component;
        if (owner.Element(Xs + "openContent") is null) ProjectSuffix(owner, declaration);
    }

    private static bool HasClosedEmptyExtension(XElement owner) =>
        owner.Name == Xs + "complexType" && Elements(owner) is [var content] &&
        content.Name == Xs + "complexContent" && Elements(content) is [var extension] &&
        extension.Name == Xs + "extension" && Elements(extension) is [var open, var sequence] &&
        open.Name == Xs + "openContent" && Collapse((string?)open.Attribute("mode") ?? "") == "none" &&
        sequence.Name == Xs + "sequence" && Elements(sequence).Count == 0;

    private static void PrepareDefaultOpenContent(List<XElement> globals, string targetNamespace)
    {
        if (globals.Count < 2 || globals[0].Name != Xs + "defaultOpenContent") return;

        if (FindSkipSequenceOwner(globals, targetNamespace) is { } sequenceOwner)
        {
            var declaration = globals[0];
            ProjectSequenceInterleaveDefault(sequenceOwner, declaration);
            declaration.Remove();
            globals.RemoveAt(0);
            return;
        }

        var emptyOwner = FindDefaultOpenContentEmptyOwner(globals);
        var allOwner = globals.Count == 2 ? FindInlineDefaultAllOwner(globals[1]) : null;
        var schemaDefault = globals[0];
        var mode = Collapse((string?)schemaDefault.Attribute("mode") ?? "interleave");
        var interleaveOwner = mode == "interleave"
            ? FindInterleaveDefaultOwner(globals, targetNamespace) : null;
        var closedDateOwner = mode == "suffix" && globals.Count == 2 && FindInlineDateAttribute(globals[1]) is not null;
        var integerGroups = mode == "suffix" && FindIntegerGroupOwner(globals) is not null;
        var explicitExtension = mode == "suffix" && globals.Count == 4 &&
            globals.Count(HasClosedEmptyExtension) == 1 &&
            globals.Count(e => e.Name == Xs + "complexType" && e.Element(Xs + "openContent") is not null) == 1 &&
            globals.Count(e => e.Name == Xs + "element" && e.Attribute("type") is not null && Elements(e).Count == 0) == 1;
        if (!explicitExtension && !integerGroups && emptyOwner is null && allOwner is null && interleaveOwner is null && !closedDateOwner &&
            globals.Skip(1).Any(e => e.Name != Xs + "element" ||
            e.Element(Xs + "complexType")?.Element(Xs + "openContent") is null))
            return;

        Attributes(schemaDefault, "mode", "appliesToEmpty");
        Check(mode is "interleave" or "suffix", "Invalid default open content mode.");
        var appliesToEmpty = Collapse((string?)schemaDefault.Attribute("appliesToEmpty") ?? "false");
        Check(appliesToEmpty is "true" or "false" or "1" or "0", "Invalid appliesToEmpty value.");
        var children = Elements(schemaDefault);
        Check(children.Count == 1 && children[0].Name == Xs + "any", "Default open content requires one wildcard.");
        var wildcard = children[0];
        Attributes(wildcard, "namespace", "processContents");
        var constraint = CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true,
            allowRelativeName: interleaveOwner is not null && globals.Any(IsStrictIntegerSuffix));
        if (explicitExtension)
        {
            Require(constraint.IsLax, "Only a lax default suffix is supported with explicit extensions.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            schemaDefault.Remove();
        }
        if (integerGroups)
        {
            Require(constraint.IsLax && constraint.Mode == "##any",
                "Nested integer groups require an unrestricted lax default suffix.", NativeDecimalUnsupportedReason.DeclarationShape);
            foreach (var component in globals.Skip(1)) ProjectIntegerGroupSuffix(component, schemaDefault);
            schemaDefault.Remove();
        }
        if (emptyOwner is not null)
        {
            Require(mode == "suffix" && !constraint.IsSkip, "Empty owner requires a strict or lax schema suffix.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            if (appliesToEmpty is "true" or "1" || ReadMixedContent(emptyOwner))
                emptyOwner.AddAnnotation(new NativeSuffixOpenContent(constraint));
        }
        if (allOwner is not null)
        {
            Require(mode == "suffix" && constraint.IsLax, "Inline all requires a lax schema suffix.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            ProjectSuffix(allOwner, schemaDefault);
        }
        if (interleaveOwner is not null)
        {
            Require(constraint.IsLax || interleaveOwner.Element(Xs + "openContent") is not null,
                "Inline sequence requires a lax interleave default.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (constraint.IsLax)
            {
                ProjectSequenceInterleaveDefault(interleaveOwner, schemaDefault);
                schemaDefault.Remove();
            }
        }
        if (closedDateOwner)
        {
            Require(constraint.IsLax && Elements(wildcard).Count == 0,
                "Inline date simple content requires a bare lax schema suffix.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            schemaDefault.Remove();
        }
        globals.RemoveAt(0);
    }

    private static XElement? FindSkipSequenceOwner(List<XElement> members, string targetNamespace)
    {
        if (targetNamespace.Length != 0 || members.Count < 3 ||
            members[0].Name != Xs + "defaultOpenContent" ||
            members.Skip(1).Count(item => item.Name == Xs + "complexType") != 1 ||
            members.Skip(1).Any(item => item.Name != Xs + "complexType" &&
                (item.Name != Xs + "element" || Elements(item).Count != 0)))
            return null;

        var owner = members.Single(item => item.Name == Xs + "complexType");
        var declaration = members[0];
        if (Elements(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence).Count == 0 ||
            Collapse((string?)declaration.Attribute("mode") ?? "interleave") != "interleave" ||
            Collapse((string?)declaration.Attribute("appliesToEmpty") ?? "false") is not ("false" or "0") ||
            Elements(declaration) is not [var wildcard] || wildcard.Name != Xs + "any" ||
            Collapse((string?)wildcard.Attribute("processContents") ?? "") != "skip")
            return null;

        Attributes(declaration, "mode", "appliesToEmpty");
        return owner;
    }

    private static NativeStrictAttributeWildcard CompileSkipInterleave(XElement openContent,
        ImmutableArray<NativeDeclaration> children, NativeType stringType)
    {
        Attributes(openContent, "mode");
        var source = Single(openContent, "any");
        Attributes(source, "namespace", "processContents", "notQName");
        var wildcard = new XElement(source);
        var exclusion = wildcard.Attribute("notQName");
        Require(exclusion is null || Collapse(exclusion.Value) == "##definedSibling",
            "Skip interleave allows only the sibling exclusion.", NativeDecimalUnsupportedReason.DeclarationShape);
        exclusion?.Remove();
        var constraint = CompileStrictAttributeWildcard(wildcard, "", allowLax: true);
        var names = SiblingNames(children, stringType);
        Require(constraint.IsSkip && (exclusion is not null || names.All(name => !constraint.Allows(name.NamespaceName))),
            "Skip interleave must exclude all particle names.", NativeDecimalUnsupportedReason.DeclarationShape);
        return exclusion is null ? constraint : constraint with { DisallowedNames = names.ToImmutableHashSet() };
    }

    private static HashSet<XName> SiblingNames(ImmutableArray<NativeDeclaration> children, NativeType stringType)
    {
        var names = new HashSet<XName>();
        foreach (var child in children)
        {
            Require(child.MaxOccurs == 1 && child.Container is null && child.LocalTypeAlternatives.IsEmpty &&
                ReferenceEquals(child.Type, stringType) &&
                child.SubstitutionMembers.Values.All(member => ReferenceEquals(member.Type, stringType)),
                "Sibling exclusions require singleton string particles.", NativeDecimalUnsupportedReason.DeclarationShape);
            // CompileParticles has already checked that these expanded names are unique.
            names.Add(child.ExpandedName);
            names.UnionWith(child.SubstitutionMembers.Keys);
        }
        return names;
    }

    private NativeStrictAttributeWildcard? localLaxTail;

    private static bool HasLocalLaxTail(XElement complex) =>
        complex.Name == Xs + "complexType" && complex.Attribute("name") is not null &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var first, var second, var wildcard] &&
        first.Name == Xs + "element" && second.Name == Xs + "element" &&
        wildcard.Name == Xs + "any" && Collapse((string?)wildcard.Attribute("namespace") ?? "") == "##local" &&
        Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax" &&
        first.Attribute("type") is not null && second.Attribute("type") is not null &&
        ResolveTypeName(first) == Xs + "integer" && ResolveTypeName(second) == Xs + "integer";

    private void AssessLocalLaxTail(XElement node, NativeDecimalSchema plan, NativeStrictAttributeWildcard wildcard,
        ImmutableArray<NativeElementState>.Builder states, NativePatternBudget budget, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Check(wildcard.AllowsName(node.Name, false), "Expected a local wildcard child.");
        Require(node.Attribute(Xsi + "type") is null, "Wildcard instance type is outside this profile.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var local = plan.Children.FirstOrDefault(child => child.ExpandedName == node.Name);
        if (local is not null)
        {
            if (!roots.TryGetValue(node.Name, out var global))
            {
                // A wildcard supplies no declaration. The local type still governs the value.
                InstanceAttributes(node);
                Check(!node.HasElements, "Integer wildcard child cannot contain elements.");
                states.Add(AssessElementScalar(node, local, budget) with
                    { Declaration = null, OriginalName = node.Name, EffectiveType = local.Type });
                return;
            }
            // All local particles are integers. A global decimal is a base type, even for lexical "93".
            Check(global.Root.Type.IsInteger, "The governing type must be substitutable for the local integer.");
        }
        AssessOpenContentChild(node, wildcard, states, budget, token);
    }

    private (NativeStrictAttributeWildcard Constraint, int Maximum)? siblingWildcard;

    private static bool HasSiblingWildcard(XElement complex) =>
        complex.Name == Xs + "complexType" && complex.Attribute("name") is not null &&
        Elements(complex) is [var group] && (group.Name == Xs + "sequence" || group.Name == Xs + "all") &&
        Elements(group) is [_, _, _, var wildcard] && wildcard.Name == Xs + "any" &&
        Collapse((string?)wildcard.Attribute("notQName") ?? "") == "##definedSibling" &&
        Collapse((string?)wildcard.Attribute("processContents") ?? "") == "skip";

    private static (NativeStrictAttributeWildcard Constraint, int Maximum) CompileSiblingWildcard(
        XElement wildcard, ImmutableArray<NativeDeclaration> children, NativeType stringType, int minimum)
    {
        Attributes(wildcard, "notQName", "processContents", "minOccurs", "maxOccurs");
        var maximum = SequenceMaximum(wildcard, allowExtended: true);
        Require(Elements(wildcard).Count == 0 && Occurs(wildcard, "minOccurs", 1) == minimum &&
            (maximum is >= 1 and <= ScalarSequenceOccurrenceLimit || (string?)wildcard.Attribute("maxOccurs") == "unbounded") &&
            children.All(child => child.MinOccurs == minimum && !child.IsNillable && child.ValueConstraint is null),
            "Sibling wildcard requires matching minima and singleton string members.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var constraint = new NativeStrictAttributeWildcard("##any", "", ImmutableHashSet<string>.Empty)
        {
            IsSkip = true,
            DisallowedNames = SiblingNames(children, stringType).ToImmutableHashSet()
        };
        return (constraint, maximum);
    }

    private static XElement? FindInlineInterleaveDefaultOwner(XElement component)
    {
        if (component.Name != Xs + "element" ||
            Elements(component) is not [var owner] || owner.Name != Xs + "complexType" ||
            owner.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration))
            return null;

        var members = Elements(owner);
        var sequence = members switch
        {
            [var closed] => closed,
            [var open, var content] when open.Name == Xs + "openContent" => content,
            _ => null
        };
        return sequence?.Name == Xs + "sequence" && Elements(sequence).Count != 0 ? owner : null;
    }

    private static bool IsStrictIntegerSuffix(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        Elements(type) is [var open, var sequence] && open.Name == Xs + "openContent" &&
        Collapse((string?)open.Attribute("mode") ?? "") == "suffix" &&
        Elements(open) is [var any] && any.Name == Xs + "any" &&
        Collapse((string?)any.Attribute("processContents") ?? "strict") == "strict" &&
        sequence.Name == Xs + "sequence" && Elements(sequence).Count != 0 &&
        Elements(sequence).All(child => child.Name == Xs + "element" && child.Attribute("type") is not null &&
            ResolveTypeName(child) == Xs + "integer");

    private static XElement? FindInterleaveDefaultOwner(List<XElement> members, string targetNamespace)
    {
        if (members is [_, var soleElement])
            return FindInlineInterleaveDefaultOwner(soleElement);
        if (members is not [var declaration, var first, var second] ||
            Collapse((string?)declaration.Attribute("appliesToEmpty") ?? "false") is not ("false" or "0"))
            return null;

        var named = first.Name == Xs + "complexType" ? first : second;
        var component = named == first ? second : first;
        if (!(IsBareNamedEmptyInterleaveType(named) || IsStrictIntegerSuffix(named)) ||
            FindInlineInterleaveDefaultOwner(component) is not { } owner ||
            Elements(owner.Element(Xs + "sequence")!) is not [var child] ||
            child.Name != Xs + "element" || child.Attribute("type") is null ||
            ResolveTypeName(child) != XName.Get(Name(named), targetNamespace))
            return null;

        return owner;
    }

    private static bool IsBareNamedEmptyInterleaveType(XElement component) =>
        component.Name == Xs + "complexType" && component.Attribute("name") is not null &&
        Elements(component).Count == 0 &&
        component.Attributes().All(attribute => attribute.IsNamespaceDeclaration || attribute.Name == "name");

    private static void ProjectSequenceInterleaveDefault(XElement owner, XElement declaration)
    {
        if (owner.Element(Xs + "openContent") is not null) return;
        var wildcard = Single(declaration, "any");
        Require(Elements(wildcard).Count == 0, "Default interleave requires a bare wildcard.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        owner.AddFirst(new XElement(Xs + "openContent",
            new XAttribute("mode", "interleave"), new XElement(wildcard)));
    }

    private static XElement? FindInlineDefaultAllOwner(XElement component)
    {
        if (component.Name != Xs + "element" ||
            Elements(component) is not [var owner] || owner.Name != Xs + "complexType" ||
            owner.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration) ||
            Elements(owner) is not [var particle] || particle.Name != Xs + "all")
            return null;
        return owner;
    }

    private static void ProjectSuffix(XElement owner, XElement declaration) =>
        owner.AddFirst(new XElement(Xs + "openContent",
            new XAttribute("mode", "suffix"), new XElement(declaration.Element(Xs + "any")!)));

    private static XElement? ReadCatalogDefaultOpenContent(List<XElement> members, string targetNamespace, bool projected)
    {
        var defaults = members.Where(member => member.Name == Xs + "defaultOpenContent").ToArray();
        if (defaults.Length == 0) return null;
        Require(!projected, "Projected catalog sources cannot declare a default suffix.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        Check(defaults.Length == 1, "Only one default open content declaration is allowed per schema document.");
        var declaration = defaults[0];
        Require(members.TakeWhile(member => member != declaration).All(member =>
            member.Name == Xs + "include" || member.Name == Xs + "redefine" || member.Name == Xs + "override"),
            "The catalog default suffix must precede global declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(declaration, "mode", "appliesToEmpty");
        var mode = Collapse((string?)declaration.Attribute("mode") ?? "interleave");
        Check(mode is "interleave" or "suffix", "Invalid default open content mode.");
        var appliesToEmpty = Collapse((string?)declaration.Attribute("appliesToEmpty") ?? "false");
        Check(appliesToEmpty is "true" or "false" or "1" or "0", "Invalid appliesToEmpty value.");
        if (FindSkipSequenceOwner(members, targetNamespace) is not null) return declaration;
        var wildcard = Single(declaration, "any");
        Attributes(wildcard, "namespace", "processContents");
        var inlineInterleave = mode == "interleave" && members[0] == declaration &&
            FindInterleaveDefaultOwner(members, targetNamespace) is not null;
        Require((mode == "suffix" || inlineInterleave) &&
            CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true,
                allowRelativeName: inlineInterleave && members.Any(IsStrictIntegerSuffix)).IsLax,
            "Catalog default open content requires a lax suffix.", NativeDecimalUnsupportedReason.DeclarationShape);
        return declaration;
    }

    private static XElement? ReadEmptyComplexContentRestriction(XElement owner)
    {
        if (owner.Attribute("name") is null ||
            Elements(owner) is not [var content] || content.Name != Xs + "complexContent" ||
            Elements(content) is not [var restriction] || restriction.Name != Xs + "restriction" ||
            restriction.Element(Xs + "sequence") is not { } sequence || Elements(sequence).Count != 0)
            return null;

        var members = Elements(restriction);
        return members is [var first] && first == sequence ||
            members is [var open, var following] && open.Name == Xs + "openContent" && following == sequence
            ? restriction : null;
    }

    private static void ProjectCatalogDefaultOpenContent(XElement component, XElement declaration)
    {
        if (Collapse((string?)declaration.Attribute("mode") ?? "interleave") == "interleave")
        {
            if (Collapse((string?)Single(declaration, "any").Attribute("processContents") ?? "") == "skip")
            {
                if (component.Name == Xs + "complexType") ProjectSequenceInterleaveDefault(component, declaration);
                return;
            }
            // Admission already checked that the source default does not apply to this empty type.
            if (IsBareNamedEmptyInterleaveType(component) || IsStrictIntegerSuffix(component)) return;

            var owner = FindInlineInterleaveDefaultOwner(component);
            Require(owner is not null, "Catalog default interleave requires an inline sequence.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            ProjectSequenceInterleaveDefault(owner!, declaration);
            return;
        }

        if (declaration.Parent is { } document && FindIntegerGroupOwner(Elements(document)) is not null)
        {
            ProjectIntegerGroupSuffix(component, declaration);
            return;
        }

        if (declaration.Parent is { } source && Elements(source).Count == 2 &&
            FindInlineDefaultAllOwner(component) is { } allOwner)
        {
            ProjectSuffix(allOwner, declaration);
            return;
        }

        foreach (var owner in component.DescendantsAndSelf(Xs + "complexType"))
        {
            if (owner.Element(Xs + "openContent") is not null ||
                Elements(owner) is [var content] && content.Name == Xs + "simpleContent")
                continue;

            if (owner == component && HasClosedEmptyExtension(owner)) continue;
            if (owner == component && ReadEmptyComplexContentRestriction(owner) is { } restriction)
            {
                if (restriction.Element(Xs + "openContent") is null &&
                    Collapse((string?)declaration.Attribute("appliesToEmpty") ?? "false") is "true" or "1")
                    ProjectSuffix(restriction, declaration);
                continue;
            }

            Require(Elements(owner) is [var particle] && particle.Name == Xs + "sequence",
                "Catalog default suffix requires a bare sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
            var sequence = owner.Element(Xs + "sequence")!;
            Attributes(sequence);
            var mixed = ReadMixedContent(owner);
            var empty = Elements(sequence).Count == 0;
            if (empty && !mixed && Collapse((string?)declaration.Attribute("appliesToEmpty") ?? "false") is "false" or "0")
                continue;

            Require(owner == component && empty && !mixed ||
                component.Name == Xs + "element" && owner.Parent == component && mixed && !empty,
                "Catalog default suffix owner is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            ProjectSuffix(owner, declaration);
        }
    }

    private static XElement? FindDefaultOpenContentEmptyOwner(List<XElement> globals)
    {
        if (globals.Count != 2 || globals[1].Name != Xs + "element" ||
            globals[1].Parent?.Attribute("defaultAttributes") is not null ||
            Elements(globals[1]) is not { Count: 1 } children)
            return null;

        var owner = children[0];
        if (owner.Name != Xs + "complexType" || owner.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "mixed") ||
            owner.Attribute("mixed") is not null && !ReadMixedContent(owner) ||
            Elements(owner) is not { Count: 1 } members)
            return null;

        var sequence = members[0];
        return sequence.Name == Xs + "sequence" && sequence.Attributes().All(a => a.IsNamespaceDeclaration) &&
            Elements(sequence).Count == 0 ? owner : null;
    }

    private static NativeSuffixOpenContent? ReadStrictSuffix(XElement complex, string targetNamespace, bool native)
    {
        var members=Elements(complex);var opens=members.Where(e=>e.Name==Xs+"openContent").ToArray();if(opens.Length==0)return complex.Annotation<NativeSuffixOpenContent>();
        Require(native && opens.Length==1 && members.Count==2 && ReferenceEquals(members[0],opens[0]) && members[1].Name==Xs+"sequence" && complex.Parent?.Name==Xs+"element" && complex.Parent.Parent?.Name==Xs+"schema" && complex.Attribute("name") is null && complex.Attribute("mixed") is null && complex.Attribute("defaultAttributesApply") is null && complex.Ancestors(Xs+"schema").All(s=>s.Attribute("defaultAttributes") is null),"Open content owner outside inline atomic sequence scope.",NativeDecimalUnsupportedReason.DeclarationShape);
        var openContent = opens[0];
        Attributes(openContent, "mode");
        var mode = Collapse((string?)openContent.Attribute("mode") ?? "interleave");
        if (mode == "none")
        {
            Check(Elements(openContent).Count == 0, "Open content with mode none cannot contain a wildcard.");
            return null;
        }

        Require(mode == "suffix", "Only explicit none and suffix are admitted.", NativeDecimalUnsupportedReason.DeclarationShape);
        var wildcard=Single(openContent,"any");Attributes(wildcard,"namespace","processContents");
        var allowLax = Elements(members[1]).Count == 0 &&
            Collapse((string?)wildcard.Attribute("processContents") ?? "strict") == "lax";
        return new NativeSuffixOpenContent(CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax));
    }
    private NativeStrictAttributeWildcard? Interleave { get; set; }
    private NativeStrictAttributeWildcard? OptionalElementWildcard { get; set; }
    private sealed record RequiredSkipSequence(int Maximum, XName? Excluded);
    private RequiredSkipSequence? requiredSkip { get; init; }

    private static RequiredSkipSequence? ReadRequiredSkipSequence(XElement complex, string targetNamespace, string inherited)
    {
        if (complex.Parent?.Name != Xs + "element" || complex.Parent.Parent?.Name != Xs + "schema" ||
            complex.Parent.Parent.Attribute("defaultAttributes") is not null ||
            Elements(complex) is not { Count: 1 or 2 } members || members[0].Name != Xs + "sequence" ||
            Elements(members[0]) is not [var any] || any.Name != Xs + "any" ||
            (string?)any.Attribute("processContents") != "skip" || (string?)any.Attribute("minOccurs") is not (null or "1"))
            return null;

        Attributes(complex);
        Attributes(members[0]);
        Attributes(any, "processContents", "minOccurs", "maxOccurs", "namespace");
        Require(Elements(any).Count == 0 && (string?)any.Attribute("namespace") is null or "##any" &&
            (string?)any.Attribute("maxOccurs") is null or "1" or "unbounded",
            "Expected one required singleton or unbounded skip wildcard.", NativeDecimalUnsupportedReason.DeclarationShape);
        XName? excluded = null;
        if (members.Count == 2)
        {
            var assertion = members[1];
            Attributes(assertion, "test", "xpathDefaultNamespace");
            var test = (string?)assertion.Attribute("test") ?? "";
            Require(test.Length <= 512, "Descendant exclusion exceeds capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var match = Regex.Match(test, @"\A[ \t\r\n]*not[ \t\r\n]*\([ \t\r\n]*\.//(?:(?<prefix>" +
                AssertionLocalName + @"):)?(?<local>" + AssertionLocalName + @")[ \t\r\n]*\)[ \t\r\n]*\z",
                RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
            Require(assertion.Name == Xs + "assert" && Elements(assertion).Count == 0 && match.Success,
                "Expected a negated descendant name test.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var ns = AssertionNamespace(assertion, targetNamespace, inherited);
            if (match.Groups["prefix"].Success)
            {
                var bound = assertion.GetNamespaceOfPrefix(match.Groups["prefix"].Value);
                Require(bound is not null, "Unbound descendant prefix.", NativeDecimalUnsupportedReason.AssertionGrammar);
                ns = bound!.NamespaceName;
            }
            excluded = XName.Get(match.Groups["local"].Value, ns);
        }
        AnyTypeCompilation(complex).Use();
        return new RequiredSkipSequence(SequenceMaximum(any, true), excluded);
    }

    private void AssessRequiredSkip(XElement root, RequiredSkipSequence skip,
        ImmutableArray<NativeElementState>.Builder states, CancellationToken token)
    {
        // CheckKnownLaxInput has already bounded the entire tree. Keep the provider's document order.
        foreach (var node in root.Descendants())
        {
            token.ThrowIfCancellationRequested();
            Require(node.Attributes().All(IsNamespaceOrLocationHint), "Skipped subtree attributes are outside the profile.",
                NativeDecimalUnsupportedReason.Attributes);
            Check(node.Name != skip.Excluded, "Excluded descendant found in skipped content.");
            states.Add(SkippedElementState(node));
        }
    }

    private bool RequiredLocalSkipParticle { get; init; }

    private static XElement? ReadDateAndLocalSkipParticle(XElement complex)
    {
        if (complex.Parent?.Name != Xs + "schema" || complex.Attribute("name") is null ||
            complex.Parent.Attribute("defaultAttributes") is not null ||
            complex.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration && attribute.Name != "name") ||
            Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var date, var wildcard] || date.Name != Xs + "element" ||
            wildcard.Name != Xs + "any" || Collapse((string?)wildcard.Attribute("namespace") ?? "") != "##local" ||
            Collapse((string?)wildcard.Attribute("processContents") ?? "") != "skip")
            return null;

        Attributes(sequence);
        Attributes(wildcard, "namespace", "processContents", "minOccurs", "maxOccurs");
        Attributes(date, "name", "type", "form", "minOccurs", "maxOccurs");
        Require(Elements(date).Count == 0 && Elements(wildcard).Count == 0 &&
            Occurs(date, "minOccurs", 1) == 1 && Occurs(date, "maxOccurs", 1) == 1 &&
            Occurs(wildcard, "minOccurs", 1) == 1 && Occurs(wildcard, "maxOccurs", 1) == 1 &&
            date.Attribute("type") is not null && ResolveTypeName(date) == Xs + "date",
            "Local skip sequence requires one built-in date and one wildcard.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return date;
    }

    private NativeElementState AssessLocalSkipLeaf(XElement node)
    {
        Check(node.Name.Namespace == XNamespace.None, "Element does not match the local skip particle.");
        return AssessSkippedLeaf(node, "Local skip particles admit text-only leaves.");
    }

    private NativeElementState AssessSkippedLeaf(XElement node, string shapeDiagnostic)
    {
        Require(!node.HasElements && node.Attributes().All(IsNamespaceOrLocationHint),
            shapeDiagnostic, NativeDecimalUnsupportedReason.DeclarationShape);
        return SkippedElementState(node);
    }

    private NativeElementState SkippedElementState(XElement node)
    {
        var value = node.Value;
        Require(value.Length <= maxStringCharacters!.Value, "Skipped wildcard string capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        return new NativeElementState(null, null, StringValue: value)
        {
            EffectiveType = NamedTypes.Single(type => type.IsAnyType),
            ActualAtomicType = UntypedAtomicType!,
            OriginalName = node.Name
        };
    }

    private NativeStrictAttributeWildcard? repeatedLaxWildcard;

    private static NativeStrictAttributeWildcard? ReadRepeatedLaxWildcard(XElement complex, string target)
    {
        if (target.Length == 0 || complex.Parent is not { } schema || schema.Name != Xs + "schema" ||
            schema.Attribute("defaultAttributes") is not null || complex.Attribute("name") is null ||
            Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var any] || any.Name != Xs + "any" ||
            any.Attribute("notNamespace") is null || any.Attribute("notQName") is not { } names ||
            Collapse(names.Value).Length == 0 || names.Value.Contains("##", StringComparison.Ordinal) ||
            Collapse((string?)any.Attribute("processContents") ?? "") != "lax" ||
            Collapse((string?)any.Attribute("maxOccurs") ?? "") != "unbounded" ||
            Occurs(any, "minOccurs", 1) != 1) return null;

        var owner = XName.Get(Name(complex), target);
        var owners = 0;
        foreach (var member in Elements(schema))
        {
            if (member == complex) continue;
            if (member.Name != Xs + "element" || member.HasElements || member.Attribute("type") is null ||
                member.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "type" && a.Name != "name"))
                return null;
            var type = ResolveTypeName(member);
            if (type == owner) owners++;
            else if (type != Xs + "integer") return null;
        }
        if (owners != 1) return null;
        Attributes(complex, "name");
        Attributes(sequence);
        // Keep the wildcard attached so exclusions inherit default and prefixed bindings.
        var constraint = CompileStrictAttributeWildcard(any, target, allowLax: true, repeatedElement: true);
        AnyTypeCompilation(schema).Use();
        return constraint;
    }

    private static NativeStrictAttributeWildcard? ReadOptionalElementWildcard(XElement complex, string targetNamespace)
    {
        if (Elements(complex) is not { Count: 1 } members || members[0].Name != Xs + "sequence" ||
            Elements(members[0]) is not { Count: 1 } particles || particles[0].Name != Xs + "any")
            return null;

        Require(complex.Parent?.Name == Xs + "element" && complex.Parent.Parent?.Name == Xs + "schema" &&
            complex.Attributes().All(a => a.IsNamespaceDeclaration) &&
            complex.Parent.Parent.Attribute("defaultAttributes") is null,
            "Optional element wildcard requires an inline global owner.", NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(members[0]);
        var wildcard = particles[0];
        Attributes(wildcard, "notNamespace", "processContents", "minOccurs", "maxOccurs");
        Require(Occurs(wildcard, "minOccurs", 1) == 0 && Occurs(wildcard, "maxOccurs", 1) == 1 &&
            wildcard.Attribute("notNamespace") is not null &&
            Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax",
            "Element wildcard must be optional, lax and negatively namespace constrained.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var constraintSource = new XElement(wildcard);
        constraintSource.Attribute("minOccurs")?.Remove();
        constraintSource.Attribute("maxOccurs")?.Remove();
        return CompileStrictAttributeWildcard(constraintSource, targetNamespace, allowLax: true);
    }

    private static NativeStrictAttributeWildcard CompileNamedEmptyInterleave(XElement complex, string targetNamespace,
        bool allowExactExclusion = false)
    {
        Attributes(complex, "name");
        var openContent = complex.Element(Xs + "openContent");
        var members = Elements(complex);
        var sequence = complex.Element(Xs + "sequence");
        Require(openContent is not null && (members is [var first] && first == openContent ||
            members is [var open, var following] && open == openContent && following == sequence &&
            Elements(following).Count == 0),
            "Named interleave requires an otherwise empty complex type.", NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(openContent!);
        if (sequence is not null) Attributes(sequence);
        return CompileLaxInterleaveWildcard(openContent!, targetNamespace, allowExactExclusion);
    }

    private static NativeStrictAttributeWildcard CompileLaxInterleaveWildcard(XElement openContent, string targetNamespace,
        bool allowExactExclusion = false, bool allowRelativeName = false)
    {
        var wildcard = Single(openContent, "any");
        if (allowExactExclusion && wildcard.Attribute("notQName") is { } exclusion)
        {
            Attributes(wildcard, "namespace", "processContents", "notQName");
            var token = Collapse(exclusion.Value);
            Require(token.Length != 0 && !token.Contains(' ') && !token.StartsWith("##", StringComparison.Ordinal),
                "Named lax interleave supports one explicit QName exclusion.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        else Attributes(wildcard, "namespace", "processContents");
        Require(Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax",
            "Interleave requires lax processing.", NativeDecimalUnsupportedReason.DeclarationShape);
        return CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true, allowRelativeName: allowRelativeName);
    }

    private void AssessStrictSuffix(XElement[] nodes, ref int index, NativeDecimalSchema selected,
        ImmutableArray<NativeElementState>.Builder states, NativePatternBudget budget, CancellationToken token)
    {
        while (index < nodes.Length)
            AssessOpenContentChild(nodes[index++], selected.StrictSuffix!.NamespaceConstraint, states, budget, token);
    }

    private void AssessOpenContentChild(XElement node, NativeStrictAttributeWildcard constraint,
        ImmutableArray<NativeElementState>.Builder states, NativePatternBudget budget, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Check(constraint.AllowsName(node.Name, false), "Element does not match the open content namespace.");
        if (constraint.IsSkip)
        {
            states.Add(AssessSkippedLeaf(node, "Skip suffix admits text-only leaves."));
            return;
        }

        Require(node.Attribute(XName.Get("type", "http://www.w3.org/2001/XMLSchema-instance")) is null,
            "Wildcard instance-type selection is outside this bounded profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (!roots.TryGetValue(node.Name, out var global))
        {
            RequireProjectedForeignDeclaration(node.Name);
            Check(constraint.IsLax, "Strict suffix has no original global declaration.");
            Require(!node.HasElements && node.Attributes().All(IsNamespaceOrLocationHint),
                "Undeclared lax wildcard children must be text-only leaves.", NativeDecimalUnsupportedReason.DeclarationShape);
            var value = node.Value;
            Require(value.Length <= maxStringCharacters!.Value, "Lax wildcard string capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var type = NamedTypes.Single(t => t.IsAnyType);
            states.Add(new NativeElementState(null, null, StringValue: value)
            {
                EffectiveType = type,
                ActualAtomicType = UntypedAtomicType!,
                OriginalName = node.Name
            });
            return;
        }

        Require(!global.Root.Type.IsComplex && !global.Root.Type.IsCompound, "Open content target must be atomic.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        InstanceAttributes(node);
        Check(!node.HasElements, "Atomic wildcard child cannot contain elements.");
        Require(node.Nodes().All(n => n is XText or XComment or XProcessingInstruction),
            "Wildcard XML node outside profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        states.Add(AssessElementScalar(node, global.Root, budget));
    }
}
