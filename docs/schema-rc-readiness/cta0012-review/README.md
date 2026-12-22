# Chapter inheritance and the inline default in cta0012

22 December 2026. The review uses the [conditional error package](../conditional-error-alternative/README.md)
at c887d046e30ebcef03fa75c13dcdd5f545a8fcd7 and its identical tree at
ea680f3524ffee30e622e5bc15c038933c3a15eb. No engine behavior changed.

In the [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/CTA/cta0012.xsd),
the global lang declaration permits inheritance, while the reference on
doc explicitly disables it. The fixture expects the two chapters under
a German document to use the inline English default. Both sessions
currently stop before assessing that valid instance.

## Results

The [replay](replay.py) varies the chapter fallback (inline, error or
implicit), selector type (language or string), declaration (global true,
false, omitted flag or a local attribute) and use flag (true, false or
omitted). Each schema receives the original plus 25 controls covering
selector values, missing chapters, empty content, repetition, mixed
children and an explicit chapter attribute.

| Schema variation | Schemas | Result |
| --- | ---: | --- |
| Global declaration with either explicit flag | 36 | Unsupported schema attribute |
| Other declarations with inline default | 12 | Unexpected schema child structure |
| Other declarations with error default | 12 | Compile |
| Other declarations with implicit default | 12 | Compile |

Both sessions agree on [1,872 controls](review.json). Of those, 240
validate, 384 are invalid and 1,248 stop before assessment. All 196
original audit results match the package receipt.

With the implicit default and inheritance disabled, the original passes
but so do an empty chapter and chapters containing unrelated children.
The error default rejects the original. With inheritance enabled and
an error default, only matching German and French children and the
repeated German control pass. With an implicit default, lang="123"
distinguishes the language and string types. The language type rejects
it in all four child variants. Changing the type leaves both compiler
refusals in place.

## Implementation boundary

[Global attribute compilation](../../../src/Bosak.Schema/Assessment/NativeGlobalAttributes.cs#L77)
excludes the inheritable flag. [Reference compilation](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs#L823)
uses the flag on the reference. No admitted control with a global
flag reaches assessment, so the current runs cannot establish precedence
between conflicting flags.

The [chapter compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L1930)
accepts an explicit error default or a bounded two-test table. The
[selector](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L425)
has no separate plan for a structured default.

Record specification evidence before implementation. Qualify an inline
default independently with an unflagged global declaration first. Require
the English child for every unmatched chapter. Then check declaration
inheritance and explicit use overrides in both directions while retaining
the original attribute identity. Keep this receipt unchanged.

## Reproduction

Use the signed beta.12 payload and the qualified local DLL from the linked
package. The runner verifies the binary and audit hashes before replaying
the matrix and comparing all 73 compilation traces with the saved report.

```powershell
python -B docs/schema-rc-readiness/cta0012-review/replay.py $payload $library
```
