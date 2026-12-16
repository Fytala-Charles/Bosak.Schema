// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Measures allocation and residency over compilation, validation and disposal.
// SPECIAL NOTES        : Diagnostic workload tool; local measurements do not establish beta or performance acceptance.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 16-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Diagnostics;
using System.Runtime;
using System.Text.Json;
using Bosak.Schema;

try
{
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), 0);
    using var input = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var groups = input.RootElement.EnumerateArray().Select(group => (
        Root: group.GetProperty("rootUri").GetString()!,
        Catalog: group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!,
        Cases: group.GetProperty("cases").EnumerateArray().Select(test => (
            Xml: test.GetProperty("instance").GetString()!,
            Expected: Enum.Parse<NativeSchemaOutcome>(test.GetProperty("expected").GetString()!, true))).ToArray()
    )).ToArray();
    var sessions = new List<(NativeSchemaSession Scalar, NativeSchemaNodeDataSession Nodes)>();
    var retained = new List<NativeSchemaNodeDataDocument>();
    var samples = new List<object>();
    using var process = Process.GetCurrentProcess();
    void Measure(string stage, Action work)
    {
        var before = GC.GetTotalAllocatedBytes(true);
        var start = Stopwatch.GetTimestamp();
        work();
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        var allocated = GC.GetTotalAllocatedBytes(true) - before;
        var live = GC.GetTotalMemory(true);
        process.Refresh();
        samples.Add(new { stage, elapsed, allocated, live, committed = GC.GetGCMemoryInfo().TotalCommittedBytes,
            working = process.WorkingSet64, peak = process.PeakWorkingSet64, privateBytes = process.PrivateMemorySize64,
            jitBytes = JitInfo.GetCompiledILBytes(), jitMethods = JitInfo.GetCompiledMethodCount(),
            documents = retained.Count, pairs = sessions.Count });
    }
    void Compile()
    {
        foreach (var group in groups)
        {
            var scalar = NativeSchemaSession.Create(group.Root, group.Catalog, options);
            var nodes = NativeSchemaNodeDataSession.Create(group.Root, group.Catalog, options);
            if (scalar.Outcome != NativeSchemaOutcome.Valid || nodes.Outcome != NativeSchemaOutcome.Valid)
                throw new InvalidOperationException("Unexpected compilation result.");
            sessions.Add((scalar.Value!, nodes.Value!));
        }
    }
    void Release()
    {
        foreach (var pair in sessions) { pair.Scalar.Dispose(); pair.Nodes.Dispose(); }
        sessions.Clear();
    }
    void Assess(bool hold)
    {
        for (var i = 0; i < groups.Length; i++)
        foreach (var test in groups[i].Cases)
        {
            var scalar = sessions[i].Scalar.Assess(test.Xml, context);
            using var document = scalar.Value;
            var nodes = sessions[i].Nodes.Assess(test.Xml, context);
            if (scalar.Outcome != test.Expected || nodes.Outcome != test.Expected)
                throw new InvalidOperationException("Unexpected assessment result.");
            if (hold && nodes.Value is { } tree) retained.Add(tree);
            else nodes.Value?.Dispose();
        }
    }

    Measure("baseline", () => { });
    Measure("compile", Compile);
    Measure("first", () => Assess(false));
    Measure("reuse20", () => { for (var i = 0; i < 20; i++) Assess(false); });
    Measure("retain", () => Assess(true));
    Measure("dispose", () =>
    {
        foreach (var doc in retained) doc.Dispose();
        retained.Clear();
        Release();
    });
    Measure("recompile20", () => { for (var i = 0; i < 20; i++) { Compile(); Release(); } });
    Measure("recompile40", () => { for (var i = 0; i < 20; i++) { Compile(); Release(); } });
    GC.KeepAlive(groups);
    Console.WriteLine(JsonSerializer.Serialize(samples));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
