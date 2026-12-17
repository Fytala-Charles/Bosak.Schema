# Issuer mutation and return review

16 December 2026. Recorded before running controls. Compare the [original experiment](../ADOPTION.md) at Core 6a44484fca7c04e5835dcb6bb30a3abd691fc587 and its unchanged [patch](../candidate.patch). No semantic change or new adoption.

For empty, single and two-cell stored values, interrupt the issuer immediately before answering container ownership and in the following input-ownership callback. Use the same authority progress and payload boundaries on both builds. Include entry, governing, declared, actual, transition between cells and return. Test cancellation, issuer unavailability, source release, origin loss, authority change, container removal and callback failure.

A lost container must be detected before another authority operation or successful return wherever the original reader would refuse. Record both exception identity and authority progress. Distinguish cancellation at final operation completion from refusal inside ValidateStored. Compare actual issuer behavior with the scope of any hypothetical failure. Pre-existing behavior stays separate from candidate regressions. Stop promotion on any lost refusal, unexpected result or extra authority call after revocation.
