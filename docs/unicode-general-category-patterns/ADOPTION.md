# XSD Unicode general-category escape adoption

Recorded 1 December 2026 before implementation against Schema commit d5536e7eea81210d19bac67be4c7268cdd1fed55.

Sections 4.3.4 and G.4.2.2–4 of the [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#nt-catEsc), SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8, govern this change. Adopt all 36 category codes defined by productions [88]–[95], with the runtime Unicode database for scalar classification. A category complement inverts scalar membership. The surrogate code Cs is outside the XSD grammar and is Invalid. Valid block escape syntax still reports Unsupported within the bounded profile. Existing numeric lexical restrictions and work budgets apply.
