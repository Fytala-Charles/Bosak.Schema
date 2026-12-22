# Mixed title restrictions in s3_12v03

22 December 2026. This review uses the [inline title package](../inline-title-alternatives/README.md)
at 697a7e2810cc2d11041c34f4a0d29f662933d0ce and the identical tree at
70490aa322bff79dee2f068613dd3a0f20aecc7f. No engine behavior changed.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_12/s3_12v03.xsd)
omits the type attribute on the local title. Its text and number tests
both select anonymous mixed complex types restricting titleType. They
declare the type attribute as xs:string. The inline default retains
xs:anySimpleType on that attribute. The number label alone gives no
reason to parse the element content as an integer.

## Evidence

The [replay](replay.py) checks the original 196 results and reconstructs
the original schema byte for byte as the first of 30 distinct controls.
The main matrix crosses the local type declaration, presence of IDs,
three content models and two default forms. Six additional variants
isolate the four IDs, explicit xs:anyType and the complexContent wrapper.
Each schema receives the upstream instance and 104 additional instances.

| First result | Schemas | What changed |
| --- | ---: | --- |
| Mixed sequence required | 13 | All 12 variants without a local type and the explicit xs:anyType variant |
| Unsupported schema attribute | 12 | Six typed variants retaining IDs, two bare mixed variants and four isolated IDs |
| Unexpected child structure | 1 | Removing mixed from the two tested complexContent wrappers |
| Tested inline type required | 2 | Simple-content tests with an untested inline default |
| Compiled | 2 | Explicit titleType, no IDs, simple-content tests and a named default |

The [report](review.json) records 134 valid, 76 invalid and 2,940
unassessed controls. Both admitted variants accept the upstream instance.
The string control accepts 78 of 105 instances. The integer control
accepts 56. The 22 differences cover 15 placements of nonnumeric text,
five repeated counts, an empty title and a decimal under the number test.

The [typed comparison](../inline-title-review/Reads.cs) reads five values
per admitted schema through both public sessions. Under the number test,
007 becomes integer 7 in the integer control and remains string 007 in
the string control. Both exports preserve 007. Neither simplified control
proves which anonymous mixed type governs the original title.

## Compiler boundaries and recommended order

1. [Table discovery](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L1341)
   currently requires a named local type. Isolate the original omitted
   type and derive the restriction base from the branches without changing
   the title declaration.
2. [Branch compilation](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3213)
   requires simpleContent. Qualify the two mixed restrictions and the
   [untested inline default](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3292)
   separately. Check each governing type, its base and its attribute use.
   Equal text values cannot distinguish these branches.
3. Validate ID syntax and uniqueness across alternatives and inline types.
   Each ID by itself blocked the admitted string control. The id3 probe
   places that ID on a tested anonymous type because the simplified default
   has no anonymous type. Recheck its original placement in the final schema.

Record the specification revision and scope before implementation. Preserve
the original fixture, occurrence bounds, first-match order and this report.

## Reproduction

Use the signed beta.12 payload and the qualified local DLL from the linked
package. The runner checks binary and audit hashes before comparing
the regenerated results, 31 compilation traces and ten typed reads.

```powershell
python -B docs/schema-rc-readiness/mixed-title-review/replay.py $payload $library
```
