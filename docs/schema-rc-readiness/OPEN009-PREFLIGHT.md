# Default suffix over an all group

On 12 December 2026 both native facades agreed on 48 observations across
ten schemas and both direct and closed-catalog compilation. The replay used
the qualified local `open001` package DLL. The schema and both original
`open009` instances match the fixture manifest's Git blob and SHA-256
identities at xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`.
[Candidate qualification](INLINE-LAX-SUFFIX-QUALIFICATION.json) ·
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

| Isolation | Closed-catalog result |
| --- | --- |
| Original default, with original members or required singleton strings | Assembly requires a bare sequence. |
| Explicit inline suffix, with original members or required singleton strings | Assembly succeeds. Compilation excludes the inline `all` owner. |
| Closed inline `all` with original members | Compilation excludes `maxOccurs="2"`. |
| Closed inline `all` with singleton members | Compiles. Reordered children pass. A repeated member and both wildcard inputs fail. |
| Named explicit suffix with required singleton strings | Compiles. The original positive instance passes and the original negative instance fails. |
| Named explicit suffix with optionality, implicit anyType, or repetition introduced separately | Each variant is refused. The repetition hits the occurrence guard. The other two hit the required atomic member guard. |

Direct compilation had the same compile and assessment outcomes. Diagnostics
in the table come from the closed-catalog route. The unchanged originals
remain Unsupported on both routes. This is diagnostic evidence for a future
implementation slice.
[Replay request](OPEN009-PREFLIGHT-REQUEST.json) ·
[Replay results](OPEN009-PREFLIGHT-REPLAY.json)

## Proposed implementation order

1. Qualify an explicit lax suffix on a sole inline root with a disjoint
   wildcard and distinct local leaf members. Add optional and bounded
   repeated members under count-based matching. Verify a missing required
   member, a reordered pair of nonadjacent repetitions, a third occurrence,
   and a declared member arriving after the suffix begins.
2. Admit document-scoped default projection for the qualified owner on both
   routes. Exercise explicit precedence, the original `appliesToEmpty="false"`
   and preservation of declaration and child value order. Replay the two
   original fixtures and compare with the frozen samples.

The relevant source for an adoption record is the dated XSD 1.1 Structures
Recommendation, particularly §3.4.2 (default mapping), §3.4.4.3 (suffix
boundary), §3.8.4.1.3 (unordered all paths) and §3.10.4.1 (wildcard assessment).
[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
