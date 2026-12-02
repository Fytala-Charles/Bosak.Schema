# List restrictions in substitution groups

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Sections 3.3.6.1 and 3.3.6.3 apply derivation to direct affiliations and particle matching. Sections 3.16.6.3 and 3.16.6.4 define simple-type derivation and facet restriction. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits list members whose compiled restriction chain reaches the canonical list type of each head. It reuses existing list facets, item transport and bounds. Independently constructed lists do not establish ancestry merely by sharing an item type. Union derivation and explicit block or final on list declarations remain outside this slice. Schema-level block defaults apply to particle matching.

## Verification

All 31,790 Release source tests passed (2,330 internal and 29,460 public). Six new cases exercise both catalog facades. They cover transitive type ancestry, inherited and local length facets, ordered typed items, schema restriction blocking, direct assessment and unrelated list types. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
