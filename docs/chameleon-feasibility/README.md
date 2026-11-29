# Bounded chameleon source-context feasibility

This local experiment is based on Schema main commit `83b0279`. Closed-catalog compilation projects no-namespace libraries of named scalar restrictions into the effective target namespace. It uses the source URI and effective namespace to deduplicate repeated includes and terminate cycles. The catalog processing configuration is fixed per invocation. Version filtering takes place before projection.

The prototype rewrites an unqualified restriction base when its original namespace is absent. A base with an XSD namespace binding retains it. Named custom bases resolve within the projected library, and the built-in set is limited to decimal, integer, string, boolean and QName. Unprefixed QName-valued enumeration literals keep their original default namespace. The projection generates a noncolliding prefix and refuses an enumeration whose value could acquire an aggregate-only prefix binding. Source-local form settings do not affect this grammar because projected types contain no local element or attribute declarations.

The two-facade test exercises one unchanged library under two namespaces in the same catalog, nested and repeated includes, a cycle, canonical base identity, qualified and unqualified QName values, missing dependencies, conflicting namespaces, self-import, cancellation, export, expiry and invalid results with no returned document. The legacy assembly path still refuses chameleon includes. Original source text remains caller-owned and unchanged. Compiled types carry effective names and canonical base links. A follow-up experiment carries the canonical source URI and pre-filter element ordinal on the canonical projected type. Internal facts reach that coordinate through their existing governing type. The coordinate identifies a node in the compilation's source snapshot. Public provenance and identity across independent catalogs remain outside this experiment.

The frozen catalog experiment ran 50 facade trials per lane against qualified 0.55 and the prototype. All original cases remain Unsupported. Six authored plans now assess Valid through both facades. The QName-literal plan compiles but its original decimal-text instance is Invalid. The projected self-import plan is schema Invalid. The focused tests separately prove valid QName instance values. The historical authored `chameleon-refused` case retains its exact payload and display ID. Its six executions now compile Valid and assess the original unqualified instance Invalid in this experiment.

- [Experimental adoption](ADOPTION.json)
- [Frozen catalog comparison](CATALOG-COMPARISON.json)
- [Historical expectation reconciliation](HISTORICAL-RECONCILIATION.json)
- [Initial projection qualification](QUALIFICATION.json)
- [Provenance contract](PROVENANCE-CONTRACT.md) and [follow-up qualification](PROVENANCE-QUALIFICATION.json)
- [Chameleon preflight](../chameleon-context-preflight/README.md)

The experiment is scoped to the chameleon research branch. A production change requires separate adoption and qualification. The four original catalog roots still have excluded wildcard, group or complex-declaration shapes.
