// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Filters bounded version conditions before native schema construction.
// SPECIAL NOTES        : Bounded native version conditions; no general configuration or PSVI claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 28-11-2026     | Adopt bounded conditional-inclusion version filtering                                                |
//                      | Charles Korthout | 0.2   | 14-12-2026     | Evaluate empty type and facet availability lists before schema construction.             |
//                      | Charles Korthout | 0.3   | 15-12-2026     | Ignore unknown versioning metadata on assertion facets.                                  |
//                      | Charles Korthout | 0.4   | 15-12-2026     | Preserve case-sensitive controls on alternatives and complex types.                      |
//                      | Charles Korthout | 0.5   | 21-12-2026     | Ignore unknown versioning metadata on totalDigits while preserving all six controls.     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Bosak.Schema;
internal sealed partial class NativeDecimalSchema
{
    private static readonly XNamespace Versioning = "http://www.w3.org/2007/XMLSchema-versioning";
    private sealed record NativeConditionalControl;
    private static void PrepareConditionalInclusion(XElement root, CancellationToken token)
    {
        int? Bound(XElement element, string name)
        {
            if(element.Attribute(Versioning+name) is not { } attribute) return null;
            var text=Collapse(attribute.Value);
            Require(text.Length<=256,"Version condition representation exceeds 256 characters.",NativeDecimalUnsupportedReason.RepresentationCapacity);
            Check(Regex.IsMatch(text,@"^[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)$",RegexOptions.CultureInvariant,TimeSpan.FromSeconds(1)),"Version condition is not xs:decimal.");
            var dot=text.IndexOf('.');var scale=dot<0?0:text.Length-dot-1;
            var coefficient=BigInteger.Parse(text.Replace(".",""),NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture);
            return (coefficient*10).CompareTo(11*BigInteger.Pow(10,scale));
        }
        void Visit(XElement element)
        {
            token.ThrowIfCancellationRequested();
            var min=Bound(element,"minVersion");var max=Bound(element,"maxVersion");
            if (min > 0 || max <= 0 ||
                IsEmptyList(element.Attribute(Versioning + "typeUnavailable")) ||
                IsEmptyList(element.Attribute(Versioning + "facetUnavailable")))
            {
                if(!ReferenceEquals(element,root)){element.Remove();return;}
                element.RemoveNodes();
                foreach(var attribute in element.Attributes().ToArray())
                    if(!attribute.IsNamespaceDeclaration && attribute.Name!="targetNamespace" && attribute.Name!=Versioning+"minVersion" && attribute.Name!=Versioning+"maxVersion")attribute.Remove();
                element.AddAnnotation(new NativeConditionalControl());return;
            }
            var typeAvailable = element.Attribute(Versioning + "typeAvailable");
            if (IsEmptyList(typeAvailable)) typeAvailable!.Remove();
            var facetAvailable = element.Attribute(Versioning + "facetAvailable");
            if (IsEmptyList(facetAvailable)) facetAvailable!.Remove();
            if (element.Name == Xs + "assertion" || element.Name == Xs + "totalDigits" ||
                element.Name == Xs + "alternative" || element.Name == Xs + "complexType")
            {
                // Section 4.2.2 permits extension metadata. Keep all six controls case-sensitive.
                foreach (var attribute in element.Attributes().Where(a => a.Name.Namespace == Versioning &&
                    a.Name.LocalName is not ("minVersion" or "maxVersion" or "typeAvailable" or
                        "typeUnavailable" or "facetAvailable" or "facetUnavailable")).ToArray())
                    attribute.Remove();
            }
            Require(element.Attributes().All(a=>a.Name.Namespace!=Versioning || a.Name.LocalName is "minVersion" or "maxVersion"),"Version availability or extension condition outside this bounded profile.",NativeDecimalUnsupportedReason.Attributes);
            if(min is not null || max is not null)element.AddAnnotation(new NativeConditionalControl());
            foreach(var child in element.Elements().ToArray())Visit(child);
        }
        Visit(root);
    }

    private static bool IsEmptyList(XAttribute? attribute) =>
        attribute is not null && attribute.Value.All(character => character is ' ' or '\t' or '\r' or '\n');
}
