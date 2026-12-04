# Ordered local lexical type alternatives

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.3.2, 3.3.4.1, 3.3.6.1 and 3.12.2–3.12.4. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits two ordered tests comparing the local unqualified `type` attribute to a quoted ASCII digit. Named simple-content restrictions must derive directly from the named string fallback and share its original optional integer attribute use. Selection uses the XML attribute value before datatype validation, with the first match winning and an implicit declared-type fallback. This slice is limited to fixed-one particles in a direct, element-only sequence with distinct expanded names. Explicit default entries, instance type overrides and repeated names lie outside its scope.

Both facades match all eight authored controls. The original reaches the duplicate expanded local name guard. All 806 frozen observations match the preceding candidate. [Facade controls](LOCAL-TYPE-TABLE-CONTROLS.json) [Frozen replay](LOCAL-TYPE-TABLE-REPLAY.json)

All 32,327 Release tests passed (2,363 internal and 29,964 public-consumer), including sixteen new facade checks.
