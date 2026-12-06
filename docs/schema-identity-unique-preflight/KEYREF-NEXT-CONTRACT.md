# Department and employee keyref preflight

The unchanged W3C cases `s3_11_2v05i` and `s3_11_2ii06i` declare two unbounded named particles, `dept` and `Employee`. The root declares an integer key for each particle and a keyref from the employee department number to the department key. The valid instance references two existing departments. The invalid instance references department `103`, which is absent. The probes use the qualified Schema assembly from `daac226b` and the exact sources from W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. [Pinned test metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmMeta/xpathDefaultNSonKeyKeyRefUnique.testSet) [Probe input](KEYREF-PROBE-REQUEST.json) [28 observations](KEYREF-PROBE-RESULTS.json)

| Control | Result through both native facades |
| --- | --- |
| Unchanged originals | The catalogs assemble and compilation rejects the root child structure. |
| Remove all constraints and keep either or both maxima unbounded | Compilation rejects the unbounded occurrence on a multi-particle sequence. |
| Remove all constraints and cap both particles at two | Both original instances validate and preserve equivalent XML. |
| Remove all constraints and cap both particles at three | Compilation exceeds the native representation ceiling. |
| Cap both particles at two and keep the two keys | Compilation rejects the root child structure. |
| Cap both particles at two and keep just the department key | Compilation rejects a root key on a sequence with two direct particles. |

## Next implementation contract

1. Qualify the two repeated named particles without identity constraints. Keep a shared document budget and charge three scalar values per department and four per employee. Two of each need 14 scalar slots. Check the original order, required positions, exact schema maxima, and capacity boundaries using different mixes of departments and employees.
2. Qualify two root keys on the admitted sequences with one required typed `xs:int` field per selected owner. Keep the two sets separate. Scope the descendant selectors to the compiled owners and reject missing fields and duplicate values.
3. Bind the keyref's original `refer` QName to the department key and check employee department values against that set. Replay the unchanged valid case and the invalid reference to `103`, plus typed aliases and scope controls.

This preflight changes no engine behavior. Each implementation slice needs its own adoption record against the immutable specification revision. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
