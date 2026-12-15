# Finite local type alternatives over a mixed base

Recorded before implementation on 14 December 2026 on Schema base `1ce448f2b1cee9f87d4a376d944edef2f665bb55` with the [local wild074 candidate](WILD074-SIBLING-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.4, 3.12.4 and 3.12.6 cover type selection and alternative constraints. Sections 3.4.2, 3.4.4 and 3.4.6 cover mixed content, simple-content restrictions and inherited attributes. Sections 3.8 and 3.9 cover sequence occurrences. The [5 April 2012 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 2.4.1, 3.3.1 and 3.4.13 govern union member order, string and integer.

Limit the candidate to an inline root sequence with one finite local use of a named mixed base, no child particles in the base and one optional unqualified type attribute of xs:anySimpleType. Test lexical attribute equality in document order for each occurrence. Use the declared mixed base on fallback. Restrict derived branches to direct anonymous string or integer restrictions and ordered integer/string unions. Preserve the shared attribute use, original declaration and actual member type. Exclude arbitrary XPath, unbounded repetition and instance type overrides on the table.

The [request](S3-12V01-REQUEST.json) includes the original W3C xsdtests fixture at `7bc3365c652a322f3d762021b3879eb92dae7e30` and authored reductions for the base and integer branch.

## Results

The [preflight](S3-12V01-PREFLIGHT.json) on local 0.56.0-beta.11.45 refused all 38 observations at compilation. The [candidate replay](S3-12V01-REPLAY.json) matches all 38 through both facades, with 22 valid and 16 invalid assessments across direct and catalog routes. The two original observations repeat one upstream case. The other 36 observations use authored inputs.

The [component checks](S3-12V01-PROOF.json) verified the original local declaration across four occurrences, the shared attribute use, the direct derivation links and the selected governing types. The numeric title has integer value 122323. The union selects string for D413. The last title uses the mixed default. In the proof, a null actual value denotes no separate atomic override. Both routes use the same Schema DLL as the package consumer.

The supported shape has one global inline sequence, one unqualified local element with minimum zero or one and finite maximum one to sixteen, and a named mixed base in a nonempty target namespace. A table has one to four tested branches with a final explicit default referring to that base. Each test is limited to 128 characters. The base without a table is also covered. Both the attribute selector and each child occurrence retain their original XML.

Only the original s3_12v01 case changed in the [broader replay](S3-12V01-BROADER.json). Both facades now match 33 of 35. These are selected examples and do not measure total XSD 1.1 conformance.

## Remaining cases

The [follow-up preflight](S3-12V07-V09-PREFLIGHT-REQUEST.json) and [30 observations](S3-12V07-V09-PREFLIGHT-REPLAY.json) include both originals and separate authored reductions. Both original cases remain Unsupported. The two routes agree with both facades. Catalog diagnostics identify the following obstacles.

1. For s3_12v07, limiting repetitions and removing alternatives and restrictions still leaves the two explicitly typed xs:anySimpleType attributes unsupported. Changing only those attribute types in that reduction to xs:string yields two valid assessments. Restoring the derived enumerations exposes a separate base-attribute restriction refusal. Next, preserve both original attribute declarations through simple-content extension and restriction. Then check constructor conversion errors, branch ordering, fallback and repeated occurrences. Keep the original decimal-looking values unchanged.
2. For s3_12v09, the original table reaches the inherited integer selector path. Removing the alternatives exposes the wildcard particle restriction. Even the isolated mixed address base with a lax wildcard fails compilation. Qualify that base before the derived address sequences and nested selectors.

These diagnostic probes do not change either remaining case or adopt new semantics.

## Qualification

The Release build completed with zero warnings and errors. All 33,580 source tests passed, including 2,416 internal tests. The 31,164 public consumer tests also passed against the isolated unpublished package 0.56.0-beta.11.46. Both inventories retained all previous names. Seventeen new tests exercise first-match selection, typed reads, inherited attributes, fallback, occurrence bounds, XML preservation and unsupported tables.

The assembly informational version is Git-derived at 0.56.0-beta.11.47. The source, package, consumer and replay DLL hashes agree. The previous API inventory of 55 types and 663 members is unchanged. All nine Core 1.86.0 payloads and both package notice files match their baselines. Thirteen prior regression replays remain byte-identical. The original fixture hashes match the frozen manifest. [Qualification receipt](S3-12V01-QUALIFICATION.json)
