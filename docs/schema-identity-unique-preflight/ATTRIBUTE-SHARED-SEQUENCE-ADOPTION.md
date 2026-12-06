# Shared occurrence for the expanded department and employee sequences

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.2.4, 3.4.4.3?3.4.4.4 and 3.9.4.2?3.9.4.3. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds the exact expanded pair of closed named scalar sequences. The first particle keeps three required scalar children and gains one optional unqualified built-in xs:int attribute without a value constraint. The second keeps its original four terminals and adds a required xs:int child. The shared capacity remains sixteen element scalars. The static estimate also budgets the first particle's contribution to the attribute state. Schema-permitted mixes beyond the element capacity are Unsupported. The additional key and reference are separate implementation steps.

Both facades match eight controls, including two sixteen-slot observations, a seventeen-slot refusal, optional and aliased integer attributes, malformed and misqualified attributes, and a missing employee ID. The unchanged originals retain their root-constraint compilation result. All 806 frozen observations match the preceding candidate. [Facade controls](ATTRIBUTE-SHARED-SEQUENCE-CONTROLS.json) [Frozen replay](ATTRIBUTE-SHARED-SEQUENCE-REPLAY.json)

All 32,597 Release tests passed (2,367 internal and 30,230 public-consumer), including sixteen new facade checks.
