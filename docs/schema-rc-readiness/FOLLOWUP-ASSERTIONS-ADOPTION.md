# Simple string assertions and floating point type selection

Recorded before these extensions on 15 December 2026 on revision `0d14c1d15d95ecc3797d1971156a35ef735b55ff` with the [local date changes](DATE-TYPE-ADOPTION.md).

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, sections 3.12.4 through 3.12.6 and 3.13.4.2 for alternative selection and the evaluation context.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, sections 3.3.1, 3.3.4 and 4.3.15 for string, float and simple assertions.
- [XPath 2.0, Second Edition, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/), sections 2.1.2, 3.2, 3.5 and 3.10 for absent context, paths, comparisons and constructors. [Functions and Operators 2.0, Second Edition, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/), sections 6, 7 and 17 for numeric comparisons, string functions and casting.

Limit simple string predicates to an additional single absolute unprefixed name compared with a string literal, and a negated starts-with combined with a bounded codepoint length. Absolute paths fail in the absent context of a simple assertion. No node navigation is introduced. Keep complex castability rules unchanged.

Extend the [ordered constructor pair](S3-12V07-ADOPTION.md) to two float comparisons on the same attributes. Use binary32 rounding, ordinary XPath NaN comparisons and fallback on empty operands or dynamic conversion errors. Keep the existing lexical and resource limits. Exclude mixed constructor types, arbitrary expressions and alternative inheritance changes.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) and [prior outcomes](FOLLOWUP61-REPLAY.json) are separate from adoption evidence.
