# Default value application on an empty string root

Adopts XSD 1.1 Structures sections 3.3.4.3 clause 5.1 and 3.3.5.5 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). A non-nilled empty element takes the lexical default from its declaration. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice applies to validation roots declared and governed by the built-in xs:string type. It uses the original declaration, built-in governing type and schema-supplied assessment fact. Both facades return the string and export a detached copy with the applied text. Supplied character content, including whitespace, keeps its original value. Existing nil handling takes precedence. Application of fixed values on simple roots, defaults on derived types and defaults below the validation root retain their existing profile boundaries.

The unchanged valueConstraint00301m1 instance now validates and returns the schema default through both facades. Both preserve supplied text and whitespace, and the scoped fixed-empty control remains Unsupported. The prior boundary test retains its name and now expects application of the string default. Internal tests verify the original captured node, declaration, governing type and nil precedence. Public tests read and export the applied value and reassess the export. [Replay results](STRING-ROOT-DEFAULT-REPLAY.json)

The empty string-root admission is the only changed result in the 79-case RC audit. All 748 earlier frozen outcomes and 28 retained-catalog observations remain identical. Next isolate elemQ022.v, where a referenced child uses an anonymous string restriction and carries a default value, to qualify child assessment and export separately.

All 32,824 Release tests passed across the complete internal rerun (2,377) and the public consumer suite (30,447) against the same candidate assembly.
