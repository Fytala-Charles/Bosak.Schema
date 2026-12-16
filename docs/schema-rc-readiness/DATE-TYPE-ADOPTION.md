# Date type replacement and explicit date construction

Recorded before implementation on 15 December 2026 at Schema revision `0d14c1d15d95ecc3797d1971156a35ef735b55ff`.

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, sections 4.2.5 and F.2 for override transformation and 3.13.4.2 for assessment context.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, sections 3.3.9 and 4.3.15 for date values and assertion facets.
- [Functions and Operators 2.0, Second Edition, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/), sections 17 (constructor functions and casting, including same-type casts) and 10.4.9 through 10.4.11 (date comparisons).

Restrict this extension to an explicit date constructor around an already typed date compared with a literal date. Check both constructor names in their original namespace context. Preserve the value and offset. For direct same-namespace overrides, require one matching named simple type and a replacement date restriction with a single assertion. Replace the original before compiling predicates. The displaced assertion contributes no runtime predicate. General casts, active current-date expressions, chameleon type overrides and arbitrary replacement graphs remain outside this extension.

[Original W3C inputs](FOLLOWUP61-MANIFEST.json) at fixture revision `7bc3365c652a322f3d762021b3879eb92dae7e30`, [prior replay](FOLLOWUP61-REPLAY.json) and [authored probes](FOLLOWUP61-OVER010.json) are separate from adoption evidence.
