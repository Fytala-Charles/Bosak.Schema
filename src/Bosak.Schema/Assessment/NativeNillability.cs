// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Preserves bounded simple nillability and actual empty typed-value facts.
// SPECIAL NOTES        : Private compilation context; no ambient state or public authority factories.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 25-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 25-11-2026     | Validate scalar element constraints against provided original values |
//                      | Charles Korthout | 0.3 | 26-11-2026     | Preserve original comment and PI nodes while validating content contributions |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.4 | 27-11-2026     | Preserve bounded anyType nil states and independent wildcard attributes.                |
//                      | Charles Korthout | 0.5  | 01-12-2026     | Capture explicit block flags with original element declarations                          |
//                      | Charles Korthout | 0.6   | 04-12-2026     | Initialize ordered local alternatives on element declarations                             |
//                      | Charles Korthout | 0.7   | 09-12-2026     | Allow nil on the admitted empty complex declaration.                                     |
//                      | Charles Korthout | 0.8   | 16-12-2026     | Parse explicit extension blocks on named string leaves.                                 |
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
 private static bool NilBoolean(string raw)
 {
  Require(raw.Length<=256,"Nillability Boolean source capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);var value=Collapse(raw);Check(value is "true" or "false" or "1" or "0","Invalid nillability Boolean.");return value is "true" or "1";
 }
 private static bool ReadNillable(XElement source)=>source.Attribute("nillable") is { } flag && NilBoolean(flag.Value);
 private static NativeDeclaration ElementDeclaration(XElement source,string name,NativeType type,int min,int max,string ns,NativeDecimalSchema? container=null, ImmutableArray<NativeLocalTypeAlternative> localTypeAlternatives=default)
 {
  var nil = ReadNillable(source);
  Require(!nil || !type.IsComplex || type.IsAnyType,
   "Complex nillability is outside the simple-valued profile.", NativeDecimalUnsupportedReason.DeclarationShape);
  var block = source.Attribute("block") is { } explicitBlock &&
   container is { Children.IsEmpty: true, AttributeUses: [{ Type.IsString: true }] } &&
   type.Name is not null && (type.MixedContent || type.EmptyContent)
    ? ParseElementBlock(explicitBlock) : ReadElementBlock(source, type);
  return new NativeDeclaration(name, type, min, max, ns)
  {
   IsNillable = nil, Container = container,
   LocalTypeAlternatives = localTypeAlternatives.IsDefault ? [] : localTypeAlternatives,
   Block = block, ValueConstraint = CompileValueConstraint(source, type)
  };
 }
 private static NativeElementState? NilledState(XElement element,NativeDeclaration declaration,NativeType selected)
 {
  if(element.Attribute(Xsi+"nil") is not { } request)return null;
  Check(declaration.CanonicalDeclaration.IsNillable,"Any xsi:nil attribute requires a nillable declaration.");if(!NilBoolean(request.Value))return null;
  Check(declaration.CanonicalDeclaration.ValueConstraint?.IsFixed != true,"A fixed-value element cannot be nilled.");
  Require(!selected.IsComplex || selected.IsAnyType || selected.EmptyContent,"Complex nillability is outside the simple-valued profile.",NativeDecimalUnsupportedReason.DeclarationShape);
  Require(element.Nodes().All(n=>n is XText or XElement or XComment or XProcessingInstruction),"Nilled comments or processing instructions are outside the profile.",NativeDecimalUnsupportedReason.DeclarationShape);Check(!element.Nodes().Any(n => n is XText or XElement),"Nilled elements cannot contain text or element children.");return new NativeElementState(declaration,null){EffectiveType=selected,IsNilled=true};
 }
}
