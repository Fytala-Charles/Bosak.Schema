# Sequence wildcard limits in s3_10_1v02

23 December 2026. Diagnostic review of the [particlesDb006 package](../particlesdb006/package-replay.json)
from e9bea0d1931f20546bcc38e954436de195e03182, unchanged at
8210bedbd580ccf1465f44411bbfc63eb4e2aa03. The 196 original cases
retain 114 valid matches, 71 invalid matches and 11 unsupported cases.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/valid/S3_10_1/s3_10_1v02.xsd)
declares a named complex type containing one lax wildcard with a
minimum of one and an unbounded maximum. The original instance has
one integer child with expanded name `{a}b`. The upstream expectation
is valid. Both sessions stop at compilation.

## First refusal by schema shape

[ReadOptionalElementWildcard](../../../src/Bosak.Schema/Assessment/NativeStrictSuffix.cs)
checks the owner before the attributes and occurrence bounds. The
[namespace parser](../../../src/Bosak.Schema/Assessment/NativeStrictAttributeWildcard.cs)
separately checks each token. The table counts synthetic catalogs,
including one byte-for-byte reconstruction of the schema.

| First result | Catalogs | Isolating condition |
| --- | ---: | --- |
| Inline global owner required | 48 | All named variants |
| Unsupported schema attribute | 24 | Inline with notQName, alone or with notNamespace |
| Optional negative constraint required | 14 | Remaining required variants or optional singleton without notNamespace |
| Unbounded occurrence refused | 6 | Inline zero-or-more without notQName |
| Namespace token refused | 2 | Optional inline singleton with relative exclusions b and c |
| Compiled | 2 | Optional inline singleton with exclusions urn:b and urn:c |

Changing just the target namespace to urn:a does not clear the token
refusal. Changing just the exclusion list and its prefix bindings to
absolute URIs does. In that last control the original instance validates
and its child yields integer 1. Both admitted controls accept empty
content, reject repeated children, reject both excluded namespaces
and reject malformed content for the known integer declaration.
The original named wildcard remains unsupported.

## Next experiments

Separate named ownership from occurrence handling before extending
namespace exclusions. Test explicit QName exclusions with in-scope
bindings intact. The original unprefixed token `b` appears under the
schema default namespace, while the instance child inherits `a`.
Compare it with an explicitly bound `a:b` exclusion and a rebound alias.
The optional wildcard path currently copies the wildcard into a
detached element, so inherited bindings need specific tests. None of
the successful controls exercised notQName. This review changes no
engine behavior or specification adoption.

## Reproduction

Use the signed beta.12 replay directory as `$payload` and the qualified
alpha.80.local Bosak.Schema.dll as `$library`. The [runner](replay.py)
checks the pinned binaries, input and original output before comparing
1,584 observations across 96 catalogs against [the receipt](review.json).
It reuses the [typed reader](../particlesdb006-review/Reads.cs) to verify
11 integer values and 11 XML exports per session.

```powershell
python -B docs/schema-rc-readiness/s3-10-1v02-review/replay.py $payload $library
```
