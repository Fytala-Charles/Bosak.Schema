# Typed local self-unique in idF012

## Implementation adoption

Use sections 3.3.4, 3.9.4.2, 3.11.2 through 3.11.4 and 3.11.6 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. The no-namespace route admits a bare root sequence with one unbounded global reference to explicit non-nillable xs:anyType, and a single local descendant unique selector with a self field. Every selected element must be a scalar leaf explicitly governed by xs:boolean or xs:decimal through xsi:type. Use the existing instance-type and scalar assessment rules, retain the original declaration, and expose the selected atomic type and assessed value.

Boolean and decimal values use separate value domains. Equivalent lexicals within each domain are duplicate values. The maximum remains unbounded in the schema and assessment supports sixteen selected leaves. Untyped or other selected types, xsi:nil, defaults, substitution groups, application attributes, and wider identity paths remain outside this slice.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

The unchanged idF012 catalog now assembles and compiles, and its original instance assesses Valid through both facades. Both readers expose the original children as Boolean and Decimal respectively. The frozen gap-focused replay reaches 55 matches, 22 assembly refusals and two compile refusals. Only idF012 changes outcome. All 748 earlier outcomes are preserved, with 747 matches and one Unsupported. Twelve controls cover equivalent lexicals within each type, different typed values, unsupported requests, scalar content boundaries, and the occurrence limit. [Exact source replay](TYPED-SELF-UNIQUE-RC-REPLAY.json)
