# Singleton lax wildcards and imported choice groups after PR 230

19 December 2026. [PR 230](https://github.com/Fytala-Charles/Bosak.Schema/pull/230)
merged at e0b90836c5a92ed4da2bee7484c40ac5af6470fa. The merge tree
matches the [qualified branch](../wildcard-duration-identity/README.md).
The 196-case audit reproduced its recorded digest with 67 expected valid
results, 40 expected invalid results and 89 refusals across 79 groups.

**Start with Wildcard/pscontents00301m2.** Its anonymous global root
requires exactly one child under a lax wildcard. The nested form already
handles all 11 probes when the namespace constraint is implicit. The
imported choice in MGroupDef/targetns00101m2 requires separate changes
to group binding and catalog composition.

## Wildcard controls

The original positive instance supplies an undeclared test:date. The
negative opens test:date and closes date, a mismatched XML tag. The
[replay](replay.py) checks for that parse failure in every derived
negative and requires every other instance and schema to be well formed.
The original negative alone cannot establish that the engine checks
cardinality. Separate well-formed probes exercise zero children, two
children, text, namespaces, attributes, descendants and lexical typing.

Each of the 12 variants has 11 cases. The following counts are per
session. Both sessions agree throughout.

| Owner | Explicit lax ##any | Implicit lax | Explicit skip | Qualified date control |
| --- | --- | --- | --- | --- |
| Anonymous root | Refused | Refused | Compiled | Compiled |
| Named root type | Refused | Refused | Refused | Compiled |
| Local wrapper | Refused | Compiled | Refused | Compiled |

Of 132 observations, 77 stopped at compilation, 19 were valid and
35 invalid. One additional case compiled but returned Unsupported at
assessment. The anonymous root skip path refused an undeclared child
with an attribute. The nested implicit lax path accepted that child.
The typed control rejects non-date text where an undeclared lax child
accepts it.

The [nested compiler and assessment](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
restrict the existing bare lax sequence to a local owner and omit
namespace from the accepted particle attributes. For the next change,
pin the relevant specification and qualify the singleton anonymous
root for omitted namespace and explicit ##any. Preserve known declaration
lookup, bound recursive root matches and test undeclared children through
both session APIs. Keep named owners and other namespace restrictions
separate. Recheck the two originals and all 196 audit results.

## Choice group controls

The entry and dependency each declare a type A and element a under
different target namespaces. The entry type references G1 from the
dependency. The choice contains unqualified local integer and date
elements. The original positive uses an unqualified date. The negative
supplies only text.

Each of 24 variants has 10 cases, including integer bounds, leap dates,
missing or repeated children and namespace mismatches. Imported variants
retain the original form. Local and inline variants cross named and
anonymous owners with qualified and unqualified local declarations.

| Shape | Variants | Compiled |
| --- | ---: | ---: |
| Original or reduced import containing only G1 | 4 | 0 |
| Local typed singleton group | 4 | 0 |
| Inline typed choice | 4 | 4 |
| Local implicit-type singleton group | 4 | 0 |
| Local implicit-type repeated group | 4 | 1 |
| Local typed repeated group | 4 | 0 |

Of 240 observations, 190 stopped at compilation, 18 were valid and
32 invalid. Only the anonymous qualified owner compiled for repeated
implicit members. Removing the dependency's additional declarations
does not suffice. The inline variants establish that both typed
alternatives can already be assessed.

First qualify a local typed singleton reference in the
[model group resolver](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs).
Then qualify the named owner before extending the
[closed catalog](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs).
Preserve source form and declaration identity and test both roots so
equal local names cannot conflate the two namespaces.

## Reproduction

Use the signed beta.12 replay directory and the qualified
0.57.0-alpha.20.local Bosak.Schema.dll. The verifier checks the
[input and harness pins](../BETA12-PUBLICATION.json), the
[DLL and audit hashes](../wildcard-duration-identity/package-replay.json)
and the 372 observations in both sessions. It works in a temporary
directory. The four verifier tests also run without the payload.

```powershell
python -B docs/schema-rc-readiness/group-import-lax-review/test_review.py
python -B docs/schema-rc-readiness/group-import-lax-review/replay.py $payload $library
```

This investigation changes no engine behavior, frozen inputs or
specification adoption records. Signed beta.12 remains the release
baseline and RC promotion stays on hold.
