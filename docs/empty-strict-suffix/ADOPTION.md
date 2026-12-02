# Explicit strict suffix on an empty sequence

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.4.2.3 defines how explicit open content adds a wildcard to an otherwise empty content type. Section 3.4.4.2 defines suffix validation after the declared particle. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits the existing explicit strict suffix on an inline global root with a bare empty sequence. It retains the existing wildcard namespace checks, requirement for original global atomic declarations, and assessment capacity. Schema defaults, lax suffixes and other empty compositor shapes remain outside this slice.

The frozen open010 diagnostic was repeated across all 12 rows. Removing the default and switching the explicit wildcard to strict now suffices for compilation with the sequence still empty. Both original inputs remain unsupported. The two diagnostic instances fail assessment under strict processing because the wildcard children do not have matching original global declarations. [Diagnostic replay](DIAGNOSTIC-REPLAY.json)

The next implementation target is an explicit lax suffix without a schema default. Reuse the native representation for undeclared elements only where it preserves node identity and typed reads. Keep declared scalar wildcard children subject to their global declarations. Then add the schema-default precedence needed by the original pair.

## Verification

All 31,857 Release tests passed (2,331 internal and 29,526 public). Four new cases exercised both facades, covering an empty instance, a typed suffix child, an invalid declared child and an undeclared child. All 756 conformance and beta-scope replay observations matched the closed-content baseline. [Replay summary](REPLAY-SUMMARY.json)
