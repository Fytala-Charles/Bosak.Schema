# Bosak.Schema 0.57.0-rc.1 preparation review

28 December 2026 | [Acceptance criteria](RC1-ACCEPTANCE.md) | [Local evidence](RC1-REHEARSAL.json)

**Keep publication on hold.** The [frozen source](https://github.com/Fytala-Charles/Bosak.Schema/commit/5ed5df4f816702ea8749f46378524d14e6a7fc99)
passed [hosted CI](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/52265015770).
The controller edits are separate from that revision. Signed
[beta.12](BETA12-PUBLICATION.md) remains the published baseline.

## Local package

An isolated checkout built in Release with SDK 10.0.301, zero warnings
and zero errors. Build and pack used `MinVerVersionOverride=0.57.0-rc.1`.
The unsigned archive SHA-256 was
`c16d20fa9e89df1ed5a1652acc08ae1b93d8a192c1a029b365f21a04ed06ac51`.
Keep this archive out of publication. No tag or release manifest was created.

The verifier checked the source metadata, package contents, license,
notices, README and XML documentation. A fresh package cache supplied
the exact Schema DLL and nine signature-verified Core 1.86.0 payloads.
The upgrade consumer loaded the same payloads.

| Release tests | Beta.12 | RC1 | Added | Removed |
| --- | ---: | ---: | ---: | ---: |
| Internal | 2,426 | 2,553 | 127 | 0 |
| Public | 32,377 | 33,263 | 887 | 1 |

All 35,816 source tests passed. The package run matched every public
test name and outcome. Count these cases once. The comparison used
[beta.12 preparation](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/49840466992)
and retained duplicate names. The retired `MixedLaxSeriesRefusal`
case changed the minimum from zero to one. The
[required prefix tests](../../tests/Bosak.Schema.PublicConsumer.Tests/NativeMixedWildcardsConsumerTests.cs)
now check instance outcomes and the capacity refusal.

Both legacy runs passed the same 124 cases after replacing only the
Schema DLL in the second layout. Both published alpha consumer runs
passed 23 cases. The upgrade changed only the expected Core runtime
version in the isolated test source.

## Consumer release notes

The reflected API grew from 663 to 666 members. The only additions were
`NativeSchemaSessionOptions.AllowFourStepPaths` and its two accessors.
A client compiled against signed beta.12 verified identical default JSON
and the [ADR-065](../ADR-065-four-step-paths.md) reader and limit checks.
Upgrade strict configuration readers before enabling the option.
Older strict readers reject the enabled flag and permissive readers
can silently discard it. The default allows three child indexes.
Opting in allows four and retains the 18-element limit.

All 13 frozen output hashes matched the [reviewed candidate](four-step-paths/package-replay.json).
Both native routes matched 122 valid and 74 invalid instances in the
[196-case audit](audit-97/README.md). Signed beta.12 matched 65 and
returned Unsupported for 131. Consumers relying on fallback for those
inputs should handle native results. The 79-case sample matched in full.
The earlier sample retained 747 matches and the
[notation refusal](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).
These samples do not establish full XSD support.

The default capacity check reproduced 69 documents and 257 reads per
session. All 24 comparisons matched on each of the scalar, node and
XSLT routes.

## Lifetime and memory

The package passed a 54-case rerun covering cancellation, recovery,
disposal and date assertions. The [deployment client](deployment-run/Load.cs.txt)
ran 37 typed requests in an eight-worker burst, then 508 across four
workers during a two-minute soak. A separate four-worker validation
run completed 640,444 steady requests in 15 seconds. All 24 cancellation
probes preserved the token and recovered the expected value. Peak working
sets were 86,900,736 and 91,697,152 bytes respectively. Neither run hit
the 1 GiB safety stop. These shared-host checks establish no latency or
production capacity guarantee. Keep the [earlier misses](deployment-run/README.md)
and defer isolated performance testing to deployment qualification.

The first attempt to use signed beta.12 as the recursive memory control
failed before measurement. The client dereferenced a missing scalar
session. The historical [memory comparison](path-memory/README.md)
used a later development control. No beta.12 memory comparison is claimed.

On RC1, 18 fresh processes exercised scalar and node sessions with the
default path depth and both enabled depths. Each process warmed up once,
then measured three batches of eight open documents. After disposal and
full collection, managed bytes returned to the warm baseline in all
54 batches. The largest process peak was 66,605,056 bytes.

## Remaining release decisions

The controller tests passed 38 Python and 22 Node checks. They cover
the source and version pins, required tag, refusal paths and separate
preparation and publication conditions. Six workload checks and twelve
deployment report checks passed along with all three stored report replays.

After review and integration of the controller on main, obtain separate
approval for `v0.57.0-rc.1` at the frozen source. The controller checks
that tag even during preparation. Dispatch with `publish=false` and
verify the hosted archive, qualification evidence and manifest digest
independently. Publication and GA each require a separate decision.
