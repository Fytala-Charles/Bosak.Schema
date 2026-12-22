# Why particlesIc006 stops at compilation

22 December 2026. This diagnostic uses the [mixed sequence package](../mixed-singleton-sequence/README.md)
at dac27eec3a614a8ce64ae0f4453da7bb57e36e67, synchronized with main at
3e3b6c137cc60d60897a89504c08c1370999084a. It changes no engine behavior.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/particles/particlesIc006.xsd)
includes a no-namespace base with two ordered local elements of implicit
anyType. Each must occur one to five times. The restriction reduces both
maxima to two. The original valid instance remains unassessed in both sessions.

## Evidence

[Replay results](review.json) cover 56 schemas. Each uses one of seven
pairs of derived maxima in either no namespace or a qualified namespace.
For each pair the replay uses the original base limits, a base limited to
one of each, a base limiting only the second member to one, and a direct
sequence without the include or restriction. Each schema receives all 49
count pairs from zero through six plus reverse order, interleaving, unknown
name, foreign namespace and child text.

| Shape | Compiles | Invalid schema | Unsupported |
| --- | ---: | ---: | ---: |
| Direct sequence | 14 | 0 | 0 |
| Original base limits | 1 | 0 | 13 |
| Both maxima reduced to one in base | 1 | 6 | 7 |
| Second maximum reduced to one in base | 1 | 1 | 12 |

Of 3,024 controls, 112 instances validate, 806 are invalid and 2,106
stop before assessment. Both public sessions agree. The direct cases
enforce the correct per-member counts and order in both namespace modes.
For maxima two and two, exactly four count pairs and the text case pass.

## Compiler checks

In [NativeNestedSchema.cs](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L4771)
the base guard requires nonempty child namespaces. That stops every
no-namespace restriction, even with singleton derived members. For
qualified members the loop compares expanded names and ranges, then
requires a singleton before examining the next member.

The second-only control exposes the consequence. With base maxima five
and one, derived maxima one and two produce Invalid. Changing only the
first derived maximum to two produces Unsupported because the compiler
stops on the first repeated member before checking the second range.

For the next implementation, review the specification and record the
adoption scope first. Keep both members required, ordered, distinct and
of implicit anyType. Check both expanded names and occurrence ranges
against their own base members. Retain the five-occurrence ceiling and
exclude mixed namespace forms. Preserve the existing review receipts
when qualifying changed outcomes.

## Reproduction

Use the qualified DLL from the linked package and the signed beta.12
payload. The runner verifies the binary hashes and all 196 audit results
before comparing the new controls and compilation traces.

```powershell
python -B docs/schema-rc-readiness/particles-ic006/replay.py $payload $library
```
