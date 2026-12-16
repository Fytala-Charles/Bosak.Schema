// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 26 November 2026
// PURPOSE              : Preserves canonical anyType identity and original text-only mixed terminal values.
// SPECIAL NOTES        : Canonical anyType and anySimpleType components for bounded lax assessment.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 26-11-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.21  | 26-11-2026     | Preserve absent lax declarations and original node identity.                              |
//                      | Charles Korthout | 0.22  | 27-11-2026     | Register canonical projection components for empty-owner lax wildcards.                   |
//                      | Charles Korthout | 0.24  | 02-12-2026     | Register canonical projection components for lax suffix children                        |
//                      | Charles Korthout | 0.25  | 02-12-2026     | Register canonical wildcard projection for named lax interleave                         |
//                      | Charles Korthout | 0.26  | 03-12-2026     | Register untyped components for optional lax wildcard particles                         |
//                      | Charles Korthout | 0.23  | 27-11-2026     | Share canonical projection components with bounded empty-owner skip wildcards.            |
//                      | Charles Korthout | 0.24  | 06-12-2026     | Register untyped components for the bounded local skip particle.                         |
//                      | Charles Korthout | 0.27  | 08-12-2026     | Preserve direct anySimpleType declarations within the bounded compile profile.           |
//                      | Charles Korthout | 0.28  | 08-12-2026     | Preserve implicit anySimpleType and compare supplied fixed attribute text.               |
//                      | Charles Korthout | 0.29  | 15-12-2026     | Register anyAtomicType for asserted simple content and preserve untyped values.          |
// ===========================================================================================================================================================
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed class NativeAnyTypeCompilation
{
    internal NativeType? Type { get; private set; }
    internal NativeType? SimpleType { get; private set; }
    internal NativeType? AtomicType { get; private set; }
    internal NativeType UseAtomicType() => AtomicType ??= new NativeType("anyAtomicType", false, "http://www.w3.org/2001/XMLSchema", isString: true);
    internal NativeType UseSimpleType() => SimpleType ??= new NativeType("anySimpleType", false, "http://www.w3.org/2001/XMLSchema", isString: true);
    internal NativeType Use() => Type ??= new NativeType("anyType", false, "http://www.w3.org/2001/XMLSchema", isMixed: true, isAnyType: true);
}

internal sealed partial class NativeDecimalSchema
{
    private static bool IsAnySimpleType(NativeType type) =>
        type.Name == "anySimpleType" && type.NamespaceUri == Xs.NamespaceName;

    private static bool IsAnyTypeElement(XElement declaration)
    {
        if (declaration.Attribute("ref") is not null || Elements(declaration).Count != 0) return false;
        if (declaration.Attribute("type") is null) return true;
        var lexical = Collapse(declaration.Attribute("type")!.Value);
        return lexical.Split(':')[^1] == "anyType" && ResolveTypeName(declaration) == Xs + "anyType";
    }

    private static NativeDecimalSchema CompileAnyTypeTerminal(XElement source, string name, int min, int max, string ns, NativeNumericLimits limits)
    {
        var declaration = ElementDeclaration(source, name, AnyTypeCompilation(source).Use(), min, max, ns);
        return new NativeDecimalSchema(declaration, [], [], limits) { NestedProfile = true };
    }

    private static NativeAnyTypeCompilation AnyTypeCompilation(XElement source)
    {
        var schema = source.AncestorsAndSelf().Last();
        var context = schema.Annotation<NativeAnyTypeCompilation>();
        if (context is null)
        {
            context = new NativeAnyTypeCompilation();
            schema.AddAnnotation(context);
        }
        return context;
    }

    private void CompleteAnyTypeMetadata(XElement schema, bool hasNamedInterleave = false)
    {
        if (hasNamedInterleave || roots.Values.Any(plan => plan.StrictSuffix?.NamespaceConstraint.IsLax == true ||
            plan.OptionalElementWildcard is not null || plan.RequiredLocalSkipParticle) ||
            schema.Descendants(Xs + "anyAttribute").Any(e => Collapse((string?)e.Attribute("processContents") ?? "strict") is "lax" or "skip"))
            AnyTypeCompilation(schema).Use();

        if (schema.Annotation<NativeAnyTypeCompilation>() is not { } context) return;
        if (context.Type is { } type)
        {
            Require(!NamedTypes.Any(t => t.Name == "anyType" && t.NamespaceUri == Xs.NamespaceName),
                "Reserved anyType component redeclaration is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            NamedTypes = NamedTypes.Add(type);
            LaxAttributeType = context.UseSimpleType();
            UntypedAtomicType ??= new NativeType("untypedAtomic", false, Xs.NamespaceName, isString: true);
        }

        if (context.AtomicType is { } atomicType)
        {
            NamedTypes = NamedTypes.Add(atomicType);
            UntypedAtomicType ??= new NativeType("untypedAtomic", false, Xs.NamespaceName, isString: true);
        }
        if (context.SimpleType is { } simpleType)
        {
            Require(!NamedTypes.Any(t => t.Name == "anySimpleType" && t.NamespaceUri == Xs.NamespaceName),
                "Reserved anySimpleType component redeclaration.", NativeDecimalUnsupportedReason.DeclarationShape);
            NamedTypes = NamedTypes.Add(simpleType);
            UntypedAtomicType ??= new NativeType("untypedAtomic", false, Xs.NamespaceName, isString: true);
        }
    }
}
