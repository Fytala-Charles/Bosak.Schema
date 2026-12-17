# Which guards run during a native integer read?

17 December 2026 | [Previous latency study](../native-read-latency/README.md) | [Probe](guards.py) | [Raw observations](results.json)

**Retain all six stored-value validations.** Each one makes nine container
ownership inquiries. A refusal at any of the 54 positions stopped delivery
in the tested cases. The final inquiry can still observe a changed answer
after every preceding inquiry succeeded.

## How the calls multiply

The [atomization path](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs)
and [registration and delivery path](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs)
invoke ValidateStored in the following order.

| Position | Site | What follows |
| --- | --- | --- |
| 1 | Selected group | Compare governing type and inspect shape |
| 2 | Registration | Install or select the resident group |
| 3 | Committed group | Return the registered view |
| 4 | Count | Read and compare the number of cells |
| 5 | GetTransport | Retrieve a transport internally |
| 6 | Final check | Check stored facts and return the atomized value |

For one integer cell, [ValidateStored](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs)
checks the container on entry, before and after each of three type ownership
calls (governing, declared and actual), after payload validation and on exit.
Every container inquiry brackets its issuer callback with two reader checks.
Each reader check reaches stored facts eight times through availability and
input and origin ownership. The container callback adds two more stored
checks. Each stored check reaches live facts 70 times on this path.

| Calls | One validation | Six validations |
| --- | ---: | ---: |
| Container checks | 9 | 54 |
| Reader checks | 18 | 108 |
| Stored facts | 162 | 972 |
| Live facts | 11,340 | 68,040 |

The six regions account for 68.33% of the 99,577 live checks on first access
and 96.47% of the 70,527 on repeat. These are counts. The probe does not
estimate the time a different implementation would save.

## Interruption results

Each position was exercised on scalar and node sessions, root and child
integers, and initial and repeated reads. The eight clean controls matched
the prior live counts. Repeated reads used the same document after a
successful warm read.

| Interruption | Placement | Cases | Values delivered | Fresh documents succeeded |
| --- | --- | ---: | ---: | ---: |
| Synthetic ownership refusal | Every inquiry | 432 | 0 | 432 |
| Cancel the public read token | Ninth inquiry of each site | 48 | 0 | 48 |
| Dispose the public document | Ninth inquiry of each site | 48 | 0 | 48 |

In a temporary Runtime the probe calls the original issuer first and requires
a positive answer. Immediately afterward it either substitutes a negative
answer, cancels the caller's token or disposes the document synchronously.
The caller requires the expected unissued-container error, cancellation or
disposed-object error. Each interrupted read is followed by a checked read
on a fresh document in the same session. A failed recovery aborts the run
before the report can be saved.

This tests a refusal at a particular callback ordinal. A different callback
schedule could expose a different refusal later. The experiment demonstrates
observable boundaries and does not prove that every future design must use
the same number of checks. It does not cover concurrent close, retry on a
failed owner, multi-cell values or multiple snapshots.

## Reproduction

The script uses the [latency study](../native-read-latency/profile.py) and
[consumer build](../ownership-scans/replay.py) to pin Schema
`322348aba2eccf76d3c3a2c588e9e9ba8e30396f` and Core
`6a44484fca7c04e5835dcb6bb30a3abd691fc587`. Only temporary copies of the
Runtime and consumer receive probes. No public API or schema semantics
change. Run from the Schema root with Python 3.10+ and the pinned SDK.
The first command verifies the retained matrix offline. For a new run,
provide the public Core checkout and the beta.12 NuGet cache.

```powershell
python -B docs/native-guard-study/guards.py
python -B docs/native-guard-study/guards.py --core $core --cache $cache --save obj/guards.json
```

The retained LF SHA-256 is
`60833b528fbe5104b19f6b6342c95f850242babe612fd4657b1b19c7d896e7d1`.
In each row, counts 0–3 record live facts, stored facts, container and
reader totals. Counts 4–6 record the site number, last inquiry at that site
and number of interruptions. Six blocks of four counters follow in the
same order as the first four, scoped to each ValidateStored body.

## Decision

Even the adjacent checks after payload validation and at exit ask the
issuer separate questions. Combining them changes the observable callback
sequence. Preserve those questions and both sides of each ownership call.
The next experiment should measure the implementation cost of
QuerySnapshotLifetime.Check in isolation while preserving its lock and
its position relative to cancellation and input callbacks. Compare
unmodified and candidate builds with exactly the same callback sequence
before proposing any production optimization.
