# Redefinition and restricted open content in open042

The unchanged open042 pair stops at the nonempty composition directive guard. Removing the default retains that assembly refusal. Both public facades agree across 42 observations over the original pair and 19 controls, with zero harness errors. [Inputs](REDEFINE-OPEN-CONTENT-PROBE-REQUEST.json) [Outcomes and exact binary hashes](REDEFINE-OPEN-CONTENT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Include the original target in place of redefine | Assembly succeeds. Compilation refuses the named interleave type with a bare empty sequence. |
| Remove that empty sequence from the base | Both original instance expectations match. The base also accepts a child in an unrelated foreign namespace under beta. |
| Bind the restriction to a separately named copy of the base and keep the default | Assembly refuses the default on a complex-content restriction. |
| Use the same restriction without the default | Assembly succeeds. Compilation refuses the restriction because the existing profile requires a direct sequence base with one attribute. An empty closed base reaches the same guard. |
| Model the narrowed suffix explicitly without a derivation | Both original expectations match. Beta rejects unrelated and local namespaces. The mixed root accepts matching suffix content after its declared sequence and rejects it before the sequence ends. |

The original negative fixture adds content under alpha only. It cannot distinguish the base wildcard from the narrower wildcard under beta. The unrelated-namespace control exposes that difference. The explicit suffix control verifies instance behavior alone. It does not establish a base-type relationship.

Next qualify a named lax interleave on a bare empty sequence while preserving the original base declaration. Then bind the empty complex-content restriction to that base and verify the default suffix from the redefining document before admitting the nonempty redefine. [XSD 1.1 Structures Recommendation, Â§Â§3.4.2, 3.4.6 and 4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Named interleave base adoption

The implementation adopts empty-sequence content mapping and open-content validation in §§3.4.2 and 3.4.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It extends the existing named lax interleave profile to accept a bare empty sequence after the open-content declaration. The original named type and empty-sequence input are retained. The existing wildcard, leaf and resource limits apply.

The include control now uses the unchanged base schema and matches both original instance expectations. Both facades accept two foreign wildcard children under beta, accept an unrelated foreign namespace under the broader base, and reject a local child. The frozen replay remains at 40 matches in 79 cases with all 158 observations unchanged. The nonempty redefine and narrower restriction remain to be qualified. [Frozen replay](REDEFINE-OPEN-CONTENT-BASE-RC-REPLAY.json)

## Separately named restriction adoption

The implementation adopts empty restricted content and the declaring schema default in §3.4.2.3.3, content restriction in §3.4.6.4 and wildcard namespace subset in §3.10.6.2 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers a separately named empty-sequence restriction of a named lax interleave base without attributes or explicit particles. The derived type can use a lax suffix with a finite namespace set contained in the base wildcard. With no applicable suffix, the restriction is closed. This slice retains the actual base type and leaves nonempty redefine admission for the next step.

Both public facades now match the original open042 instance expectations with the restriction materialized as a separately named type. The restriction preserves its actual base handle, rejects an unrelated or local namespace, and remains closed when appliesToEmpty is false. A direct restriction that widens the base wildcard reports Invalid. The frozen replay remains at 40 matches in 79 cases with all 158 observations unchanged. [Frozen replay](REDEFINE-OPEN-CONTENT-RESTRICTION-RC-REPLAY.json)
