// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Binds and checks integer keys on qualified simple-content rows.
// SPECIAL NOTES        : Part of the bounded native schema assessment implementation.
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
using System.Numerics;
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private IntegerTableKey? integerTableKey;

    private static (XElement Owner, XElement Row)? FindIntegerTable(XElement schema, string targetNamespace,
        string defaultForm, string attributeForm)
    {
        if (targetNamespace.Length == 0 || defaultForm != "qualified" || attributeForm != "unqualified" ||
            schema.Attribute("defaultAttributes") is not null || schema.Attribute("xpathDefaultNamespace") is not null ||
            Elements(schema).Count != 2 || schema.Element(Xs + "element") is not { } root ||
            Elements(root) is not [var complex] || complex.Name != Xs + "complexType" ||
            Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
            Elements(sequence) is not [var owner] || owner.Name != Xs + "element" || owner.Attribute("type") is null ||
            schema.Element(Xs + "complexType") is not { } table || table.Attribute("name") is null ||
            Elements(table) is not [var group] || group.Name != Xs + "sequence" ||
            Elements(group) is not [var row] || row.Name != Xs + "element" ||
            Elements(row) is not [var type] || type.Name != Xs + "complexType" ||
            Elements(type) is not [var content] || content.Name != Xs + "simpleContent" ||
            Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
            extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "string" ||
            Elements(extension) is not [var first, var second] || !IsIntegerUse(first) || !IsIntegerUse(second) ||
            ResolveTypeName(owner) != XName.Get(Name(table), targetNamespace))
            return null;

        if (table.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
            group.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            row.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "maxOccurs"))
            return null;
        return (owner, row);

        bool IsIntegerUse(XElement a) =>
            a.Name == Xs + "attribute" && a.Attribute("name") is not null &&
            a.Attribute("type") is not null && ResolveTypeName(a) == Xs + "integer" &&
            Collapse((string?)a.Attribute("use") ?? "optional") == "optional" && !HasValueConstraint(a) &&
            Form(a, "form", attributeForm) == "unqualified";
    }

    private static IntegerTableKey BindIntegerTableKey(XElement owner, NativeDeclaration row,
        string targetNamespace, HashSet<string> names)
    {
        var rules = Elements(owner);
        Require(rules.Count is >= 1 and <= 3 && rules.Count(r => r.Name == Xs + "key") == 1 &&
            rules.Count(r => r.Name == Xs + "keyref") <= 1 && rules.Count(r => r.Name == Xs + "unique") <= 1 &&
            rules.All(r => r.Name == Xs + "key" || r.Name == Xs + "keyref" || r.Name == Xs + "unique"),
            "Expected one local key and optional reference and unique constraints.", NativeDecimalUnsupportedReason.DeclarationShape);
        var key = rules.Single(r => r.Name == Xs + "key");
        var keyField = BindField(key);
        if (owner.Element(Xs + "unique") is { } unique)
            Require(ReferenceEquals(BindField(unique), keyField), "Unique must repeat the key field.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        if (owner.Element(Xs + "keyref") is not { } reference) return new(row, keyField, null);
        Check(reference.Attribute("refer") is not null && ResolveTypeName(reference, "refer") == XName.Get(Name(key), targetNamespace),
            "The local reference must name the key on this owner.");
        return new(row, keyField, BindField(reference));

        NativeDeclaration BindField(XElement rule)
        {
            if (rule.Name == Xs + "keyref") Attributes(rule, "name", "refer");
            else Attributes(rule, "name");
            Check(names.Add(Name(rule)), "Duplicate identity-constraint name.");
            var parts = Elements(rule);
            Require(parts.Count == 2 && parts[0].Name == Xs + "selector" && parts[1].Name == Xs + "field" &&
                ReadRootStringPath(parts[0], true, out _) == row.ExpandedName,
                "The selector must select the qualified row.", NativeDecimalUnsupportedReason.DeclarationShape);
            var field = ReadRootStringPath(parts[1], false, out var attribute);
            var use = row.Container!.AttributeUses.FirstOrDefault(a => a.ExpandedName == field);
            Require(attribute && use is { Type.IsInteger: true, ValueConstraint: null },
                "Expected a declared integer attribute field.", NativeDecimalUnsupportedReason.DeclarationShape);
            return use!;
        }
    }

    private sealed record IntegerTableKey(NativeDeclaration Row, NativeDeclaration Key, NativeDeclaration? Reference)
    {
        internal void Assess(ImmutableArray<NativeElementState>.Builder elements,
            ImmutableArray<NativeElementState>.Builder attributes, CancellationToken token)
        {
            var keys = new HashSet<BigInteger>();
            foreach (var attribute in attributes)
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(attribute.Declaration, Key)) continue;
                Check(attribute.IntegerValue is { } value && keys.Add(value), "Missing or duplicate integer key.");
            }
            // One optional attribute can occur at most once per row. Every selected row needs a key.
            Check(keys.Count == elements.Count(e => ReferenceEquals(e.Declaration, Row)), "Missing integer key.");
            if (Reference is null) return;
            foreach (var attribute in attributes)
            {
                token.ThrowIfCancellationRequested();
                if (ReferenceEquals(attribute.Declaration, Reference))
                    Check(attribute.IntegerValue is { } value && keys.Contains(value), "Unresolved integer key reference.");
            }
        }
    }
}
