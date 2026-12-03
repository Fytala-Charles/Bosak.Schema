# Unresolved include in native closed catalogs

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 4.2.3 directs processors to omit the inclusion when its location fails to resolve. Section 5.3 covers missing subcomponents. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#compound-schema)

Both native catalog facades omit an include only after the location passes the existing URI checks and its canonical key is absent. Resolution uses supplied catalog keys exclusively. The native compiler still requires components needed by the assembled schema and the bounded profile does not expose partial assessment or deferred QName resolution. Present targets retain all existing checks. The legacy include-only assembly helper keeps its strict catalog contract.

Both facades validate the original anyURI_a002 instance in the diagnostic schema retaining only the unresolved include. Across 806 frozen observations, 16 assembly refusals become compilation refusals for absent declarations. The compile and assessment outcomes stay the same. The chameleon boundary test now checks successful assembly followed by refusal of the unresolved root type. [Isolated control](ANYURI-INCLUDE-CONTROL.json) [Frozen replay](REPLAY-SUMMARY.json)

The existing CI-067 schema and instance are preserved. Both facade expectations now require successful decimal assessment when the version filter retains a missing include and the entry already supplies the governing declaration.

All 32,063 Release tests passed (2,353 internal and 29,710 public). Five new catalog cases run across both facades and three context timezones.
