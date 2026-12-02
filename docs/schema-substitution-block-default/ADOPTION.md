# Schema substitution block default adoption

Recorded 1 December 2026 before implementation against Schema commit fc3eb2074e4b86b8df8a83b49c0302c1aa049ab1.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#declare-element), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines the effective block value in §3.3.2 and use of substitution blocking in §3.3.6.3. An explicit block attribute replaces the containing schema default, including an explicit empty value.

Admit substitution-only or empty block defaults in the bounded native profile. Named local atomic elements can also carry explicit block controls under the existing compositor capabilities. Ordinary same-namespace catalog includes must have equivalent effective block defaults before flattening. Simple-type-only source projection uses no element declarations. Restriction or extension defaults remain outside this slice because they also govern the prohibited substitutions of complex type definitions in §3.4.2.
