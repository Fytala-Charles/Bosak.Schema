# Bounded explicit interleave for open007

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2.3.3 and 3.4.4.3 define explicit interleave and the partition of declared particles and wildcard children. Section 3.10 defines wildcard namespace matching and lax processing. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits explicit lax interleave on a sole inline element-only root with a bare sequence of local scalar or anyType particles and at least one anyType particle. The wildcard namespace must exclude all declared particle names. Declared anyType and undeclared wildcard children are bounded to leaves. The existing limit of 16 root children applies. Defaults, overlapping namespaces, derivation and nested interleave owners remain outside this slice.

## Next frozen case

The original IBM s3_4_1v03 case remains Unsupported at compilation. Changing the relative namespace to an absolute URN does not change that result. Removing openContent lets the schema compile under either namespace spelling and then correctly rejects the original child under the closed type. The next slice is bounded implicit lax interleave on a named empty complex type used by a local particle. Preserve named-type identity and wildcard child paths through both facades. [Diagnostic replay](NEXT-CASE-DIAGNOSTIC.json)

## Verification

All 31,911 Release tests passed (2,331 internal and 29,580 public). Both facades accept the original open007 positive input, preserve all 14 children on export, and reject the original negative input. Two authored controls through both facades reject counts below and above the declared bounds. Exactly two of 756 conformance and beta-scope replay observations changed. [Replay summary](REPLAY-SUMMARY.json)
