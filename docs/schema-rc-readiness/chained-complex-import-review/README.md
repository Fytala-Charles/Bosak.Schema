# Qualified complex extension across imports in elemZ009

23 December 2026. This review uses the [imported notation package](../imported-notation/README.md)
at d93a1637c07de14beed108c9d3ac7e125feae1ff and the identical tree at
2fb673a55c66af29e241df039edc44540797fc93. No engine behavior changed.

The [entry schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/element/elemZ009.xsd)
declares root and its required child a in namespace main. That child
uses [type a](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/element/elemZ009_a.xsd)
from namespace a. Its extension of [type b](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/element/elemZ009_b.xsd)
requires an inherited {b}b followed by {a}a. Both leaves use implicit
anyType. The original expected-valid instance stops at catalog assembly.

## Results

The [runner](replay.py) reproduces the original documents and instance
byte for byte. It varies the placement of the base and derived types,
namespace spelling, extension and leaf types. Each schema has 20 inputs.
The ordered input follows the control's declaration namespaces. The
fixture input retains the original namespace arrangement, with names
rewritten consistently for the URN controls.

| Schema arrangement | First observed result |
| --- | --- |
| Original chain, both types in one library, imported flat sequence, or local extension of an imported base | Relative imports fail the namespace check. Absolute imports fail the foreign component check. Both leaf types give the same result. |
| Both types local with a target namespace | The extension reaches a check requiring an abstract product base. |
| Same local declarations with an abstract base | The next check requires a specific inherited product layout. |
| Both types local without a target namespace | Explicit string leaves compile. Implicit anyType leaves reach the abstract base check. |
| Local flat sequence | Both leaf types compile with relative, absolute and absent target namespaces. |

With URNs, removing the middle document is unsupported and a mismatched
middle namespace is invalid. With relative names, the missing middle
leaves the local type unresolved at compilation. Changing or removing
the final library never gets past the earlier refusal in the supplied
middle document. These cases do not establish that the final catalog
edge is checked.

All seven admitted variants accept the correctly ordered pair and reject
reversal, missing or repeated children, wrong names and a repeated
owner. Nested content inside the inherited position is unsupported for
implicit anyType and invalid for string. The [read check](Reads.cs)
compares both scalar positions with node paths [0,0] and [0,1] and both
XML exports. The two values retain the spaces around 007 and the text
two. These reads establish local behavior only.

## Implementation boundary

Record the immutable specification revision, sections and scope before
changing behavior. Start with the three supplied documents, two explicit
import edges and one required qualified element in each sequence.
Resolve each location against its own document and each QName at its
use site. Validate both target namespaces and refuse absent documents
without fetching them. Recheck both missing and mismatched library
controls after the first assembly check is lifted.

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
currently limits foreign components. In the [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs),
preserve each type's own namespace when binding qualified leaves. Verify
the derived type's link to its base and the inherited declaration's
identity. A flattened sequence is useful as an ordering control but
cannot establish either property. Keep existing product extension
restrictions and anyType assessment limits intact.

## Reproduction

Use the signed beta.12 replay directory and the original qualified DLL
from the isolated imported notation consumer. The runner verifies the
input, binary and output hashes and compares the [report](review.json).

```powershell
$library = "obj/ino74-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release/Bosak.Schema.dll"
python -B docs/schema-rc-readiness/chained-complex-import-review/replay.py $payload $library
```

Both sessions reproduced the 196 frozen outcomes and agreed on 800
controls. Of these, 660 stopped before assessment, 21 validated, 109
were invalid and ten returned Unsupported during assessment. The
report includes 41 compilation traces and 14 typed reads.
