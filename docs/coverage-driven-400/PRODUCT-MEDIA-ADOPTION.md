# String and date extensions of the abstract media type

Adopts XSD 1.1 Structures ??3.4.2.3?3.4.2.4, 3.4.6.2 and 3.3.4.5 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds one concrete element-only extension over the admitted abstract direct product extension. It appends required string and date particles and retains the original ancestor particles, optional ID use and direct base links. The repeated choice retains its shared 24-scalar budget and document-wide ID validation. Additional extension levels, other content shapes and extensions of a concrete intermediary remain outside this slice.

Both facades validate the unchanged W3C fixture and preserve equivalent XML. The controls reject duplicate and malformed inherited IDs, invalid dates and missing inherited children. The original fixture is the only change among 806 frozen observations. [Facade controls](PRODUCT-MEDIA-CONTROLS.json) [Frozen replay](PRODUCT-MEDIA-REPLAY.json)

All 32,760 Release tests passed (2,368 internal and 30,392 public-consumer), including twelve new facade checks.
