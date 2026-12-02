# Explicit closed content adoption

The immutable specification is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.4.2.3 clause 6.1 applies the explicit content type for `mode="none"`. Section 3.4.3 clause 4 prohibits an `xs:any` child for this mode.

The native profile applies these rules to its existing inline global-root atomic sequence owner shape. Named, derived, mixed and default open content remain outside this slice. This adoption adds no frozen fixture admissions.

## Next frozen case

The original `open010.xsd` (SHA-256 `edfc8b3f9072d3726f36181e074f62c430f07306fef5c32c6a403d4f519fa55e`) still returns `Unsupported / DeclarationShape` for both its valid and invalid instances. It combines a schema default with `appliesToEmpty="false"`, an explicit lax suffix and an empty sequence. Isolate those three inputs in diagnostic copies, then verify the unchanged positive and negative originals through both facades before admitting them.

## Verification

All 31,849 Release tests passed (2,331 internal and 29,518 public). Four new assertions exercised the closed sequence and the extra-child rejection across both facades. Two existing assertions now classify the malformed wildcard declaration as invalid. All 756 recorded replay observations had identical outcomes. [Replay summary](REPLAY-SUMMARY.json)
