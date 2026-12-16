# Interleaved all groups and skip namespace unions

Recorded before implementation on 16 December 2026 at Schema revision `1d5bb3d79b4749d6215371f56a5d55044df9c121`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4, 3.8, 3.9 and 3.10, including complex type extension, particle attribution and wildcard union. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.4.17 for the existing int validation path.

For the bounded all extension, admit unrestricted lax interleave on both types. Keep the existing requirements on member types, uniqueness and group sizes. For a flat sequence with a required repeating first particle and optional singletons, investigate the union of an enumerated skip wildcard and a negative skip wildcard on an empty extension. Give reachable declared particles precedence over open content. Keep the text-only skip and 16-child limits. General wildcard composition, process mode changes and arbitrary particle graphs remain outside this extension.

Use the [original cases](FOLLOWUP87-MANIFEST.json) and [all-group controls](FOLLOWUP90-NEXT.json). Retain historical inputs and results.

## Local qualification

Unpublished `0.56.0-beta.11.91` matches all three additional original instances. Direct and catalog sessions pass PopenContent/s3_4_1v10 and both Open/open047 cases. No public API changed.

The [41-instance review](FOLLOWUP87.md) has 23 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP91-2001.json). Only assert_034 differs from its original expectation at those dates. At [1 January 2026 UTC](FOLLOWUP91-2026.json), 24 match. All three contexts retain 17 Unsupported. Signed beta.11 matches four. These sample counts do not measure overall conformance.

Both sessions match all [72 all-group controls](FOLLOWUP91-ALL.json) from [follow-up 90](FOLLOWUP90-NEXT.json), including the 24 with interleave on both types. The [64 wildcard controls](FOLLOWUP91-UNION.json) cover disjoint and overlapping namespaces, local names, invalid integers and optional particles. Both sessions [match all 64](FOLLOWUP91-UNION-RESULTS.json). The original 98 date and open-content controls, 90 temporal controls and 80 language controls retain their recorded results.

The [qualification receipt](FOLLOWUP91-QUALIFICATION.json) covers 34,745 source tests and an isolated package replay of the same 32,320 public tests. All 151 frozen instances remain green.

## Next investigation

The [192 identity controls](FOLLOWUP91-NEXT.json) vary local and global declarations, finite and unbounded repetition, string and Name values, atomic and list references, and the presence of key and keyref. Both sessions [match 32 cases](FOLLOWUP91-NEXT-RESULTS.json), all finite sequences without identity constraints. The other 160 return Unsupported during compilation.

For Id/id022, first isolate a finite repeated simple-content element with a required attribute key. Then compare atomic references with singleton and multi-item list references. Separately qualify unbounded global references under a shared assessment limit. Record the specification scope before changing identity semantics.
