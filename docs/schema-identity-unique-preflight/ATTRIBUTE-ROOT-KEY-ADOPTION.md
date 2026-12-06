# Attribute-backed key on the shared root sequence

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.11.2?3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a third root key after the two element-backed keys on the expanded shared sequence. Its single field selects the optional unqualified built-in xs:int attribute declared on the first owner. The key requires a typed value for every selected owner and compares values in its own set. Attribute values are taken from the assessed declaration and owner index. The three-key shape does not yet admit keyrefs.

Both facades agree on the eight controls, including missing attributes, duplicate integer aliases and independent key sets. The unchanged originals retain their root-constraint compilation result. All 806 frozen observations match the preceding candidate. [Facade controls](ATTRIBUTE-ROOT-KEY-CONTROLS.json) [Frozen replay](ATTRIBUTE-ROOT-KEY-REPLAY.json)

All 32,613 Release tests passed (2,367 internal and 30,246 public-consumer), including sixteen new facade checks.
