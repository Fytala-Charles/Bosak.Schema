# Local 0.56.0-beta.10 package checkpoint

The unsigned local candidate 0.56.0-beta.10.local.1 was built from the development changes over 75e1b918. The replay and package-only consumers loaded the exact DLL extracted from that archive. The nine Core archives match the verified beta.9 dependencies byte for byte. The isolated package-only suite passed all 30,657 tests. The Release source build finished with zero warnings and all 33,069 source tests passed.

| Frozen replay | Signed beta.9 | Local candidate |
| --- | ---: | ---: |
| Earlier sample with retained catalogs | 747 of 748 | 747 of 748 |
| Gap-focused sample | 7 of 79 | 51 of 79 |

Both native facades agreed on all 827 cases, with zero mismatches or harness errors. The earlier cohort keeps the one notation-related Unsupported. The gap-focused cohort has 26 assembly and two compile refusals. Its two new admissions since the prior development replay are idL053 and idL055.

## Remaining assembly work

| First refusal mechanism | Cases |
| --- | ---: |
| Identity path requires a prefixed child | 13 |
| Foreign component or no-namespace import | 6 |
| Schema attribute support | 3 |
| Chameleon element or library shape | 3 |
| Integer enumeration redefine shape | 1 |

The thirteen identity cases span eleven schema groups. The root-schema inventory finds two pairs with common path shapes. idG008 and idF005 select a local descendant uid and read its pid child. idL026 and idF012 use the same selector with a self field. Preflight idG008 and idF005 together to separate namespace binding from content-model and identity-scope requirements. The diagnostic records the first guard and may hide a separate blocker. The import failures are the next largest group. Select an import slice when a representative consumer catalog establishes the need.

The local package checkpoint supports review of the next beta. Publication and hosted qualification remain separate decisions.

[Replay and artifact identities](BETA10-LOCAL-QUALIFICATION.json)
