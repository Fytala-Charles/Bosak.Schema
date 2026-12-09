# attZ001 repeated global reference choice

## Implementation adoption

The implementation adopts singleton choice matching in �3.8.4.1.1 and occurrence validation in �3.9.4.2 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers an inline global element type whose sole particle is an unbounded choice with one singleton reference to the qualified named empty restriction from the preceding slice. The group minimum may be zero or one. The native representation retains the original referenced global declaration and the unbounded schema maximum, and assesses up to sixteen matching siblings. Larger matching inputs return Unsupported for representation capacity. Multi-branch choices and redefine assembly remain outside this slice.

The focused controls verify the optional and required group minimums, the sixteenth and seventeenth sibling, a wrong expanded name, and a prohibited attribute on a later sibling. Both public facades agree. The original attZ001 still reaches the assembly refusal before its choice can compile. Next bind the original no-namespace complex type as the private base of the self-restriction, retain the final type on the original global reference, and replay the unchanged fixture and frozen sample.

The Release build completed with zero warnings. All 33,039 solution tests passed, including 2,412 internal tests and 30,627 public consumer tests. Documentation validation passed.
