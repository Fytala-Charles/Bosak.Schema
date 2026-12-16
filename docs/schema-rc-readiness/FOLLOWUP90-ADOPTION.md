# Inherited language selection and open content

Recorded before implementation on 16 December 2026 at Schema revision `6f51b63921f8f50ee60fdbf89a2f2a28085d290e`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.2?3.5, 3.9, 3.10, 3.12 and 3.15, [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.4.3 and [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) section 3.5.

Apply inherited attribute uses to the existing bounded chapter tables. A local value takes precedence for its own element. Preserve the parent value for later siblings. Limit selection to the existing literal equality expressions and supported reference graphs. Keep existing occurrence budgets.

For closed local sequences, explicit open content mode none suppresses the schema default. For an empty extension with mode none retain the explicit base interleave wildcard. Limit this work to the selected sequence shapes and lax namespace wildcards. Do not infer general wildcard union, extension, annotation or XPath support.

Use the [original cases](FOLLOWUP87-MANIFEST.json), [language controls](FOLLOWUP89-NEXT.json) and [open-content controls](FOLLOWUP87-PROBES.json).

## Local qualification

Unpublished `0.56.0-beta.11.90` matches eight additional original instances. Both direct and catalog sessions pass cta0010, cta0011, open004 and open031. No public API changed.

The [41-instance review](FOLLOWUP87.md) has 20 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP90-2001.json). Only assert_034 differs from its original expectation at those dates. At [1 January 2026 UTC](FOLLOWUP90-2026.json), 21 match. All three contexts retain 20 Unsupported. Signed beta.11 matches four. These sample results do not measure overall conformance.

Both sessions match all [80 language controls](FOLLOWUP90-LANGUAGE.json) from [follow-up 89](FOLLOWUP89-NEXT.json). Tests cover explicit and implicit defaults, declared and referenced parent attributes, local precedence and sibling isolation. The [98 earlier controls](FOLLOWUP90-CONTROLS.json) now all match, including the eight open004 and open031 variants. All [90 temporal results](FOLLOWUP89-NEXT-RESULTS.json) remain unchanged.

The [qualification receipt](FOLLOWUP90-QUALIFICATION.json) covers 34,730 source tests and an isolated package replay of the same 32,305 public tests. All 151 frozen instances remain green.

## Next investigation

The [72 all-group controls](FOLLOWUP90-NEXT.json) compare suffix and interleave on the base and extension. They vary target namespace, nesting and wildcard placement and include missing members and invalid integers. Both sessions [match all 48 cases with a suffix base](FOLLOWUP90-NEXT-RESULTS.json). Both reject all 24 cases with interleave on both types at compilation.

For PopenContent/s3_4_1v10, inspect the all-group extension check that requires a suffix wildcard on the base. First record adoption evidence for combining the two unrestricted lax interleave wildcards. Keep the existing suffix combinations and check the original instance with its schema location.
