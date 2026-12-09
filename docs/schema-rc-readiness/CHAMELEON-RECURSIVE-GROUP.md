# Chameleon model group with bounded recursive attribute use

Specification pin: [W3C XSD 1.1 Structures Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), sections 3.2 and 3.6 (attribute declarations and groups), 3.8 and 3.8.4 (model groups), 4.2.3 and Appendix F.1 (chameleon inclusion). The original xsd024 catalog is pinned to W3C xsdtests revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

The experiment projects a closed six-declaration graph with one global root, one named complex type, one model group, one attribute group, one global attribute, and one named string enumeration. It rewrites local component references into the entry namespace. The original model group admits zero or one reference to the same global root. Each occurrence validates the effective qualified optional attribute independently. Assessment allows up to three original elements along the chain under the existing recursive depth guard. Wider recursive or chameleon graphs remain outside this slice.

The candidate is based on accepted main at `f4f5f500d689b447c2e26d2c597cbf2fd9a4f5c7`. PR #191 preserved the tested prerequisite tree `23555f274dff4c814f006725028f362dbc4cb61e`. Both native facades validate the original xsd024 catalog and instance. The frozen gap sample reaches 69 of 79 matches, with only xsd024 changing. The earlier cohort stays at 747 of 748 with every outcome preserved.

Thirteen controls cover attribute enumeration and qualification at both owner depths, valid and over-capacity recursive depth, sibling occurrence, unexpected child names, and an out-of-profile source graph. The readback probe confirms five projected source origins, qualified attributes on both owner paths, and equivalent original and recursive XML export.

The complete Release suite passed all 33,224 existing tests (2,412 internal and 30,812 public-consumer). Repository documentation validation also passed.

Twelve permanent consumer tests cover both native facades. They verify the effective qualified attribute and enumeration at both owner paths, invalid sibling and child names, the bounded recursive depth, rejection of a widened source shape, and equivalent XML export.

The Release suite with the permanent tests passed all 33,236 tests (2,412 internal and 30,824 public-consumer), and documentation validation passed.

After moving onto accepted main, a fresh zero-warning Release build, all 25 focused chameleon tests, and byte-identical frozen replays passed.
