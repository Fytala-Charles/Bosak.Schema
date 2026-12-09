# Local attribute key over a repeated nillable owner

## Implementation adoption

Use sections 3.3.4, 3.9.4.2 and 3.11.2 through 3.11.4 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. The no-namespace profile admits one local descendant key with an attribute field on a bare sequence containing one unbounded global element reference. The original owner is an inline empty complex type with exactly one optional unqualified string attribute and may be nillable. The reference keeps its unbounded schema maximum, with assessment limited to sixteen owners.

Nilled owners still assess declared attributes. The selected key field is the attribute value, so an absent attribute is Invalid even on a nilled owner. Distinct string values retain significant whitespace and duplicate values are Invalid. Nilled content, unrelated attributes, value constraints, schema defaults, and broader complex nillability remain outside the admitted shape.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

The original idG009 catalog assembles and compiles through both facades and its unchanged invalid instance is rejected for a missing key field. Eleven focused controls cover present and missing attributes, duplicate values, significant whitespace, nilled owners with and without the key attribute, invalid nilled content and undeclared attributes, and the sixteen-owner capacity. The gap-focused source replay reaches 56 matches, 21 assembly refusals and two compile refusals. Only idG009 changes outcome. All 748 earlier outcomes are preserved, with 747 matches and one Unsupported. [Preflight and exact source replay](LOCAL-ATTRIBUTE-KEY-RC-REPLAY.json)
