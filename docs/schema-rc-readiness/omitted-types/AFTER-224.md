# Local attribute omissions after PR 224

19 December 2026. [PR 224](https://github.com/Fytala-Charles/Bosak.Schema/pull/224)
merged at 5f5a727e888aca8c25246a8cbfe011a3ede5384b. The
[qualified assembly](../attribute-key-references/package-replay.json)
reproduced the 196-case output byte for byte. There are 59 expected valid
results, 34 expected invalid results and 103 refusals across 90 groups.

## Which cases to investigate next

Prioritize **ctA047 and ctA048**. Each schema declares a named complex type
with simple content extending xs:string and one optional local attribute
without a type. The type names are _foo and _1. The original instances
supply attrTest. Both sessions refuse the original schemas at compilation.

The [probe](after_224.py) uses the [historical generator](replay.py)
on the same eleven groups as the [earlier investigation](README.md).
Both sessions agreed on all 55 rows. The table counts groups that
compiled and returned the expected valid assessment.

| Schema variant | Groups | Cases |
|---|---:|---|
| Original | 2 | ctB111 and ctE007 |
| Explicit empty type | 0 | None |
| Malformed type name | 0 | None |
| Explicit xs:anySimpleType | 0 | None |
| Explicit xs:string | 4 | ctB111, ctE007, ctA047 and ctA048 |

All other rows returned Unsupported at compilation. The seven groups
unresolved even with xs:string were attgC025, attgC026, groupB010v,
ctA049, attF003, attJ008 and attMb008. Their schemas need separate review.
The two original successes follow the [named group change](../optional-group-attributes/README.md).

For ctA047 and ctA048 the probe ran four additional instances against
each original and its explicit string variant, giving 16 more rows.
Both string variants accepted an absent attribute and a value containing
spaces. Both rejected an unknown attribute and a child element. The
originals still stopped at compilation. This measures outcomes only.
It establishes neither whitespace preservation nor declared type identity.

## Next implementation boundary

Review the [simple content compiler](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)
where it passes a specific implicit attribute to CompileAttributes.
Keep the general scalar fallback unchanged. Before implementation record
the specification adoption separately. Test the canonical declaration,
untyped atomic projection, exact text readback and absent attributes in
both sessions. Include negative controls for constraints, references,
qualified attributes, required uses and multiple attributes. Keep explicit
types and grouped declarations on their existing paths.

## Reproduction

Use the signed beta.12 replay directory for the harness and input. Supply
the Bosak.Schema.dll from the isolated 0.57.0-alpha.14.local package
qualified for PR 224. The verifier checks the recorded hashes before
launch and only writes generated controls in a temporary directory.
Six verifier tests and two full diagnostic runs passed locally.

```powershell
python -B docs/schema-rc-readiness/omitted-types/test_replay.py
python -B docs/schema-rc-readiness/omitted-types/after_224.py $payload $library
```

No production code, frozen input, baseline or release decision changed.
