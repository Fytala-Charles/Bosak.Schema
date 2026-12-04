# Adopted extended inherited integer type table

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.9.1–3.9.2 and 3.9.4 for occurrences, 3.3.4.1 and 3.3.5.6 for selection and inheritance, and 3.12.2–3.12.4 for type alternatives. XPath 2.0 (14 December 2010), section 3.5.2 governs the comparison. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XPath 2.0](https://www.w3.org/TR/2010/REC-xpath20-20101214/)

The previously admitted integer selector can run on a sole extended complex particle whose fixed text-only leaf and ordinary parent attribute fit the existing subtree budget. This combines the preceding occurrence and selector contracts. The declared maximum, native representation ceiling, and per-owner selector context keep their respective checks. The leaf contributes at most one scalar under either selected branch and under the anyType fallback. [Occurrence profile](OCCURRENCE-ADOPTION.md) [Selector profile](FINITE-CTA-ADOPTION.md)

Both facades validate the unchanged s3_12v11 schema and instance and export equivalent XML. This is the only outcome change among 806 frozen observations. The controls verify independent owner selection through 16 repetitions, Unsupported at native capacity, and Invalid beyond the declared finite maximum. [Original and authored controls](EXTENDED-CTA-CONTROLS.json) [Frozen replay](EXTENDED-CTA-REPLAY.json)

All 32,246 Release tests passed (2,360 internal and 29,886 public). Six authored cases run through both facades and the existing identity proof also runs against the unbounded form.
