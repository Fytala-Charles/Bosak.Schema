# Frozen sample checkout for beta.12

16 December 2026

[PR validation](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/49775181583) failed in `BroaderSampleTests.FrozenInputs`. The existing checkout retained CRLF when the manifest was marked binary. A fresh checkout then exposed the LF bytes stored in Git.

The explicit CRLF checkout rule applies only to `BETA11-BROADER-SAMPLE-MANIFEST.json`. Git stores the same LF blob (SHA-256 `c156a94682779fbcd48fc1d086522ab769c2d2de97db28a390d3f6399c94f7a8`). With automatic conversion enabled or disabled, the checkout now matches the original frozen SHA-256 `eedce06b7fb05e999d13917a5f41687964cd0b3954ac6fad97fab6f6845339d1`. Removing carriage returns from CRLF pairs reproduces the blob exactly. The sample, test expectation and schema semantics are unchanged.
