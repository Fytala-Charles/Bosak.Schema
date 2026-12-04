# Global Boolean-cast type alternative

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.3.4.1, 3.3.6.1 and 3.12.2–3.12.6, XPath 2.0 section 3.10.2, and XSD 1.1 Datatypes section 3.3.2. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) [XPath 2.0](https://www.w3.org/TR/2010/REC-xpath20-20101214/) [XSD Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)

The native profile covers one named alternative on a typed document root, testing a cast of the original unqualified attribute to the built-in Boolean type. The named target must directly restrict the declared sequence type and share the original optional Boolean attribute use. The true lexemes select the restriction. False, absent, and cast errors leave the declared base selected, with normal attribute validation still rejecting invalid lexical values. Instance type overrides, references to the conditional global declaration, and assessment of that declaration below the document root remain outside the profile.

Both facades validate the unchanged upstream case with equivalent XML. Nine authored controls check the branches, malformed Boolean input, instance-override refusal, and the original namespace binding. The production projection registers the selected plan’s original particles so that both branches provide owned child declaration handles. Exactly one of 806 frozen observations changed. [Facade controls](GLOBAL-SELECTOR-CONTROLS.json) [Frozen replay](GLOBAL-SELECTOR-REPLAY.json)

Release verification passed all 32,375 tests (2,365 internal and 30,010 public-consumer), including eighteen new facade checks and the expanded original component identity proof.
