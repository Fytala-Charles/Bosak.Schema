# Complex simple-content castability adoption

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.4.2 and 3.4.6.3, for restriction over the named string-content base qualified in the attribute-retention slice. It applies the assertion facet to the derived simple content using XSD 1.1 Datatypes section 4.3.13 and XPath 2.0 section 3.10.3. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XSD Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) [XPath 2.0](https://www.w3.org/TR/2010/REC-xpath20-20101214/)

The native profile adds one assertion facet to the previously qualified restriction shape and admits only the existing string castability predicates for integer and double. It retains the original optional attribute declaration and existing representation limits. Local type alternative routing remains outside this slice.

Both facades validate the castable controls with equivalent XML and reject the noncastable controls. The original case still reaches the local alternative declaration refusal. All 806 frozen observations match the preceding candidate. [Direct controls](COMPLEX-CASTABILITY-CONTROLS.json) [Frozen replay](COMPLEX-CASTABILITY-REPLAY.json)

All 32,311 Release tests passed (2,363 internal and 29,948 public-consumer).
