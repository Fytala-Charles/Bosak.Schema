# Omitted attribute types in the frozen audit

17 December 2026 | [Audit mapping](../audit-scope/cases.csv) | [Probe](replay.py) | [Retained observations](results.json)

The [follow-up correction](CORRECTION.md) records the current result.
This report preserves the pre-fix diagnostic and controls.
All 11 original cases remain unsupported. The public sessions agree, and no
instance in this subset reached assessment. Nine instances expect a valid
result and two expect an invalid result.

## How the refusal arises

Ten groups reached [CompileAttributes](https://github.com/Fytala-Charles/Bosak.Schema/blob/51dd205cef9d659c0447df8a15ee053abfa47c54/src/Bosak.Schema/Assessment/NativeDecimalSchema.cs#L791-L798).
Only ctA049 reached [CompileGlobalAttributeDeclarations](../../../src/Bosak.Schema/Assessment/NativeGlobalAttributes.cs#L56-L58)
first. Both paths apply implicit types only in selected profiles. For these
declarations [ResolveScalarType](https://github.com/Fytala-Charles/Bosak.Schema/blob/51dd205cef9d659c0447df8a15ee053abfa47c54/src/Bosak.Schema/Assessment/NativeDecimalSchema.cs#L978-L1005)
found no inline simple type. ResolveTypeName substituted an empty string
when the type attribute is absent. ResolveTypeQName rejected that token.

The [existing grouped choice adoption](../GROUPED-IMPLICIT-ATTRIBUTE-ADOPTION.md)
covers a specific profile and preserves the canonical xs:anySimpleType
component and untyped atomic projection. This investigation changes no
specification adoption. A string substitution would change the typing
contract.

## Controlled comparison

The original 11 groups contain 19 named, empty attribute declarations
without an explicit type. Each control adds a type to every such declaration
in a copy of the group's closed catalog. References, instance XML and
original fixtures remain unchanged. The original expectations retained in
the report apply only to the original schemas.

| Catalog variant | Unsupported at compile | Valid assessment | Observation |
| --- | ---: | ---: | --- |
| Original omission | 11 | 0 | Empty token from an absent attribute |
| Explicit empty type | 11 | 0 | Supplied empty token |
| Explicit bad::name | 11 | 0 | Malformed supplied token |
| Explicit xs:anySimpleType | 11 | 0 | Scalar type outside the admitted set |
| Explicit xs:string | 7 | 4 | Four changed schemas reach assessment |

The string controls for ctA047, ctA048, ctB111 and ctE007 validated on both
sessions. The remaining seven hit three sequence-shape refusals, three
scalar-type refusals and one unsupported attribute. None of the synthetic
outcomes counts as an improvement to the 196-case audit.

## Diagnostic experiment

In a temporary export the candidate changed the internal first message to
“Attribute without an explicit or inline type is outside this profile.”
It kept the Unsupported status and ValueType reason. All 44 synthetic
controls retained their original diagnostics or successful results. The
full public replay matched the [beta.12 receipt](../BETA12-PUBLICATION.json)
byte for byte. Of 117 refused groups, only the 11 targeted messages changed.
The candidate was never applied to production files.

The production fix should distinguish a missing type at the attribute resolver
before converting it to text. Cover both local and global declarations,
explicit empty and malformed types, references and inline declarations.
Keep support for new implicit types in a separate review of declaration
identity, typed values and constraints. The frozen audit remains at 65
matches and 131 unsupported instances.

## Reproduction

The investigation exports Schema [51dd205c](https://github.com/Fytala-Charles/Bosak.Schema/commit/51dd205cef9d659c0447df8a15ee053abfa47c54)
and uses the [audit consumer](../audit-scope/Program.cs) from
[1fc8e9cd](https://github.com/Fytala-Charles/Bosak.Schema/commit/1fc8e9cdc360136535b51bea87a87dca0f638a32).
The baseline, caller trace and diagnostic builds use the same 55 focused
inputs. The diagnostic build also runs the full original request.
Trace line numbers refer to temporary sources.

From the Schema root, the first two commands verify retained evidence and
exercise controls. The final command requires the SDK and the
[frozen request](../audit-97/REPLAY.md). It rebuilds and compares the
entire report without replacing the retained evidence.

```powershell
python -B docs/schema-rc-readiness/omitted-types/replay.py
python -B docs/schema-rc-readiness/omitted-types/test_replay.py
python -B docs/schema-rc-readiness/omitted-types/replay.py --request $request
```

LF SHA-256 of results.json is
`69dc5f04cea9a71410cfc07d40766dab243eb8b2fdbb27b4a467f9f09c6ac538`.
