# Session opt-in for four-step paths

26 December 2026. Recorded before the experiment. Source pin
cddb2bbc2ebfe7416ccd26f4caace12eccc15df0 includes the
[original comparison](../node-path-compatibility/README.md) and
the #344 width change. This experiment builds temporary copies only.
It adopts no production API or schema semantics.

## Proposed contract

Keep the existing nine-argument NativeSchemaSessionOptions constructor.
An init-only Boolean `AllowFourStepPaths` defaults to false. When true,
both native sessions admit recursive int choices up to five levels and
the node session accepts at most four child indexes for all five path
operations. This also exposes existing fourth-step nodes in other models.
The root path is empty. The width limit remains 18 elements and the
query result, cache and export limits stay independent.

The [width profile](../recursive-choice-width/README.md) and
[local keys](../local-key-scopes/README.md) follow the 5 April 2012
[XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.4, 3.8, 3.9, 3.11 and 4.2.2. Numeric values retain
[XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4. No changes to type resolution, particle matching or key scope.

## Protocol

Build the original clients first. Replace only the Schema assembly and
require identical control results from those binaries and explicitly
disabled clients. Enabled clients must reproduce the combined experiment
with all 318 typed values per API and zero path refusals. Check separate
sessions in one process, true nilled input, cancellation, disposal,
invalid indexes, item sequences, owner attributes, export and recovery.
Keep the earlier frozen receipts unchanged.

## Findings

The [results](results.json) match the earlier three-step control for
both legacy binaries and clients explicitly setting the option to
false. The true setting matches the earlier combined experiment.
Every accepted leaf could be read by both routes.

| Client | Cases per API | Typed reads per API | Five-level quantity | Fourth-step key attribute |
| --- | ---: | ---: | --- | --- |
| Compiled before the option | 69 | 257 | Unsupported | ArgumentOutOfRangeException |
| Explicit false | 69 | 257 | Unsupported | ArgumentOutOfRangeException |
| Explicit true | 69 | 318 | Valid | A |

The enabled client recovered 61 reads per API across six documents.
The three-step default still refuses those documents. The enabled
node client reads 42 at the fourth index through both ReadElement
and ReadElementItems. On the existing complex list it can now read
the attribute, while atomization of the list returns NotSupportedException.
A missing attribute at that path raises ArgumentException for localName.
Invalid, negative and five-step indexes remain out of range.

The [interleaved check](Interleaved.cs.txt) keeps enabled and default
sessions open together for three cycles. Default sessions refused
the deeper document and then assessed a short one. Enabled sessions
read the deeper value. Both settings preserved true nil and an empty
item sequence on a nillable root. The other probes checked XML export,
pre-cancelled reads, disposal and existing keyed documents.

## Recommendation

Keep the three-step default and review the session option before
production adoption. A single immutable choice keeps recursive
assessment and node access aligned. A global increase would change
existing caller behavior, as shown in the [compatibility review](../node-path-compatibility/README.md).
The proposed option also exposes fourth-step data in other models.
An application that wants the old behavior for those schemas would
need separate options.

The experiment preserves the constructor and exercises two previously
compiled consumers. It does not establish compatibility with every
serializer or reflection-based consumer. An additional public property
changes the reflected options surface. The isolated builds have no
production API approval. Before adoption, review the public name and
scope, document all five operations, test cancellation during traversal
and measure resource use at the new limit. The nil check covered a
root, not a new nillable recursive branch.

## Release assessment

[Main after #343](https://github.com/Fytala-Charles/Bosak.Schema/commit/1544f10b3ecd977865b8218f0ef135b464e6aa49)
retains the 16-element limit. The [#344 integration tree](https://github.com/Fytala-Charles/Bosak.Schema/commit/f0167c7783e9abc3e7a70fd9c8eacff575b0ef5a)
contains that main commit and the 18-element candidate, with the
same contents as 2ce753d6. The PR remained a draft during testing.
[Hosted CI](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/51992419018)
passed. The fresh Release build passed 2,553 internal tests and
33,260 consumer tests. All 33,260 consumer tests passed again against
the isolated package.

The [fresh receipt](width-replay.json) matches the [#344 receipt](../recursive-choice-width/package-replay.json)
on all 13 frozen output hashes, nine Core dependency hashes, the
capacity hash and 24 comparisons on each of three paths. The audit
remains 196/196 (122 valid and 74 invalid). The package also passed
the [consumer workloads](../post-audit-review/README.md) in three
processes per route per workload, with the native recursive example
expected to be Valid as in #342. These results cover the width
candidate without the experimental option.

The width change is ready for integration on this evidence. Retain
the existing XSLT route for deeper inputs. Keep signed beta.12 as
the release baseline. RC promotion still depends on agreeing the
required workload scope and production latency and memory budgets.
The [paired local price limits](../recursive-choice-width/README.md#local-price-comparison)
are regression checks only.

## Reproduction

Run from the repository root with Git, Python, the .NET 10 SDK,
the pinned history and cached dependencies available.

```powershell
python -B docs/schema-rc-readiness/node-path-opt-in/verify.py
```

The [runner](verify.py) builds the original clients before editing
the temporary library, then runs the original and new clients against
identical prototype assemblies. It compares all observations with
the earlier control and combined results. Temporary builds use the
local alpha.111 version override.

For integrated qualification use a separate checkout at f0167c77
and the [width procedure](../recursive-choice-width/README.md#reproduction).
Replace `cw107` with `width344` and `alpha.107` with `alpha.110` in
the commands and a temporary copy of its verifier in the same folder.
Use `--save` with a new filename. Compare the dependencies, outputs,
comparisons and capacitySha256 fields with the fresh receipt.
