# Schema default open content on bare empty sequences

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.4.2.3 clauses 5.2 and 6 select the default when appliesToEmpty is true and retain closed content when it is false. Section 3.4.4.3 defines validation of the resulting suffix. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

Inheritance is limited to a single inline global element with a bare empty sequence and an explicit schema-level suffix whose wildcard uses strict or lax processing. Existing explicitly shadowed defaults retain their scope. Mixed, nonempty, named and multiple-owner inheritance remain outside this slice.

## Verification

All 31,883 Release tests passed (2,331 internal and 29,552 public). The unchanged open011 and open012 positive and negative inputs match through both native facades. The two open011 leaf values remain readable. The prior open010 and explicit-precedence tests also pass.

Across 756 frozen and beta-scope replay observations, exactly the four open011 and open012 outcomes changed. [Replay summary](REPLAY-SUMMARY.json)

The next case is open013, where the parent is mixed and the original instance has text before and after the wildcard child. It exercises inheritance with appliesToEmpty set to false and preservation of mixed text.
