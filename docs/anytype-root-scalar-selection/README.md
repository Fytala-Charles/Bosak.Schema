# Atomic xsi:type selection for anyType roots

A global document root declared implicitly or explicitly as xs:anyType can now select a supported built-in atomic simple type via xsi:type. Assessment enforces the selected simple type?s lexical and content rules. The original element declaration retains component identity and nillability authority. The selected type governs the resulting value and schema annotation.

The unchanged upstream dtZ86723_2246.i fixture compiles and now assesses as Invalid through both catalog facades because its root selects xs:int and contains a child element. The datatype cohort rises to 586 matches and 12 Unsupported. The other 747 frozen results and all eight release-scope observations reproduce the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

AT-044, AT-048, KL-070 and AN-097 now validate. AT-045 and AT-049 compile and reject nonnumeric integer content. The original fixture schema and instance strings are preserved. Supplemental public cases cover child elements, ordinary attributes, non-nillable selection and the nested-selection boundary. A native proof checks the selected canonical xs:int component and original xs:anyType declaration.

All 31,638 Release source tests passed (2,325 internal and 29,313 public).
