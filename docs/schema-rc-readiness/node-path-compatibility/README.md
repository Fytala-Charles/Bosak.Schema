# Four-step node path compatibility

26 December 2026. Recorded before the experiment. No production changes.
Use the #344 source tree at e7fbbdd103685c413559a1850b39c443f30cfd85.
Use the [existing width profile](../recursive-choice-width/README.md)
and [local-key profile](../local-key-scopes/README.md). Their XSD 1.1
Structures source is the [5 April 2012 Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.4, 3.8, 3.9, 3.11 and 4.2.2. No new schema shapes.

Run the same compiled consumer against temporary builds of the original
source, a four-index resolver and that resolver with five-level recursive
choice assessment. Keep the 18-element bound. Check the five public node
operations, short and excess paths, missing names and indexes, cancellation,
disposal, XML export and the earlier 69 capacity cases. Extend the local
key test schema with one optional string attribute on the list owner.
Check whether existing accepted inputs change behavior independently of
the new recursive depth. Retain the signed baseline and earlier receipts.

## Compatibility findings

**Preserve the three-step default.** The same compiled consumer ran
with each temporary assembly. Increasing the shared path limit alone
changed all five public operations on an already accepted local-key
document. A caller relying on an out-of-range exception could now
receive a value or a different exception. The experiment demonstrates
this behavior on one client. It cannot certify all consumers.

The [probe](Paths.cs.txt) reads a list owner at indexes `[0,0,0,0]`
under store, page, group and row. Both control and experiment assessed
the document as Valid. The [full results](results.json) include the
exception parameter names.

| Operation | Three-step default | Four-step resolver |
| --- | --- | --- |
| IsNilled | ArgumentOutOfRangeException | false |
| ReadElement and ReadElementItems on the complex list | ArgumentOutOfRangeException | NotSupportedException |
| ReadAttribute and ReadAttributeItems on label | ArgumentOutOfRangeException | A |
| ReadAttribute on an absent attribute | ArgumentOutOfRangeException | ArgumentException for localName |

A valid short path still worked. Default, negative, out-of-bounds and
five-step paths remained rejected. Cancellation and document disposal
retained their exception types. The exported XML matched the input.

## Recursive choice experiment

| Resolver steps | Assessment levels | Cases per API | Successful reads per API | Five-level quantity |
| ---: | ---: | ---: | ---: | --- |
| 3 | 4 | 69 | 257 | Unsupported |
| 4 | 4 | 69 | 257 | Unsupported |
| 4 | 5 | 69 | 318 | Valid |

The combined experiment recovered the [61 inaccessible values](../recursive-capacity-review/README.md).
The deepest test item returned 42 using both scalar and sequence
element reads. The resolver alone did not expand assessment. All
builds retained the 18-element limit from #344.

Keep deeper inputs on the existing XSLT route. If native five-level
support is required, first evaluate explicit session opt-in with the
current default preserved. Require the same bound for assessment and
node access. Review API shape, cancellation during traversal, actual
nilled elements, resource limits and costs before any adoption. The
current probes use non-nilled nodes and pre-cancelled tokens only.

## Integrated release assessment

On 26 December [#342](https://github.com/Fytala-Charles/Bosak.Schema/pull/342)
merged at [717ff791](https://github.com/Fytala-Charles/Bosak.Schema/commit/717ff791e90feba8e5bac317454d7a774fcbde8f).
The tree matched the previously qualified source. [Hosted CI](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51967946448)
passed. Release passed 2,553 internal tests and 33,258 consumer tests.
The latter passed again against the isolated local package. The
[main receipt](main-replay.json) matches the [#342 receipt](../recursive-int-choice/package-replay.json)
on all 13 frozen output hashes, 24 comparisons on each of three paths
and nine Core dependencies. Both native sessions retain 196/196 audit
results (122 valid, 74 invalid).

The original [consumer checks](../post-audit-review/README.md) passed
in three processes per route and workload with one expectation change
for each native route. The recursive quantity case now reaches Valid
assessment. All other outcomes including the price example matched.
These were functional checks. The [paired price results](../recursive-choice-width/price.json)
for the width candidate remain separate from production budgets.

Main still has four levels and 16 elements. Draft #344 admits the two
wider examples. Neither supports five levels natively. Keep signed
beta.12 and the RC hold until the supported workload scope and
production latency and memory requirements are agreed. The audit
sample does not establish general XSD conformance.

## Reproduction

From the Schema repository root, with the pinned commit, Python,
.NET 10 and cached dependencies available, run the following command.

```powershell
python -B docs/schema-rc-readiness/node-path-compatibility/verify.py
```

The [runner](verify.py) builds two clients once in a temporary directory,
then changes only the Schema assembly used by each client. It checks
the Core dependencies and compares the 69 cases with the earlier width
and depth experiments, requiring zero node path refusals for every
accepted leaf.

To repeat integrated qualification use a separate checkout at 717ff791
and the [original procedure](../recursive-int-choice/README.md#reproduction).
Replace `ci105` with `main342` and `alpha.105` with `alpha.108` in the
commands and a temporary copy of its verifier in the same folder.
Save the fresh receipt to a new file using `--save` and compare
`dependencies`, `outputs` and `comparisons` with the main receipt.
