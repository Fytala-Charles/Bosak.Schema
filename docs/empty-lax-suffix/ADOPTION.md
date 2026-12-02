# Explicit lax suffix on an empty sequence

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.4.2, 3.10.1 and 3.3.4 describe suffix matching, lax wildcard processing and element assessment. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits explicit lax suffixes on the supported bare empty-sequence owner. Matching declared children retain atomic assessment. Undeclared children are limited to text-only leaves with namespace declarations or supported location hints. Nested, attributed or instance-typed undeclared nodes, nonempty lax prefixes, skip and schema defaults remain outside this slice.

The 12-row diagnostic replay confirms that removing only the schema default allows both unchanged instances to be assessed with their expected Valid and Invalid outcomes. The original schema still reports Unsupported at compilation. [Diagnostic replay](DIAGNOSTIC-REPLAY.json)

The next implementation step is to admit the schema-level default when every affected owner is explicitly governed, then qualify the unchanged open010 pair through both facades. Cases where a default actually applies require separate coverage.

## Verification

All 31,867 Release tests passed (2,331 internal and 29,536 public). Five new controls cover both facades and the existing 120 focused cases still pass. All 756 conformance and beta-scope replay observations matched the strict-suffix baseline. [Replay summary](REPLAY-SUMMARY.json)
