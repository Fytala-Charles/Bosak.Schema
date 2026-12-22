# Direct imported element references in particlesZ003

22 December 2026. This review uses the [required wildcard package](../required-address-wildcards/README.md)
and the [namespace controls](../relative-namespace-review/README.md)
at 08cedb5657c3daa3489a96d321d9ba21e0a2f1d1. No engine behavior changed.

The [original entry](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/particles/particlesZ003.xsd)
declares doc of type B. Its sequence requires exactly one imp:foo.
The prefix is bound on the reference itself. The [supplied library](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/particles/particlesZ003.imp)
declares foo with implicit anyType. The original instance is expected
valid. Assembly stops at the relative namespace importedXSD.

## What the controls isolate

The [runner](replay.py) compares 39 schema sets on 16 inputs each.
The fixture input follows the namespace substitution, retaining the
foreign child even in same-schema controls. Other inputs bind p to
the namespace of the declaration under test. The entry and foreign
cases explicitly select those two namespaces.

| Shape | Observed result |
| --- | --- |
| Relative import with the library supplied | Six variants stop at the absolute namespace check. |
| URN import with a direct reference | Four variants stop at the foreign component check, including inline owners and explicit string declarations. |
| Same-schema global reference or local declaration | All eight compile. One entry-namespace foo passes. The foreign fixture, missing child and duplicate child fail. |
| URN import with an inline strict singleton wildcard | Both types compile. The foreign fixture passes. An additional declared bar also passes when supplied. |
| Same-schema reference with a different prefix | An alias resolves. Rebinding the prefix to another namespace or referencing an absent name leaves the global unresolved. An unbound prefix is invalid. |

The wildcard can admit another declared name. It cannot implement
the exact name requirement of the reference. For both admitted forms,
nested content under implicit anyType returns Unsupported. Under
string it is invalid. Adding an undeclared attribute to the matched
foo returns Unsupported in both types.

## Catalog checks

Removing the library or pointing schemaLocation at an absent entry
leaves the relative reference unresolved at compilation. Both absolute
forms refuse the missing library during assembly. A mismatched supplied
target namespace is invalid for absolute imports. The relative URI
check occurs first in the corresponding relative control.

With a URN and direct reference, renaming, duplicating or adding a
global still stops at the foreign component check. The strict wildcard
detects duplicate globals as invalid and follows the renamed or added
declaration. These results identify where each route stops. They do
not establish downstream behavior for a direct import.

## Implementation boundary

Record the specification revision, sections and deviations before
implementation. Start with one named sequence, one required reference
and a single implicit anyType global in a second supplied document.
Keep document resolution within the catalog. Require a matching
namespace and local name, resolve the prefix at the reference and
preserve literal namespace spelling. Keep general import rules intact.

Inspect [catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
and [reference binding](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
together. CompileElementReference resolves an expanded name and stores
the original global as referencedDeclaration. Verify canonical declaration
identity internally and check that an unrelated same-name declaration
cannot satisfy the reference. The public reads here establish value
and XML agreement only. No direct foreign reference reached assessment.

## Reproduction

Use the signed beta.12 replay directory and the qualified local DLL.
The [report](review.json) covers the original and 39 control traces.
Both sessions reproduced the 196 frozen results. Of 624 observations,
416 stopped before assessment, 65 validated, 124 were invalid and 19
returned Unsupported during assessment. The [read check](Reads.cs)
compares both public sessions and both XML exports on 37 inputs,
including the spaces around 007 under alternate namespace bindings.

```powershell
python -B docs/schema-rc-readiness/imported-element-review/replay.py $payload $library
```
