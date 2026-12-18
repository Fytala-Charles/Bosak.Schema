# Remaining unsupported cases after PR 210

18 December 2026 | [Merged source](https://github.com/Fytala-Charles/Bosak.Schema/commit/efcd448363732ae1c4a2af72149ebc092de75df1) | [Original cases still refused](cases.csv) | [Diagnostic copies](copies.csv)

**Review ID handling on simpleContent next.** Three catalog groups
stopped at the same attribute. In copies, removing just that attribute
let both sessions assess all three instances as expected. Keep RC promotion
on hold. The published baseline remains signed beta.12.

## Original sample

The merged source matched the [local 0.57 package replay](../optional-group-attributes/package-replay.json)
byte for byte across 196 instances. Both sessions returned 43 expected valid
and 24 expected invalid verdicts. The other 129 instances in 115 groups
stopped before assessment, 50 during assembly and 79 during compilation.
Their 79 valid and 50 invalid labels are catalog expectations.

Compared with the [beta.12 inventory](../audit-scope/README.md), ctB111 and
ctE007 gained valid verdicts. The first refusal for groupB010v moved from
an omitted attribute type to sequence shape. Eight omitted types now have
a specific diagnostic. The table retains earlier trace details only where
the same construct still blocks processing.

| First refusal | Instances |
| --- | ---: |
| Particles and occurrences | 32 |
| Identity paths | 19 |
| Catalog composition | 14 |
| Namespace URI policy | 11 |
| Derivation and facets | 9 |
| Attribute type resolution | 8 |
| Wildcards | 8 |
| Declaration structure | 7 |
| Schema attributes | 7 |
| Mixed content and alternatives | 7 |
| Assertions and version conditions | 5 |
| Recursive types | 1 |
| Identity value constraints | 1 |

## Priority and limits

The [replay](replay.py) changes only diagnostic copies of ten groups.
All eleven instance documents stay intact. Empty verdicts in the copy
table mean both sessions refused the schema. No copy affects the totals.

1. **[Review simpleContent/@id](SIMPLE-CONTENT-ID.md).** Removing `id="foo123"` from ctC001,
   ctC008 and ctC012 gave three valid verdicts, including the annotated
   form. All three extend xs:string. Before implementation, pin the
   specification and review lexical validation, whitespace normalization,
   document-wide ID uniqueness and catalog document boundaries. Test
   malformed and duplicate IDs, foreign attributes and annotation order.
   Keep the existing refusal if these checks cannot be preserved.
2. **Defer unbounded element references.** Replacing unbounded maxima
   with four in five groups yielded one expected invalid verdict
   (QFE1700f3). Four still failed on paired containers, an attribute or
   an identity path. The substitution changes the occurrence contract and
   cannot establish the verdict under the original bound.
3. **Defer wildcard shorthand.** Omitting explicit `namespace="##any"`
   in addB037 and pscontents00301m2 left all three instances blocked by
   wildcard restrictions. Changing namespace spelling alone offers no
   observed gain.

This ranking concerns the frozen sample. The [price workload](../price-beta12/README.md)
and [recursive XSLT example](../xslt-beta12/README.md) provide no evidence
that the ID change resolves a consumer gap. Keep direct omitted attributes,
mixed inheritance and relative namespace policy separate.

## Reproduce

From the repository root, set `$request` to the [frozen request](../audit-97/REPLAY.md)
and run the following command with the pinned SDK and merged commit available.

```powershell
python -B docs/schema-rc-readiness/after-210/replay.py $request
```

The verifier checks the request digest, exports the merged source and
diagnostic from Git, checks the original public output digest and compares
both tables. It also checks nine metadata controls. Use `--write` only to regenerate the tables.
