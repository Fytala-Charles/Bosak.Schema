# Attribute and attribute-group review

20 December 2026. Both public sessions reproduce the 196 outcomes of
[the local key package](../local-key-scopes/package-replay.json) at
3fdad242097757ff6b1a1b5a68d4c7ef8f08c6aa. Seven expected valid and
three expected invalid attribute cases remain unsupported at compilation.
The original catalogs come from the signed beta.12 audit at W3C test
revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

## What changes the result

The [native replay](review.json) covers 74 schemas, including all ten
original catalogs. Of 630 observations, 419 stop at compilation across
51 schemas. The other 23 schemas yield 67 valid, 126 invalid and 18
unsupported assessments. Both sessions agree. All 193 definitive results
and all ten original expectations agree with the [offline libxml2
XSD 1.0 comparison](comparison.json). It is a diagnostic cross-check.
The original W3C expectations remain authoritative for this audit.

| Cases | Observation |
| --- | --- |
| attMa001 | Replacing the sole choice with a sequence is sufficient. The original unprefixed attributes fail. Qualifying both integer attributes passes. A default element namespace does not qualify attributes. Both inline and named child types behave alike. |
| attF003, attJ008, attMb008 | The sequence controls also need explicit string types on otherwise untyped attributes. The first accepts the original. The second requires bar on the child even when the parent supplies x1 and x2. The third accepts local ca1 and qualified ca2 and rejects the opposite forms. |
| attQ019 | All 16 variants retaining the import refuse the foreign component, including four with unused imports. Removing the import and its uses admits only the explicit string sequence. It rejects the original foreign attributes. The independent validator accepts both namespaces on the original. |
| attgD005 | All four mixed owners refuse compilation regardless of group flattening or replacing the facet with int. The four element-only controls compile but reject the original text. Without text the original restriction admits 1 and 99 and rejects 0 and 100. |
| attgC036, attgC038 | The include plus redefine and two redefines hit the single-directive limit. Projecting the effective groups into one schema accepts both originals, including checks on the second group. These projections omit unrelated declarations. |
| attgC006, attgC007 | A self-only redefinition and an added local attribute encounter different redefine guards. Projected groups check the inherited fixed integer. Flattening requires explicit attribute types. Value 38 fails, 37 and +037 pass. |

The six compiling C006/C007 controls each refuse three instances without
attFix (probes 0, 5 and 6). Supplying 37 with the same extra attributes
(probes 7 and 8) restores definitive results. Treat absent fixed values
separately from schema assembly. The string substitutions and projections
are probes and do not establish type or schema equivalence.

## Recommended order

Start with the single required local complex child in attMa001. Preserve
choice identity, attribute namespaces and existing occurrence checks.
Then investigate omitted attribute types independently for the other
three local choices. Keep foreign imports, mixed content and redefine
assembly separate. Record adoption scope before changing engine behavior.

## Reproduction

Use the signed beta.12 replay directory as `$payload` and the exact
local key package DLL as `$library`. The first command checks the input,
binary and output hashes and builds the existing scalar trace helper.
The second uses lxml with a closed catalog. Run from the repository root.

```powershell
python -B docs/schema-rc-readiness/attribute-cases-review/replay.py $payload $library
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/attribute-cases-review/compare.py $payload
```

This review changes no engine, public API or release artifact. It reuses
the previous source and package qualification. Signed beta.12 remains
the release baseline.
