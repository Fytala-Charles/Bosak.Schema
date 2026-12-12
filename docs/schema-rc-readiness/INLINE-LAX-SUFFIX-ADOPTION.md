# Bounded inline lax suffix adoption

Recorded on 11 December 2026 before implementation, against Schema main
`89ada6988ed4a34bd1335900d9218a8f22d8a979`.

The specification baseline is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/).
The retained copy is identified by SHA-256
`5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`
in the [previous adoption record](../strict-suffix-open-content/ADOPTION.json).
This slice applies §3.4.2 (explicit open-content representation), §3.4.4.3–4
(suffix boundary and attribution), §3.9.4.2 (particle validation), §3.10.4.1
(lax wildcard validation) and §3.15 (annotation wrappers).

The bounded profile covers a sole inline element-only root with a nonempty,
fixed-maximum-one sequence of distinct local anyType declarations disjoint
from an explicit lax suffix wildcard. Required and optional members retain
their declared order. Existing native leaf, wildcard and capacity limits
apply. Annotation payloads remain opaque. The open-content ID is checked as
a collapsed NCName and shares uniqueness with supported annotation IDs.
No annotation or schema ID is projected in instance assessment.

The original open001 pair comes from xsdtests revision
`7bc3365c652a322f3d762021b3879eb92dae7e30`, a separate fixture pin.
The [original schema and instances](../expanded-conformance/cohort2/upstream/saxonData/Open)
retain their [W3C copyright and terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT).

## Local qualification

Seven bare-suffix controls passed first. The unchanged valid and invalid fixtures
then matched through both facades on direct and closed-catalog compilation.
The isolation variants also matched. Tests cover a missing required child,
optional children, a declared child following the suffix, an excluded namespace,
and malformed or duplicate metadata IDs. Successful assessments preserve the
original XML, child order and text values.

The Release source suite passed 33,344 tests. The unsigned
`0.56.0-beta.11.3` package passed 30,928 package-only consumer tests using a
fresh cache, retaining all 30,916 test names from the previous local package.
The Schema DLL matched the source build and both package runners. The package
resolved the nine previously verified Core 1.86.0 archives and retained the
55 exported types and 663 reflected member entries.

| Replay | Matches | Observations |
| --- | ---: | ---: |
| Earlier | 747 | 748 |
| Gap-focused | 79 | 79 |
| Broader | 8 | 35 |

Both facades agreed on every replay observation. The unchanged `open001` pair
accounts for both changes in the broader replay.
[Original and isolation replay](INLINE-LAX-SUFFIX-REPLAY.json) ·
[Qualification receipt](INLINE-LAX-SUFFIX-QUALIFICATION.json)
