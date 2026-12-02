# Bosak.Schema 0.56 integration candidate

The current main commit 4524099427b58692082dfb7632d2c8be8057dfca is an ancestor of the candidate implementation e93804bb5529bb993b1f8c17ff23b2a4b842f9d0. The proposed integration contains all 13 commits in the stack headed by PR 155. The independent documentation-only PR 143 is tracked separately. A merge-tree check produced the same tree as the candidate implementation, 24afa5f329550410fd1b1738b7fcf85acf94872a.

## Review scope

- Review explicit closed content, empty and mixed suffixes, default precedence, and bounded interleave as one open-content slice.
- Review repeated required particles and the catalog imports for empty complex types and attribute groups as prerequisites for open007 and open205.
- Review catalog default application at the declaring schema boundary. The unchanged open205 instances validate and fail in the expected places through both facades.
- Confirm the existing public API and Bosak 1.86.0 dependency pins remain compatible with the intended 0.56 release.

## Local package qualification

MinVer produced unsigned local version 0.56.0-beta.2.14 from the candidate source. The isolated consumer restore used the local package feed and cached dependencies. The restored package and the consumer output DLL match the packed bytes. The local package identity is recorded here for reproducibility.

The exact package DLL matched all 756 observations from the latest single-document and beta-scope replay. The 50-observation recovered-catalog replay had no harness errors. Its six changes relative to the historical recovery receipt are the two previously admitted vc004 observations and the four open205 observations across both facades. [Package catalog summary](PACKAGE-CATALOG-SUMMARY.json) [Frozen replay](REPLAY-SUMMARY.json)

After review and integration, build a versioned candidate from the merged commit and requalify it before publishing any 0.56.0-beta.3 artifacts.

The full package-consumer suite passed all 29,616 tests against the exact local package. The implementation source suite previously passed all 31,949 Release tests. The dependency pins and package project configuration match main.
