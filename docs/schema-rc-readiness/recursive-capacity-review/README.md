# Recursive choice limits and price workload budgets

26 December 2026. Protocol recorded before the trials at
1d25924d7b2d390ba2bb7350a25f883607fd58ec. Production code, signed
artifacts and existing qualification receipts remain unchanged.

## Capacity experiment

Use the [original specification boundaries](../recursive-int-choice/README.md)
from XSD 1.1 Structures, 5 April 2012, sections 3.3, 3.4, 3.8, 3.9
and 4.2.2 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`)
and XSD 1.1 Datatypes, 5 April 2012, section 3.4. No new schema shapes.
In a temporary source copy only, exercise five levels and 18 total
elements including the root. These are the smallest limits covering
the three refused workload examples. Keep scalar cache and query
limits independent. Test both sides of each boundary, all leaf reads,
XML export, invalid input and reuse.

## Local price budgets

Compare the retained #339 and #342 packages using the
[two-field protocol](../price-targets/PROTOCOL.md). Use two rounds of
four process pairs. Alternate package order and reverse the starting
package in round two. Replay the complete consumer and check its
original outcomes, including cancellation and disposal. Score only
the warmed eight-document batches with 16 native reads. For each
route in each round require median elapsed time at most 115% and
median caller-thread allocation at most 101% of the paired control
batch medians. These provisional regression limits use the earlier
observed 12% timing variation plus three percentage points, and the
existing 1% allocation allowance. No speedup claim or production
service target follows. A miss requires investigation before relying
on the result.

## Follow-up protocol

The initial five-level run stopped when ReadElement refused a four-step
path. Repeat with a third build at four levels and 18 elements. Retain
the public three-step path limit in every build. Capture only the
specific elementPath exception at four steps. Check every accessible
value independently and fail on any other exception.

## Results

**Retain the four-level limit.** The [public node contract](../../../src/Bosak.Schema/Assessment/NativeSchemaNodeDataDocument.cs)
allows three element-child indexes. The [path resolver](../../../src/Bosak.Schema/Assessment/NativeNodeDataCore.cs)
enforces this before traversal. A fifth-level item needs four indexes.
Six documents accepted in the deeper experiment contained 61 such
items. All were readable by scalar index but inaccessible by node path.
Keep the existing XSLT route for deeper documents.

Each build used 69 documents per session. Both sessions agreed on
assessment outcomes. The [probe](Probe.cs.txt) checks individual typed
values, XML export and subsequent session reuse. Read counts below
refer to scalar reads and successful node reads respectively.

| Levels / elements | Valid | Invalid | Unsupported | Scalar reads | Node reads |
| --- | ---: | ---: | ---: | ---: | ---: |
| 4 / 16 control | 17 | 6 | 46 | 122 | 122 |
| 5 / 18 | 32 | 7 | 30 | 318 | 257 |
| 4 / 18 | 26 | 7 | 36 | 257 | 257 |

The [width-only experiment](capacity.json) admits nine additional valid
documents, including the 16-item and 17-item workload examples. It also
detects an out-of-range final integer previously beyond capacity. The
root, bundles and items all consume the shared element budget.
Qualify this change separately before adoption. Keep the general
sequence limit and the public node path contract unchanged.

## Price observations

Both routes passed both local limits in both rounds on .NET 10.0.11.
The [recorded pairs](price.json) contain the medians and exact limits.
Each row compares four control and four candidate process measurements.
Times are milliseconds per eight-document batch and allocations are
caller-thread bytes per batch.

| Route | Round | Control ms | Candidate ms | Change | Control bytes | Candidate bytes | Change |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Scalar | 1 | 959.90 | 954.31 | -0.58% | 366,840 | 366,680 | -0.04% |
| Scalar | 2 | 953.87 | 960.04 | +0.65% | 367,120 | 366,984 | -0.04% |
| Node | 1 | 949.97 | 955.01 | +0.53% | 361,364 | 361,956 | +0.16% |
| Node | 2 | 934.78 | 932.34 | -0.26% | 361,444 | 361,876 | +0.12% |

These compare #342 under its original limits with #339. Neither
temporary capacity experiment was part of the price runs. Both local
builds allocated substantially less than the [earlier signed-package
reference](../price-targets/README.md). This comparison does not isolate
the cause. Use the paired measurements for regression checks only.
Production traffic, latency and memory requirements remain open.
RC promotion stays on hold.

## Reproduction

Run from the repository root with .NET 10, Python, the pinned Git
revisions, cached NuGet dependencies and both retained local packages.
The [capacity runner](capacity.py) verifies the recorded outcomes.
The [price runner](price.py) writes a new file and refuses to replace
an existing one. Adjust the Core checkout and package paths as needed.

```powershell
python -B docs/schema-rc-readiness/recursive-capacity-review/capacity.py
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -u -B docs/schema-rc-readiness/recursive-capacity-review/price.py ../.. obj/rg103-feed/Bosak.Schema.0.57.0-alpha.103.local.nupkg obj/ci105-feed/Bosak.Schema.0.57.0-alpha.105.local.nupkg obj/price-repeat.json
```
