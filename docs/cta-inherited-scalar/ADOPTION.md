# Adopted inherited scalar type alternative profile

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2.1?3.2.2 govern inheritable attribute declarations and uses. Sections 3.3.4.1 and 3.3.6.1 govern selection and substitutability. Section 3.3.5.6 governs inherited attributes. Sections 3.12.2?3.12.4 govern alternative representation, restricted XPath, and the attribute-only evaluation context. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice recognizes one direct local sequence declaration with an explicitly declared `xs:integer` fallback and one tested `xs:nonNegativeInteger` alternative, which is an existing built-in restriction of the fallback. One explicit optional unqualified `xs:string` attribute on the anonymous root complex owner supplies the discriminator. A bounded unprefixed attribute-to-string equality sees that original attribute value when present. Selected child facts keep the physical node and declaration and carry the selected built-in type. Inheritance adds no attributes to child output or child attribute values.

This first route admits an attribute-free scalar child and omits general XPath, explicit default branches, multi-level or defaulted inheritance, named owners, value constraints, and child `xsi:type`. Existing sequence and instance capacities apply. [Preflight and controls](NEXT-CONTRACT.md)

The selector grammar accepts an ASCII unprefixed attribute name and a matching-quote string literal without embedded quotes. It compares the original XML attribute value ordinally and preserves lexical whitespace.

Both native catalog facades compile the unchanged original schema and reach its expected Valid and Invalid outcomes. The selector-sensitive negative child is Invalid under inherited kind="NNI" and Valid with fallback. The frozen replay records two matching original admissions and two diagnostic changes on the still-unsupported adjacent CTA cases. [Candidate controls](CANDIDATE-CONTROLS.json) [Frozen replay](REPLAY-SUMMARY.json)

All 32,115 Release tests passed (2,355 internal and 29,760 public). Seven authored cases run through both facades and two internal checks verify governing type, declaration identity and the absence of synthesized child attributes.
