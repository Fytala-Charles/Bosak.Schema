# Omitted attribute types and the scalar fallback

17 December 2026 | [Investigation](README.md) | [Comparison](comparison.json) | [Replay](compare.py)

**Correct the internal diagnostic and keep admission unchanged.** On
Schema [1a418a4f](https://github.com/Fytala-Charles/Bosak.Schema/commit/1a418a4f3b22bf596c37638b757b368280361cd0),
the two new regression cases for local and global omissions both failed
with “Malformed type QName.” The other seven controls passed.

[ResolveScalarType](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs#L979-L1002)
now recognizes a named attribute with no type, reference or child elements
after checking the inline simple-type path. If it reaches this fallback,
the internal diagnostic is “Attribute without an explicit or inline type is
outside this profile.” The public result remains Unsupported with code
`BSK-NATIVE-SCHEMA-UNSUPPORTED` and reason `ValueType`. Admitted implicit
profiles still select their type before this fallback.

All nine [regression cases](../../../tests/Bosak.Schema.Tests/OmittedAttributeTypeDiagnosticTests.cs)
passed, including referenced and inline types, explicitly empty and malformed
names, an unresolved prefix and the explicit anySimpleType boundary.
The Release build had zero warnings and errors. All 2,437 internal and
32,377 public consumer tests passed with no skips.

The corrected build reproduced all 13 [frozen consumer outputs](../BETA12-PUBLICATION.json)
byte for byte across 1,597 rows. For the 196-case audit it changed the
internal message for the 11 targeted groups alone. All 44 synthetic controls
retained their previous outcomes and messages. The public audit remains
at 65 matches and 131 unsupported instances.

## Separate feasibility experiment

The [grouped choice adoption](../GROUPED-IMPLICIT-ATTRIBUTE-ADOPTION.md)
records the XSD 1.1 Structures Recommendation of 5 April 2012, SHA-256
`5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`,
sections 3.2.2, 3.2.4.1 and 3.5.4, Datatypes section 3.2.1 and XDM 3.1
section 3.3.1.2. No new specification adoption, deviation or expansion of
that profile is part of the production change.

In a temporary source export only, the experiment reused the existing
canonical xs:anySimpleType component for optional unqualified local uses
with a name, no type or reference, no children, no default or fixed value
and no inheritable flag. The original XML and schemas were unchanged.

| Original cases | Observation on the temporary build |
| --- | --- |
| ctA047, ctA048, ctB111, ctE007 | Valid on both sessions, as expected |
| attgC025, attgC026, groupB010v | Still unsupported at a later sequence restriction |
| ctA049, attF003, attJ008, attMb008 | Original refusal retained |

The four gains were the only public changes across 1,597 rows. Across
six supplied attributes in those cases the probe checked declaration
presence, native declaration type identity, declared atomic evidence,
assessment origin and untypedAtomic projection. Both public paths returned
the supplied text. The experimental audit therefore reached 69 matches and
127 unsupported instances. These are local feasibility results.

Keep this expansion out of the diagnostic fix. The four gains concern
valid inputs only. Before adoption, cover absent attributes, invalid
instances, whitespace, declaration reuse through groups, derived types,
constraints, and the difference between implicit and explicit anySimpleType.
The sample cannot establish safety across all callers of CompileAttributes.

## Reproduce

From the repository root, the first command verifies the retained comparison.
The second requires the .NET SDK and the original signed replay folder with
Compare.dll, its dependencies and the hash-matched input files. It exports
the pinned base, overlays the corrected source, checks it, then edits only
the temporary export. The earlier investigation has its own pinned replay.

```powershell
python -B docs/schema-rc-readiness/omitted-types/compare.py
python -B docs/schema-rc-readiness/omitted-types/compare.py --payload $payload
```

LF SHA-256 of comparison.json is
`52ba71bd309a8751e2e0f9e7c3979629b4ff6099be8af8bd0a17218089051228`.
