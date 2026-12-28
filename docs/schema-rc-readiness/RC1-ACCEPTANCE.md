# RC1 acceptance criteria

The owner accepted these criteria on 28 December 2026 for the bounded
Bosak.Schema 0.57 development line. Begin RC1 preparation and freeze
features. Limit changes to defect fixes, compatibility, documentation
and release verification. Keep [signed beta.12](BETA12-PUBLICATION.md)
as the published baseline. Tagging, publication and GA each require
a separate decision.

## How to interpret the benchmarks

The owner reports that other VS Code tests, including PRIME testing
with Ollama and models running in Docker, shared the benchmark machine.
Results fluctuated. We did not record competing load for each interval,
so we cannot attribute a particular slowdown to another process.

* The [initial run](deployment-run/README.md) missed five four-worker
  typed latency limits. Its two-hour soak stayed within memory limits.
* Both CPU sets met the provisional limits in the
  [placement repeat](deployment-placement/README.md). The original
  placement was faster in that repeat.
* At [four scheduled requests per second](deployment-arrivals/README.md),
  price p95 including queue time was 546 ms with two workers and
  144 ms with four. Both workers were busy at arrival for all 2,302
  prices exceeding 250 ms. This fixed rate was an experiment.

Retain the misses and the original limits. CI replays the saved data
and checks its integrity. Fluctuating absolute latency alone does not
block RC1. Investigate reproducible regressions, hangs, incorrect
results and resource failures before promotion. No isolated benchmark,
vendor comparison or production capacity claim is required for RC1.
Use the [deployment checklist](FOUR-STEP-REVIEW.md#production-qualification-still-needed)
before offering sizing or latency guarantees.

## Required RC1 review

Record the frozen main revision, clean build, SDK, package version,
archive digest and dependency identities. Keep the final evidence tied
to that revision and package. Repeat affected checks if either changes.

| Gate | Evidence required before approval |
| --- | --- |
| Source and CI | Green Release build, full source regression, documentation checks and hosted checks on the frozen revision. Reconcile test names and counts against the reviewed baseline. |
| Conformance | Replay the frozen samples and [196-case audit](audit-97/README.md). Explain each change and retain known discrepancies and Unsupported verdicts. Preserve the documented scope of XSD support. |
| API and consumers | Compare against signed beta.12 and review all differences. Verify old clients, default serialization and [ADR-065](../ADR-065-four-step-paths.md), including rejection of the enabled flag by older strict readers. |
| Lifetime and memory | Exercise cancellation, recovery, disposal and concurrent sessions with the candidate. Check retention and peak memory under sustained use. Investigate leaks, safety stops and timeouts. |
| Package | Verify dependency and assembly identities and run public consumer tests using the exact package. Match public source cases without adding overlapping totals. Review release notes and known limits. |
| Release controls | Review the release workflow and verifier together. Update pinned source, version and case counts for the reviewed candidate in a separate change. Exercise refusal controls and prepare with publication disabled. Verify the hosted artifact independently before publication approval. |

## Decision status

Preparation is approved. Final package qualification and promotion
remain open. The workflow and verifier at the decision point target
beta.12. A green build of the evidence PR cannot qualify an RC package.
After publication, evaluate the signed candidate in Bosak integrations
and review outstanding defects and deployment evidence before deciding GA.
