# Global Boolean type alternative preflight

The unchanged `typeAlternatives_006_2` schema and instance come from xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. Both files match the SHA-256 hashes in the expanded conformance inventory. The probes use the same Schema assembly as the verified `cta0042` delivery at `59700979`. [Inventory](../expanded-conformance/CASES.json) [Probe input](PROBE-REQUEST.json) [34 observations](PROBE-RESULTS.json)

| Probe | Result on both facades |
| --- | --- |
| Unchanged upstream fixture | Unsupported during complex-content restriction compilation. |
| Global selector redirects to the declared base and the derived type is removed | Unsupported because the typed global declaration has an alternative child. This control isolates declaration handling. |
| Derived type selected directly, with the global selector removed | Unsupported at the same complex-content restriction boundary as the original case. |
| Base type selected directly | Optional children and the optional Boolean attribute validate. A malformed Boolean is invalid. |
| Derived sequence written directly with the Boolean attribute declared explicitly | The original instance and an instance without the attribute are valid. Missing or reordered required children, an omitted base particle supplied in the instance, and a malformed Boolean are invalid. |

## Next implementation contract

1. Qualify the named complex-content restriction independently. Start with a closed, distinct-name string sequence whose derived positions form an ordered subsequence of the base. Allow the retained particles to become required and omit only optional base particles. Retain the original optional Boolean attribute use and preserve the direct base type component. Verify supplied, absent and malformed attribute values, required children, sequence order, and rejection of omitted particles. Review XSD 1.1 Structures sections 3.4.2, 3.4.6.3 and 3.4.6.4 before implementing.
2. Qualify a global typed declaration with one named Boolean-cast alternative. Evaluate the original attribute lexeme before assessment, route `true` and `1` to the restriction, and exercise `false`, `0` and absence on the declared base. Keep the original root declaration and record the selected named type and canonical attribute use. Review XSD 1.1 Structures sections 3.3.4.1 and 3.12.2–3.12.6 and XPath 2.0 cast semantics before implementing.
3. Rerun the unchanged upstream case and its branch-sensitive controls through both facades, then compare the frozen suites against the `cta0042` delivery.

The preflight adds evidence and changes no engine behavior. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XPath 2.0](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
