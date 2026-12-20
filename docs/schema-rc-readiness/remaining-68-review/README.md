# Remaining 68 cases after child attribute wildcards

20 December 2026. [PR 238](https://github.com/Fytala-Charles/Bosak.Schema/pull/238)
merged at c0e1bb0e9a2bc38b3a391c56135ba9ebfcb98adb. This review uses the
[PR 239](https://github.com/Fytala-Charles/Bosak.Schema/pull/239) candidate
425b8e853e9b14d3a7e6a2efb2e5d4438cf5692b and its
[local package receipt](../child-attribute-wildcards/package-replay.json).
The [frozen sample](../audit-97/PROTOCOL.md) uses W3C xsdtests revision
7bc3365c652a322f3d762021b3879eb92dae7e30. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

**Prioritize a required strict element wildcard in a singleton sequence.**
Five standalone schemas have the same particle shape. Two different compiler
paths currently refuse it. A sixth wildcard case needs multiple imports and
ten children and belongs in a separate investigation.

## Original results

The pinned runner reproduced the recorded audit digest. Both public sessions
agreed on all 196 cases across 178 groups. They accepted 77 expected valid
instances and rejected 51 expected invalid instances. Each of the remaining
68 groups contributes one compile refusal. No instance failed during assessment
with Unsupported, and there were no wrong verdicts or execution errors.

| First observed refusal | Expected valid | Expected invalid | Total |
| --- | ---: | ---: | ---: |
| Catalog assembly | 19 | 9 | 28 |
| Later compilation | 26 | 14 | 40 |
| Total | 45 | 23 | 68 |

The [case inventory and controls](review.json) record original category,
case ID and expected result, plus the first native profile exception during
isolated scalar compilation. The phase comes from the assembly stack frame.
These are diagnostic observations from one build. A first exception can hide
additional limits. The public outcomes come from the separate two-session
runner. The 35 distinct messages include eight generic schema attribute
refusals, six omitted attribute type refusals, five identity path refusals
and five absolute namespace requirements.

## Why start with the wildcard

| Original group | Expected | Required behavior |
| --- | --- | --- |
| wildH008 | Invalid | Reject an XHTML child whose namespace is allowed but whose declaration is missing. |
| wildG036 | Invalid | Reject a qualified child under a local-only constraint. |
| wildG021 | Valid | Resolve the target-namespace bar declaration and its implicit anyType. |
| wildG008 | Invalid | With no target namespace, reject a foreign bar even though an unqualified bar is declared. |
| addB037 | Invalid | Reject text alone when one element is required. Preserve the global string declaration. |

The first, second and fifth hit the optional wildcard reader, which accepts
a negative namespace constraint and lax processing. The other two reach
sequence expansion with an implicit anyType global. The existing required
lax path targets a single global owner with a target namespace and ##any.
Changing only the constraint to ##any or only the mode to lax admitted
none of the five. Changing both admitted only wildG036. That change accepted
the original invalid XML, demonstrating why lax processing cannot substitute
for strict validation.

Replacing the wildcard with a local string particle enabled compilation in
all five. In the three schemas with a second global element, a direct
reference to that declaration also compiled and reproduced all three original
verdicts. A reference fixes the name in advance. Strict wildcard dispatch
still needs to check the namespace and look up the actual expanded name.

The six omitted-type cases span attribute groups, extensions and choices.
Adding explicit string types to the missing declarations left all six
unsupported. Explicit anySimpleType also left all six unsupported. The
substitutions help locate the next refusal and make no claim of semantic
equivalence. The two attgC025 and attgC026 string variants both reached
an element-only sequence restriction. Investigate that pair separately.

## Proposed next implementation

Record the immutable specification revision, sections and scope before
changing semantics. Limit the first change to one required xs:any under
an inline global element with strict processing, explicit or default.
Preserve ##any, ##local, ##targetNamespace and a single absolute namespace
as distinct constraints. Resolve only supplied global declarations and
retain typed values and declaration identity. Handle a matching owner
name explicitly so recursive instances cannot escape the depth budget.
Keep unknown names, wrong namespaces, text, empty and multiple children
as independent negative controls. Check the original five in both sessions.
The wildG010 catalog additionally imports a no-namespace schema and an
XHTML schema and allows ten children. Leave it out of this first change.

## Reproduction

Use Python 3.10 or later and the .NET 10 SDK. Set `$payload` to the signed
beta.12 replay directory containing Compare.dll and audit196.input.json.
Set `$library` to the exact Bosak.Schema.dll from 0.57.0-alpha.30.local.
The script verifies the input, assembly and configuration hashes and builds
[the scalar tracer](Trace.cs) in a temporary directory. It compares all
observations with the saved report. The tracer does not modify the engine.

```powershell
python -B docs/schema-rc-readiness/remaining-68-review/test_review.py
python -B docs/schema-rc-readiness/remaining-68-review/replay.py $payload $library
```

The 45 diagnostic schemas comprise 12 attribute substitutions and 33
wildcard variants. Each wildcard variant runs the original XML and eight
probes. Of 309 observations per session, 201 stopped at compilation, 32
were valid and 76 invalid. The controls include the unchanged five wildcard
schemas. They contribute no new upstream passes.
