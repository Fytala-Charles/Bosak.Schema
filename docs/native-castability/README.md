# Bounded native string castability assertions

The isolated prototype admits the typed string expression `$value castable as prefix:integer` or `$value castable as prefix:double`, where the prefix is bound to XML Schema in the original assertion scope. A catalog source cannot borrow a prefix that appears only on the assembled entry document.

The exact native integer parser accepts values beyond Int64. The bounded native XSD 1.1 double parser handles exponent notation and its case-sensitive special tokens. The predicate checks convertibility and retains the original typed string and its governing type. A malformed lexical value makes the predicate false. An implementation capacity refusal remains Unsupported and publishes no assessed document.

The previous authored atomic castability control now validates through both facades. The original cta0042 still refuses at the independent conditional type-assignment boundary. The other preflight outcomes are identical.

- [Experimental adoption](ADOPTION.json)
- [Original and authored requests](NATIVE-REQUEST.json) and [trial results](NATIVE-RESULTS.json)
- [Qualification](QUALIFICATION.json)
- [CTA staged contract](../cta-preflight/NEXT-CONTRACT.md)

The experiment is isolated on its research branch. The next CTA stage concerns inherited attributes and assertions on named string simple-content restrictions.

All 31,570 Release source tests passed, retaining the 31,555 prior test names. All 258 frozen structural executions reproduced the prior outcomes and diagnostics. [Structural comparison](STRUCTURAL-COMPARISON.json)
