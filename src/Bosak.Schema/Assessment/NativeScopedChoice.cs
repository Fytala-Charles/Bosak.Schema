// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Bind and assess decimal attribute references within repeated choice owners.
// SPECIAL NOTES        : Part of the native document-assessment profile.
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
using Bosak.XPath.Core.Xdm;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private bool scopedChoice;
    private XName? scopedKey;

    private sealed record ScopedChoice(XElement Choice, XElement First, XElement Second, XElement Type, XElement Item);

    private static ScopedChoice? ScopedChoiceShape(XElement schema)
    {
        if (schema.Attribute("defaultAttributes") is not null || schema.Attribute("xpathDefaultNamespace") is not null ||
            Elements(schema).Count != 2 || schema.Element(Xs + "complexType") is not { } type ||
            schema.Element(Xs + "element") is not { } root || Elements(root) is not [var complex] ||
            complex.Name != Xs + "complexType" || Elements(complex) is not [var choice] ||
            choice.Name != Xs + "choice" || !IsRepeatedChoice(choice) ||
            Elements(choice) is not [var first, var second] || first.Name != Xs + "element" || second.Name != first.Name ||
            first.Attribute("type") is null || second.Attribute("type") is null ||
            ResolveTypeName(first) != ResolveTypeName(second) ||
            ResolveTypeName(first) != XName.Get(Name(type), (string?)schema.Attribute("targetNamespace") ?? "") ||
            Elements(type) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            sequence.Attribute("maxOccurs") is null || Elements(sequence) is not [var item] ||
            item.Name != Xs + "element" || Elements(item) is not [var inline] || inline.Name != Xs + "complexType" ||
            Elements(inline) is not [var content] || content.Name != Xs + "simpleContent" ||
            Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
            extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "string" ||
            Elements(extension).Count != 2 || Elements(extension).Any(a => a.Name != Xs + "attribute" ||
                a.Attribute("type") is null || ResolveTypeName(a) != Xs + "decimal" || a.Attribute("name") is null ||
                a.Attributes().Any(x => !x.IsNamespaceDeclaration && x.Name != "type" && x.Name != "name" && x.Name != "use")))
            return null;
        return new(choice, first, second, type, item);
    }

    private static int ScopedMaximum(XElement particle)
    {
        var maximum = SequenceMaximum(particle, true);
        Require(maximum > 0, "A scoped particle needs a positive maximum.", NativeDecimalUnsupportedReason.DeclarationShape);
        return maximum;
    }

    private static XName? BindScopedKeys(ScopedChoice shape, NativeDeclaration item, string ns, HashSet<string> names)
    {
        if (Elements(shape.First).Count == 0 && Elements(shape.Second).Count == 0) return null;
        var uses = item.Container!.AttributeUses;
        Require(uses.Length == 2 && uses.All(a => a.NamespaceUri == "") && uses.Count(a => a.MinOccurs == 1) == 1,
            "Expected required and optional decimal attributes.", NativeDecimalUnsupportedReason.Attributes);
        var key = uses.Single(a => a.MinOccurs == 1).ExpandedName;
        var reference = uses.Single(a => a.MinOccurs == 0).ExpandedName;
        foreach (var branch in new[] { shape.First, shape.Second })
        {
            var pair = Elements(branch);
            Require(pair.Count == 2 && pair[0].Name == Xs + "key" && pair[1].Name == Xs + "keyref",
                "Expected a key and reference on each branch.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (branch == shape.Second && pair[0].Attribute("ref") is not null)
            {
                for (var i = 0; i < 2; i++)
                {
                    Attributes(pair[i], "ref");
                    Check(Elements(pair[i]).Count == 0 && pair[i].Attribute("ref") is not null &&
                        ResolveTypeName(pair[i], "ref") == XName.Get(Name(Elements(shape.First)[i]), ns),
                        "Unresolved identity constraint reference.");
                }
                continue;
            }
            Attributes(pair[0], "name");
            Attributes(pair[1], "name", "refer");
            Check(names.Add(Name(pair[0])) && names.Add(Name(pair[1])) &&
                ResolveTypeName(pair[1], "refer") == XName.Get(Name(pair[0]), ns), "Invalid scoped key reference.");
            for (var i = 0; i < 2; i++)
            {
                Require(Elements(pair[i]) is [var selector, var field] && selector.Name == Xs + "selector" &&
                    field.Name == Xs + "field" && ReadRootStringPath(selector, true, out _) == item.ExpandedName &&
                    ReadRootStringPath(field, false, out var attribute) == (i == 0 ? key : reference) && attribute,
                    "Expected the row selector and its decimal attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
        }
        return key;
    }

    private static void CheckScopedReferences(ImmutableArray<NativeElementState>.Builder attributes, int start, XName key)
    {
        var values = new HashSet<XdmExactDecimal>();
        for (var i = start; i < attributes.Count; i++)
        {
            var state = attributes[i];
            Require(state.TypedValue.HasValue, "Expected decimal attribute values.", NativeDecimalUnsupportedReason.ValueType);
            if (state.Declaration!.ExpandedName == key)
                Check(values.Add(state.TypedValue.GetValueOrDefault()), "Duplicate scoped key.");
        }
        for (var i = start; i < attributes.Count; i++)
            if (attributes[i].Declaration!.ExpandedName != key)
                Check(values.Contains(attributes[i].TypedValue.GetValueOrDefault()), "Unresolved scoped key reference.");
    }
}
