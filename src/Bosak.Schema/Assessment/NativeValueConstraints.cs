// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Compiles scalar element value constraints and compares provided original values.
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
//                      | Charles Korthout | 0.8 | 26-11-2026     | Keep identity value constraints outside the admitted provided-value profile |
//                      | Charles Korthout | 0.9  | 01-12-2026     | Capture bounded lexical value constraints for anyType                                    |
//                      | Charles Korthout | 0.10  | 02-12-2026     | Compare fixed decimal values with selected integer values exactly                       |
//                      | Charles Korthout | 0.11  | 07-12-2026     | Compile mixed fixed values and distinguish empty character nodes.                  |
//                      | Charles Korthout | 0.12  | 07-12-2026     | Share the check for supplied character or element content.                               |
//                      | Charles Korthout | 0.13  | 07-12-2026     | Retain the schema lexical form alongside its compiled floating-point value.              |
//                      | Charles Korthout | 0.14  | 07-12-2026     | Carry schema-supplied optional local fixed attributes on empty validation roots.         |
//                      | Charles Korthout | 0.15  | 08-12-2026     | Qualify default application on empty optional mixed validation roots.                    |
//                      | Charles Korthout | 0.16  | 08-12-2026     | Preserve direct anySimpleType declarations within the bounded compile profile.           |
//                      | Charles Korthout | 0.17  | 08-12-2026     | Apply optional local ID defaults with original owner identity.                           |
//                      | Charles Korthout | 0.18  | 08-12-2026     | Apply paired optional local ID and IDREF defaults on named empty roots.                  |
//                      | Charles Korthout | 0.19  | 26-12-2026     | Admit fixed anonymous scalar-root unions with one built-in IDREFS branch.                |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Numerics;
using System.Xml.Linq;
using Bosak.XPath.Core.Xdm;
namespace Bosak.Schema;

internal sealed record NativeValueConstraint(bool IsFixed,XdmExactDecimal? Decimal,string? Text,bool? Boolean,BigInteger? Integer,XPathDateTime? Date,XdmExactCalendarValue? Calendar,NativeInterchangeValue? Interchange,NativeElementState? Compound,string? Uri,NativeFloatingValue? Floating,NativeDurationValue? Duration,NativeGregorianValue? Gregorian)
{
 internal string? LexicalForm { get; init; }
}
internal sealed class NativeValueConstraintCompilation(NativeNumericLimits limits,int maxStringCharacters,CancellationToken token)
{
 internal NativeNumericLimits Limits=>limits;
 internal int MaxStringCharacters=>maxStringCharacters;
 internal CancellationToken Token=>token;
 internal NativePatternBudget PatternBudget {get;}=new(token);
 internal static NativeValueConstraintCompilation? For(XElement source)=>source.AncestorsAndSelf().Select(e=>e.Annotation<NativeValueConstraintCompilation>()).FirstOrDefault(x=>x is not null);
}

internal sealed partial class NativeDecimalSchema
{
 private static bool HasValueConstraint(XElement source)=>source.Attribute("default") is not null || source.Attribute("fixed") is not null;
 private static bool IsFixedIdRefsUnion(XElement source, NativeType type)
 {
  if (source.Name != Xs + "element" || source.Attribute("fixed") is null ||
      source.Parent is not { } schema || schema.Name != Xs + "schema" ||
      Elements(schema).Count != 1 || Elements(source) is not [var simple] || simple.Name != Xs + "simpleType" ||
      Elements(simple) is not [var union] || union.Name != Xs + "union" || union.HasElements ||
      type.Name is not null || !type.IsUnion || type.UnionMembers.Length < 2) return false;

  // Literal parsing selects the first matching member. Only instance values participate in ID resolution.
  return type.UnionMembers.Count(IsBuiltInIdRefs) == 1 && type.UnionMembers.All(member =>
      IsBuiltInIdRefs(member) || member.NamespaceUri == Xs.NamespaceName && member.Name is not null &&
      !member.IsComplex && !member.IsCompound && !IsIdentityAtomic(member));
 }

 private static NativeValueConstraint? CompileValueConstraint(XElement source,NativeType type,bool allowMixedConstraint=false,bool allowIdentityDefault=false)
 {
  var fixedValue=source.Attribute("fixed");var defaultValue=source.Attribute("default");Check(fixedValue is null || defaultValue is null,"Default and fixed are mutually exclusive.");if(fixedValue is null && defaultValue is null)return null;
  Require(allowIdentityDefault || !ContainsIdentityType(type) || IsFixedIdRefsUnion(source, type),
      "Identity-containing value constraints await separate adoption.",NativeDecimalUnsupportedReason.ValueType);
  Require(!type.IsComplex || type.IsAnyType || allowMixedConstraint && type.MixedContent,"Complex value constraints are outside the provided-content profile.",NativeDecimalUnsupportedReason.DeclarationShape);var text=(fixedValue??defaultValue)!.Value;Require(text.Length<=256,"Value constraint literal capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var context=NativeValueConstraintCompilation.For(source);Require(context is not null,"Value constraint compile context unavailable.",NativeDecimalUnsupportedReason.DeclarationShape);context!.Token.ThrowIfCancellationRequested();
  if (type.MixedContent || IsAnySimpleType(type))
  {
   Require(text.Length <= context.MaxStringCharacters, "Container value constraint literal capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
   return new(fixedValue is not null, Decimal: null, Text: type.MixedContent ? text : null, Boolean: null, Integer: null,
    Date: null, Calendar: null, Interchange: null, Compound: null, Uri: null, Floating: null, Duration: null, Gregorian: null)
   {
    LexicalForm = text
   };
  }

  // This scratch declaration is only a pure literal parser input, never registered or issued as a component.
  var scratch=new NativeDeclaration("literal",type,1,1);var parser=new NativeDecimalSchema(scratch,[],[],context.Limits){maxStringCharacters=context.MaxStringCharacters};var value=parser.AssessScalar(text,scratch,context.PatternBudget,source);
  return new(fixedValue is not null,value.TypedValue,value.StringValue,value.BooleanValue,value.IntegerValue,value.DateValue,value.CalendarValue,value.InterchangeValue,type.IsCompound?value:null,value.UriValue,value.FloatingValue,value.DurationValue,value.GregorianValue)
  {
   LexicalForm = text
  };
 }
 private static bool HasProvidedElementContent(XElement element) =>
  element.Nodes().Any(node => node is XText { Value.Length: > 0 } or XElement);
 private static void RequireProvidedElementValue(XElement element,NativeDeclaration declaration)
 {
  if(declaration.CanonicalDeclaration.ValueConstraint is null)return;
  Require(HasProvidedElementContent(element),"Default/fixed application requires an augmented-node provenance contract.",NativeDecimalUnsupportedReason.DeclarationShape);
 }
 private static bool ConstraintEquals(NativeValueConstraint expected,NativeElementState actual)
 {
  if(expected.Gregorian is { } gregorian && actual.GregorianValue is { } otherGregorian)return gregorian.SameValue(otherGregorian);
  if(expected.Duration is { } duration && actual.DurationValue is { } otherDuration)return duration.SameValue(otherDuration);
  if(expected.Uri is { } uri && actual.UriValue is { } otherUri)return string.Equals(uri,otherUri,StringComparison.Ordinal);
  if(expected.Floating is { } floating && actual.FloatingValue is { } otherFloating)return floating.SameSchemaValue(otherFloating);
  if(expected.Compound is { } compound)return NativeCompoundEquality.Equal(compound,actual);
  if(expected.Interchange is { } interchange && actual.InterchangeValue is { } otherInterchange)return interchange.ValueEquals(otherInterchange);
  if(expected.Decimal is { } a)
  {
   if(actual.TypedValue is { } b)return a.Coefficient==b.Coefficient && a.Scale==b.Scale;
   if(actual.IntegerValue is { } whole)return a.Coefficient==whole*System.Numerics.BigInteger.Pow(10,a.Scale);
  }
  if(expected.Text is { } x && actual.StringValue is { } y)return string.Equals(x,y,StringComparison.Ordinal);
  if(expected.Boolean is { } logical && actual.BooleanValue is { } otherLogical)return logical==otherLogical;
  if(expected.Integer is { } integer && actual.IntegerValue is { } otherInteger)return integer==otherInteger;
  if(expected.Calendar is { } calendar && actual.CalendarValue is { } otherCalendar)return XdmExactCalendarComparison.SameKey(calendar,otherCalendar);
  if(expected.Date is { } date && actual.DateValue is { } otherDate)return NativeDateFacets.Key(date)==NativeDateFacets.Key(otherDate);
  return false;
 }
 private static void CheckFixedValue(NativeDeclaration declaration,NativeElementState actual)
 {
  if(declaration.CanonicalDeclaration.ValueConstraint is { IsFixed:true } constraint)Check(ConstraintEquals(constraint,actual),"Provided value differs from the fixed value.");
 }
}
