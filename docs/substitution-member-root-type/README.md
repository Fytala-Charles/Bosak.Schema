# Global substitution member type inheritance

An untyped global member with a single same-namespace head in the closed schema now reuses the head's admitted simple type. The member retains its own declaration identity, name, flags and value constraints. A directly assessed abstract head is still invalid. The independent member uses the head's type facets, and can supply a value different from the head's fixed value.

Both unchanged typeDef00204m1 instances now reach their expected outcomes through both catalog facades. The Boolean member validates for the positive case and rejects the negative case. The frozen structural cohort now has 89 matches and 40 Unsupported. The other 746 frozen case rows and all eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

Particle references to affiliated heads remain Unsupported. The slice covers one non-affiliated simple-typed head and excludes explicit member types, multiple heads and cross-namespace affiliations. A native proof verifies canonical type reuse and independent declaration identity. Public tests cover valid and invalid member content, abstract heads, missing heads, and the head-particle boundary.

All 31,680 Release source tests passed (2,326 internal and 29,354 public).
