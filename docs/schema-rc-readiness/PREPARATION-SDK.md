# Preparation SDK verification

16 December 2026

This controller change targets future preparation runs. It leaves the [beta.12 preparation](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/49786432180), its package, tag and manifest unchanged. The earlier local and hosted assemblies reported different regex generator versions. The installation log alone does not establish which SDK built the hosted artifact.

## Preparation controls

The [release workflow](../../.github/workflows/release.yml) copies the [release-only SDK policy](../../.github/release/global.json) to the preparation workspace root before setup. This is the working directory for dotnet commands. The policy requires stable SDK 10.0.301 with roll-forward disabled. The checkout under source retains its original developer settings.

Before compilation, the controller compares both dotnet --version and the source project's MSBuild NETCoreSdkVersion to the exact pin. Any mismatch stops preparation. The qualification artifact includes sdk.json with both values and the policy. The build uses ContinuousIntegrationBuild and separate compiler mappings for source and output roots to keep Source Link documents and PDB paths consistent. The publication job, manifest format and source-identity checks are unchanged.

To change SDK versions, review the policy and the independently expected version in the release tests together. Repeat the two-checkout comparison and verify the downloaded qualification receipt.

## Local verification

Two clean checkouts of tagged source `8430f069f86a9b903d3e5d9508267bdaaf3ce770` used distinct output paths on one Windows host. PathMap alone left different physical checkout paths in the Source Link document map. With the workflow settings, both Release builds selected 10.0.301 through the CLI and MSBuild and produced matching files.

| File | SHA-256 |
| --- | --- |
| Bosak.Schema.dll | `dded4b0263dcc5a5085fd07832f41744f1b548a9180c5ff194558791c780da21` |
| Bosak.Schema.pdb | `697895cbaf3edb03bc4872f83ea0517c7e7a623c72b28c2e7f736a5e95bffbf1` |
| Bosak.Schema.xml | `df4f285ea8c83ea1b7b740fff808205da11b964e4bcd92f22b12a4743b84ecfd` |

All 34,803 source tests passed. The separate package-only run passed all 32,377 tests with the same names as the source public consumer suite. The restored package matched the local archive, its loaded DLL matched both builds, and all nine Core dependency archive hashes matched the verified baseline. All 36 release, 22 source-run and six workload tests passed.

The isolated local package contained the verified DLL and passed package metadata and content checks. This comparison covers one machine and the three files listed. Cross-host identity and byte-for-byte NuGet archive reproducibility remain unverified. Keep the existing hosted hashes for any decision about beta.12.
