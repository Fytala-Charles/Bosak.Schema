# Bounded inline all suffix adoption

Recorded before implementation on 12 December 2026 against Schema main
`89ada6988ed4a34bd1335900d9218a8f22d8a979` with the qualified local inline
sequence suffix candidate as the working baseline.
[Baseline qualification](INLINE-LAX-SUFFIX-QUALIFICATION.json)

The immutable specification is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
This slice applies §3.4.2 (explicit and document default mapping), §3.4.4.3–4
(suffix and attribution), §3.8.4.1.3 and §3.9.4.2 (unordered particle
validation), and §3.10.4.1 (lax wildcard).

The bounded profile covers a sole inline element-only root with a nonempty
required `all` group of distinct local anyType leaf declarations, each with
minimum zero or one and maximum one or two. The explicit lax suffix
wildcard must be disjoint from declared names. Counts and state stay in
physical order across nonadjacent repetitions. Once suffix consumption starts,
later declared members are invalid. The same owner can inherit its source
document's lax suffix default, with explicit open content taking precedence.
The existing 16-child open-content limit and leaf restrictions apply.

The [preflight](OPEN009-PREFLIGHT.md) records the separate fixture pin and
the behavior of the original pair before adoption.

## Local verification

Seven explicit-suffix controls passed before default projection was added.
The complete focused suite has 13 tests, including nonadjacent repetitions,
an exceeded maximum, a missing required member, a return to declared content
after the suffix begins, and explicit precedence on both routes.

The original positive and negative `open009` instances match through both
facades on direct and closed-catalog compilation. The fixture copies match
the [upstream manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) and retain the
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT).
The broader replay improved from 8 to 10 matches out of 35. Only the original
pair changed. The earlier and gap-focused replays retained 747 of 748 and
79 of 79 matches, respectively. [Candidate replay](OPEN009-CANDIDATE-REPLAY.json)

The Release build succeeded with zero warnings. All 33,357 source tests
passed. The unsigned local package `0.56.0-beta.11.4` passed all 30,941
package-only consumer tests using a fresh cache, retaining all 30,928 names
in the preceding candidate. The same Schema DLL ran in source, the restored
package and the replay runner. All nine Core 1.86.0 package and assembly
identities matched the preceding qualification. The public surface matches
signed beta.11 with 55 exported types and 663 reflected member entries.
[Qualification receipt](OPEN009-QUALIFICATION.json)
