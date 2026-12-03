# Empty redefine in native closed catalogs

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 4.2.4 permits an unresolved redefine when it contains no component definitions. When an empty redefine resolves, its source contributes components subject to the same namespace and chameleon rules used by the bounded include path. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#modify-schema)

The native closed-catalog slice admits a literally empty top-level redefine with a location permitted by the existing URI policy. An absent key contributes no components. A present key is visited through the existing include path. Redefinition of named components and annotation-bearing redefine remain outside this slice.

Both facades validate the original anyURI_a002 instance in the diagnostic schema retaining only the empty redefine directive. All 806 frozen observations match the preceding notation candidate. [Isolated control](ANYURI-REDEFINE-CONTROL.json) [Frozen replay](REPLAY-SUMMARY.json)

All 32,033 Release tests passed (2,353 internal and 29,680 public). Five new catalog cases run across both facades and three context timezones.
