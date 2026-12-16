// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 December 2026
// PURPOSE              : Checks frozen XSD 1.1 samples through both public assessment sessions.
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
//                      | Charles Korthout | 0.2   | 15-12-2026     | Retain all 43 original Delivery 49 cases and pin both inputs.                            |
//                      | Charles Korthout | 0.3   | 15-12-2026     | Pin both Follow-up 61 inputs and require all 37 original verdicts.                        |
//                      | Charles Korthout | 0.4   | 15-12-2026     | Pin Follow-up 73 inputs and replay all 36 instances at both recorded dates.              |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Protects three frozen samples against regressions in either facade.</summary>
public sealed class BroaderSampleTests
{
    private static byte[] Read(string name, string folder = "BroaderGate") =>
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", folder, name));

    private static readonly JsonElement Request =
        JsonSerializer.Deserialize<JsonElement>(Read("BROADER-GATE-REQUEST.json"));

    /// <summary>Enumerates the case IDs from the independently pinned selection.</summary>
    public static IEnumerable<object[]> Cases => ManifestCases(Read("BETA11-BROADER-SAMPLE-MANIFEST.json"));

    private static IEnumerable<object[]> ManifestCases(byte[] manifest) =>
        JsonSerializer.Deserialize<JsonElement>(manifest)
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
        CheckIds(Request, Cases, 24, 35);
    }

    private static void CheckIds(JsonElement request, IEnumerable<object[]> cases, int groups, int count)
    {
        Assert.Equal(groups, request.GetArrayLength());
        var ids = cases.Select(row => (string)row[0]).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(count, ids.Distinct().Count());
        Assert.Equal(ids, request.EnumerateArray().SelectMany(group => group.GetProperty("cases").EnumerateArray())
            .Select(c => c.GetProperty("id").GetString()!).Order(StringComparer.Ordinal));
    }


    private static readonly JsonElement DeliveryRequest =
        JsonSerializer.Deserialize<JsonElement>(Read("DELIVERY49-REQUEST.json", "SequenceBudgets"));

    /// <summary>Enumerates the original Delivery 49 cases and expected outcomes.</summary>
    public static IEnumerable<object[]> DeliveryCases =>
        ManifestCases(Read("DELIVERY49-MANIFEST.json", "SequenceBudgets"));

    /// <summary>Checks the full original Delivery 49 selection and catalog bytes.</summary>
    [Fact]
    public void FrozenDeliveryInputs()
    {
        Assert.Equal("2A3839E33D1BF0B66D145505432DE8F37CABA488C65B237B225B900B03D4C986",
            Convert.ToHexString(SHA256.HashData(Read("DELIVERY49-REQUEST.json", "SequenceBudgets"))));
        Assert.Equal("300556F35F787D4313DCEA7BD64D7A3143A510E7C42EF9FCBC4ECA4EAD36CD6B",
            Convert.ToHexString(SHA256.HashData(Read("DELIVERY49-MANIFEST.json", "SequenceBudgets"))));
        CheckIds(DeliveryRequest, DeliveryCases, 30, 43);
    }

    /// <summary>Requires successful compilation and the original W3C validity in both sessions.</summary>
    /// <param name="id">Original case identifier.</param>
    /// <param name="expected">Validity from the selection manifest.</param>
    [Theory]
    [MemberData(nameof(Cases))]
    public void BothSessions(string id, string expected) => Assess(Request, id, expected);

    /// <summary>Requires successful compilation and the original W3C validity in both sessions.</summary>
    /// <param name="id">Original case identifier.</param>
    /// <param name="expected">Validity from the selection manifest.</param>
    [Theory]
    [MemberData(nameof(DeliveryCases))]
    public void DeliveryBothSessions(string id, string expected) => Assess(DeliveryRequest, id, expected);

    private static readonly JsonElement FollowUpRequest =
        JsonSerializer.Deserialize<JsonElement>(Read("FOLLOWUP61-REQUEST.json", "SequenceBudgets"));

    /// <summary>Enumerates the original Follow-up 61 cases and expected outcomes.</summary>
    public static IEnumerable<object[]> FollowUpCases =>
        ManifestCases(Read("FOLLOWUP61-MANIFEST.json", "SequenceBudgets"));

    /// <summary>Checks the full original Follow-up 61 selection and catalog bytes.</summary>
    [Fact]
    public void FrozenFollowUpInputs()
    {
        Assert.Equal("605F33EE591F3E11C47F13A4DC372135FE6537849584B55B2AC0375B74B4C561",
            Convert.ToHexString(SHA256.HashData(Read("FOLLOWUP61-REQUEST.json", "SequenceBudgets"))));
        Assert.Equal("570AFDF57F0947BFBC844859B032FE16F97898C799E900B39C03DF63FC2D0464",
            Convert.ToHexString(SHA256.HashData(Read("FOLLOWUP61-MANIFEST.json", "SequenceBudgets"))));
        CheckIds(FollowUpRequest, FollowUpCases, 28, 37);
    }

    /// <summary>Requires successful compilation and the original W3C validity in both sessions.</summary>
    /// <param name="id">Original case identifier.</param>
    /// <param name="expected">Validity from the selection manifest.</param>
    [Theory]
    [MemberData(nameof(FollowUpCases))]
    public void FollowUpBothSessions(string id, string expected) => Assess(FollowUpRequest, id, expected);

    private static readonly JsonElement ReviewRequest =
        JsonSerializer.Deserialize<JsonElement>(Read("FOLLOWUP73-REQUEST.json", "SequenceBudgets"));

    /// <summary>Enumerates the original Follow-up 73 instances and expected outcomes.</summary>
    public static IEnumerable<object[]> ReviewCases =>
        ManifestCases(Read("FOLLOWUP73-MANIFEST.json", "SequenceBudgets"));

    /// <summary>Checks the full Follow-up 73 selection and closed catalogs.</summary>
    [Fact]
    public void FrozenReviewInputs()
    {
        Assert.Equal("1B81A515D779F7F1D5DE10467DBA4D264C5D33E4F843251275288BC9B83EEE81",
            Convert.ToHexString(SHA256.HashData(Read("FOLLOWUP73-REQUEST.json", "SequenceBudgets"))));
        Assert.Equal("6116DD01E288B056EBBF65C574BEB99660672B0A1C362A0E6D84DFD528F96FDB",
            Convert.ToHexString(SHA256.HashData(Read("FOLLOWUP73-MANIFEST.json", "SequenceBudgets"))));
        CheckIds(ReviewRequest, ReviewCases, 30, 36);
    }

    /// <summary>Requires the W3C verdict at the fixed 2001 date and preserves the historical epoch replay.</summary>
    /// <param name="id">Original case identifier.</param>
    /// <param name="expected">Unmodified validity from the selection manifest.</param>
    [Theory]
    [MemberData(nameof(ReviewCases))]
    public void ReviewBothSessions(string id, string expected)
    {
        Assess(ReviewRequest, id, expected, new DateTimeOffset(2001, 1, 1, 0, 0, 0, TimeSpan.Zero));
        // current-date() le @date holds at the epoch for the supplied date of 12 December 2000.
        var epochOutcome = id == "assertion/d4_3_15ii11/d4_3_15ii11i" ? NativeSchemaOutcome.Valid : (NativeSchemaOutcome?)null;
        Assess(ReviewRequest, id, expected, DateTimeOffset.UnixEpoch, epochOutcome);
    }

    private static void Assess(JsonElement request, string id, string expected,
        DateTimeOffset? instant = null, NativeSchemaOutcome? contextOutcome = null)
    {
        var (group, test) = request.EnumerateArray()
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
        var context = new NativeSchemaAssessmentContext(instant ?? DateTimeOffset.UnixEpoch, 0);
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
        Assert.Equal(contextOutcome ?? outcome, scalarResult.Outcome);
        Assert.Equal(contextOutcome ?? outcome, nodeResult.Outcome);
    }
}
