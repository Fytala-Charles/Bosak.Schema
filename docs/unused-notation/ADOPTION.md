# Unused notation declarations in native schemas

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.14.1, 3.14.2 and 3.14.6 define the notation component, its representation, and required identifier properties. XML 1.0 Fifth Edition production 13 defines the admitted public identifier repertoire. [XSD Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XML Recommendation](https://www.w3.org/TR/2008/REC-xml-20081126/#NT-PubidChar)

The native slice checks unused top-level notation declarations with a name and a public or system identifier. Identifiers remain inert and trigger no resource acquisition. The slice supports neither NOTATION-typed values nor PSVI projection. Public identifiers outside the XML repertoire remain unsupported while the upstream fixture expectation is reviewed.

## Verification

Both native facades compile and validate the original instance in diagnostics that retain only the notation and either replace its public identifier with ASCII or omit the public identifier. Retaining the fixture public identifier returns Unsupported at compilation. [Notation controls](ANYURI-NOTATION-CONTROLS.json)

The frozen replay preserves all 806 outcomes. Seven original NOTATION datatype observations proceed from the declaration-shape refusal to the value-type refusal. The unchanged anyURI_a002 catalog remains Unsupported. [Frozen replay](REPLAY-SUMMARY.json)

All 32,003 Release tests passed (2,353 internal and 29,650 public). Five structural cases exercise both facades.

The December 10 review records the same upstream expectation discrepancy in the 748-case earlier sample and supplies five fresh controls. [Earlier-sample disposition](EARLIER-SAMPLE-DISPOSITION.md)
