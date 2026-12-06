# A key on the outer optional container

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.11.3, 3.11.4 clauses 1?4.2 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The depth-five profile admits a single key on its outer optional singleton container. It binds a prefixed direct-child selector to the optional inner singleton and a prefixed direct-child field to the required sibling terminal. The field can be declared as anyType or built-in string. An empty selection satisfies the key. An assessed field governed by anyType fails the governing-type rule. A selected string field must provide a schema value. At most one node can be selected in this profile. Nested keyrefs remain outside this slice.

Both facades match six regression cases and two include controls. The latter confirm that a prefix bound only in the including document cannot bind the field or selector. The unchanged original still awaits its nested reference. All 806 frozen observations are unchanged. [Facade controls](OUTER-KEY-CONTROLS.json) [Frozen replay](OUTER-KEY-REPLAY.json)

All 32,657 Release tests passed (2,367 internal and 30,290 public-consumer), including twelve new facade checks.
