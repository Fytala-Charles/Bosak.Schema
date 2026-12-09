# Chameleon base with a bounded anyType sequence restriction

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.4.6 (complex type restriction), 3.8.4 (sequence validation), and 4.2.3 (chameleon inclusion). The original particlesIc007 closure is pinned at W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment projects a named two-child base containing only qualified, required implicit-anyType particles with bounded maxima. It admits a direct named sequence restriction with the same two expanded names and governing types in order, and exactly one occurrence of each. The effective projected base and named derived type remain associated through the restriction link. Unrelated chameleon complex types, wider sequence restriction and arbitrary element types are outside this slice.

The candidate is based on accepted main at `7e4d4a6272297957c743e6ead9157c7a2eae1fc4`. PR #190 preserved the tested prerequisite tree `72d45f3487d16dfce45eda7420c15efe84dc89a5`. Both native facades validate the original catalog and instance. The frozen gap sample reaches 68 of 79 matches, with only particlesIc007 changing. The earlier cohort remains at 747 of 748 with every outcome preserved.

Twelve controls cover the derived singleton requirement, missing and reordered children, wrong namespaces, invalid restriction widening, wrong source form, and the original base's five-occurrence bounds. A readback probe confirms the projected source URI and effective names, exact derivation-base identity, and equivalent XML export on both facades.

The complete Release suite passed all 33,211 existing tests (2,412 internal and 30,799 public-consumer), and documentation validation passed. A fresh zero-warning build also passed on accepted main.

Thirteen permanent consumer tests cover both native facades. They verify qualified projection, the independent occurrence bounds of the projected base and derived sequence, refusal of invalid restrictions, and equivalent XML export.

The Release suite with the permanent tests passed all 33,224 tests (2,412 internal and 30,812 public-consumer), and documentation validation passed. Both frozen replays on accepted main were byte-identical.
