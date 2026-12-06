# Two references on the expanded shared root sequence

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.11.2?3.11.4 including Identity-constraint Satisfied clause 4.3, and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds two root keyrefs after the three keys on the expanded closed shared sequence. Both select the second owner and use distinct required built-in xs:int children. One refers to the first owner's element key and the other to its attribute key. Original source QName resolution and the existing shared budget apply. Each reference checks its own target's typed values. Cross-scope, multi-field and other root shapes remain outside this slice.

Both facades accept the unchanged valid case and reject the unchanged invalid case, which references department ID 22. The eight public controls cover the original pair, value-space aliases, independent target sets, missing targets and declaration order. All 806 frozen observations match the preceding candidate. [Facade controls](DUAL-ROOT-KEYREF-CONTROLS.json) [Frozen replay](DUAL-ROOT-KEYREF-REPLAY.json)

All 13 unchanged cases in the pinned W3C identity-constraint test set now match their expected assessment outcomes through both facades. [Complete pinned test-set replay](DUAL-ROOT-KEYREF-PINNED-SET.json)

All 32,629 Release tests passed (2,367 internal and 30,262 public-consumer), including sixteen new facade checks.
