# Bounded string assertion facets

String-family simple-type restrictions now evaluate the supported equality, inequality, normalize-space and ends-with forms against the typed string in $value. The native integer and string assertion parsers share bounded tokenization, including XPath doubled quotes. Datatype whitespace handling precedes assertion evaluation. Explicit normalize-space affects the predicate and leaves the typed value intact. Inherited and local predicates both apply.

Four unchanged originals now compile and match their recorded expectations through both catalog facades.

| Original fixture | Assessment | Behavior exercised |
| --- | --- | --- |
| assert_021_2 | Invalid | Value equality sees preserved whitespace |
| assert_023_2 | Invalid | General equality sees preserved whitespace around a comment |
| assert_024_2 | Valid | Explicit normalize-space makes the comparison true |
| d4_3_15ii20i | Invalid | Suffix matching is case sensitive |

The frozen structural cohort now has 81 matches and 48 Unsupported. The other 744 frozen case results and all eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

The profile remains bounded to the recorded forms and does not add general XPath or anyURI assertions.

All 31,656 Release source tests passed (2,325 internal and 29,331 public).
