# Local validation for Bosak.Schema

From the repository root, use PowerShell 7. Commands stop on failure and print step timings.

| Command | Scope |
|---|---|
| `pwsh ./tools/validate-local.ps1` | Quick checks documentation and runs `Bosak.Schema.Tests` by default. |
| `pwsh ./tools/validate-local.ps1 Full` | Restore, Release build, solution tests and project checks. |
| `pwsh ./tools/validate-local.ps1 Release` | Local package or release verification. |

For a different Quick target, pass `-TestProject tests/Bosak.Schema.Tests/Bosak.Schema.Tests.csproj` with the desired path. A `-Filter` without a project searches the solution. Quick requires at least one executed test in the TRX results.

Quick reports documentation warnings. Full and Release require strict documentation checks. Release packs the public Schema solution and verifies the local NuGet archives. Consumer qualification, API acceptance and publication remain separate.

Restore may contact configured package feeds. Local verification does not push, dispatch workflows or publish packages. Required independent checks still apply. Follow [project instructions](../AGENTS.md).
