# ADR063: Suffix instance-type refusal ordering

Status: qualified source candidate, 28 November 2026.

Preserve the bounded suffix profile. Check namespace validity first, then refuse excluded xsi:type before original global declaration lookup. XSD 1.1 strict assessment may use a governing type without an element declaration; that excluded route cannot be claimed Invalid. No type selection or synthetic declaration is added. [Scope and qualification](suffix-instance-type-refusal/README.md). No public API/Core pin or publication change.
