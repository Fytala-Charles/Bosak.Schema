# Imported attribute exclusions in s3_10_6ii02

23 December 2026. This review uses the [singleton import package](../imported-singleton-element/README.md)
at dd4199b17a331836ef84e3918b91d4e0d43d867d and the identical tree at
0c23de2f2016ab931b1d1312630e08235e93acac. No engine behavior changed.

The [original entry](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_10_6/s3_10_6ii02.xsd)
declares a named type with a strict attribute wildcard. Its negative
namespace list excludes b and a. The QName exclusion removes c:a.
Two supplied libraries declare integer attributes in b and c.
The expected-invalid instance combines several independent errors.

## Where the original stops

The [runner](replay.py) changes namespace names consistently in the
schemas and instances while keeping catalog keys and locations fixed.
It compares seven wildcard rules under named and inline owners, six
partial substitutions, two standalone schemas and six catalog changes.

| Owner and libraries with both exclusions | First observed result |
| --- | --- |
| Named, original names | Assembly requires an absolute import namespace. |
| Named, all URNs | Assembly refuses the foreign component. |
| Inline, original names | Assembly succeeds. Compilation rejects the relative b token in the namespace list. |
| Inline, only b changed to a URN | Both sessions compile and reject the original attribute combination. |
| Inline, only a or c or both changed to URNs | Compilation still refuses b. |
| Named or inline, all URNs and imports removed | Both compile. Only the empty attribute set passes. |

The [assembly check](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
in IsAttributeImportEntry recognizes the inline owner. The named type
falls outside that shape. The [wildcard compiler](../../../src/Bosak.Schema/Assessment/NativeStrictAttributeWildcard.cs)
accepts a literal target namespace in this list. The relative imported
name b encounters a separate token check. An absolute b alone suffices
for the inline case even when a and c remain relative.

## Independent assessment controls

With the inline owner, all URNs and both exclusions, exactly four
inputs pass. They are the empty attribute set and three integer forms
of c:b, including an alternate prefix. Reversing import order gives
the same outcomes.

| Attribute | Evidence from the strict inline controls |
| --- | --- |
| Unqualified d | Fails even with neither exclusion. The declared a:d belongs to the entry namespace. |
| a:d and b:a | Pass with the QName exclusion alone. The negative namespace list rejects both. |
| c:a | Passes with only the negative namespace list. The QName exclusion rejects it under either prefix. |
| c:b | Accepts signed integers. Rejects decimal and alphabetic text. |

The [typed checks](Reads.cs) compare scalar and node reads and both
XML exports. The values +007, -02 and -12 read as 7, -2 and -12 while
their lexical forms survive export. Missing either library or using a
string declaration is unsupported. Mismatched target namespaces and
duplicate global declarations are invalid.

## Implementation boundary

Record the immutable specification revision and deviations before
implementation. Start with one named wildcard type bound to the root,
the two supplied integer libraries and the entry global attribute.
Verify the root type QName and preserve the original type identity.
Limit relative namespace list admission to the matched catalog profile
and compare namespace strings literally. Keep the existing rules for
other wildcard owners. Verify declaration identity, prefix rebinding,
unknown names and strict integer validation independently. Preserve
the original catalog and avoid fetching documents.

## Reproduction

Use the signed beta.12 replay directory and the qualified local DLL.
The [report](review.json) records the original and 42 control traces.
Both sessions reproduced the 196 frozen results. Of 840 observations,
520 stopped before assessment, 89 validated and 231 were invalid.
Fourteen compiled variants with imports supplied 42 typed reads.

```powershell
python -B docs/schema-rc-readiness/imported-attribute-review/replay.py $payload $library
```
