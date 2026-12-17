# Core review patch for advisor withdrawal

17 December 2026 | [Download patch](advisor-withdrawal.patch) | [Verification receipt](verification.json) | [Owner decision and PR](../CORE-ADVISOR-OWNER-DECISION.md)

**Preapproval artifact.** See [PR #512](https://github.com/Fytala-Charles/Bosak/pull/512) for the approved wording. The patch targets [Core 1.86.0 at 6a44484f](https://github.com/Fytala-Charles/Bosak/commit/6a44484fca7c04e5835dcb6bb30a3abd691fc587). It proposes allowing delivery of the complete validated value or refusal when only container membership is withdrawn after the final required positive answer. Later evaluations must check membership again, including inside the same operation. All guards remain in place.

## Pull request preparation

All six [GitHub checks](pr-512.json) passed on the submitted revision. Core then merged PR #512 at [2d0fae83](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7). All six [main checks](main-512.json) passed.

[Draft pull request body](PULL-REQUEST.md) for **docs: clarify advisor withdrawal during original-node delivery**. The live Core main reference matched the tested base on 17 December 2026. A separate Release build of the unmodified base reproduced the same 12 warnings at identical locations. All 111 language-server tests passed separately from the solution suite. The warning-free build item remains unchecked.

## Changes

- Add XML remarks to ISchemaAssessmentAdvisor.OwnsTypedValue and SchemaQueryOperation.Evaluate. Both remarks appeared in the generated XML documentation. Comparison of the two source files with the pinned base found only comments added.
- Update the Core integration guide and add a review note with rationale, limits and a focused test command.
- Add AdvisorWithdrawalTests to the Runtime test project using the existing Core fixtures. The 156 distinct xUnit cases match the [previous signed-assembly case inventory](../price-advisor-sequences/results.json). The tests permit either outcome in the late membership-only window. Delivery must be complete, in order and with duplicates preserved.

No implementation, package version, dependency, public signature or published artifact changes. The test advisor can withdraw container recognition independently. The [native provider review](../price-final-validation/README.md#what-the-shipping-provider-checks) explains why that distinction matters.

## Review and verification

Download the raw patch without newline conversion. In a clean detached checkout of the exact base with its pinned test fixtures, point `$patch` at the downloaded file. Check the revision and inspect the diff before applying locally.

```powershell
git rev-parse HEAD
git apply --stat $patch
git apply --check --whitespace=error $patch
git apply $patch
dotnet build Bosak.sln -c Release
dotnet test tests/Bosak.XPath.Runtime.Tests -c Release --no-build --filter FullyQualifiedName~AdvisorWithdrawalTests
dotnet test Bosak.sln -c Release --no-build
```

The patch passed an index check against the untouched revision and an independent application to clean base files. All five outputs matched the reviewed candidate after normalization of checkout line endings. The .NET 10.0.301 Release build completed with 12 warnings outside the changed files and zero errors.

All **26,906 tests passed** across ten projects on the full Release rerun, with zero skipped. The initial sandbox run had 45 database-provider failures when the local HTTP listener could not start. The rerun outside that sandbox passed all 47 database-provider tests. Both runs passed all 156 new cases within the 2,194 Runtime tests.

The manual XPath conformance runners were outside this documentation and test-only review. Recheck callback positions if rebasing onto changed delivery code. Integration and publication remain separate decisions.
