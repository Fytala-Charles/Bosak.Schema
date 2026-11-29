# Same-namespace catalog default groups

The isolated prototype resolves each same-namespace catalog document's default group QName in its original XML scope. It then associates that group with the document's flattened members through private assembly metadata. An included source with no default retains that absence. A nested inline owner uses its declaring source, and a referenced named type retains the default of its own source. Group uses resolve through the existing registry and keep canonical declaration authority.

The default group is bound after version filtering and before complex owners compile. Existing opt-out, attribute-use merge, owner eligibility, form and assertion boundaries, catalog limits, exports and lifetimes apply. The legacy include-only route retains its earlier refusal. The candidate does not enable foreign default groups, chameleon-source defaults or foreign complex imports.

Both original open205 instances remain Unsupported in the root-only and recovered catalog configurations. In 36 side-by-side executions, the candidate admitted the authored entry, included and opt-out controls as expected and rejected the missing or invalid required attribute. The included owner with no source default, incorrectly rejected in the earlier guard-only diagnostic, now validates.

- [Immutable experimental adoption](ADOPTION.json)
- [Original and authored requests](REQUEST.json)
- [Catalog outcomes](RESULTS.json)
- [Source qualification](QUALIFICATION.json)

The experiment is based on the qualified 0.56 PR head and is scoped to its research branch. A production adoption needs a separate reviewed contract and exact-package qualification.

The final source checks passed 31,542 tests, preserving all 31,537 previous test names and adding five native checks. No original fixture changed.
