# Imported declarations and namespace identity in particlesDb006

23 December 2026. Diagnostic review of the [local string uniqueness
package](../local-string-unique/package-replay.json) built at
625ae28d6454b3354a79b284f029f714b2d5c778 and the identical tree at
d24481f0a690506322330bf31806c82eacdca24e. No engine behavior changed.

The [entry schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/particles/particlesDb006.xsd)
requires two children in order. Both references resolve to the entry
namespace http://xsdtesting. The [supplied library](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/particles/particlesDb006.imp)
declares another elem1 in http://importedXSD. The original instance
supplies that foreign elem1 followed by the entry elem2. The expected
verdict is invalid. Assembly refuses the supplied declaration before
the engine can match either child. Coverage stays at 184/196.

## What the controls isolate

| Change | Result |
| --- | --- |
| Rename the foreign global | The same assembly refusal occurs with an unrelated name. |
| Remove the library from the catalog | The referenced document is missing. A supplied document with the wrong target namespace is invalid. |
| Supply an empty library or remove the import | The named choice A still stops compilation because its second branch has minOccurs zero. |
| Remove A in those controls | Both local references bind. Explicit abstract false and the extra foo declaration do not change the pair verdict. |
| Select A as the type of foo | With two required alternatives, either a1 or a2 validates. Making the choice group optional also admits empty content. Both shapes reject two children and foreign a1. |
| Use one named sequence with one imported reference | The foreign singleton validates. Adding a local global with the same or a different name, or adding a second reference alone, restores the assembly refusal. |

The [catalog recognizer](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
admits a narrow imported singleton shape. The [choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
separately requires a positive minimum on each direct alternative.
The evidence does not establish a name collision in the original
catalog because it never compiles. In the admitted local pair, aliases
for the entry namespace work. A rebound prefix, foreign namespace,
missing namespace, reversed order, missing child or extra child fails.
An unbound reference prefix is invalid. An unresolved reference to an
absent global is unsupported.

## Evidence

The [runner](replay.py) checks the original input, signed dependencies,
alpha.79 assembly and prior audit output before generating 76 variants.
Each has 21 doc inputs and six foo inputs. The fixture probe keeps the
original instance unchanged. The foo probes test the choice only when
foo explicitly selects A. Otherwise foo is absent or has implicit anyType.

| Outcome | Count |
| --- | ---: |
| Compiled schemas | 20 |
| Unsupported during assembly | 42 |
| Invalid during assembly | 1 |
| Unsupported during compilation | 12 |
| Invalid during compilation | 1 |
| Valid instances | 114 |
| Invalid instances | 407 |
| Unsupported instances | 19 |
| Unassessed inputs | 1,512 |

Both sessions agree on all 2,052 observations in the [receipt](review.json).
For the 56 valid doc inputs, [typed reads](Reads.cs) compare 110 ordered
values and both XML exports, including preservation of surrounding spaces.
The 19 unsupported assessments concern nested content under implicit
anyType. They are distinct from the 1,512 inputs with no compiled schema.

## Proposed implementation order

Record immutable specification adoption before changing semantics.
First isolate one two-branch choice with one optional singleton and one
required singleton. Exercise the named type directly with foo and verify
empty, single, repeated and foreign children. Keep unused named types
subject to eager compilation. The optional group is a diagnostic control
for this shape, with no claim of general equivalence.

Then qualify one closed import carrying a bare global declaration beside
an entry sequence of two local references. Preserve both declarations
and their source namespaces. Test the original foreign pair against
the matching entry pair, aliases and rebound prefixes. Check the malformed
library controls independently. Count the original only after both sessions
compile the unchanged catalog and reject its instance for the wrong name.

## Reproduction

Set $payload to the signed beta.12 replay directory and $library to the
isolated alpha.79 Bosak.Schema.dll.

```powershell
python -B docs/schema-rc-readiness/particlesdb006-review/replay.py $payload $library
```
