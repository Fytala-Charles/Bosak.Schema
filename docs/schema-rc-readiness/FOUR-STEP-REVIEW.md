# Four-step paths and release readiness

27 December 2026 | [ADR-065](../ADR-065-four-step-paths.md) | [PR #349](https://github.com/Fytala-Charles/Bosak.Schema/pull/349)

**Close the local optimization investigation.** Keep the existing
lease loop, monitor and all six stored-value validations. The owner accepted
ADR-065 on 27 December 2026. Keep signed
[0.56.0-beta.12](BETA12-PUBLICATION.md) as the release baseline.

## Scope of the API decision

At the review checkpoint, main was `2281b241` and the draft was
`57d1b117`. Their source and tests match the cancellation control
`e67dfbc9` and option candidate `cf4fa592` respectively.
The API decision concerns one init-only Boolean on
`NativeSchemaSessionOptions`. It applies per session.

| Behavior | Default and legacy callers | Explicit opt-in |
| --- | --- | --- |
| Maximum child indexes for all five node operations | 3 | 4 |
| Recursive integer choice levels including root | 4 | 5 |
| Total elements including root and bundles | 18 | 18 |
| Typed reads per route in the 69-case comparison | 257 | 318 |
| System.Text.Json output | Original shape | Includes the enabled flag |

The fourth index can also expose existing nodes in other models.
Use compatible configuration readers before enabling it. An older
strict reader rejects the extra property and a permissive reader
can discard it. Existing construction and the three-step default
remain available. See the [package review](path-memory/README.md)
and [consumer tests](four-step-paths/README.md).

The [control](path-cancellation/package-replay.json) and
[candidate](four-step-paths/package-replay.json) agree on the nine
dependency hashes, 13 frozen outputs, capacity hash and comparisons.
The [196-case audit](node-path-opt-in/README.md) retains 122 valid
and 74 invalid results. The sample does not establish full XSD
conformance. Keep the [earlier notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md)
separate. Use the existing XSLT route where native limits exclude
required documents.

## Verification at the review checkpoint

The package comparison reproduced the change from 663 to 666
reflected members. All 98 injected traversal cancellations preserved
the original token and allowed subsequent reads. Legacy, disabled
and enabled clients reproduced the table above. Interleaved sessions,
recovery and nil checks passed. The five retained workload, latency,
read, validation and lease reports were rechecked offline.

Use the [package procedure](path-memory/README.md#reproduction) and
[client commands](four-step-paths/README.md#qualification) for fresh
compatibility checks. Recompute the local reports from the repository
root with Python 3.10 or later.

```powershell
$base = "docs/schema-rc-readiness"
foreach ($script in @("path-workloads/verify.py", "path-latency/measure.py",
    "path-reads/measure.py", "path-stages/measure.py", "path-lease-loop/compare.py")) {
    python -B "$base/$script"
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
```

## Why the performance investigation is closed

| Evidence | Decision |
| --- | --- |
| [Default workloads](path-workloads/README.md) | Five local workloads and eight price pairs passed their observation limits. These limits apply only to those examples. |
| [Matched latency](path-latency/README.md) | Four-step medians were about 994 ms per document with 14 checked integer reads. Three-step medians were also near one second. Budget for the fields actually required. |
| [Repeated reads and thread samples](path-reads/README.md) | An immediate repeat still took about 51 ms per integer. Four separate single-session runs recorded zero monitor contentions. Keep the monitor. |
| [Validation timings](path-stages/README.md) and [ownership guards](../native-guard-study/README.md) | The six sites together took about 68% of first-read and 96% of repeat-read time. Every one of the 54 ownership inquiries could prevent delivery. Preserve their order. |
| [Two-member lease experiment](path-lease-loop/README.md) | Four of eight median comparisons changed direction when process order reversed. All 1,408 callback controls passed, but the specialization had no consistent benefit. |
| [Memory observations](path-memory/README.md) | The default live-memory medians matched the control with eight open documents. Forced collections and short sequential runs leave production retention and concurrency open. |

The runtime experiments used temporary builds. No performance change
from them is part of the candidate. Reopen optimization work when a
representative workload misses an agreed budget or a new correctness
issue requires investigation.

## Production qualification still needed

The [local workload run](deployment-run/README.md) missed four-worker
typed latency limits. Use the [provisional profile](deployment-profile/README.md)
as the starting point for deployment review.
Record these inputs with the deployment owner before interpreting
production measurements. The repository has no agreed values for them.

| Input | What to record |
| --- | --- |
| Workload | Required price fields, recursive inputs, distribution of document bytes, width, depth, field reads and repeats, and required fallback behavior |
| Deployment | Hardware, OS, .NET version, GC mode, session concurrency and simultaneous live documents |
| Traffic | Request rate, burst pattern, warmup and sustained duration |
| Latency | Timed operation boundaries, required percentile, deadline and allowed failure rate |
| Memory | Process or container limit, measurement method and acceptable retained growth over the run |

Use the exact candidate package and record its digest. Check results,
cancellation, recovery and disposal under the agreed workload. Report
latency distributions, throughput, peak memory and retained growth
against the agreed limits. Preserve a separate release decision after
reviewing those results. API acceptance alone does not promote an RC.
