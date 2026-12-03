# Chameleon simple-content extension and attribute group

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 4.2.3 and F.1 describe chameleon inclusion and QName projection. Sections 3.4.2.2, 3.6.2 and 3.2.2 govern simple-content extensions, group references and attribute qualification. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits a named extension of a named simple type with one local attribute-group reference from the same chameleon document. The group contains direct built-in typed attributes, retaining source attribute form and explicit overrides. The private projection preserves source coordinates and rewrites only the validated component QNames. Restrictions, global attribute references, group nesting and foreign library projections remain outside the slice.

## Next recovered case

The inline ctE019 control still reaches the simple-content restriction attribute-use refusal. Qualify explicit attribute references and the effective attribute-use set under restriction in one document before extending the chameleon projection to its source. [Inline controls](../chameleon-wild012/NEXT-CASE-DIAGNOSTIC.json)

## Verification

All 31,971 Release tests passed (2,345 internal and 29,626 public). Four new tests cover both facades, original document coordinates, the two typed attributes, round-trip XML and rejection of an invalid integer value. Exactly two of 806 replay observations changed, both for the unchanged recovered ctE018 instance. [Replay summary](REPLAY-SUMMARY.json)
