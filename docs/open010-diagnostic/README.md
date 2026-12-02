# XSD 1.1 open010 diagnostic

The frozen `open010` pair was replayed against the native session binary qualified for the closed-content change. Both originals report `Unsupported / DeclarationShape` at compilation. The original positive instance supplies two children in the wildcard namespace. The original negative instance supplies a child outside that namespace.

| Diagnostic schema | Compile outcome for both instances |
| --- | --- |
| Original | Unsupported |
| Remove schema default | Unsupported |
| Remove schema default and use strict wildcard processing | Unsupported |
| Remove schema default and add a required local string particle | Unsupported |
| Remove schema default, use strict wildcard processing and add the particle | Valid |
| Keep schema default, use strict wildcard processing and add the particle | Unsupported |

The compiling control rejects both instances during validation because neither supplies the added required particle. The diagnostic copies retain the original wildcard namespace. All variants use the original instance bytes.

The native global-member whitelist excludes schema defaults. Its finite sequence plan requires at least one particle, and the suffix compiler admits only strict wildcard processing. Each restriction is independently visible in the controls. The original fixture needs three coordinated capabilities:

1. Admit schema defaults on a bounded schema only when precedence is modeled explicitly. In this case the explicit suffix governs the root.
2. Represent the empty sequence with the suffix intact.
3. For lax suffixes, validate a matching global declaration when available and admit a matching undeclared child with untyped node data.

Use the unchanged original pair through both facades as the acceptance gate. Add a declared but invalid wildcard child and a typed-read control for an undeclared matching child. Record the exact specification clauses before changing runtime behavior.

[Diagnostic receipt](RESULTS.json)
