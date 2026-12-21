// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Check versioning metadata and case-sensitive controls on totalDigits.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks versioning metadata on totalDigits in direct and catalog sessions.</summary>
public sealed class TotalDigitsVersionMetadataTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Uri = "https://example.org/digits.xsd";

    private static string Schema(string metadata) => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"
                   xmlns:vc="http://www.w3.org/2007/XMLSchema-versioning">
          <xs:element name="test"><xs:simpleType><xs:restriction base="xs:positiveInteger">
            <xs:totalDigits value="3" {metadata}/>
            <xs:assertion test="$value mod 2 = 0" vc:minversion="1.0"/>
          </xs:restriction></xs:simpleType></xs:element>
        </xs:schema>
        """;

    /// <summary>Distinguishes digit enforcement from independent parity validation.</summary>
    /// <param name="metadata">Versioning attributes on the digit facet.</param>
    /// <param name="active">Whether the three-digit limit applies.</param>
    [Theory]
    [InlineData("vc:maxversion='1.0'", true)]
    [InlineData("vc:minversion='2.0'", true)]
    [InlineData("vc:maxversion='bad' vc:minVersion='1.1'", true)]
    [InlineData("vc:other='x' vc:maxVersion='1.1'", false)]
    [InlineData("vc:other='x' vc:maxVersion='1.2'", true)]
    [InlineData("vc:other='x' vc:minVersion='2.0'", false)]
    [InlineData("xmlns:v='http://www.w3.org/2007/XMLSchema-versioning' v:note='test'", true)]
    [InlineData("vc:note='x' vc:facetAvailable=''", true)]
    [InlineData("vc:note='x' vc:typeAvailable=''", true)]
    [InlineData("vc:note='x' vc:facetUnavailable=''", false)]
    [InlineData("vc:note='x' vc:typeUnavailable=''", false)]
    public void DigitAndParityChecks(string metadata, bool active)
    {
        var schema = Schema(metadata);
        var catalog = new Dictionary<string, string> { [Uri] = schema };
        foreach (var direct in new[] { true, false })
        {
            using var scalar = (direct ? NativeSchemaSession.Create(schema, Options) :
                NativeSchemaSession.Create(Uri, catalog, Options)).Value;
            using var node = (direct ? NativeSchemaNodeDataSession.Create(schema, Options) :
                NativeSchemaNodeDataSession.Create(Uri, catalog, Options)).Value;
            Assert.NotNull(scalar);
            Assert.NotNull(node);
            foreach (var number in new[] { 300, 301, 1000, 1001 })
            {
                var xml = $"<test>{number}</test>";
                var expected = number % 2 == 0 && (!active || number < 1000)
                    ? NativeSchemaOutcome.Valid : NativeSchemaOutcome.Invalid;
                var left = scalar.Assess(xml, Context);
                var right = node.Assess(xml, Context);
                using var a = left.Value;
                using var b = right.Value;
                Assert.Equal(expected, left.Outcome);
                Assert.Equal(expected, right.Outcome);
            }
        }
    }

    /// <summary>Preserves rejection of malformed controls and unsupported conditions.</summary>
    /// <param name="metadata">Attributes on the digit facet.</param>
    /// <param name="expected">Expected compilation result.</param>
    [Theory]
    [InlineData("vc:note='x' vc:maxVersion='bad'", NativeSchemaOutcome.Invalid)]
    [InlineData("vc:note='x' vc:minVersion='bad'", NativeSchemaOutcome.Invalid)]
    [InlineData("vc:note='x' vc:facetAvailable='xs:length'", NativeSchemaOutcome.Unsupported)]
    [InlineData("vc:note='x' vc:facetUnavailable='xs:length'", NativeSchemaOutcome.Unsupported)]
    [InlineData("vc:note='x' vc:typeAvailable='xs:string'", NativeSchemaOutcome.Unsupported)]
    [InlineData("vc:note='x' vc:typeUnavailable='xs:string'", NativeSchemaOutcome.Unsupported)]
    [InlineData("maxversion='1.0'", NativeSchemaOutcome.Unsupported)]
    public void Rejections(string metadata, NativeSchemaOutcome expected)
    {
        var schema = Schema(metadata);
        Assert.Equal(expected, NativeSchemaSession.Create(schema, Options).Outcome);
        Assert.Equal(expected, NativeSchemaNodeDataSession.Create(schema, Options).Outcome);
    }
}
