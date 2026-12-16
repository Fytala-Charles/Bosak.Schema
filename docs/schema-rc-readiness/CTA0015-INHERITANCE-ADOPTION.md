# cta0015 finite inherited attribute adoption

Recorded before implementation on 12 December 2026 at Schema commit
`e63dd759`. This slice adopts the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81c9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
The applicable sections are 3.2.2.2 for local attribute declarations,
3.3.5.6 for inheritance, 3.3.4.1 and 3.12.4 for type selection, and
3.12.2 for the implicit default. The branch expressions use the dated
[XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/).

The two finite global-reference owners may use an optional local implicit
or string attribute marked inheritable. Selection at the referenced
temporal leaf uses the nearest present inheritable attribute for each
expanded name. Missing and non-inheritable intervening attributes let an
earlier value propagate. Selector context is individual to each branch of
the assessed tree and creates no instance attributes.

To observe propagation, this slice admits the original three equality
branches over the existing temporal union within the isolated finite
three-declaration graph. A selected branch governs validation and the
union remains the fallback. General XPath tests, instance type overrides
on the selected leaf and the original unbounded reference are outside
this profile.
[Preflight evidence](CTA0015-REFERENCE-INHERITANCE-PREFLIGHT.md)

## Replay results

Both routes match the 28 finite observations, including the two original
instances with only the schema reference maximum bounded. The internal
checks verify the selected time and date types, the default union, the
original canonical leaf declaration and the absence of synthesized
attributes. The four observations of the unchanged unbounded schema
return Unsupported. The closed catalog now reaches the reference
occurrence guard.

Both broader-sample cta0015 diagnostics reach that same guard. The
broader match count stays at 19 of 35. The gap, earlier and unbounded
named restriction reports match byte-for-byte.

[Replay request](CTA0015-INHERITANCE-REQUEST.json) and [Replay results](CTA0015-INHERITANCE-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,407
source tests and all 30,991 consumer tests against the exact local
0.56.0-beta.11.16 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](CTA0015-INHERITANCE-QUALIFICATION.json)
