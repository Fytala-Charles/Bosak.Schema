# XSD Unicode block escape adoption

Recorded 1 December 2026 before block implementation against Schema commit 0a4459744bc4cc5e226df195c1e1694d6a572806.

The [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#nt-IsBlock), SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8, defines block syntax and matching in Appendix G.4.2.3–4. This implementation uses the [Unicode 17.0.0 block table](https://www.unicode.org/Public/17.0.0/ucd/Blocks.txt), original download SHA-256 c0edefaf1a19771e830a82735472716af6bf3c3975f6c2a23ffbe2580fbbcb15. Block names are case-sensitive with whitespace and underscores removed from table names and hyphens retained. The historical Greek, CombiningMarksforSymbols and PrivateUse names listed by XSD are supported. Both forms of a syntactically valid unknown block match all characters, following the default in G.4.2.4. The optional block-name warning is not emitted by this bounded matcher. Existing pattern limits apply.

The data is distributed under [Unicode License V3](https://www.unicode.org/license.txt). The included notice has SHA-256 e7a93b009565cfce55919a381437ac4db883e9da2126fa28b91d12732bc53d96. The Apache-2.0 implementation embeds both the original data table and its notice.
