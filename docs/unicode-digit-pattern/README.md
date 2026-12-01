# Unicode digit escape candidate

The 0.56.0 beta-scope replay classified the repository's original SKU schema as Unsupported in both catalog facades. Its `[A-Z]{3}-\d{4}` pattern now compiles and validates `ABC-1234` through both facades, with a round-trip XML comparison. The schema and the original release-scope replay inputs are unchanged. [Specification adoption](ADOPTION.md) · [Candidate catalog replay](BETA-SCOPE-RESULTS.json)

The bounded pattern automaton matches `\d` against Unicode decimal digits using `Rune.IsDigit`. Probes cover ASCII, Arabic-Indic and supplementary-plane digits, an incorrect count, a letter, and a superscript number outside the decimal-digit category. Native automaton tests cover positive and negative character classes. Numeric lexical alphabets still lower the escape to ASCII; general category escapes on other routes and `\D` remain outside the candidate.

Four historical authored rows preserve their schema and instance payloads and reconcile their expectations. The single-text SKU compile test now checks for an admitted session.

| Existing row | Candidate compile | Candidate assessment |
| --- | --- | --- |
| Simple roots SR-024 | Valid | Valid |
| String patterns SP-051 | Valid | Invalid |
| Date patterns `unsupported` | Valid | Invalid |
| Boolean chains `unsupported-local` | Valid | Invalid |

The Release source suites passed all 31,548 checks (2,243 internal and 29,305 public). Six SKU theories each exercise both catalog facades, and five automaton theories exercise character classes.

The 748 frozen case rows compare identically with the qualified reference outputs, including first refusal reasons. The pilot has 21 matches, the structural samples have 75 matches and 54 Unsupported, and the datatype sample has 584 matches and 14 Unsupported. There are zero replay errors. [Replay hashes and counts](REPLAY-SUMMARY.json). The eight catalog observations change only for the two SKU facade rows. Both invoice outcomes and the orders refusal repeat the prior observations.

The source-built Schema DLL used for all replays has SHA-256 `c925b048f3fafb5157f7efb680d3f2f385685aa2d9bc505b0115b4f687a38b82`. The branch is `experiment/schema-unicode-digit-pattern` based on merged 0.56.0 scope at `c90177d6c524c1063fa521c37495819f38c469b3`. Package qualification and release designation remain separate.
