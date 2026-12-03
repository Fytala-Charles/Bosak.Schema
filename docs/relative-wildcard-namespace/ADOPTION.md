# Literal relative target namespaces in wildcard constraints

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.10.1 and 3.10.2 define wildcard namespace constraints and how literal URI tokens map to namespace names. Section 3.10.4 defines namespace matching. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native wildcard profile admits a relative literal when it exactly equals the already accepted target namespace. The original string is carried into positive and negative set comparisons. Other relative tokens and schema catalog acquisition retain their existing scope.

The anyURI_a002 diagnostic schema that omits its unresolved composition directives and notation now validates the original instance with the secondary wildcard owner still present. The unchanged catalog remains unsupported. The next step is a composition contract review for unresolved optional hints and empty redefine, alongside a separate check of unused notation. [Diagnostic replay](ANYURI-DIAGNOSTIC.json)

Independent controls retaining one declaration at a time confirm four assembly or compilation boundaries. The include alone stops at the missing catalog document. The import alone stops at the absolute namespace check. Empty redefine and unused notation each pass assembly and stop at the compiler's global-member whitelist. The next slice can admit unused notation without changing catalog acquisition.

## Verification

All 31,993 Release tests passed (2,353 internal and 29,640 public). Five new controls through both facades cover positive and negative matching, preservation of lexical spelling and continued refusal of an unrelated relative token. All 806 replay observations matched the preceding candidate. [Replay summary](REPLAY-SUMMARY.json)
