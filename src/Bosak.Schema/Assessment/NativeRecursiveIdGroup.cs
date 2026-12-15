// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Binds a recursive ID group and projects partial wildcard owners after content checks.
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
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private sealed record RecursiveIdGroup(XElement Reference, NativeStrictAttributeWildcard Wildcard);
    private bool recursiveIdGroup;

    private static NativeStrictAttributeWildcard ReadRecursiveIdWildcard(XElement group)
    {
        Attributes(group, "name");
        var members = Elements(group);
        Require(members is [var id, var any] && id.Name == Xs + "attribute" && any.Name == Xs + "anyAttribute",
            "A recursive group requires one ID attribute followed by a wildcard.");
        Attributes(members[0], "name", "type", "use");
        Require(Elements(members[0]).Count == 0 && ResolveTypeName(members[0]) == Xs + "ID" &&
            Collapse((string?)members[0].Attribute("use") ?? "") == "required", "Expected a required ID.");
        Attributes(members[1], "namespace", "processContents");
        var wildcard = CompileStrictAttributeWildcard(members[1], "", allowLax: true);
        Require(wildcard is { Mode: "##other", IsLax: true }, "Expected a lax foreign wildcard.");
        return wildcard;
    }

    private static void PrepareRecursiveIdGroup(XElement schema, string targetNamespace)
    {
        if (targetNamespace.Length != 0 || Elements(schema).Count != 2 ||
            schema.Element(Xs + "attributeGroup") is not { } group || group.Element(Xs + "anyAttribute") is null ||
            schema.Element(Xs + "element") is not { } root ||
            root.Element(Xs + "complexType") is not { } type ||
            Elements(type) is not [_, var reference, var number] || reference.Name != Xs + "attributeGroup")
            return;

        Attributes(schema, "elementFormDefault", "attributeFormDefault", "version");
        Attributes(reference, "ref");
        Require(Elements(reference).Count == 0, "Group reference must be empty.");
        Check(AttributeReferenceName(reference) == XName.Get(Name(group)), "Unknown recursive attribute group.");
        var wildcard = ReadRecursiveIdWildcard(group);
        var binding = new RecursiveIdGroup(reference, wildcard);
        root.AddAnnotation(binding);
        Require(ReadOptionalGlobalSelfReference(root, "") is not null,
            "The ID group requires a string head and optional repeated self-reference.");
        Check(Name(group.Element(Xs + "attribute")!) != Name(number), "Duplicate recursive attribute name.");

        // Compile the ID through the ordinary group reference. Its wildcard belongs to the owner.
        group.Element(Xs + "anyAttribute")!.Remove();
    }

    private void ProjectRecursiveOwner(XElement owner, int index, ImmutableArray<NativeElementState>.Builder states,
        ImmutableArray<NativeElementState>.Builder attributes)
    {
        // At subtree exit every attribute from this owner index onward is in this subtree.
        if (!attributes.Any(a => a.OwnerElementIndex >= index && a.Declaration is null)) return;
        var text = owner.Value;
        Require(text.Length <= maxStringCharacters!.Value, "Partial owner string capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        states[index] = states[index] with
        {
            EffectiveType = NamedTypes.Single(t => t.IsAnyType), ActualAtomicType = UntypedAtomicType!,
            StringValue = text
        };
    }
}
