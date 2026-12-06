# Optional attributes on named integer simple content

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.2.2, 3.4.2.2, 3.4.2.4 and 3.4.6.2. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile covers a named direct extension of built-in integer with two original unqualified, optional local declarations, one built-in integer and one built-in string. The extension adds no other members. The normal attribute assessment preserves each declaration, typed value and owner. Required or constrained attributes, wildcards, combined assertions and change to the sequence occurrence budget remain outside this slice.

Both facades match seven controls covering the two attributed integer schemas at finite occurrence, absent attributes, malformed content and attributes, and the required attribute boundary. The unchanged compound fixtures now all reach the extended occurrence guard. All 806 frozen observations match the preceding candidate. [Facade controls](INTEGER-ATTRIBUTE-CONTROLS.json) [Frozen replay](INTEGER-ATTRIBUTE-REPLAY.json)

Release verification passed 30,036 public-consumer tests and 2,366 internal tests, including the native proof of typed attribute values and original owner and declaration identities.
