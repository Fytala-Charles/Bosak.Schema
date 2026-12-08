# Optional mixed-root default in isDefault075

The unchanged isDefault075 schema declares default abc on a mixed global root with one optional sequence containing two required local particles. Both facades agree across 56 observations over the original and 27 diagnostic controls. Assembly succeeds throughout. The original and all default controls report Unsupported during native compilation. [Replay inputs](OPTIONAL-MIXED-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](OPTIONAL-MIXED-DEFAULT-PROBE-RESULTS.json)

| Instance content | Constraint removed | Fixed control |
| --- | --- | --- |
| Empty or comment and processing instruction only | Valid and preserves input | Valid and exports the fixed text |
| Matching text | Valid | Valid |
| Different text or whitespace | Valid | Invalid |
| Complete ordered pair with or without mixed text | Valid | Invalid |
| Partial or reversed pair | Invalid | Invalid |

The global-element admission check in NativeNestedSchema limits constrained inline complex declarations to fixed values. Its optional mixed-sequence compiler also binds only fixed constraints, and CompileValueConstraint independently limits the mixed exception to fixed values. ContainerValueState applies the fixed value on the admitted empty-root route and checks fixed equality for supplied content. The unconstrained controls establish that the group and content model already work.

The next implementation should admit the default only on the already supported optional mixed-root shape. XSD 1.1 Structures §3.3.4.3 clauses 5.1 and 5.2 distinguish absent content from supplied character or element content. Qualify application for empty and markup-only roots, including schema-supplied provenance and detached export. Preserve supplied text or a complete valid particle pair and keep partial and reversed pairs invalid. Preserve the existing fixed-value checks and replay both original fixtures. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-elt)
