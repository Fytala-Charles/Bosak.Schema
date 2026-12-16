# Compiler memory review

Recorded before production edits on 16 December 2026 against `6219a44e48ff5279fec3a14b07264f39fb42d3fa`. Limit this change to initialization of existing expression matchers. Retain all original patterns, flags, capacities, bindings, comparison behavior and refusal categories. A literal precheck may only reject text that cannot satisfy the existing pattern.

The scope remains [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.11 to 3.13 and [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 4.3.15. No grammar expansion or semantic adoption. Retain earlier feature-specific decisions and exclusions.

## Findings

The initial allocation increase is largely avoidable. The prior branch eagerly constructed specialized regular expressions during type initialization. An isolated experiment deferred eight expressions on the shared compiler and reduced live managed memory after compiling a trivial string element from 7.6 to 1.75 MiB. On the shared 61 cases the same experiment left 14.88 MiB live. The final change defers 13 expressions and avoids initializing three recognizers when a required literal is absent. The pattern text and non-backtracking options are unchanged. Thread-safe lazy initialization shares one matcher per pattern. The cost of constructing a required matcher moves to its first use.

[Local .98 qualification](QUALIFICATION.json) retained every previous test and added a parallel date-assertion test across both public sessions. The Release build passed 2,426 internal and 32,377 public tests. The isolated package passed the same 32,377 public tests. The [API comparison](API.json) retained 55 types and 663 members against signed beta.11. The .98 version is a local override for testing before commit. Hosted preparation must use the final source revision.

The [independent review, regressions and diagnostic replays](REPLAY.json) preserved all previous verdicts, including explicit refusals. The [published cohorts](COHORTS.json) retained 79/79 and 747/748 matches. The previously documented notation discrepancy remains. No new XSD support is claimed.

## Memory and timing

[Managed measurements](MEMORY.json) show median MiB after a forced collection at each stage across three fresh processes per build. Each process created a scalar session and a node-data session per catalog. The shared input has 58 catalogs and 61 instances. The simple input has one string element. The three lanes are signed beta.11, the reviewed .97 rebuild and local .98.

| Stage | beta.11 | .97 | .98 |
|---|---:|---:|---:|
| Simple input after compilation | 1.77 | 7.58 | 1.77 |
| Shared input after compilation | 8.99 | 19.35 | 9.03 |
| After first validation | 9.59 | 19.95 | 9.63 |
| After 20 more validations per instance | 9.59 | 19.95 | 9.63 |
| Retaining 38 valid node-data documents | 9.77 | 20.13 | 9.81 |
| After disposal | 6.65 | 16.98 | 6.66 |
| After 40 additional compile and dispose cycles | 6.65 | 17.00 | 6.66 |

Total managed allocation during shared compilation fell from 43.56 to 25.48 MiB. Allocation across 20 validation passes stayed at 80.03 MiB. This isolates an improvement in initialization. A workload that exercises every specialized expression can still pay the full cost.

[Whole-process comparison](TIMING.json) repeated the [audit](../README.md) with the same shared cases and public consumer, including startup, compilation and serialization. Each process was sampled at approximately 20 ms intervals. We discarded round zero and balanced launch order over six measured rounds. All outputs were checked. Compare builds within this run because the machine load varied between experiments.

| Median | beta.11 | .97 | .98 |
|---|---:|---:|---:|
| One pass, peak working set | 68.6 MiB | 85.6 MiB | 70.4 MiB |
| Twenty copies, peak working set | 83.2 MiB | 102.1 MiB | 87.5 MiB |
| One pass, wall time | 442 ms | 572.5 ms | 491.5 ms |
| Twenty copies, wall time | 1,277 ms | 1,479.5 ms | 1,411 ms |

The remaining working-set difference against beta.11 is about 3% and 5%. Median elapsed time remains about 11% and 10% higher. This limited workload establishes no production performance guarantee. Measure representative XSLT catalog imports and long-lived node data before an RC.

## Reproduction

Use the [audit replay instructions](../REPLAY.md) and pin each assembly by its recorded digest. To regenerate the shared request, keep the 61 matched beta.11 case IDs in source order from the audit request and drop empty groups. For the larger input concatenate that group array 20 times. Serialize with Python json.dumps using indent=2 and a final LF. Check the hashes in TIMING.json. The simple input is [trivial.json](trivial.json).

Build [the diagnostic](Program.cs) against the beta.11 directory. Put the same Profile.dll alongside the audit consumer in each isolated directory. Run from each directory with the corresponding shared or simple JSON file. The diagnostic checks every outcome and exits nonzero on errors. Keep elapsed measurements from this forced-collection diagnostic separate from the public consumer timings.

```powershell
dotnet build Profile.csproj -c Release -p:ProfileAssemblies=$absoluteBeta11Directory
dotnet exec --depsfile Compare.deps.json --runtimeconfig Compare.runtimeconfig.json Profile.dll $absoluteRequestPath
```

## Review and disposition

Reviewed the branch inventory and concentrated on nested admission, extension registration, date binding, identity path validation and repeated row budgets. The local qualification supports moving to a reviewed beta. The remaining coverage limits and the outstanding consumer and hosted release checks from the [release review](../README.md) still apply.
