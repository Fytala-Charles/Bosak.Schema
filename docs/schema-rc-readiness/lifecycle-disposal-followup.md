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

On recurrence, capture monotonic timestamps for worker admission, disposal
start, release, worker exit and disposal completion. Capture both task
outcomes even when the observer assertion fails. Preserve the timeout and
the requirement that disposal wait for admitted work and revoke later reads.

To repeat after a Release build, run both cases with the existing limits.

```powershell
foreach ($iteration in 1..10) {
    dotnet test tests/Bosak.Schema.Tests -c Release --no-build --filter FullyQualifiedName~NativeNodeDataLifecycleTests.Dispose_WaitsAndRevokes
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
```
