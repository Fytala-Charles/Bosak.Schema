# Closed sequence substitution

A supported sequence reference to a global head can now match the head and its direct same-namespace members with the same canonical simple type. An admitted member may explicitly name that type. The reference's shared occurrence bounds apply across head and member names. Each original node is assessed under its actual global declaration, including fixed values and abstract status.

The original authored substitution-separate and AE-090 cases now validate through both catalog facades with unchanged schema and instance inputs. The earlier head-reference control is now admitted. A competing sequence-name control preserves the overlap boundary. New public tests exercise mixed head and member occurrences, shared bounds, and invalid fixed values. A native proof verifies that a member replacing an abstract head retains the actual member declaration.

All 748 frozen case rows and eight release-scope observations reproduced the previous candidate. The frozen structural cohort stays at 89 matches and 40 Unsupported. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Historical authored replay](HISTORICAL-CATALOG-REPLAY.json)

The profile excludes derived member types, multiple or cross-namespace heads, chains, overlapping sequence names, and substitution during choice or all matching.

All 31,687 Release source tests passed (2,327 internal and 29,360 public).
