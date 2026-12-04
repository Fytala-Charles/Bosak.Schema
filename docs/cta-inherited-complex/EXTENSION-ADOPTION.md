# Adopted assertion-only complex extension

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.4.2.3 and 3.4.6.2 for complex-content extension and sections 3.13.4.1?3.13.4.2 for assertions. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits a named extension that adds only the previously adopted integer parity assertion to a named, element-only base with a single required local integer child. It retains the compiled base particle and assertions, adds the parity check, and records the direct base type. This slice excludes new content or attributes in the extension, default attribute groups, extension chains, and alternatives selecting a complex type. [Parity adoption](PARITY-ADOPTION.md)

Both facades qualify the named-extension control derived from typeAlternatives_004. The extension rejects the original odd value and accepts its even counterpart, and the unchanged original CTA schema still returns Unsupported. The internal identity check verifies the shared particle and direct base type. All 806 frozen observations match the parity candidate. [Isolated controls](EXTENSION-CONTROLS.json) [Frozen replay](EXTENSION-REPLAY.json)

All 32,162 Release tests passed (2,356 internal and 29,806 public). Nine authored cases exercise both facades and the internal identity case checks original particle reuse.
