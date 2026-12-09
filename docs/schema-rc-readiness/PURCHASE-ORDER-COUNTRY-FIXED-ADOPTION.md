# Omitted optional fixed country on purchase-order addresses

Adopts XSD 1.1 Structures sections 3.4.5.1 and 3.5.4 from the immutable 5 April 2012 Recommendation, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a. On the qualified named nested address shape, the single optional unqualified local country attribute of type xs:NMTOKEN uses its fixed value when omitted. Each fixed value retains its original declaration and owner. Detached export writes the schema lexical form on the corresponding address. Supplied attributes continue through the existing NMTOKEN checks and fixed-value equality. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

Both facades now validate four omission controls that previously reported Unsupported. Export writes the schema-supplied country on the correct address. The original addD001 validates with its supplied values. The fresh source audit stays at twenty-six matches in 79 cases. The 748 frozen case results and 28 catalog observations show no differences. [Replay and candidate hash](PURCHASE-ORDER-COUNTRY-FIXED-REPLAY.json)

All 32,872 Release tests passed, including 2,403 internal and 30,469 public consumer tests. The added proof covers both original owner paths, shared declaration identity, normalized values, retained lexical spacing and reassessment in both facades.
