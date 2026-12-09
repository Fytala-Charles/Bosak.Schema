# Beta.10 hosted qualification review

## Reviewed source and package evidence

The pushed source checkpoint is f99dc6a9773ab189d174366d53be0cffba757dd3 with tree f792f0384c834c93ff0504456300c93e6fa9c8b3. The local package 0.56.0-beta.10.local.1 uses that checkpoint's qualified source and test inputs. Its package, DLL, dependency archives, consumer TRX and replay files reproduce the recorded hashes. The local package passes 30,657 package-only tests. The source suite passes 33,069 tests. The earlier and gap-focused replays match 747 of 748 and 51 of 79 respectively, with full facade agreement. [Local qualification and receipts](BETA10-LOCAL-QUALIFICATION.md)

On 9 December 2026, remote main was c13d6ab18907aaef1a77d018bd7a199ddc53fadf and the development branch was 82 commits ahead. The branch had no open source review PR. The workflow and Python controller both pin the beta.9 version and accepted source. The controller admits its preparation job only on main in the designated repository. Existing release-controller checks passed 33 Python and 22 Node tests.

## Hosted preparation prerequisites

1. Review the source diff and accept an exact source tree on main. Verify that accepted shipping inputs match the reviewed local checkpoint.
2. Update the version and accepted-source pins together in the workflow and release script. Review the controller changes, including their release controls and source verification.
3. Run preparation from the accepted controller on main with publication disabled. Verify the sealed artifact and recorded source, dependency and package identities. Replay both frozen samples on the hosted package DLL and compare against the local checkpoint.
4. Review the hosted package results before any publication decision.

This review records the existing hosted prerequisites. The current qualification applies to the local archive. [Release controller](../../.github/workflows/release.yml)

## Second local checkpoint source review

The updated local package 0.56.0-beta.10.local.2 reproduces all final source outcomes. All 616 qualified build and test inputs and the package, DLL, package-consumer TRX and replay hashes were reverified before source delivery. The candidate passes 2,412 internal tests and 30,684 public consumer tests, with 30,684 passing independently in the fresh package-only run. The signed beta.9 public API and Core dependency identities are preserved. [Second checkpoint](BETA10-LOCAL2-QUALIFICATION.md)

After the source review, the hosted controller needs the accepted source commit in the workflow and release script, version 0.56.0-beta.10, and exact counts of 2,412 internal and 30,684 package-only cases. The seal test also pins the combined count of 33,096. Check that the release tag resolves to the accepted source and that the source is on main before the preparation-only dispatch. Retain the previous dependency and legacy comparison pins for the hosted run.

## Accepted source and preparation controller

Source PR #179 merged as 0197a6d7ba912df011b6f13da8017760404526ef. Its tree 8b06b5d770487b4c00702a1d639a8a1576ef72fe matches the reviewed head, and the annotated source tag v0.56.0-beta.10 resolves to that accepted commit. Of the 616 qualified build and test inputs, 614 match the original checkout byte for byte. The other two are test sources that differ only by Git checkout line endings: NativeRecursiveSectionProofTests.cs and NativeUnionAttributeDefaultProofTests.cs.

The preparation controller pins the accepted commit, version 0.56.0-beta.10, and the 2,412 internal and 30,684 package-only test counts. The legacy and published-alpha comparison pins and Core 1.86.0 dependencies remain as in the beta.9 controller. After this controller is accepted on main, use the default preparation dispatch with publication disabled, verify the hosted seal and replay both samples against the exact hosted DLL.

[Source PR](https://github.com/Fytala-Charles/Bosak.Schema/pull/179)
