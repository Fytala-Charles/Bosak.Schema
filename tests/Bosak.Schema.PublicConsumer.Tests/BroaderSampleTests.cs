// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks the frozen broader XSD 1.1 sample through both public assessment sessions.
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
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Protects the original broader sample against regressions in either facade.</summary>
public sealed class BroaderSampleTests
{
    private static byte[] Read(string name) =>
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "BroaderGate", name));

    private static readonly JsonElement Request =
        JsonSerializer.Deserialize<JsonElement>(Read("BROADER-GATE-REQUEST.json"));

    /// <summary>Enumerates the case IDs from the independently pinned selection.</summary>
    public static IEnumerable<object[]> Cases =>
        JsonSerializer.Deserialize<JsonElement>(Read("BETA11-BROADER-SAMPLE-MANIFEST.json"))
            .GetProperty("cases").EnumerateArray().Select(c => new object[]
            {
                c.GetProperty("id").GetString()!, c.GetProperty("expected").GetString()!
            });

    /// <summary>Checks both inputs byte for byte and guards against dropped or duplicate cases.</summary>
    [Fact]
    public void FrozenInputs()
    {
        Assert.Equal("C3C3C745900D6A33E83DE9411BBD6960D84C87A653194DA8D9FFA5DB7DF6EEF1",
            Convert.ToHexString(SHA256.HashData(Read("BROADER-GATE-REQUEST.json"))));
        Assert.Equal("EEDCE06B7FB05E999D13917A5F41687964CD0B3954AC6FAD97FAB6F6845339D1",
            Convert.ToHexString(SHA256.HashData(Read("BETA11-BROADER-SAMPLE-MANIFEST.json"))));
        Assert.Equal(24, Request.GetArrayLength());
        var ids = Cases.Select(row => (string)row[0]).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(35, ids.Distinct().Count());
        Assert.Equal(ids, Request.EnumerateArray().SelectMany(group => group.GetProperty("cases").EnumerateArray())
            .Select(c => c.GetProperty("id").GetString()!).Order(StringComparer.Ordinal));
    }

    /// <summary>Requires successful compilation and the original W3C validity in both sessions.</summary>
    /// <param name="id">Original case identifier.</param>
    /// <param name="expected">Validity from the selection manifest.</param>
    [Theory]
    [MemberData(nameof(Cases))]
    public void BothSessions(string id, string expected)
    {
        var (group, test) = Request.EnumerateArray()
            .SelectMany(g => g.GetProperty("cases").EnumerateArray(), (g, c) => (g, c))
            .Single(pair => pair.c.GetProperty("id").GetString() == id);
        Assert.Equal(expected, test.GetProperty("expected").GetString());
        var outcome = expected switch
        {
            "valid" => NativeSchemaOutcome.Valid,
            "invalid" => NativeSchemaOutcome.Invalid,
            _ => throw new InvalidDataException(expected)
        };
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
        var root = group.GetProperty("rootUri").GetString()!;
        var catalog = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        var xml = test.GetProperty("instance").GetString()!;
        var scalar = NativeSchemaSession.Create(root, catalog, options);
        using var scalarSession = scalar.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, scalar.Outcome);
        var node = NativeSchemaNodeDataSession.Create(root, catalog, options);
        using var nodeSession = node.Value;
        Assert.Equal(NativeSchemaOutcome.Valid, node.Outcome);
        var scalarResult = scalarSession!.Assess(xml, context);
        using var scalarValue = scalarResult.Value;
        var nodeResult = nodeSession!.Assess(xml, context);
        using var nodeValue = nodeResult.Value;
        Assert.Equal(outcome, scalarResult.Outcome);
        Assert.Equal(outcome, nodeResult.Outcome);
    }
}
