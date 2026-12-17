// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Replays frozen catalog cases and records the first native refusal for each group.
// SPECIAL NOTES        : Local diagnostic compiled under the existing test friend assembly name.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Text.Json;
using Bosak.Schema;

try
{
    using var request = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), 0);
    var rows = new List<object>();
    var reasons = new List<object>();
    foreach (var group in request.RootElement.EnumerateArray())
    {
        var id = group.GetProperty("id").GetString();
        var root = group.GetProperty("rootUri").GetString()!;
        var catalog = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        if (group.TryGetProperty("rootOnly", out var direct) && direct.GetBoolean())
            throw new InvalidOperationException("Unexpected root-only input");
        var scalar = NativeSchemaSession.Create(root, catalog, options);
        var node = NativeSchemaNodeDataSession.Create(root, catalog, options);
        using var s = scalar.Value;
        using var n = node.Value;
        if (scalar.Outcome != node.Outcome) throw new InvalidOperationException(id);
        if (s == null || n == null)
        {
            var a = NativeDecimalSchema.AssembleCatalog(root, catalog, default);
            var c = a.Value == null ? null : NativeDecimalSchema.Compile(a.Value.Text,
                options.NumericLimits, default, options.MaxStringCharacters, a.Value.SimpleTypeNamespaces,
                a.Value.ChameleonOrigins, a.Value.RedefinedComplexBase);
            if ((c?.Outcome ?? a.Outcome) != NativeOutcome.Unsupported)
                throw new InvalidOperationException(id);
            reasons.Add(new { id, stage = c == null ? "assembly" : "compile",
                reason = (c?.UnsupportedReason ?? a.UnsupportedReason).ToString(),
                message = c?.Diagnostic ?? a.Diagnostic });
        }
        foreach (var test in group.GetProperty("cases").EnumerateArray())
        {
            var caseId = test.GetProperty("id").GetString();
            var xml = test.GetProperty("instance").GetString()!;
            var expected = test.GetProperty("expected").GetString();
            var sa = s?.Assess(xml, context);
            var na = n?.Assess(xml, context);
            using var sv = sa?.Value;
            using var nv = na?.Value;
            rows.Add(new { id, caseId, expected, scalarCompile = scalar.Outcome.ToString(),
                nodeCompile = node.Outcome.ToString(), scalarAssessment = sa?.Outcome.ToString(),
                nodeAssessment = na?.Outcome.ToString() });
        }
    }
    File.WriteAllText(args[1], JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true }));
    File.WriteAllText(args[2], JsonSerializer.Serialize(reasons));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
