# Closed choice and all substitution

The native matcher now accepts direct same-type substitution members in supported choice and all reference particles, in addition to sequence references. Choice selects one particle and validates its head and member names under the same occurrence bounds. All tracks the particle independently of the matched name, so a head and member cannot fill the same single occurrence twice. Both rules validate the original node against its actual global declaration.

The public tests cover valid alternatives, competing expanded names, incorrect fixed values, mixed choice alternatives, missing required particles and duplicate all occurrences. The native tests verify actual member declaration attribution when the head is abstract. The catalog replay confirms Valid and Invalid inputs for each compositor through both public facades.

All 748 frozen case rows and eight release-scope observations reproduced the previous candidate. The frozen structural cohort stays at 89 matches and 40 Unsupported. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Catalog replay](CATALOG-REPLAY.json)

The profile keeps its previous compositor, nesting and occurrence limits and the exclusions for derived member types, block controls, multiple or cross-namespace heads, and chains.

All 31,698 Release source tests passed (2,329 internal and 29,369 public).
