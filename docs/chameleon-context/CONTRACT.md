# Bounded chameleon source contexts

Closed native catalogs may project a no-namespace library of named scalar restrictions into an effective target namespace. Version filtering runs first. Repeated includes and cycles are deduplicated by canonical source URI and effective namespace within one catalog invocation. The same library can contribute distinct canonical types to two namespaces.

Only restriction base references with an absent namespace are retargeted. Source namespace bindings and QName-valued enumeration literals retain their original meaning. An aggregate-only prefix that could change a literal causes an Unsupported result. The built-in base set is decimal, integer, string, boolean and QName. Custom bases must resolve in the same projected library context. Other source shapes, nested explicit-namespace includes, projected imports and foreign custom bases remain outside the admitted profile. Projected self-import and namespace mismatch are Invalid. Catalog limits and closed resolution apply before projection.

The canonical projected type carries a private source URI, pre-filter element ordinal, and effective namespace. Governing facts and type derivations retain existing authority and ownership. Legacy include-only and single-text routes retain their previous composition behavior.

The [production adoption](ADOPTION.json) is separate from the immutable experimental review. No public provenance API or general chameleon, XSD 1.1 or PSVI coverage is claimed.
