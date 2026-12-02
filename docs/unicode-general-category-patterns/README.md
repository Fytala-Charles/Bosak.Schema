# XSD Unicode general-category patterns

The bounded matcher supports the 36 XSD general-category codes in positive and complement escapes. It classifies Unicode scalars using the runtime Unicode database. Character classes can combine category escapes with other permitted members under the existing work and capacity limits. Numeric lexical alphabets preserve the existing ASCII fast path for the positive Nd escape.

The original datatype case duration_pattern001_1103.v now compiles and validates, matching its upstream expectation through both catalog facades. The frozen datatype cohort now has 585 matches and 13 Unsupported. The other 747 frozen case results and all eight release-scope observations reproduced the previous candidate results with zero replay errors. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Two-facade duration replay](DURATION-REPLAY.json)

Four original authored contracts retain their XML and schema inputs. SP-050, TX-417-edge and unicode-outside now validate. NP-066 compiles and rejects its integer digit at assessment. Internal eager compilation tests retain their original category stimuli and add block refusal controls. The numeric-pattern proof now verifies Unicode Nd on the general route and ASCII on the numeric route.

Unicode block membership and character-class subtraction remain open.

All 31,603 Release source checks passed (2,298 internal and 29,305 public).
