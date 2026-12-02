# Closed import of named empty complex types

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2 and 3.4.4.2 define named empty complex types and their validation. Section 4.2.6 defines references across schema namespaces. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native catalog admits a foreign named complex type containing no schema content beyond admitted annotations. Its actual namespace comes from the declaring catalog document. Foreign defaults, attribute groups, nonempty types, foreign chameleon complex projection and public component provenance remain outside this slice.

The 24-row open205 diagnostic replay confirms that both catalog facades now assemble and compile the variant that omits the root default and retains only the original foreign complex type. Its two instances still return Unsupported at assessment. The intact catalog still returns Unsupported at assembly. The next slice is bounded foreign attribute-group lookup with original attribute qualification. Application as a schema default also requires preserving the declaring context so the entry default does not leak onto the foreign type. [Diagnostic replay](OPEN205-DIAGNOSTIC.json)

## Verification

All 31,941 Release tests passed (2,333 internal and 29,608 public). Four new catalog contracts run through both facades at three context timezones. They cover a local type-name collision, local and global references, child rejection under an empty type, and refusal of an unqualified reference to a foreign type. All 756 conformance and beta-scope replay observations matched the baseline. [Replay summary](REPLAY-SUMMARY.json)
