// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Validates provided attribute constraints while preserving canonical declaration uses.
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
//                      | Charles Korthout | 0.2   | 25-11-2026     | Admit bounded exact native calendar values and original typed transport |
//                      | Charles Korthout | 0.3   | 25-11-2026     | Add bounded binary and namespace-sensitive QName transport |
//                      | Charles Korthout | 0.4   | 25-11-2026     | Transport ordered compound items with original member provenance |
//                      | Charles Korthout | 0.5   | 26-11-2026     | Preserve native URI and IEEE floating-point datatype values |
//                      | Charles Korthout | 0.6   | 26-11-2026     | Preserve bounded exact native duration values and provenance |
//                      | Charles Korthout | 0.7   | 26-11-2026     | Add bounded native Gregorian fragments with original typed provenance |
//                      | Charles Korthout | 0.8   | 07-12-2026     | Carry schema-supplied optional local fixed attributes on empty validation roots.         |
//                      | Charles Korthout | 0.9   | 08-12-2026     | Carry schema-supplied local union defaults on admitted simple-content children.          |
//                      | Charles Korthout | 0.10  | 08-12-2026     | Apply optional local ID defaults with original owner identity.                           |
//                      | Charles Korthout | 0.11  | 08-12-2026     | Apply optional local ID defaults on qualified named validation roots.                    |
//                      | Charles Korthout | 0.12  | 08-12-2026     | Apply paired optional local ID and IDREF defaults on named empty roots.                  |
//                      | Charles Korthout | 0.13  | 08-12-2026     | Apply optional local IDREFS defaults on admitted anonymous empty roots.                  |
//                      | Charles Korthout | 0.14  | 08-12-2026     | Apply optional local ID defaults on the admitted named nested sequence.                  |
//                      | Charles Korthout | 0.15  | 08-12-2026     | Preserve implicit anySimpleType and compare supplied fixed attribute text.               |
//                      | Charles Korthout | 0.16  | 08-12-2026     | Apply optional implicit fixed attribute values on their original child.                  |
//                      | Charles Korthout | 0.17  | 08-12-2026     | Preserve implicit anySimpleType on local attributes in the grouped choice profile.       |
//                      | Charles Korthout | 0.18  | 08-12-2026     | Apply omitted optional grouped fixed values on their original child.                     |
//                      | Charles Korthout | 0.19  | 08-12-2026     | Apply optional fixed country on admitted purchase-order addresses.                       |
//                      | Charles Korthout | 0.20  | 26-12-2026     | Refuse entity values without DTD-backed entity information.                              |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
 private static bool IsOptionalDirectAttribute(XElement attribute) =>
  attribute.Name == Xs + "attribute" && attribute.Attribute("ref") is null &&
  Collapse((string?)attribute.Attribute("use") ?? "optional") == "optional";

 private static void AttributeConstraintRepresentation(XElement source)
 {
  var use=Collapse((string?)source.Attribute("use")??"optional");Check(source.Attribute("default") is null || use=="optional","Explicit default requires optional attribute use.");Check(source.Attribute("fixed") is null || use!="prohibited","Explicit fixed cannot use prohibited.");
 }
 private static NativeValueConstraint? CompileAttributeConstraint(XElement source,NativeType type,NativeDeclaration? global=null,bool allowIdentityDefault=false)
 {
  AttributeConstraintRepresentation(source);var constraint=CompileValueConstraint(source,type,allowIdentityDefault:allowIdentityDefault);
  if(global?.ValueConstraint is { IsFixed:true } declared && constraint is not null)Check(constraint.IsFixed && ConstraintIdentical(declared,constraint),"A use-local override of global fixed must be fixed and identical.");return constraint;
 }
 private static bool ConstraintIdentical(NativeValueConstraint expected,NativeValueConstraint other)
 {
  if(expected.Gregorian is { } gregorian && other.Gregorian is { } otherGregorian)return gregorian.IdenticalValue(otherGregorian);
  if(expected.Duration is { } duration && other.Duration is { } otherDuration)return duration.SameValue(otherDuration);
  if(expected.Uri is { } uri && other.Uri is { } otherUri)return string.Equals(uri,otherUri,StringComparison.Ordinal);
  if(expected.Floating is { } floating && other.Floating is { } otherFloating)return floating.SameSchemaValue(otherFloating);
  if(expected.Compound is { } compound && other.Compound is { } otherCompound)return NativeCompoundEquality.Equal(compound,otherCompound);
  if(expected.Interchange is { } interchange && other.Interchange is { } otherInterchange)return interchange.ValueEquals(otherInterchange);
  if(expected.Calendar is { } calendar && other.Calendar is { } otherCalendar)return calendar.Equals(otherCalendar);
  if(expected.Date is { } date && other.Date is { } otherDate)return date.Year==otherDate.Year && date.Month==otherDate.Month && date.Day==otherDate.Day && date.HasTimezone==otherDate.HasTimezone && date.TimezoneOffsetMinutes==otherDate.TimezoneOffsetMinutes;
  if(expected.Decimal is { } a && other.Decimal is { } b)return a.Coefficient==b.Coefficient && a.Scale==b.Scale;
  if(expected.Text is { } x && other.Text is { } y)return string.Equals(x,y,StringComparison.Ordinal);
  if(expected.Boolean is { } logical && other.Boolean is { } otherLogical)return logical==otherLogical;
  if(expected.Integer is { } integer && other.Integer is { } otherInteger)return integer==otherInteger;
  return false;
 }
 private static NativeValueConstraint? EffectiveAttributeConstraint(NativeDeclaration use)=>use.ValueConstraint ?? use.CanonicalDeclaration.ValueConstraint;
 private NativeElementState? TryAssessOmittedLocalFixedAttribute(NativeDeclaration use, NativePatternBudget budget, XElement owner)
 {
  if (use.NamespaceUri.Length != 0 || !ReferenceEquals(use, use.CanonicalDeclaration) ||
      use.Type.NamespaceUri != Xs.NamespaceName || use.Type.Name is not ("int" or "string" or "boolean") ||
      use.ValueConstraint is not { IsFixed: true, LexicalForm: { } lexical })
   return null;

  return AssessAttributeValue(lexical, use, budget, owner) with
      { IsSchemaSpecified = true, SchemaSpecifiedLexicalForm = lexical };
 }

 private static bool IsBuiltInId(NativeType type) =>
  type.Name == "ID" && type.NamespaceUri == Xs.NamespaceName && type.TextKind == NativeTextKind.ID;

 private static bool IsBuiltInIdRef(NativeType type) =>
  type.Name == "IDREF" && type.NamespaceUri == Xs.NamespaceName && type.TextKind == NativeTextKind.IDREF;

 private static bool IsBuiltInIdRefs(NativeType type) =>
  type.Name == "IDREFS" && type.NamespaceUri == Xs.NamespaceName &&
  type.ListItemType is { } item && IsBuiltInIdRef(item);

 private static XElement? FindEmptyRootIdRefsDefault(XElement[] attributes, string attributeForm)
 {
  if (attributes.Length is not (1 or 2) ||
      !attributes.All(attribute => attribute.Name == Xs + "attribute" &&
          attribute.Attribute("ref") is null && attribute.Attribute("type") is not null &&
          Form(attribute, "form", attributeForm) == "unqualified"))
   return null;

  var idRefs = attributes.Where(attribute => ResolveTypeName(attribute) == Xs + "IDREFS").ToArray();
  if (idRefs is not [var declared] || declared.Attribute("default") is null ||
      !attributes.All(attribute => ReferenceEquals(attribute, declared) ||
          ResolveTypeName(attribute) == Xs + "ID" && !HasValueConstraint(attribute)))
   return null;

  return declared;
 }

 private static XElement? FindNamedRootIdDefault(XElement complex, NativeDeclaration owner, NativeDeclaration? child,
     XElement[] attributes)
 {
  if (owner.Type.Name is null || owner.Type.MixedContent ||
      complex.Parent?.Name != Xs + "schema" || complex.Parent.Attribute("defaultAttributes") is not null ||
      child is null || !IsRequiredLocalIdRef(child) ||
      attributes is not [var attribute] || attribute.Name != Xs + "attribute" ||
      attribute.Attribute("ref") is not null || attribute.Attribute("default") is null)
   return null;

  return attribute;
 }

 private static bool IsRequiredLocalIdRef(NativeDeclaration child) =>
  child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null } &&
  IsBuiltInIdRef(child.Type) && ReferenceEquals(child, child.CanonicalDeclaration);

 private static bool AllowsMultipleNestedIdDefaults(XElement complex, NativeDeclaration owner,
     ImmutableArray<NativeDeclaration> children, XElement[] attributes, string attributeForm) =>
  owner.Type.Name is not null && !owner.Type.MixedContent &&
  complex.Parent is { } schema && schema.Name == Xs + "schema" && schema.Attribute("defaultAttributes") is null &&
  children.Length == 2 && children.All(IsRequiredLocalIdRef) &&
  attributes.Length == 2 && attributes.All(attribute =>
      attribute.Name == Xs + "attribute" && attribute.Attribute("ref") is null &&
      attribute.Attribute("type") is not null && ResolveTypeName(attribute) == Xs + "ID" &&
      Collapse((string?)attribute.Attribute("use") ?? "optional") == "optional" &&
      Form(attribute, "form", attributeForm) == "unqualified");

 private static NativeElementState? OmittedLocalIdentityDefault(NativeDeclaration use)
 {
  if (use.NamespaceUri.Length != 0 || !ReferenceEquals(use, use.CanonicalDeclaration) ||
      use.ValueConstraint is not { IsFixed: false, LexicalForm: { } lexical } constraint)
   return null;

  var value = IsBuiltInIdRefs(use.Type) ? constraint.Compound :
      (IsBuiltInId(use.Type) || IsBuiltInIdRef(use.Type)) && constraint.Text is { } text
       ? new NativeElementState(use, null, StringValue: text, NormalizedStringValue: text)
       : null;
  return value is null ? null : value with
      { Declaration = use, IsSchemaSpecified = true, SchemaSpecifiedLexicalForm = lexical };
 }

 private NativeElementState? TryAssessOmittedImplicitFixedAttribute(NativeDeclaration use, NativeDecimalSchema plan,
     NativePatternBudget budget, XElement owner)
 {
  if (plan.Root.Type is not { Name: not null, EmptyContent: true } || use.NamespaceUri.Length == 0 ||
      !ReferenceEquals(use, use.CanonicalDeclaration) || !IsAnySimpleType(use.Type) ||
      use.ValueConstraint is not { IsFixed: true, LexicalForm: { } lexical } ||
      plan.AttributeUses.Length != 1 && !AdmitsGroupedComplexChoiceBranch(plan))
   return null;

  return AssessAttributeValue(lexical, use, budget, owner) with
      { IsSchemaSpecified = true, SchemaSpecifiedLexicalForm = lexical };
 }

 private NativeElementState? TryAssessOmittedPurchaseCountry(NativeDeclaration use, NativeDecimalSchema plan,
     NativePatternBudget budget, XElement owner)
 {
  if (use is not { Name: "country", NamespaceUri: "", MinOccurs: 0,
      Type: { Name: "NMTOKEN", NamespaceUri: "http://www.w3.org/2001/XMLSchema" },
      ValueConstraint: { IsFixed: true, LexicalForm: { } lexical } } ||
      !ReferenceEquals(use, use.CanonicalDeclaration) || plan.Root.Type.Name is null ||
      plan.AttributeUses.Length != 1 || !IsPurchaseAddressSequence(plan))
   return null;

  return AssessAttributeValue(lexical, use, budget, owner) with
      { IsSchemaSpecified = true, SchemaSpecifiedLexicalForm = lexical };
 }

 private static NativeElementState? OmittedLocalAttributeDefault(NativeDeclaration use, NativeType ownerType, bool allowMultipleIdDefaults) =>
  ownerType.AllowsLocalUnionAttributeDefaults ? OmittedLocalUnionAttributeDefault(use) :
  ownerType.ContentType is not null || allowMultipleIdDefaults ? OmittedLocalIdentityDefault(use) : null;

 private static NativeElementState? OmittedLocalUnionAttributeDefault(NativeDeclaration use)
 {
  if (use.NamespaceUri.Length != 0 || !ReferenceEquals(use, use.CanonicalDeclaration) ||
      use.Type is not { IsUnion: true, Name: not null } ||
      use.ValueConstraint is not { IsFixed: false, LexicalForm: { } lexical, Compound: { } value } ||
      !use.Type.UnionMembers.All(member => member is
          { Name: not null, IsCompound: false, BaseName: { LocalName: "boolean" or "int" or "string", NamespaceName: "http://www.w3.org/2001/XMLSchema" } }))
   return null;

  return value with { Declaration = use, IsSchemaSpecified = true, SchemaSpecifiedLexicalForm = lexical };
 }

 private static void RequireUnconstrainedAttributeAbsence(NativeDeclaration use)=>Require(EffectiveAttributeConstraint(use) is null,"Default/fixed attribute application requires augmented original attribute nodes.",NativeDecimalUnsupportedReason.DeclarationShape);
 private NativeElementState AssessAttributeValue(string text,NativeDeclaration use,NativePatternBudget budget,XElement? scope = null)
 {
  Require(use.Type.NamespaceUri != Xs.NamespaceName || use.Type.Name is not ("ENTITY" or "ENTITIES"),
      "Entity attributes require DTD information.", NativeDecimalUnsupportedReason.ValueType);
  if (IsAnySimpleType(use.Type))
  {
   Require(text.Length <= maxStringCharacters!.Value, "String capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
   if (EffectiveAttributeConstraint(use) is { IsFixed: true, LexicalForm: { } lexical })
    Check(string.Equals(text, lexical, StringComparison.Ordinal), "Provided attribute differs from its effective fixed value.");
   return new NativeElementState(use, null, StringValue: text, NormalizedStringValue: text)
       { ActualAtomicType = UntypedAtomicType };
  }

  var value=AssessScalar(text,use,budget,scope);if(EffectiveAttributeConstraint(use) is { IsFixed:true } constraint)Check(ConstraintEquals(constraint,value),"Provided attribute differs from its effective fixed value.");return value;
 }
}
