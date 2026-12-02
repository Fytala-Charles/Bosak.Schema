# Explicit open content precedence over schema defaults

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.4.2.3 clauses 5.1 and 5.2 select explicit open content ahead of a schema default. The schema representation in section 4.1 and the schema for schema documents in Appendix A define the syntax for the default. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits a leading default when all global declarations are inline element owners with explicit open content and there are no imported component indexes. The existing explicit owner checks still apply. Inheriting a schema default remains outside this slice.

## Verification

All 31,875 Release tests passed (2,331 internal and 29,544 public). The unchanged open010 pair now compiles through both native facades. The positive instance exposes both leaf values, and the negative instance is rejected. Two authored controls through both facades confirm precedence over an applicable default with a different namespace and refusal when another owner would inherit the default.

The frozen and beta-scope replay contains exactly two intended changes across 756 observations. Both unchanged open010 instances now reach their expected assessments. The other 754 observations match the lax-suffix baseline. [Replay summary](REPLAY-SUMMARY.json)

The next cases are open011 and open012, which cover the true and false values of appliesToEmpty on bare empty sequences without an explicit override.
