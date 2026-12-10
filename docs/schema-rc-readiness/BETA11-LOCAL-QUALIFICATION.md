# Local Bosak.Schema beta.11 package qualification

The unsigned local package `Bosak.Schema.0.56.0-beta.11.local.1.nupkg` was built from accepted main commit `212d8a063df04ccc9e19d1e367bbfdced79a80a2` and tree `1ddcd901bf1b2648ff7bb13b84137e6b49f9012f`. The package-only test project and replay used the DLL from that exact archive. The nine Core 1.86.0 dependency archives match the verified payloads used by signed beta.10.

| Frozen sample | Signed beta.10 | Local beta.11 candidate |
| --- | ---: | ---: |
| Gap-focused | 55 of 79 | 79 of 79 |
| Earlier | 747 of 748 | 747 of 748 |

Both packaged replay reports reproduce the accepted source outcomes byte for byte. All 24 changes from the signed beta.10 gap-focused report are improvements. The earlier report reproduces the signed beta.10 report byte for byte, including the documented notation expectation discrepancy.

All 30,879 package-only consumer tests passed. The test names retain all 30,684 signed beta.10 observations and add 195. Reflection against signed beta.10 reports 55 exported types, 663 public member rows and zero differences. The invoice diagnostic passed through both facades, including typed reads, equivalent XML export, capacity and cancellation recovery, and expired-read refusal.

Archive SHA-256 `823e4ffa84b9c9699a00e04199c382fc0d1b8ab287b64996d866d0df8083de99`. DLL SHA-256 `12e005a39943894656a72606bfeaf059587c0edd78f38207247e70261c41ae19`. The version is a local qualification label. The package is unsigned and unpublished.

[Qualification receipt](BETA11-LOCAL-QUALIFICATION.json) [Signed beta.10 baseline](BETA10-HOSTED-REVIEW.md) [Earlier-sample disposition](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md)

## Hosted preparation

The preparation controller targets version 0.56.0-beta.11 and the accepted source commit recorded above. It expects 2,412 internal tests, 30,879 package-only consumer tests, and 33,291 combined source tests. The retained legacy and published-alpha lanes and Core 1.86.0 payload pins carry forward from beta.10.

After the controller is accepted on main, the annotated source tag must point to the exact qualified source commit. The preparation-only run seals the hosted archive and qualification receipts. Hosted qualification requires verifying the seal and replaying both frozen samples on the exact hosted DLL. Publication requires separate approval of the resulting run and manifest hash.
