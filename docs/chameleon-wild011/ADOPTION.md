# Chameleon include of an empty wildcard owner

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 4.2.3 and F.1 describe chameleon inclusion. Section 3.10 defines wildcard namespace constraints and lax processing. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native catalog admits a no-namespace global element with an inline bare empty sequence and a lax negative attribute wildcard when included into the entry namespace under matching block defaults. The private assembly tracks original document URI, top-level ordinal and effective namespace. Original wildcard tokens are kept for compilation in the effective namespace. Foreign library owners, typed or derived owners, and element wildcards remain outside this slice.

The next recovered pair is wild012. Its unchanged positive instance is empty and its negative instance supplies a child in the excluded effective target namespace. First qualify the optional lax element wildcard in a single document, including a matching third-namespace child and occurrence checks. Then qualify the unchanged include. The published inline diagnostic already isolates the missing element-particle support. [Inline controls](../schema-beta3-published-baseline/wildcard-controls.json)

## Verification

All 31,953 Release tests passed (2,337 internal and 29,616 public). Four new tests verify the unchanged pair through both facades and check the original document coordinates. Exactly four of 806 replay observations changed, all for the recovered wild011 pair. Both positive observations preserve equivalent XML. [Replay summary](REPLAY-SUMMARY.json)
