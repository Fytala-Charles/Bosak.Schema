# Can one operation deliver both price fields?

17 December 2026 | [Prototype generator](instrument.py) | [Consumer](Program.cs) | [Measurements](results.json)

**Keep the separate public reads.** Sharing one admitted operation saves
some allocation. Both original-node evaluations still run. The experiment
does not establish a meaningful latency improvement or a guarantee of
simultaneous ownership at delivery.

| Price read | Median ms | Paired time change | Range across processes | Median bytes |
| --- | ---: | ---: | ---: | ---: |
| Separate public calls | 146.234 | Reference | — | 14,600 |
| Shared operation | 144.880 | −0.305% | −1.613% to +1.279% | 12,320 |
| Shared with rechecks | 146.675 | −0.157% | −1.975% to +0.969% | 12,400 |

These are the final runs with retry verification. The paired statistic can
differ in sign from the difference between the two overall medians.

## Experiment

This extends the [earlier pair experiment](../schema-rc-readiness/price-pair/README.md)
after the [allocation change](../ownership-scans/README.md). A temporary
export of Schema `322348aba2eccf76d3c3a2c588e9e9ba8e30396f` adds internal
methods for the scalar price fixture. The consumer uses the test assembly's
friend access. It checks all nine Core 1.86.0 DLLs against the signed
beta.12 replay. The [example](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/integrations/Schema/Example/PriceExample.cs)
supplies the schema. No specification, production or public API changes.

The prototype binds one original node at a time to the existing data
expression within one Run. It stages the detached decimal and string
privately. The second version also checks node and typed-container ownership
for the amount and then for the currency. Both keep the original evaluations
and check cancellation and document membership between fields. The public
comparison uses ReadRootScalar and ReadAttribute(0).Value on the same
diagnostic build. The prototype knows the attribute name in advance and
does not construct public attribute metadata.

## Interruption matrix

The temporary advisor can deny a specific typed container by reference.
This models an independently withdrawable answer. The current native
provider has no corresponding independent revocation switch. All injections
run on the calling thread. Each row describes the outcome on both a fresh
and a warmed owner. Each field column is a separate withdrawal case.

| Version | Interruption point | Amount withdrawn | Currency withdrawn |
| --- | --- | --- | --- |
| Shared operation | Between evaluations | Complete pair | Refused |
| Shared operation | After both evaluations | Complete pair | Complete pair |
| With rechecks | Between evaluations | Refused | Refused |
| With rechecks | Before final checks | Refused | Refused |
| With rechecks | Between final checks | Complete pair | Refused |

The [approved Core rule](../schema-rc-readiness/CORE-ADVISOR-OWNER-DECISION.md)
applies per original-node evaluation. A negative ownership answer prevents
delivery. A withdrawal after the last positive answer can allow completion.
A later evaluation of the affected value must refuse while withdrawal
persists. This experiment checked a new operation on the same owner after
each complete pair. The existing Core controls cover retries inside Run.

Of 20 simulated withdrawals, 12 stopped delivery and eight returned the
complete pair. All eight retries refused while ownership remained absent.
A sequential final check can move the last authorization point for a field,
but cannot establish a single authorization point covering both fields.

No caller received a partial pair. All ten cancellations and ten synchronous
document disposals prevented return. Every case checked a fresh owner after
the interruption was cleared. These results cover a fixed scalar fixture.
They do not establish atomicity across arbitrary fields, concurrent close,
list values, node paths or multiple snapshots.

## Timing protocol

Four fresh processes with tiering enabled each warmed up on six rotations
of three modes. Each timed 36 more rotations covering all six orders equally.
Each mode used a fresh document for each observation. The 432 timed pairs
excluded session setup, assessment, value comparison and disposal. Each
pair had to equal 12.50 EUR. A separate process ran the interruption matrix.
Invalid decimal, missing currency and unexpected child were rejected in
every process. Medians summarize process medians and percentage changes
are paired within process. Bytes are calling-thread managed allocations.
The [sustained benchmark](../sustained-price/README.md) includes more work.

## Reproduction

From the Schema root, use Python 3.10+ for the offline check. A new run
requires the pinned SDK, public Core checkout with the example revision,
beta.12 NuGet cache and an unused output path.

```powershell
python -B docs/price-pair/replay.py
python -B docs/price-pair/replay.py --core $core --cache $cache --save obj/pair-run.json
```

Retained LF SHA-256 is `6989392a154e88e55581e8cc22b213750c70131b1047eaff5549f63294e05d93`.
