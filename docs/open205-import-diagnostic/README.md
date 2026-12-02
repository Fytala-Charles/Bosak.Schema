# open205 foreign component isolation

The recovered open205 catalog and its two unchanged instances were replayed against the schema binary from commit 7aa7f3bd through both catalog facades. The diagnostic runner was rebuilt against the current internal compiler signature. The original root and dependency remain at the recorded recovery pin. [Recovered original inputs](../catalog-dependency-recovery/LICENSING.md)

| Catalog variant | Assembly | Native compilation |
| --- | --- | --- |
| Original | Unsupported, root schema attribute | Unsupported |
| Remove root defaultAttributes | Unsupported, foreign libraries are limited to named simple types | Unsupported |
| Remove root defaultAttributes and the foreign attribute group | Unsupported, foreign complex type | Unsupported |
| Remove root defaultAttributes and the foreign complex type | Unsupported, foreign attribute group | Unsupported |
| Remove root defaultAttributes and both foreign components | Valid | Unsupported, local type unresolved |
| Replace both foreign components with a string restriction named bType and omit the root default | Valid | Valid |

The string restriction is an assembly and QName-resolution control. It does not model the original complex type and does not qualify either original instance. All 24 diagnostic rows completed without harness errors. [Results with binary identity](RESULTS.json)

The next implementation slice is a closed-catalog import of a named empty complex type with its original expanded name and declaring document context. Qualify it with a supported local reference and a same-local-name type in another namespace. Foreign attribute-group lookup and source-local default application follow as a separate slice. The unchanged open205 pair requires both capabilities.
