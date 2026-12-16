# Schema delivery review, 15 December 2026

Local package `0.56.0-beta.11.49` uses base `1ce448f2b1cee9f87d4a376d944edef2f665bb55` plus the uncommitted changes identified in the [qualification record](DELIVERY49-QUALIFICATION.json). The commit suffix alone cannot reproduce this build. Signed beta.11 remains the published baseline.

## Compatibility and regression checks

The cumulative changes cover [required attribute comparisons](VC008-COMPARISON-ADOPTION.md), [skip interleave and sibling exclusions](WILD074-SIBLING-ADOPTION.md), [mixed fallback types](S3-12V01-ADOPTION.md), [integer constructor tests](S3-12V07-ADOPTION.md) and [mixed lax extensions](S3-12V09-ADOPTION.md). Alternative selection is per child. Registration includes branch declarations so node reads retain component identity. The bounded selector grammars, occurrence limits and wildcard attribution rules in those reviews still apply. This checkpoint adds tests and packaging evidence only.

The local .48 package carried .47 informational metadata. Building and packing with the same override aligned .49 in the archive and DLL. The 55 public types and 663 members match both .48 and [signed beta.11](BETA11-HOSTED-PREPARATION.md). The source build, archive, isolated package consumer and replay runner use identical Schema DLL bytes. The nine Core 1.86.0 package hashes and loaded DLLs were checked separately.

The [manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) and [closed catalogs](BROADER-GATE-REQUEST.json) are pinned by SHA-256. The public consumer suite checks both facades on 35 originals across 24 groups and verifies the frozen inputs separately. All 58 schema and instance paths match the manifest. Signed beta.11 matched four cases. The candidate retains those four and matches the remaining 31. All 19 replay outputs match .48 byte for byte, including the 79/79 gap sample and 747/748 earlier sample. The [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) remains open.

To reproduce the build and run the focused gate from the Schema root, use a fresh output directory.

```powershell
$v = '0.56.0-beta.11.49'
$out = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
dotnet build Bosak.Schema.slnx -c Release --artifacts-path $out -p:MinVerVersionOverride=$v
dotnet pack src/Bosak.Schema -c Release --artifacts-path $out --no-build -p:MinVerVersionOverride=$v -o "$out/feed"
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path $out --no-build --filter FullyQualifiedName~BroaderSampleTests
```

## Independent exploratory sample

The [selector](select-delivery49.py) chose six groups per feature before replay at [W3C xsdtests revision 7bc3365](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30). It excludes groups and schema or instance Git blobs used in the four earlier cohorts, gap sample and broader gate. It prefers fewer tracked features and breaks ties by a salted hash. Cases may exercise multiple features. The sample measures these specific inputs only.

| Selected feature | Cases | Matched | Unsupported during assembly | Unsupported after assembly at compilation |
| --- | ---: | ---: | ---: | ---: |
| override | 11 | 0 | 11 | 0 |
| assertion facet | 8 | 3 | 2 | 3 |
| explicitTimezone | 7 | 5 | 0 | 2 |
| defaultAttributes | 10 | 0 | 10 | 0 |
| keyref | 7 | 2 | 2 | 3 |
| Total | 43 | 10 | 25 | 8 |

Both facades agreed on every result. No assessment returned the wrong validity. Keep these exploratory cases separate from the regression gate. Start with `Open/open201` and `Open/open202`. Both report an unsupported schema attribute during assembly. The [paired request](DELIVERY49-OPEN-REQUEST.json) and [route comparison](DELIVERY49-OPEN-REPLAY.json) show that direct compilation already matches all three instances on both facades. Review catalog handling of default groups and opt-out before changing semantics.

Run `python -B docs/schema-rc-readiness/select-delivery49.py --upstream <pinned-checkout> --output <fresh-directory>` from the Schema root. Compare the generated files with the [manifest](DELIVERY49-MANIFEST.json) and [request](DELIVERY49-REQUEST.json). The [replay](DELIVERY49-REPLAY.json) records assembly, compilation and assessment separately. The requests contain W3C test material covered by the [upstream copyright notice](../expanded-conformance/upstream/00COPYRIGHT).
