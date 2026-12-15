// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Binds a Boolean selector to a positive integer extension with an error fallback.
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
using System.Xml.Linq;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private static NativeDecimalSchema? CompileBooleanIntegerAlternative(XElement owner, XElement definition,
        Dictionary<XName, NativeDecimalSchema> named, Dictionary<XName, NativeType> simple,
        NativeType decimalType, NativeType stringType, NativeType booleanType, NativeType integerType,
        string attributeForm, string assertionNamespace, NativeNumericLimits limits, CancellationToken token)
    {
        if (Elements(owner) is not [var branch, var fallback] || branch.Name != Xs + "alternative" ||
            fallback.Name != Xs + "alternative" || owner.Attribute("type") is null ||
            ResolveTypeName(owner) != Xs + "positiveInteger") return null;

        Attributes(owner, "name", "type");
        Attributes(branch, "test", "type");
        Attributes(fallback, "type");
        Attributes(definition, "name");
        var name = XName.Get(Name(definition));
        Require(branch.Attribute("type") is not null && ResolveTypeName(branch) == name &&
            fallback.Attribute("type") is not null && ResolveTypeName(fallback) == Xs + "error" &&
            Elements(branch).Count == 0 && Elements(fallback).Count == 0,
            "Expected a named alternative followed by xs:error.", NativeDecimalUnsupportedReason.ValueType);
        var expression = (string?)branch.Attribute("test") ?? "";
        Require(expression.Length <= 512, "Boolean selector exceeds capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var selector = InheritedBooleanCast.Match(expression);
        Require(selector.Success && branch.GetNamespaceOfPrefix(selector.Groups["prefix"].Value) == Xs,
            "Expected a Boolean attribute cast.", NativeDecimalUnsupportedReason.AssertionGrammar);

        var content = Single(definition, "simpleContent");
        Attributes(content);
        var extension = Single(content, "extension");
        Attributes(extension, "base");
        var members = Elements(extension);
        Require(extension.Attribute("base") is not null && ResolveTypeName(extension, "base") == Xs + "positiveInteger" &&
            members.Count == 2 && members[0].Name == Xs + "attribute" && members[1].Name == Xs + "assert",
            "Expected a positive integer extension with one attribute and assertion.", NativeDecimalUnsupportedReason.DeclarationShape);
        Attributes(members[0], "name", "type", "use", "form");
        var uses = CompileAttributes([members[0]], "", attributeForm, decimalType, stringType,
            booleanType, integerType, simple, token);
        Require(uses is [{ NamespaceUri: "", MinOccurs: 0 } use] && ReferenceEquals(use.Type, booleanType) &&
            use.Name == selector.Groups["name"].Value, "Expected the selected optional Boolean attribute.",
            NativeDecimalUnsupportedReason.Attributes);
        var declared = simple[Xs + "positiveInteger"];
        var effective = new NativeType(name.LocalName, false, contentType: declared, derivationBase: declared);
        var target = new NativeDecimalSchema(new NativeDeclaration(name.LocalName, effective, 1, 1), [], [], limits)
        {
            AttributeUses = uses,
            integerAssertions = CompileIntegerAssertions([members[1]], "", assertionNamespace, limits, token)
        };
        named.Add(name, target);
        return new NativeDecimalSchema(new NativeDeclaration(Name(owner), declared, 1, 1), [], [], limits)
        {
            AttributeUses = uses,
            globalBooleanAlternative = new InheritedComplexAlternative(uses[0].ExpandedName, target)
        };
    }
}
