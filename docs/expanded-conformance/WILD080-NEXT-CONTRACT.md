# Preflight for the wild080 skip wildcard

Both native assessment facades reproduced the same results in all eight controls using the assembly from published Bosak.Schema 0.56.0-beta.8. The original fixture is pinned at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. [Original schema](upstream/saxonData/Wild/wild080.xsd) [Probe input](WILD080-PROBE-REQUEST.json) [16 facade observations](WILD080-PROBE-RESULTS.json)

| Control | Observed result |
| --- | --- |
| Unchanged original | Catalog assembly succeeds. Compilation reports Unsupported at the sequence particle. |
| Remove the global declaration, replace its alternative with an explicit integer type, or use a distinct name for the wildcard child | Compilation reaches the same sequence-particle guard. |
| Remove the skip particle, leaving the global alternative | Compilation reports Unsupported at the global declaration’s child structure. |
| Remove both the skip particle and the global declaration | The required local date validates, and equivalent XML is preserved. |
| Use an invalid local date or a non-integer wildcard value | Compilation still stops at the skip particle, so these controls do not yet reach assessment. |

First qualify one required date followed by one required local skip particle. Preserve document order and the original date declaration. Verify that only the second element is skipped, including when a same-name global integer declaration exists. The wildcard match should preserve the original node without acquiring that global declaration or integer value. Then qualify the separately declared unconditional type alternative and replay the unchanged fixture. XSD 1.1 excludes skip wildcards from the implicit declarations used by the Element Declarations Consistent constraint. [XSD 1.1 Structures §§3.8.6.3 and 3.10](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-element-consistent)
