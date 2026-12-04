# Adopted integer parity assertion

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.13.2 and 3.13.4.1?3.13.4.2, and XQuery 1.0 and XPath 2.0 Functions and Operators (14 December 2010), section 6.2.6. The parity comparison uses the exact assessed integer. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XPath 2.0 Functions and Operators](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/#func-numeric-mod)

The native nested sequence profile admits a single assertion of the form child-name mod 2 = 0 on an element-only owner with one required, non-nillable local xs:integer child. The unprefixed child name resolves using the assertion's XPath default namespace. It checks the existing scalar after local validation. General arithmetic, other divisors, optional or repeated children, inherited selectors, and complex-extension support remain outside this slice.

Both facades accept the direct sequence control with an even child and reject the equivalent odd child. The original typeAlternatives_004 schema and the named extension control still return Unsupported. All 806 frozen observations match the scalar CTA candidate. [Isolated controls](PARITY-CONTROLS.json) [Frozen replay](PARITY-REPLAY.json)

All 32,143 Release tests passed (2,355 internal and 29,788 public). Fourteen authored cases exercise both facades, including signed and wide integers, lexical invalidity, capacity refusal, and the XPath default namespace.
