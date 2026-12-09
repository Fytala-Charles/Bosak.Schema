# Local beta.10 package qualification, second checkpoint

The unpublished 0.56.0-beta.10.local.2 package contains the typed self-unique changes on top of source commit 2a6993ac. Both replay facades and the isolated consumer use the DLL extracted from this exact archive. The nine Core archives match the verified beta.9 dependencies byte for byte. Reflection against the signed beta.9 DLL shows the same 55 exported types and 663 public member rows. The original invoice workflow passed through both facades, including typed reads, XML export and document lifetime controls. All 30,684 package-only tests passed. The run preserves all 30,657 prior consumer names and adds 27. The corresponding source suite passed all 33,096 tests.

| Frozen replay | Signed beta.9 | Local candidate 1 | Local candidate 2 |
| --- | ---: | ---: | ---: |
| Earlier sample with retained catalogs | 747 of 748 | 747 of 748 | 747 of 748 |
| Gap-focused sample | 7 of 79 | 51 of 79 | 55 of 79 |

Both facades agreed on all 827 cases, with zero mismatches or harness errors. The candidate reproduces all final source outcomes. Four cases improve over candidate 1, namely idG008, idF005, idL026 and idF012. The earlier cohort keeps the notation-related Unsupported. The gap-focused cohort has 22 assembly and two compile refusals.

| Remaining assembly first refusal | Cases |
| --- | ---: |
| Identity path requires a prefixed child | 9 |
| Foreign component or no-namespace import | 6 |
| Schema attribute support | 3 |
| Chameleon element or library shape | 3 |
| Integer enumeration redefine shape | 1 |

The next release step is source review and hosted preparation using the accepted source tree and controller pins. The existing invoice workflow passes on this exact package. A representative consumer catalog is still needed to prioritize import expansion against the remaining identity-path group.

[Exact package, replay and API evidence](BETA10-LOCAL2-QUALIFICATION.json) [Prior local checkpoint](BETA10-LOCAL-QUALIFICATION.md) [Hosted prerequisites](BETA10-HOSTED-REVIEW.md)
