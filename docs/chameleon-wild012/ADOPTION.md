# Optional lax element wildcard and chameleon include

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.9 and 3.10 define particle occurrence bounds and wildcard validation. Sections 4.2.3 and F.1 define chameleon inclusion. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits a sole optional lax negative element wildcard in a bare inline global root sequence. The wildcard may match a known atomic declaration or an undeclared text-only leaf. The same shape can be included from a chameleon source under the existing entry-namespace and matching block-default restrictions. Additional particles, wider occurrence ranges, derived or nested owners, and arbitrary wildcard subtrees remain outside this slice.

## Next recovered case

The ctE018 inline control validates the unchanged instance through both facades, making chameleon projection of its simple-content extension and attribute group the next target. The corresponding ctE019 control still refuses restriction attribute uses during compilation. [Diagnostic replay](NEXT-CASE-DIAGNOSTIC.json)

## Verification

All 31,967 Release tests passed (2,341 internal and 29,626 public). Five single-document controls run through both facades and cover zero children, an allowed third-namespace child, both namespace exclusions and a second matching child. Four tests run the unchanged wild012 pair and check original source coordinates. Exactly four of 806 replay observations changed. Both positive original observations preserve equivalent XML. [Replay summary](REPLAY-SUMMARY.json)
