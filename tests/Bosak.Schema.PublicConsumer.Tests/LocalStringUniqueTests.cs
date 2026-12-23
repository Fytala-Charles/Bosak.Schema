// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Verify local self-field uniqueness with instance-selected string values.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Xml.Linq;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks an unqualified local self field on a repeated sequence.</summary>
public sealed class LocalStringUniqueTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:q" xmlns="urn:q">
          <xs:element name="root">
            <xs:complexType><xs:sequence maxOccurs="unbounded">
              <xs:element name="v" type="xs:anySimpleType"/>
            </xs:sequence></xs:complexType>
            <xs:unique name="Distinct"><xs:selector xpath="./v"/><xs:field xpath="."/></xs:unique>
          </xs:element>
        </xs:schema>
        """;

    private static NativeSchemaSessionOptions Options => new(256, 256, 16384, 65536, 2, 256, 16, 256, 1024);
    private static string Document(params string[] values) =>
        "<q:root xmlns:q='urn:q' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' " +
        "xmlns:t='http://www.w3.org/2001/XMLSchema'>" +
        string.Concat(values.Select(text => $"<v xsi:type='t:string'>{text}</v>")) + "</q:root>";

    private const string Entry = "https://example.test/unique.xsd";
    private static NativeSchemaAssessmentContext Context => new(DateTimeOffset.UnixEpoch, 0);

    /// <summary>Preserves string values and document order at the occurrence limit.</summary>
    /// <param name="selector">A direct selector for the local element.</param>
    [Theory]
    [InlineData("./v")]
    [InlineData("v")]
    public void PreservesLexicalDistinctions(string selector)
    {
        var catalog = new Dictionary<string, string> { [Entry] = Schema.Replace("./v", selector) };
        using var scalar = NativeSchemaSession.Create(Entry, catalog, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Entry, catalog, Options).Value!;
        var values = new[] { "3.0", "3.00", " 3.0 ", "A", "a", "", "a b", "a  b",
            "x", "y", "z", "w", "p", "q", "r", "s" };
        var xml = Document(values);
        using var a = scalar.Assess(xml, Context).Value!;
        using var b = node.Assess(xml, Context).Value!;
        Assert.Equal(values.Length, a.ScalarCount);
        for (var i = 0; i < values.Length; i++)
        {
            Assert.Equal(values[i], Assert.Single(a.ReadScalarItems(i)).StringValue);
            Assert.Equal(values[i], Assert.Single(b.ReadElementItems([i])).StringValue);
        }
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(a.ExportXml())));
        Assert.True(XNode.DeepEquals(XElement.Parse(xml), XElement.Parse(b.ExportXml())));
        var over = Document([.. values, "extra"]);
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Assess(over, Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Assess(over, Context).Outcome);
    }

    /// <summary>Checks duplicates, missing occurrences, namespace mismatch and unsupported overrides.</summary>
    [Fact]
    public void SeparatesInvalidAndUnsupported()
    {
        using var scalar = NativeSchemaSession.Create(Schema, Options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(Schema, Options).Value!;
        void Verify(string xml, NativeSchemaOutcome outcome)
        {
            Assert.Equal(outcome, scalar.Assess(xml, Context).Outcome);
            Assert.Equal(outcome, node.Assess(xml, Context).Outcome);
        }
        Verify(Document(), NativeSchemaOutcome.Invalid);
        Verify(Document("", ""), NativeSchemaOutcome.Invalid);
        Verify(Document("same", "other", "same"), NativeSchemaOutcome.Invalid);
        Verify(Document("same", "same"), NativeSchemaOutcome.Invalid);
        Verify(Document("a").Replace("<v ", "<v xmlns='urn:q' "), NativeSchemaOutcome.Invalid);
        Verify(Document("a").Replace("t:string", "unknown:string"), NativeSchemaOutcome.Invalid);
        Verify(Document("1").Replace("t:string", "t:decimal"), NativeSchemaOutcome.Unsupported);
        Verify(Document("a").Replace("xsi:type='t:string'", ""), NativeSchemaOutcome.Unsupported);
        Verify(Document("a").Replace("<v ", "<v xsi:nil='false' "), NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Refuses broader selectors and differing field or namespace contexts.</summary>
    /// <param name="selector">Out-of-profile path.</param>
    [Theory]
    [InlineData(".//v")]
    [InlineData("other")]
    [InlineData("v/v")]
    public void RefusesBroaderSelectors(string selector)
    {
        var catalog = new Dictionary<string, string> { [Entry] = Schema.Replace("./v", selector) };
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaSession.Create(Entry, catalog, Options).Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, NativeSchemaNodeDataSession.Create(Entry, catalog, Options).Outcome);
    }
}
