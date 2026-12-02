# XSD name and nondigit pattern escapes

The bounded matcher now accepts all ten XSD multi-character escapes. This round adds the XML name-start and name-character escapes, their complements, and the nondigit escape.

The original SP-052 schema and instance now validate through both public facades. The NP-067 integer schema now compiles and its original digit instance is Invalid because \D excludes decimal digits. The original XML and schema strings are preserved in both cases.

The pattern matcher shares XML scalar predicates with existing QName and name-family lexical validation. XML name patterns include colon. NCName and QName part checks keep their existing colon restrictions. Supplementary-plane, combining-mark, punctuation and digit boundaries are covered. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json)

All 31,575 Release source tests passed (2,270 internal and 29,305 public). The 748 frozen conformance cases and eight release-scope observations reproduced the previous candidate results with zero errors.
