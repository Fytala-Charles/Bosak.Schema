# Chameleon unions in stZ071 and stZ074

23 December 2026. Diagnostic review of the [chained complex import
package](../chained-complex-imports/package-replay.json) built at
212b32afc10ada4194b8af573aa4eec95f22f3ca. The synchronized branch
is efc5a6e77ba2b8132d931207fa2bff0c230a4a05. Coverage stays at 179/196.

Both entries include a library without a target namespace into namespace
a. The [stZ071 library](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/simpleType/test298668_b.xsd)
unites two xs:Name restrictions. A second union has inline restrictions,
including a local base reference. The [stZ074 library](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/simpleType/stZ074_b.xsd)
unites a list of length-limited names with an enumeration derived from
that list. The original cases expect LLNO and abc to validate.

## What stops assembly

Both originals encounter the scalar restriction requirement in
[ProjectChameleonType](../../../src/Bosak.Schema/Assessment/NativeChameleonProjection.cs).
Removing the union alone leaves independent limits on xs:Name and list
types. The [replay](replay.py) compares 31 pairs of entry and library
documents in three configurations, with 12 instance probes apiece.

| Library configuration | Compiled | Unsupported |
| --- | ---: | ---: |
| No target namespace, original defaults | 6 | 25 |
| Explicit target and default namespace a, original form defaults | 0 | 31 |
| Explicit namespaces and matching qualified element defaults | 31 | 0 |

All 31 middle-row controls encounter a separate form-context check.
The libraries contain only simple types. Changing elementFormDefault
in the last row isolates that check without changing local element names.
The aligned controls demonstrate that the existing compiler can process
both graphs. The original documents still stop during assembly.

## Observations

The [receipt](review.json) contains 95 compilation traces, including
the two originals. Both sessions agree on 268 valid, 176 invalid and
672 unassessed probes. [Typed reads](Reads.cs) compare item order, kind,
value and both XML exports for every valid probe. With string first, 123
is a string. With integer first, it is an integer. The aligned stZ074
list preserves two ordered items for abc def, accepts an empty list and
rejects abc 123. The aligned stZ071 accepts uppercase U+00C9.

## Next implementation boundary

Record the specification adoption before changing semantics. Limit the
first change to named simple types in supplied no-namespace libraries.
Resolve unqualified memberTypes tokens, itemType and restriction bases
in their original namespace context, including inline restrictions.
Preserve member order, source identity, facet literals and explicit
prefixes. Exercise collisions, unbound prefixes, cycles and unused
definitions. Keep the independent form-context check intact.

## Reproduction

Use the signed beta.12 replay directory as $payload and the exact local
alpha.75 assembly from the package receipt as $library. The runner
checks input, dependency, assembly and audit output hashes before
comparing the diagnostic results with the stored receipt.

```powershell
python -B docs/schema-rc-readiness/chameleon-union-review/replay.py $payload $library
```
