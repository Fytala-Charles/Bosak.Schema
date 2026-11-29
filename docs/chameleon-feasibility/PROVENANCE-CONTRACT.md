# Experimental source provenance for projected scalar types

A projected named type carries the canonical closed-catalog URI, the zero-based element-child ordinal in the original schema root before version filtering or annotation removal, and the effective target namespace. The URI and ordinal identify the original node within the catalog snapshot for that compilation. The effective namespace identifies the projection. Two projections of the same source therefore share the original coordinate and retain separate canonical type objects.

Assembly carries these coordinates in private metadata keyed by effective expanded type name. Compilation attaches the coordinate to the canonical named type before publishing the result. Existing declaration and derivation links can reach that type without replacing component handles or copying value authority. Built-in types carry no projected origin. A malformed or duplicate projection must never publish a partial schema. No public API exposes source coordinates at this stage.

This experiment reuses the immutable XSD 1.1 Structures source in [experimental adoption](ADOPTION.json), specifically sections 4.2.1, 4.2.3 and F.1. Retaining a private original-source coordinate is a Bosak diagnostic design choice. The coordinate does not retain a live source node or promise identity across independently supplied catalogs.
