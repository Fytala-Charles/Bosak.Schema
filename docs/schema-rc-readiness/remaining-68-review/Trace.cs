// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Record the first native profile exception during isolated scalar compilation.
// SPECIAL NOTES        : Diagnostic only. Runs against the pinned local package assembly.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Bosak.Schema;

// Trace only the diagnostic process. Public outcomes remain authoritative.
try
{
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    using var input = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var report = new List<object>();
    foreach (var group in input.RootElement.EnumerateArray())
    {
        var id = group.GetProperty("id").GetString();
        var uri = group.GetProperty("rootUri").GetString()!;
        var documents = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        string? reason = null;
        string? phase = null;
        void Observe(object? sender, FirstChanceExceptionEventArgs eventArgs)
        {
            if (reason != null || eventArgs.Exception.GetType().Name != "NativeProfileException") return;
            reason = eventArgs.Exception.Message;
            phase = new StackTrace().GetFrames().Any(frame =>
                frame.GetMethod()?.Name.Contains("AssembleCatalogCore", StringComparison.Ordinal) == true)
                ? "assembly" : "compilation";
        }

        AppDomain.CurrentDomain.FirstChanceException += Observe;
        try
        {
            var result = NativeSchemaSession.Create(uri, documents, options);
            using var session = result.Value;
            report.Add(new { id, outcome = result.Outcome.ToString(), phase, reason });
        }
        finally
        {
            AppDomain.CurrentDomain.FirstChanceException -= Observe;
        }
    }
    File.WriteAllBytes(args[1], JsonSerializer.SerializeToUtf8Bytes(report));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
