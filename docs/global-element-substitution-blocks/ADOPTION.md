# Global atomic element block adoption

Recorded 1 December 2026 before implementation against Schema commit a0ac84f4b4e48bf2bde269e8b38bd3fb45350c8d.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines the disallowed substitution mapping in §3.3.2.2, instance type validity in §3.3.4.3, type derivation in §3.4.6 and head substitution in §§3.3.6.3–4.

Admit explicit block attributes on supported global atomic-typed element declarations. Substitution excludes affiliated alternatives from a head reference. Restriction prohibits xsi:type changes through restriction while permitting the declared type itself. Extension is recognized and does not affect the current atomic-only override profile. The #all token represents all three methods. Affiliations and independently assessed member declarations are preserved. Schema defaults, local block declarations, and controls on complex or compound elements remain outside the bounded profile.
