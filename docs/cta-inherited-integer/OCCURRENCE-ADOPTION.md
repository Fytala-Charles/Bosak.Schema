# Adopted bounded extended complex occurrence

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.9.1–3.9.2 and 3.9.4 for particle occurrence and validation. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits an extended finite or unbounded maximum for one direct anonymous complex particle in an otherwise element-only root sequence. Each repeated owner has one fixed scalar or text-only anyType child and existing bounded local attributes. The native ceiling uses the existing node, scalar, depth and attribute budgets. Exceeding a declared finite maximum is Invalid. Exceeding the native ceiling within the schema maximum is Unsupported. The slice excludes deeper repeated containers, alternative selection and wildcard payload assessment on the repeated anyType leaf.

Both facades validate the original instance against the unbounded and finite-17 controls with alternatives and inheritance removed. The unchanged schema still stops at the CTA owner check. The frozen replay preserves 806 observations. Authored NS-043 keeps its original schema and instance and now checks successful compilation and the assessed decimal 12.5. [Controls](OCCURRENCE-CONTROLS.json) [Frozen replay](OCCURRENCE-REPLAY.json)

All 32,210 Release tests passed (2,358 internal and 29,852 public). Eleven authored cases added coverage through both facades and the internal identity case checked original owner and child declarations plus distinct attribute paths.
