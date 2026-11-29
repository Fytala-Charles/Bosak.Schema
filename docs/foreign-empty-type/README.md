# Bounded imported empty complex types

This isolated follow-up extends the foreign default-group prototype. It admits named, literally empty complex types in a foreign closed catalog and requires each referring element's declaring source to import the type's namespace directly. The assembler preserves the source URI and expanded namespace. The compiler uses that namespace for the canonical governing type and retains the referencing element's own declaration name and namespace.

An imported empty type has a closed attribute model. It carries no entry default group, so an undeclared attribute on that type yields Invalid without an assessed document. Qualified attributes from the foreign group still apply to entry-source owners that declare the group. Foreign derivation, nonempty types, wildcards, and foreign source defaults remain outside scope.

The untouched recovered open205 pair now matches both expected results through both facades. The positive instance validates with qualified decimal and date attributes on a and no attributes on b. The negative instance is Invalid when those attributes appear on b. The root-only pair remains Unsupported because its closed dependency is missing.

- [Experimental adoption](ADOPTION.json)
- [Focused catalog trials](CATALOG-TRIALS.json)
- [Full recovered catalog comparison](RECOVERED-CATALOG.json)
- [Qualification](QUALIFICATION.json)
- [Original fixture notices](../catalog-dependency-recovery/LICENSING.md)

The previous authored foreign-complex refusal test now uses a nonempty imported definition to exercise the retained boundary. Its name and all original upstream inputs are preserved. The prototype is isolated on its research branch. It has no production or public API adoption.

All 31,550 Release source tests passed with four additional native checks and all previous test names preserved. The full recovered catalog ran 50 executions per lane with no harness errors. Only the two original open205 verdicts changed.
