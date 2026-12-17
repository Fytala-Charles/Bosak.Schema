# Native ownership scans

Review base is Schema main at 9eb7190d5907de6f2463be30de9146e2d1585d9f.
Only the implementation of NativeSchemaInput.OwnsNode and OwnsFacts changes.
Retain reference identity, the node lock, volatile reads, immutable publication
and rejection after disposal. No schema semantics, specification adoption,
public API or supported input changes are intended.

## Evidence from 17 December 2026

The old predicates allocated 204,800 bytes in 1,024 iterations on the base.
Each iteration checked a captured attribute, a schema-supplied attribute and
its published facts. The same warmed loop allocated zero bytes after the
change. The identity test passed on both versions. It includes a same-input
unpublished attribute, an identical foreign document and disposal.

The [beta.12 replay](../schema-rc-readiness/BETA12-PUBLICATION.json) matched
13 output hashes covering 1,597 rows after replacing only Bosak.Schema.dll.
The [price controls](../schema-rc-readiness/price-revocation/README.md)
matched for eight clean and eight wrapped controls, plus 32 injected refusals
and their fresh-owner recoveries. Both used the same Release binary recorded
in [revocation.json](revocation.json).

## Allocation result

All 34,805 Release tests passed with no skips on .NET 10.0.11. The workload
build and 79 automation tests also passed. The table shows current-thread
bytes per read and paired median elapsed time changes.

| Read | Phase | Base bytes | Candidate bytes | Time change |
| --- | --- | ---: | ---: | ---: |
| Scalar root | Initial | 861,384 | 7,664 | -4.16% |
| Scalar root | Repeat | 611,576 | 6,856 | -3.64% |
| Scalar child | Initial | 861,392 | 7,672 | +1.71% |
| Scalar child | Repeat | 611,584 | 6,864 | +1.20% |
| Node root | Initial | 861,464 | 7,744 | +0.31% |
| Node root | Repeat | 611,656 | 6,936 | +0.62% |
| Node child | Initial | 862,200 | 8,480 | -1.11% |
| Node child | Repeat | 612,352 | 7,632 | +0.24% |

The scans save 853,720 bytes per initial read and 604,720 per repeat at
the median in these cases. Individual paired time changes ranged from
-9.85% to +7.71%. Four blocks on one host do not establish a general
speedup. The scans remain linear. Profile latency separately before
considering any change to how the provider verifies ownership.

The [raw observations](results.json) have LF SHA-256
`a1c04aed3ead84533d467fc716278d1b0d5360cfce2aa59764dc52bc8316118f`.

## Comparison protocol

The runner exports the pinned commit twice and substitutes only the checked
NativeSchemaInput.cs in the second tree. Both builds skip MinVer. A single
consumer compiled against signed beta.12 loads each local build separately.
The runner verifies the original package, dependencies and loaded Schema
hashes. It disables tiered compilation for these measurements.

Four paired blocks alternate workload order and balance which binary runs
first. Each process checks both positive results, the second choice branch
and both invalid inputs. After two warmups per case, seven fresh documents
each supply an initial and a repeated read. The 448 timed reads exclude
session opening and assessment. Each reported value uses the median of
the four process medians. Time changes use paired process medians.

## Reproduction

Run from the Schema repository root with Python 3.10+ and the pinned SDK.
The first two commands verify retained evidence offline.

```powershell
python -B docs/ownership-scans/replay.py
python -B docs/ownership-scans/revocation.py
```

For a fresh run, set `$cache` to the extracted NuGet cache containing
beta.12 and its dependencies, `$core` to a Core checkout containing the
price example revision and `$payload` to the original signed replay folder
with Compare.dll and its input files. Use new output paths.

```powershell
dotnet build Bosak.Schema.slnx -c Release
dotnet test Bosak.Schema.slnx -c Release --no-build
python -B docs/ownership-scans/audit.py $payload
python -B docs/ownership-scans/revocation.py --core $core --cache $cache --save obj/revocation.json
python -B docs/ownership-scans/replay.py --cache $cache --save obj/reads.json
```
