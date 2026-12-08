// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Preserves mixed complex governing types and original untypedAtomic text values.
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
//                      | Charles Korthout | 0.2  | 01-12-2026     | Compare supplied anyType fixed content without augmentation                              |
//                      | Charles Korthout | 0.3   | 07-12-2026     | Compare supplied fixed content under the selected named mixed type.                      |
//                      | Charles Korthout | 0.4   | 07-12-2026     | Compare supplied character content for admitted mixed fixed declarations.                |
//                      | Charles Korthout | 0.5   | 07-12-2026     | Apply a fixed mixed root value with explicit schema provenance.                          |
//                      | Charles Korthout | 0.6   | 08-12-2026     | Qualify default application on empty optional mixed validation roots.                    |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
 private static bool ReadMixedContent(XElement source)
 {
  if(source.Attribute("mixed") is not { } attribute)return false;Require(attribute.Value.Length<=256,"Mixed Boolean source capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);var value=Collapse(attribute.Value);Check(value is "true" or "false" or "1" or "0","Invalid mixed Boolean.");return value is "true" or "1";
 }
 private static NativeType MixedComplexType(XElement source,string? name,string ns)
 {
  var mixed=ReadMixedContent(source);return new NativeType(name,!mixed,name is null?"":ns,isMixed:mixed);
 }
 private NativeElementState ContainerValueState(XElement element, NativeDeclaration declaration,
  NativeType effectiveType, bool applyMixedValueConstraint = false)
 {
  if (effectiveType.MixedContent && declaration.CanonicalDeclaration.ValueConstraint is { } constraint)
  {
   if (applyMixedValueConstraint && constraint.Text is { } schemaText &&
    !HasProvidedElementContent(element))
    return new NativeElementState(declaration, null, StringValue: schemaText, NormalizedStringValue: schemaText)
    {
     EffectiveType = effectiveType,
     IsSchemaSpecified = true
    };

   RequireProvidedElementValue(element, declaration);
   if (constraint.IsFixed) Check(!element.HasElements, "An element with a fixed value cannot have element children.");
  }

  string? text = null;
  if (effectiveType.MixedContent)
  {
   text = element.Value;
   Require(text.Length <= maxStringCharacters!.Value, "Mixed aggregate string capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
  }

  var state = new NativeElementState(declaration, null, StringValue: text) { EffectiveType = effectiveType };
  if (effectiveType.MixedContent) CheckFixedValue(declaration, state);
  return state;
 }
}
