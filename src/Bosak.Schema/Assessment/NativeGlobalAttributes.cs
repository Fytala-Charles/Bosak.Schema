// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 November 2026
// PURPOSE              : Compiles closed global attributes with private per-schema reference context.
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
//                      | Charles Korthout | 0.2   | 25-11-2026     | Validate provided effective attribute constraints and fixed override identity |
//                      | Charles Korthout | 0.3 | 26-11-2026     | Admit bounded empty groups and original anonymous attribute types |
//                      | Charles Korthout | 0.4 | 26-11-2026     | Retain source declaration order independently from hashed attribute lookup |
//                      | Charles Korthout | 0.5   | 15-12-2026     | Resolve imported global attributes by their source namespace.                            |
//                      | Charles Korthout | 0.6   | 15-12-2026     | Preserve implicit anySimpleType on imported XML attributes.                              |
//                      | Charles Korthout | 0.7   | 21-12-2026     | Keep the canonical anySimpleType on imported choice attribute declarations.              |
//                      | Charles Korthout | 0.8   | 21-12-2026     | Preserve anySimpleType on a global attribute referenced by a string extension.           |
//                      | Charles Korthout | 0.9   | 22-12-2026     | Retain the declaration inheritance flag for bounded chapter selectors.                   |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;
namespace Bosak.Schema;

internal sealed class NativeAttributeDeclarations(ImmutableDictionary<XName, NativeDeclaration> declarations, ImmutableArray<NativeDeclaration> sourceOrder)
{
 internal ImmutableDictionary<XName, NativeDeclaration> Declarations { get; } = declarations;
 internal ImmutableArray<NativeDeclaration> Values { get; } = sourceOrder;
 internal static NativeAttributeDeclarations? For(XElement source) => source.AncestorsAndSelf()
  .Select(e => e.Annotation<NativeAttributeDeclarations>()).FirstOrDefault(c => c is not null);
}

internal sealed partial class NativeDecimalSchema
{
 private static bool PrepareStringAttributeReference(XElement schema, XElement definition, XName key)
 {
  if (key.NamespaceName.Length != 0 || schema.Attribute("targetNamespace") is not null ||
      schema.Attribute("defaultAttributes") is not null || Elements(schema).Count != 3 ||
      HasValueConstraint(definition) || Elements(definition).Count != 0 ||
      schema.Elements(Xs + "element").ToArray() is not [var owner] ||
      schema.Elements(Xs + "complexType").ToArray() is not [var type] ||
      owner.Attribute("type") is null || ResolveTypeName(owner) != XName.Get(Name(type)) ||
      Elements(type) is not [var content] || content.Name != Xs + "simpleContent" ||
      Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
      extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "string" ||
      Elements(extension) is not [var use] || use.Name != Xs + "attribute" ||
      use.Attribute("ref") is null || AttributeReferenceName(use) != key || HasValueConstraint(use) ||
      Collapse((string?)use.Attribute("use") ?? "optional") != "optional")
   return false;

  var declared = definition.Attribute("type") is null ? Xs + "anySimpleType" : ResolveTypeName(definition);
  if (declared != Xs + "anySimpleType" && declared != Xs + "string") return false;

  // Foreign component metadata is not an instance attribute or a namespace binding.
  foreach (var attribute in type.Attributes().Where(a => !a.IsNamespaceDeclaration &&
      a.Name.Namespace != XNamespace.None && a.Name.Namespace != Xs && a.Name.Namespace != Versioning &&
      a.Name.Namespace != XNamespace.Xml && a.Name.NamespaceName != "http://www.w3.org/2001/XMLSchema-instance").ToArray())
   attribute.Remove();
  return declared == Xs + "anySimpleType";
 }

 private static NativeAttributeDeclarations CompileGlobalAttributeDeclarations(XElement schema, string targetNamespace,
  NativeType decimalType, NativeType? stringType, NativeType? booleanType, NativeType? integerType,
  Dictionary<XName, NativeType> simple, CancellationToken token)
 {
  var definitions=Elements(schema).Where(e=>e.Name==Xs+"attribute").ToArray();
  Require(definitions.Length<=16,"Global attribute declaration capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var choiceNamespace = definitions.Any(d => d.Annotation<NativeImportedTypeNamespace>() is not null)
      ? ChoiceAttributeNamespace(schema) : null;
  var declarations=ImmutableDictionary.CreateBuilder<XName,NativeDeclaration>();
  var ordered=ImmutableArray.CreateBuilder<NativeDeclaration>();
  foreach(var definition in definitions)
  {
   token.ThrowIfCancellationRequested();
   var inherited = false;
   if (definition.Attribute("inheritable") is { } flag)
   {
    Attributes(definition, "name", "type", "inheritable");
    Require(targetNamespace.Length == 0 && definitions.Length == 1 && Elements(schema).Count == 3 &&
        schema.Elements(Xs + "element").Count() == 2 &&
        schema.Elements(Xs + "element").Any(e => e.Elements(Xs + "alternative").Count() is 2 or 3) &&
        definition.Attribute("type") is not null &&
        (ResolveTypeName(definition) == Xs + "string" || ResolveTypeName(definition) == Xs + "language"),
        "Global inheritance requires a chapter selector.", NativeDecimalUnsupportedReason.Attributes);
    var value = Collapse(flag.Value);
    Check(value is "true" or "1" or "false" or "0", "Invalid global inheritable flag.");
    inherited = value is "true" or "1";
   }
   else Attributes(definition,"name","type","default","fixed");
   Require(Elements(definition).Count==0 || definition.Attribute("type") is null && Elements(definition).Count==1 && Elements(definition)[0].Name==Xs+"simpleType","Global attribute children are outside the profile.",NativeDecimalUnsupportedReason.DeclarationShape);
   var name=Name(definition,NativeDecimalUnsupportedReason.DeclarationShape);
   Require(name.Length<=256,"Global attribute name capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
   var ns = DefinitionNamespace(definition, targetNamespace);
   var xmlLibrary = definition.Annotation<NativeImportedTypeNamespace>()?.NamespaceUri == XNamespace.Xml.NamespaceName;
   Require(name!="xmlns" && (xmlLibrary || ns is not "http://www.w3.org/2000/xmlns/" and not "http://www.w3.org/2001/XMLSchema-instance" and not "http://www.w3.org/XML/1998/namespace"),
    "Reserved global attribute declaration.",NativeDecimalUnsupportedReason.Attributes);
   var key=XName.Get(name,ns);Check(!declarations.ContainsKey(key),"Duplicate global attribute declaration.");
   var implicitReference = stringType is not null && PrepareStringAttributeReference(schema, definition, key);
   var type = implicitReference ||
       (xmlLibrary || ns == choiceNamespace) && definition.Attribute("type") is null && Elements(definition).Count == 0
       ? AnyTypeCompilation(definition).UseSimpleType()
       : ResolveScalarType(definition,decimalType,stringType,booleanType,integerType,simple);
   var declaration=new NativeDeclaration(name,type,0,1,ns,isAttribute:true){ValueConstraint=CompileAttributeConstraint(definition,type), IsInheritable=inherited};
   declarations.Add(key,declaration);ordered.Add(declaration);
  }
  var context=new NativeAttributeDeclarations(declarations.ToImmutable(),ordered.ToImmutable());schema.AddAnnotation(context);return context;
 }
 private static XName AttributeReferenceName(XElement reference)
 {
  var raw=(string?)reference.Attribute("ref") ?? "";
  Require(raw.Length<=256,"Attribute reference QName capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
  var text=Collapse(raw);var parts=text.Split(':');Check(parts.Length is 1 or 2 && parts.All(p=>p.Length!=0),"Invalid attribute reference QName.");
  try{foreach(var part in parts)XmlConvert.VerifyNCName(part);}
  catch(Exception e) when(e is XmlException or ArgumentException){throw new NativeProfileException(NativeOutcome.Invalid,"Invalid attribute reference QName.");}
  var ns=parts.Length==1?reference.GetDefaultNamespace().NamespaceName:reference.GetNamespaceOfPrefix(parts[0])?.NamespaceName;
  Check(ns is not null,"Unbound attribute reference prefix.");return XName.Get(parts[^1],ns!);
 }
}
