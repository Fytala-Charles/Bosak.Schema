# Bounded document-default lax interleave adoption

Recorded before implementation on 12 December 2026 against Schema main
`89ada6988ed4a34bd1335900d9218a8f22d8a979` and the qualified local
`open009` checkpoint. [Baseline qualification](OPEN009-QUALIFICATION.json)

The immutable specification is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
This slice applies §3.4.2 (source default, omitted mode and explicit
precedence), §3.4.4.3–4 (interleave and attribution) and §3.10.4.1
(lax wildcard validation).

The scope is a source document containing one inline element-only root
with a nonempty sequence within the existing explicit lax interleave
profile. The original source default may specify interleave or omit mode.
An explicit declaration takes precedence. Existing disjointness, particle,
leaf, and 16-child limits apply. Empty owners, other compositors, catalog
composition and other processing modes do not expand in this slice.

The [preflight](INLINE-SUFFIX-FOLLOW-UP.md) records the fixture pin and the
results that isolated the default routing guard.

## Local verification

The original valid and invalid fixtures now match through both native
facades and both compilation routes. The omitted-mode control matches the
same pair. Tests also cover wildcard children before and between declared
particles, a missing required child, rejection of a wildcard namespace,
and explicit precedence. The unchanged fixtures match the
[upstream manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) and retain the
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT).
The receipt maps local fixture names to the shared upstream instance paths.
Eight additional compile observations confirmed that empty sequences, a
strict default, an overlapping wildcard and a second global declaration
remain Unsupported on both routes.

The exact-package replay moved the broader sample from 10 to 12 of 35
matches. Only the original `open006` pair changed. The earlier and
gap-focused replays retained identical results at 747 of 748 and 79 of 79,
respectively. [Candidate replay](OPEN006-CANDIDATE-REPLAY.json)

The Release build passed with zero warnings. All 33,363 source tests passed.
The unsigned local package `0.56.0-beta.11.5` passed 30,947 package-only
consumer tests from a fresh cache, retaining all 30,941 prior names. The
source, restored package and replay runner used the same Schema DLL. The
nine Core 1.86.0 identities and the public surface of 55 types and 663
reflected member entries matched the prior qualification.
[Qualification receipt](OPEN006-QUALIFICATION.json)
