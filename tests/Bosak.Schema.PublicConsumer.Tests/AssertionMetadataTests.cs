// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks conditional inclusion and versioning metadata on assertion facets.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks case-sensitive version controls on assertion facets.</summary>
public sealed class AssertionMetadataTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly JsonElement Trials = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(
        Path.Combine(AppContext.BaseDirectory, "TestData", "SequenceBudgets", "DELIVERY49-REQUEST.json")));

    /// <summary>Exercises the original instances and versioning controls through both session APIs.</summary>
    /// <param name="attribute">Replacement for the original attribute, or null to preserve the input.</param>
    /// <param name="odd">Expected outcome for the odd value.</param>
    /// <param name="malformed">Whether the schema itself should be invalid.</param>
    [Theory]
    [InlineData(null, NativeSchemaOutcome.Invalid)]
    [InlineData("vc:minversion='2.0'", NativeSchemaOutcome.Invalid)]
    [InlineData("vc:minVersion='2.0'", NativeSchemaOutcome.Valid)]
    [InlineData("vc:maxVersion='1.1'", NativeSchemaOutcome.Valid)]
    [InlineData("vc:futureMarker='x' vc:minVersion='1.1'", NativeSchemaOutcome.Invalid)]
    [InlineData("xmlns:v='http://www.w3.org/2007/XMLSchema-versioning' v:other='x'", NativeSchemaOutcome.Invalid)]
    [InlineData("vc:futureMarker='x' vc:facetAvailable='xs:length'", NativeSchemaOutcome.Unsupported)]
    [InlineData("vc:typeUnavailable='xs:string'", NativeSchemaOutcome.Unsupported)]
    [InlineData("vc:minVersion='bad'", NativeSchemaOutcome.Invalid, true)]
    public void VersionControl(string? attribute, NativeSchemaOutcome odd, bool malformed = false)
    {
        var trial = Trials.EnumerateArray().Single(t => t.GetProperty("id").GetString() == "VC/vc_001");
        var root = trial.GetProperty("rootUri").GetString()!;
        var catalog = trial.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        if (attribute is not null)
            catalog[root] = catalog[root].Replace("vc:minversion=\"1.0\"", attribute);
        foreach (var direct in new[] { true, false })
        {
            var scalar = direct ? NativeSchemaSession.Create(catalog[root], Options) : NativeSchemaSession.Create(root, catalog, Options);
            using var session = scalar.Value;
            var node = direct ? NativeSchemaNodeDataSession.Create(catalog[root], Options) : NativeSchemaNodeDataSession.Create(root, catalog, Options);
            using var nodes = node.Value;
            var expected = malformed || odd == NativeSchemaOutcome.Unsupported ? odd : NativeSchemaOutcome.Valid;
            Assert.Equal(expected, scalar.Outcome);
            Assert.Equal(expected, node.Outcome);
            if (expected != NativeSchemaOutcome.Valid) continue;
            foreach (var item in trial.GetProperty("cases").EnumerateArray())
            {
                var xml = item.GetProperty("instance").GetString()!;
                var outcome = item.GetProperty("expected").GetString() == "valid" ? NativeSchemaOutcome.Valid : odd;
                var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
                var result = session!.Assess(xml, context);
                using var value = result.Value;
                var data = nodes!.Assess(xml, context);
                using var nodeValue = data.Value;
                Assert.Equal(outcome, result.Outcome);
                Assert.Equal(outcome, data.Outcome);
            }
        }
    }
}
