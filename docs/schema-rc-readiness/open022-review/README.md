# Sequence wildcard and interleaved restriction in open022

24 December 2026. Diagnostic review of the [transitive substitution package](../transitive-anytype/package-replay.json)
from da33c28051d4a15ea8b1531211f22fb9822f3735 and the identical
tree at 3cfdef51a75740685b58f6380ccf55a41bd8fb03.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/Open/open022.xsd)
declares B with a sequence containing a lax wildcard for
`http://open.com/` occurring zero or more times. R restricts B with
interleaved open content for the same namespace and an empty sequence.
The instance supplies two extra children with values 42 and 97.
The upstream expectation is valid. Both sessions stop during compilation.

## First refusals

The [model group expander](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
rejects the wildcard in the original sequence. Removing R and using B
directly reaches a separate inline-owner requirement in the
[optional wildcard compiler](../../../src/Bosak.Schema/Assessment/NativeStrictSuffix.cs).
Changing the maximum to one, requiring a child, or switching to skip or
strict processing does not admit the named sequence.

| Comparison | Result |
| --- | --- |
| Use named open content with explicit interleave mode as the base | The mode attribute is unsupported on this path. |
| Omit the base mode and use B directly | Both variants with and without an empty sequence accept the instance. |
| Keep that base and restore R with its empty sequence | Explicit interleave and omitted restriction mode both reach the suffix requirement. |
| Change R to suffix mode with the same lax namespace | Both base variants compile and validate the instance. |
| Change the suffix namespace to urn:other | Both schemas are invalid because the base excludes that namespace. |
| Change the suffix to ##any, strict or skip | The finite lax constraint refuses all six variants. |
| Remove open content from R and keep the empty sequence | Both restrictions compile and reject the instance. |

[CompileEmptyOpenContentRestriction](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
currently checks a named interleaved base and accepts a finite lax suffix
within its namespace set. These controls isolate that path separately
from the original wildcard sequence. They do not prove that the original
restriction compiles.

## Assessment and next boundary

The four admitted open variants preserve 42 then 97, whitespace in the
second value, aliases and order across different local names. They
accept empty content and sixteen children. They reject local and foreign
children, including a foreign final child. Nested content, attributes on
an undeclared child and a seventeenth child remain unsupported.

Next qualify the named zero-or-more wildcard independently, then check
the empty interleaved restriction against the resolved base. Preserve
derivation identity and reject namespace widening. Test the original
instance, empty input, aliases, foreign children and the 16/17 capacity
boundary. This investigation changes no engine behavior or specification
adoption.

## Replay

The [runner](replay.py) checks the pinned input, package assembly,
dependencies and original audit output. The [receipt](review.json)
records 150 distinct catalogs and 2,550 observations per session.
Eight compile, 140 are unsupported and two are invalid. The reused
[reader](../particlesdb006-review/Reads.cs) compares 100 ordered values
and 40 XML exports per session. The original sample stays at 189/196
with 117 valid matches, 72 invalid matches and seven unsupported cases.

Use the signed beta.12 replay directory for `$payload` and the qualified
alpha.84.local Bosak.Schema.dll for `$library`.

```powershell
python -B docs/schema-rc-readiness/open022-review/replay.py $payload $library
```
