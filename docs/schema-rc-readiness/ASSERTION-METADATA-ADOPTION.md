# Versioning metadata on assertion facets

Recorded before implementation on 15 December 2026 on Schema base `9145d6f47c818625756cb52e323e0ff977322fac` with the [local scalar reference candidate](SELF-REFERENCE-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 4.2.2 defines the six conditional inclusion attributes and allows unrecognized attributes in the versioning namespace. Compare expanded names case-sensitively. Ignore unknown versioning metadata only on XSD assertion facets without emitting the optional warning. Preserve version bounds, empty availability tests, refusal of nonempty availability conditions and existing limits on other elements.

The [original replay](SELF-REFERENCE-REPLAY.json) and [authored controls](SELF-REFERENCE-VERSION-RESULTS.json) precede this change. The original VC/vc_001 group comes from w3c/xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`.

## Local qualification

The unpublished 0.56.0-beta.11.55 [qualification receipt](ASSERTION-METADATA-QUALIFICATION.json) covers 33,746 source tests including 31,327 public tests repeated against the package. All passed. Public API comparisons with .54 and signed beta.11 retain 55 types and 663 members.

In the [unchanged sample replay](ASSERTION-METADATA-REPLAY.json) both sessions reject 3 and accept 10. Only these two outcomes changed from .54. The 43 cases now have 32 matches, 11 unsupported during assembly and zero mismatches. The separate 35-case gate, 79-case gap sample and 748-case earlier sample retain their prior results, including the [earlier notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

The [version controls](SELF-REFERENCE-VERSION-PROBES.json) and [results](ASSERTION-METADATA-CONTROLS.json) show that minVersion set to 2.0 removes the facet and admits both inputs. Lowercase minversion, a future marker and no marker retain the assertion.

## XML attribute controls

The [authored probes](ASSERTION-METADATA-XML-PROBES.json) and [results](ASSERTION-METADATA-XML-RESULTS.json) isolate five flat schemas using the open045 element sequence. Each uses six instances. These diagnostic variants do not count as original matches.

| Schema | Bare sequence | xml:lang on root or either child | Unqualified or foreign attribute on second child |
|---|---|---|---|
| Closed types | Valid | Unsupported | Unsupported |
| Explicit lax XML wildcard on second child | Valid | Unsupported | Invalid |
| Explicit lax XML wildcard on root | Unsupported at compilation | Unsupported at compilation | Unsupported at compilation |
| Referenced or default wildcard group | Unsupported at compilation | Unsupported at compilation | Unsupported at compilation |

First test the original XML attribute node and its type under a matching wildcard, alongside rejection on closed types. Then check root wildcard construction and group expansion. The [composition probes](SELF-REFERENCE-COMPOSITION-RESULTS.json) separately show that open044 requires support for restriction during redefine. Both original groups remain unsupported.
