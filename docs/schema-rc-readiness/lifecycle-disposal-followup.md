# Open follow-up on disposal synchronization

22 December 2026. Track independently of the schema alternative review.

[Attempt one](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/50998008645/attempts/1)
at f93eff9e9e7c68fc5e200e3f7e347428c49476bf failed in
[Dispose_WaitsAndRevokes](../../tests/Bosak.Schema.Tests/NativeNodeDataLifecycleTests.cs#L45)
with wholeSession true. After about 20 seconds the assertion at line 51
observed the disposal task winning the race with a 100 ms delay.
Both parameter values passed ten consecutive local runs. The
[unchanged retry](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/50998008645/attempts/2)
passed. The cause remains unresolved.

The admitted worker waits up to 20 seconds for release. If that wait
expires before the observer resumes, disposal may complete after the
worker exits. The failed assertion alone cannot distinguish that sequence
from disposal completing during admitted work.

## Recurrence on 23 December 2026

[Run 51282240754, attempt one](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51282240754/attempts/1)
at 5af784320b43c36cc7b5bdd8d926a83293e7c4d2 failed the same whole-session
assertion after 20 seconds. The other 2,483 internal tests and all
33,180 consumer tests passed. The [unchanged retry](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51282240754/attempts/2)
uses the same source. Neither run contains the new diagnostics.

The test-only follow-up on main at 8fbed84ac5e4c3d88c2ed93aabcc215cafcf5a30
adds Stopwatch timestamps to [the test](../../tests/Bosak.Schema.Tests/NativeNodeDataLifecycleTests.cs).
After signaling release, the observer joins both workers and reports
their statuses and exceptions alongside any observer failure. Both
parameter values passed ten consecutive local runs.

The timestamps mark admission, the point before calling Dispose,
the release signal, the admitted callback's exit and the end of the
disposal attempt. They share one clock. The release tick precedes Set
and callback exit precedes gate cleanup. A missing event has value -1.
On another failure, inspect the worker timeout and both statuses
before inferring a product defect. The cause remains unresolved.
The 20-second waits, 100 ms observation and revocation checks remain.

To repeat after a Release build, run both cases with the existing limits.

```powershell
foreach ($iteration in 1..10) {
    dotnet test tests/Bosak.Schema.Tests -c Release --no-build --filter FullyQualifiedName~NativeNodeDataLifecycleTests.Dispose_WaitsAndRevokes
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
```

## Timed observation on 26 December 2026

[Run 51892842243, attempt one](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51892842243/attempts/1)
at 04a3734e197d1f098bc0027da5778f47b8fd2f6a failed for the
whole-session case. The stopwatch recorded 10,000,000 ticks per second.

| Event | Ticks |
| --- | ---: |
| Admission | 228657 |
| Disposal start | 759321 |
| Worker exit after timeout | 200407549 |
| Disposal end | 200409214 |
| Observer release | 201077256 |

The admitted worker timed out before the observer signaled release.
Disposal finished after the callback exited. These timings do not
identify why the asynchronous delay lost the race, or establish what
happened in the two earlier runs.

The observer now waits up to 100 ms for a completion event set by the
dedicated disposal worker. Release remains in the observer's finally
block and no longer depends on scheduling a timer continuation. The
20-second barriers, worker joins, diagnostic timestamps, and revocation
assertions remain in place. Production code is unchanged. Both cases
passed ten consecutive local runs. The Release suite passed 2,536
internal and 33,256 public consumer tests on this branch.
