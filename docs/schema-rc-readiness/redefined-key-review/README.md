# Redefined table and nested key in idG019

20 December 2026. The unchanged idG019 case is **unsupported** in both
public sessions. The supplied library defines a required string child
`r`. The entry redefines its type by extension, adding a mixed-content
child `c` with an optional string attribute `val`. The root key selects
`.//t/c` and requires exactly one distinct `@val` per selected child.

The [qualified imported uniqueness package](../imported-string-unique/package-replay.json)
at 7dac9034e873882750d9040d5409256c667be120 reproduced all 196 signed-input
audit outcomes, including 54 unsupported. The W3C test revision is
7bc3365c652a322f3d762021b3879eb92dae7e30. This diagnostic extends the
[identity constraint review](../identity-constraint-review/README.md).
It does not change the engine, qualification baseline or original fixtures.

## What prevents compilation

The [native replay](replay.py) crosses three composition forms, two base
occurrences, four child types, three key settings and two owner maxima.
The scalar control omits the key because it removes the attribute.
Each of 120 schemas receives the original XML and 13 probes. Only the
original schema and instance pair carries the W3C expectation.

| First observed limit | Count | Isolating comparison |
| --- | ---: | --- |
| Redefinition shape | 36 | Every non-scalar extension in a redefine stops before the original base is checked. |
| Required inherited string | 2 | Making the extra child a bare string exposes the optional-base requirement. |
| Selector | 36 | Ordinary extension and flattened forms with the key stop on both `.//t/c` and `.//c`. |
| Ordinary extension | 18 | Without the key, non-scalar extensions reach the product-base guard. |
| Mixed content | 6 | Even the flattened keyless form refuses an attribute-only mixed child. |
| Repeated reference | 13 | Otherwise admitted controls stop at an unbounded table reference. |
| Compiled | 9 | Every compiled variant omits the key and caps the table at four. |

The [trace report](review.json) records the first observed profile
exception. Assembly stopped 74 variants and compilation stopped 37.
Both sessions agreed on all 1,680 observations. The nine compiled
schemas yielded 59 valid, 62 invalid and five unsupported assessments.
In the scalar controls the original instance retains its attributes.
These controls cannot stand in for the original schema.

The flattened required-base simple-content control with four owners
accepts the original XML. It also accepts duplicate and missing keys.
Using that control as an implementation would lose the key, the mixed
type and the original base identity.

## Independent comparison

The optional [offline comparison](compare.py) used lxml 6.1.2 with
libxml2 2.11.9 and an explicit catalog resolver. All 120 schemas compiled
in that XSD 1.0 processor. Its [results](comparison.json) agree with
all 121 native valid or invalid verdicts. The other 1,559 observations
have no native validity verdict. This diagnostic does not establish
XSD 1.1 conformance or change any native expectation.

For the unchanged schema the comparator accepts the original document,
empty or populated text, distinct keys, keys differing in whitespace,
and five, eight or nine rows. It rejects duplicate or absent keys,
missing inherited or added children, reversed order and extra elements.

## Implementation sequence

1. Start with the flattened, four-owner, keyless control. In
   `NativeNestedSchema.cs`, isolate the mixed child with one optional
   string attribute. Verify text preservation and refusal of child elements.
2. In `NativeSchemaIncludes.cs` and the complex-content compiler,
   preserve the private original base and required `r` before `c`.
   The existing `OptionalStringBase` and `StringRowExtension` gates
   each exclude a different part of this extension. Test the original
   declaration identity and required order independently.
3. Bind the nested selector on the root key. The existing nested
   attribute reference path in `NativeRootStringIdentity.cs` selects
   a reference child, while this key must collect child attributes
   across all owners. Missing values and duplicates must be invalid.
4. Qualify an explicit assessment budget for the two-child repeated
   reference. Keep an exhausted budget separate from a schema maximum.
   Replay all controls and the untouched original before claiming support.

## Reproduction

Use Python 3.10+ and the .NET 10 SDK. Set `$payload` to the signed
beta.12 replay directory and `$library` to the qualified
0.57.0-alpha.37.local Bosak.Schema.dll. Only the final command uses lxml.

```powershell
python -B docs/schema-rc-readiness/redefined-key-review/test_review.py
python -B docs/schema-rc-readiness/redefined-key-review/replay.py $payload $library
python -B docs/schema-rc-readiness/redefined-key-review/compare.py $payload
```
