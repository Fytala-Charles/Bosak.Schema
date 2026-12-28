# Provisional deployment qualification profile

27 December 2026. Recorded before generating the comparison inputs.
This proposal is separate from the accepted [ADR-065](../../ADR-065-four-step-paths.md).
Use the existing XML Schema subset from the [price example](../price-beta12/plan.json),
[recursive choice](../recursive-choice-width/README.md) and
[matched paths](../path-latency/README.md). No schema interpretation
or engine behavior changes. Neither commercial product was benchmarked.
The workloads and thresholds below are proposed Bosak engineering
targets pending deployment review.

## Commercial comparison basis

[Saxon-EE 13 validation](https://www.saxonica.com/html/documentation13/schema-processing/commandline.html)
uses available processors for parallel validation of multiple source
documents by default. Include a single-worker baseline and a run at
the available processor count. The [SaxonCS validator API](https://www.saxonica.com/html/documentation12/dotnetdoc/Saxon/Api/SchemaValidator.html)
documents that its parallel multi-document mode does not return
validated trees. Compare verdicts separately from typed reads.

[Altova RaptorXML Server, XML validation options](https://www.altova.com/documents/RaptorXMLServer.pdf#page=59)
describes an optional parallel assessment mode for more than 128
elements at one level. It increases memory use and precludes streaming.
Use 128 and 129 siblings to test that boundary separately. Keep the
parallel option off for the common baseline. Label streaming and
parallel runs independently.

These sources guide the test design. They do not give comparable
latency or memory guarantees for this workload. The numerical limits
below use local Bosak observations and explicit engineering margins.
They cannot support a vendor ranking.

## Inputs

Use [fixtures.py](fixtures.py) to generate 12 UTF-8 XML documents,
three local XSD files and a manifest of sizes, hashes, expected results
and mix weights. Start with a deterministic shuffled cycle of 100
requests using the percentages below. Use the same order per repetition
for every product. Start with seed 349 and replace the mix with production
frequencies when available.

| Input | Share | Expected behavior |
| --- | ---: | --- |
| Valid EUR price, 12.50 | 60% | Validate, then read the amount and currency in the separate typed workload |
| Invalid decimal, absent currency, unexpected child | 2%, 2%, 1% | Reject each document and verify a valid follow-up |
| Three child indexes, 14 integers | 25% | Validate and separately read all values and export |
| Four child indexes, 14 integers | 10% | Same work with the Bosak option enabled. Default Bosak should return Unsupported |

The mixed comparison uses the option enabled. Compare default mode
separately on the shared three-step subset. Record expected invalid
responses separately from errors. Never score Unsupported as successful
validation or include fast refusals in successful latency figures.

Run the remaining six inputs separately. Seventeen and eighteen leaves
exercise Bosak's 18-element boundary including the root. The 128 and
129 leaf inputs exercise the Altova threshold. The 4,096 and 65,536
leaf inputs are about 64 KiB and 1 MiB. All six are XSD-valid. Only
the 17-leaf case fits this native model. Record the other five as
capacity refusals for Bosak and as separate scaling tests for products
that accept them. For a supported Bosak byte-boundary check also run
the existing [64 KiB decimal workload](../../BETA_QUALIFICATION.md).

## Proposed run plan

Use a dedicated 4-vCPU, 8 GiB worker as a starting point. Record
actual CPU model and limits, OS, software and license versions, heap
settings, GC mode and memory accounting. Apply equal CPU allocations
and compare one engine at a time. Use local files, no network resolution,
identical schemas and no more than one active request per native session.
Avoid multiplying external workers by internal parallelism.

| Phase | Workers | Duration and purpose |
| --- | --- | --- |
| Cold | 1 | Ten fresh processes per product. Report startup and schema compilation separately |
| Steady | 1, 2, 4 | Warm each level for 2 minutes, then run 15 minutes. Repeat three times with product order rotated |
| Burst | 8 | Five minutes at twice the CPU count. Record queueing, errors and recovery after returning to four workers |
| Soak | 4 | Two hours. Sample memory every second without forced GC. Compare the first and last 15 steady minutes |

Use one outstanding request per worker. Record queue-inclusive latency
and throughput. Report results per operation and input class. For
batch-only APIs, report elapsed batch time and documents per second.
Do not infer individual request percentiles from batch averages.
Report p50, p95 and p99 using nearest rank. Extend steady runs until
each class has at least 1,000 observations before judging its p99.

## Proposed acceptance limits

Apply these starting limits to warm runs at one through four workers.
The burst and large-document runs characterize overload separately.
All numbers are provisional, including the validation-only targets.

| Timed operation | p95 | p99 | Basis |
| --- | ---: | ---: | --- |
| Parse and validate a small shared document, returning only the verdict | 10 ms | 25 ms | Initial service target with margin over local sub-millisecond recursive assessment medians |
| Price assessment and two typed reads | 250 ms | 500 ms | Local [price comparison](../path-workloads/README.md) took about 1.15 seconds for eight documents. Batch medians cannot predict percentiles |
| Quantity assessment, 14 reads, export and disposal | 1.5 s | 2 s | [Measured single-session p95](../path-latency/README.md) was about 1.06 to 1.09 seconds with four steps |

For Bosak start with a 512 MiB peak process working-set limit at
four workers, a 1 GiB safety stop for the entire worker process tree,
and at most 32 MiB growth between the two 15-minute median working
sets during the soak. The [local memory study](../path-memory/README.md)
observed about 63 MiB peak in a single process. The 512 MiB proposal
uses the existing [smoke limit](../../BETA_QUALIFICATION.md) and has
not been demonstrated at four workers. Measure all processes for
hosted products, including server children. Report heap separately.
Apply the same safety stop for isolated comparisons and disclose any
different minimum resource requirements.

Require exact expected verdicts and values, zero unexpected exceptions,
zero lost cancellations, successful disposal and recovery, and no
worker crashes. Report timeouts and dropped requests as failures.
Record achieved throughput before choosing a service arrival rate.
Review these targets with the deployment owner before release use.

## Fixture verification

The .NET XSD validator confirmed nine valid and three invalid documents.
Both Bosak routes reproduced all 48 expected outcomes with the option
enabled and disabled on the retained candidate. This is a correctness
check. The [local native load run](../deployment-run/README.md)
met the latency targets with one and two workers and missed typed
latency targets with four. Commercial comparisons remain open.

From the Schema root, use fresh output directories and the
[reviewed package folders](../path-memory/README.md#reproduction).

```powershell
python -B docs/schema-rc-readiness/deployment-profile/fixtures.py obj/profile349-repeat
python -u -B docs/schema-rc-readiness/deployment-profile/verify.py obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release
```
