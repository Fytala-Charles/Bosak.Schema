// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 December 2026
// PURPOSE              : Verify singleton lax wildcards and imported choice groups in both public assessment sessions.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 19-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks root lax sequences and choice group namespace boundaries.</summary>
public sealed class LaxImportedChoiceTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private const string Uri = "https://example.test/main.xsd";
    private const string Library = "https://example.test/lib.xsd";
    private const string Lax = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:r">
          <xs:element name="root"><xs:complexType><xs:sequence>
            <xs:any namespace="##any" processContents="lax"/>
          </xs:sequence></xs:complexType></xs:element>
        </xs:schema>
        """;
    private const string Entry = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="entry"
                   xmlns="entry" xmlns:l="source">
          <xs:import namespace="source" schemaLocation="lib.xsd"/>
          <xs:complexType name="Record"><xs:group ref="l:Values"/></xs:complexType>
          <xs:element name="root" type="Record"/>
        </xs:schema>
        """;
    private const string Definition = """
        <s:schema xmlns:s="http://www.w3.org/2001/XMLSchema" targetNamespace="source" xmlns="source">
          <s:group name="Values"><s:choice>
            <s:element name="n" type="s:int"/><s:element name="d" type="s:date"/>
          </s:choice></s:group>
          <s:complexType name="Record"><s:group ref="Values"/></s:complexType>
          <s:element name="root" type="Record"/>
        </s:schema>
        """;

    /// <summary>Checks declaration lookup, cardinality, dynamic limits and undeclared nodes.</summary>
    /// <param name="explicitAny">Whether to spell out the default namespace constraint.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaxRoot(bool explicitAny)
    {
        var schema = explicitAny ? Lax : Lax.Replace("namespace=\"##any\"", "");
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        static string Xml(string content) => $"<r:root xmlns:r='urn:r'>{content}</r:root>";
        foreach (var child in new[] { "<d>abc</d>", "<r:root><x/></r:root>", "<b a='1'><c>text</c></b>" })
        {
            var xml = Xml(child);
            using var a = scalar.Assess(xml, Context).Value;
            using var b = node.Assess(xml, Context).Value;
            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
            Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
            if (child.StartsWith("<b ", StringComparison.Ordinal))
            {
                Assert.Equal("1", b.ReadAttribute([0], "", "a").StringValue);
                Assert.Equal("text", b.ReadElement([0, 0]).StringValue);
            }
        }
        foreach (var child in new[] { "", "text", "<a/><b/>", "<r:root/>", "<a><r:root/></a>", "<r:d></d>" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(Xml(child), Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(Xml(child), Context).Outcome);
        }
        var deep = Xml("<r:root><r:root><r:root><a/></r:root></r:root></r:root>");
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Assess(deep, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Assess(deep, Context).Outcome);
    }

    /// <summary>Checks both global roots with identical local names and unqualified typed children.</summary>
    /// <param name="ns">Source namespace of the imported model group.</param>
    [Theory]
    [InlineData("source")]
    [InlineData("urn:source")]
    public void ImportedChoice(string ns)
    {
        var files = new Dictionary<string, string>
            { [Uri] = Entry.Replace("source", ns), [Library] = Definition.Replace("source", ns) };
        using var scalar = NativeSchemaSession.Create(Uri, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Uri, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        foreach (var owner in new[] { "entry", ns })
        {
            string Xml(string child) => $"<t:root xmlns:t='{owner}'>{child}</t:root>";
            foreach (var child in new[] { "<n>+0007</n>", "<d>2024-02-29</d>" })
            {
                var xml = Xml(child);
                using var a = scalar.Assess(xml, Context).Value;
                using var b = node.Assess(xml, Context).Value;
                Assert.NotNull(a);
                Assert.NotNull(b);
                foreach (var value in new[] { a.ReadScalar(0), b.ReadElement([0]) })
                {
                    if (child.StartsWith("<n>", StringComparison.Ordinal)) Assert.Equal(7, value.IntegerValue);
                    else Assert.Equal(29, value.DateValue.Day);
                }
                Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
            }
            foreach (var child in new[] { "", "<t:n>7</t:n>", "<d>2023-02-29</d>", "<n>1</n><n>2</n>" })
            {
                Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(Xml(child), Context).Outcome);
                Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(Xml(child), Context).Outcome);
            }
        }
    }

    /// <summary>Checks local typed groups and their element form before import.</summary>
    /// <param name="qualified">Whether local children use the schema namespace.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LocalGroup(bool qualified)
    {
        var schema = qualified ? Definition.Replace("targetNamespace=", "elementFormDefault='qualified' targetNamespace=") : Definition;
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string local = "<t:root xmlns:t='source'><n>42</n></t:root>";
        const string scoped = "<t:root xmlns:t='source'><t:n>42</t:n></t:root>";
        using var a = scalar.Assess(qualified ? scoped : local, Context).Value;
        using var b = node.Assess(qualified ? scoped : local, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(42, a.ReadScalar(0).IntegerValue);
        Assert.Equal(42, b.ReadElement([0]).IntegerValue);
        Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(qualified ? local : scoped, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(qualified ? local : scoped, Context).Outcome);
    }

    /// <summary>Checks that a prefix bound only in the entry cannot resolve a library type.</summary>
    [Fact]
    public void RejectUnboundLibraryPrefix()
    {
        var files = new Dictionary<string, string> { [Uri] = Entry, [Library] = Definition.Replace("s:int", "xs:int") };
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Uri, files, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Uri, files, Options).Outcome);
    }

    /// <summary>Checks that unsupported library forms cannot borrow the entry context.</summary>
    /// <param name="before">Library fragment to replace.</param>
    /// <param name="after">Replacement fragment.</param>
    [Theory]
    [InlineData("targetNamespace=", "elementFormDefault='qualified' targetNamespace=")]
    [InlineData("s:int", "s:decimal")]
    [InlineData("<s:group ref=", "<s:group maxOccurs='2' ref=")]
    [InlineData("<s:choice>", "<s:choice minOccurs='0'>")]
    public void RefuseLibrary(string before, string after)
    {
        var files = new Dictionary<string, string> { [Uri] = Entry, [Library] = Definition.Replace(before, after) };
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Uri, files, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Uri, files, Options).Outcome);
    }
}
