# Relative namespace names in four imported schema sets

22 December 2026. This review uses the [required wildcard package](../required-address-wildcards/README.md)
at 1d6d2029cafec6d01b186cf588f48d0e5c1f0a5f and the identical tree at
e8285c8308382465eaa56babf5036b944dc54bbf. No engine behavior changed.

Replacing every relative namespace name with an absolute URN or HTTPS
name still leaves all four originals unsupported. The first refusal
moves from the namespace check to the foreign component check during
catalog assembly. A broader namespace policy alone would gain no cases.

## Namespace substitutions

The [runner](replay.py) tests every subset of relative names with URNs
and repeats the full replacement with HTTPS names. It updates namespace
declarations, namespace constraints and instance hints together. It
checks that reversing the changes restores the exact documents and
instance. Catalog keys, schema locations, prefixes, local names and
QName references stay fixed. All inputs come from the frozen payload.

| W3C fixture at revision 7bc3365c652a322f3d762021b3879eb92dae7e30 | Minimum names replaced to reach the foreign component check | Schema content |
| --- | --- | --- |
| [particlesZ003](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/particles/particlesZ003.xsd) | importedXSD | Named sequence referencing an imported global element |
| [Notation/targetns00101m2](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/Notation/targetNS/targetNS00101m/targetNS00101m2.xsd) | tck_test | Imported notation used in a NOTATION enumeration |
| [s3_10_6ii02](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_10_6/s3_10_6ii02.xsd) | b and c | Two attribute libraries and wildcard exclusions |
| [elemZ009](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/element/elemZ009.xsd) | a and b | Extension across a chain of imports |

Each row describes the first observed refusal. Later stages may impose
other constraints. The notation fixture is distinct from the model
group fixture with the same filename.

## Direct reference and strict wildcard comparison

For particlesZ003, the [report](review.json) compares named and inline
sequence owners with inline strict wildcards allowing local names and
the imported namespace. Each uses the implicit anyType declaration and
an explicit string control. The wildcard maximum is either one or ten.

With the original namespace all eight variants stop at the URI check.
With the URN both reference forms stop at the foreign component check
for both types. All four wildcard forms compile. They accept the
original empty foo and text. Missing, local, undeclared and wrong
namespace children fail. Two foo children pass only with maximum ten.
Nested content returns Unsupported with implicit anyType and Invalid
with string. The wildcard accepts a different set of names from an
explicit reference and cannot substitute for it.

In [NativeSchemaIncludes](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs),
the strict wildcard path registers direct element libraries before the
general foreign component check. Investigate particlesZ003 first.
Compare explicit references with local declarations and verify the
foreign declaration identity, exact namespace spelling, singleton
cardinality and closed catalog lookup. Preserve refusal for missing
libraries and unrelated components. Record the specification revision
and intended limits before implementing a change.

## Reproduction

Use the signed beta.12 replay directory and the qualified local DLL
from the linked package. Both sessions reproduced the 196 frozen
results and agreed on 152 controls across 40 variants. Of those,
120 stopped at assembly, 10 validated, 20 were invalid and two returned
Unsupported during assessment. The report includes 44 traces.

```powershell
python -B docs/schema-rc-readiness/relative-namespace-review/replay.py $payload $library
```
