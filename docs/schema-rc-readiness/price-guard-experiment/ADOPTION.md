# Stored container experiment basis

16 December 2026. Recorded before candidate edits. Isolated experiment against [Core 1.86.0](https://github.com/Fytala-Charles/Bosak/tree/6a44484fca7c04e5835dcb6bb30a3abd691fc587) at `6a44484fca7c04e5835dcb6bb30a3abd691fc587`. QueryTypedContainer.cs Git blob `74cae1b09b28553de73ddd64386076144630cafd`.

Retain the [original metadata basis](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-node-facts-cost/SPEC-BASIS.md). XDM REC-xpath-datamodel-31-20170321 sections 3.3.1.2, 5.8, 5.14, 6.2.2 and 6.3.2 and the existing F&O REC-xpath-functions-31-20170321 sections 2.2 and 2.4 mappings remain unchanged. No new normative adoption or deviation. No API, product version, release or conformance change.

Scope is QueryTypedContainerReader.ValidateStored. Each ownership call needs a full container guard before the call and after a successful return. Preserve the existing false or throwing callback paths. Share a successful postcondition only across callback-free immutable local reads, capacity comparisons or loop movement. Keep the guard after payload validation and all provider, issuer, membership, cancellation, lifetime, owner, origin and payload checks. No sharing between invocations. Expected full container checks for N cells fall from 4 + 5N to 2 + 3N.

Compare identical Core builds with and without the edit. Exercise empty, single and multiple cells, refusal and revocation boundaries, the original runtime suite and both native price sessions. Compare uninstrumented timings separately from counted builds. The [signed measurements](../price-profile/README.md) remain historical evidence. No promotion without wider qualification.
