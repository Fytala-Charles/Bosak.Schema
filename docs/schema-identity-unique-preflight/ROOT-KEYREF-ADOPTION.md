# Root key references on the shared sequence

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2?3.11.4 (including clause 4.3 of Identity-constraint Satisfied) and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits one root keyref after the two root keys on the closed shared sequence. Its single required built-in xs:int field belongs to the second owner and references the key on the first owner. The reference QName uses its source document namespace context. Assessment uses typed integer equality within the current root and retains the shared document budget. Nested scopes, other reference directions and multi-field references remain outside the profile.

Both facades match the two unchanged W3C fixtures and eight public regression cases. All 806 frozen observations match the preceding candidate. [Facade controls](ROOT-KEYREF-CONTROLS.json) [Frozen replay](ROOT-KEYREF-REPLAY.json)

All 32,581 Release tests passed (2,367 internal and 30,214 public-consumer), including sixteen new facade checks.
