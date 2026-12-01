# XSD name and nondigit escape adoption

Recorded 1 December 2026 before implementation against Schema commit a16d30ecf12892f41a79d9d296d1b2dcd1dd74f7.

The [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#nt-MultiCharEsc), SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8, defines these escapes in sections 4.3.4 and G.4.2.5. The XML name escapes follow productions [4] and [4a] from [XML 1.0 Fifth Edition, 26 November 2008](https://www.w3.org/TR/2008/REC-xml-20081126/#sec-common-syn), matching the existing native XML name ranges and including colon. Uppercase escapes complement their lowercase forms. The nondigit complement uses the runtime Unicode database. Existing pattern limits apply. General category escapes and class subtraction remain outside this adoption.
