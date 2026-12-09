# Repeated scalar choice union self-key experiment

Uses the 5 April 2012 [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.8.4, 3.11.4 and 3.11.6.2–3.11.6.3. The original idL091 fixture is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The profile covers a nonempty repeated choice of exactly two unbounded global references, one built-in string and one built-in decimal, with one union selector over those names and one self field. Every scalar is structurally validated and assessed in document order. Compare strings ordinally and decimals by exact value within their own types. The existing sixteen-scalar ceiling applies. XPath defaults, arbitrary unions, other branch types, and general repeated choice remain outside this experiment.

The prototype branches from the reviewed idF023 head `54edc9dade2bddb160a512a25ccb216f26eb78ae`, independently of the uncommitted id051 candidate. Both native facades reject the original idL091 instance. Only idL091 changes in the frozen gap replay, from 59 of 79 to 60 of 79 matches on this branch. All 748 earlier outcomes are preserved, with 747 matches.

Twenty-eight targeted controls pass through both facades and compilation entry points. They cover interleaved branches, repeated members of one branch, ordinal string comparison, decimal equivalence and signed zero, type separation, missing or malformed content, selector binding, and the sixteen-scalar capacity.

The complete Release suite passed all 33,148 existing tests (2,412 internal and 30,736 public-consumer). Repository documentation validation also passed.

Fifteen permanent consumer tests cover both native facades through direct and catalog compilation. They verify physical order and atomic kinds, typed equality, required content, union name binding, and the sixteen-scalar ceiling.

The Release suite with the permanent tests passed all 33,163 tests (2,412 internal and 30,751 public-consumer). Repository documentation validation passed.

The delivery patch is based on accepted main at `9317ee6f7cfe3de00e96aa087dc1d7d3fe29ac96`. PR #186 preserved the tested id051 tree `70229d697b51f98cc3a4892d3ed656fd031725bc`. In the combined test worktree, the frozen replay reaches 62 of 79 gap-focused matches and 747 of 748 earlier matches. All 33,171 tests pass (2,412 internal and 30,759 public-consumer).

After moving onto accepted main, a fresh zero-warning Release build and all 23 focused id051 and idL091 tests passed. Both frozen replay outputs were byte-identical to the combined qualification.
