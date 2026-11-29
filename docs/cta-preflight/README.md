# Conditional type assignment preflight

The unchanged cta0042 case still refuses in both native facades. Its two ordered local particles have the same expanded name, same declared type, and the same ordered alternatives. The alternatives target named complex restrictions of string simple content with an inherited integer attribute and castability assertions.

The 20 native trials include controls that isolate each boundary. A named element with one scalar alternative refuses even without duplicate particles. Two distinct fixed particles with the same name refuse, while unique names and one repeating particle work. A string extension with the original attribute works, and a string restriction with no base attributes works. The combination with inherited base attributes refuses. A simple-content assertion refuses at the restriction facet gate, while an atomic castability assertion independently refuses the bounded predicate grammar.

The ten signed-Core castability checks reproduced small integer and ordinary double behavior, including INF, NaN and an accepted overflowing double exponent. Integer castability returned false for a valid decimal integer lexical just above Int64 and for a larger value. An exact integer lexical predicate must preserve the native integer domain and separate capacity refusal from a false lexical verdict.

- [Original identities](ORIGINAL-INPUTS.json) and [authored and original requests](NATIVE-REQUEST.json)
- [Native trials](NATIVE-RESULTS.json) and [castability trials](TRANSPORT-RESULTS.json)
- [Specification and runtime pins](PREFLIGHT.json), [staged contract](NEXT-CONTRACT.md), and [upstream notice](../expanded-conformance/UPSTREAM-NOTICE.md)

This worktree contains research evidence only. No engine or test semantics changed, and the original remains Unsupported.

Nine native lexical checks confirmed exact acceptance above Int64, rejection of malformed input, and distinct capacity refusals. Double exponent overflow and +INF both produced positive infinity. [Native lexical results](LEXICAL-RESULTS.json) and [runner](LexicalRunner.cs.txt).
