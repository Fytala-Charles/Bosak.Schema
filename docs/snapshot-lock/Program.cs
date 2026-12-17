// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Measures snapshot checks and verifies coordinated closure and lease release.
// SPECIAL NOTES        : Diagnostic consumer compiled against a temporary Core build.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Bosak.XPath.Core.Xdm;

internal static class Program
{
    private static void Require(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Lifetime invariant failed");
    }

    private static void Closed(QuerySnapshotLifetime lifetime)
    {
        try { lifetime.Check(); }
        catch (ObjectDisposedException) { return; }
        throw new InvalidOperationException("Closed lifetime accepted");
    }

    private static void Verify()
    {
        int released = 0;
        var owner = new QuerySnapshotLifetime(() => Interlocked.Increment(ref released));
        using var started = new ManualResetEventSlim();
        Task close;
        using var active = owner.Enter();
        var read = owner.EnterRead();
        var idle = owner.WaitForIdleAsync();
        var drain = owner.DrainAsync();
        lock (owner.SyncRoot)
        {
            owner.Check();
            close = Task.Run(() => { started.Set(); owner.Dispose(); });
            Require(started.Wait(TimeSpan.FromSeconds(5)));
            Require(!close.Wait(30));
            owner.Check();
        }
        Require(close.Wait(TimeSpan.FromSeconds(5)));
        Closed(owner);
        active.Dispose();
        active.Dispose();
        Require(!idle.IsCompleted && !drain.IsCompleted && released == 0);
        read.Dispose();
        read.Dispose();
        owner.Dispose();
        Require(idle.IsCompletedSuccessfully && drain.IsCompletedSuccessfully && released == 1);

        var fault = new InvalidOperationException("release");
        var failing = new QuerySnapshotLifetime(() => throw fault);
        var completion = failing.DrainAsync();
        try { failing.Dispose(); throw new Exception("Release failure lost"); }
        catch (InvalidOperationException e) when (ReferenceEquals(e, fault)) { }
        Require(ReferenceEquals(completion.Exception?.InnerException, fault));
        Closed(failing);
    }

    private static int Main(string[] args)
    {
        try
        {
            Verify();
            using var lifetime = new QuerySnapshotLifetime(() => { });
            using var lease = lifetime.Enter();
            var hash = Convert.ToHexStringLower(SHA256.HashData(
                File.ReadAllBytes(typeof(QuerySnapshotLifetime).Assembly.Location)));
            Require(hash == args[0]);
            const int iterations = 1_000_000;
            var samples = new List<object>();
            for (int k = -3; k < 11; k++)
            {
                long before = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                for (int i = 0; i < iterations; i++) lifetime.Check();
                long ticks = Stopwatch.GetTimestamp() - start;
                long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                if (k >= 0) samples.Add(new { ticks, bytes });
            }
            Console.WriteLine(JsonSerializer.Serialize(new { hash, iterations, frequency = Stopwatch.Frequency, samples }));
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
