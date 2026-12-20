// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Bind local string keys to sequence particles and check each owner independently.
// SPECIAL NOTES        : Part of the bounded native schema assessment engine.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Collections.Immutable;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    // Null retains the normal static sequence budget. An empty map marks a level
    // of the checked local-key graph without keys on its own child particles.
    private ImmutableDictionary<XName, LocalStringKey>? localKeys;
    private sealed record LocalStringKey(XName Selector, XName Field);

    private static bool IsLocalKeyTree(XElement schema, XElement[] declarations,
        Dictionary<XName, XElement> definitions)
    {
        if (declarations is not [var entry] || definitions.Count is < 2 or > 6 ||
            Elements(schema).Count != definitions.Count + 1 || schema.Attribute("targetNamespace") is not null ||
            schema.Attribute("xpathDefaultNamespace") is not null || schema.Attribute("defaultAttributes") is not null ||
            entry.Attribute("type") is null || Elements(entry).Count != 0 ||
            !schema.Descendants(Xs + "key").Any()) return false;

        // Only named sequences with non-defaulted string attributes can use
        // actual document counts instead of the product of all schema maxima.
        var rootType = ResolveTypeName(entry);
        var visited = new HashSet<XName>();
        return Visit(rootType, 1) && visited.Count == definitions.Count;

        bool Visit(XName name, int depth)
        {
            if (depth > 6 || name.NamespaceName.Length != 0 || !definitions.TryGetValue(name, out var type) ||
                ReadMixedContent(type) || type.Attributes().Any(a => !a.IsNamespaceDeclaration &&
                    a.Name != "name" && a.Name != "mixed")) return false;
            visited.Add(name);
            var members = Elements(type);
            var sequence = type.Element(Xs + "sequence");
            var use = type.Element(Xs + "attribute");
            if (members.Count != (sequence is null ? 0 : 1) + (use is null ? 0 : 1)) return false;
            if (use is not null && (use.Attribute("type") is null || ResolveTypeName(use) != Xs + "string" ||
                Elements(use).Count != 0 || use.Attributes().Any(a => !a.IsNamespaceDeclaration &&
                    a.Name != "name" && a.Name != "type" && a.Name != "use") ||
                Collapse((string?)use.Attribute("use") ?? "optional") is not ("optional" or "required"))) return false;
            if (sequence is null) return use is not null;
            if (members[0] != sequence || sequence.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                Elements(sequence) is not { Count: 1 or 2 } children) return false;
            foreach (var child in children)
            {
                if (child.Name != Xs + "element" || child.Attribute("type") is null ||
                    child.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" &&
                        a.Name != "type" && a.Name != "minOccurs" && a.Name != "maxOccurs") ||
                    Elements(child) is not [] && !(Elements(child) is [var key] && key.Name == Xs + "key") ||
                    HasExtendedSequenceMaximum(child) && !(depth == 1 && children.Count == 1 &&
                        (string?)child.Attribute("maxOccurs") == "unbounded") ||
                    !Visit(ResolveTypeName(child), depth + 1)) return false;
            }
            return true;
        }
    }

    private static ImmutableDictionary<XName, LocalStringKey> BindLocalKeys(XElement[] particles,
        HashSet<string> names)
    {
        var keys = ImmutableDictionary.CreateBuilder<XName, LocalStringKey>();
        foreach (var owner in particles)
        {
            if (owner.Element(Xs + "key") is not { } key) continue;
            Attributes(key, "name");
            Check(names.Add(Name(key)), "Duplicate local key name.");
            var parts = Elements(key);
            Require(parts is [_, _] && parts[0].Name == Xs + "selector" && parts[1].Name == Xs + "field",
                "Expected one local selector and attribute field.", NativeDecimalUnsupportedReason.DeclarationShape);
            var selector = Step(parts[0], false);
            var field = Step(parts[1], true);
            Check(keys.TryAdd(XName.Get(Name(owner)), new(selector, field)), "Duplicate local key owner.");
        }
        return keys.ToImmutable();

        static XName Step(XElement part, bool attribute)
        {
            Attributes(part, "xpath");
            Require(Elements(part).Count == 0 && part.Attribute("xpath") is { Value.Length: <= 256 },
                "Expected one bounded key step.", NativeDecimalUnsupportedReason.DeclarationShape);
            var step = Collapse(part.Attribute("xpath")!.Value);
            if (attribute && step.StartsWith('@')) step = step[1..];
            else Require(!attribute, "Expected an attribute field.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(IsLocalIdentityName(step), "Expected a local name.", NativeDecimalUnsupportedReason.DeclarationShape);
            return XName.Get(step);
        }
    }

    private static void AssessLocalKey(XElement owner, LocalStringKey key, CancellationToken token)
    {
        // The selector is relative to this occurrence, even when two particles
        // have the same element name and share a compiled child type.
        var values = new HashSet<string>(StringComparer.Ordinal);
        foreach (var child in owner.Elements(key.Selector))
        {
            token.ThrowIfCancellationRequested();
            var value = child.Attribute(key.Field);
            Check(value is not null, "Missing local key field.");
            Check(values.Add(value!.Value), "Duplicate local key value.");
        }
    }
}
