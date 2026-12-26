# Release readiness after the 196-case audit

26 December 2026

**Keep signed 0.56.0-beta.12 as the release baseline.** The candidate
closes the [audit sample](../audit-scope/README.md). Two fixes still
await integration. This review does not establish full XSD conformance.

## Integration status

| Revision | Valid | Invalid | Unsupported | Evidence |
| --- | ---: | ---: | ---: | --- |
| [Main after #337](https://github.com/Fytala-Charles/Bosak.Schema/commit/609ebd2f597607df1d53481cdc230d34a6dd7c55) | 121 | 73 | 2 | [Fresh replay](main-replay.json) |
| [Draft #338](https://github.com/Fytala-Charles/Bosak.Schema/pull/338) | 121 | 74 | 1 | [Fixed union](../fixed-idrefs-union/README.md) |
| [Draft #339](https://github.com/Fytala-Charles/Bosak.Schema/pull/339) | 122 | 74 | 0 | [Recursive group](../recursive-root-group/README.md) |

Main passed 2,543 internal tests and 33,256 public consumer tests in
Release. A fresh restore of the local package passed the same 33,256
consumer tests. All 13 output hashes match the [singleton group receipt](../singleton-group-redefine/package-replay.json).
For the integrated replay the only changes to the reproduction settings
were the local version suffix from `alpha.101.local` to `alpha.104.local`
and output prefix from `mg101` to `main337`, including those two strings
in a working copy of the verifier. The original receipts are unchanged.

The synchronized draft commits
[67e43e1c](https://github.com/Fytala-Charles/Bosak.Schema/commit/67e43e1cfd24dc69820621bce5a3a1997cb1873c)
and [17f36a76](https://github.com/Fytala-Charles/Bosak.Schema/commit/17f36a76100f19d7bc8ec7c46c15b5a485468e74)
have identical trees to the previously tested 16c798cd and b93ae831
respectively. Hosted checks passed for [main](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51932002311),
[#338](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51932011851)
and [#339](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51932020481).

## Consumer checks

The [verifier](verify.py) builds disposable copies of both diagnostic
projects against each local package, checks the Schema assembly against
the archive and verifies the nine Core assemblies against the signed
baseline. It compares all recorded outcomes in three fresh processes
per workload and path. Both main and the [retained #339 archive](../recursive-root-group/package-replay.json)
matched on the scalar, node and XSLT paths. These are functional checks.
No latency or allocation threshold was applied.

From the repository root with the two recorded packages, cached Core
dependencies and a Core checkout containing the pinned example, run
the following commands. Adjust the Core path for the checkout.

```powershell
python -u -B docs/schema-rc-readiness/post-audit-review/verify.py obj/main337-feed/Bosak.Schema.0.57.0-alpha.104.local.nupkg ../..
if ($LASTEXITCODE) {exit 1}
python -u -B docs/schema-rc-readiness/post-audit-review/verify.py obj/rg103-feed/Bosak.Schema.0.57.0-alpha.103.local.nupkg ../..
```

## Remaining release decisions

- The [XSLT workload](../xslt-beta12/README.md) uses a recursive choice.
  XSLT accepts it and both native sessions still report CompileUnsupported.
  The repeating sequence in #339 is a different model. Keep this workload
  on the existing XSLT path pending a decision on native support.
- The [price workload](../price-beta12/README.md) reproduced the four
  recorded outcomes. Confirm required fields, document sizes, latency
  and memory budgets before using the [proposed targets](../price-targets/README.md)
  for acceptance.
- Preserve the [earlier notation disposition](../../unused-notation/EARLIER-SAMPLE-DISPOSITION.md)
  separately. After integrating both drafts, repeat the complete audit
  and workload checks against the resulting main package before revisiting
  the [release review](../POST-512-READINESS.md).
