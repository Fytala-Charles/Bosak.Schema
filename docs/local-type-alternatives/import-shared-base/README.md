# Shared bases in transitive integer imports

The bounded conditional catalog supports acyclic import graphs in which two foreign libraries import the same named integer base. The assembler reuses the original library and checks that every catalog namespace binding belongs to the declaring schema or one of its direct imports. Transitive import cycles and equivalent repeated directives from one source remain outside this profile.

The authored controls assess two branches sharing a base, exercise a bound inherited through the shared library, and check the profile’s cycle and duplicate-directive boundaries.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)
