# Owner decision on advisor withdrawal

17 December 2026 | [Core PR #512](https://github.com/Fytala-Charles/Bosak/pull/512) | [Decision brief](CORE-ADVISOR-ADOPTION-DECISION.md)

The owner approved the bounded withdrawal rule and authorized submitting the documentation and regression cases for Core review. The owner subsequently authorized merging the PR and verifying main. Publication remains separate.

## Approved rule

Each original-node evaluation must reauthorize typed container membership. A negative answer prevents delivery. If only container membership is withdrawn after its final required positive answer, the current evaluation may refuse or deliver the complete validated value. All remaining checks still apply. The next evaluation must refuse while membership is absent, including in the same Run. No partial sequence may be delivered.

This clarification applies to the existing assessor-bound XPath original-node profile. It makes no change to execution logic or public signatures. The [original-node policy](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-node-atomization-policy/POLICY.md#L30-L52) remains the basis. Stronger coordination of withdrawal with delivery is outside this decision.

## Submission and verification

- Base [6a44484fca7c04e5835dcb6bb30a3abd691fc587](https://github.com/Fytala-Charles/Bosak/commit/6a44484fca7c04e5835dcb6bb30a3abd691fc587) was verified against live main before submission.
- Review head [4c1650ed6604593507b0360d5608e3710f2e11f6](https://github.com/Fytala-Charles/Bosak/commit/4c1650ed6604593507b0360d5608e3710f2e11f6) changes five files on `docs/advisor-withdrawal-contract`. The two source files change only comments. The test file adds 156 cases.
- The [original patch](core-advisor-patch/advisor-withdrawal.patch) remains the preapproval artifact. Its SHA-256 matched the [local receipt](core-advisor-patch/verification.json). Reapplication and comparison to the review head verified identical C# content after normalizing checkout line endings. Only approval wording changed in Markdown.
- The local candidate passed 26,906 solution tests. All 111 language-server tests passed separately. The unmodified base reproduced the same 12 build warnings. The preapproval [case matrix](price-advisor-sequences/README.md) records the signed-assembly observations.

## Pre-merge GitHub verification

All six [checks on the submitted revision](core-advisor-patch/pr-512.json) passed on 17 December 2026. GitHub reported PR #512 open and mergeable. This records the state at verification. No merge or publication was performed.

- [XSLT wrapper controls (Windows)](https://github.com/Fytala-Charles/Bosak/actions/runs/49994881378/job/154107023779)
- [schema-source-integration](https://github.com/Fytala-Charles/Bosak/actions/runs/49994881415/job/154107024187)
- [Standalone XSLT 3.0 (pinned basic profile)](https://github.com/Fytala-Charles/Bosak/actions/runs/49994881377/job/154107023359)
- [Build & test (net10.0)](https://github.com/Fytala-Charles/Bosak/actions/runs/49994881378/job/154107023850)
- [VS Code highlighting](https://github.com/Fytala-Charles/Bosak/actions/runs/49994881378/job/154107023794)
- [Release artifact and workflow controls](https://github.com/Fytala-Charles/Bosak/actions/runs/49994881378/job/154107023398)

## Merge and post-merge verification

[Core PR #512](https://github.com/Fytala-Charles/Bosak/pull/512) merged into main on 17 December 2026 at 07:09:52 UTC. Merge commit [2d0fae83352a1d065ec01a63b2fac89df76d37f7](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7) has the reviewed base and head as its two parents. Its Git tree matches the PR head exactly.

All six [post-merge checks](core-advisor-patch/main-512.json) passed on this commit.

- [CI](https://github.com/Fytala-Charles/Bosak/actions/runs/49998218650) passed 26,906 solution tests and 111 language-server tests with zero failures or skips.
- [Open Schema integration](https://github.com/Fytala-Charles/Bosak/actions/runs/49998218662) passed.
- [Pinned standalone XSLT 3.0](https://github.com/Fytala-Charles/Bosak/actions/runs/49998218653) recorded 10,221 passed, 0 failed and 4,380 skipped in the basic profile.

This merge changes documentation and regression coverage only. No package was published and no Schema dependency pin changed.
