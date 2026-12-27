# Memory observations for ADR-065

27 December 2026. Protocol recorded before measurement. Compare
the isolated cancellation package from e67dfbc9 with the four-step
candidate from cf4fa592. This diagnostic changes no engine behavior
or specification adoption. Use the existing recursive quantity
workload and verify every integer and XML export. Hold eight
18-element documents in one session, then dispose and repeat
three times after warmup. Sample both routes in three fresh processes
per configuration. Record managed memory after full collections and
the process peak working set. No production workload or memory
ceiling has been supplied. These measurements cannot establish one.

## Results

The [initial run](results.json) and [repeat](repeat.json) used .NET
10.0.11 with workstation GC. Each of the 48 processes warmed up with
one batch and measured three more. Both runs had identical medians for
managed bytes above the warm baseline with eight documents open.
Peak values are the largest working sets observed across both runs.
All figures are bytes.

| Package and path | Scalar live | Node live | Scalar peak | Node peak |
| --- | ---: | ---: | ---: | ---: |
| Cancellation control, three steps | 183,288 | 193,952 | 64,696,320 | 65,941,504 |
| Candidate default, three steps | 183,288 | 193,952 | 64,860,160 | 66,039,808 |
| Candidate enabled, three steps | 183,288 | 193,952 | 64,778,240 | 65,994,752 |
| Candidate enabled, four steps | 179,256 | 189,920 | 64,774,144 | 66,035,712 |

After disposal and collection, all 144 measured batches were at or
below their warm managed baseline. One control sample finished 51,000
bytes lower. The four-step case has 14 leaves compared with 15 in the
three-step case. It cannot establish an efficiency gain. The two runs
overlapped briefly. Process peaks include startup and native memory.
Forced collections, sequential access, small documents and short runs
limit what can be inferred about leaks, latency or concurrent workloads.

## API review

The exact candidate retains all 663 reflected members and adds only
the Boolean property and its two accessors. Default JSON is identical.
The candidate reads old settings and preserves enabled round trips.
Legacy strict readers reject enabled settings and permissive readers
lose the flag. Cache and export boundaries matched the
[earlier review](../path-qualification/README.md). Temporary copies
with a changed Schema or Core DLL were rejected before launch.

Keep [ADR-065](../../ADR-065-four-step-paths.md) proposed. For production
acceptance, specify representative input sizes, simultaneously open
documents and sessions, GC mode, sustained load duration, process
memory ceiling and latency target. Repeat on the deployment hardware
with those limits and realistic collection behavior.

## Reproduction

Use the original isolated consumer output directories from the
[cancellation](../path-cancellation/README.md) and
[option](../four-step-paths/README.md) qualifications. The runner
checks Schema and all nine Core DLLs against pinned Git receipts.
Rebuilds with different binary identities require separate evidence.
From the repository root with Python and the .NET 10 SDK, choose a
fresh output filename for each run.

```powershell
$control = "obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release"
$candidate = "obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release"
python -B docs/schema-rc-readiness/path-memory/api.py $control $candidate
python -B docs/schema-rc-readiness/path-memory/measure.py $control $candidate obj/memory-new.json
```
