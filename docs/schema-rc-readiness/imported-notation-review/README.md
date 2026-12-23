# Imported notation in Notation/targetns00101m2

23 December 2026. This review uses the [named wildcard package](../named-attribute-exclusions/README.md)
at 249e1f2081eb414c77f92c7e68ccf3b1272a8d20 and the identical tree at
a560ef2c04818b45bbf87bf08e7291c4fa2464a8. No engine behavior changed.

The [entry schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/Notation/targetNS/targetNS00101m/targetNS00101m2.xsd)
declares a string root a and a named type Picture. Picture has an
optional type attribute restricted to the NOTATION value test:png.
The [library](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/Notation/targetNS/targetNS00101m/targetNS00101m1.xsd)
declares png and a second global string element a under tck_test.
The expected-valid instance uses only the entry string root. The full
audit identifier distinguishes this fixture from the model group case.

## Assembly and compilation

The [runner](replay.py) compares the original root and a root using
Picture, each with relative names and absolute URNs. Every combination
has fourteen schema variants and sixteen inputs. The first variant
retains the original documents and instance byte for byte.

| Supplied library | Relative names | Absolute URNs |
| --- | --- | --- |
| Both components, notation alone or element alone | Import namespace refused | Foreign component refused |
| Empty library | Import namespace refused | Undeclared notation invalidates schema |
| Missing document | Undeclared notation invalidates schema | Closed catalog refuses missing document |
| Mismatched target namespace | Import namespace refused | Invalid catalog binding |

Both root choices give the same first refusal in each row. Neither
removing the foreign string element nor removing the notation alone
opens the absolute import path. The relative missing-document result
reaches compilation because the supplied-library namespace check
does not run on the absent entry.

## Local controls

Moving png into the entry namespace and rebinding the enumeration
allows both roots to compile. A public identifier and a system identifier
work independently. Duplicate declarations, missing identifiers,
unbound enumeration prefixes and undeclared names invalidate the schema
even when Picture is unused. A local png cannot satisfy test:png while
test still names the library.

The string root accepts the original instance and preserves the spaces
around 007. The ten attribute-bearing inputs on that root are unsupported.
With Picture active, the empty root and four spellings of the entry
notation pass. Prefix aliases, a matching default namespace and extra
spaces yield the same expanded name. A foreign name, missing namespace,
wrong case or qualified attribute fails. The [typed reads](Reads.cs)
verify the public QName values and both XML exports. They establish
local behavior only. The imported case never reached assessment.

## Implementation boundary

Record the immutable specification revision, sections and deviations
before implementation. Preserve the two supplied documents and distinguish
both global a declarations by expanded name. Require exact import
namespace matching and preserve the facet's original prefix binding.
Never satisfy the enumeration from an unrelated same-name notation.

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
checks the enumeration value before and after projection. In
[NativeDecimalSchema](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs),
ReadNotations currently assigns every notation to the entry namespace
before imported metadata is applied. Include the foreign namespace in
the notation registry and verify its identity internally. Keep the
[enumeration membership check](../../../src/Bosak.Schema/Assessment/NativeInterchangeFacets.cs)
active for unused types. Verify the original string root and a Picture
instance using a foreign png alias, including a same-name local decoy,
a missing library and duplicate declaration controls.

## Reproduction

Use the signed beta.12 replay directory and the original qualified DLL
from the isolated named wildcard consumer. The runner checks the DLL
against its package receipt. A later rebuild may carry a different hash.

```powershell
$library = "obj/na73-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release/Bosak.Schema.dll"
python -B docs/schema-rc-readiness/imported-notation-review/replay.py $payload $library
```

The [report](review.json) contains 57 traces including the original.
Both sessions reproduced the 196 frozen results. Of 896 controls,
704 stopped before assessment, 48 validated, 84 were invalid and 60
returned Unsupported during assessment. Six string reads and 24 QName
reads agreed across sessions.
