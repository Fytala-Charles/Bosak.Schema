// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 November 2026
// PURPOSE              : Checks the owned node-data gate, revocation and disposal sequencing.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 20-11-2026     | Use dedicated workers for blocking lifecycle barriers to avoid pool scheduling contention |
//                      | Charles Korthout | 0.3   | 23-12-2026     | Report monotonic disposal timing and both worker outcomes on failure.                    |
//                      | Charles Korthout | 0.4   | 26-12-2026     | Observe disposal completion directly before releasing admitted work.                     |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Diagnostics;
using System.Reflection;
using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks synchronous admission and disposal of the actual owned facade.</summary>
public sealed class NativeNodeDataLifecycleTests
{
    private const string Schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='r'><xs:complexType><xs:sequence><xs:element name='v' type='xs:decimal'/></xs:sequence></xs:complexType></xs:element></xs:schema>";
    private static NativeSchemaNodeDataSession Open()=>NativeSchemaNodeDataSession.Create(Schema,new(256,256,1024,65536,1,32,1,256,256)).Value!;
    private static NativeSchemaAssessmentContext Context=>new(DateTimeOffset.UnixEpoch,0);
    private static NativeNodeDataCore Core(NativeSchemaNodeDataSession session)=>(NativeNodeDataCore)typeof(NativeSchemaNodeDataSession).GetField("core",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(session)!;
    /// <summary>Reentrant and overlapping operations are refused, then the facade recovers.</summary>
    [Fact]
    public async Task Gate_RejectsOverlapAndRecovers()
    {
        using var session=Open();using var doc=session.Assess("<r><v>1</v></r>",Context).Value!;var core=Core(session);
        core.Work(()=>{Assert.Throws<NotSupportedException>(()=>doc.ReadElement([0]));return 0;},default);
        using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();
        var admitted=NativeLifecycleWorker.Start(()=>core.Work(()=>{entered.Set();Assert.True(release.Wait(TimeSpan.FromSeconds(20)));return 0;},default));
        try{Assert.True(entered.Wait(TimeSpan.FromSeconds(20)));Assert.Throws<NotSupportedException>(()=>doc.ReadElement([0]));Assert.Throws<NotSupportedException>(()=>session.Assess("<r><v>1</v></r>",Context));}finally{release.Set();}
        await admitted;Assert.Equal("1",doc.ReadElement([0]).DecimalValue.ToInvariantString(256));
    }
    /// <summary>Disposal waits for admitted work and revokes document or session membership.</summary>
    /// <param name="wholeSession">Selects session-wide revocation instead of document revocation.</param>
    [Theory][InlineData(false)][InlineData(true)]
    public async Task Dispose_WaitsAndRevokes(bool wholeSession)
    {
        using var session = Open();
        using var doc = session.Assess("<r><v>1</v></r>", Context).Value!;
        var core = Core(session);
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        using var disposing = new ManualResetEventSlim();
        using var disposed = new ManualResetEventSlim();
        var timeout = TimeSpan.FromSeconds(20);
        var clock = Stopwatch.StartNew();
        long admission = -1, start = -1, signal = -1, exit = -1, completion = -1;
        var admitted = NativeLifecycleWorker.Start(() => core.Work(() =>
        {
            admission = clock.ElapsedTicks;
            entered.Set();
            try
            {
                Assert.True(release.Wait(timeout), "Admitted work timed out waiting for release.");
                return 0;
            }
            finally
            {
                exit = clock.ElapsedTicks;
            }
        }, default));
        Task? disposal = null;
        Exception? observer = null;
        try
        {
            Assert.True(entered.Wait(timeout), "Worker did not enter.");
            disposal = NativeLifecycleWorker.Start(() =>
            {
                start = clock.ElapsedTicks;
                disposing.Set();
                try
                {
                    if (wholeSession) session.Dispose();
                    else doc.Dispose();
                }
                finally
                {
                    completion = clock.ElapsedTicks;
                    disposed.Set();
                }
            });
            Assert.True(disposing.Wait(timeout), "Disposal did not start.");
            // Release must not depend on a timer continuation getting scheduled before the worker timeout.
            Assert.False(disposed.Wait(TimeSpan.FromMilliseconds(100)), "Disposal finished during admitted work.");
        }
        catch (Exception error)
        {
            observer = error;
        }
        finally
        {
            signal = clock.ElapsedTicks;
            release.Set();
        }

        // Join both tasks before reading timestamps or disposing the barriers.
        var workers = Task.WhenAll(admitted, disposal ?? Task.CompletedTask);
        var workerError = await Record.ExceptionAsync(() => workers);
        if (observer is not null || workerError is not null)
        {
            var errors = new List<Exception>();
            if (observer is not null) errors.Add(observer);
            if (workers.Exception is { } failures) errors.AddRange(failures.InnerExceptions);
            else if (workerError is not null) errors.Add(workerError);
            throw new AggregateException(
                $"Stopwatch ticks ({Stopwatch.Frequency}/s, -1 if absent) admission={admission}, " +
                $"disposeStart={start}, release={signal}, callbackExit={exit}, disposeEnd={completion}, " +
                $"worker={admitted.Status}, disposal={disposal?.Status.ToString() ?? "not started"}", errors);
        }

        Assert.Throws<ObjectDisposedException>(() => doc.ReadElement([0]));
        if (!wholeSession)
        {
            using var next = session.Assess("<r><v>2</v></r>", Context).Value!;
            Assert.Equal("2", next.ReadElement([0]).DecimalValue.ToInvariantString(256));
        }
    }
}
