# Sustained price processing on Schema main

17 December 2026 | [Raw observations](results.json) | [Signed example](../schema-rc-readiness/price-beta12/README.md) | [Guard study](../native-guard-study/README.md)

**The two typed fields consumed 99.80% to 99.90% of native processing time.**
Session reuse still left about seven completed prices per second in this
sequential workload. Keep the existing XSLT route for this example and
preserve the native ownership checks. No production service target has
been agreed.

## Per-document results on .NET 10.0.11 x64

All 1,536 timed documents and 48 preflight cases produced the expected outcomes.

| Path | Input | Median ms | p95 ms | Documents/s | Bytes allocated |
| --- | --- | ---: | ---: | ---: | ---: |
| Scalar | Original | 142.121 | 174.082 | 7.018 | 43,952 |
| Scalar | Padded | 140.017 | 169.415 | 7.158 | 285,584 |
| Node | Original | 134.038 | 176.096 | 7.374 | 44,536 |
| Node | Padded | 130.770 | 161.204 | 7.633 | 286,168 |
| XSLT | Original | 1.174 | 2.835 | 708.265 | 318,464 |
| XSLT | Padded | 1.625 | 3.636 | 539.094 | 586,016 |

The original document's process medians ranged from 118.171 to 149.783 ms
for scalar and 111.877 to 155.536 ms for node. The small differences between
native paths and sizes do not establish a winner or a benefit from padding.
Padding increased median native allocation by 241,632 bytes on both paths.

## Native stages

| Path | Input | Assessment ms | Amount ms | Currency ms |
| --- | --- | ---: | ---: | ---: |
| Scalar | Original | 0.092 | 70.430 | 70.964 |
| Scalar | Padded | 0.179 | 69.874 | 69.155 |
| Node | Original | 0.090 | 66.326 | 67.044 |
| Node | Padded | 0.190 | 65.102 | 65.150 |

Each stage is a separate median. The share above divides the summed amount
and currency ticks by the summed total ticks for each native row. It does
not attribute the entire cost to any particular internal check.

Across four processes the median session setup took 143.874 ms for scalar
and 128.991 ms for node. The first valid preflight after setup took 296.155
and 283.594 ms respectively. The XSLT first call took 408.889 ms with
stylesheet compilation included. None of these enter the sustained figures.

Pooling both sizes by batch position, first and last batch medians were
142.453 and 138.569 ms for scalar, 137.049 and 129.122 ms for node and
1.481 and 1.509 ms for XSLT. The first 16 warmup documents cannot guarantee
steady state.

## Workload and interpretation

The [price integration example](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/integrations/Schema/Example/PriceExample.cs)
and [frozen inputs](../schema-rc-readiness/price-beta12/plan.json) provide a
known consumer. The original XML occupies 68 UTF-8 bytes. A leading comment
with 16,384 ASCII characters brings it to 16,459 bytes. Padding increases
input size without adding typed fields. Both strings were prepared before timing.

Each native process creates one session. Each document is assessed, read
once for the decimal amount and once for the currency, checked against
12.50 EUR, then disposed. The total includes those checks and disposal.
The amount and currency intervals include their public accessors. The
first call always reads the amount. This ordering cannot separate the
effect of field type from the effect of reading first.

The XSLT process calls the original Transform method, including stylesheet
compilation on each call. It parses the XML, verifies both type flags,
the amount and the computed total of 15.00, and checks that the caller's
tree remains unchanged and unannotated. The different work performed by
these paths limits direct comparisons.

Each of four rounds uses fresh sequential processes for the three paths.
Each process checks one valid and three invalid inputs (malformed decimal,
missing currency and unexpected child), then warms up on 16 valid documents.
The timed portion runs four consecutive 32-document batches. Sizes follow
original, padded, padded, original in odd rounds and the reverse in even
rounds. There are 256 timed observations per table row. No forced collections
or sleeps occur between documents.

Medians and nearest-rank p95 values pool individual times. Throughput divides
the document count by the sum of corresponding batch durations. Allocation
is the median managed bytes allocated on the calling thread per document.
It excludes setup and prebuilt inputs and does not measure retained or
peak memory. These short sequential runs do not establish concurrent
capacity, long-term memory behavior or a service target.

## Reproduction

The [runner](replay.py) exports Schema main at
`322348aba2eccf76d3c3a2c588e9e9ba8e30396f` and builds it in Release mode
with MinVer skipped. It checks the signed beta.12 package hash and ten
original Bosak DLL hashes, then replaces only Bosak.Schema.dll. The
[consumer](Program.cs) checks the loaded Schema hash. Core 1.86.0 binaries
remain unchanged. Tiered compilation is enabled.

Run from the Schema root with Python 3.10+ for offline verification.

```powershell
python -B docs/sustained-price/replay.py
python -B docs/sustained-price/test_receipt.py
```

For a new measurement, use the pinned SDK, a public Core checkout containing
the example revision, the verified beta.12 NuGet cache and an unused path.

```powershell
python -B docs/sustained-price/replay.py --core $core --cache $cache --save obj/price-run.json
```

Retained LF SHA-256 is `c4a944a4163de2798cf25aa99cd8e52b22fc9c828e0260c7591663de5920236f`.
