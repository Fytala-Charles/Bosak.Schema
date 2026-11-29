# Literal relative namespace names in closed catalogs

The isolated preflight compares the qualified foreign-default experiment with a one-guard overlay. The baseline already accepts literal ASCII and Unicode relative target namespaces, preserves their expanded-name identity, and supports same-namespace includes. The overlay applies the same relative-or-absolute lexical acceptance to the import namespace attribute.

In 52 trials, the authored relative import resolves its schema document through schemaLocation and binds its literal namespace name independently. Equal document locations do not make lib and ./lib equal namespaces. A literal self-import remains Invalid. Relative catalog document identifiers still refuse. Both original cases remain Unsupported. schE4 has an import with no schemaLocation. The exact catalog dependency needed by anyURI_a002 is absent at the frozen upstream revision.

The namespace specifications describe relative names as deprecated and compare namespace references character for character. Schema composition acquires documents through a distinct location mechanism. The bounded contract should preserve literal namespace strings, keep document keys absolute and fragment-free, and keep resolution within the supplied catalog. Reserve a separate decision for locationless imports, missing dependencies and the remaining redefine, notation and wildcard shapes. No original admission or production policy change is claimed.

- [Diagnostic specification and scope](DIAGNOSTIC-SCOPE.json)
- [Original and authored trial requests](REQUEST.json)
- [Both-lane results](RESULTS.json)
- [Qualification](QUALIFICATION.json)
- [Original fixture notices](../catalog-dependency-recovery/LICENSING.md)

[Proposed bounded import contract](NEXT-CONTRACT.md) and [historical expectation reconciliation](HISTORICAL-RECONCILIATION.json).

All 31,550 source tests pass in the diagnostic after one recorded historical expectation change across six facade/timezone executions. All names and original stimuli were retained. The mismatch now reaches the existing Invalid verdict.
