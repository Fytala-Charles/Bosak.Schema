// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Verifies bounded strict suffix validation through both owned native facades.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 28-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 02-12-2026     | Assess the unchanged open010 pair through both facades                                  |
//                      | Charles Korthout | 0.3   | 02-12-2026     | Assess the unchanged open011 and open012 fixtures through both facades                   |
//                      | Charles Korthout | 0.4   | 02-12-2026     | Verify mixed text and suffix matching in the open013 fixture                           |
//                      | Charles Korthout | 0.5   | 02-12-2026     | Verify the unchanged open007 interleave fixtures through both facades                 |
//                      | Charles Korthout | 0.6   | 02-12-2026     | Verify the unchanged named interleave fixture through both facades                       |
//                      | Charles Korthout | 0.7   | 10-12-2026     | Verify the suffix boundary for named all groups                                           |
//                      | Charles Korthout | 0.8   | 10-12-2026     | Verify overlapping lax suffix attribution and declaration lookup                        |
//                      | Charles Korthout | 0.9   | 10-12-2026     | Verify wildcard placement and attribution in named all interleave.                      |
//                      | Charles Korthout | 0.10  | 10-12-2026     | Verify nested interleaved extension and child facts through both facades.                |
//                      | Charles Korthout | 0.11  | 10-12-2026     | Verify closed restriction under its nested owner through both facades.                   |
//                      | Charles Korthout | 0.12  | 11-12-2026     | Verify the bounded inline lax suffix on both facades.                                    |
//                      | Charles Korthout | 0.13  | 12-12-2026     | Verify bounded inline all suffix counts and document defaults.                           |
//                      | Charles Korthout | 0.14  | 12-12-2026     | Verify explicit and implicit document-default interleave.                                |
//                      | Charles Korthout | 0.15  | 12-12-2026     | Verify closed date simple content under a document suffix.                               |
//                      | Charles Korthout | 0.16  | 12-12-2026     | Verify implicit empty-owner attributes and bounded division assertions.                 |
//                      | Charles Korthout | 0.17  | 12-12-2026     | Verify date restrictions, bounded references and assertion context.                     |
//                      | Charles Korthout | 0.18  | 12-12-2026     | Verify finite bounds on the original singleton inner sequence.                           |
//                      | Charles Korthout | 0.19  | 12-12-2026     | Verify implicit inner attributes and bounded repeated references.                        |
//                      | Charles Korthout | 0.20  | 12-12-2026     | Verify isolated and combined bounded inner-owner assertions.                              |
//                      | Charles Korthout | 0.21  | 12-12-2026     | Verify finite named restrictions and inherited assertions.                               |
//                      | Charles Korthout | 0.22  | 12-12-2026     | Verify unbounded named restriction occurrence and assessment budgets.                   |
//                      | Charles Korthout | 0.23  | 12-12-2026     | Verify omitted attribute types on the finite temporal reference owners.                |
//                      | Charles Korthout | 0.24  | 12-12-2026     | Verify finite inherited temporal type selection.                                         |
//                      | Charles Korthout | 0.25  | 13-12-2026     | Verify the unbounded temporal reference assessment limit.                               |
//                      | Charles Korthout | 0.26  | 13-12-2026     | Verify finite chapter alternative bodies and the explicit error default.                |
//                      | Charles Korthout | 0.27  | 13-12-2026     | Verify finite inherited chapter selection and physical precedence.                      |
//                      | Charles Korthout | 0.28  | 13-12-2026     | Verify shared capacity across the two original chapter references.                      |
//                      | Charles Korthout | 0.29  | 13-12-2026     | Verify strict local namespace lookup and singleton occurrence.                          |
//                      | Charles Korthout | 0.30  | 13-12-2026     | Verify named string content on a strict local wildcard prefix.                          |
//                      | Charles Korthout | 0.31  | 13-12-2026     | Verify typed global strict dispatch and content assertions.                             |
//                      | Charles Korthout | 0.32  | 13-12-2026     | Verify equal and unequal type tables at a strict wildcard overlap.                     |
//                      | Charles Korthout | 0.33  | 13-12-2026     | Verify exact named lax interleave exclusions before global lookup.                      |
//                      | Charles Korthout | 0.34  | 13-12-2026     | Verify disjoint lax interleave around a required named empty child.                       |
//                      | Charles Korthout | 0.35  | 13-12-2026     | Verify particle attribution before same-name lax wildcard fallback.                      |
//                      | Charles Korthout | 0.36  | 13-12-2026     | Verify source default interleave with an independently closed named empty child.          |
//                      | Charles Korthout | 0.37  | 13-12-2026     | Verify finite named sequence lax suffix through both compilation routes and facades.      |
//                      | Charles Korthout | 0.38  | 13-12-2026     | Verify finite named skip suffix and suppression of global lookup.                         |
//                      | Charles Korthout | 0.39  | 14-12-2026     | Verify the unbounded leading skip suffix base and its shared child budget.              |
//                      | Charles Korthout | 0.40  | 14-12-2026     | Verify named suffix restriction contracts through both routes and facades.             |
//                      | Charles Korthout | 0.41  | 14-12-2026     | Verify finite nested descendant counts through both routes and facades.                |
//                      | Charles Korthout | 0.42  | 14-12-2026     | Verify nested descendant assertions cannot see ancestors or sibling owners.             |
//                      | Charles Korthout | 0.43  | 14-12-2026     | Verify descendant assertions added by a finite named extension.                       |
//                      | Charles Korthout | 0.44  | 14-12-2026     | Verify named extension inheritance of a base descendant assertion.                     |
//                      | Charles Korthout | 0.45  | 14-12-2026     | Verify bounded optional named cycles and illegal instance edges.                        |
//                      | Charles Korthout | 0.46  | 14-12-2026     | Verify finite repeated cycle edges and the shared traversal capacity.                   |
//                      | Charles Korthout | 0.47  | 14-12-2026     | Verify unbounded recursive occurrence and the shared traversal capacity.                |
//                      | Charles Korthout | 0.48  | 14-12-2026     | Verify ordered recursive particles, independent bounds and omitted members.             |
//                      | Charles Korthout | 0.49  | 14-12-2026     | Verify distinct named recursive targets and their original return edges.                 |
//                      | Charles Korthout | 0.50  | 14-12-2026     | Verify recursive extension-local and inherited descendant assertions.                   |
//                      | Charles Korthout | 0.51  | 14-12-2026     | Verify disjoint skip interleave and sibling exclusions on named string sequences.        |
//                      | Charles Korthout | 0.52  | 19-12-2026     | Cover ordered and unordered sibling skip particles, values and limits.                   |
//                      | Charles Korthout | 0.53  | 19-12-2026     | Check required local lax tails and governing type compatibility.                        |
//                      | Charles Korthout | 0.54  | 20-12-2026     | Check repeated child parity, name binding and independent inner assertions.             |
//                      | Charles Korthout | 0.55  | 20-12-2026     | Exercise decimal message selection, typed reads and aggregate limits.                   |
//                      | Charles Korthout | 0.56  | 20-12-2026     | Check string switch selection, original values and prohibited attributes.               |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;
namespace Bosak.Schema.PublicConsumer.Tests;
/// <summary>Checks bounded strict suffix validation and original typed reads through both facades.</summary>
public sealed class NativeStrictSuffixConsumerTests
{
    private const string FiniteNamedRestrictionSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="baseType">
            <xs:sequence><xs:element name="baseElement" minOccurs="0" maxOccurs="4"/></xs:sequence>
            <xs:attribute name="attr" type="xs:string"/>
          </xs:complexType>
          <xs:complexType name="derivedType">
            <xs:complexContent>
              <xs:restriction base="baseType">
                <xs:sequence><xs:element name="baseElement" minOccurs="0" maxOccurs="4"/></xs:sequence>
                <xs:attribute name="attr" type="xs:string"/>
              </xs:restriction>
            </xs:complexContent>
          </xs:complexType>
          <xs:element name="root" type="derivedType"/>
        </xs:schema>
        """;

    /// <summary>Qualifies the finite named restriction independently of assertions.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteNamedRestrictionWithoutAssertions(bool catalog)
    {
        AssertNestedSequence(FiniteNamedRestrictionSchema, """<root attr="  original  "/>""", "Valid", catalog);
        AssertNestedSequence(FiniteNamedRestrictionSchema,
            "<root><baseElement/><baseElement/><baseElement/><baseElement/></root>", "Valid", catalog);
        AssertNestedSequence(FiniteNamedRestrictionSchema,
            "<root><baseElement/><baseElement/><baseElement/><baseElement/><baseElement/></root>", "Invalid", catalog);
        var source = XElement.Parse(FiniteNamedRestrictionSchema);
        var xs = source.Name.Namespace;
        source.Descendants(xs + "element").First().SetAttributeValue("maxOccurs", "3");
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
    }

    /// <summary>Qualifies the base presence assertion on the base type and on the restriction.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteNamedRestrictionInheritedAssertion(bool catalog)
    {
        var source = XElement.Parse(FiniteNamedRestrictionSchema);
        var xs = source.Name.Namespace;
        var basis = source.Elements(xs + "complexType").First();
        basis.Add(new XElement(xs + "assert", new XAttribute("test", "@attr")));
        var root = source.Element(xs + "element")!;
        root.SetAttributeValue("type", "baseType");
        AssertNestedSequence(source.ToString(), """<root attr=""/>""", "Valid", catalog);
        AssertNestedSequence(source.ToString(), "<root/>", "Invalid", catalog);
        root.SetAttributeValue("type", "derivedType");
        AssertNestedSequence(source.ToString(), """<root attr=""/>""", "Valid", catalog);
        AssertNestedSequence(source.ToString(), "<root/>", "Invalid", catalog);
    }

    /// <summary>Qualifies the derived assertion and isolates a failure from the inherited assertion.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteNamedRestrictionDerivedAssertion(bool catalog)
    {
        var source = XElement.Parse(FiniteNamedRestrictionSchema);
        var xs = source.Name.Namespace;
        var restriction = source.Descendants(xs + "restriction").Single();
        var derivedAssertion = new XElement(xs + "assert",
            new XAttribute("test", "(@attr = 'present' and count(./baseElement) eq 0) or (@attr = 'absent')"));
        restriction.Add(derivedAssertion);
        AssertNestedSequence(source.ToString(), """<root attr="present"/>""", "Valid", catalog);
        AssertNestedSequence(source.ToString(), """<root attr="present"><baseElement/></root>""", "Invalid", catalog);
        AssertNestedSequence(source.ToString(), """<root attr="absent"><baseElement/></root>""", "Valid", catalog);
        source.Elements(xs + "complexType").First().Add(new XElement(xs + "assert", new XAttribute("test", "@attr")));
        AssertNestedSequence(source.ToString(), """<root attr="present"/>""", "Valid", catalog);
        AssertNestedSequence(source.ToString(), """<root attr="present"><baseElement/></root>""", "Invalid", catalog);
        derivedAssertion.SetAttributeValue("test", "count(./baseElement) eq 0");
        AssertNestedSequence(source.ToString(), "<root/>", "Invalid", catalog);
        source.Elements(xs + "complexType").First().Element(xs + "assert")!.Remove();
        AssertNestedSequence(source.ToString(), "<root/>", "Valid", catalog);
        derivedAssertion.SetAttributeValue("xpathDefaultNamespace", "urn:different");
        AssertNestedSequence(source.ToString(), "", "Unsupported", catalog, compileOnly: true);
    }


    /// <summary>Qualifies unbounded anyType occurrences within the shared assessment budget.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UnboundedNamedRestrictionBudget(bool catalog)
    {
        var source = XElement.Parse(FiniteNamedRestrictionSchema);
        var xs = source.Name.Namespace;
        var basis = source.Elements(xs + "complexType").First();
        var restriction = source.Descendants(xs + "restriction").Single();
        var baseParticle = basis.Descendants(xs + "element").Single();
        var derivedParticle = restriction.Descendants(xs + "element").Single();
        baseParticle.SetAttributeValue("maxOccurs", "unbounded");
        derivedParticle.SetAttributeValue("maxOccurs", "unbounded");
        basis.Add(new XElement(xs + "assert", new XAttribute("test", "@attr")));
        restriction.Add(new XElement(xs + "assert",
            new XAttribute("test", "(@attr = 'present' and count(./baseElement) eq 0) or (@attr = 'absent')")));

        var schema = source.ToString();
        AssertNestedSequence(schema, """<root attr="present"/>""", "Valid", catalog);
        var emptyChildren = string.Concat(Enumerable.Repeat("<baseElement/>", 16));
        AssertNestedSequence(schema, $"""<root attr="absent">{emptyChildren}</root>""", "Valid", catalog);
        AssertNestedSequence(schema, $"""<root attr="absent">{emptyChildren}<baseElement/></root>""", "Unsupported", catalog);

        const string contentChild = "<baseElement><payload>value</payload></baseElement>";
        AssertNestedSequence(schema, $"""<root attr="absent">{contentChild}</root>""", "Unsupported", catalog);
        var payload = new XElement(xs + "element", new XAttribute("name", "payload"), new XAttribute("type", "xs:string"));
        source.Add(payload);
        var contentSchema = source.ToString();
        var contentChildren = string.Concat(Enumerable.Repeat(contentChild, 8));
        AssertNestedSequence(contentSchema, $"""<root attr="absent">{contentChildren}</root>""", "Valid", catalog);
        AssertNestedSequence(contentSchema, $"""<root attr="absent">{contentChildren}{contentChild}</root>""", "Unsupported", catalog);
        payload.Remove();

        restriction.Element(xs + "assert")!.SetAttributeValue("test", "count(./baseElement) eq 0");
        AssertNestedSequence(source.ToString(), "<root/>", "Invalid", catalog);
        restriction.Element(xs + "assert")!.Remove();
        derivedParticle.SetAttributeValue("maxOccurs", "4");
        AssertNestedSequence(source.ToString(), """<root attr="absent"><baseElement/></root>""", "Valid", catalog);
        baseParticle.SetAttributeValue("maxOccurs", "4");
        derivedParticle.SetAttributeValue("maxOccurs", "unbounded");
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
    }

    /// <summary>Checks omitted attribute types on each finite temporal reference owner.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteTemporalReferencesWithImplicitAttributes(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified" attributeFormDefault="qualified">
              <xs:element name="doc"><xs:complexType>
                <xs:sequence><xs:element ref="event" maxOccurs="4"/></xs:sequence>
                <xs:attribute name="type" type="xs:string"/>
              </xs:complexType></xs:element>
              <xs:element name="event"><xs:complexType>
                <xs:sequence><xs:element ref="when"/></xs:sequence>
                <xs:attribute name="type" type="xs:string"/>
              </xs:complexType></xs:element>
              <xs:element name="when" type="temporal"/>
              <xs:simpleType name="temporal">
                <xs:union memberTypes="xs:date xs:time xs:dateTime xs:gYearMonth"/>
              </xs:simpleType>
            </xs:schema>
            """;
        const string xml = """<doc type="  date  "><event type=" time "><when>2010-10</when></event><event><when>12:12:12</when></event></doc>""";
        var source = XElement.Parse(schema);
        var xs = source.Name.Namespace;
        var attributes = source.Descendants(xs + "attribute").ToArray();
        for (var mask = 1; mask <= 3; mask++)
        {
            attributes[0].SetAttributeValue("type", (mask & 1) == 0 ? "xs:string" : null);
            attributes[1].SetAttributeValue("type", (mask & 2) == 0 ? "xs:string" : null);
            var candidate = source.ToString();
            AssertNestedSequence(candidate, xml, "Valid", catalog);
            AssertNestedSequence(candidate, "<doc><event><when>Halloween</when></event></doc>", "Invalid", catalog);
            AssertNestedSequence(candidate, "<doc/>", "Invalid", catalog);
        }

        attributes[1].SetAttributeValue("inheritable", "true");
        AssertNestedSequence(source.ToString(), xml, "Valid", catalog);
        attributes[1].SetAttributeValue("inheritable", null);
        source.Descendants(xs + "element").Single(e => (string?)e.Attribute("name") == "when").SetAttributeValue("type", "xs:string");
        AssertNestedSequence(source.ToString(), "", "Unsupported", catalog, compileOnly: true);
    }

    private const string FiniteTemporalInheritanceSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified" attributeFormDefault="qualified">
          <xs:element name="doc"><xs:complexType>
            <xs:sequence><xs:element ref="event" maxOccurs="4"/></xs:sequence>
            <xs:attribute name="type" inheritable="true"/>
          </xs:complexType></xs:element>
          <xs:element name="event"><xs:complexType>
            <xs:sequence><xs:element ref="when"/></xs:sequence>
            <xs:attribute name="type" inheritable="true"/>
          </xs:complexType></xs:element>
          <xs:element name="when" type="temporal">
            <xs:alternative test="@type='date'" type="xs:date"/>
            <xs:alternative test="@type='dateTime'" type="xs:dateTime"/>
            <xs:alternative test="@type='time'" type="xs:time"/>
          </xs:element>
          <xs:simpleType name="temporal">
            <xs:union memberTypes="xs:date xs:time xs:dateTime xs:gYearMonth"/>
          </xs:simpleType>
        </xs:schema>
        """;

    /// <summary>Checks inherited temporal branch selection and independent sibling scope.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteTemporalReferencesWithInheritance(bool catalog)
    {
        const string schema = FiniteTemporalInheritanceSchema;
        const string yearMonth = "<event><when>2010-10</when></event>";
        const string date = "<event><when>2010-10-16</when></event>";
        const string timeOverride = """<event type="time"><when>12:12:12</when></event>""";
        AssertNestedSequence(schema, $"<doc>{yearMonth}</doc>", "Valid", catalog);
        AssertNestedSequence(schema, $"""<doc type="date">{yearMonth}</doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, $"""<doc type="date">{timeOverride}{date}</doc>""", "Valid", catalog);
        AssertNestedSequence(schema, $"""<doc type="date">{timeOverride}{yearMonth}</doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc type="time"><event type="date"><when>12:12:12</when></event></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc type="dateTime"><event><when>2010-10-16T13:13:00</when></event></doc>""", "Valid", catalog);
        var source = XElement.Parse(schema);
        var eventUse = source.Descendants(source.Name.Namespace + "attribute").Last();
        eventUse.SetAttributeValue("inheritable", "0");
        AssertNestedSequence(source.ToString(), $"""<doc type="date">{timeOverride}</doc>""", "Invalid", catalog);
        AssertNestedSequence(source.ToString(), """<doc type="date"><event type="time"><when>2010-10-16</when></event></doc>""", "Valid", catalog);
        eventUse.SetAttributeValue("inheritable", "invalid");
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
    }

    /// <summary>Checks the original unbounded reference against the assessed event budget.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UnboundedTemporalReferenceBudget(bool catalog)
    {
        var source = XElement.Parse(FiniteTemporalInheritanceSchema);
        var xs = source.Name.Namespace;
        var reference = source.Descendants(xs + "element").First(element => element.Attribute("ref") is not null);
        reference.SetAttributeValue("maxOccurs", "unbounded");
        var schema = source.ToString();
        const string time = """<event type="time"><when>12:12:12</when></event>""";
        const string date = "<event><when>2010-10-16</when></event>";
        var firstFifteen = string.Concat(Enumerable.Repeat(time, 15));
        AssertNestedSequence(schema, "<doc/>", "Invalid", catalog);
        AssertNestedSequence(schema, $"""<doc type="date">{firstFifteen}{date}</doc>""", "Valid", catalog);
        AssertNestedSequence(schema, $"""<doc type="date">{firstFifteen}<event><when>2010-10</when></event></doc>""",
            "Invalid", catalog);
        AssertNestedSequence(schema, $"""<doc type="date">{firstFifteen}{date}{date}</doc>""", "Unsupported", catalog);

        foreach (var alternative in source.Descendants(xs + "alternative").ToArray())
            alternative.Remove();
        AssertNestedSequence(source.ToString(), "", "Unsupported", catalog, compileOnly: true);
        source = XElement.Parse(FiniteTemporalInheritanceSchema);
        source.Descendants(xs + "element").First(element => element.Attribute("ref") is not null)
            .SetAttributeValue("maxOccurs", 17);
        AssertNestedSequence(source.ToString(), "", "Unsupported", catalog, compileOnly: true);
    }

    private const string FiniteChapterAlternativeSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified" attributeFormDefault="qualified">
          <xs:element name="doc"><xs:complexType>
            <xs:sequence><xs:element ref="part" maxOccurs="4"/></xs:sequence>
            <xs:attribute name="lang" type="xs:string"/>
          </xs:complexType></xs:element>
          <xs:element name="part"><xs:complexType>
            <xs:sequence><xs:element ref="chap" maxOccurs="4"/></xs:sequence>
            <xs:attribute name="lang" type="xs:string"/>
          </xs:complexType></xs:element>
          <xs:element name="chap">
            <xs:alternative test="@lang='de'"><xs:complexType>
              <xs:sequence><xs:element name="de"/></xs:sequence><xs:attribute name="lang"/>
            </xs:complexType></xs:alternative>
            <xs:alternative test="@lang='fr'"><xs:complexType>
              <xs:sequence><xs:element name="fr"/></xs:sequence><xs:attribute name="lang"/>
            </xs:complexType></xs:alternative>
            <xs:alternative type="xs:error"/>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks inline chapter alternatives selected by an original attribute.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteChapterInlineAlternatives(bool catalog)
    {
        const string schema = FiniteChapterAlternativeSchema;
        const string german = """<chap lang="de"><de/></chap>""";
        const string french = """<chap lang="fr"><fr/></chap>""";
        AssertNestedSequence(schema, german, "Valid", catalog);
        AssertNestedSequence(schema, $"<doc><part>{german}{french}</part></doc>", "Valid", catalog);
        AssertNestedSequence(schema, """<doc><part><chap lang="de"><fr/></chap></part></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part lang="fr"><chap><de/></chap></part></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<chap lang="it"><de/></chap>""", "Invalid", catalog);
        var part = $"<part>{german}{french}{german}{french}</part>";
        AssertNestedSequence(schema, $"<doc>{part}{part}{part}{part}</doc>", "Valid", catalog);
        AssertNestedSequence(schema.Replace("maxOccurs=\"4\"", "maxOccurs=\"5\"", StringComparison.Ordinal),
            "", "Unsupported", catalog, compileOnly: true);
        AssertNestedSequence(schema.Replace("""<xs:alternative type="xs:error"/>""", "", StringComparison.Ordinal),
            "", "Unsupported", catalog, compileOnly: true);
    }

    /// <summary>Checks chapter selector inheritance through the two finite reference owners.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FiniteChapterInheritedAlternatives(bool catalog)
    {
        var source = XElement.Parse(FiniteChapterAlternativeSchema);
        var xs = source.Name.Namespace;
        var owners = source.Elements(xs + "element").Take(2)
            .Select(owner => owner.Element(xs + "complexType")!.Element(xs + "attribute")!).ToArray();
        owners[0].SetAttributeValue("type", null);
        owners[0].SetAttributeValue("inheritable", "true");
        owners[1].SetAttributeValue("type", null);
        owners[1].SetAttributeValue("inheritable", "false");
        var schema = source.ToString();

        AssertNestedSequence(schema, """<doc lang="de"><part lang="fr"><chap><de/></chap></part></doc>""", "Valid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part lang="fr"><chap><fr/></chap></part></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc lang="fr"><part lang="de"><chap><fr/></chap></part></doc>""", "Valid", catalog);
        AssertNestedSequence(schema, """<doc><part lang="fr"><chap><fr/></chap></part></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part><chap lang="fr"><fr/></chap><chap><de/></chap></part></doc>""",
            "Valid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part><chap lang=""><de/></chap></part></doc>""", "Invalid", catalog);

        owners[1].SetAttributeValue("inheritable", "1");
        schema = source.ToString();
        AssertNestedSequence(schema, """<doc lang="de"><part lang="fr"><chap><fr/></chap></part><part><chap><de/></chap></part></doc>""",
            "Valid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part lang="fr"><chap><de/></chap></part></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part lang="other"><chap><de/></chap></part></doc>""", "Invalid", catalog);

        owners[1].SetAttributeValue("inheritable", "unknown");
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
    }

    /// <summary>Checks two unbounded chapter references against a shared assessment limit.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UnboundedChapterSharedBudget(bool catalog)
    {
        var source = XElement.Parse(FiniteChapterAlternativeSchema);
        var xs = source.Name.Namespace;
        var owners = source.Elements(xs + "element").Take(2).Select(owner => owner.Element(xs + "complexType")!).ToArray();
        var outer = owners[0].Descendants(xs + "element").Single();
        var inner = owners[1].Descendants(xs + "element").Single();
        outer.SetAttributeValue("maxOccurs", "unbounded");
        inner.SetAttributeValue("maxOccurs", "unbounded");
        for (var index = 0; index < owners.Length; index++)
        {
            var use = owners[index].Element(xs + "attribute")!;
            use.SetAttributeValue("type", null);
            use.SetAttributeValue("inheritable", index == 0 ? "true" : "false");
        }

        static string Part(int count, bool wrongLast = false) => """<part lang="fr">""" +
            string.Concat(Enumerable.Repeat("<chap><de/></chap>", count - 1)) +
            (wrongLast ? "<chap><fr/></chap>" : "<chap><de/></chap>") + "</part>";

        var schema = source.ToString();
        AssertNestedSequence(schema, $"""<doc lang="de">{Part(16)}</doc>""", "Valid", catalog);
        AssertNestedSequence(schema, $"""<doc lang="de">{string.Concat(Enumerable.Repeat(Part(1), 16))}</doc>""", "Valid", catalog);
        AssertNestedSequence(schema, $"""<doc lang="de">{Part(5)}{Part(1)}{Part(6)}{Part(4)}</doc>""", "Valid", catalog);
        AssertNestedSequence(schema, $"""<doc lang="de">{Part(5)}{Part(1)}{Part(6)}{Part(5)}</doc>""", "Unsupported", catalog);
        AssertNestedSequence(schema, $"""<doc lang="de">{Part(16, wrongLast: true)}</doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"><part/></doc>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<doc lang="de"/>""", "Invalid", catalog);

        inner.SetAttributeValue("maxOccurs", "4");
        AssertNestedSequence(source.ToString(), $"""<doc lang="de">{string.Concat(Enumerable.Repeat(Part(1), 16))}</doc>""",
            "Valid", catalog);
        outer.SetAttributeValue("maxOccurs", "4");
        inner.SetAttributeValue("maxOccurs", "unbounded");
        AssertNestedSequence(source.ToString(), $"""<doc lang="de">{Part(16)}</doc>""", "Valid", catalog);
        AssertNestedSequence(source.ToString(), $"""<doc lang="de">{Part(16)}{Part(1)}</doc>""", "Unsupported", catalog);
    }

    /// <summary>Checks strict local wildcard lookup after a same-name local prefix.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamedStrictLocalWildcardLookup(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="sequence"/>
              <xs:complexType name="sequence"><xs:sequence>
                <xs:element name="a"/><xs:any namespace="##local" processContents="strict"/>
              </xs:sequence></xs:complexType>
              <xs:element name="a"/>
            </xs:schema>
            """;
        AssertNestedSequence(schema, "<root><a>local</a><a>global</a></root>", "Valid", catalog);
        AssertNestedSequence(schema, "<root><a/><unknown/></root>", "Invalid", catalog);
        AssertNestedSequence(schema, """<root xmlns:n="urn:other"><a/><n:a/></root>""", "Invalid", catalog);
        AssertNestedSequence(schema, "<root><a/></root>", "Invalid", catalog);
        AssertNestedSequence(schema, "<root><a/><a/><a/></root>", "Invalid", catalog);
        var source = XElement.Parse(schema);
        var xs = source.Name.Namespace;
        source.Elements(xs + "element").Last().Remove();
        AssertNestedSequence(source.ToString(), "<root><a/><a/></root>", "Invalid", catalog);
    }

    /// <summary>Checks named string content on the local strict wildcard prefix.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamedStrictLocalWildcardTypedPrefix(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="sequence"/>
              <xs:complexType name="sequence"><xs:sequence>
                <xs:element name="a" type="zz"/><xs:any namespace="##local" processContents="strict"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="zz"><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="type" type="xs:integer"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:element name="a"/>
            </xs:schema>
            """;
        AssertNestedSequence(schema, """<root><a type="7">  prefix  </a><a>suffix</a></root>""", "Valid", catalog);
        AssertNestedSequence(schema, "<root><a>prefix</a><a>suffix</a></root>", "Valid", catalog);
        AssertNestedSequence(schema, """<root><a type="bad">prefix</a><a>suffix</a></root>""", "Invalid", catalog);
        AssertNestedSequence(schema, "<root><a><child/></a><a>suffix</a></root>", "Invalid", catalog);
        AssertNestedSequence(schema, "<root><a>prefix</a><unknown/></root>", "Invalid", catalog);
        AssertNestedSequence(schema.Replace("##local", "##any", StringComparison.Ordinal), "", "Unsupported",
            catalog, compileOnly: true);
        var source = XElement.Parse(schema);
        var xs = source.Name.Namespace;
        source.Elements(xs + "element").Last().SetAttributeValue("type", "zz");
        AssertNestedSequence(source.ToString(), "<root><a>prefix</a><a>suffix</a></root>", "Valid", catalog);
    }

    /// <summary>Checks strict dispatch against the governing global type and its assertions.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamedStrictLocalWildcardTypedGlobal(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="sequence"/>
              <xs:complexType name="sequence"><xs:sequence>
                <xs:element name="a" type="zz"/><xs:any namespace="##local" processContents="strict"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="zz"><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="type" type="xs:integer"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:complexType name="zz-double"><xs:simpleContent><xs:restriction base="zz">
                <xs:assertion test="$value castable as xs:double"/>
              </xs:restriction></xs:simpleContent></xs:complexType>
              <xs:element name="a" type="zz-double"/>
            </xs:schema>
            """;
        AssertNestedSequence(schema, """<root><a type="1">prefix</a><a type="2">93.7</a></root>""", "Valid", catalog);
        AssertNestedSequence(schema, """<root><a type="1">prefix</a><a type="2">bad</a></root>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<root><a type="1">prefix</a><a type="bad">93.7</a></root>""", "Invalid", catalog);
        AssertNestedSequence(schema, "<root><a>prefix</a><unknown/></root>", "Invalid", catalog);
        var source = XElement.Parse(schema);
        var xs = source.Name.Namespace;
        source.Elements(xs + "element").Last().SetAttributeValue("name", "b");
        AssertNestedSequence(source.ToString(), "<root><a>prefix</a><b>93.7</b></root>", "Unsupported", catalog);
    }

    /// <summary>Checks equivalent lexical tables and original local and global branch dispatch.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamedStrictLocalWildcardMatchingTables(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="sequence"/>
              <xs:complexType name="sequence"><xs:sequence>
                <xs:element name="a" type="zz">
                  <xs:alternative test="@type='1'" type="zz-integer"/>
                  <xs:alternative test="@type='2'" type="zz-double"/>
                </xs:element>
                <xs:any namespace="##local" processContents="strict"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="zz"><xs:simpleContent><xs:extension base="xs:string">
                <xs:attribute name="type" type="xs:integer"/>
              </xs:extension></xs:simpleContent></xs:complexType>
              <xs:complexType name="zz-integer"><xs:simpleContent><xs:restriction base="zz">
                <xs:assertion test="$value castable as xs:integer"/>
              </xs:restriction></xs:simpleContent></xs:complexType>
              <xs:complexType name="zz-double"><xs:simpleContent><xs:restriction base="zz">
                <xs:assertion test="$value castable as xs:double"/>
              </xs:restriction></xs:simpleContent></xs:complexType>
              <xs:element name="a" type="zz">
                <xs:alternative test="@type = &quot;1&quot;" type="zz-integer"/>
                <xs:alternative test="@type = &quot;2&quot;" type="zz-double"/>
              </xs:element>
            </xs:schema>
            """;
        AssertNestedSequence(schema, """<root><a type="1">42</a><a type="2">93.7</a></root>""", "Valid", catalog);
        AssertNestedSequence(schema, """<root><a type="1">93.7</a><a type="2">93.7</a></root>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<root><a type="1">42</a><a type="2">bad</a></root>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<root><a>free</a><a type="3">free</a></root>""", "Valid", catalog);
        AssertNestedSequence(schema, """<a type="2">bad</a>""", "Invalid", catalog);

        var source = XElement.Parse(schema);
        var xs = source.Name.Namespace;
        var global = source.Elements(xs + "element").Last();
        var last = global.Elements(xs + "alternative").Last();
        last.SetAttributeValue("type", "zz-integer");
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
        last.SetAttributeValue("type", "zz-double");
        last.Remove();
        global.AddFirst(last);
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
        foreach (var alternative in global.Elements(xs + "alternative").ToArray())
            alternative.Remove();
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
    }

    /// <summary>Checks an exact QName exclusion on a named lax interleave owner.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NamedLaxInterleaveExactQNameExclusion(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="a" xmlns:a="a" elementFormDefault="qualified">
              <xs:complexType name="c">
                <xs:openContent><xs:any processContents="lax" notQName="a:a"/></xs:openContent>
              </xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="p" type="a:c"/>
              </xs:sequence></xs:complexType></xs:element>
              <xs:element name="a" type="xs:int"/>
              <xs:element name="k" type="xs:int"/>
            </xs:schema>
            """;
        AssertNestedSequence(schema, """<a:root xmlns:a="a"><a:p><a:a>1</a:a></a:p></a:root>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<a:root xmlns:a="a" xmlns:x="a"><a:p><x:a>1</x:a></a:p></a:root>""", "Invalid", catalog);
        AssertNestedSequence(schema, """<a:root xmlns:a="a" xmlns:b="urn:other"><a:p><b:a>1</b:a></a:p></a:root>""", "Valid", catalog);
        AssertNestedSequence(schema, """<a:root xmlns:a="a"><a:p><a:k>3</a:k></a:p></a:root>""", "Valid", catalog);
        AssertNestedSequence(schema, """<a:root xmlns:a="a"><a:p><a:k>bad</a:k></a:p></a:root>""", "Invalid", catalog);
        AssertNestedSequence(schema.Replace("a:a", "##defined", StringComparison.Ordinal), "", "Unsupported",
            catalog, compileOnly: true);
        AssertNestedSequence(schema.Replace("a:a", "a:a a:k", StringComparison.Ordinal), "", "Unsupported",
            catalog, compileOnly: true);
    }

    private static string EvenSeries(bool group, string expression, string extra = "")
    {
        var source = XElement.Parse(BoundedInnerSchema);
        var xs = source.Name.Namespace;
        source.Element(xs + "element")!.SetAttributeValue("name", "row");
        source.Descendants(xs + "complexType").First().Add(new XElement(xs + "assert",
            new XAttribute("test", "count(.//b) le 4")));
        var reference = new XElement(xs + "element", new XAttribute("ref", "row"));
        var sequence = new XElement(xs + "sequence", reference);
        (group ? sequence : reference).SetAttributeValue("maxOccurs", "unbounded");
        var assertion = XElement.Parse($"<xs:assert xmlns:xs='{xs}' test='{expression}' {extra}/>");
        source.Add(new XElement(xs + "element", new XAttribute("name", "batch"),
            new XElement(xs + "complexType", sequence, assertion)));
        return source.ToString();
    }

    /// <summary>Checks group and reference repetition with an independently bound child name.</summary>
    /// <param name="count">Number of direct children.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(0, "Invalid")]
    [InlineData(1, "Invalid")]
    [InlineData(2, "Valid")]
    [InlineData(3, "Invalid")]
    [InlineData(4, "Unsupported")]
    public void EvenSeriesCount(int count, string expected)
    {
        var rows = string.Concat(Enumerable.Repeat("<row x='ok'><a><b/></a></row>", count));
        foreach (var group in new[] { true, false })
        foreach (var catalog in new[] { true, false })
        {
            var schema = EvenSeries(group, "count(row) mod 2 = 0", "xmlns:d='http://saxon.sf.net/' d:message='even'");
            AssertNestedSequence(schema, $"<batch><!--ignored-->{rows}</batch>", expected, catalog);
        }
    }

    /// <summary>Preserves per-owner bounds, required attributes and representation limits.</summary>
    /// <param name="first">Contents of the first row.</param>
    /// <param name="second">Second row.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<a><b/><b/><b/><b/></a>", "<row x='2'><a><b/><b/><b/><b/></a></row>", "Valid")]
    [InlineData("<a><b/><b/><b/></a><a><b/><b/></a>", "<row x='2'/>", "Invalid")]
    [InlineData("", "<row x='2'><a><b/><b/><b/></a><a><b/><b/></a></row>", "Invalid")]
    [InlineData("", "<row y='2'/>", "Invalid")]
    [InlineData("", "<other x='2'/>", "Invalid")]
    [InlineData("", "<row x='2'><a><b><c/></b></a></row>", "Unsupported")]
    public void EvenSeriesOwners(string first, string second, string expected)
    {
        var schema = EvenSeries(false, "count(row) mod 2 eq 0", "xpathDefaultNamespace='##local'");
        foreach (var catalog in new[] { true, false })
            AssertNestedSequence(schema, $"<batch><row x='1'>{first}</row>{second}</batch>", expected, catalog);
    }

    /// <summary>Rejects unrelated names, thresholds, namespaces and metadata.</summary>
    /// <param name="test">Expression on the outer owner.</param>
    /// <param name="extra">Extra attributes on the assertion.</param>
    [Theory]
    [InlineData("count(inner) mod 2 = 0", "")]
    [InlineData("count(.//row) mod 2 = 0", "")]
    [InlineData("count(row) mod 3 = 0", "")]
    [InlineData("count(row) mod 2 = 1", "")]
    [InlineData("count(row) mod 2 = 0", "xpathDefaultNamespace='urn:other'")]
    [InlineData("count(row) mod 2 = 0", "xmlns:saxon='urn:other' saxon:message='even'")]
    public void EvenSeriesBinding(string test, string extra)
    {
        foreach (var group in new[] { true, false })
            AssertNestedSequence(EvenSeries(group, test, extra), "", "Unsupported", true, compileOnly: true);
    }

    /// <summary>Reads the original required and optional attributes on their respective owners.</summary>
    [Fact]
    public void EvenSeriesValues()
    {
        var schema = EvenSeries(true, "count(row) mod 2 = 0");
        const string xml = "<batch><row x=' first '/><row x='second' y=' optional '/></batch>";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var scalar = NativeSchemaSession.Create(schema, options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        using var values = scalar.Assess(xml, context).Value!;
        using var data = nodes.Assess(xml, context).Value!;
        Assert.Equal(" first ", values.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal(" optional ", values.ReadDescendantAttribute(2).Value.StringValue);
        Assert.Equal(" first ", data.ReadAttribute([0], "", "x").StringValue);
        Assert.Equal(" optional ", data.ReadAttribute([1], "", "y").StringValue);
    }

    private const string DecimalMessageSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:m"
                   xmlns:p="urn:m" elementFormDefault="qualified" attributeFormDefault="qualified">
          <xs:complexType name="optional">
            <xs:sequence><xs:element name="amount" type="xs:decimal" minOccurs="0" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="flag"><xs:simpleType><xs:restriction base="xs:integer">
              <xs:enumeration value="0"/><xs:enumeration value="1"/>
            </xs:restriction></xs:simpleType></xs:attribute>
          </xs:complexType>
          <xs:complexType name="required"><xs:complexContent><xs:restriction base="p:optional">
            <xs:sequence><xs:element name="amount" type="xs:decimal" maxOccurs="unbounded"/></xs:sequence>
          </xs:restriction></xs:complexContent></xs:complexType>
          <xs:element name="row" type="p:optional"><xs:alternative test="@p:flag = 1" type="p:required"/></xs:element>
          <xs:element name="batch"><xs:complexType>
            <xs:sequence><xs:element ref="p:row" maxOccurs="unbounded"/></xs:sequence>
          </xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks independent qualified attribute selection on direct and repeated owners.</summary>
    /// <param name="instance">Document using a different prefix from the schema.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<row/>", "Valid")]
    [InlineData("<row q:flag='0'/>", "Valid")]
    [InlineData("<row q:flag='  +001 '/>", "Invalid")]
    [InlineData("<row q:flag='1'><amount>2.50</amount></row>", "Valid")]
    [InlineData("<row q:flag='2'><amount>1</amount></row>", "Invalid")]
    [InlineData("<row flag='1'><amount>1</amount></row>", "Invalid")]
    [InlineData("<row q:flag='1'><amount>1E2</amount></row>", "Invalid")]
    [InlineData("<batch/>", "Invalid")]
    [InlineData("<batch><row q:flag='0'/><row q:flag='1'/></batch>", "Invalid")]
    [InlineData("<batch><row q:flag='1'/><row q:flag='0'/></batch>", "Invalid")]
    [InlineData("<batch><row q:flag='1'><amount>1</amount></row><row q:flag='0'/></batch>", "Valid")]
    [InlineData("<batch><row q:flag='0'/><row q:flag='01'><amount>2</amount></row><row/></batch>", "Valid")]
    [InlineData("<batch><row q:flag='1' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='q:optional'/></batch>", "Unsupported")]
    public void DecimalMessageSelection(string instance, string expected)
    {
        var xml = instance.Insert(instance.StartsWith("<row", StringComparison.Ordinal) ? 4 : 6,
            " xmlns='urn:m' xmlns:q='urn:m'");
        foreach (var catalog in new[] { false, true })
            AssertNestedSequence(DecimalMessageSchema, xml, expected, catalog);
    }

    /// <summary>Preserves the integer selector and decimal leaf under the selected restriction.</summary>
    [Fact]
    public void DecimalMessageReadback()
    {
        const string xml = "<batch xmlns='urn:m' xmlns:q='urn:m'><row/><row q:flag='+01'><amount>3.5</amount></row></batch>";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var scalar = NativeSchemaSession.Create(DecimalMessageSchema, options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(DecimalMessageSchema, options).Value!;
        using var values = scalar.Assess(xml, context).Value!;
        using var data = nodes.Assess(xml, context).Value!;
        Assert.Equal(1, values.ReadDescendantAttribute(0).Value.IntegerValue);
        Assert.Equal(1, data.ReadAttribute([1], "urn:m", "flag").IntegerValue);
        Assert.Equal("3.5", values.ReadScalar(0).DecimalValue.ToInvariantString(256));
        Assert.Equal("3.5", data.ReadElement([1, 0]).DecimalValue.ToInvariantString(256));
    }

    /// <summary>Checks the row and shared leaf limits separately.</summary>
    [Fact]
    public void DecimalMessageLimits()
    {
        var rows = string.Concat(Enumerable.Repeat("<row/>", 16));
        var amounts = string.Concat(Enumerable.Repeat("<amount>1</amount>", 8));
        foreach (var catalog in new[] { false, true })
        {
            void CheckBatch(string body, string expected) =>
                AssertNestedSequence(DecimalMessageSchema, $"<batch xmlns='urn:m'>{body}</batch>", expected, catalog);
            CheckBatch(rows, "Valid");
            CheckBatch(rows + "<row/>", "Unsupported");
            CheckBatch($"<row>{amounts}</row><row>{amounts}</row>", "Valid");
            CheckBatch($"<row>{amounts}</row><row>{amounts}<amount>1</amount></row>", "Unsupported");
        }
    }

    /// <summary>Refuses predicates outside the bound numeric comparison.</summary>
    /// <param name="test">Alternative expression.</param>
    [Theory]
    [InlineData("@flag = 1")]
    [InlineData("@p:other = 1")]
    [InlineData("@p:flag = 0")]
    [InlineData("@p:flag = 1 or true()")]
    public void DecimalMessageScope(string test) =>
        AssertNestedSequence(DecimalMessageSchema.Replace("@p:flag = 1", test, StringComparison.Ordinal),
            "", "Unsupported", true, compileOnly: true);

    private const string StringSwitchSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="local" xmlns="local"
                   xpathDefaultNamespace="local" elementFormDefault="qualified">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element ref="choice"/>
          </xs:sequence></xs:complexType></xs:element>
          <xs:element name="choice" type="base">
            <xs:alternative test="@mode = 'alpha'" type="left"/>
            <xs:alternative test="@mode = 'beta'" type="right"/>
          </xs:element>
          <xs:complexType name="base">
            <xs:sequence>
              <xs:element name="a" type="xs:string" minOccurs="0"/>
              <xs:element name="b" type="xs:string" minOccurs="0"/>
            </xs:sequence>
            <xs:attribute name="mode" type="xs:string"/>
            <xs:attribute name="note" type="xs:string"/>
          </xs:complexType>
          <xs:complexType name="left"><xs:complexContent><xs:restriction base="base">
            <xs:sequence><xs:element name="a" type="xs:string"/></xs:sequence>
            <xs:attribute name="mode" type="xs:string"/>
            <xs:attribute name="note" type="xs:string"/>
          </xs:restriction></xs:complexContent></xs:complexType>
          <xs:complexType name="right"><xs:complexContent><xs:restriction base="base">
            <xs:sequence><xs:element name="b" type="xs:string"/></xs:sequence>
            <xs:attribute name="mode" type="xs:string"/>
            <xs:attribute name="note" use="prohibited"/>
          </xs:restriction></xs:complexContent></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Validates the selected branch and attribute uses both directly and by reference.</summary>
    /// <param name="attrs">Selector and optional attribute values.</param>
    /// <param name="body">Child XML.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("mode='alpha' note='x'", "<a/>", "Valid")]
    [InlineData("mode='beta' note='x'", "<b/>", "Invalid")]
    [InlineData("mode='beta' note=''", "<b/>", "Invalid")]
    [InlineData("mode='beta'", "<b/>", "Valid")]
    [InlineData("mode='alpha'", "<b/>", "Invalid")]
    [InlineData("mode='beta'", "<a/>", "Invalid")]
    [InlineData("mode='alpha'", "", "Invalid")]
    [InlineData("mode='beta'", "<a/><b/>", "Invalid")]
    [InlineData("mode=' beta ' note='x'", "<a/><b/>", "Valid")]
    [InlineData("mode='BETA' note='x'", "<b/>", "Valid")]
    [InlineData("mode='other'", "<b/><a/>", "Invalid")]
    [InlineData("", "", "Valid")]
    [InlineData("xmlns:p='local' p:mode='alpha'", "<a/>", "Invalid")]
    [InlineData("mode='alpha' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='base'", "<a/>", "Unsupported")]
    public void StringSwitchSelection(string attrs, string body, string expected)
    {
        var xml = $"<choice xmlns='local' {attrs}>{body}</choice>";
        foreach (var catalog in new[] { true, false })
        {
            AssertNestedSequence(StringSwitchSchema, xml, expected, catalog);
            AssertNestedSequence(StringSwitchSchema, $"<root xmlns='local'>{xml}</root>", expected, catalog);
        }
    }

    /// <summary>Uses the first matching alternative and preserves typed values and physical paths.</summary>
    [Fact]
    public void StringSwitchReadback()
    {
        var schema = StringSwitchSchema.Replace("'beta'", "'alpha'", StringComparison.Ordinal);
        const string xml = "<root xmlns='local'><choice mode='alpha' note=' x '><a> value </a></choice></root>";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var scalar = NativeSchemaSession.Create(schema, options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        using var values = scalar.Assess(xml, context).Value!;
        using var data = nodes.Assess(xml, context).Value!;
        Assert.Equal(" x ", values.ReadDescendantAttribute(1).Value.StringValue);
        Assert.Equal(" x ", data.ReadAttribute([0], "", "note").StringValue);
        Assert.Equal(" value ", values.ReadScalar(0).StringValue);
        Assert.Equal(" value ", data.ReadElement([0, 0]).StringValue);
    }

    /// <summary>Rejects unrelated selector grammar, repeated wrappers and unrelated relative defaults.</summary>
    /// <param name="before">Supported fragment.</param>
    /// <param name="after">Replacement outside the admitted shape.</param>
    [Theory]
    [InlineData("@mode", "@note")]
    [InlineData("@mode", "@missing")]
    [InlineData("@mode =", "@mode !=")]
    [InlineData("xpathDefaultNamespace=\"local\"", "xpathDefaultNamespace=\"other\"")]
    [InlineData("ref=\"choice\"", "ref=\"choice\" maxOccurs=\"2\"")]
    public void StringSwitchScope(string before, string after)
    {
        var schema = StringSwitchSchema.Replace(before, after, StringComparison.Ordinal);
        AssertNestedSequence(schema, "", "Unsupported", true, compileOnly: true);
    }

    private const string BoundedInnerSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="inner">
            <xs:complexType>
              <xs:sequence>
                <xs:element name="a" minOccurs="0" maxOccurs="4">
                  <xs:complexType>
                    <xs:sequence minOccurs="0" maxOccurs="4"><xs:element name="b"/></xs:sequence>
                  </xs:complexType>
                </xs:element>
              </xs:sequence>
              <xs:attribute name="x" use="required"/>
              <xs:attribute name="y" use="optional"/>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Qualifies the implicit attributes without the outer reference.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BoundedInnerImplicitAttributes(bool catalog)
    {
        AssertNestedSequence(BoundedInnerSchema, """<inner x="  x  " y="  optional  "><a><b/></a></inner>""",
            "Valid", catalog);
        AssertNestedSequence(BoundedInnerSchema, """<inner x="only required"/>""", "Valid", catalog);
        AssertNestedSequence(BoundedInnerSchema, """<inner y="missing required"/>""", "Invalid", catalog);
    }

    /// <summary>Exercises both outer repetition forms with explicit and implicit inner attribute types.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    /// <param name="group">Whether the repetition is declared on the sequence.</param>
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void BoundedInnerRepeatedReference(bool catalog, bool group)
    {
        var source = XElement.Parse(BoundedInnerSchema);
        var xs = source.Name.Namespace;
        var reference = new XElement(xs + "element", new XAttribute("ref", "inner"));
        var sequence = new XElement(xs + "sequence", reference);
        (group ? sequence : reference).SetAttributeValue("maxOccurs", "unbounded");
        source.Add(new XElement(xs + "element", new XAttribute("name", "outer"),
            new XElement(xs + "complexType", sequence)));
        var implicitSchema = source.ToString();
        foreach (var attribute in source.Descendants(xs + "attribute"))
            attribute.SetAttributeValue("type", "xs:string");
        var explicitSchema = source.ToString();
        const string occurrence = """<inner x="  x  "><a><b>value</b></a></inner>""";
        const string maximumInner = """<inner x="x"><a><b/><b/><b/><b/></a><a><b/><b/><b/><b/></a><a><b/><b/><b/><b/></a><a><b/><b/><b/><b/></a></inner>""";
        AssertNestedSequence(explicitSchema, $"<outer>{occurrence}{occurrence}{occurrence}</outer>", "Valid", catalog);
        AssertNestedSequence(implicitSchema, $"<outer>{occurrence}{occurrence}{occurrence}</outer>", "Valid", catalog);
        AssertNestedSequence(implicitSchema, $"<outer>{maximumInner}<inner x=\"x\"/></outer>", "Valid", catalog);
        AssertNestedSequence(implicitSchema, $"<outer>{maximumInner}{occurrence}</outer>", "Unsupported", catalog);
        AssertNestedSequence(implicitSchema, $"<outer>{occurrence}{occurrence}{occurrence}{occurrence}</outer>", "Unsupported", catalog);
        AssertNestedSequence(implicitSchema, "<outer/>", "Invalid", catalog);
        AssertNestedSequence(implicitSchema, """<outer><inner x="x"><a><b><child/></b></a></inner></outer>""",
            "Unsupported", catalog);
    }

    /// <summary>Qualifies the descendant count independently of the preceding assertion.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BoundedInnerDescendantAssertion(bool catalog)
    {
        var schema = Assert005Schema();
        schema.Descendants(schema.Name.Namespace + "assert").Last().Remove();
        AssertNestedSequence(schema.ToString(),
            """<inner x="1"><a><b/><b/></a><a><b/><b/></a></inner>""", "Valid", catalog);
        AssertNestedSequence(schema.ToString(),
            """<inner x="1"><a><b/><b/><b/></a><a><b/><b/></a></inner>""", "Invalid", catalog);
        AssertNestedSequence(schema.ToString(),
            """<inner x="1"><a/><a><b/></a></inner>""", "Valid", catalog);
    }

    /// <summary>Qualifies the preceding test independently and checks the boundary between owners.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BoundedInnerPrecedingAssertion(bool catalog)
    {
        var schema = Assert005Schema();
        var xs = schema.Name.Namespace;
        schema.Descendants(xs + "assert").First().Remove();
        AssertNestedSequence(schema.ToString(), """<inner x="1"><a/><a><b/></a></inner>""", "Invalid", catalog);
        AssertNestedSequence(schema.ToString(), """<inner x="1"><a><b/></a><a/></inner>""", "Valid", catalog);
        AssertNestedSequence(schema.ToString(),
            """<inner x="1"><a><b/><b/><b/></a><a><b/><b/></a></inner>""", "Valid", catalog);
        AssertNestedSequence(schema.ToString(),
            """<outer><inner x="1"><a/></inner><inner x="2"><a><b/></a></inner></outer>""", "Valid", catalog);
        schema.Descendants(xs + "assert").Single().SetAttributeValue("xpathDefaultNamespace", "urn:different");
        AssertNestedSequence(schema.ToString(), "", "Unsupported", catalog, compileOnly: true);
    }

    /// <summary>Assesses unchanged assert005 instances with both assertions enabled.</summary>
    /// <param name="caseName">Original fixture name.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData("assert005.n1.xml", "Invalid", false)]
    [InlineData("assert005.v1.xml", "Valid", false)]
    [InlineData("assert005.n1.xml", "Invalid", true)]
    [InlineData("assert005.v1.xml", "Valid", true)]
    public void BoundedInnerAssertionsOriginal(string caseName, string expected, bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "Assertions");
        AssertNestedSequence(File.ReadAllText(Path.Combine(fixture, "assert005.xsd")),
            File.ReadAllText(Path.Combine(fixture, caseName)), expected, catalog);
    }

    private static XElement Assert005Schema() =>
        XElement.Load(Path.Combine(AppContext.BaseDirectory, "TestData", "Assertions", "assert005.xsd"));

    /// <summary>Checks finite group bounds independently for each nested owner.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SingletonInnerSequenceBounds(bool catalog)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="inner">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element name="a" minOccurs="0" maxOccurs="4">
                      <xs:complexType>
                        <xs:sequence minOccurs="0" maxOccurs="4">
                          <xs:element name="b"/>
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                  <xs:attribute name="x" type="xs:string" use="required"/>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        AssertNestedSequence(schema, """<inner x="1"><a/></inner>""", "Valid", catalog);
        AssertNestedSequence(schema, """<inner x="1"><a><b>one</b></a></inner>""", "Valid", catalog);
        AssertNestedSequence(schema, """<inner x="1"><a><b/><b/><b/><b/></a><a><b/></a></inner>""", "Valid", catalog);
        AssertNestedSequence(schema, """<inner x="1"><a><b/><b/><b/><b/><b/></a></inner>""", "Invalid", catalog);
        var required = schema.Replace("""<xs:sequence minOccurs="0" maxOccurs="4">""",
            """<xs:sequence maxOccurs="4">""", StringComparison.Ordinal);
        AssertNestedSequence(required, """<inner x="1"><a/></inner>""", "Invalid", catalog);
        var multiMember = schema.Replace("""<xs:element name="b"/>""",
            """<xs:element name="b"/><xs:element name="c"/>""", StringComparison.Ordinal);
        AssertNestedSequence(multiMember, "", "Unsupported", catalog, compileOnly: true);
    }

    /// <summary>Qualifies the restricted date owner apart from references and assertions.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InlineDateRestrictionOwner(bool catalog)
    {
        var source = LoadAssert016();
        var xs = source.Name.Namespace;
        source.Elements(xs + "element").Single(e => (string?)e.Attribute("name") == "doc").Remove();
        source.Descendants(xs + "assert").Single().Remove();
        AssertNestedSequence(source.ToString(), "<temp><d>2008-07-01</d></temp>", "Valid", catalog, [0]);
        AssertNestedSequence(source.ToString(), "<temp><d>2008-07-33</d></temp>", "Invalid", catalog);
        AssertNestedSequence(source.ToString(), "<temp><other>2008-07-01</other></temp>", "Invalid", catalog);
        source.Descendants(xs + "restriction").Single().Descendants(xs + "element").Single()
            .SetAttributeValue("name", "other");
        AssertNestedSequence(source.ToString(), "", "Invalid", catalog, compileOnly: true);
    }

    /// <summary>Qualifies repeated references independently of assertion evaluation.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InlineDateRestrictionRepeatedReference(bool catalog)
    {
        var source = LoadAssert016();
        source.Descendants(source.Name.Namespace + "assert").Single().Remove();
        var schema = source.ToString();
        const string occurrence = "<temp><d>2008-07-01</d></temp>";
        AssertNestedSequence(schema, $"<doc>{occurrence}{occurrence}</doc>", "Valid", catalog, [1, 0]);
        AssertNestedSequence(schema, "<doc/>", "Invalid", catalog);
        AssertNestedSequence(schema, $"<doc>{string.Concat(Enumerable.Repeat(occurrence, 16))}</doc>",
            "Valid", catalog, [15, 0]);
        AssertNestedSequence(schema, $"<doc>{string.Concat(Enumerable.Repeat(occurrence, 17))}</doc>",
            "Unsupported", catalog);
    }

    /// <summary>Checks the date cast's owner context and the unchanged assert016 fixture.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InlineDateRestrictionAssertion(bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "Assertions");
        var schema = File.ReadAllText(Path.Combine(fixture, "assert016.xsd"));
        var original = File.ReadAllText(Path.Combine(fixture, "assert016.v1.xml"));
        AssertNestedSequence(schema, original, "Valid", catalog, [1, 0], dateYear: 2010);

        var source = LoadAssert016();
        var xs = source.Name.Namespace;
        source.Elements(xs + "element").Single(e => (string?)e.Attribute("name") == "doc").Remove();
        var assertion = source.Descendants(xs + "assert").Single();
        assertion.SetAttributeValue(XNamespace.Xmlns + "types", xs.NamespaceName);
        assertion.SetAttributeValue("test", ". castable as types:date");
        AssertNestedSequence(source.ToString(), "<temp> <d>2008-07-01Z</d> </temp>", "Valid", catalog, [0]);
        AssertNestedSequence(source.ToString(), "<temp><d>2008-07-33</d></temp>", "Invalid", catalog);
        assertion.SetAttributeValue(XNamespace.Xmlns + "types", "urn:not-schema");
        AssertNestedSequence(source.ToString(), "", "Unsupported", catalog, compileOnly: true);
    }

    private static XElement LoadAssert016() =>
        XElement.Load(Path.Combine(AppContext.BaseDirectory, "TestData", "Assertions", "assert016.xsd"));

    private static void AssertNestedSequence(string schema, string xml, string expected, bool catalog,
        int[]? datePath = null, bool compileOnly = false, long dateYear = 2008)
    {
        const string schemaUri = "https://example.test/nested-sequence.xsd";
        var sources = new Dictionary<string, string>(StringComparer.Ordinal) { [schemaUri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var compiled = catalog ? NativeSchemaSession.Create(schemaUri, sources, options)
            : NativeSchemaSession.Create(schema, options);
        var dataCompiled = catalog ? NativeSchemaNodeDataSession.Create(schemaUri, sources, options)
            : NativeSchemaNodeDataSession.Create(schema, options);
        using var session = compiled.Value;
        using var dataSession = dataCompiled.Value;
        Assert.Equal(compileOnly ? expected : "Valid", compiled.Outcome.ToString());
        Assert.Equal(compileOnly ? expected : "Valid", dataCompiled.Outcome.ToString());
        if (compileOnly) return;

        var assessed = session!.Assess(xml, context);
        var dataAssessed = dataSession!.Assess(xml, context);
        using var document = assessed.Value;
        using var dataDocument = dataAssessed.Value;
        Assert.Equal(expected, assessed.Outcome.ToString());
        Assert.Equal(expected, dataAssessed.Outcome.ToString());
        if (expected != "Valid") return;

        var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
        Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml(), LoadOptions.PreserveWhitespace)));
        Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml(), LoadOptions.PreserveWhitespace)));
        if (datePath is not null)
            Assert.Equal(dateYear, Assert.Single(dataDocument.ReadElementItems([..datePath])).DateValue.Year);
    }

    /// <summary>Qualifies the implicit attribute pair independent of assertion evaluation.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EmptyAttributeAssertionWithoutAssertion(bool catalog)
    {
        var source = XElement.Load(Path.Combine(AppContext.BaseDirectory, "TestData", "Assertions", "assert012.xsd"));
        source.Descendants(source.Name.Namespace + "assert").Single().Remove();
        var schema = source.ToString();
        AssertInlineLaxSuffix(schema, """<temp x=" 0 " y="  raw  "/>""", "Valid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="bad"/>""", "Valid", catalog);
        AssertInlineLaxSuffix(schema, """<temp y="optional"/>""", "Invalid", catalog);
    }

    /// <summary>Checks the unchanged assert012 instance and independent arithmetic controls.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EmptyAttributeAssertionDivision(bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "Assertions");
        var schema = File.ReadAllText(Path.Combine(fixture, "assert012.xsd"));
        AssertInlineLaxSuffix(schema, File.ReadAllText(Path.Combine(fixture, "assert012.n1.xml")), "Invalid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="  +001  " y="  raw  "/>""", "Valid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="2"/>""", "Invalid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="-1"/>""", "Invalid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="-0"/>""", "Invalid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="1.0"/>""", "Invalid", catalog);
        AssertInlineLaxSuffix(schema, """<temp y="missing required x"/>""", "Invalid", catalog);
        AssertInlineLaxSuffix(schema, """<temp x="1"><child/></temp>""", "Invalid", catalog);
        AssertInlineLaxSuffix(schema, $"<temp x=\"{new string('1', 257)}\"/>", "Unsupported", catalog);
        var rebound = schema.Replace("xs:integer(@x)", "types:integer(@x)", StringComparison.Ordinal)
            .Replace("<xs:assert ", """<xs:assert xmlns:types="http://www.w3.org/2001/XMLSchema" """, StringComparison.Ordinal);
        AssertInlineLaxSuffix(rebound, """<temp x="1"/>""", "Valid", catalog);
    }

    /// <summary>Assesses unchanged open016 fixtures through both assessment facades.</summary>
    /// <param name="caseName">Original fixture name.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData("open016.v1.xml", "Valid", false)]
    [InlineData("open016.n1.xml", "Invalid", false)]
    [InlineData("open016.v1.xml", "Valid", true)]
    [InlineData("open016.n1.xml", "Invalid", true)]
    public void ClosedDateSimpleContentOpen016(string caseName, string expected, bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix");
        AssertClosedDateSimpleContent(File.ReadAllText(Path.Combine(fixture, "open016.xsd")),
            File.ReadAllText(Path.Combine(fixture, caseName)), expected, catalog);
    }

    /// <summary>Checks an implicit attribute independent of the schema default and rejects a bad date.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ClosedDateSimpleContentControls(bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix", "open016.xsd");
        var defaultSchema = XElement.Load(fixture);
        var schema = new XElement(defaultSchema);
        schema.Element(schema.Name.Namespace + "defaultOpenContent")!.Remove();
        AssertClosedDateSimpleContent(schema.ToString(), """<doc evidence="  raw  ">2009-12-12</doc>""", "Valid", catalog);
        AssertClosedDateSimpleContent(schema.ToString(), "<doc>2009-12-12</doc>", "Valid", catalog);
        AssertClosedDateSimpleContent(schema.ToString(), "<doc>2009-02-31</doc>", "Invalid", catalog);
        defaultSchema.Element(defaultSchema.Name.Namespace + "defaultOpenContent")!.SetAttributeValue("appliesToEmpty", "true");
        AssertClosedDateSimpleContent(defaultSchema.ToString(), "<doc>2009-12-12</doc>", "Valid", catalog);
        AssertClosedDateSimpleContent(defaultSchema.ToString(),
            """<doc>2009-12-12<x xmlns="http://open.com/"/></doc>""", "Invalid", catalog);
    }

    private static void AssertClosedDateSimpleContent(string schema, string xml, string expected, bool catalog)
    {
        const string schemaUri = "https://example.test/date-content.xsd";
        var sources = new Dictionary<string, string>(StringComparer.Ordinal) { [schemaUri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var compiled = catalog ? NativeSchemaSession.Create(schemaUri, sources, options)
            : NativeSchemaSession.Create(schema, options);
        var dataCompiled = catalog ? NativeSchemaNodeDataSession.Create(schemaUri, sources, options)
            : NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal("Valid", compiled.Outcome.ToString());
        Assert.Equal("Valid", dataCompiled.Outcome.ToString());
        using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(dataCompiled.Value);
        var assessed = session.Assess(xml, context);
        var dataAssessed = dataSession.Assess(xml, context);
        using var document = assessed.Value;
        using var dataDocument = dataAssessed.Value;
        Assert.Equal(expected, assessed.Outcome.ToString());
        Assert.Equal(expected, dataAssessed.Outcome.ToString());
        if (expected != "Valid") return;

        var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
        Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml(), LoadOptions.PreserveWhitespace)));
        Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml(), LoadOptions.PreserveWhitespace)));
        Assert.Equal(NativeScalarKind.Date, Assert.Single(document.ReadRootItems()).Kind);
        Assert.Equal(NativeScalarKind.Date, Assert.Single(dataDocument.ReadElementItems([])).Kind);
        if (original.Attribute("evidence") is { } evidence)
        {
            Assert.Equal(evidence.Value, Assert.Single(document.ReadAttributeItems(0)).StringValue);
            Assert.Equal(evidence.Value, Assert.Single(dataDocument.ReadAttributeItems([], "", "evidence")).StringValue);
        }
        else
            Assert.Equal(0, document.AttributeCount);
    }

    /// <summary>Assesses unchanged open006 fixtures on the direct and catalog routes.</summary>
    /// <param name="caseName">Original fixture name.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData("open006.v1.xml", "Valid", false)]
    [InlineData("open006.n1.xml", "Invalid", false)]
    [InlineData("open006.v1.xml", "Valid", true)]
    [InlineData("open006.n1.xml", "Invalid", true)]
    public void DocumentDefaultInterleaveOpen006(string caseName, string expected, bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix");
        AssertInlineLaxSuffix(File.ReadAllText(Path.Combine(fixture, "open006.xsd")),
            File.ReadAllText(Path.Combine(fixture, caseName)), expected, catalog);
    }

    /// <summary>Checks omitted mode, wildcard placement and explicit precedence on both routes.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DocumentDefaultInterleaveControls(bool catalog)
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix", "open006.xsd");
        var schema = File.ReadAllText(fixture).Replace(" mode=\"interleave\"", "", StringComparison.Ordinal);
        AssertInlineLaxSuffix(schema, """<doc><x xmlns="http://open.com/">1</x><a/><b/><x xmlns="http://open.com/">2</x><c/></doc>""",
            "Valid", catalog);
        AssertInlineLaxSuffix(schema, """<doc><x xmlns="http://open.com/"/><b/></doc>""", "Invalid", catalog);
        var explicitSchema = schema.Replace("<xs:complexType>", """
            <xs:complexType>
              <xs:openContent mode="interleave"><xs:any namespace="urn:override" processContents="lax"/></xs:openContent>
            """, StringComparison.Ordinal);
        AssertInlineLaxSuffix(explicitSchema, """<doc><x xmlns="urn:override"/><a/></doc>""", "Valid", catalog);
        AssertInlineLaxSuffix(explicitSchema, """<doc><x xmlns="http://open.com/"/><a/></doc>""", "Invalid", catalog);
    }

    private const string InlineAllSuffixSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="doc">
            <xs:complexType>
              <xs:openContent mode="suffix"><xs:any namespace="urn:suffix" processContents="lax"/></xs:openContent>
              <xs:all>
                <xs:element name="a" maxOccurs="2"/>
                <xs:element name="b" minOccurs="0"/>
              </xs:all>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks unordered member counts and the boundary of the inline lax suffix.</summary>
    /// <param name="children">Instance children in document order.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<a>1</a><b>2</b><a>3</a><x xmlns=\"urn:suffix\">4</x>", "Valid")]
    [InlineData("<b/><a/><x xmlns=\"urn:suffix\"/>", "Valid")]
    [InlineData("<a/>", "Valid")]
    [InlineData("<a/><b/><a/><a/>", "Invalid")]
    [InlineData("<b/><x xmlns=\"urn:suffix\"/>", "Invalid")]
    [InlineData("<a/><x xmlns=\"urn:suffix\"/><a/>", "Invalid")]
    [InlineData("<a/><x xmlns=\"urn:suffix\"/><b/>", "Invalid")]
    public void InlineAllSuffixCounts(string children, string expected)
        => AssertInlineLaxSuffix(InlineAllSuffixSchema, $"<doc>{children}</doc>", expected);

    /// <summary>Checks the unchanged open009 instances through both source routes and facades.</summary>
    /// <param name="caseName">Original fixture name.</param>
    /// <param name="expected">Expected assessment result.</param>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData("open009.v1.xml", "Valid", false)]
    [InlineData("open009.n1.xml", "Invalid", false)]
    [InlineData("open009.v1.xml", "Valid", true)]
    [InlineData("open009.n1.xml", "Invalid", true)]
    public void InlineAllSuffixOpen009(string caseName, string expected, bool catalog)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix");
        AssertInlineLaxSuffix(File.ReadAllText(Path.Combine(path, "open009.xsd")),
            File.ReadAllText(Path.Combine(path, caseName)), expected, catalog);
    }

    /// <summary>Checks that an explicit inline suffix overrides the source default.</summary>
    /// <param name="catalog">Whether to compile through a closed catalog.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InlineAllSuffixExplicitPrecedence(bool catalog)
    {
        var schema = InlineAllSuffixSchema.Replace("""<xs:element name="doc">""", """
            <xs:defaultOpenContent mode="suffix" appliesToEmpty="false">
              <xs:any namespace="urn:default" processContents="lax"/>
            </xs:defaultOpenContent>
            <xs:element name="doc">
            """, StringComparison.Ordinal);
        AssertInlineLaxSuffix(schema, """<doc><a/><x xmlns="urn:suffix"/></doc>""", "Valid", catalog);
        AssertInlineLaxSuffix(schema, """<doc><a/><x xmlns="urn:default"/></doc>""", "Invalid", catalog);
    }

    private const string InlineLaxSuffixSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="doc">
            <xs:complexType>
              <xs:openContent mode="suffix"><xs:any namespace="http://open.com/" processContents="lax"/></xs:openContent>
              <xs:sequence>
                <xs:element name="a"/>
                <xs:element name="b" minOccurs="0"/>
                <xs:element name="c" minOccurs="0"/>
              </xs:sequence>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks that the declared sequence ends before lax wildcard assessment starts.</summary>
    /// <param name="children">Instance children in document order.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<a/><b/><c/><extra xmlns=\"http://open.com/\">42</extra>", "Valid")]
    [InlineData("<a/><extra xmlns=\"http://open.com/\">42</extra>", "Valid")]
    [InlineData("<a/><c/>", "Valid")]
    [InlineData("<a/><extra xmlns=\"http://open.com/\"/><c/>", "Invalid")]
    [InlineData("<extra xmlns=\"http://open.com/\"/>", "Invalid")]
    [InlineData("<a/><extra xmlns=\"urn:outside\"/>", "Invalid")]
    [InlineData("<a/><b/><b/>", "Invalid")]
    public void InlineLaxSuffixSequence(string children, string expected)
        => AssertInlineLaxSuffix(InlineLaxSuffixSchema, $"<doc>{children}</doc>", expected);

    /// <summary>Assesses unchanged open001 fixtures through both assessment facades.</summary>
    /// <param name="caseName">Original fixture name.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("open001.v1.xml", "Valid")]
    [InlineData("open001.n1.xml", "Invalid")]
    public void InlineLaxSuffixOpen001(string caseName, string expected)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix");
        AssertInlineLaxSuffix(File.ReadAllText(Path.Combine(path, "open001.xsd")),
            File.ReadAllText(Path.Combine(path, caseName)), expected);
    }

    /// <summary>Rejects malformed open-content IDs and collisions with annotation IDs.</summary>
    /// <param name="id">Open-content ID value.</param>
    /// <param name="annotation">Optional wrapper annotation with an ID.</param>
    [Theory]
    [InlineData("", "")]
    [InlineData("prefix:name", "")]
    [InlineData(" shared ", "<xs:annotation id=\"shared\"/>")]
    public void InlineLaxSuffixRejectsInvalidMetadata(string id, string annotation)
    {
        var schema = InlineLaxSuffixSchema.Replace("<xs:openContent mode=\"suffix\">",
            $"<xs:openContent mode=\"suffix\" id=\"{id}\">{annotation}", StringComparison.Ordinal);
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        Assert.Equal("Invalid", NativeSchemaSession.Create(schema, options).Outcome.ToString());
        Assert.Equal("Invalid", NativeSchemaNodeDataSession.Create(schema, options).Outcome.ToString());
    }

    /// <summary>Assesses explicit lax interleave around a required named empty child.</summary>
    /// <param name="children">Instance children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both facades and compilation routes.</param>
    [Theory]
    [InlineData("<foreign:before/><p/><foreign:after/>", "Valid")]
    [InlineData("<p/>", "Valid")]
    [InlineData("<foreign:before/><foreign:after/>", "Invalid")]
    [InlineData("<foreign:before/><p><a>1</a></p><foreign:after/>", "Invalid")]
    [InlineData("<p/><p/>", "Invalid")]
    [InlineData("<p/><outside/>", "Invalid")]
    [InlineData("<p unexpected='1'/>", "Unsupported")]
    public void NamedEmptyChildInterleave(string children, string expected)
    {
        AssessNamedEmptyChildInterleave(children, expected, " namespace=\"urn:other\"");
    }

    /// <summary>Assesses explicit lax interleave when both routes match the required child.</summary>
    /// <param name="children">Instance children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both facades and compilation routes.</param>
    [Theory]
    [InlineData("<foreign:before/><p/><p>lax</p><foreign:after/>", "Valid")]
    [InlineData("<p>invalid</p><p/>", "Invalid")]
    [InlineData("<p><a/></p><p/>", "Invalid")]
    [InlineData("<foreign:before/><foreign:after/>", "Invalid")]
    [InlineData("<p/><p><a/></p>", "Unsupported")]
    [InlineData("<foreign:p>lax</foreign:p><p/>", "Valid")]
    public void NamedEmptyChildInterleaveOverlap(string children, string expected)
        => AssessNamedEmptyChildInterleave(children, expected, "");

    /// <summary>Projects the source default onto the sequence while keeping the named type closed.</summary>
    /// <param name="defaultAttributes">Lexical attributes of the default declaration.</param>
    /// <param name="children">Instance children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("", "<p/><p>lax</p>", "Valid")]
    [InlineData("appliesToEmpty='false'", "<p><a>1</a></p>", "Invalid")]
    [InlineData("mode='interleave' appliesToEmpty='0'", "<foreign:before/><p/><foreign:after/>", "Valid")]
    [InlineData("appliesToEmpty='false'", "<foreign:before/>", "Invalid")]
    [InlineData("appliesToEmpty='true'", "<p/>", "Unsupported")]
    [InlineData("appliesToEmpty='1'", "<p/>", "Unsupported")]
    public void NamedEmptyChildDefaultInterleave(string defaultAttributes, string children, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:a="a" targetNamespace="a">
              <xs:defaultOpenContent {defaultAttributes}><xs:any processContents="lax"/></xs:defaultOpenContent>
              <xs:complexType name="c"/>
              <xs:element name="root">
                <xs:complexType>
                  <xs:sequence><xs:element name="p" type="a:c"/></xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var xml = $"<a:root xmlns:a='a' xmlns:foreign='urn:other'>{children}</a:root>";
        var compileOnly = expected == "Unsupported";
        AssertNestedSequence(schema, xml, expected, catalog: false, compileOnly: compileOnly);
        AssertNestedSequence(schema, xml, expected, catalog: true, compileOnly: compileOnly);
    }

    /// <summary>Assesses the finite named sequence control of open024.</summary>
    /// <param name="children">Instance children of the named-type owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<a/><b/><c/><extra xmlns='http://open.com/'>42</extra>", "Valid")]
    [InlineData("<a/><c/>", "Valid")]
    [InlineData("<a/><extra xmlns='http://open.com/'/>", "Valid")]
    [InlineData("<extra xmlns='http://open.com/'/>", "Invalid")]
    [InlineData("<a/><extra xmlns='urn:outside'/>", "Invalid")]
    [InlineData("<extra xmlns='http://open.com/'/><a/>", "Invalid")]
    [InlineData("<a/><extra xmlns='http://open.com/'/><c/>", "Invalid")]
    [InlineData("<a/><a/>", "Invalid")]
    public void FiniteNamedSequenceLaxSuffix(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="B">
                <xs:openContent mode="suffix">
                  <xs:any namespace="http://open.com/" processContents="lax"/>
                </xs:openContent>
                <xs:sequence>
                  <xs:element name="a"/>
                  <xs:element name="b" minOccurs="0"/>
                  <xs:element name="c" minOccurs="0"/>
                </xs:sequence>
              </xs:complexType>
              <xs:element name="doc" type="B"/>
            </xs:schema>
            """;
        var xml = $"<doc>{children}</doc>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses the finite named skip suffix control through both compilation routes.</summary>
    /// <param name="children">Instance children of the named-type owner.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<a/><c/><o:doc>skipped</o:doc><o:extra/>", "Valid")]
    [InlineData("<a/>", "Valid")]
    [InlineData("<o:extra/>", "Invalid")]
    [InlineData("<a/><foreign/>", "Invalid")]
    [InlineData("<a/><o:extra/><c/>", "Invalid")]
    [InlineData("<a/><o:extra><child/></o:extra>", "Unsupported")]
    [InlineData("<a/><o:extra data='1'/>", "Unsupported")]
    public void FiniteNamedSequenceSkipSuffix(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:o="urn:owner" targetNamespace="urn:owner">
              <xs:complexType name="B">
                <xs:openContent mode="suffix">
                  <xs:any namespace="urn:owner" processContents="skip"/>
                </xs:openContent>
                <xs:sequence>
                  <xs:element name="a"/>
                  <xs:element name="b" minOccurs="0"/>
                  <xs:element name="c" minOccurs="0"/>
                </xs:sequence>
              </xs:complexType>
              <xs:element name="doc" type="o:B"/>
            </xs:schema>
            """;
        var xml = $"<o:doc xmlns:o='urn:owner'>{children}</o:doc>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses the unbounded leading particle of the original skip suffix base shape.</summary>
    /// <param name="leadingCount">Number of required-particle occurrences to emit before the tail.</param>
    /// <param name="tail">Optional local and suffix elements to append.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData(2, "<b/><c/><extra xmlns='http://open.com/'>42</extra>", "Valid")]
    [InlineData(15, "<extra xmlns='http://open.com/'/>", "Valid")]
    [InlineData(16, "", "Valid")]
    [InlineData(16, "<extra xmlns='http://open.com/'/>", "Unsupported")]
    [InlineData(0, "<b/>", "Invalid")]
    [InlineData(1, "<b/><a/>", "Invalid")]
    [InlineData(1, "<extra xmlns='http://open.com/'/><c/>", "Invalid")]
    public void UnboundedNamedSequenceSkipSuffix(int leadingCount, string tail, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="B">
                <xs:openContent mode="suffix">
                  <xs:any namespace="http://open.com/" processContents="skip"/>
                </xs:openContent>
                <xs:sequence>
                  <xs:element name="a" maxOccurs="unbounded"/>
                  <xs:element name="b" minOccurs="0"/>
                  <xs:element name="c" minOccurs="0"/>
                </xs:sequence>
              </xs:complexType>
              <xs:element name="doc" type="B"/>
            </xs:schema>
            """;
        var xml = $"<doc>{string.Concat(Enumerable.Repeat("<a/>", leadingCount))}{tail}</doc>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses the named suffix restriction and verifies its narrower sequence.</summary>
    /// <param name="children">Instance children of the derived owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<a/><extra xmlns='http://open.com/'>42</extra>", "Valid")]
    [InlineData("<a/>", "Valid")]
    [InlineData("<a/><a/>", "Invalid")]
    [InlineData("<a/><b/>", "Invalid")]
    [InlineData("<extra xmlns='http://open.com/'/>", "Invalid")]
    [InlineData("<a/><extra xmlns='urn:outside'/>", "Invalid")]
    public void Open024NamedSkipToLaxSuffixRestriction(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="B">
                <xs:openContent mode="suffix"><xs:any namespace="http://open.com/" processContents="skip"/></xs:openContent>
                <xs:sequence>
                  <xs:element name="a" maxOccurs="unbounded"/>
                  <xs:element name="b" minOccurs="0"/>
                  <xs:element name="c" minOccurs="0"/>
                </xs:sequence>
              </xs:complexType>
              <xs:complexType name="R">
                <xs:complexContent>
                  <xs:restriction base="B">
                    <xs:openContent mode="suffix"><xs:any namespace="http://open.com/" processContents="lax"/></xs:openContent>
                    <xs:sequence><xs:element name="a"/></xs:sequence>
                  </xs:restriction>
                </xs:complexContent>
              </xs:complexType>
              <xs:element name="doc" type="R"/>
            </xs:schema>
            """;
        var xml = $"<doc>{children}</doc>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses an owner-local descendant count on a finite nested sequence.</summary>
    /// <param name="path">Absolute or relative descendant path within the assertion subtree.</param>
    /// <param name="leaves">Leaves under the required branch.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("//n", "<n>one</n>", "Valid")]
    [InlineData("//n", "", "Invalid")]
    [InlineData("//n", "<n>one</n><n>two</n>", "Invalid")]
    [InlineData(".//n", "<n>one</n>", "Valid")]
    [InlineData(".//n", "", "Invalid")]
    [InlineData(".//n", "<n>one</n><n>two</n>", "Invalid")]
    public void FiniteNestedDescendantCount(string path, string leaves, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element name="branch">
                      <xs:complexType>
                        <xs:sequence><xs:element name="n" type="xs:string" minOccurs="0" maxOccurs="2"/></xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                  <xs:assert test="count({path}) eq 1"/>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var xml = $"<root><branch>{leaves}</branch></root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Verifies that each inline owner counts only its own descendants.</summary>
    /// <param name="path">Absolute or relative descendant path in the assertion data model.</param>
    /// <param name="children">Root children containing independently assessed owners.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("//n", "<n>outside</n><owner><branch><n>one</n></branch></owner>", "Valid")]
    [InlineData("//n", "<n>outside</n><owner><branch/></owner>", "Invalid")]
    [InlineData("//n", "<owner><branch><n>one</n></branch></owner><owner><branch><n>two</n></branch></owner>", "Valid")]
    [InlineData("//n", "<owner><branch><n>one</n></branch></owner><owner><branch/></owner>", "Invalid")]
    [InlineData(".//n", "<n>outside</n><owner><branch><n>one</n></branch></owner>", "Valid")]
    [InlineData(".//n", "<owner><branch/><n>misplaced</n></owner>", "Invalid")]
    public void FiniteNestedDescendantOwnerScope(string path, string children, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="n" type="xs:string" minOccurs="0"/>
                <xs:element name="owner" maxOccurs="2"><xs:complexType>
                  <xs:sequence><xs:element name="branch"><xs:complexType><xs:sequence>
                    <xs:element name="n" type="xs:string" minOccurs="0" maxOccurs="2"/>
                  </xs:sequence></xs:complexType></xs:element></xs:sequence>
                  <xs:assert test="count({path}) eq 1"/>
                </xs:complexType></xs:element>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var xml = $"<root>{children}</root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses a descendant assertion introduced by a finite named extension.</summary>
    /// <param name="path">Absolute or relative descendant path in the assertion data model.</param>
    /// <param name="children">Root children containing independently assessed named owners.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("//n", "<n>outside</n><owner><n>one</n></owner>", "Valid")]
    [InlineData("//n", "<n>outside</n><owner/>", "Invalid")]
    [InlineData("//n", "<owner><n>one</n></owner><owner><n>two</n></owner>", "Valid")]
    [InlineData("//n", "<owner><n>one</n></owner><owner/>", "Invalid")]
    [InlineData(".//n", "<owner><n>one</n></owner>", "Valid")]
    [InlineData(".//n", "<owner><n>one</n><n>two</n></owner>", "Invalid")]
    public void NamedExtensionDescendantCount(string path, string children, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="B"><xs:sequence>
                <xs:element name="n" type="xs:string" minOccurs="0" maxOccurs="2"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="D"><xs:complexContent><xs:extension base="B">
                <xs:assert test="count({path}) eq 1"/>
              </xs:extension></xs:complexContent></xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="n" type="xs:string" minOccurs="0"/>
                <xs:element name="owner" type="D" maxOccurs="2"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var xml = $"<root>{children}</root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses a descendant assertion inherited from an original named base.</summary>
    /// <param name="path">Absolute or relative descendant path in the base assertion.</param>
    /// <param name="children">Root children containing independently assessed named owners.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("//n", "<n>outside</n><owner><n>one</n></owner>", "Valid")]
    [InlineData("//n", "<n>outside</n><owner/>", "Invalid")]
    [InlineData("//n", "<owner><n>one</n></owner><owner><n>two</n></owner>", "Valid")]
    [InlineData("//n", "<owner><n>one</n></owner><owner/>", "Invalid")]
    [InlineData(".//n", "<owner><n>one</n></owner>", "Valid")]
    [InlineData(".//n", "<owner><n>one</n><n>two</n></owner>", "Invalid")]
    public void NamedInheritedDescendantCount(string path, string children, string expected)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="B">
                <xs:sequence><xs:element name="n" type="xs:string" minOccurs="0" maxOccurs="2"/></xs:sequence>
                <xs:assert test="count({path}) eq 1"/>
              </xs:complexType>
              <xs:complexType name="D"><xs:complexContent><xs:extension base="B"/></xs:complexContent></xs:complexType>
              <xs:element name="root"><xs:complexType><xs:sequence>
                <xs:element name="n" type="xs:string" minOccurs="0"/>
                <xs:element name="owner" type="D" maxOccurs="2"/>
              </xs:sequence></xs:complexType></xs:element>
            </xs:schema>
            """;
        var xml = $"<root>{children}</root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses both edges of an optional singleton cycle between original named types.</summary>
    /// <param name="children">Children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("", "Valid")]
    [InlineData("<b><a><b/></a></b>", "Valid")]
    [InlineData("<b><b/></b>", "Invalid")]
    [InlineData("<b/><b/>", "Invalid")]
    [InlineData("<b><a/><a/></b>", "Invalid")]
    public void BoundedMutualNamedTypeCycle(string children, string expected)
        => AssessNamedCycle($"<root>{children}</root>", expected);

    /// <summary>Verifies the total number of elements admitted along the cycle.</summary>
    /// <param name="count">Number of elements including the global root.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData(16, "Valid")]
    [InlineData(17, "Unsupported")]
    public void BoundedMutualNamedTypeCycleCapacity(int count, string expected)
    {
        var xml = "";
        for (var depth = count - 1; depth >= 0; depth--)
        {
            var name = depth == 0 ? "root" : depth % 2 == 0 ? "a" : "b";
            xml = $"<{name}>{xml}</{name}>";
        }
        AssessNamedCycle(xml, expected);
    }

    /// <summary>Assesses finite repeated edges on both named cycle types.</summary>
    /// <param name="children">Children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<b><a/><a/></b><b/>", "Valid")]
    [InlineData("<b/><b/><b/>", "Invalid")]
    [InlineData("<b><a/><a/><a/></b>", "Invalid")]
    [InlineData("<b><a/><b/></b>", "Invalid")]
    public void FiniteRepeatedNamedTypeCycle(string children, string expected)
        => AssessNamedCycle($"<root>{children}</root>", expected, maximum: "2");

    /// <summary>Verifies that shallow branches share a single traversal capacity.</summary>
    /// <param name="secondBranchLength">Length of the second branch.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData(7, "Valid")]
    [InlineData(8, "Unsupported")]
    public void FiniteRepeatedNamedTypeCycleCapacity(int secondBranchLength, string expected)
    {
        static string Branch(int length)
        {
            var xml = "";
            for (var depth = length - 1; depth >= 0; depth--)
            {
                var name = depth % 2 == 0 ? "b" : "a";
                xml = $"<{name}>{xml}</{name}>";
            }
            return xml;
        }

        AssessNamedCycle($"<root>{Branch(8)}{Branch(secondBranchLength)}</root>", expected, maximum: "2");
    }

    /// <summary>Assesses optional unbounded edges on a bounded named-type cycle.</summary>
    /// <param name="children">Children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<b><a/><a/><a/></b><b/><b/>", "Valid")]
    [InlineData("<b><a/><b/></b>", "Invalid")]
    public void UnboundedNamedTypeCycle(string children, string expected)
        => AssessNamedCycle($"<root>{children}</root>", expected, maximum: "unbounded");

    /// <summary>Checks the full traversal budget when one owner has many children.</summary>
    /// <param name="children">Number of child elements below the global root.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData(15, "Valid")]
    [InlineData(16, "Unsupported")]
    public void UnboundedNamedTypeCycleCapacity(int children, string expected)
        => AssessNamedCycle($"<root>{string.Concat(Enumerable.Repeat("<b/>", children))}</root>",
            expected, maximum: "unbounded");

    /// <summary>Assesses ordered recursive particles that use the same named target.</summary>
    /// <param name="children">Children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<b><a><d/></a></b><b/><c/><d/>", "Valid")]
    [InlineData("<d/>", "Valid")]
    [InlineData("<b/><d/><c/>", "Invalid")]
    [InlineData("<c/><c/>", "Invalid")]
    [InlineData("<d><a><c/><b/></a></d>", "Invalid")]
    public void OrderedNamedTypeCycle(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="A"><xs:sequence>
                <xs:element name="b" type="B" minOccurs="0" maxOccurs="unbounded"/>
                <xs:element name="c" type="B" minOccurs="0"/>
                <xs:element name="d" type="B" minOccurs="0" maxOccurs="2"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="B"><xs:sequence>
                <xs:element name="a" type="A" minOccurs="0" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>
              <xs:element name="root" type="A"/>
            </xs:schema>
            """;
        var xml = $"<root>{children}</root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses an ordered recursive sequence with distinct named targets.</summary>
    /// <param name="children">Children of the global owner.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<b><fromB><c><fromC/></c></fromB></b><c/><d><fromD/></d>", "Valid")]
    [InlineData("<d/>", "Valid")]
    [InlineData("<b><fromC/></b>", "Invalid")]
    [InlineData("<c><fromC/><fromC/></c>", "Invalid")]
    [InlineData("<d><fromD><c/><b/></fromD></d>", "Invalid")]
    public void DistinctTargetsNamedTypeCycle(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="A"><xs:sequence>
                <xs:element name="b" type="B" minOccurs="0" maxOccurs="unbounded"/>
                <xs:element name="c" type="C" minOccurs="0" maxOccurs="unbounded"/>
                <xs:element name="d" type="D" minOccurs="0" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="B"><xs:sequence>
                <xs:element name="fromB" type="A" minOccurs="0" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="C"><xs:sequence>
                <xs:element name="fromC" type="A" minOccurs="0"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="D"><xs:sequence>
                <xs:element name="fromD" type="A" minOccurs="0" maxOccurs="2"/>
              </xs:sequence></xs:complexType>
              <xs:element name="root" type="A"/>
            </xs:schema>
            """;
        var xml = $"<root>{children}</root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Assesses local and inherited assertions on recursive extension owners.</summary>
    /// <param name="children">Children of the recursive global root.</param>
    /// <param name="expected">Expected assessment result on both compilation routes and facades.</param>
    [Theory]
    [InlineData("<d2><back2><d1><back1><b1/></back1></d1><d1><back1><b1/></back1></d1></back2></d2>", "Valid")]
    [InlineData("<d1><back1><b1/></back1></d1><d2><back2><d1><back1><b1/></back1></d1></back2></d2>", "Invalid")]
    [InlineData("<b1/><d1/>", "Invalid")]
    [InlineData("<d1><back1><b1/><b1/></back1></d1>", "Invalid")]
    [InlineData("<d2><back1/></d2>", "Invalid")]
    public void RecursiveNamedExtensionAssertions(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="R"/>
              <xs:complexType name="R"><xs:sequence>
                <xs:element name="b1" type="B1" minOccurs="0" maxOccurs="unbounded"/>
                <xs:element name="d1" type="D1" minOccurs="0" maxOccurs="unbounded"/>
                <xs:element name="d2" type="D2" minOccurs="0" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="B1"><xs:sequence>
                <xs:element name="back1" type="R" minOccurs="0" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="D1"><xs:complexContent><xs:extension base="B1">
                <xs:assert test="count(//b1) eq 1"/>
              </xs:extension></xs:complexContent></xs:complexType>
              <xs:complexType name="B2"><xs:sequence>
                <xs:element name="back2" type="R" minOccurs="0" maxOccurs="unbounded"/>
              </xs:sequence><xs:assert test="count(//d1) eq 2"/></xs:complexType>
              <xs:complexType name="D2"><xs:complexContent><xs:extension base="B2"/></xs:complexContent></xs:complexType>
            </xs:schema>
            """;
        var xml = $"<root>{children}</root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    private static void AssessNamedCycle(string xml, string expected, string maximum = "1")
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="A"><xs:sequence>
                <xs:element name="b" type="B" minOccurs="0" maxOccurs="{maximum}"/>
              </xs:sequence></xs:complexType>
              <xs:complexType name="B"><xs:sequence>
                <xs:element name="a" type="A" minOccurs="0" maxOccurs="{maximum}"/>
              </xs:sequence></xs:complexType>
              <xs:element name="root" type="A"/>
            </xs:schema>
            """;
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    private static void AssessNamedEmptyChildInterleave(string children, string expected, string namespaceConstraint)
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:a="a" targetNamespace="a">
              <xs:complexType name="c"/>
              <xs:element name="root">
                <xs:complexType>
                  <xs:openContent mode="interleave">
                    <xs:any processContents="lax"{namespaceConstraint}/>
                  </xs:openContent>
                  <xs:sequence><xs:element name="p" type="a:c"/></xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var xml = $"<a:root xmlns:a='a' xmlns:foreign='urn:other'>{children}</a:root>";
        AssertNestedSequence(schema, xml, expected, catalog: false);
        AssertNestedSequence(schema, xml, expected, catalog: true);
    }

    /// <summary>Checks ordered sibling attribution and disjoint skip interleave on both compilation routes.</summary>
    /// <param name="children">Instance content in document order.</param>
    /// <param name="expected">Expected assessment result or compilation refusal.</param>
    /// <param name="constraint">Wildcard namespace or exclusion.</param>
    [Theory]
    [InlineData("<A/><zizz/><b/><c/><d/><e/>", "Valid")]
    [InlineData("<A/><c/><b/><c/><d/>", "Invalid")]
    [InlineData("<a/><A/>", "Invalid")]
    [InlineData("<A/><a/>", "Invalid")]
    [InlineData("<c/><A/>", "Invalid")]
    [InlineData("<b/><b/>", "Invalid")]
    [InlineData("<c/><b/>", "Invalid")]
    [InlineData("<a>head</a><z>skip</z><b>local</b>", "Valid")]
    [InlineData("<b xmlns='urn:other'/><b/>", "Valid")]
    [InlineData("<x><y/></x>", "Unsupported")]
    [InlineData("<A/><b xmlns='urn:other'/><c/>", "Valid", "namespace='##other'")]
    [InlineData("<z/>", "Invalid", "namespace='##other'")]
    [InlineData("<b/>", "Refused", "")]
    [InlineData("<b/>", "Refused", "notQName='##defined'")]
    [InlineData("<b/>", "Refused", "notQName='##definedSibling b'")]
    public void NamedSequenceSkipInterleave(string children, string expected, string constraint = "notQName='##definedSibling'")
    {
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:defaultOpenContent mode="interleave">
                <xs:any processContents="skip" {constraint}/>
              </xs:defaultOpenContent>
              <xs:element name="root" type="content"/>
              <xs:complexType name="content">
                <xs:sequence>
                  <xs:element ref="a" minOccurs="0"/>
                  <xs:element name="b" type="xs:string" minOccurs="0"/>
                  <xs:element name="c" type="xs:string" minOccurs="0"/>
                </xs:sequence>
              </xs:complexType>
              <xs:element name="a" type="xs:string"/>
              <xs:element name="A" substitutionGroup="a"/>
            </xs:schema>
            """;
        foreach (var catalog in new[] { false, true })
            AssertInlineLaxSuffix(schema, $"<root>{children}</root>", expected, catalog);
    }

    /// <summary>Checks that explicit skip interleave cannot replace a required particle.</summary>
    /// <param name="children">Instance children surrounding the required particle.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<z/><item>required</item><z/>", "Valid")]
    [InlineData("<z/>", "Invalid")]
    [InlineData("<item/><z/><item/>", "Invalid")]
    public void RequiredSiblingSkipInterleave(string children, string expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="content"/>
              <xs:complexType name="content">
                <xs:openContent><xs:any processContents="skip" notQName="##definedSibling"/></xs:openContent>
                <xs:sequence><xs:element name="item" type="xs:string"/></xs:sequence>
              </xs:complexType>
            </xs:schema>
            """;
        foreach (var catalog in new[] { false, true })
            AssertInlineLaxSuffix(schema, $"<root>{children}</root>", expected, catalog);
    }

    private const string LocalLaxSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="Record"><xs:sequence>
            <xs:element name="amount" type="xs:integer"/>
            <xs:element name="count" type="xs:integer"/>
            <xs:any namespace="##local" processContents="lax"/>
          </xs:sequence></xs:complexType>
          <xs:element name="root" type="Record"/>
          <xs:element name="amount" type="xs:decimal"/>
          <xs:element name="small" substitutionGroup="amount" type="xs:byte"/>
        </xs:schema>
        """;

    /// <summary>Checks exact attribution and local type compatibility in both creation modes.</summary>
    /// <param name="children">Original child elements.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<amount>-1</amount><count>2</count><small>127</small>", "Valid")]
    [InlineData("<amount>-1</amount><count>2</count><small>128</small>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count><amount>3.5</amount>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count><amount>3</amount>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count><count>3</count>", "Valid")]
    [InlineData("<amount>1</amount><count>2</count><count>3.5</count>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count><other>text</other>", "Valid")]
    [InlineData("<amount>1</amount><count>2</count><other xmlns='urn:x'/>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count><a/><b/>", "Invalid")]
    [InlineData("<small>1</small><count>2</count><other/>", "Invalid")]
    [InlineData("<amount>1</amount><count>2</count><other><nested/></other>", "Unsupported")]
    [InlineData("<amount>1</amount><count>2</count><other xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:type='Record'/>", "Unsupported")]
    public void LocalLaxAttribution(string children, string expected)
    {
        foreach (var catalog in new[] { false, true })
            AssertInlineLaxSuffix(LocalLaxSchema, $"<root>{children}</root>", expected, catalog, integerTail: true);
    }

    /// <summary>Reads global and locally governed integers from the wildcard position.</summary>
    /// <param name="name">Name selected in the last position.</param>
    /// <param name="type">Built-in type of the global head.</param>
    [Theory]
    [InlineData("small", "decimal")]
    [InlineData("count", "decimal")]
    [InlineData("amount", "integer")]
    [InlineData("amount", "short")]
    public void LocalLaxTypedRead(string name, string type)
    {
        var schema = LocalLaxSchema.Replace("xs:decimal", "xs:" + type, StringComparison.Ordinal);
        var xml = $"<root><amount>1</amount><count>2</count><{name}>+006</{name}></root>";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var scalar = NativeSchemaSession.Create(schema, options).Value!;
        using var nodes = NativeSchemaNodeDataSession.Create(schema, options).Value!;
        using var values = scalar.Assess(xml, context).Value!;
        using var data = nodes.Assess(xml, context).Value!;
        Assert.Equal(6, values.ReadScalar(2).IntegerValue);
        Assert.Equal(6, data.ReadElement([2]).IntegerValue);
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(values.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(data.ExportXml())));
    }

    /// <summary>Leaves other wildcard grammars outside the local tail profile.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Unsupported replacement.</param>
    [Theory]
    [InlineData("##local", "##any")]
    [InlineData("lax", "strict")]
    [InlineData("lax", "skip")]
    [InlineData("xs:any ", "xs:any maxOccurs='2' ")]
    [InlineData("xs:any ", "xs:any minOccurs='0' ")]
    public void LocalLaxScope(string before, string after) =>
        AssertInlineLaxSuffix(LocalLaxSchema.Replace(before, after, StringComparison.Ordinal), "<root/>", "Refused");

    private static string SiblingSchema(bool unordered, string maximum = "unbounded")
    {
        var group = unordered ? "all" : "sequence";
        var minimum = unordered ? 0 : 1;
        return $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="record"/>
              <xs:complexType name="record">
                <xs:{{group}}>
                  <xs:element ref="head" minOccurs="{{minimum}}"/>
                  <xs:element name="label" type="xs:string" minOccurs="{{minimum}}"/>
                  <xs:element name="note" type="xs:string" minOccurs="{{minimum}}"/>
                  <xs:any processContents="skip" notQName="##definedSibling"
                          minOccurs="{{minimum}}" maxOccurs="{{maximum}}"/>
                </xs:{{group}}>
              </xs:complexType>
              <xs:element name="head" type="xs:string"/>
              <xs:element name="member" substitutionGroup="head"/>
            </xs:schema>
            """;
    }

    private const string OrderedPrefix = "<member>one</member><label>two</label><note>three</note>";

    /// <summary>Checks sibling attribution, skipped leaf readback and original order in both sessions.</summary>
    /// <param name="unordered">Whether to use optional all members.</param>
    /// <param name="children">Instance children.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(false, OrderedPrefix + "<extra>four</extra><p:label xmlns:p='urn:p'>five</p:label>", "Valid")]
    [InlineData(false, OrderedPrefix, "Invalid")]
    [InlineData(false, "<extra/>" + OrderedPrefix + "<extra/>", "Invalid")]
    [InlineData(false, OrderedPrefix + "<member/>", "Invalid")]
    [InlineData(false, OrderedPrefix + "<head/>", "Invalid")]
    [InlineData(false, OrderedPrefix + "<extra/><label/>", "Invalid")]
    [InlineData(false, "<head/><member/><label/><note/><extra/>", "Invalid")]
    [InlineData(false, OrderedPrefix + "<extra><nested/></extra>", "Unsupported")]
    [InlineData(true, "", "Valid")]
    [InlineData(true, "<note>x</note><p:label xmlns:p='urn:p'>y</p:label><label>z</label><member>t</member>", "Valid")]
    [InlineData(true, "<member/><extra/><head/>", "Invalid")]
    [InlineData(true, "<head/><extra/><member/>", "Invalid")]
    [InlineData(true, "<note/><extra/><note/>", "Invalid")]
    [InlineData(true, "<extra attr='1'/>", "Unsupported")]
    public void SiblingAttribution(bool unordered, string children, string expected)
    {
        foreach (var catalog in new[] { false, true })
            AssertInlineLaxSuffix(SiblingSchema(unordered), $"<root>{children}</root>", expected, catalog);
    }

    /// <summary>Separates wildcard cardinality from the shared child budget.</summary>
    /// <param name="unordered">Whether wildcard children may precede the declared members.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SiblingBounds(bool unordered)
    {
        string Xml(int count)
        {
            var extras = string.Concat(Enumerable.Repeat("<extra>v</extra>", count));
            return "<root>" + (unordered ? extras + OrderedPrefix : OrderedPrefix + extras) + "</root>";
        }
        foreach (var catalog in new[] { false, true })
        {
            AssertInlineLaxSuffix(SiblingSchema(unordered, "2"), Xml(2), "Valid", catalog);
            AssertInlineLaxSuffix(SiblingSchema(unordered, "2"), Xml(3), "Invalid", catalog);
            AssertInlineLaxSuffix(SiblingSchema(unordered), Xml(13), "Valid", catalog);
            AssertInlineLaxSuffix(SiblingSchema(unordered), Xml(14), "Unsupported", catalog);
        }
    }

    /// <summary>Checks that other exclusion sets, processing modes and types stay outside this profile.</summary>
    /// <param name="before">Original fragment.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("##definedSibling", "##definedSibling head")]
    [InlineData("##definedSibling", "head member label note")]
    [InlineData("skip", "lax")]
    [InlineData("xs:string", "xs:int")]
    [InlineData("unbounded", "17")]
    [InlineData("unbounded", "2147483647")]
    public void SiblingExclusions(string before, string after)
    {
        foreach (var unordered in new[] { false, true })
            AssertInlineLaxSuffix(SiblingSchema(unordered).Replace(before, after), "<root/>", "Refused");
    }

    private static void AssertInlineLaxSuffix(string schema, string xml, string expected, bool catalog = false, bool integerTail = false)
    {
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        const string schemaUri = "https://example.test/inline-suffix.xsd";
        var sources = new Dictionary<string, string>(StringComparer.Ordinal) { [schemaUri] = schema };
        var compiled = catalog ? NativeSchemaSession.Create(schemaUri, sources, options)
            : NativeSchemaSession.Create(schema, options);
        var dataCompiled = catalog ? NativeSchemaNodeDataSession.Create(schemaUri, sources, options)
            : NativeSchemaNodeDataSession.Create(schema, options);
        if (expected == "Refused")
        {
            Assert.Equal("Unsupported", compiled.Outcome.ToString());
            Assert.Equal("Unsupported", dataCompiled.Outcome.ToString());
            return;
        }
        Assert.Equal("Valid", compiled.Outcome.ToString());
        Assert.Equal("Valid", dataCompiled.Outcome.ToString());
        using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(dataCompiled.Value);
        var assessed = session.Assess(xml, context);
        var dataAssessed = dataSession.Assess(xml, context);
        using var document = assessed.Value;
        using var dataDocument = dataAssessed.Value;
        Assert.Equal(expected, assessed.Outcome.ToString());
        Assert.Equal(expected, dataAssessed.Outcome.ToString());
        if (expected == "Valid")
        {
            var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
            Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml(), LoadOptions.PreserveWhitespace)));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml(), LoadOptions.PreserveWhitespace)));
            foreach (var (child, index) in original.Elements().Select((child, index) => (child, index)))
            {
                if (integerTail && child.Name != "other")
                {
                    var value = int.Parse(child.Value, CultureInfo.InvariantCulture);
                    Assert.Equal(value, Assert.Single(document.ReadScalarItems(index)).IntegerValue);
                    Assert.Equal(value, Assert.Single(dataDocument.ReadElementItems([index])).IntegerValue);
                    continue;
                }
                Assert.Equal(child.Value, Assert.Single(document.ReadScalarItems(index)).StringValue);
                Assert.Equal(child.Value, Assert.Single(dataDocument.ReadElementItems([index])).StringValue);
            }
        }
    }

    /// <summary>Assesses an interleaved extension declared on a singleton local sequence member.</summary>
    /// <param name="children">Children of the local member.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<z>3</z><extra>leaf</extra><y>2</y><x>1</x>", "Valid")]
    [InlineData("<z>3</z><extra>leaf</extra><y>2</y>", "Invalid")]
    [InlineData("<z>bad</z><extra>leaf</extra><y>2</y><x>1</x>", "Invalid")]
    [InlineData("<z>3</z><extra><unexpected/></extra><y>2</y><x>1</x>", "Unsupported")]
    public void NestedInterleavedAllExtension(string children, string expected)
        => AssertNestedDerivedAll(children, expected, restriction: false);

    /// <summary>Assesses the closed content of a nested restriction of an interleaved all group.</summary>
    /// <param name="children">Children of the local member.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    [Theory]
    [InlineData("<y>2</y><x>1</x>", "Valid")]
    [InlineData("<y>2</y><extra>leaf</extra><x>1</x>", "Invalid")]
    [InlineData("<x>1</x><y>2</y><extra>leaf</extra>", "Invalid")]
    [InlineData("<x>1</x><x>2</x><y>2</y>", "Invalid")]
    [InlineData("<y>2</y>", "Invalid")]
    [InlineData("<y>2</y><x>bad</x>", "Invalid")]
    public void NestedClosedAllRestriction(string children, string expected)
        => AssertNestedDerivedAll(children, expected, restriction: true);

    private static void AssertNestedDerivedAll(string children, string expected, bool restriction)
    {
        const string interleavedExtension = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:complexType name="Base">
                <xs:openContent mode="suffix"><xs:any processContents="lax"/></xs:openContent>
                <xs:all><xs:element name="x" type="xs:integer"/><xs:element name="y" type="xs:integer"/></xs:all>
              </xs:complexType>
              <xs:complexType name="Derived">
                <xs:complexContent><xs:extension base="Base">
                  <xs:openContent mode="interleave"><xs:any processContents="lax"/></xs:openContent>
                  <xs:all><xs:element name="z" type="xs:integer"/></xs:all>
                </xs:extension></xs:complexContent>
              </xs:complexType>
              <xs:element name="root">
                <xs:complexType><xs:sequence><xs:element name="local" type="Derived"/></xs:sequence></xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        var schema = restriction
            ? interleavedExtension
                .Replace("""<xs:openContent mode="interleave"><xs:any processContents="lax"/></xs:openContent>""", "", StringComparison.Ordinal)
                .Replace("mode=\"suffix\"", "mode=\"interleave\"", StringComparison.Ordinal)
                .Replace("xs:extension", "xs:restriction", StringComparison.Ordinal)
                .Replace("""<xs:element name="z" type="xs:integer"/>""",
                    """<xs:element name="x" type="xs:integer"/><xs:element name="y" type="xs:integer"/>""",
                    StringComparison.Ordinal)
            : interleavedExtension;
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<root><local>{children}</local></root>";
        var compiled = NativeSchemaSession.Create(schema, options);
        var dataCompiled = NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal("Valid", compiled.Outcome.ToString());
        Assert.Equal("Valid", dataCompiled.Outcome.ToString());
        using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(dataCompiled.Value);
        var assessed = session.Assess(xml, context);
        var dataAssessed = dataSession.Assess(xml, context);
        using var document = assessed.Value;
        using var dataDocument = dataAssessed.Value;
        Assert.Equal(expected, assessed.Outcome.ToString());
        Assert.Equal(expected, dataAssessed.Outcome.ToString());
        if (expected == "Valid")
        {
            var original = XElement.Parse(xml);
            Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml())));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml())));
            Assert.Equal(restriction ? 2 : 3, Assert.Single(dataDocument.ReadElementItems([0, 0])).IntegerValue);
            Assert.Equal(1, Assert.Single(dataDocument.ReadElementItems([0, restriction ? 1 : 3])).IntegerValue);
            if (!restriction)
                Assert.Equal("leaf", Assert.Single(dataDocument.ReadElementItems([0, 1])).StringValue);
        }
    }

    /// <summary>Checks the boundary between required all members and a lax suffix.</summary>
    /// <param name="children">Children of the instance root.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="wildcardNamespace">The namespace constraint on the lax suffix.</param>
    [Theory]
    [InlineData("<y>2</y><x>1</x>", "Valid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><t:extra/><t:known>3</t:known>", "Valid", "urn:open-all")]
    [InlineData("<x>1</x><t:extra/><y>2</y>", "Invalid", "urn:open-all")]
    [InlineData("<t:extra/><x>1</x><y>2</y>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><t:extra/>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><x>3</x>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><t:extra/><x>3</x>", "Invalid", "urn:open-all")]
    [InlineData("<x>bad</x><y>2</y><t:extra/>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><t:known>bad</t:known>", "Invalid", "urn:open-all")]
    [InlineData("<x>1</x><y>2</y><extra/>", "Invalid", "urn:open-all")]
    [InlineData("<y>2</y><x>1</x><x>untyped</x><y>untyped</y>", "Valid", "##any")]
    [InlineData("<x>1</x><x>2</x><y>3</y>", "Invalid", "##any")]
    [InlineData("<t:extra/><x>1</x><y>2</y>", "Invalid", "##any")]
    [InlineData("<x>bad</x><y>2</y><x>1</x>", "Invalid", "##any")]
    [InlineData("<x>1</x><y>2</y><x>untyped</x><t:known>3</t:known>", "Valid", "##any")]
    [InlineData("<x>1</x><y>2</y><x>untyped</x><t:known>bad</t:known>", "Invalid", "##any")]
    [InlineData("<t:x>1</t:x><t:y>2</t:y><t:x>true</t:x>", "Valid", "qualified")]
    [InlineData("<t:x>1</t:x><t:y>2</t:y><t:x>3</t:x>", "Invalid", "qualified")]
    public void NamedOpenAllSuffix(string children, string expected, string wildcardNamespace)
        => AssertNamedOpenAll(children, expected, wildcardNamespace, """ mode="suffix" """);

    /// <summary>Checks the priority of unused all members over interleaved lax content.</summary>
    /// <param name="children">Children of the instance root.</param>
    /// <param name="expected">Expected assessment result on both facades.</param>
    /// <param name="wildcardNamespace">The namespace constraint on the lax wildcard.</param>
    /// <param name="explicitMode">Whether to specify interleave explicitly.</param>
    [Theory]
    [InlineData("<t:extra/><y>2</y><t:known>3</t:known><x>1</x><t:end/>", "Valid", "urn:open-all", true)]
    [InlineData("<y>2</y><extra/><x>1</x>", "Valid", "##any", false)]
    [InlineData("<x>1</x><x>untyped</x><y>2</y>", "Valid", "##any", true)]
    [InlineData("<x>1</x><t:extra/>", "Invalid", "##any", true)]
    [InlineData("<x>1</x><extra/><y>2</y>", "Invalid", "urn:open-all", true)]
    [InlineData("<x>1</x><t:known>bad</t:known><y>2</y>", "Invalid", "##any", true)]
    [InlineData("<t:x>1</t:x><t:x>true</t:x><t:y>2</t:y>", "Valid", "qualified", true)]
    [InlineData("<t:x>1</t:x><t:x>3</t:x><t:y>2</t:y>", "Invalid", "qualified", true)]
    [InlineData("<t:x>true</t:x><t:x>1</t:x><t:y>2</t:y>", "Invalid", "qualified", true)]
    public void NamedOpenAllInterleave(string children, string expected, string wildcardNamespace, bool explicitMode)
        => AssertNamedOpenAll(children, expected, wildcardNamespace, explicitMode ? """ mode="interleave" """ : "");

    private static void AssertNamedOpenAll(string children, string expected, string wildcardNamespace, string modeAttribute)
    {
        var qualified = wildcardNamespace == "qualified";
        var wildcard = qualified ? "##any" : wildcardNamespace;
        var form = qualified ? "qualified" : "unqualified";
        var schema = $"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:open-all"
                       targetNamespace="urn:open-all" elementFormDefault="{form}">
              <xs:complexType name="OpenAll">
                <xs:openContent{modeAttribute}>
                  <xs:any namespace="{wildcard}" processContents="lax"/>
                </xs:openContent>
                <xs:all>
                  <xs:element name="x" type="xs:integer"/>
                  <xs:element name="y" type="xs:integer"/>
                </xs:all>
              </xs:complexType>
              <xs:element name="root" type="t:OpenAll"/>
              <xs:element name="known" type="xs:integer"/>
              <xs:element name="x" type="xs:boolean"/>
            </xs:schema>
            """;
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var xml = $"<t:root xmlns:t=\"urn:open-all\">{children}</t:root>";
        var compiled = NativeSchemaSession.Create(schema, options);
        var dataCompiled = NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal("Valid", compiled.Outcome.ToString());
        Assert.Equal("Valid", dataCompiled.Outcome.ToString());
        using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
        using var dataSession = Assert.IsType<NativeSchemaNodeDataSession>(dataCompiled.Value);
        var result = session.Assess(xml, context);
        var dataResult = dataSession.Assess(xml, context);
        using var document = result.Value;
        using var dataDocument = dataResult.Value;
        Assert.Equal(expected, result.Outcome.ToString());
        Assert.Equal(expected, dataResult.Outcome.ToString());
        if (expected == "Valid")
        {
            var original = XElement.Parse(xml);
            Assert.True(XNode.DeepEquals(original, XElement.Parse(document!.ExportXml())));
            Assert.True(XNode.DeepEquals(original, XElement.Parse(dataDocument!.ExportXml())));
        }
    }

    /// <summary>Gets authored original inputs through both owned facades.</summary><returns>Case payload and facade selector.</returns>
    public static IEnumerable<object[]> Cases(){using var p=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"TestData","StrictSuffix","cases.json")));foreach(var r in p.RootElement.GetProperty("cases").EnumerateArray())foreach(bool data in new[]{false,true})yield return[r.GetProperty("id").GetString()!,r.GetRawText(),data];}
    /// <summary>Assesses unchanged upstream open-content instances through both facades.</summary>
    /// <param name="schemaName">The upstream fixture schema name.</param>
    /// <param name="data">Whether to use the node-data facade.</param>
    /// <param name="valid">Whether to use the positive upstream instance.</param>
    [Theory]
    [InlineData("open010", false, true)]
    [InlineData("open010", false, false)]
    [InlineData("open010", true, true)]
    [InlineData("open010", true, false)]
    [InlineData("open011", false, true)]
    [InlineData("open011", false, false)]
    [InlineData("open011", true, true)]
    [InlineData("open011", true, false)]
    [InlineData("open012", false, true)]
    [InlineData("open012", false, false)]
    [InlineData("open012", true, true)]
    [InlineData("open012", true, false)]
    [InlineData("open013", false, true)]
    [InlineData("open013", false, false)]
    [InlineData("open013", true, true)]
    [InlineData("open013", true, false)]
    [InlineData("open007", false, true)]
    [InlineData("open007", false, false)]
    [InlineData("open007", true, true)]
    [InlineData("open007", true, false)]
    [InlineData("s3_4_1v03", false, true)]
    [InlineData("s3_4_1v03", false, false)]
    [InlineData("s3_4_1v03", true, true)]
    [InlineData("s3_4_1v03", true, false)]
    public void FrozenOpenContent(string schemaName, bool data, bool valid)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "StrictSuffix");
        var schema = File.ReadAllText(Path.Combine(path, schemaName + ".xsd"));
        var instanceName = schemaName == "open011" ? "open010" : schemaName;
        var mixed = schemaName == "open013";
        var interleave = schemaName == "open007";
        var namedInterleave = schemaName == "s3_4_1v03";
        var suffix = namedInterleave ? ".xml" : valid || mixed ? ".v1.xml" : ".n1.xml";
        var xml = File.ReadAllText(Path.Combine(path, instanceName + suffix));
        if (namedInterleave && !valid) xml = xml.Replace("<p>", "<p>text", StringComparison.Ordinal);
        if (mixed && !valid) xml = xml.Replace("http://open.com/", "urn:outside", StringComparison.Ordinal);
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var expected = valid ? "Valid" : "Invalid";
        if (data)
        {
            var compiled = NativeSchemaNodeDataSession.Create(schema, options);
            Assert.Equal("Valid", compiled.Outcome.ToString());
            using var session = Assert.IsType<NativeSchemaNodeDataSession>(compiled.Value);
            var result = session.Assess(xml, context);
            Assert.Equal(expected, result.Outcome.ToString());
            using var document = result.Value;
            if (valid && namedInterleave)
            {
                Assert.Equal("1", Assert.Single(document!.ReadElementItems([0, 0])).StringValue);
                Assert.True(XNode.DeepEquals(XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root,
                    XDocument.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace).Root));
            }
            else if (valid && interleave)
            {
                Assert.Equal("", Assert.Single(document!.ReadElementItems([0])).StringValue);
                Assert.Equal("", Assert.Single(document.ReadElementItems([13])).StringValue);
                Assert.True(XNode.DeepEquals(XElement.Parse(xml, LoadOptions.PreserveWhitespace),
                    XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && mixed)
            {
                var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
                Assert.Equal(original.Value, Assert.Single(document!.ReadElementItems([])).StringValue);
                Assert.True(XNode.DeepEquals(original, XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && schemaName != "open012")
            {
                Assert.Equal("1", Assert.Single(document!.ReadElementItems([0])).StringValue);
                Assert.Equal("1", Assert.Single(document.ReadElementItems([1])).StringValue);
            }
            else if (valid) Assert.NotNull(document);
            else Assert.Null(document);
        }
        else
        {
            var compiled = NativeSchemaSession.Create(schema, options);
            Assert.Equal("Valid", compiled.Outcome.ToString());
            using var session = Assert.IsType<NativeSchemaSession>(compiled.Value);
            var result = session.Assess(xml, context);
            Assert.Equal(expected, result.Outcome.ToString());
            using var document = result.Value;
            if (valid && namedInterleave)
            {
                Assert.Equal("1", Assert.Single(document!.ReadScalarItems(0)).StringValue);
                Assert.True(XNode.DeepEquals(XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root,
                    XDocument.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace).Root));
            }
            else if (valid && interleave)
            {
                Assert.Equal(14, document!.ScalarCount);
                Assert.True(XNode.DeepEquals(XElement.Parse(xml, LoadOptions.PreserveWhitespace),
                    XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && mixed)
            {
                var original = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
                Assert.Equal(original.Value, Assert.Single(document!.ReadRootItems()).StringValue);
                Assert.True(XNode.DeepEquals(original, XElement.Parse(document.ExportXml(), LoadOptions.PreserveWhitespace)));
            }
            else if (valid && schemaName != "open012")
            {
                Assert.Equal("1", Assert.Single(document!.ReadScalarItems(0)).StringValue);
                Assert.Equal("1", Assert.Single(document.ReadScalarItems(1)).StringValue);
            }
            else if (valid) Assert.NotNull(document);
            else Assert.Null(document);
        }
    }

    private static string Text(NativeScalarValue v)=>v.Kind switch{NativeScalarKind.Duration or NativeScalarKind.YearMonthDuration or NativeScalarKind.DayTimeDuration=>v.DurationMonths.ToString(CultureInfo.InvariantCulture)+":"+v.DurationSeconds.ToInvariantString(1024),NativeScalarKind.Float=>FloatingText(v.FloatValue),NativeScalarKind.Double=>FloatingText(v.DoubleValue),NativeScalarKind.Integer=>v.IntegerValue.ToString(CultureInfo.InvariantCulture),NativeScalarKind.Decimal=>v.DecimalValue.ToInvariantString(1024),NativeScalarKind.Boolean=>v.BooleanValue?"true":"false",NativeScalarKind.GYear or NativeScalarKind.GYearMonth or NativeScalarKind.GMonth or NativeScalarKind.GMonthDay or NativeScalarKind.GDay=>v.GregorianValue,NativeScalarKind.Date=>DateText(v),NativeScalarKind.DateTime or NativeScalarKind.Time or NativeScalarKind.DateTimeStamp=>v.CalendarValue.ToInvariantString(1024),NativeScalarKind.AnyUri=>v.UriValue,NativeScalarKind.QName=>"{"+v.QNameValue.NamespaceUri+"}"+v.QNameValue.LocalName,NativeScalarKind.HexBinary or NativeScalarKind.Base64Binary=>Convert.ToHexString(v.BinaryValue.AsSpan()),_=>v.StringValue};
    private static string FloatingText(double number)=>double.IsNaN(number)?"NaN":double.IsPositiveInfinity(number)?"INF":double.IsNegativeInfinity(number)?"-INF":number==0?(BitConverter.DoubleToInt64Bits(number)<0?"-0":"0"):number.ToString("R",CultureInfo.InvariantCulture);
    private static string FloatingText(float number)=>float.IsNaN(number)?"NaN":float.IsPositiveInfinity(number)?"INF":float.IsNegativeInfinity(number)?"-INF":number==0?(BitConverter.SingleToInt32Bits(number)<0?"-0":"0"):number.ToString("R",CultureInfo.InvariantCulture);
    private static string DateText(NativeScalarValue v){var d=v.DateValue;var z=d.TimezoneOffsetMinutes;return d.Year.ToString("D4",CultureInfo.InvariantCulture)+"-"+d.Month.ToString("D2",CultureInfo.InvariantCulture)+"-"+d.Day.ToString("D2",CultureInfo.InvariantCulture)+(z is null?"":z==0?"Z":(z<0?"-":"+")+(Math.Abs(z.Value)/60).ToString("D2",CultureInfo.InvariantCulture)+":"+(Math.Abs(z.Value)%60).ToString("D2",CultureInfo.InvariantCulture));}
    private static void Check(ImmutableArray<NativeScalarValue> values,JsonElement read){var expected=read.GetProperty("expected").EnumerateArray().Select(v=>v.GetString()).ToArray();Assert.Equal(expected.Length,values.Length);if(expected.Length==0)return;Assert.All(values,v=>Assert.Equal(read.GetProperty("kind").GetString(),v.Kind.ToString()));Assert.Equal(expected,values.Select(Text));}
    /// <summary>Complete bounded assessment precedes original reads and export.</summary>
    /// <param name="id">Stable contract.</param><param name="json">Original payload.</param><param name="data">Facade selector.</param>
    [Theory][MemberData(nameof(Cases))]public void Contract(string id,string json,bool data)
    {
        using var p=JsonDocument.Parse(json);var r=p.RootElement;var schema=r.GetProperty("schema").GetString()!;var xml=r.GetProperty("instance").GetString()!;var compile=r.GetProperty("compile").GetString();var outcome=r.GetProperty("outcome").GetString();var options=new NativeSchemaSessionOptions(r.TryGetProperty("digits",out var digits)?digits.GetInt32():256,r.TryGetProperty("scale",out var scale)?scale.GetInt32():256,r.GetProperty("maxString").GetInt32(),65536,2,256,16,256,1024);var context=new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch,0);string exported;
        if(data){var c=NativeSchemaNodeDataSession.Create(schema,options);Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;foreach(var expected in r.GetProperty("nilStates").EnumerateArray())Assert.Equal(expected.GetProperty("nilled").GetBoolean(),d.IsNilled(expected.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray()));foreach(var read in r.GetProperty("reads").EnumerateArray()){var path=read.GetProperty("path").EnumerateArray().Select(v=>v.GetInt32()).ToImmutableArray();Check(read.GetProperty("target").GetString()=="attribute"?d.ReadAttributeItems(path,read.GetProperty("namespace").GetString()!,read.GetProperty("name").GetString()!):d.ReadElementItems(path),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        else{var c=NativeSchemaSession.Create(schema,options);Assert.True(c.Outcome.ToString()==compile,id+":compile:"+c.Outcome);if(compile!="Valid"){Assert.Null(c.Value);return;}using var s=c.Value!;var a=s.Assess(xml,context);Assert.True(a.Outcome.ToString()==outcome,id+":assess:"+a.Outcome);if(outcome!="Valid"){Assert.Null(a.Value);return;}using var d=a.Value!;Assert.Equal(r.GetProperty("rootNilled").GetBoolean(),d.IsRootNilled);Assert.Equal(r.GetProperty("rootScalar").GetBoolean(),d.HasRootScalar);if(r.TryGetProperty("attributeCount",out var count))Assert.Equal(count.GetInt32(),d.AttributeCount+d.DescendantAttributeCount);foreach(var read in r.GetProperty("reads").EnumerateArray()){if(read.TryGetProperty("nodeDataOnly",out var only)&&only.GetBoolean())continue;var root=read.GetProperty("path").GetArrayLength()==0;var index=read.GetProperty("index").GetInt32();Check(read.GetProperty("target").GetString()=="attribute"?(root?d.ReadAttributeItems(index):d.ReadDescendantAttributeItems(index)):(root?d.ReadRootItems():d.ReadScalarItems(index)),read);}exported=d.ExportXml();d.Dispose();Assert.Throws<ObjectDisposedException>(()=>d.ExportXml());}
        Assert.True(XNode.DeepEquals(XElement.Parse(xml,LoadOptions.PreserveWhitespace),XElement.Parse(exported,LoadOptions.PreserveWhitespace)),id+":XML");
    }
}
