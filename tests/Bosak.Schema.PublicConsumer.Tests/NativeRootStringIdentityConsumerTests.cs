// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 09 December 2026
// PURPOSE              : Verify bounded root identity constraints through both native catalog facades.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 09-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.2   | 09-12-2026     | Cover forward keyrefs, two-field tuples and nested occurrence limits.                      |
//                      | Charles Korthout | 0.3   | 09-12-2026     | Cover scalar self-key, direct and descendant references and shared limits.               |
//                      | Charles Korthout | 0.4   | 09-12-2026     | Cover local key and unique fields over repeated string owners.                            |
//                      | Charles Korthout | 0.5   | 09-12-2026     | Cover repeated standalone string self-keys and value equality.                           |
//                      | Charles Korthout | 0.6   | 09-12-2026     | Verify typed self-unique equality and nested anyType boundaries.                         |
//                      | Charles Korthout | 0.7   | 09-12-2026     | Verify local attribute keys on repeated nillable empty owners.                            |
//                      | Charles Korthout | 0.8   | 09-12-2026     | Cover qualified named-table uniqueness through both compilation routes.                   |
//                      | Charles Korthout | 0.9   | 09-12-2026     | Cover standalone local table tuple uniqueness and shared capacity.                        |
//                      | Charles Korthout | 0.10  | 09-12-2026     | Cover empty foreign selection and enforce the table content limits.                       |
//                      | Charles Korthout | 0.11  | 09-12-2026     | Cover schema-default integer key binding and optional manager rows.                       |
//                      | Charles Korthout | 0.12  | 09-12-2026     | Cover repeated scalar choice union keys and typed document order.                         |
//                      | Charles Korthout | 0.13  | 09-12-2026     | Cover integer simple-content uniqueness and original field readback.                      |
//                      | Charles Korthout | 0.14  | 18-12-2026     | Check wildcard key binding, single row cardinality and string equality.                  |
//                      | Charles Korthout | 0.15  | 19-12-2026     | Check namespaced wildcard, child and descendant fields on closed qualified tables.       |
//                      | Charles Korthout | 0.16  | 19-12-2026     | Check unprefixed selection, namespace controls and validation of unselected rows.        |
//                      | Charles Korthout | 0.17  | 19-12-2026     | Check empty selections on qualified anonymous owners with foreign fields.                |
//                      | Charles Korthout | 0.18  | 19-12-2026     | Check optional attributes, fixed reference lookup and owner readback.                    |
//                      | Charles Korthout | 0.19  | 19-12-2026     | Exercise scalar references in decimal choices and ordered string sequences.             |
// ===========================================================================================================================================================
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Exercises the bounded key, unique and keyref pair in a repeated root sequence.</summary>
public sealed class NativeRootStringIdentityConsumerTests
{
    /// <summary>Validates populated and empty selector sets, key semantics, and resource boundaries.</summary>
    /// <param name="category">Key or unique constraint.</param>
    /// <param name="field">Attribute or element XPath field.</param>
    /// <param name="prefixSelectors">Whether selectors explicitly use the target namespace.</param>
    /// <param name="children">Instance children under the assessed root.</param>
    /// <param name="expected">Expected assessment outcome.</param>
    /// <param name="noNamespace">Whether the unprefixed control uses a no-namespace schema.</param>
    [Theory]
    [InlineData("key", "@val", false, "<uid val='x'/><kid val='x'/>", NativeSchemaOutcome.Valid)]
    [InlineData("key", "@val", false, "<uid val='missing'/><kid val='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("key", "@val", false, "<uid val='x'/><kid val='x'/><kid val='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("key", "@val", false, "<uid/><kid/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unique", "@val", false, "<uid/><kid/>", NativeSchemaOutcome.Valid)]
    [InlineData("unique", "elem", false, "<uid><elem>1.0</elem></uid><kid><elem>1</elem></kid>", NativeSchemaOutcome.Invalid)]
    [InlineData("unique", "elem", false, "<uid><elem>1.0</elem></uid><kid><elem>1.0</elem></kid>", NativeSchemaOutcome.Valid)]
    [InlineData("key", "@val", false, "<uid val='missing'/><kid val='x'/>", NativeSchemaOutcome.Valid, false)]
    [InlineData("key", "@val", true, "<uid val='missing'/><kid val='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("key", "@val", false, "<uid/><kid val='1'/><kid val='2'/><kid val='3'/><kid val='4'/><kid val='5'/><kid val='6'/><kid val='7'/><kid val='8'/>", NativeSchemaOutcome.Valid)]
    [InlineData("key", "@val", false, "<uid/><kid val='1'/><kid val='2'/><kid val='3'/><kid val='4'/><kid val='5'/><kid val='6'/><kid val='7'/><kid val='8'/><kid val='9'/>", NativeSchemaOutcome.Unsupported)]
    public void AssessesPair(string category, string field, bool prefixSelectors, string children,
        NativeSchemaOutcome expected, bool noNamespace = true)
    {
        const string uri = "https://example.test/constraints.xsd";
        var schemaNamespace = noNamespace && !prefixSelectors
            ? "" : """xmlns="urn:identity" xmlns:p="urn:identity" targetNamespace="urn:identity" """;
        var prefix = prefixSelectors ? "p:" : "";
        var elementField = field == "elem" ? """<xs:sequence><xs:element name="elem" type="xs:string"/></xs:sequence>""" : "";
        var schema = $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" {{schemaNamespace}}>
              <xs:element name="root">
                <xs:complexType><xs:sequence>
                  <xs:element ref="uid" maxOccurs="unbounded"/>
                  <xs:element ref="kid" maxOccurs="unbounded"/>
                </xs:sequence></xs:complexType>
                <xs:{{category}} name="values"><xs:selector xpath=".//{{prefix}}kid"/><xs:field xpath="{{field}}"/></xs:{{category}}>
                <xs:keyref name="references" refer="values"><xs:selector xpath=".//{{prefix}}uid"/><xs:field xpath="{{field}}"/></xs:keyref>
              </xs:element>
              <xs:element name="uid"><xs:complexType>{{elementField}}<xs:attribute name="val" type="xs:string"/></xs:complexType></xs:element>
              <xs:element name="kid"><xs:complexType>{{elementField}}<xs:attribute name="val" type="xs:string"/></xs:complexType></xs:element>
            </xs:schema>
            """;
        var xml = schemaNamespace.Length == 0 ? $"<root>{children}</root>" : $"<root xmlns='urn:identity'>{children}</root>";
        AssessCatalog(uri, schema, xml, NativeSchemaOutcome.Valid, expected);
    }

    /// <summary>Checks forward binding, tuple equality, field cardinality and shared assessment capacity.</summary>
    /// <param name="children">Owner and string field nodes within the original root shape.</param>
    /// <param name="expected">Expected assessment result.</param>
    /// <param name="refer">Key name used by the forward reference.</param>
    /// <param name="expectedCompile">Expected catalog compile result.</param>
    [Theory]
    [InlineData("<t col='1'><row>A</row></t><t col='2'><row>A</row></t>", NativeSchemaOutcome.Valid)]
    [InlineData("<t col='1'><row>A</row></t><t col='1'><row> A </row></t>", NativeSchemaOutcome.Valid)]
    [InlineData("<t col='1'><row>A</row></t><t col='1'><row>A</row></t>", NativeSchemaOutcome.Invalid)]
    [InlineData("<t><row>A</row></t>", NativeSchemaOutcome.Invalid)]
    [InlineData("<t col='1'><row>A</row><row>B</row></t>", NativeSchemaOutcome.Invalid)]
    [InlineData("<t col='1'><row>A</row></t>", NativeSchemaOutcome.Invalid, "missing", NativeSchemaOutcome.Invalid)]
    public void AssessesForwardTuple(string children, NativeSchemaOutcome expected, string refer = "tuples",
        NativeSchemaOutcome expectedCompile = NativeSchemaOutcome.Valid)
    {
        AssessCatalog("https://example.test/tuples.xsd", TupleSchema(refer), $"<root>{children}</root>",
            expectedCompile, expected);
    }

    /// <summary>Applies the shared budget at sixteen and seventeen selected owners.</summary>
    /// <param name="count">Number of owner elements and string values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void BoundsTupleSequence(int count, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, count).Select(i => $"<t col='1'><row>{i}</row></t>"));
        AssessCatalog("https://example.test/tuples.xsd", TupleSchema("tuples"), $"<root>{children}</root>",
            NativeSchemaOutcome.Valid, expected);
    }

    private static string AttributeSchema(bool paired, bool fixedSource = false, string field = "val2")
    {
        var category = paired && !fixedSource ? "unique" : "key";
        var particle = paired ? """<xs:element ref="uid" maxOccurs="unbounded"/>""" : "";
        var reference = paired ? """
            <xs:keyref name="refs" refer="values"><xs:selector xpath=".//uid"/><xs:field xpath="@val"/></xs:keyref>
            """ : "";
        var constraint = fixedSource ? """fixed="test" """ : "";
        var source = paired ? $$"""
            <xs:element name="uid"><xs:complexType><xs:attribute name="val" type="xs:string" {{constraint}}/></xs:complexType></xs:element>
            """ : "";
        var extra = fixedSource ? "" : """<xs:attribute name="val" type="xs:string"/>""";
        return $$"""
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root"><xs:complexType><xs:sequence>
                {{particle}}<xs:element ref="kid" maxOccurs="unbounded"/>
              </xs:sequence></xs:complexType>
                {{reference}}
                <xs:{{category}} name="values"><xs:selector xpath=".//kid"/><xs:field xpath="@{{field}}"/></xs:{{category}}>
              </xs:element>
              {{source}}
              <xs:element name="kid"><xs:complexType>{{extra}}<xs:attribute name="val2" type="xs:string"/></xs:complexType></xs:element>
            </xs:schema>
            """;
    }

    /// <summary>Checks key presence, uniqueness and reference lookup by attribute name.</summary>
    /// <param name="paired">Include a reference owner.</param>
    /// <param name="fixedSource">Supply a fixed reference value.</param>
    /// <param name="children">Instance children.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(false, false, "<kid val='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(false, false, "<kid val='x' val2='a'/><kid val='x' val2='b'/>", NativeSchemaOutcome.Valid)]
    [InlineData(false, false, "<kid val2='a'/><kid val2='a'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, false, "<uid val='x'/><kid val='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, false, "<uid val='x'/><kid/><kid val2='x'/>", NativeSchemaOutcome.Valid)]
    [InlineData(true, false, "<uid/><kid/><kid/>", NativeSchemaOutcome.Valid)]
    [InlineData(true, false, "<uid/><kid val2='x'/><kid val2='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, true, "<uid val='test'/><uid/><kid val2='test'/>", NativeSchemaOutcome.Valid)]
    [InlineData(true, true, "<uid/><kid val2='other'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, true, "<uid val='other'/><kid val2='other'/>", NativeSchemaOutcome.Invalid)]
    [InlineData(true, true, "<uid/><kid/>", NativeSchemaOutcome.Invalid)]
    public void AssessesOptionalStringKeys(bool paired, bool fixedSource, string children, NativeSchemaOutcome expected) =>
        AssessCatalog("https://example.test/keys.xsd", AttributeSchema(paired, fixedSource), $"<root>{children}</root>",
            NativeSchemaOutcome.Valid, expected);

    /// <summary>Rejects a field outside the declared optional string attributes.</summary>
    [Fact]
    public void RejectsUnknownStringKeyField() =>
        AssessCatalog("https://example.test/keys.xsd", AttributeSchema(false, field: "unknown"), "<root><kid/></root>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);

    /// <summary>Reads the supplied fixed attribute on its original reference owner.</summary>
    [Fact]
    public void ReadsFixedReferenceAttribute()
    {
        const string xml = "<root><uid/><kid val2='test'/></root>";
        var schema = AttributeSchema(true, true);
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var scalar = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(schema, options).Value);
        using var nodes = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(schema, options).Value);
        using var document = scalar.Assess(xml, context).Value!;
        using var tree = nodes.Assess(xml, context).Value!;
        Assert.Equal("test", document.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("test", tree.ReadAttribute([0], "", "val").StringValue);
    }

    private static string TupleSchema(string refer) => $$"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root">
            <xs:complexType><xs:sequence><xs:element ref="t" maxOccurs="unbounded"/></xs:sequence></xs:complexType>
            <xs:keyref name="references" refer="{{refer}}">
              <xs:selector xpath=".//t"/><xs:field xpath="row"/><xs:field xpath="@col"/>
            </xs:keyref>
            <xs:key name="tuples"><xs:selector xpath=".//t"/><xs:field xpath="row"/><xs:field xpath="@col"/></xs:key>
          </xs:element>
          <xs:element name="t"><xs:complexType>
            <xs:sequence><xs:element name="row" type="xs:string" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="col" type="xs:string"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks scalar self-keys and both supported paths to a string table row.</summary>
    /// <param name="field">Direct or descendant field expression.</param>
    /// <param name="children">Instance children within the qualified root.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("p:row", "<t><row> a </row></t><kid> a </kid>", NativeSchemaOutcome.Valid)]
    [InlineData(".//p:row", "<t><row>a</row></t><kid>a</kid>", NativeSchemaOutcome.Valid)]
    [InlineData("p:row", "<t><row> a </row></t><kid>a</kid>", NativeSchemaOutcome.Invalid)]
    [InlineData(".//p:row", "<t><row>b</row></t><kid>a</kid>", NativeSchemaOutcome.Invalid)]
    [InlineData("p:row", "<t><row>a</row></t><kid>a</kid><kid>a</kid>", NativeSchemaOutcome.Invalid)]
    [InlineData(".//p:row", "<t><row>a</row><row>b</row></t><kid>a</kid><kid>b</kid>", NativeSchemaOutcome.Invalid)]
    public void AssessesScalarSelfKey(string field, string children, NativeSchemaOutcome expected) =>
        AssessCatalog("https://example.test/self-key.xsd", ScalarKeySchema(field), $"<root xmlns='urn:key'>{children}</root>",
            NativeSchemaOutcome.Valid, expected);

    /// <summary>Measures the shared capacity across string table rows and scalar keys.</summary>
    /// <param name="keyCount">Number of scalar keys added alongside one table row.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(15, NativeSchemaOutcome.Valid)]
    [InlineData(16, NativeSchemaOutcome.Unsupported)]
    public void BoundsTableRowsAndScalarKeys(int keyCount, NativeSchemaOutcome expected)
    {
        var keys = string.Concat(Enumerable.Range(0, keyCount).Select(i => $"<kid>{i}</kid>"));
        AssessesScalarSelfKey("p:row", $"<t><row>0</row></t>{keys}", expected);
    }

    private static string ScalarKeySchema(string field) => $$"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:key"
                   xmlns:p="urn:key" elementFormDefault="qualified">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element ref="p:t" maxOccurs="unbounded"/>
              <xs:element name="kid" type="xs:string" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            <xs:key name="keys"><xs:selector xpath=".//p:kid"/><xs:field xpath="."/></xs:key>
            <xs:keyref name="refs" refer="p:keys"><xs:selector xpath=".//p:t"/><xs:field xpath="{{field}}"/></xs:keyref>
          </xs:element>
          <xs:element name="t" type="p:Table"/>
          <xs:complexType name="Table">
            <xs:sequence><xs:element name="row" type="xs:string" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="col" type="xs:string"/>
          </xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks absent, singleton, repeated and duplicate local string fields.</summary>
    /// <param name="category">Key or unique constraint.</param>
    /// <param name="children">Owner elements and field values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("key", "<owner><value>a</value></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("key", "<owner/>", NativeSchemaOutcome.Invalid)]
    [InlineData("unique", "<owner/>", NativeSchemaOutcome.Valid)]
    [InlineData("key", "<owner><value>a</value><value>b</value></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("unique", "<owner><value>a</value><value>b</value></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("unique", "<owner><value>a</value></owner><owner><value>a</value></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("key", "<owner><value>a</value></owner><owner><value>a</value></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("unique", "<owner><value>a</value></owner><owner><value> a </value></owner>", NativeSchemaOutcome.Valid)]
    public void AssessesLocalStringField(string category, string children, NativeSchemaOutcome expected) =>
        AssessCatalog("https://example.test/local-field.xsd", LocalFieldSchema(category), $"<root>{children}</root>",
            NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks the assessment boundary for repeated owners and field nodes.</summary>
    /// <param name="count">Number of owner elements and string values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void BoundsLocalStringField(int count, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, count).Select(i => $"<owner><value>{i}</value></owner>"));
        AssessesLocalStringField("unique", children, expected);
    }

    private static string LocalFieldSchema(string category) => $$"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root">
            <xs:complexType><xs:sequence><xs:element ref="owner" maxOccurs="unbounded"/></xs:sequence></xs:complexType>
            <xs:{{category}} name="values" id="constraint">
              <xs:selector xpath=".//owner"/><xs:field xpath="value"/>
            </xs:{{category}}>
          </xs:element>
          <xs:element name="owner"><xs:complexType>
            <xs:sequence><xs:element name="value" type="xs:string" minOccurs="0" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="first" type="xs:string"/>
            <xs:attribute name="second" type="xs:string"/>
          </xs:complexType></xs:element>
        </xs:schema>
        """;

    /// <summary>Checks original string values and duplicate detection for a local self-key.</summary>
    /// <param name="children">Selected string elements within the root.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<uid>1</uid><uid>11</uid><uid>111</uid><uid>a</uid>", NativeSchemaOutcome.Valid)]
    [InlineData("<uid>1</uid><uid>1</uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid>1</uid><uid> 1 </uid>", NativeSchemaOutcome.Valid)]
    [InlineData("<uid/><uid></uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid>1</uid><uid>1.0</uid>", NativeSchemaOutcome.Valid)]
    public void AssessesLocalStringSelfKey(string children, NativeSchemaOutcome expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root">
                <xs:complexType><xs:sequence>
                  <xs:element ref="uid" maxOccurs="unbounded"/>
                </xs:sequence></xs:complexType>
                <xs:key name="values" id="constraint">
                  <xs:selector xpath=".//uid"/><xs:field xpath="."/>
                </xs:key>
              </xs:element>
              <xs:element name="uid" type="xs:string"/>
            </xs:schema>
            """;
        AssessCatalog("https://example.test/local-self-key.xsd", schema, $"<root>{children}</root>",
            NativeSchemaOutcome.Valid, expected);
    }

    /// <summary>Checks nested instance type selection and typed equality through a local self field.</summary>
    /// <param name="children">Selected anyType children and explicit type requests.</param>
    /// <param name="expected">Expected assessment result.</param>
    /// <param name="readValues">Whether to verify both original atomic kinds.</param>
    [Theory]
    [InlineData("<uid xsi:type='xs:boolean'>1</uid><uid xsi:type='xs:decimal'>1</uid>", NativeSchemaOutcome.Valid, true)]
    [InlineData("<uid xsi:type='xs:decimal'>1</uid><uid xsi:type='xs:decimal'>1.00</uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid xsi:type='xs:decimal'>-0.00</uid><uid xsi:type='xs:decimal'>0</uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid xsi:type='xs:boolean'>1</uid><uid xsi:type='xs:boolean'>true</uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid xsi:type='xs:boolean'>0</uid><uid xsi:type='xs:boolean'>true</uid>", NativeSchemaOutcome.Valid)]
    [InlineData("<uid xsi:type='xs:boolean'>2</uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid xsi:type='xs:decimal'><nested/></uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid xsi:type='xs:decimal' application='x'>1</uid>", NativeSchemaOutcome.Invalid)]
    [InlineData("<uid xsi:type='xs:string'>1</uid>", NativeSchemaOutcome.Unsupported)]
    [InlineData("<uid>1</uid>", NativeSchemaOutcome.Unsupported)]
    public void AssessesTypedSelfUnique(string children, NativeSchemaOutcome expected, bool readValues = false)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root">
                <xs:complexType><xs:sequence>
                  <xs:element ref="uid" maxOccurs="unbounded"/>
                </xs:sequence></xs:complexType>
                <xs:unique name="values" id="constraint">
                  <xs:selector xpath=".//uid"/><xs:field xpath="."/>
                </xs:unique>
              </xs:element>
              <xs:element name="uid" type="xs:anyType"/>
            </xs:schema>
            """;
        const string start = "<root xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'>";
        AssessCatalog("https://example.test/typed-unique.xsd", schema, $"{start}{children}</root>",
            NativeSchemaOutcome.Valid, expected,
            readValues ? [NativeScalarKind.Boolean, NativeScalarKind.Decimal] : null);
    }

    /// <summary>Checks the maximum admitted number of selected atomic leaves.</summary>
    /// <param name="count">Number of selected decimal values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void BoundsTypedSelfUnique(int count, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, count).Select(i => $"<uid xsi:type='xs:decimal'>{i}</uid>"));
        AssessesTypedSelfUnique(children, expected);
    }

    /// <summary>Checks attribute-key membership and validation on nilled and non-nilled owners.</summary>
    /// <param name="children">Instance owners and their optional key attributes.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<owner val='1'/><owner val='11'/>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner val='1'/><owner/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner val='1'/><owner val='1'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner val='1'/><owner val=' 1 '/>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner xsi:nil='true' val='1'/>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner xsi:nil='true'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner xsi:nil='true' val='1'/><owner val='1'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner xsi:nil='true' val='1' extra='x'/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner xsi:nil='true' val='1'>x</owner>", NativeSchemaOutcome.Invalid)]
    public void AssessesNillableAttributeKey(string children, NativeSchemaOutcome expected)
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root">
                <xs:complexType><xs:sequence>
                  <xs:element ref="owner" maxOccurs="unbounded"/>
                </xs:sequence></xs:complexType>
                <xs:key name="values" id="constraint">
                  <xs:selector xpath=".//owner"/><xs:field xpath="@val"/>
                </xs:key>
              </xs:element>
              <xs:element name="owner" nillable="true">
                <xs:complexType><xs:attribute name="val" type="xs:string"/></xs:complexType>
              </xs:element>
            </xs:schema>
            """;
        const string start = "<root xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'>";
        AssessCatalog("https://example.test/attribute-key.xsd", schema, $"{start}{children}</root>",
            NativeSchemaOutcome.Valid, expected);
    }

    /// <summary>Checks the maximum admitted number of empty complex owners.</summary>
    /// <param name="count">Number of owner elements with distinct values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void BoundsNillableAttributeKey(int count, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, count).Select(i => $"<owner val='{i}'/>"));
        AssessesNillableAttributeKey(children, expected);
    }

    private const string QualifiedTableUniqueSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:table"
                   targetNamespace="urn:table" elementFormDefault="qualified">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element ref="t:owner" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            <xs:unique name="values" id="constraint">
              <xs:selector xpath=".//t:owner"/>
              <xs:field xpath="child::t:row"/>
            </xs:unique>
          </xs:element>
          <xs:element name="owner" type="t:table"/>
          <xs:complexType name="table">
            <xs:sequence><xs:element name="row" type="xs:string" maxOccurs="unbounded"/></xs:sequence>
            <xs:attribute name="column" type="xs:string"/>
          </xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks qualified string uniqueness through both native facades and compilation entry points.</summary>
    /// <param name="children">Table owners and rows in the instance.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<owner><row>1</row></owner><owner column='a'><row> 1 </row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><row>1</row></owner><owner><row>1</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><row>1</row><row>2</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner/>", NativeSchemaOutcome.Invalid)]
    public void AssessesQualifiedTableUnique(string children, NativeSchemaOutcome expected) =>
        AssessQualifiedTableUnique(QualifiedTableUniqueSchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks equivalent name steps and rejects paths outside the qualified table profile.</summary>
    /// <param name="selector">Owner selector expression.</param>
    /// <param name="field">Row field expression.</param>
    /// <param name="expectedCompile">Expected compilation result.</param>
    [Theory]
    [InlineData(".//t:owner", "t:row", NativeSchemaOutcome.Valid)]
    [InlineData("t:owner", "child::t:row", NativeSchemaOutcome.Valid)]
    [InlineData(".//xs:owner", "child::t:row", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//t:owner", "child::xs:row", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//t:owner", "descendant::t:row", NativeSchemaOutcome.Unsupported)]
    public void BindsQualifiedTableUniquePaths(string selector, string field, NativeSchemaOutcome expectedCompile)
    {
        var schema = QualifiedTableUniqueSchema.Replace(".//t:owner", selector, StringComparison.Ordinal)
            .Replace("child::t:row", field, StringComparison.Ordinal);
        AssessQualifiedTableUnique(schema, "<owner><row>1</row></owner>", expectedCompile, NativeSchemaOutcome.Valid);
    }

    /// <summary>Checks the shared owner and row ceilings before uniqueness comparison.</summary>
    /// <param name="owners">Number of table owners.</param>
    /// <param name="rowsPerOwner">Number of rows in each owner.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, 1, NativeSchemaOutcome.Valid)]
    [InlineData(17, 1, NativeSchemaOutcome.Unsupported)]
    [InlineData(1, 17, NativeSchemaOutcome.Unsupported)]
    public void BoundsQualifiedTableUnique(int owners, int rowsPerOwner, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, owners).Select(owner =>
            "<owner>" + string.Concat(Enumerable.Range(0, rowsPerOwner).Select(row =>
                $"<row>{owner}-{row}</row>")) + "</owner>"));
        AssessesQualifiedTableUnique(children, expected);
    }

    /// <summary>Checks that both compilation entry points refuse schema-level XPath defaults for the table.</summary>
    [Fact]
    public void RefusesQualifiedTableUniqueWithXPathDefaults()
    {
        var schema = QualifiedTableUniqueSchema.Replace(" targetNamespace=",
            " xpathDefaultNamespace='##local' targetNamespace=", StringComparison.Ordinal);
        AssessQualifiedTableUnique(schema, "<owner><row>1</row></owner>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    private static void AssessQualifiedTableUnique(string schema, string children,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
    {
        const string uri = "https://example.test/qualified-table-unique.xsd";
        var xml = $"<root xmlns='urn:table'>{children}</root>";
        AssessCatalog(uri, schema, xml, expectedCompile, expected);
        AssessCatalog(uri, schema, xml, expectedCompile, expected, rootOnly: true);
    }

    private static readonly string LocalSelectorSchema = QualifiedTableUniqueSchema
        .Replace("<xs:schema ", "<xs:schema xmlns='urn:table' ", StringComparison.Ordinal)
        .Replace(".//t:owner", ".//owner", StringComparison.Ordinal)
        .Replace("child::t:row", "t:row", StringComparison.Ordinal);

    /// <summary>Checks that an empty selection still enforces the qualified content model.</summary>
    /// <param name="children">Owner and row instances.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<owner><row>1</row></owner><owner><row>2</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><row>x</row></owner><owner><row>x</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><row>x</row><row>x</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><row xmlns=''>x</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner xmlns=''><row>x</row></owner>", NativeSchemaOutcome.Invalid)]
    public void LocalSelectorContent(string children, NativeSchemaOutcome expected) =>
        AssessQualifiedTableUnique(LocalSelectorSchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks that only the qualified selector detects duplicates on qualified owners.</summary>
    [Fact]
    public void LocalSelectorNamespace()
    {
        const string duplicate = "<owner><row>x</row></owner><owner><row>x</row></owner>";
        foreach (var schema in new[] { LocalSelectorSchema, LocalSelectorSchema.Replace(" xmlns='urn:table'", "", StringComparison.Ordinal) })
        {
            AssessQualifiedTableUnique(schema, duplicate, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Valid);
            AssessQualifiedTableUnique(schema.Replace(".//owner", ".//t:owner", StringComparison.Ordinal),
                duplicate, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Invalid);
        }
    }

    /// <summary>Checks owner and row ceilings with an empty selection.</summary>
    [Fact]
    public void LocalSelectorCapacity()
    {
        var owners = string.Concat(Enumerable.Repeat("<owner><row>x</row></owner>", 16));
        AssessQualifiedTableUnique(LocalSelectorSchema, owners, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Valid);
        AssessQualifiedTableUnique(LocalSelectorSchema, owners + "<owner><row>x</row></owner>",
            NativeSchemaOutcome.Valid, NativeSchemaOutcome.Unsupported);
        AssessQualifiedTableUnique(LocalSelectorSchema, "<owner>" + string.Concat(Enumerable.Repeat("<row>x</row>", 17)) + "</owner>",
            NativeSchemaOutcome.Valid, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks selectors and fields outside the named table profile.</summary>
    /// <param name="source">Original schema fragment.</param>
    /// <param name="replacement">Excluded variation.</param>
    [Theory]
    [InlineData(".//owner", ".//other")]
    [InlineData(".//owner", "./owner")]
    [InlineData("t:row", "xs:row")]
    [InlineData("t:row", "t:other")]
    [InlineData("t:row", "*")]
    [InlineData("xs:unique", "xs:key")]
    [InlineData(" targetNamespace=", " xpathDefaultNamespace='##targetNamespace' targetNamespace=")]
    [InlineData("<xs:selector ", "<xs:selector xpathDefaultNamespace='##defaultNamespace' ")]
    public void LocalSelectorExclusions(string source, string replacement)
    {
        var schema = LocalSelectorSchema.Replace(source, replacement, StringComparison.Ordinal);
        Assert.NotEqual(LocalSelectorSchema, schema);
        AssessQualifiedTableUnique(schema, "<owner><row>x</row></owner>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    private static readonly string WildcardKeySchema = QualifiedTableUniqueSchema
        .Replace("xs:unique", "xs:key", StringComparison.Ordinal)
        .Replace("child::t:row", "*", StringComparison.Ordinal);

    /// <summary>Checks wildcard key cardinality and string equality across owners.</summary>
    /// <param name="children">Original owner elements.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<owner><row> 1 </row></owner><owner><row> 2 </row></owner><owner><row> 11 </row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><row> 1 </row></owner><owner><row> 2 </row></owner><owner><row> 1 </row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner column='a'><row>x</row></owner><owner column='a'><row> x </row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><row/></owner><owner><row/></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><row>x</row><row>y</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><row xmlns='urn:other'>x</row></owner>", NativeSchemaOutcome.Invalid)]
    public void WildcardKeyValues(string children, NativeSchemaOutcome expected) =>
        AssessQualifiedTableUnique(WildcardKeySchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks that wildcard fields bind only to the closed qualified table.</summary>
    /// <param name="source">Original schema fragment.</param>
    /// <param name="replacement">Excluded variation.</param>
    [Theory]
    [InlineData(".//t:owner", ".//xs:owner")]
    [InlineData("xpath=\"*\"", "xpath=\"@*\"")]
    [InlineData("xpath=\"*\"", "xpath=\"xs:*\"")]
    [InlineData("xpath=\"*\"", "xpath=\"unknown:*\"")]
    [InlineData("name=\"row\"", "name=\"owner\"")]
    [InlineData("name=\"row\"", "name=\"row\" nillable=\"true\"")]
    [InlineData(" targetNamespace=", " xpathDefaultNamespace='##local' targetNamespace=")]
    public void WildcardKeyExclusions(string source, string replacement)
    {
        var schema = WildcardKeySchema.Replace(source, replacement, StringComparison.Ordinal);
        Assert.NotEqual(WildcardKeySchema, schema);
        AssessQualifiedTableUnique(schema, "<owner><row>x</row></owner>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks the admitted row paths against distinct, duplicate and multiple values.</summary>
    /// <param name="category">Identity constraint category.</param>
    /// <param name="path">Field path relative to the selected owner.</param>
    [Theory]
    [InlineData("unique", "*")]
    [InlineData("unique", "t:*")]
    [InlineData("key", "t:*")]
    [InlineData("key", "child::t:row")]
    [InlineData("key", ".//t:row")]
    public void QualifiedRowPaths(string category, string path)
    {
        var schema = QualifiedTableUniqueSchema.Replace("xs:unique", $"xs:{category}", StringComparison.Ordinal)
            .Replace("child::t:row", path, StringComparison.Ordinal);
        void Check(string xml, NativeSchemaOutcome outcome) =>
            AssessQualifiedTableUnique(schema, xml, NativeSchemaOutcome.Valid, outcome);

        Check("<owner><row> 1 </row></owner><owner><row> 2 </row></owner><owner><row> 11 </row></owner>", NativeSchemaOutcome.Valid);
        Check("<owner><row> 1 </row></owner><owner><row> 2 </row></owner><owner><row> 1 </row></owner>", NativeSchemaOutcome.Invalid);
        Check("<owner><row>x</row><row>y</row></owner>", NativeSchemaOutcome.Invalid);
        Check("<owner><row>x</row></owner><owner><row> x </row></owner>", NativeSchemaOutcome.Valid);
        Check("<owner/>", NativeSchemaOutcome.Invalid);
        Check(string.Concat(Enumerable.Range(1, 17).Select(i => $"<owner><row>{i}</row></owner>")), NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks namespace and path boundaries for qualified string row fields.</summary>
    /// <param name="category">Identity constraint category.</param>
    /// <param name="path">Excluded field path.</param>
    [Theory]
    [InlineData("unique", "xs:*")]
    [InlineData("unique", "unknown:*")]
    [InlineData("unique", "@*")]
    [InlineData("key", "child::t:other")]
    [InlineData("key", ".//xs:row")]
    [InlineData("key", ".//t:row/t:row")]
    [InlineData("key", "child::t:*")]
    [InlineData("key", ".//t:*")]
    public void QualifiedRowPathExclusions(string category, string path)
    {
        var schema = QualifiedTableUniqueSchema.Replace("xs:unique", $"xs:{category}", StringComparison.Ordinal)
            .Replace("child::t:row", path, StringComparison.Ordinal);
        AssessQualifiedTableUnique(schema, "<owner><row>x</row></owner>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks the owner and total row limits for wildcard keys.</summary>
    /// <param name="owners">Number of owners.</param>
    /// <param name="rows">Rows per owner.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, 1, NativeSchemaOutcome.Valid)]
    [InlineData(17, 1, NativeSchemaOutcome.Unsupported)]
    [InlineData(1, 17, NativeSchemaOutcome.Unsupported)]
    public void WildcardKeyCapacity(int owners, int rows, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, owners).Select(owner =>
            "<owner>" + string.Concat(Enumerable.Range(0, rows).Select(row =>
                $"<row>{owner}-{row}</row>")) + "</owner>"));
        AssessQualifiedTableUnique(WildcardKeySchema, children, NativeSchemaOutcome.Valid, expected);
    }

    private const string LocalTableTupleUniqueSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element ref="owner" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            <xs:unique name="rows" id="constraint">
              <xs:selector xpath=".//owner"/>
              <xs:field xpath="row"/><xs:field xpath="@column"/>
            </xs:unique>
          </xs:element>
          <xs:element name="owner">
            <xs:complexType>
              <xs:sequence><xs:element name="row" type="xs:string" maxOccurs="unbounded"/></xs:sequence>
              <xs:attribute name="column" type="xs:string"/>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks value equality and field completeness for a standalone table tuple unique.</summary>
    /// <param name="children">Table owners and rows in the instance.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<owner column='1'><row>x</row></owner><owner column='2'><row>x</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner column='1'><row>x</row></owner><owner column='1'><row>y</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner column='1'><row>x</row></owner><owner column='1'><row>x</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><row>x</row></owner><owner><row>x</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner column=''><row>x</row></owner><owner column=''><row>x</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner column='1'><row>x</row></owner><owner column='1'><row> x </row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner column='1'><row>x</row></owner><owner column=' 1 '><row>x</row></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><row>x</row><row>y</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner column='1'><row>x</row><row>y</row></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner column='1'/>", NativeSchemaOutcome.Invalid)]
    public void AssessesLocalTableTupleUnique(string children, NativeSchemaOutcome expected) =>
        AssessLocalTableTupleUnique(LocalTableTupleUniqueSchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks the owner and total row limits for incomplete tuples.</summary>
    /// <param name="owners">Number of table owners.</param>
    /// <param name="extraRows">Extra rows on the first owner.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, 0, NativeSchemaOutcome.Valid)]
    [InlineData(17, 0, NativeSchemaOutcome.Unsupported)]
    [InlineData(16, 1, NativeSchemaOutcome.Unsupported)]
    public void BoundsLocalTableTupleUnique(int owners, int extraRows, NativeSchemaOutcome expected)
    {
        const string row = "<row>x</row>";
        var children = "<owner>" + string.Concat(Enumerable.Repeat(row, 1 + extraRows)) + "</owner>" +
            string.Concat(Enumerable.Repeat("<owner>" + row + "</owner>", owners - 1));
        AssessesLocalTableTupleUnique(children, expected);
    }

    /// <summary>Checks table tuple selector and field binding.</summary>
    /// <param name="selector">Owner selector expression.</param>
    /// <param name="field">Row field expression.</param>
    /// <param name="expectedCompile">Expected compilation result.</param>
    [Theory]
    [InlineData("owner", "row", NativeSchemaOutcome.Valid)]
    [InlineData(".//row", "row", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//owner", "column", NativeSchemaOutcome.Unsupported)]
    public void BindsLocalTableTupleUniquePaths(string selector, string field, NativeSchemaOutcome expectedCompile)
    {
        var schema = LocalTableTupleUniqueSchema.Replace(".//owner", selector, StringComparison.Ordinal)
            .Replace("xpath=\"row\"", $"xpath=\"{field}\"", StringComparison.Ordinal);
        AssessLocalTableTupleUnique(schema, "<owner column='1'><row>x</row></owner>",
            expectedCompile, NativeSchemaOutcome.Valid);
    }

    private static void AssessLocalTableTupleUnique(string schema, string children,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
    {
        const string uri = "https://example.test/local-table-tuple-unique.xsd";
        var xml = $"<root>{children}</root>";
        AssessCatalog(uri, schema, xml, expectedCompile, expected);
        AssessCatalog(uri, schema, xml, expectedCompile, expected, rootOnly: true);
    }

    private const string ForeignTableUniqueSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:table"
                   xmlns:f="urn:foreign" targetNamespace="urn:table">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element ref="t:owner" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            <xs:unique name="rows" id="constraint">
              <xs:selector xpath=".//f:owner"/><xs:field xpath="row"/>
            </xs:unique>
          </xs:element>
          <xs:element name="owner">
            <xs:complexType>
              <xs:sequence><xs:element name="row" type="xs:string" maxOccurs="unbounded"/></xs:sequence>
              <xs:attribute name="column" type="xs:string"/>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    private static readonly string AnonymousQualifiedSchema = ForeignTableUniqueSchema
        .Replace("<xs:schema ", "<xs:schema xmlns='urn:table' elementFormDefault='qualified' ", StringComparison.Ordinal)
        .Replace(".//f:owner", ".//owner", StringComparison.Ordinal)
        .Replace("xpath=\"row\"", "xpath=\"f:row\"", StringComparison.Ordinal);

    /// <summary>Checks empty selections and independent validation of qualified anonymous tables.</summary>
    /// <param name="field">Foreign child field.</param>
    [Theory]
    [InlineData("f:row")]
    [InlineData("f:col2")]
    public void AnonymousQualifiedContent(string field)
    {
        var schema = AnonymousQualifiedSchema.Replace("f:row", field, StringComparison.Ordinal);
        void Check(string children, NativeSchemaOutcome outcome) =>
            AssessQualifiedTableUnique(schema, children, NativeSchemaOutcome.Valid, outcome);

        Check("<owner column='1'><row>1</row></owner><owner column='2'><row>2</row></owner>", NativeSchemaOutcome.Valid);
        Check("<owner><row>x</row></owner><owner><row>x</row></owner>", NativeSchemaOutcome.Valid);
        Check("<owner><row>x</row><row>x</row></owner>", NativeSchemaOutcome.Valid);
        Check("<owner/>", NativeSchemaOutcome.Invalid);
        Check("<owner><row xmlns=''>x</row></owner>", NativeSchemaOutcome.Invalid);
        Check("<owner xmlns=''><row>x</row></owner>", NativeSchemaOutcome.Invalid);
        Check("<owner other='a'><row>x</row></owner>", NativeSchemaOutcome.Invalid);
        Check("<owner><row><nested/></row></owner>", NativeSchemaOutcome.Invalid);
    }

    /// <summary>Checks shared table limits even when the uniqueness selector matches nothing.</summary>
    [Fact]
    public void AnonymousQualifiedCapacity()
    {
        const string owner = "<owner><row>x</row></owner>";
        var sixteen = string.Concat(Enumerable.Repeat(owner, 16));
        AssessQualifiedTableUnique(AnonymousQualifiedSchema, sixteen, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Valid);
        AssessQualifiedTableUnique(AnonymousQualifiedSchema, sixteen + owner, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Unsupported);
        var extra = "<owner><row>x</row><row>y</row></owner>" + string.Concat(Enumerable.Repeat(owner, 15));
        AssessQualifiedTableUnique(AnonymousQualifiedSchema, extra, NativeSchemaOutcome.Valid, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks namespace, declaration and identity constraint boundaries.</summary>
    /// <param name="source">Original schema fragment.</param>
    /// <param name="replacement">Variation outside this extension.</param>
    [Theory]
    [InlineData(".//owner", ".//other")]
    [InlineData(".//owner", ".//t:owner")]
    [InlineData(".//owner", ".//f:owner")]
    [InlineData("f:row", "t:row")]
    [InlineData("f:row", "row")]
    [InlineData("f:row", "f:*")]
    [InlineData("xs:unique", "xs:key")]
    [InlineData(" targetNamespace=", " xpathDefaultNamespace='##targetNamespace' targetNamespace=")]
    [InlineData("elementFormDefault='qualified'", "elementFormDefault='unqualified'")]
    public void AnonymousQualifiedExclusions(string source, string replacement)
    {
        var schema = AnonymousQualifiedSchema.Replace(source, replacement, StringComparison.Ordinal);
        Assert.NotEqual(AnonymousQualifiedSchema, schema);
        AssessQualifiedTableUnique(schema, "<owner><row>x</row></owner>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks that an empty foreign selection still requires valid table content.</summary>
    /// <param name="children">Table owners and rows in the instance.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<t:owner><row>x</row></t:owner><t:owner><row>x</row></t:owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<t:owner column='a'><row>x</row><row>x</row></t:owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<t:owner/>", NativeSchemaOutcome.Invalid)]
    [InlineData("<t:owner><t:row>x</t:row></t:owner>", NativeSchemaOutcome.Invalid)]
    public void AssessesForeignTableUnique(string children, NativeSchemaOutcome expected) =>
        AssessForeignTableUnique(ForeignTableUniqueSchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks that the bounded table still limits owners and total rows.</summary>
    /// <param name="owners">Number of table owners.</param>
    /// <param name="extraRows">Extra rows in the first table owner.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, 0, NativeSchemaOutcome.Valid)]
    [InlineData(17, 0, NativeSchemaOutcome.Unsupported)]
    [InlineData(16, 1, NativeSchemaOutcome.Unsupported)]
    public void BoundsForeignTableUnique(int owners, int extraRows, NativeSchemaOutcome expected)
    {
        const string row = "<row>x</row>";
        var children = "<t:owner>" + string.Concat(Enumerable.Repeat(row, extraRows + 1)) + "</t:owner>" +
            string.Concat(Enumerable.Repeat("<t:owner>" + row + "</t:owner>", owners - 1));
        AssessesForeignTableUnique(children, expected);
    }

    /// <summary>Checks namespace resolution and the supported selector and field steps.</summary>
    /// <param name="selector">Owner selector expression.</param>
    /// <param name="field">Row field expression.</param>
    /// <param name="expectedCompile">Expected compilation result.</param>
    [Theory]
    [InlineData("f:owner", "row", NativeSchemaOutcome.Valid)]
    [InlineData(".//t:owner", "row", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//missing:owner", "row", NativeSchemaOutcome.Invalid)]
    [InlineData(".//f:owner/row", "row", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//f:owner", "column", NativeSchemaOutcome.Unsupported)]
    public void BindsForeignTableUniquePaths(string selector, string field, NativeSchemaOutcome expectedCompile)
    {
        var schema = ForeignTableUniqueSchema.Replace(".//f:owner", selector, StringComparison.Ordinal)
            .Replace("xpath=\"row\"", $"xpath=\"{field}\"", StringComparison.Ordinal);
        AssessForeignTableUnique(schema, "<t:owner><row>x</row></t:owner>", expectedCompile, NativeSchemaOutcome.Valid);
    }

    private static void AssessForeignTableUnique(string schema, string children,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
    {
        const string uri = "https://example.test/foreign-table-unique.xsd";
        var xml = $"<t:root xmlns:t='urn:table'>{children}</t:root>";
        AssessCatalog(uri, schema, xml, expectedCompile, expected);
        AssessCatalog(uri, schema, xml, expectedCompile, expected, rootOnly: true);
    }

    private const string SchemaDefaultIntegerKeySchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:employee"
                   xmlns="urn:xml-default" targetNamespace="urn:employee"
                   elementFormDefault="qualified" xpathDefaultNamespace="urn:employee">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element name="employee" type="t:Employee" maxOccurs="unbounded"/>
            </xs:sequence></xs:complexType>
            <xs:key name="numbers">
              <xs:selector xpath="employee"/><xs:field xpath="number"/>
            </xs:key>
          </xs:element>
          <xs:complexType name="Employee"><xs:sequence>
            <xs:element name="name" type="xs:string"/>
            <xs:element name="number" type="xs:integer"/>
            <xs:element name="manager" type="xs:integer" minOccurs="0"/>
          </xs:sequence></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks exact integer key values with variable optional manager rows.</summary>
    /// <param name="children">Employee records within the root.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<employee><name>A</name><number>23</number><manager>1</manager></employee><employee><name>B</name><number>42</number></employee><employee><name>C</name><number>1</number><manager>1</manager></employee>", NativeSchemaOutcome.Valid)]
    [InlineData("<employee><name>A</name><number>23</number><manager>42</manager></employee><employee><name>B</name><number>42</number></employee><employee><name>C</name><number>+0023</number><manager>96</manager></employee>", NativeSchemaOutcome.Invalid)]
    [InlineData("<employee><name>A</name><manager>23</manager></employee>", NativeSchemaOutcome.Invalid)]
    public void AssessesSchemaDefaultIntegerKey(string children, NativeSchemaOutcome expected) =>
        AssessSchemaDefaultIntegerKey(SchemaDefaultIntegerKeySchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks the expanded representation limit for the named employee sequence.</summary>
    /// <param name="owners">Number of employee records.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(5, NativeSchemaOutcome.Valid)]
    [InlineData(6, NativeSchemaOutcome.Unsupported)]
    public void BoundsSchemaDefaultIntegerKey(int owners, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(1, owners).Select(i =>
            $"<employee><name>Employee {i}</name><number>{i}</number><manager>1</manager></employee>"));
        AssessesSchemaDefaultIntegerKey(children, expected);
    }

    /// <summary>Checks the explicit XPath namespace and the selector and field bindings.</summary>
    /// <param name="xpathNamespace">Schema-level XPath default namespace.</param>
    /// <param name="selector">Owner selector expression.</param>
    /// <param name="field">Key field expression.</param>
    [Theory]
    [InlineData("urn:xml-default", "employee", "number")]
    [InlineData("urn:employee", "name", "number")]
    [InlineData("urn:employee", "employee", "manager")]
    public void RefusesUnsupportedSchemaDefaultIntegerKeyPaths(string xpathNamespace, string selector, string field)
    {
        var schema = SchemaDefaultIntegerKeySchema
            .Replace("xpathDefaultNamespace=\"urn:employee\"", $"xpathDefaultNamespace=\"{xpathNamespace}\"", StringComparison.Ordinal)
            .Replace("xpath=\"employee\"", $"xpath=\"{selector}\"", StringComparison.Ordinal)
            .Replace("xpath=\"number\"", $"xpath=\"{field}\"", StringComparison.Ordinal);
        AssessSchemaDefaultIntegerKey(schema, "<employee><name>A</name><number>23</number></employee>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    private static void AssessSchemaDefaultIntegerKey(string schema, string children,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
    {
        const string uri = "https://example.test/schema-default-integer-key.xsd";
        var xml = $"<root xmlns='urn:employee'>{children}</root>";
        AssessCatalog(uri, schema, xml, expectedCompile, expected);
        AssessCatalog(uri, schema, xml, expectedCompile, expected, rootOnly: true);
    }

    private const string DecimalPair = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:d"
                   targetNamespace="urn:d" elementFormDefault="qualified">
          <xs:element name="root"><xs:complexType><xs:choice maxOccurs="unbounded">
            <xs:element name="item" type="xs:decimal"/><xs:element name="use" type="xs:decimal"/>
          </xs:choice></xs:complexType>
          <xs:key name="k"><xs:selector xpath=".//t:item"/><xs:field xpath="."/></xs:key>
          <xs:keyref name="r" refer="t:k"><xs:selector xpath="t:use"/><xs:field xpath="."/></xs:keyref>
          </xs:element>
        </xs:schema>
        """;

    private const string StringPair = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:element ref="use" maxOccurs="unbounded"/>
            <xs:element name="item" type="xs:string" maxOccurs="unbounded"/>
          </xs:sequence></xs:complexType>
          <xs:key name="k"><xs:selector xpath="item"/><xs:field xpath="."/></xs:key>
          <xs:keyref id="link" name="r" refer="k"><xs:selector xpath=".//use"/><xs:field xpath="."/></xs:keyref>
          </xs:element><xs:element name="use" type="xs:string"/>
        </xs:schema>
        """;

    /// <summary>Checks forward references, uniqueness and scalar value equality through both sessions.</summary>
    /// <param name="ordered">Use the string sequence.</param>
    /// <param name="body">Child XML in document order.</param>
    /// <param name="valid">Expected validity.</param>
    [Theory]
    [InlineData(false, "<use>5.0</use><item>+05</item><use>5</use>", true)]
    [InlineData(false, "<item>+0</item><item>-0</item>", false)]
    [InlineData(false, "<item>1E2</item>", false)]
    [InlineData(false, "<item>5</item><use>5.01</use>", false)]
    [InlineData(false, "<use>0</use>", false)]
    [InlineData(false, "<item>1</item><item>2</item>", true)]
    [InlineData(true, "<use>a</use><use>a</use><item>a</item>", true)]
    [InlineData(true, "<use>01</use><item>1</item>", false)]
    [InlineData(true, "<use>a</use><item> a </item>", false)]
    [InlineData(true, "<use>a</use><item>A</item>", false)]
    [InlineData(true, "<item>a</item><use>a</use>", false)]
    [InlineData(true, "<use>a</use><item>a</item><item>a</item>", false)]
    public void ScalarReferences(bool ordered, string body, bool valid) =>
        CheckPair(ordered, body, valid ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid);

    /// <summary>Counts keys and references together against the document limit.</summary>
    /// <param name="ordered">Use the string sequence.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ScalarReferenceBudget(bool ordered)
    {
        var body = string.Concat(Enumerable.Repeat("<use>1</use>", 15)) + "<item>1</item>";
        CheckPair(ordered, body, NativeSchemaOutcome.Valid);
        CheckPair(ordered, "<use>1</use>" + body, NativeSchemaOutcome.Unsupported);
        CheckPair(ordered, body, NativeSchemaOutcome.Invalid,
            (ordered ? StringPair : DecimalPair).Replace("unbounded", "2", StringComparison.Ordinal));
    }

    /// <summary>Rejects unresolved key names and selectors beyond the supported particles.</summary>
    [Fact]
    public void ScalarReferenceBinding()
    {
        CheckPair(false, "", NativeSchemaOutcome.Invalid,
            DecimalPair.Replace("t:k", "t:missing", StringComparison.Ordinal), NativeSchemaOutcome.Invalid);
        CheckPair(true, "", NativeSchemaOutcome.Invalid,
            StringPair.Replace(".//use", ".//other", StringComparison.Ordinal), NativeSchemaOutcome.Unsupported);
    }

    private static void CheckPair(bool ordered, string body, NativeSchemaOutcome outcome,
        string? schema = null, NativeSchemaOutcome compile = NativeSchemaOutcome.Valid)
    {
        var xml = ordered ? $"<root>{body}</root>" : $"<root xmlns='urn:d'>{body}</root>";
        foreach (var single in new[] { true, false })
            AssessCatalog("https://example.test/pair.xsd", schema ?? (ordered ? StringPair : DecimalPair),
                xml, compile, outcome, rootOnly: single, kinds: outcome == NativeSchemaOutcome.Valid
                    ? System.Xml.Linq.XElement.Parse(xml).Elements().Select(_ =>
                        ordered ? NativeScalarKind.String : NativeScalarKind.Decimal).ToArray() : null);
    }

    private const string ScalarChoiceUnionKeySchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:scalar-choice"
                   targetNamespace="urn:scalar-choice" elementFormDefault="qualified">
          <xs:element name="root">
            <xs:complexType><xs:choice maxOccurs="unbounded">
              <xs:element ref="t:text" maxOccurs="unbounded"/>
              <xs:element ref="t:amount" maxOccurs="unbounded"/>
            </xs:choice></xs:complexType>
            <xs:key name="values" id="constraint">
              <xs:selector xpath=".//t:text | .//t:amount"/><xs:field xpath="."/>
            </xs:key>
          </xs:element>
          <xs:element name="text" type="xs:string"/>
          <xs:element name="amount" type="xs:decimal"/>
        </xs:schema>
        """;

    /// <summary>Checks that interleaved branches preserve physical order and distinct atomic types.</summary>
    [Fact]
    public void PreservesScalarChoiceUnionKeyOrder() =>
        AssessScalarChoiceUnionKey(ScalarChoiceUnionKeySchema,
            "<text>1</text><amount>1</amount><text>2</text><amount>2</amount>",
            NativeSchemaOutcome.Valid, NativeSchemaOutcome.Valid,
            [NativeScalarKind.String, NativeScalarKind.Decimal, NativeScalarKind.String, NativeScalarKind.Decimal]);

    /// <summary>Checks exact value comparison, branch matching and required choice content.</summary>
    /// <param name="children">Scalar branches within the root.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<text>x</text><text>y</text>", NativeSchemaOutcome.Valid)]
    [InlineData("<text>x</text><text> x </text>", NativeSchemaOutcome.Valid)]
    [InlineData("<text>x</text><amount>1</amount><text>x</text>", NativeSchemaOutcome.Invalid)]
    [InlineData("<amount>1.0</amount><text>1</text><amount>+01.00</amount>", NativeSchemaOutcome.Invalid)]
    [InlineData("<amount>-0.0</amount><amount>0</amount>", NativeSchemaOutcome.Invalid)]
    [InlineData("<amount>1e0</amount>", NativeSchemaOutcome.Invalid)]
    [InlineData("<other>x</other>", NativeSchemaOutcome.Invalid)]
    [InlineData("", NativeSchemaOutcome.Invalid)]
    public void AssessesScalarChoiceUnionKey(string children, NativeSchemaOutcome expected) =>
        AssessScalarChoiceUnionKey(ScalarChoiceUnionKeySchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks the scalar ceiling for repeated choice branches.</summary>
    /// <param name="count">Number of distinct decimal branch values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void BoundsScalarChoiceUnionKey(int count, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, count).Select(i => $"<amount>{i}</amount>"));
        AssessesScalarChoiceUnionKey(children, expected);
    }

    /// <summary>Checks coverage of both branch names and namespace resolution in the union.</summary>
    /// <param name="selector">Union selector expression.</param>
    /// <param name="expectedCompile">Expected compilation result.</param>
    [Theory]
    [InlineData("t:amount | t:text", NativeSchemaOutcome.Valid)]
    [InlineData(".//t:text | .//t:text", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//t:text | .//t:other", NativeSchemaOutcome.Unsupported)]
    [InlineData(".//t:text | .//missing:amount", NativeSchemaOutcome.Invalid)]
    public void BindsScalarChoiceUnionKeyPaths(string selector, NativeSchemaOutcome expectedCompile)
    {
        var schema = ScalarChoiceUnionKeySchema.Replace(".//t:text | .//t:amount", selector, StringComparison.Ordinal);
        AssessScalarChoiceUnionKey(schema, "<amount>1</amount>", expectedCompile, NativeSchemaOutcome.Valid);
    }

    private static void AssessScalarChoiceUnionKey(string schema, string children,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected, NativeScalarKind[]? kinds = null)
    {
        const string uri = "https://example.test/scalar-choice-union-key.xsd";
        var xml = $"<root xmlns='urn:scalar-choice'>{children}</root>";
        AssessCatalog(uri, schema, xml, expectedCompile, expected, kinds);
        AssessCatalog(uri, schema, xml, expectedCompile, expected, kinds, rootOnly: true);
    }

    private const string ComplexIntegerFieldUniqueSchema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="root">
            <xs:complexType><xs:sequence>
              <xs:element name="owner" minOccurs="0" maxOccurs="unbounded">
                <xs:complexType><xs:sequence>
                  <xs:element name="field">
                    <xs:complexType><xs:simpleContent><xs:extension base="xs:integer">
                      <xs:attribute name="note"/>
                    </xs:extension></xs:simpleContent></xs:complexType>
                  </xs:element>
                </xs:sequence></xs:complexType>
              </xs:element>
            </xs:sequence></xs:complexType>
            <xs:unique name="values"><xs:selector xpath="owner"/><xs:field xpath="field"/></xs:unique>
          </xs:element>
        </xs:schema>
        """;

    /// <summary>Checks that uniqueness compares the integer value and preserves independent attribute validation.</summary>
    /// <param name="children">Owner elements and their integer simple-content fields.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData("<owner><field note='x'>17</field></owner><owner><field note='x'>18</field></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><field note='x'>17</field></owner><owner><field note='y'>+0017</field></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><field>17</field></owner><owner><field note='y'>18</field></owner>", NativeSchemaOutcome.Valid)]
    [InlineData("<owner><field other='x'>17</field></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner><field>17.0</field></owner>", NativeSchemaOutcome.Invalid)]
    [InlineData("<owner/>", NativeSchemaOutcome.Invalid)]
    [InlineData("", NativeSchemaOutcome.Valid)]
    public void AssessesComplexIntegerFieldUnique(string children, NativeSchemaOutcome expected) =>
        AssessComplexIntegerFieldUnique(ComplexIntegerFieldUniqueSchema, children, NativeSchemaOutcome.Valid, expected);

    /// <summary>Checks the owner ceiling for the attributed simple-content field.</summary>
    /// <param name="count">Number of owner elements with distinct integer values.</param>
    /// <param name="expected">Expected assessment result.</param>
    [Theory]
    [InlineData(16, NativeSchemaOutcome.Valid)]
    [InlineData(17, NativeSchemaOutcome.Unsupported)]
    public void BoundsComplexIntegerFieldUnique(int count, NativeSchemaOutcome expected)
    {
        var children = string.Concat(Enumerable.Range(0, count).Select(i => $"<owner><field note='x'>{i}</field></owner>"));
        AssessesComplexIntegerFieldUnique(children, expected);
    }

    /// <summary>Checks the scope of the selector, field, and implicit attribute type.</summary>
    /// <param name="original">Schema text to replace.</param>
    /// <param name="replacement">Out-of-profile schema text.</param>
    [Theory]
    [InlineData("xpath=\"owner\"", "xpath=\"field\"")]
    [InlineData("xpath=\"field\"", "xpath=\"note\"")]
    [InlineData("name=\"note\"", "name=\"note\" type=\"xs:string\"")]
    public void RefusesUnsupportedComplexIntegerFieldUniqueShapes(string original, string replacement)
    {
        var schema = ComplexIntegerFieldUniqueSchema.Replace(original, replacement, StringComparison.Ordinal);
        AssessComplexIntegerFieldUnique(schema, "<owner><field note='x'>17</field></owner>",
            NativeSchemaOutcome.Unsupported, NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Checks that the typed integer and its attribute remain readable from the original field.</summary>
    [Fact]
    public void PreservesComplexIntegerFieldUniqueReadback()
    {
        const string xml = "<root><owner><field note='answer'>+0017</field></owner></root>";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        using var scalarSession = Assert.IsType<NativeSchemaSession>(NativeSchemaSession.Create(ComplexIntegerFieldUniqueSchema, options).Value);
        using var nodeSession = Assert.IsType<NativeSchemaNodeDataSession>(NativeSchemaNodeDataSession.Create(ComplexIntegerFieldUniqueSchema, options).Value);
        var scalar = scalarSession.Assess(xml, context);
        var node = nodeSession.Assess(xml, context);
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        using var scalarDocument = scalar.Value!;
        using var nodeDocument = node.Value!;
        Assert.Equal(17, scalarDocument.ReadScalar(0).IntegerValue);
        Assert.Equal(17, nodeDocument.ReadElement([0, 0]).IntegerValue);
        Assert.Equal("answer", scalarDocument.ReadDescendantAttribute(0).Value.StringValue);
        Assert.Equal("answer", nodeDocument.ReadAttribute([0, 0], "", "note").StringValue);
        Assert.True(System.Xml.Linq.XNode.DeepEquals(System.Xml.Linq.XElement.Parse(xml), System.Xml.Linq.XElement.Parse(scalarDocument.ExportXml())));
        Assert.True(System.Xml.Linq.XNode.DeepEquals(System.Xml.Linq.XElement.Parse(xml), System.Xml.Linq.XElement.Parse(nodeDocument.ExportXml())));
    }

    private static void AssessComplexIntegerFieldUnique(string schema, string children,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected)
    {
        const string uri = "https://example.test/complex-integer-field-unique.xsd";
        var xml = $"<root>{children}</root>";
        AssessCatalog(uri, schema, xml, expectedCompile, expected);
        AssessCatalog(uri, schema, xml, expectedCompile, expected, rootOnly: true);
    }

    private static void AssessCatalog(string uri, string schema, string xml,
        NativeSchemaOutcome expectedCompile, NativeSchemaOutcome expected, NativeScalarKind[]? kinds = null, bool rootOnly = false)
    {
        var catalog = new Dictionary<string, string> { [uri] = schema };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var scalar = rootOnly ? NativeSchemaSession.Create(schema, options)
            : NativeSchemaSession.Create(uri, catalog, options);
        var node = rootOnly ? NativeSchemaNodeDataSession.Create(schema, options)
            : NativeSchemaNodeDataSession.Create(uri, catalog, options);
        Assert.Equal(expectedCompile, scalar.Outcome);
        Assert.Equal(expectedCompile, node.Outcome);
        using var scalarSession = scalar.Value;
        using var nodeSession = node.Value;
        if (expectedCompile != NativeSchemaOutcome.Valid) return;
        var scalarAssessment = scalarSession!.Assess(xml, context);
        var nodeAssessment = nodeSession!.Assess(xml, context);
        using var scalarDocument = scalarAssessment.Value;
        using var nodeDocument = nodeAssessment.Value;
        Assert.Equal(expected, scalarAssessment.Outcome);
        Assert.Equal(expected, nodeAssessment.Outcome);
        if (kinds is null) return;
        Assert.Equal(kinds.Length, scalarDocument!.ScalarCount);
        for (var index = 0; index < kinds.Length; index++)
        {
            Assert.Equal(kinds[index], scalarDocument.ReadScalar(index).Kind);
            Assert.Equal(kinds[index], nodeDocument!.ReadElement([index]).Kind);
        }
    }
}
