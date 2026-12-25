// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 24 December 2026
// PURPOSE              : Checks a choice between an ordered string sequence and a single string.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 24-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks a choice between an ordered string sequence and a single string.</summary>
public sealed class SequenceChoiceTests
{
    private const string Schema = """
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="buyer" type="Buyer"/>
          <xs:complexType name="Buyer"><xs:choice>
            <xs:sequence>
              <xs:element name="first" type="xs:string"/>
              <xs:element name="middle" type="xs:string" minOccurs="0"/>
              <xs:element name="last" type="xs:string"/>
            </xs:sequence>
            <xs:element name="company" type="xs:string"/>
          </xs:choice></xs:complexType>
        </xs:schema>
        """;

    /// <summary>Checks public reads in physical order across both alternatives.</summary>
    [Fact]
    public void BranchValues()
    {
        const string uri = "https://example.test/entry.xsd";
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var catalog = new Dictionary<string, string> { [uri] = Schema };
        using var session = NativeSchemaSession.Create(uri, catalog, options).Value!;
        foreach (var (children, expected) in new[]
        {
            ("<first>A</first><last>C</last>", new[] { "A", "C" }),
            ("<first>A</first><middle> B </middle><last>C</last>", new[] { "A", " B ", "C" }),
            ("<company>ACME</company>", new[] { "ACME" })
        })
        {
            using var result = session.Assess($"<buyer>{children}</buyer>",
                new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0)).Value!;
            Assert.Equal(expected.Length, result.ScalarCount);
            for (var i = 0; i < expected.Length; i++)
                Assert.Equal(expected[i], result.ReadScalarItems(i).Single().StringValue);
        }
    }

    /// <summary>Rejects missing, reordered, duplicated and mixed branches.</summary>
    [Fact]
    public void RejectsInvalidChildren()
    {
        var result = NativeDecimalSchema.Compile(Schema, new(256, 256), default, 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
        foreach (var children in new[] { "", "<first/>", "<last/><first/>", "<first/><middle/><middle/><last/>",
            "<first/><last/><company/>", "<company/><first/><last/>", "<company/><company/>",
            "<first/><last xmlns='urn:other'/>", "<company><x/></company>", "text<company/>" })
            Assert.Equal(NativeOutcome.Invalid, result.Value!.Assess($"<buyer>{children}</buyer>").Outcome);
    }

    /// <summary>Checks reversed alternatives and the eight-field sequence bound.</summary>
    [Fact]
    public void SequenceCapacity()
    {
        const string alternative = "<xs:element name='org' type='xs:string'/>";
        static string Catalog(int count)
        {
            var fields = string.Concat(Enumerable.Range(0, count).Select(i =>
                $"<xs:element name='f{i}' type='xs:string' minOccurs='{(i == 0 || i == count - 1 ? 1 : 0)}'/>"));
            return Schema[..Schema.IndexOf("<xs:sequence>", StringComparison.Ordinal)] + alternative +
                $"<xs:sequence>{fields}</xs:sequence></xs:choice></xs:complexType></xs:schema>";
        }
        foreach (var count in new[] { 2, 8 })
        {
            var plan = NativeDecimalSchema.Compile(Catalog(count), new(256, 256), default, 1024).Value!;
            Assert.Equal(NativeOutcome.Valid, plan.Assess($"<buyer><f0/><f{count - 1}/></buyer>").Outcome);
            Assert.Equal(NativeOutcome.Valid, plan.Assess("<buyer><org/></buyer>").Outcome);
        }
        Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(Catalog(9), new(256, 256), default, 1024).Outcome);
    }

    /// <summary>Preserves the singleton group and distinct string field limits.</summary>
    [Fact]
    public void ProfileLimits()
    {
        foreach (var schema in new[] { Schema.Replace("middle", "first"), Schema.Replace("xs:string", "xs:integer"),
            Schema.Replace("<xs:choice>", "<xs:choice minOccurs='0'>"),
            Schema.Replace("minOccurs", "maxOccurs='2' minOccurs") })
            Assert.Equal(NativeOutcome.Unsupported, NativeDecimalSchema.Compile(schema, new(256, 256), default, 1024).Outcome);
    }
}
