# Typed simple-type assertion facet preflight

The two frozen structural cohorts contain seven cases with simple-type assertion facets. Both native facades refuse all seven. Six reach the integer or text facet gate. The CTA case reaches an independent inline/named type conflict. Both facades accept the authored no-facet controls, including a large integer and whitespace-bearing string. The recorded upstream schema and instance bytes retain their original paths and SHA-256 identities.

The signed Core 1.86.0 transport probe passed integer equality and modulo on small integers and equality at the positive Int64 limit. Tested equality and modulo beyond Int64 returned FOAR0002, even though native integer assessment accepts the large value. String equality preserved whitespace. Explicit normalize-space made the normalized string comparison true, and ends-with rejected a nonmatching suffix. A context-item expression raised XPDY0002 with only the value variable bound. Giving the same expression an explicit focus made it true.

The descriptor ValidateValue helper supplies an atomic focus and collects derived assertions before base assertions in the current source. The dated XSD 1.1 Datatypes rule specifies absent focus and inherited assertions before local assertions. The next native design must enforce those semantics while preserving exact integer values and the existing descriptor behavior until it has a separate review.

- [Specification and runtime pins](PREFLIGHT.json)
- [Frozen original identities](ORIGINAL-INPUTS.json), [native requests](NATIVE-REQUEST.json), and [native results](NATIVE-RESULTS.json)
- [Typed transport results](TRANSPORT-RESULTS.json) and [runner](TransportRunner.cs.txt)
- [Proposed implementation contract](NEXT-CONTRACT.md)
- [Upstream notice](../expanded-conformance/UPSTREAM-NOTICE.md)

This worktree contains research evidence. No engine or test semantics changed.
