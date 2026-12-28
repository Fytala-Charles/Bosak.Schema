## Recursive int choices in 0.57 development - 27 December 2026

Both native sessions accept a [recursive choice](schema-rc-readiness/recursive-int-choice/README.md)
on a standalone no-namespace global element. Its named complex type
must contain only a zero-to-unbounded choice between two required local
elements. One has the same complex type and one has type xs:int.
The root counts toward the default four-level depth limit and the
[18-element document limit](schema-rc-readiness/recursive-choice-width/README.md).
A root with 17 integer leaves fits. Each nested container consumes
one element. [Node paths](schema-rc-readiness/recursive-choice-width/NODE-PATH-REVIEW.md)
accept three child steps by default. Over-capacity trees return Unsupported. Integer reads follow
document order and node reads use the original element paths.
Keep the existing XSLT route when larger trees are required.

All five node path operations observe the caller's cancellation token
while visiting children and after selecting each step. An observed
[cancellation](schema-rc-readiness/path-cancellation/README.md)
takes precedence over subsequent lookup or atomization errors.
The document remains usable with a fresh token.

### Optional four-step paths

The [local four-step test](schema-rc-readiness/path-latency/README.md)
took about one second at the median to assess an 18-element document,
read 14 integers, export and dispose. An [immediate repeat read](schema-rc-readiness/path-reads/README.md)
still took about 51 ms per integer. Reuse a detached integer when
two calculations need the same observation. Read again when fresh
evaluation, ownership or cancellation checks are required.

The benchmark machine also ran other VS Code tests, including PRIME
with Ollama and models running in Docker. Results fluctuated. The
[RC1 criteria](schema-rc-readiness/RC1-ACCEPTANCE.md) defer production sizing
until deployment measurements are available.

In the [local sustained run](schema-rc-readiness/deployment-run/README.md)
one and two workers met the provisional typed latency targets.
Four workers exceeded price and quantity targets during steady tests.
The [four-worker placement repeat](schema-rc-readiness/deployment-placement/README.md)
met the provisional limits on both CPU sets across 52,685 steady
requests. The earlier slowdown remains unexplained.

At [four scheduled requests per second](schema-rc-readiness/deployment-arrivals/README.md),
two workers missed both price limits including queue time. Four
workers met all provisional targets. Test four workers first at this
rate on dedicated hardware, with one active request per session.

Use the [production qualification checklist](schema-rc-readiness/FOUR-STEP-REVIEW.md#production-qualification-still-needed)
and [proposed comparison inputs](schema-rc-readiness/deployment-profile/README.md)
to select representative inputs and limits before sizing a deployment.

Set `AllowFourStepPaths = true` in the object initializer of
`NativeSchemaSessionOptions` to admit five recursive choice levels
in either session. All five node operations then accept four child
indexes, including paths in other supported models. The root path
is empty. An extra index throws `ArgumentOutOfRangeException`.
The recursive choice still admits at most 18 elements.

The nine-argument constructor is unchanged. System.Text.Json omits
the default false flag. Send enabled settings only to compatible
readers. Older strict readers reject the unknown property and
permissive readers can drop it. See the [accepted API decision](ADR-065-four-step-paths.md).

## Repeating root groups in 0.57 development - 26 December 2026

A [qualified root](schema-rc-readiness/recursive-root-group/README.md)
can refer to itself through a named sequence group with zero to
unbounded occurrences. The supported complex type also references
an attribute group with one optional global attribute of a named
string restriction without facets. Both sessions support up to three
levels and 16 elements total, including the root. Exceeding either
limit returns Unsupported.

## Fixed union values in 0.57 development - 26 December 2026

A standalone root element can have a [fixed anonymous union](schema-rc-readiness/fixed-idrefs-union/README.md)
with one built-in IDREFS member and built-in non-identity atomic
alternatives. The first matching member determines the value.
Supplied lists must match in order and each reference must resolve.
Defaults and omitted content remain unsupported for this shape.

## Singleton model group redefinition in 0.57 development - 26 December 2026

A [no-namespace model group](schema-rc-readiness/singleton-group-redefine/README.md)
with one required element in an all group can be redefined as a choice
of that same element. Both declarations must use implicit anyType and
default occurrence. This terminal supports empty or text-only content.
Attributes and nested elements remain unsupported.

## Attribute group restriction in 0.57 development - 26 December 2026

A [same-namespace group restriction](schema-rc-readiness/group-restriction/README.md)
may retain two implicit unqualified attributes, making one required
with a fixed value and dropping a third optional typed attribute.
Both named consumers use the replacement. A strict wildcard choice
can select either consumer or the named integer element, up to 16
children. Recursive choice assessment remains unsupported.

## Strict attribute libraries in 0.57 development - 26 December 2026

A [standalone built-in attribute library](schema-rc-readiness/duration-library/README.md)
can declare up to 64 global attributes with one implicit anyType root
and a second element with an anonymous strict attribute wildcard.
The schema must have no target namespace. It may specify
`finalDefault="restriction"` because no local type can serve as a
derivation base. ENTITY and ENTITIES declarations are recognized,
but their instance values return Unsupported without DTD information.

## Inherited purchase order totals in 0.57 development - 26 December 2026

The [order amount rules](schema-rc-readiness/order-amounts/README.md)
can follow the address rule or apply independently on the same bounded
order extension. The tax check requires one tenth of the sum of present
item price attributes. The bill check adds the supplied tax to that sum.
Each price counts once regardless of quantity. With no prices the sum
is zero. Both comparisons use exact decimals without currency rounding.

## Inherited address completeness in 0.57 development - 25 December 2026

The [address-only order rule](schema-rc-readiness/order-address-rule/README.md)
allows two empty addresses. Each populated address must contain its
first street line, city and country. The condition checks presence, so
an empty street element counts. Existing type restrictions still apply.
This bounded conditional can be the sole assertion on the order's
empty-content base. Tax and bill assertions remain unsupported.

## Order inheritance in 0.57 development - 25 December 2026

An [eight-field order](schema-rc-readiness/order-inheritance/README.md)
with both addresses can extend an empty named complex type. The derived
type retains its base and uses the same item, buyer and address limits
as the direct form. Bases with assertions remain unsupported.

## Direct order addresses in 0.57 development - 25 December 2026

A [direct order with both addresses](schema-rc-readiness/order-addresses/README.md)
requires billing then shipping between buyer and contact. Both use the
same named type with two optional street strings followed by four
optional location fields. Either address may be empty. The direct order
can carry both full addresses and 16 item descriptions. Inherited
business rules remain outside this profile.

## Buyer and item alternatives in 0.57 development - 25 December 2026

A [direct order with both choices](schema-rc-readiness/order-buyer-items/README.md)
starts with a buyer, followed by contact, items, two price fields and a
string field. Supply either the buyer's name sequence or one company.
Each item independently selects its short or described form. The order
can carry a three-part name and 16 descriptions together. Addresses
and inherited order assertions remain outside this combination.

## Item collections in direct orders in 0.57 development - 25 December 2026

A [direct order with items](schema-rc-readiness/order-items/README.md)
can contain a contact field, the collection, two price fields and a
string field in that order. Each item selects its own type. An id
selects the short form, including an empty id. Otherwise supply one
description. A finite maximum violation is invalid. The unbounded form
supports up to 16 items and returns Unsupported above that limit.

## Nested buyer choice in 0.57 development - 25 December 2026

A [direct order](schema-rc-readiness/nested-buyer/README.md) can start
with a required buyer followed by four required scalar fields.
Supply either a first and last name with an optional middle name or
one company element. Read buyer fields by their actual child positions.
The root may declare one required string attribute.

## Per-item type alternatives in 0.57 development - 25 December 2026

The [numeric item selector](schema-rc-readiness/item-selection/README.md)
supports two local alternatives. Use a presence test such as `@id` for
the short extension and an untested default for the long extension.
An empty id selects the short form. A missing id requires a description.
Each sibling selects independently. Both branches retain the numeric
base attributes. The 16-item processing limit still applies.

## Unbounded fixed item sequences in 0.57 development - 25 December 2026

A single required local item particle can use maxOccurs="unbounded"
under a named or inline sequence wrapper. The [numeric item profile](schema-rc-readiness/unbounded-items/README.md)
supports a fixed base, short or long type. After 16 valid items another
matching item returns Unsupported. An explicit maximum of 16 makes
that extra item Invalid. Per-item type alternatives remain unsupported.

## Finite derived item sequences in 0.57 development - 25 December 2026

A single global root without a target namespace can use a named or inline
sequence of one to 16 local items. Declare a single fixed type for the
item particle and use either the optional string attribute extension or
the required string description extension of the numeric base. The
[finite profile](schema-rc-readiness/finite-items/README.md) keeps
separate sibling paths. Unbounded repetition and attribute-based type
selection remain outside this profile.

## Required string child extension in 0.57 development - 25 December 2026

In a schema without a target namespace, one global root can use a named
extension of an empty type with optional positiveInteger and nonnegative
decimal attributes. Add one bare sequence containing a required xs:string
element. The [bounded description profile](schema-rc-readiness/item-description/README.md)
accepts an empty child string, preserves whitespace and rejects missing
or repeated children. Repeated items and type alternatives remain outside
this profile.

## Optional string attribute extension in 0.57 development - 25 December 2026

A single root can use a named extension of an empty type with two optional
attributes. Use xs:positiveInteger for one and a named xs:decimal restriction
with minInclusive="0" for the other. The extension adds one optional
xs:string attribute with a distinct name. The [bounded profile](schema-rc-readiness/item-attributes/README.md)
preserves string whitespace and both inherited numeric constraints.
Description content and repeated item alternatives remain unsupported.

## Sequence and scalar choice in 0.57 development - 24 December 2026

Use a single named type and root without a target namespace. A required
choice can select one string element or a sequence of two to eight string
elements in either branch declaration order. Give all fields distinct
names. Only interior sequence fields can be optional. Both public sessions
return present values in document order. See the [bounded choice profile](schema-rc-readiness/buyer-choice/README.md)
for examples and limits.

## Named lax wildcard restrictions in 0.57 development - 24 December 2026

In a schema without a target namespace, use one global element and a
named sequence containing a single lax wildcard with minOccurs="0"
and maxOccurs="unbounded". Supply up to eight absolute namespace URIs.
A [direct restriction](schema-rc-readiness/open022/README.md) with an
empty sequence may close the type or use a subset of those namespaces
in interleave or suffix mode. A seventeenth child exceeds the assessment
limit. Nested or attributed undeclared children remain unsupported.

## Inherited anyType substitution members in 0.57 development - 24 December 2026

Use a qualified sequence with a single required reference to the global
head. The [bounded profile](schema-rc-readiness/transitive-anytype/README.md)
supports one or two members that inherit anyType, including a two-step
chain. The actual global declarations govern values in input order.
The head can block substitution. A seventeenth child is invalid with an
explicit maximum of 16 and unsupported with an unbounded maximum.

## Included integer substitution members in 0.57 development - 24 December 2026

Supply the no-target-namespace include in the catalog. Bind the prefix
of substitutionGroup in that include to the entry target namespace.
The [bounded profile](schema-rc-readiness/elemz021f/README.md) supports
one xs:int member of a bare implicit anyType head. Use a global head
reference to accept the member. A same-name local xs:string declaration
still requires its own element name and preserves string whitespace.

## Inline extension by a model group in 0.57 development - 23 December 2026

In a schema without a target namespace, a global element can extend a
named complex type inline using one required group reference. Declare
one required local leaf in the base sequence and a distinct required
local leaf in the group. Use bare declarations with implicit anyType
or explicit xs:string. Supply included groups in the catalog. Both
direct and wrapped instances must supply the base leaf first. See the
[profile and limits](schema-rc-readiness/groupb010v/README.md).

## Named sequence wildcards in 0.57 development - 23 December 2026

The [named wildcard profile](schema-rc-readiness/named-sequence-wildcard/README.md)
accepts a single required lax xs:any with maxOccurs="unbounded",
notNamespace and explicit notQName exclusions. Use a single global
owner of the named type and bare integer globals. Excluded QNames
resolve using the bindings at xs:any. Each child must satisfy both
exclusion lists. Empty input is invalid. The processing limit is
16 children, with larger inputs reported as unsupported.

## Qualified choices and imported globals in 0.57 development - 23 December 2026

A named choice with two qualified implicit anyType elements can have
one optional alternative. Leave the group and both maxima at one.
Empty content and either single child validate. With a supplied bare
foreign global alongside two ordered entry references, use the full
entry namespace for both children. An imported element with the same
local name cannot replace either child. See the [catalog shape and
limits](schema-rc-readiness/particlesdb006/README.md).

## Local string uniqueness in 0.57 development - 23 December 2026

The [local string uniqueness profile](schema-rc-readiness/local-string-unique/README.md)
supports a standalone global element containing an anonymous complex type
with one sequence carrying maxOccurs="unbounded". Declare one required
local child of type xs:anySimpleType. The child must be unqualified.
A single xs:unique on the root selects the child by name or ./name and
uses a self field (xpath="."). Keep the XPath default namespace unset.

Each child must select xs:string explicitly through xsi:type. The two
sessions preserve the declared type and compare the selected strings
within that document. For example, 3.0 and 3.00 are distinct strings.
Identical strings violate uniqueness even when separated by other values.
Comparison preserves case and whitespace. The assessment limit is 16
children. A missing child is invalid and a seventeenth exceeds capacity.
Missing type requests, non-string types and xsi:nil are unsupported on
this route. Other anySimpleType declarations retain their previous rules.

## Boolean simple content in 0.57 development - 23 December 2026

The [Boolean extension profile](schema-rc-readiness/boolean-simple-content/README.md)
accepts one named complex type extending xs:boolean with one optional
unqualified attribute of implicit anySimpleType. The other schema
components must be global elements without child declarations. Both
NativeSchemaSession and NativeSchemaNodeDataSession support this shape.

For an element with fixed="true", supplied 1 and true are equivalent.
An empty element receives the fixed text on export. Whitespace alone
counts as supplied content and fails Boolean validation. Read the
Boolean through ReadRootScalar().BooleanValue or ReadElement([]).BooleanValue.
Use ReadAttribute(0) or ReadAttribute([], "", "certainty") for a
supplied attribute named certainty. The fixed constraint belongs to
each element declaration. Two elements sharing a type can differ.

This profile excludes default values, nested owners, explicit
attribute types, required attributes and additional particles.

## Included restriction libraries in 0.57 development - 23 December 2026

Supply the entry schema and the included library under their resolved
catalog URIs. The [addB148 profile](schema-rc-readiness/addb148/README.md)
accepts version="1.0" and xml:lang on a no-namespace schema included
into a target namespace when its components are named simple restrictions.
The version is metadata. It does not enable a separate XSD 1.0 mode.
The language value can be empty or a valid language tag within the
256-character input bound. Entry schemas and explicit target namespaces
retain their existing metadata rules.

Projected named restrictions can use xs:positiveInteger. A totalDigits
limit of two accepts +0099 as the integer 99 and rejects 0, -1 and 100.
Unused declarations still compile and can cause the catalog to be refused.
NativeSchemaSession and NativeSchemaNodeDataSession use the same rules.

## Chameleon simple types in 0.57 development - 23 December 2026

The [union and list profile](schema-rc-readiness/chameleon-unions/README.md)
works with NativeSchemaSession and NativeSchemaNodeDataSession. Supply
the entry schema and the included library under their resolved catalog
URIs. A library without a target namespace can now define named lists
with an itemType, unions with memberTypes and inline restrictions, and
restrictions of xs:Name. Direct built-in item, member and inline base
references support xs:string, xs:Name and xs:int.

Unqualified type references with no default binding acquire the
including namespace. Declare prefixes in the library itself. An entry
binding cannot resolve an undeclared library prefix. Custom dependencies
must resolve to projected definitions. Scope and member order matter.
For example, a string member before an integer member reads 123 as a
string. Reversing them reads it as an integer.

For a simple root, use ReadRootItems() or ReadElementItems([]) to read
the selected member's items in order. A valid empty list yields no
items. Existing limits include eight union members, 256 characters for
memberTypes before and after projection, and 16 list items.

## Chained complex imports in 0.57 development - 23 December 2026

The [qualified sequence profile](schema-rc-readiness/chained-complex-imports/README.md)
accepts three supplied schemas with distinct namespaces and qualified
local elements. The entry imports a library, declares a named sequence
and binds the root to it. Its one required child uses the library's
named type. That type extends a second library's one-element sequence
with one more required element. Leaves can omit their type or declare
xs:string. Each sequence uses implicit occurrence bounds.

Supply each schema under its resolved catalog URI. For example, when
the entry imports types/derived.xsd and that document imports base.xsd,
supply the base under types/base.xsd relative to the entry. No network
lookup occurs. Namespace names are compared literally. A missing
document is unsupported. A supplied target namespace that disagrees
with its import is invalid.

The outer child belongs to the entry namespace. Inside that child, the
inherited leaf belongs to the base namespace and comes first. The added
leaf belongs to the derived namespace. These rules apply even when
both leaves have the same local name. The existing implicit anyType
limits still apply to attributes and nested content.

## Imported notation in 0.57 development - 23 December 2026

The [imported notation profile](schema-rc-readiness/imported-notation/README.md)
uses two supplied documents. The entry imports one library and declares
a named complex type with one optional attribute. Its inline simple
type restricts xs:NOTATION with one enumeration. The entry root uses
that named type or xs:string. The library supplies one notation and
may also declare one global xs:string element. The two roots may
share a local name when their namespace names differ.

The enumeration prefix resolves at the facet. A local notation of
the same name cannot satisfy a foreign enumeration. The compiler
checks the enumeration even when the root uses xs:string. Both public
sessions expose an accepted notation attribute as a QName and preserve
the instance spelling on XML export.

Supply the library at the catalog location resolved from the import.
Absolute namespace names and bounded relative tokens are compared
literally. Missing library documents are unsupported. A supplied
library with the wrong target namespace, no required notation or
duplicate notation declarations is invalid. No public or system
identifier is fetched.

## Named strict attribute wildcards in 0.57 development - 23 December 2026

The [named wildcard profile](schema-rc-readiness/named-attribute-exclusions/README.md)
uses three supplied documents. The entry declares two imports for
distinct namespaces, a named complex type containing only a strict
attribute wildcard, one global integer attribute and a root using
that type, in that order. Each library supplies global attributes
typed directly as xs:integer.

A notNamespace list excludes every attribute in a listed namespace.
A notQName list excludes specific expanded names regardless of the
instance prefix. In a negative namespace list, a relative foreign
token must match a supplied attribute namespace exactly. Tokens use
an ASCII letter followed by ASCII letters, digits, dots, underscores
or hyphens, up to 256 characters. This allowance does not extend to
relative foreign tokens in positive lists or to lax or skip processing.

Strict assessment requires a declaration even when the name passes
both exclusions. An unprefixed instance attribute has no namespace.
Both sessions expose the integer value of an admitted attribute and
retain the original lexical form on XML export.

## Required imported elements in 0.57 development - 23 December 2026

The [singleton import profile](schema-rc-readiness/imported-singleton-element/README.md)
accepts a supplied entry schema with an import, a named complex type
and a global element using that type, in that order. Its sequence has
one element reference with implicit occurrence bounds. Supply the
referenced global in a second document with just its name and implicit
anyType. Both public sessions resolve the reference prefix where it is
declared. Instance prefixes may differ.

Namespace names are compared literally. The import accepts absolute
names and relative tokens beginning with an ASCII letter followed by
ASCII letters, digits, hyphens, underscores or dots, up to 256 characters.
The schema location must resolve within the supplied catalog. A missing
library is unsupported. A mismatched supplied namespace or global name
is invalid. The child must occur exactly once with the referenced
expanded name. Nested content remains outside this bounded profile.

## Required mixed wildcards in 0.57 development - 22 December 2026

The [mixed lax profile](schema-rc-readiness/required-address-wildcards/README.md)
now supports wildcard minima from zero through four, including the
implicit minimum of one. Text does not satisfy an element occurrence.
A required wildcard consumes a matching name before a declared suffix
becomes eligible. Once eligible, the first declared name starts the
suffix and the wildcard cannot resume.

The four-child wildcard and 16-value document limits still apply.
A finite occurrence violation is invalid. Exceeding representation
capacity within the allowed interval returns Unsupported.

## Mixed title alternatives in 0.57 development - 22 December 2026

The [mixed title profile](schema-rc-readiness/mixed-title-restrictions/README.md)
supports two tested inline mixed restrictions followed by one inline
mixed default. Each restricts the same named mixed base. The local
unqualified element may omit its type or declare that base. Omitting
the type keeps the element declaration at xs:anyType.

The first matching attribute test selects the governing type. The two
tested branches restrict the type attribute to xs:string. The default
retains xs:anySimpleType. The element content stays mixed in all three
branches, so selecting number preserves 007 and permits nonnumeric text.

IDs on the alternatives and their anonymous types must be valid NCNames
and unique after whitespace collapse, including across annotation IDs.

## Anonymous title alternatives in 0.57 development - 22 December 2026

A tested branch in a [mixed type table](schema-rc-readiness/inline-title-alternatives/README.md)
can contain an anonymous complex type with simple content restricting
the declared mixed base. Use a bare xs:string or xs:integer restriction
inside the local simple type. Omit the alternative's type attribute
when providing the inline definition.

The first matching test governs each occurrence. Selecting the integer
branch for 007 yields the integer 7, while the string branch preserves
007. XML export preserves the original spelling. The named ordered
union and declared default can coexist with these anonymous branches.
Inline unions and arbitrary complex content remain outside this profile.

## Single floating-point alternatives in 0.57 development - 22 December 2026

A [floating-point type table](schema-rc-readiness/single-floating-alternative/README.md)
can contain a single tested alternative. The named target restricts the
declared simple-content type to xs:float or xs:double. The compiler keeps
the existing five-entry limit and attribute equality grammar.

Each occurrence selects its own type. When the test compares @type
with 'float', a matching element containing INVALID fails assessment.
An absent selector or a value such as 'Float' keeps the declared
xs:anySimpleType content. Matching is case-sensitive and preserves
surrounding spaces.

## Chapter defaults and inheritance in 0.57 development - 22 December 2026

The [no-namespace chapter profile](schema-rc-readiness/chapter-inheritance/README.md)
supports an inline final alternative with one required local anyType
child. The two tested branches compare the selector to de and fr.
When neither matches, each chapter must satisfy the inline default.

In a schema with one document owner, one chapter declaration and one
global xs:language or xs:string selector, the attribute reference can
override the declaration setting for inheritance. Omitting the flag on
the reference retains the declaration setting. For example, with a German
document and inheritance disabled on the reference, a chapter without
its own selector must use the default branch. Inheritance does not add
attributes to the exported XML.

## Conditional xs:error in 0.57 development - 22 December 2026

A [local mixed type table](schema-rc-readiness/conditional-error-alternative/README.md)
can select xs:error with a lexical equality test such as
`@type='number'`. The first matching alternative governs each occurrence.
Selecting xs:error makes the instance Invalid, even for an empty element.
If no test matches, a table with a tested xs:error can use the declared
mixed type without an explicit final default.

This extension keeps the existing two-to-five entry limit. An untested
xs:error default and instance xsi:type overrides remain Unsupported here.

## Restricting two implicit anyType members in 0.57 development - 22 December 2026

A [named sequence restriction](schema-rc-readiness/bounded-anytype-restriction/README.md)
can narrow the repetition of two distinct required local elements with
implicit anyType. Use the same names in the same order. Both elements
must belong to the schema target namespace, or both must have no namespace
in a schema without a target namespace.

Keep each minimum at one. Each base maximum can be one through five.
For example, a base allowing five occurrences of the first element and
two of the second can be restricted to two of each. Allowing three of
the second makes the restriction Invalid even if the first was narrowed.

## Repeated singleton sequences in 0.57 development - 22 December 2026

An anonymous mixed root in a nonempty target namespace can use a
[zero-or-more sequence](schema-rc-readiness/mixed-singleton-sequence/README.md)
containing one required qualified local xs:string element. Declare one
optional unqualified local xs:decimal attribute. Put minOccurs="0" and
maxOccurs="unbounded" on the sequence and omit both on the child.

Text can precede, separate and follow the children. The root string value
includes their text in document order. A wrong child namespace or malformed
decimal is Invalid. A sixteenth otherwise valid child returns Unsupported
because the root string value occupies one of the 16 slots.

## Mixed all groups in 0.57 development - 21 December 2026

A single no-namespace root can use an anonymous mixed complex type
with one required [xs:all group](schema-rc-readiness/mixed-all-members/README.md).
Declare one to 16 distinct local elements with minOccurs zero and
no explicit type. Each maximum can be one through 16 or unbounded.
Children can appear in any order. Repeated occurrences of the same
name count together even when separated by text or other children.

The root string value includes text from its children in document order.
The root uses one of 16 value slots, leaving room for 15 child elements.
A member that exceeds its declared maximum is Invalid. A permitted
sixteenth child returns Unsupported. Child attributes and nested elements
remain outside this profile.

## Referenced global attributes in 0.57 development - 21 December 2026

A no-namespace schema can declare one global attribute, one root element
and one named complex type extending xs:string. The extension can use
an optional reference to the global attribute. An omitted attribute type
and explicit xs:anySimpleType both retain the global declaration and
the canonical xs:anySimpleType. The typed value is xs:untypedAtomic.
An explicit xs:string keeps its declared type.

Foreign metadata on this named complex type does not declare instance
attributes. The [bounded profile](schema-rc-readiness/implicit-global-attribute/README.md)
excludes defaults, fixed values and required references to an untyped
global attribute. The optional attribute can be absent, empty or contain
text with leading and trailing spaces.

## Conditional local attributes in 0.57 development - 21 December 2026

A named local attribute in a global element's inline complex type can
use [vc:typeUnavailable](schema-rc-readiness/local-type-unavailable/README.md).
For nonempty lists, use up to 16 QNames within 256 characters. The
supported XML Schema names are integer, decimal, boolean and string.
Other XML Schema names return Unsupported. Names in other namespaces
are treated as unavailable.

For example, with `xs` bound to XML Schema and `v` bound to
`http://www.w3.org/2007/XMLSchema-versioning`, the following declaration
remains required because the first name is unavailable.

```xml
<xs:attribute name="x" use="required" v:typeUnavailable="v:list-of-QNames xs:integer"/>
```

A list containing only known types excludes the declaration. An empty
list also excludes it. With an empty sequence, an anonymous non-nillable
sole root may retain one optional unqualified attribute without an
explicit type or value constraint. This also applies when the schema
is supplied with that attribute alone.

## Repeated nillable references in 0.57 development - 21 December 2026

A no-namespace schema with two global elements can use a sole required
reference with `maxOccurs="unbounded"` in the root's anonymous sequence.
The referenced element must be nillable and have no declared type.
It keeps its implicit anyType. Text and nilled occurrences share the
global declaration, with a separate nil flag at each node path.

Both sessions assess up to 16 occurrences. A seventeenth occurrence
returns Unsupported. An unexpected element name or text in a nilled
element is Invalid. Nested element content remains unsupported on
this path. See [the qualification and scope](schema-rc-readiness/nillable-anytype-reference/README.md).

## Recursive attribute path assertions in 0.57 development - 21 December 2026

The [optional named cycle](schema-rc-readiness/recursive-attribute-paths/README.md)
supports a no-namespace root type with two ordered local particles.
Each points to a different named type with an optional return particle
of the root type and one optional local xs:string attribute. Use distinct
attribute names. The second type can count the first attribute within
its own subtree. For example, `count(.//@key) eq 1` requires exactly one
key inside each occurrence of the second type. Ancestors and siblings
cannot contribute. Absolute paths fail when the asserted type occurs.

Forward and return particles have minimum zero and maximum one, two or
unbounded. The existing 16-element total includes the root. Exceeding
that budget returns Unsupported. Violating a declared maximum within
the budget returns Invalid.

## Finite attribute path assertions in 0.57 development - 21 December 2026

A no-namespace root with an anonymous complex type can assert the
count of a local optional xs:string attribute on one empty child
declaration with a maximum of one to four occurrences. For an attribute
called key, `count(.//@key) eq 1` requires exactly one occurrence,
including an explicitly empty value. Use `eq 0` to require absence.
The corresponding absolute path `count(//@key)` requires a document
root. Both comparisons fail because the assertion starts at a parentless
element. See [finite attribute paths](schema-rc-readiness/finite-attribute-paths/README.md).

## Child counts and ordered attribute suffixes in 0.57 development - 21 December 2026

Both sessions support [a paired count and ordering check](schema-rc-readiness/ordered-attribute-suffixes/README.md)
on a root with one repeated local child in a no-namespace schema.
The root requires an xs:nonNegativeInteger count. Each child extends
integer simple content and requires a string label restricted by
`val[1-9][0-9]*` and maxLength 20. For example, with child item,
count size and label key, use these assertions in order.

```xml
<xs:assert test="@size eq count(./item)"/>
<xs:assert test="every $v in item[position() lt last()] satisfies
    number($v/@key/substring-after(.,'val')) lt
    number($v/following-sibling::item[1]/@key/substring-after(.,'val'))"/>
```

The suffixes must increase numerically. A single item satisfies the
ordering rule. An unbounded declaration allows assessment of up to
16 items within the existing session limits. Larger sequences return
Unsupported. The paired expressions do not enable general XPath.

## Simple-content assertion pairs in 0.57 development - 21 December 2026

Both sessions support [a string assertion facet paired with attribute presence](schema-rc-readiness/simple-content-assertions/README.md).
Use one non-nillable root with an inline simple-content restriction
in a no-namespace schema. The named base extends xs:string with one
optional, unqualified local xs:int attribute. For an attribute named
a, the restriction can contain the following pair.

```xml
<xs:assertion test="contains($value, 'Element')"/>
<xs:assert test="@a"/>
```

Containment is case-sensitive and preserves whitespace. The presence
test requires the attribute even though the base declares it optional.
Zero satisfies the presence test. The attribute must also be a valid
xs:int. This extension covers the two assertions together.

## Ascending integer assertions in 0.57 development - 21 December 2026

Both sessions support [strict ascending order](schema-rc-readiness/ascending-integer-assertion/README.md)
on one required repeated local integer child of a named root type.
For a child named y, use the following assertion.

```xml
<xs:assert test="every $v in y[position() lt last()] satisfies ($v lt $v/following-sibling::y[1])"/>
```

The child name must resolve to the declared element in the assertion
namespace context. Each value must satisfy its own facets. A single
valid value passes. Equal numeric values fail even when their spelling
differs. The existing limit of 16 values applies to unbounded repetition.
Assertion facets may carry a leading annotation under the same wrapper
checks as other supported facets.

## Versioning metadata on totalDigits in 0.57 development - 21 December 2026

Both sessions ignore [unknown versioning metadata on xs:totalDigits](schema-rc-readiness/totaldigits-version-metadata/README.md).
With vc bound to `http://www.w3.org/2007/XMLSchema-versioning`,
`vc:maxversion="1.0"` leaves the digit limit active. The case-sensitive
control `vc:maxVersion="1.0"` excludes the facet for the 1.1 processor.
The same distinction applies to minversion and minVersion. Nonempty
availability conditions remain outside this profile.

## Current date and a required date child in 0.57 development - 21 December 2026

Both sessions support [a strict comparison with a date child](schema-rc-readiness/current-date-child-assertion/README.md)
such as `current-date() gt when`. Use a no-namespace schema with one
non-nillable root and a named or inline complex type containing just
one required, non-nillable local xs:date child. Use the actual child
name in the expression. No application attributes are admitted here.

Supply the current date and time and implicit timezone in each
NativeSchemaAssessmentContext. The comparison uses the calendar date
and offset of the supplied current date and time. An unzoned child
uses the implicit offset. An explicitly zoned child keeps its own
offset. Equal dates at the same offset fail the strict comparison.

## QName attribute assertions in 0.57 development - 21 December 2026

Both sessions support [QName equality on repeated children](schema-rc-readiness/qname-attribute-assertions/README.md)
in a schema without a target namespace. Use a single root with an
anonymous sequence containing one required local child. Its anonymous
empty type must have one required unqualified xs:QName attribute.
The supported assertion form is `@name eq xs:QName('p:element')`.
Bind xs to the XML Schema namespace and p to the expected namespace
in the schema. Each child may use any prefix bound to that namespace.
The local name must also match.

Use a maximum from 1 through 16 or unbounded. Both sessions return
Invalid for occurrences beyond a finite maximum. For an unbounded
maximum, a 17th matching child exceeds capacity and returns Unsupported.

## Identity attribute assertions in 0.57 development - 21 December 2026

Both sessions support [paired attribute equalities](schema-rc-readiness/identity-attribute-assertions/README.md)
on an empty root in a schema with no target namespace. Declare only
the root and its named complex type. Use two optional, unqualified
local attributes with defaults, one xs:ID and one xs:IDREF. Supply
one assertion per attribute, such as `//@key = 'item'` and
`//@link = 'item'`. Use simple ASCII names and single-quoted name
literals. The root must be non-nillable and the type must be non-mixed.

Comparisons use normalized values, including defaults. Explicit values
retain their original spelling in exported XML. IDREF resolution still
applies even when both assertions pass.

## Repeated scalar choices in 0.57 development - 21 December 2026

Both sessions support a [required repeated choice](schema-rc-readiness/repeated-scalar-choice/README.md)
with a finite maximum from 2 to 1,000. Use one qualified global
substitution head with members and one unqualified local element.
Each branch consumes one child and uses xs:boolean or xs:int.
The total count applies across both branches. A qualified Boolean
member and an unqualified integer may share a local name. Reads follow
document order and use the declaration selected for each occurrence.

The XML reader counts up to 256 descendant nodes, including elements,
text, comments and preserved whitespace. Larger documents return
Unsupported before particle validation. A schema maximum of 1,000
does not increase this input capacity.

## Named and grouped fixed integers in 0.57 development - 21 December 2026

Both assessment sessions now [supply omitted fixed integers](schema-rc-readiness/named-grouped-fixed-integers/README.md)
on empty root and nested elements with named or anonymous complex types.
Use one to three optional unqualified local attributes, directly or
through a group. One has a fixed xs:int and the others have unconstrained
xs:int, xs:string or implicit xs:anySimpleType. Export uses the schema
spelling for an omitted value and retains an equivalent explicit spelling.
For example, a fixed +037 supplies +037 when absent and preserves 0037
when present. A conflicting value fails assessment.

## Nested fixed integers in 0.57 development - 21 December 2026

Both sessions can [supply a missing fixed integer](schema-rc-readiness/nested-fixed-integers/README.md)
on a nested element with an anonymous empty complex type. Use one
to three optional unqualified local attributes, directly or through
attribute groups. Exactly one must have a fixed xs:int. Other uses
may be unconstrained xs:int, xs:string or implicit xs:anySimpleType.

An omitted attribute appears on its own element in the assessed XML.
For example, a fixed value of +037 reads as the integer 37 and exports
as +037. If the instance supplied 0037, export retains 0037. The
captured input stays unchanged. Required uses still require a supplied
value. Root and named-type rules are unchanged.

## Imported choice attributes in 0.57 development - 21 December 2026

Supply the entry schema and the [foreign attribute library](schema-rc-readiness/imported-choice-attributes/README.md)
in the closed catalog. The entry uses a single required choice child
with one local group combining local declarations and foreign references.
The library supplies only global attributes with omitted types, xs:string
or xs:integer. No network retrieval is required.

Resolve each attribute by namespace URI and local name. Two attributes
named code in different namespaces retain separate declarations.
An omitted type uses xs:anySimpleType and preserves whitespace in its
xs:untypedAtomic value. Each required use must be present on the child.
The separate wildcard import rules and fixed-value behavior are unchanged.

## Local attribute group redefinitions in 0.57 development - 20 December 2026

A [closed no-namespace catalog](schema-rc-readiness/local-group-redefinitions/README.md)
can retain the original group via a self-reference or append one
optional local attribute of implicit type, xs:int or xs:string.
An include or group redefine may precede a second group redefine
that refers to the first library. Supply two distinct library documents
and put the self-reference before the added group reference.

The inherited attributes keep their original namespace bindings.
Supplied fixed integer values compare by value. Omission of a nested
fixed attribute can still return Unsupported. This profile does not
extend arbitrary redefinition chains or chameleon conversion.

## Mixed text and attribute groups in 0.57 development - 20 December 2026

A [no-namespace anonymous global owner](schema-rc-readiness/mixed-attribute-groups/README.md)
with mixed content may reference attribute groups without declaring
element children. Text and comments survive export. Required attributes,
global references and numeric restrictions still apply. Child elements
are invalid. This addition excludes direct-only attributes, fixed and
default values, wildcards and named mixed types.

## Implicit choice attributes in 0.57 development - 20 December 2026

In [a single required complex choice](schema-rc-readiness/implicit-choice-attributes/README.md),
a local child attribute without a declared type, inline type or value
constraint can use the built-in xs:anySimpleType. The same applies to
eligible attribute groups referenced directly by the owner or child.
The group must contain only unconstrained attribute uses. Atomic values
are xs:untypedAtomic and preserve spaces. An empty value satisfies a
required use. A value on the parent cannot satisfy a child requirement.

Explicit xs:anySimpleType declarations, unrelated groups and general
sequences receive no additional support from this change.

## Single required complex choice in 0.57 development - 20 December 2026

Both sessions accept [one required local choice branch](schema-rc-readiness/single-complex-choice/README.md)
on an anonymous global owner. Use a named or inline attribute-only
complex child type with at least one direct attribute declaration or
reference. Existing attribute groups may supply additional uses.
The root and child enforce their own required attributes. A reference
to a global attribute in a target namespace requires a qualified
attribute name, even if the element uses a default namespace.

Optional and repeated complex choices, group-only children and omitted
attribute types receive no additional support from this change.

## Local string keys in 0.57 development - 20 December 2026

Both sessions check [local keys](schema-rc-readiness/local-key-scopes/README.md)
on repeated elements in a closed tree of named no-namespace complex types.
Use one direct child name as the selector and one local xs:string
attribute as the field. Each selected child must have the attribute.
Empty strings are values and spaces matter. A value may repeat under
a different owner, even when both owners share a type.

The keyed profile counts actual input up to six levels including the
root, 64 elements and 64 application attributes. Excess returns
Unsupported. Declared occurrence limits still apply. Both exports retain
the complete tree. Node-data reads remain limited to three child steps.
General XPath selectors and instance type overrides are outside this scope.

## Mixed rows and nested keys in 0.57 development - 20 December 2026

Both sessions support [a named no-namespace row](schema-rc-readiness/redefined-mixed-key/README.md)
with a required local xs:string child followed by a required anonymous
mixed child. The mixed child accepts text and one optional local
xs:string attribute. It cannot contain elements. Declare the two
children in sequence or extend a single required string base. For a
redefinition, supply the original schema in the closed catalog. The
original base stays private and the inherited child must come first.

For a root sequence referencing global `item` rows, the selector
`.//item/note` and field `@code` enforce one key across all selected
notes. Each note must supply its code even when the attribute declaration
is optional. Duplicate codes are invalid. Spaces in code values matter.

An unbounded row reference supports up to eight instances within the
16-value budget. A ninth row returns Unsupported. Exceeding a smaller
declared maximum makes the document invalid.

## Imported string uniqueness in 0.57 development - 20 December 2026

Both sessions support [a foreign string field](schema-rc-readiness/imported-string-unique/README.md)
in a local unique constraint. Supply the entry and library by document URI
in a two-document catalog. The entry has no target namespace. A local
sequence references the repeated global table owner with an unbounded
maximum. Each owner has an optional local string attribute and references
one required imported string element with default occurrences.

Use a selector such as `.//item` and a field such as `p:value`. The library
must declare just that global xs:string element. Bind the prefix to the
exact imported namespace. An absolute namespace or a relative token such
as `remoteNS` is supported here. The relative token starts with an ASCII
letter and uses ASCII letters, digits, dots, underscores or hyphens.
Namespace names are limited to 256 characters and compared literally.
The session does not fetch the library.

Two equal child strings violate uniqueness even when owner attributes
differ. Spaces count. Up to 16 owners can be assessed. A seventeenth
owner returns Unsupported.

## Nested qualified key references in 0.57 development - 20 December 2026

Both sessions can check a [qualified child attribute](schema-rc-readiness/nested-qualified-keyref/README.md)
against a string key in a standalone schema. A local source element of
named type contains one required child. Its reference field can be
`p:link/@p:ref`. The global target element has the key field `@p:id`.
Declare one optional qualified xs:string attribute on each attribute
owner. Bind the prefixes in the schema where each XPath appears.

Source elements precede target elements. Both particles use unbounded
schema maxima with up to eight instances each in this profile. A missing
reference attribute contributes no value. Each target must supply a unique
key, and each supplied reference must match a key exactly. For example,
`1` and `1.0` are distinct strings. Exceeding either budget returns
Unsupported.

## Qualified two-field keys in 0.57 development - 20 December 2026

Both sessions support [a key on a repeated global element](schema-rc-readiness/qualified-row-keys/README.md)
whose named type has one required qualified string child and one optional
string attribute. Use an unbounded reference with up to 16 owners per
instance. A seventeenth owner exceeds the assessment budget.

For example, `.//p:item` selects each item. With `@p:*` and `p:value` as
the two fields, every item must supply its qualified attribute and child.
Pairs must be unique. Two items may share either value individually.
Whitespace in string values matters. A wildcard selector such as `.//p:*`
also selects the child, which cannot supply the required pair. That makes
the instance invalid. An unrestricted attribute wildcard with additional
attributes beyond the declaration falls outside this profile.

## Explicit child axis for scalar key references in 0.57 development - 20 December 2026

For a [scalar self-key and string table](schema-rc-readiness/scalar-keyref-child-axis/README.md),
both sessions accept `child::t:row` as the keyref field when `t` resolves
to the namespace of the table's row declaration. This selects the same
child as `t:row`. The reference must match the key text exactly, including
whitespace. Multiple matching children make the instance invalid. This
addition covers a single qualified field step only.

## Repeated strict wildcards in 0.57 development - 20 December 2026

Both sessions support a [strict wildcard sequence](schema-rc-readiness/imported-repeated-wildcard/README.md)
with namespace="##local urn:remote" or the reverse order. Replace urn:remote
with one absolute namespace URI. The minimum is one child and the maximum
must be between one and ten. Supply imported schemas in the session catalog
using their resolved document URIs. The entry schema must have a target
namespace for this import route. Each of up to two direct imports can declare
one to eight global elements with implicit anyType or explicit xs:string.
The combined limit is 16 global elements, including the entry schema.

Every child must match a global declaration by namespace and local name.
A missing child declaration makes the instance invalid. A missing catalog
document leaves compilation unsupported. Neither session fetches it.

## Attribute group extensions in 0.57 development - 20 December 2026

A [named empty type](schema-rc-readiness/attribute-group-extension/README.md)
with one optional unqualified string attribute can be extended with one
attribute group in a no-namespace schema. Optional group-local attributes
can include implicit anySimpleType alongside xs:int. Read implicit values
as text. Supplied int values must fit the signed 32-bit range. An omitted
fixed int is available in both assessment sessions and in exported XML.
A conflicting supplied value is invalid. The combined limit is 16 uses.

A separate named sequence of one to three required string children may
be extended by one distinct required string child. Inherited children
remain first in declaration order.

## Required strict wildcard in 0.57 development - 20 December 2026

Both native sessions support [a single required element wildcard](schema-rc-readiness/strict-singleton-wildcard/README.md)
inside a global element's inline complex type and sequence. Use default
or explicit strict processing. The namespace constraint may be ##any,
##local, ##targetNamespace or one absolute namespace URI.

```xml
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:test">
  <xs:element name="n" type="xs:integer"/>
  <xs:element name="root">
    <xs:complexType>
      <xs:sequence><xs:any namespace="##targetNamespace"/></xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>
```

For `<root xmlns="urn:test"><n>42</n></root>`, ReadScalar(0) and
ReadElement([0]) expose the integer 42. A missing declaration, wrong
namespace, malformed integer or wrong child count is invalid.
Matching the owner name invokes the same rule recursively. The tree
can be at most four element levels deep including the root. Exceeding
that budget is unsupported. Repeating the wildcard itself remains outside
this scope.

## Child attribute wildcards in 0.57 development - 20 December 2026

Both native sessions support [a singleton sequence or a choice of two to
eight empty local elements](schema-rc-readiness/child-attribute-wildcards/README.md)
with one attribute wildcard per child. A choice can repeat. Match branches
by expanded name and supply imported integer attributes through the closed
catalog. Strict requires a declaration, lax validates known attributes,
and skip keeps the original untyped value. Use ReadDescendantAttribute
for the scalar owner path or ReadAttribute with the child path and expanded
name in the node session. Paths count element children from zero.

The representation supports up to 16 child elements, 16 attributes per
element and 64 per document, subject to value and session limits.
An unvalidated attribute makes its owner and the root partially validated.
Their string values retain whitespace. Declared siblings keep their types.

## Imported integer attributes in 0.57 development - 20 December 2026

Supply an entry URI and a closed catalog to either native session.
A single root with an inline complex type containing only anyAttribute
can use [one or two integer attribute libraries](schema-rc-readiness/imported-integer-attributes/README.md).
Give each import a schemaLocation and a matching target namespace.
The combined limit is 16 global attributes. Same-named attributes in
different namespaces remain distinct. The schema must bind the type
name in each library. A prefix defined only by the entry is unavailable.
This addition does not extend child wildcard projection or repeated choices.

## String alternatives in 0.57 development - 20 December 2026

Both sessions support [two ordered string tests](schema-rc-readiness/string-switch-cta/README.md)
on the first of two unqualified optional string attributes. Use a
single-quoted equality such as @switch = 't'. The first match selects
a restriction requiring one of two qualified string children. Each
branch retains the selector and can permit or prohibit the second
attribute. An absent or unmatched selector falls back to the base type.
Comparisons preserve case and whitespace. The selected element can be
the root or the sole child of a singleton wrapper.

## Qualified numeric alternatives in 0.57 development - 20 December 2026

Both sessions support a [qualified numeric selector](schema-rc-readiness/numeric-message-cta/README.md)
on a message with an optional integer attribute and a decimal sequence.
Use a prefixed attribute comparison such as @m:min=1. The selected
restriction requires at least one decimal and retains the base maximum
of one or unbounded. Both branches enforce the attribute enumeration
when present. A wrapper supports up to 16 messages with 16 decimal
values in total. Selection is independent for each message.

## Repeated child counts in 0.57 development - 20 December 2026

Both sessions support [even child counts](schema-rc-readiness/repeated-inner-count/README.md)
on the bounded inner series. Put maxOccurs="unbounded" on the required
sequence or its only reference. For a reference to inner, use one outer
assertion with test="count(inner) mod 2 = 0". The eq spelling also works.
The name must match the unqualified reference and the assertion default
namespace must be empty. A Saxon message is ignored.

The minimum remains one. Only two children satisfy parity within the
three-child capacity. Four children or more than 16 leaves return
Unsupported. The four-descendant assertion, when declared, applies to
each inner independently.

## Required local lax wildcard in 0.57 development - 19 December 2026

Both native sessions support a [required local lax wildcard](schema-rc-readiness/local-lax-tail/README.md)
in a named type without a target namespace. Declare two local xs:integer
elements and a final xs:any with namespace set to ##local and
processContents set to lax. Omit occurrence attributes on all three.
Use direct global declarations with built-in decimal or integer types
for numeric wildcard children.

A global type matching a local name must be integer or derived from it.
A broader decimal fails even when the value looks integral. Without a
global declaration, a repeated local name still requires an integer.
Unrelated undeclared children must be unqualified text-only leaves.
Wildcard instance type overrides remain unsupported.

## Scalar keys and references in 0.57 development - 19 December 2026

Both native sessions support [scalar keys and references](schema-rc-readiness/scalar-references/README.md)
on a root with a repeated choice of two qualified local decimals or an
ordered sequence of two repeated unqualified strings. Use one xs:key,
optionally followed by one xs:keyref. Select distinct particles by name
or descendant path, with a single field of "." on each. References may
precede their keys or repeat. Decimal values compare numerically and
strings compare ordinally. Each particle has a required minimum of one
in the sequence. The choice requires at least one selection. Both models
share a limit of 16 children per root. Exceeding capacity gives Unsupported.
A missing key or duplicate key within capacity gives Invalid.

## Sibling wildcard exclusions in 0.57 development - 19 December 2026

Both native sessions support [a sibling-excluding skip wildcard](schema-rc-readiness/sibling-wildcards/README.md)
in a named complex type in a schema without a target namespace. Declare
three singleton xs:string particles, then xs:any with processContents
set to skip and notQName set to ##definedSibling. The wildcard maximum
can be 1 through 16 or unbounded. Assessment accepts up to 16 children
in total, including the declared elements.

In xs:sequence, require each declared child once in order, followed by
at least one wildcard child. In xs:all, set minOccurs to zero on all
four particles. The wildcard may match anywhere. A substitution head
and its eligible members share one slot. Their expanded names remain
excluded after the slot is filled. Skipped children are text-only leaves
without application attributes. Exceeding representation limits returns
Unsupported.

## Singleton lax wildcards and typed choice groups in 0.57 development - 19 December 2026

Both native sessions support a [singleton lax wildcard](schema-rc-readiness/lax-imported-choice/README.md)
in a schema with a target namespace. Use a sequence on the sole global
element with an anonymous complex type.
Omit the wildcard namespace or use ##any. Supply exactly one child.
Known global names trigger declaration checks even below undeclared
children. The existing dynamic limits apply, including four levels
counting the root. Exceeding capacity returns Unsupported.

A schema with a target namespace can use a required reference to a
choice group with two required local alternatives typed as xs:int,
xs:date, xs:boolean or xs:string. The entry may use a named or anonymous
type. For imports, provide the entry and one library in the closed
catalog and use unqualified local elements in both. The library may
also contain a named owner and global element. Declare prefixes in
the document using them. The namespace name is matched literally.
The schema location is resolved against the entry URI.

## Wildcard namespaces and duration keys in 0.57 development - 19 December 2026

Both native sessions support [simple relative namespace names](schema-rc-readiness/wildcard-duration-identity/README.md)
on an empty type with a skip attribute wildcard, no declared uses and no
name exclusions. Use up to eight positive namespace tokens of at most
256 characters each. A new relative token begins with an ASCII letter,
followed by ASCII letters, digits, hyphens, underscores or periods.
The list can also contain absolute names. Matching is case-sensitive
and leaves relative names unchanged.

A standalone schema without a target namespace can declare a sequence
of one required xs:dayTimeDuration and an unbounded series of the same
type under a different local name. The series minimum is zero or one.
A key selecting the first element and keyref selecting the series must
use direct names and self fields. The pair can also omit both constraints.
Typed comparisons preserve fractional seconds. A mismatch is Invalid.
More than 16 scalar children in total is Unsupported.

## Fixed integer attributes in 0.57 development - 19 December 2026

Both native sessions accept a [single choice branch](schema-rc-readiness/fixed-integer-attribute-group/README.md)
with a named empty type and three optional unqualified local attributes.
One has a fixed xs:int value and two are unconstrained xs:string uses.
A closed catalog may supply this group through a self-only redefine of
a single group from a schema without a target namespace.

Omitting the integer adds the fixed value to typed readback and exported
XML. An equivalent spelling such as +037 for 37 retains its spelling.
A different integer or a qualified attribute of the same local name
makes the instance invalid.

## Nested typed choices in 0.57 development - 19 December 2026

Both native sessions support [a named choice with two inner choices](schema-rc-readiness/nested-typed-choice/README.md).
The schema must have a target namespace, one named group and one global
element whose anonymous type contains one required group reference.
Use up to 16 distinct unqualified local elements across both nonempty
inner choices. Each element must declare xs:date, xs:boolean, xs:int or
xs:string. Each inner choice and member has occurrence bounds of one.

Supply exactly one child from either inner choice. A date alone can pass.
A boolean followed by an integer fails even when both values are valid.
Consumers that previously received Unsupported for these schemas can now
receive valid or invalid assessment outcomes.

## Repeated named choices in 0.57 development - 19 December 2026

Both native sessions support [a repeated named xs:choice](schema-rc-readiness/repeated-named-choice/README.md)
as the sole content of an anonymous global element type. The schema
must have one global element, one group, a target namespace and qualified
local elements. Use two distinct local alternatives with implicit types,
each occurring once per selection. Set a positive reference minimum and
a maximum from 2 through 16. The minimum cannot exceed the maximum.

Each child selects either alternative independently. For a reference
allowing two to four children, a sequence of a, b, a is valid and a single
a is invalid. The existing terminal limits on attributes and descendants
still apply.

## Named all groups in 0.57 development - 19 December 2026

Both native sessions support [a named xs:all group](schema-rc-readiness/named-all-group/README.md)
as the sole content of an anonymous global element type in a schema with
a target namespace and qualified local elements. The reference occurs
exactly once. Supply each of the 1 to 16 distinct required local elements
once in any order. Members must have implicit types. Missing, duplicate
and unexpected children fail assessment. A second bare global element
is permitted. Repeated choice groups remain outside this profile.

## Optional local attribute types in 0.57 development - 19 December 2026

Both sessions now accept [one optional local attribute](schema-rc-readiness/local-implicit-string-attribute/README.md)
without a type on a standalone named complex type extending xs:string.
The schema must contain one global element and that type, with no target
namespace. The attribute must be unqualified and have no value constraint
or inheritable setting. Supplied text retains spaces and an absent attribute
stays absent. Consumers that handled Unsupported for this shape should
also handle valid and invalid assessments.

## Optional string keys in 0.57 development - 19 December 2026

Both sessions support [optional string attribute keys](schema-rc-readiness/attribute-key-references/README.md)
on repeated unqualified empty owners. A missing key field fails validation.
A missing unique field supplies no target for a reference. An omitted fixed
reference attribute is readable on its owner and must match a key. The
new shapes exclude nillable elements, defaults and substitution members.

## Anonymous qualified table selectors in 0.57 development - 19 December 2026

Both sessions support [a bounded anonymous table](schema-rc-readiness/anonymous-table-selector/README.md)
with a repeated qualified owner, a repeated qualified string row and
one optional unqualified string attribute. With local XPath defaults,
an xs:unique selector such as `.//owner` selects no qualified owners.
The field must be a prefixed child name in a different namespace for
this extension. Duplicate row strings therefore pass. Missing required
rows still fail. The limits are 16 owners and 16 total rows.

## Unprefixed table selectors in 0.57 development - 19 December 2026

For the [named qualified string table](schema-rc-readiness/unprefixed-table-selector/README.md)
with no explicit xpathDefaultNamespace, use `.//t:owner` to enforce
uniqueness of `t:row` values across qualified owners in the namespace
bound to t. The xs:unique selector `.//owner` matches no qualified
owners even if the schema declares a default XML namespace. Duplicate
values then pass the uniqueness check. Missing required rows and
incorrectly qualified elements still fail content validation.

## Qualified row field paths in 0.57 development - 19 December 2026

For the [bounded qualified table](schema-rc-readiness/qualified-row-field-paths/README.md)
with selector `.//t:owner`, use the following additional fields when
`t` denotes the table namespace and `row` is the only child declaration.

| Constraint | Additional fields |
| --- | --- |
| xs:unique | `*`, `t:*` |
| xs:key | `t:*`, `child::t:row`, `.//t:row` |

Both sessions require one string row per owner. The field cannot select
multiple rows, even if their values differ. Foreign or unbound wildcard
prefixes remain unsupported. The limits remain 16 owners and 16 total rows.

## Qualified row wildcard keys in 0.57 development - 18 December 2026

Both native sessions support [a wildcard key field](schema-rc-readiness/qualified-row-wildcard-key/README.md)
directly or through a closed catalog. Use an inline root sequence with
an unbounded reference to a global owner in the target namespace.
Its named complex type must have one required qualified local xs:string
row with unbounded maximum and one optional unqualified string attribute.
Place this constraint after the root's inline complex type.

```xml
<xs:key xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:t="urn:table" name="values">
  <xs:selector xpath=".//t:owner"/>
  <xs:field xpath="*"/>
</xs:key>
```

Each owner must supply exactly one row. Two owners with equal row strings
violate the key even when their attributes differ. Whitespace matters.
The limits are 16 owners and 16 total rows per table.

## Optional string attribute uniqueness in 0.57 development - 18 December 2026

Both native sessions support [optional attribute uniqueness](schema-rc-readiness/optional-string-attribute-unique/README.md)
directly or through a closed catalog. In a schema without a target namespace,
use a root with an inline sequence containing only an unbounded reference
to a global uid element. Give uid an anonymous empty complex type with
one optional local xs:string attribute named val. Place this constraint
after the root's inline complex type.

```xml
<xs:unique xmlns:xs="http://www.w3.org/2001/XMLSchema" name="values">
  <xs:selector xpath=".//uid"/>
  <xs:field xpath="@val"/>
</xs:unique>
```

Multiple uid elements can omit val. Two explicit empty strings are
duplicates. Whitespace and case matter. The 16-element limit includes
elements without val. The corresponding xs:key requires val on every uid.

## String uniqueness in 0.57 development - 18 December 2026

Both native sessions support [string uniqueness](schema-rc-readiness/string-self-unique/README.md)
directly or through a closed catalog. In a schema without a target namespace,
use a root with an inline sequence containing only an unbounded reference
to a global xs:string element named uid. Place this constraint after the
root's inline complex type.

```xml
<xs:unique xmlns:xs="http://www.w3.org/2001/XMLSchema" name="values">
  <xs:selector xpath=".//uid"/>
  <xs:field xpath="."/>
</xs:unique>
```

Two empty values are duplicates. The strings `1` and `1.0` are distinct.
Whitespace and case are significant. Nillable declarations and default
or fixed values remain outside this extension.

## Nested required sequences in 0.57 development - 18 December 2026

Both native sessions accept [nested required sequences](schema-rc-readiness/nested-required-sequences/README.md)
directly or through a closed catalog. Use one global element and one
named complex type without a target namespace. Omit occurrence attributes
on every group and element. Up to three sequence levels, counting the
outer sequence, may contain up to 16 distinct local elements with
implicit types. Existing terminal content limits apply.

Supply each child exactly once in declaration order. A missing child,
a duplicate or a swap across group boundaries yields Invalid.

## Single-member all groups in 0.57 development - 18 December 2026

Both native sessions accept this [exact pair](schema-rc-readiness/singleton-all-count/README.md)
directly or through a closed catalog. The global root has a target
namespace and a named complex type containing only this group.

```xml
<xs:all xmlns:xs="http://www.w3.org/2001/XMLSchema">
  <xs:element name="item" type="xs:integer" minOccurs="2" maxOccurs="2"/>
</xs:all>
```

Supply two unqualified item children. A missing or extra item produces
Invalid at assessment. Both values are available in document order.

## Single-branch choices in 0.57 development - 18 December 2026

Both native sessions accept this [bounded choice](schema-rc-readiness/repeated-singleton-choice/README.md)
directly or through a closed schema catalog. Previously this shape returned
Unsupported at schema creation.

```xml
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
  <xs:element name="doc" type="Row"/>
  <xs:complexType name="Row">
    <xs:choice minOccurs="1" maxOccurs="2">
      <xs:element name="item"/>
    </xs:choice>
  </xs:complexType>
</xs:schema>
```

Supply one or two item children. Empty or text-only items are supported
and their values follow document order. Zero or three children, a wrong
name or a wrong namespace yield Invalid. Attributes or descendants on
an item remain Unsupported. Spell out both choice bounds and leave the
child type and occurrence bounds implicit. Use one global element and
one named type without a target namespace.

## Namespaced integer content in 0.57 development - 18 December 2026

Both native sessions accept this [bounded integer extension](schema-rc-readiness/namespaced-int-content/README.md)
directly or through a closed schema catalog. Previously this shape returned
Unsupported at schema creation.

```xml
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"
           targetNamespace="urn:example" xmlns:q="urn:example">
  <xs:element name="amount" type="q:Amount"/>
  <xs:complexType name="Amount">
    <xs:simpleContent>
      <xs:extension base="xs:int">
        <xs:attribute name="scale" type="xs:int"/>
      </xs:extension>
    </xs:simpleContent>
  </xs:complexType>
</xs:schema>
```

For example, `<amount xmlns="urn:example" scale="2">123</amount>` is valid.
The root belongs to the target namespace. Leave scale unqualified or
omit it. Both values must fit a signed 32-bit integer. Use one global
element and one named type, with no defaults or inline restrictions.

## Optional singleton sequences in 0.57 development - 18 December 2026

Both native sessions accept the following [bounded sequence](schema-rc-readiness/optional-singleton-sequence/README.md)
directly and through a closed catalog. Callers that previously received
Unsupported can now assess instances. An empty doc or one item is valid.
Two items or an unexpected child are invalid.

```xml
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
  <xs:element name="doc" type="Row"/>
  <xs:complexType name="Row">
    <xs:sequence minOccurs="0">
      <xs:element name="item"/>
    </xs:sequence>
  </xs:complexType>
</xs:schema>
```

Use one named type and one global element without a target namespace.
Leave the sequence maximum and child type and bounds implicit.
The existing bounded anyType restrictions still apply to item content.

## Simple content IDs in 0.57 development - 18 December 2026

Both native sessions accept an unqualified ID on simpleContent in the
[bounded string extension profile](schema-rc-readiness/simple-content-id/README.md).
Use one named type followed by its global element, with no target namespace.
Supply the schema directly or as the only catalog document. Adding even
an unused document leaves this form Unsupported.

```xml
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
  <xs:complexType name="Label">
    <xs:simpleContent id="label">
      <xs:extension base="xs:string"/>
    </xs:simpleContent>
  </xs:complexType>
  <xs:element name="root" type="Label"/>
</xs:schema>
```

A leading annotation is optional inside simpleContent. Malformed IDs and
collisions with its annotation ID return Invalid at schema creation.
Previously callers received Unsupported for the wrapper ID. The extension
must remain empty. Restrictions and version controls remain outside scope.

## Optional group attributes in 0.57 development - 17 December 2026

Both native sessions now accept a named group made entirely of optional
local attributes like the following member. The member must be unqualified
and have no type, child elements, default, fixed value or inheritable flag.

```xml
<xs:attributeGroup xmlns:xs="http://www.w3.org/2001/XMLSchema" name="Labels">
  <xs:attribute name="code"/>
</xs:attributeGroup>
```

A type can reference this group with `<xs:attributeGroup ref="Labels"/>`
in a no-namespace schema. Read a supplied value with `ReadAttribute` on
either document. Its original text is preserved. An absent optional
attribute produces no item. The same local omission written directly
on a named string extension still returns Unsupported.

If your code falls back on a schema refusal, handle successful compilation
and the subsequent instance result too. Groups are checked even when
unused. A later refusal can have a different reason. See the [admission
and compatibility decision](schema-rc-readiness/optional-group-attributes/README.md). Signed beta.12 is unchanged.

## Published package - 16 December 2026

Use [Bosak.Schema 0.56.0-beta.12](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.12) with .NET 10 and the verified Core 1.86.0 dependencies. Treat Unsupported as an inability to assess the input. Distinguish Invalid at schema compilation from Invalid at instance assessment. Dispose retained documents before reaching the configured session limit. Exhausted admission capacity raises InvalidOperationException. See the [XSLT comparison](schema-rc-readiness/xslt-beta12/README.md) for recovery and file-size controls. See the [package checks and scope](schema-rc-readiness/BETA12-PUBLICATION.md). The [price assessment](schema-rc-readiness/price-beta12/README.md) covers the required currency attribute, decimal amount and the XSLT total. Budget for [typed reads](schema-rc-readiness/price-profile/README.md) separately from assessment. The [stored container experiment](schema-rc-readiness/price-guard-experiment/README.md) measures local Runtime builds. The [issuer review](schema-rc-readiness/price-guard-experiment/issuer-review/README.md) ruled out the experimental changes. Published beta.12 uses the original dependencies. Earlier build numbers below identify development checkpoints.

For the [price consumer](schema-rc-readiness/price-consumer/README.md), assess the full input, read the decimal once and reuse it locally for the amount and total. Omit the separate currency read only when the caller needs neither the currency nor a decision based on it. A missing required currency still invalidates the document. Dispose the owner before the next admission. Use separate reads when both values are required. The [pair experiment](schema-rc-readiness/price-pair/README.md) is unavailable in beta.12. The [two-field benchmark](schema-rc-readiness/price-targets/README.md) measures warm batches on a local machine. The [sibling comparison](schema-rc-readiness/price-siblings/README.md) separates assessment from repeated reads on a live owner. The [read-order study](schema-rc-readiness/price-first-read/README.md) supports reusing a returned value within the same calculation. The [first-read breakdown](schema-rc-readiness/price-stages/README.md) applies to the two scalar fields in that example. The [local measurements](schema-rc-readiness/price-stage-time/README.md) cover the warmed price workload only. The [validation review](schema-rc-readiness/price-validation/README.md) gives no basis for bypassing checks on repeated reads. The [revocation cases](schema-rc-readiness/price-revocation/README.md) exercise a simulated internal issuer. The [final callback study](schema-rc-readiness/price-final-validation/README.md) explains the scope of the simulation. The [public advisor review](schema-rc-readiness/price-advisor-contract/README.md) explains the late withdrawal window for custom advisors. The [draft clarification](schema-rc-readiness/price-advisor-proposal/README.md) covers repeated evaluations within a single callback. The [list study](schema-rc-readiness/price-advisor-sequences/README.md) covers both data function spellings and distinguishes traversal from later authorization. The [Core decision](schema-rc-readiness/CORE-ADVISOR-ADOPTION-DECISION.md) explains the approved rule for advisor authors and callers. The [Core clarification](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7) is on main. The published package baseline is unchanged.

## Mixed text and extended attributes - 16 December 2026

The nested reference field can select a string attribute added by a declared extension or by an allowed `xsi:type` override. Only the attribute value supplies the reference. Text on the child remains separate, and an absent optional attribute creates no reference. Unbounded rows with a mixed leaf and a string key accept eight rows. The ninth returns Unsupported. [Results and limits](schema-rc-readiness/FOLLOWUP97-ADOPTION.md#local-qualification)

## Nested attribute selectors - 16 December 2026

A keyref selector such as `.//row/link` may select an optional string attribute such as `@target` on a required child. An absent attribute creates no reference. An empty attribute requires a matching empty key. A fourth row under maxOccurs 3 is Invalid. A seventeenth row under unbounded repetition is Unsupported. [Results and limits](schema-rc-readiness/FOLLOWUP96-ADOPTION.md#local-qualification)

## Repeated child fields - 16 December 2026

Unpublished .95 supports one or two optional string attributes on the admitted child-bearing identity rows. A child field may select one string element, including an empty string. Multiple selected elements or a selected element with empty complex content make the instance invalid. An attribute on that child does not supply the child element value. Repeated child groups exceeding 16 children across source rows return Unsupported. [Results and limits](schema-rc-readiness/FOLLOWUP95-ADOPTION.md#local-qualification)

## Named identity rows and substitution members - 16 December 2026

Unpublished .94 supports an unqualified reference row with a named empty complex type and one optional string attribute. A direct substitution member sharing that type can occupy the same sequence position. A selector for uid ignores uid2, even when uid2 substitutes for uid. An explicit selector for uid2 checks only those members. The paired unbounded particle accepts up to eight combined occurrences per assessment. [Results and limits](schema-rc-readiness/FOLLOWUP94-ADOPTION.md#local-qualification)

## Paired identity constraints - 16 December 2026

Unpublished .93 accepts keyref before or after a key or unique target on two supported global row declarations. The document must still follow the declared element sequence. Each particle has its own occurrence count and an assessment limit of eight rows. Exceeding a declared maximum of eight returns Invalid. A ninth row under an unbounded declaration returns Unsupported. [Results and limits](schema-rc-readiness/FOLLOWUP93-ADOPTION.md#local-qualification)

## Attribute keys on repeated simple content - 16 December 2026

Unpublished .92 accepts the bounded Id/id022 pattern for string or Name keys on repeated string-content rows. An absent reference is allowed. A present list must contain exactly one value matching a key in the same document. Forward references work. Duplicate keys fail after datatype normalization. Unbounded declarations retain a 16-row assessment limit. [Results and limits](schema-rc-readiness/FOLLOWUP92-ADOPTION.md#local-qualification)

## Interleaved groups and skip namespace unions - 16 December 2026

Unpublished .91 allows unrestricted lax interleave on both types in the supported all-group extension. For a repeated local sequence with an enumerated skip wildcard, an empty extension with a negative skip wildcard accepts the union of their namespaces. A reachable declared xs:int still rejects invalid integers. Skipped children must be text-only leaves and the sequence accepts at most 16 children per assessment. [Results and limits](schema-rc-readiness/FOLLOWUP91-ADOPTION.md#local-qualification)

## Inherited language and explicit open content - 16 December 2026

Unpublished .90 accepts the bounded de and fr chapter alternatives with an inheritable parent language. A declared local value overrides the parent for that chapter alone. A missing match selects the explicit xs:error default when present. For the admitted local sequence, mode="none" blocks the default suffix. An empty extension with mode="none" retains the explicit base interleave wildcard. The repeated chapter and open-content examples have a 16-child assessment limit. [Results and limits](schema-rc-readiness/FOLLOWUP90-ADOPTION.md#local-qualification)

## Temporal simple-content alternatives - 15 December 2026

Unpublished .89 supports literal @type comparisons for date, time and dateTime in the admitted unqualified schemas. The dateTime branch can require a zone by selecting xs:dateTimeStamp. An unmatched or absent selector allows text through the implicit anyType default. Nested fallback elements and xsi:type overrides remain unsupported. The repeated reference accepts a maximum of one, two or unbounded with a 16-element assessment limit. [Results and limits](schema-rc-readiness/FOLLOWUP89-ADOPTION.md#local-qualification)

## Strict date comparisons and open-content restrictions - 15 December 2026

Unpublished .88 accepts xs:date facets with `$value lt current-date()` or `$value gt current-date()`. Equality fails both tests. The supplied assessment instant determines the day and offset. Unzoned inputs use the implicit timezone. Reusing the session with another date can change validity. A supported closed restriction rejects former suffix elements. An empty element-only restriction accepts up to 16 wildcard children in the admitted namespaces and rejects non-whitespace text. [Results and limits](schema-rc-readiness/FOLLOWUP88-ADOPTION.md#local-qualification)

## Repeated string rows and catalog extension - 15 December 2026

Unpublished .86 accepts a repeated named row with an optional leading string element and a required string terminal. For a paired sequence, up to eight reference rows may precede up to eight global key rows. A ninth row in either group returns Unsupported. The closed catalog supports a single direct extension of a matching no-namespace original with one optional string child. General redefinition chains remain outside this profile. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP86-ADOPTION.md#local-qualification)

## Integer keys on qualified rows - 15 December 2026

Unpublished .85 accepts qualified rows with two unqualified integer attributes under a single qualified local owner. Each selected row must provide the key when declared. Integer keys 01 and 1 compare equal. A reference can be absent, but every supplied reference must match a key. An additional unique constraint may repeat the key field. A fourth row violates a declared maximum of three. With an unbounded maximum, a seventeenth row returns Unsupported. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP85-ADOPTION.md#local-qualification)

## String keys in either particle order - 15 December 2026

Unpublished .84 accepts either order of the key and reference particles in the schema. Documents must follow the declared sequence. String keys preserve whitespace and distinguish 1, 01 and 1.0. Missing or duplicate keys and unmatched references invalidate the document. The paired profile still requires an optional string attribute on each owner and permits a single required string child. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP84-ADOPTION.md#local-qualification)

## Mixed restrictions and derived all groups - 15 December 2026

Unpublished .83 accepts mixed text and wildcard children after an empty sequence restriction of a mixed named base. The aggregate string occupies one of 16 assessed values, leaving room for 15 wildcard children. For derived integer xs:all groups with a default lax suffix, required members must precede suffix elements. Inner and outer values share the 16-value limit. Exceeding either limit returns Unsupported. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP83-ADOPTION.md#local-qualification)

## Repeated sequences and derived suffix content - 15 December 2026

Unpublished .82 accepts an unqualified named base with a required repeating local anyType element and two optional singleton siblings. A restriction may keep just one occurrence of the first element. An extension of a closed base may add a distinct optional element. A lax suffix can accept elements from an explicit list of other namespaces after the declared sequence. Finite maxima still apply. More than 16 total children return Unsupported. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP82-ADOPTION.md#local-qualification)

## Attribute presence and integer casts - 15 December 2026

Unpublished .81 supports two optional unqualified boolean attributes on a named mixed type with no element particles. When both or neither are present the declared mixed type applies. A single attribute selects the corresponding restriction, even when its value is false. Ordered numeric alternatives can use `cast as xs:int` or `xs:int()` on paired anySimpleType attributes. Missing or uncastable operands leave the declared string type in effect. Invalid content in a selected branch fails validation. The repeated local tables retain a 16-entry assessment limit. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP81-ADOPTION.md#local-qualification)

## Assessment dates and attribute presence - 15 December 2026

Unpublished .80 supports `current-date() le @date` on a sequence with one required string child and an optional date attribute. The date comes from NativeSchemaAssessmentContext.CurrentDateTime with its supplied offset. ImplicitTimezoneOffsetMinutes applies to dates without a zone. Missing dates fail the comparison. A simple-content extension of xs:string or xs:anyAtomicType with one optional local string attribute can test `@attr`. An empty attribute counts as present. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP80-ADOPTION.md#local-qualification)

## Derived assertions and required skip wildcards - 15 December 2026

Unpublished .79 supports a derived rule that tests a flag and a zero or positive direct child count, with an alternate flag that accepts either count. An inline global owner may declare one required skip wildcard with a maximum of one or unbounded and an optional negated descendant name test. Namespace bindings apply to the test. The document may contain up to 64 elements across five levels. Application attributes on skipped descendants return Unsupported. Node-data reads retain the three-step path limit. XML export includes deeper leaves. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP79-ADOPTION.md#local-qualification)

## String and integer assertions - 15 December 2026

Unpublished .78 accepts literal equality on string(child) for a single xs:string declaration with at most one occurrence. It also supports starts-with on an unqualified local xs:string attribute without a default or fixed value. Prefix comparisons are case sensitive. Missing attributes supply an empty string. For a required xs:string child followed by a required xs:integer child, assertions can combine string and integer equality with the `and` and `or` operators. The existing 512-character expression limit applies. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP78-ADOPTION.md#local-qualification)

## Integer content and repeated type selection - 15 December 2026

Unpublished .77 supports a named xs:int extension with one optional local int attribute, including the supported inline assertion restriction, or a required global string attribute reference. A repeated local xs:anyType element can select three named int, decimal and string extensions with literal equality tests on a shared required string attribute and a final xs:error. Missing and unknown selectors are invalid. Declared maxima still apply. More than 16 occurrences of an unbounded particle return Unsupported. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP77-ADOPTION.md#local-qualification)

## Temporal and chapter defaults - 15 December 2026

Unpublished .76 accepts a final untested `xs:gYearMonth` alternative after the date, dateTime and time tests in the supported temporal union. Without it, the full union remains available. A single chapter reference owner can supply an inherited language selector. Inherited values do not create attributes. A physical selector must be allowed by the selected branch. The implicit chapter fallback accepts at most one undeclared leaf. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP76-ADOPTION.md#local-qualification)

## Cast namespaces and integer list assertions - 15 December 2026

Unpublished .75 accepts unprefixed `double` and `integer` targets in supported string cast assertions when the effective XPath default namespace is the XML Schema namespace. A facet can override the schema setting. Integer list restrictions can use `count($value) eq count(distinct-values($value))`. The list `2 02` fails because both spellings represent the same number. An empty list passes this assertion. The validator ignores the optional `saxon:message` attribute in `http://saxon.sf.net/` on this form. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP75-ADOPTION.md#local-qualification)

## Wildcard fields, string assertions and repeated interleave - 15 December 2026

Unpublished .74 accepts child wildcards such as `child::*` and `p:*` in a closed string table with one possible child name. String assertions can require `string-length($value) gt N` or combine a negated suffix with an inclusive upper length bound. A named sequence of required integers followed by optional dates can interleave local skip leaves under a total limit of 16 children. A declared particle still validates its value when eligible. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP74-ADOPTION.md#local-qualification)

## Composite keys and scoped references - 15 December 2026

Unpublished .72 accepts closed empty rows with two local string attributes when a key and keyref select the same fields in the same order. Both attributes must be present. Two local choice branches sharing a sequence of string extensions can use a required decimal key and optional decimal reference per row. Each branch occurrence owns its keys. Forward references work within that occurrence. The assessment limit is 16 rows across all owners. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP72-ADOPTION.md#local-qualification)

## String keys and wildcard reference fields - 15 December 2026

Unpublished .71 accepts a repeating singleton sequence or a repeating local element with plain string content and one optional unqualified string attribute. A self key supports forward and backward references. String comparisons preserve whitespace and case. A wildcard reference field in a closed string table must select at most one child per owner. The 16-value assessment limit remains. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP71-ADOPTION.md#local-qualification)

## Numeric alternatives on nested attribute records - 15 December 2026

Unpublished .70 supports bounded numeric selection for nested attribute records. A zero value can require empty content. A positive value below a fixed bound can require one or more children and restrict an optional attribute to a date. An absent or unmatched selector keeps the base type. The selector does not enforce the exact child count. The profile admits at most 16 parents and 16 children in total. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP70-ADOPTION.md#local-qualification)

## Conditional assertions on repeated integer records - 15 December 2026

Unpublished .69 accepts a no-namespace sequence of three-field positive integer records with a required string attribute. A single alternative may test one or two exact attribute values to select a named extension with a fourth field. Up to two conditional assertions can compare fields for equality. The shared document limit is 16 values. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP69-ADOPTION.md#local-qualification)

## Unconstrained simple content and floating alternatives - 15 December 2026

Unpublished .68 accepts unconstrained anySimpleType text and simple content extensions with one optional unqualified string attribute. A bounded local sequence can select named restrictions to float or double by exact equality on that attribute. Missing selectors, trailing spaces and case differences retain the fallback when no test matches. Direct value constraints and instance overrides remain outside this profile. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP68-ADOPTION.md#local-qualification)

## Inline alternatives on repeated records - 15 December 2026

Unpublished .67 accepts a no-namespace record sequence with a required string, optional repeated strings and a required gYear. One exact string attribute comparison can select an inline extension adding one to three required strings. Case and trailing spaces matter. A missing selector keeps the declared type. Unbounded declarations retain a 16-value document limit. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP67-ADOPTION.md#local-qualification)

## Default suffixes on nested integer groups - 15 December 2026

Unpublished .66 admits required nested integer groups with a closed parent or an unrestricted lax suffix. A named sequence keeps its explicit strict suffix. A named all group accepts members in either order and can admit trailing text-only wildcard elements after all required members. The shared limit is 16 values. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP66-ADOPTION.md#local-qualification)

## Suffix inheritance and nested open content - 15 December 2026

Unpublished .65 accepts a disjoint lax suffix after a bounded extension of a sequence with a required repeating first child. A nested all extension can use unrestricted lax suffixes on both types. An enclosing default interleave can use one simple relative namespace name when its sole child has an explicit strict integer sequence suffix. Existing assessment limits apply. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP65-ADOPTION.md#local-qualification)

## Recursive groups, temporal assertions and interleave - 15 December 2026

Unpublished .64 accepts a direct recursive model group with a required string head and decimal attribute, digit prefixes on the typed year of a date or dateTime union, and disjoint lax interleave on an inline all group. Named anyType members can occur up to twice according to their declarations. The open group retains its 16-child assessment limit. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP64-ADOPTION.md#local-qualification)

## Integer comparisons, date attributes and Boolean alternatives - 15 December 2026

Unpublished .63 admits a direct global date attribute replacement in a closed catalog. The matching required reference still rejects missing attributes. A Boolean attribute cast may select a positiveInteger extension with an integer assertion. Missing, malformed or false operands select the error fallback. Versioning controls remain case-sensitive. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP63-ADOPTION.md#local-qualification)

## Date overrides, string assertions and float alternatives - 15 December 2026

Unpublished .62 supports a single asserted date restriction in a direct same-namespace override. Supply both documents in the closed catalog. A fixed date comparison may use an explicit date constructor around `$value`. Active `current-date()` expressions remain unsupported. Paired float alternatives use the declared fallback for missing operands, invalid conversions or NaN. Capacity failures still report Unsupported. Signed beta.11 remains the publication baseline. [Results and limits](schema-rc-readiness/FOLLOWUP62.md)

## Previous .61 regression review - 15 December 2026

Signed beta.11 remains the published baseline. Local .61 has the same public signatures and matches 43 of 43 retained cases, compared with ten on signed beta.11. Both local sessions return Unsupported for 33 of 37 new cases. Consumers should handle this outcome separately from an invalid instance. [Sample and release review](schema-rc-readiness/FOLLOWUP61.md)

## Mixed content and XML group overrides - 15 December 2026

Local .60 supports bounded mixed choices and element sequences in a catalog with a shared XML attribute library and a direct group override. Supply all three documents and resolve both import locations to the same catalog key. The replacement controls the XML attributes allowed on each owner. Mixed text and implicit anySimpleType attributes expose untypedAtomic values. This route admits up to six element levels, 64 elements, 16 attributes per owner, 64 total attributes and 16 value-bearing elements, subject to the configured session limits. [Scope and evidence](schema-rc-readiness/MIXED-GROUP-ADOPTION.md)

## Recursive ID group overrides - 15 December 2026

Local .59 accepts a no-namespace recursive sequence with a required string head, a required decimal attribute and an ID group with a lax foreign wildcard. The group may replace an empty original group. Read xml:space at its original owner path. IDs remain unique across the document. At most three recursive owner levels are supported. [Scope and evidence](schema-rc-readiness/RECURSIVE-ID-ADOPTION.md)

## Imported fields on scalar overrides - 15 December 2026

Local .58 accepts a named scalar sequence replacement with one optional terminal element reference and an attribute reference to the same closed import. Supply all three documents. Use the foreign namespace when reading the imported attribute. Its nonNegativeInteger constraint and the original element order still apply. [Scope and evidence](schema-rc-readiness/IMPORTED-OVERRIDE-ADOPTION.md)

## Identity constraints on repeated rows - 15 December 2026

Local .57 supports a repeated two-branch choice with optional string fields and a qualified two-row sequence with integer attribute keys and a nested keyref. Each profile allows up to sixteen rows and sixteen leaf elements in total. Absent reference fields do not participate. An empty string is a present value. A populated nested reference cannot resolve a key on an ancestor. [Scope and evidence](schema-rc-readiness/REPEATED-IDENTITY-ADOPTION.md)

## XML attribute defaults in composed schemas - 15 December 2026

Local .56 admits xml:lang on a mixed root with a scoped lax XML default group and on an empty type redefined under that group. A replacement under override retains the target defaults. Undeclared xml:lang values are untypedAtomic and accessible on their original owners. The profile does not expand support for xml:space, xml:id or xml:base. [Scope and evidence](schema-rc-readiness/XML-DEFAULT-ADOPTION.md)

## Versioning metadata on assertion facets - 15 December 2026

Local .55 ignores unknown versioning attributes on xs:assertion facets. A misspelled vc:minversion leaves the facet active. Use vc:minVersion to set a lower bound. Nonempty type and facet availability lists on retained facets remain unsupported. [Scope and evidence](schema-rc-readiness/ASSERTION-METADATA-ADOPTION.md)

## Scalar keys and duration references - 15 December 2026

Local .54 supports self keys on isolated global string elements and a single yearMonthDuration target followed by repeated references. Reference scope is the assessed subtree. The duration sequence admits sixteen actual values including the target. [Scope and evidence](schema-rc-readiness/SELF-REFERENCE-ADOPTION.md)

## Date assertion facets - 15 December 2026

Local .53 evaluates bounded date comparisons against literal dates using the implicit timezone supplied to each assessment. A failing assertion rejects the current union member and permits later members to match. The supported grammar includes date castability and a limited constructor error case. [Scope and evidence](schema-rc-readiness/DATE-ASSERTION-ADOPTION.md)

## Built-in date overrides - 15 December 2026

Local .52 accepts a single global element replacement typed as xs:date in a closed catalog. The supported targets include an element-only chameleon schema with bare string siblings and a same-namespace target with an empty override returning to the sole entry directive. Other cycles remain unsupported. [Scope and evidence](schema-rc-readiness/DATE-OVERRIDE-ADOPTION.md)

## Unbounded sequence assessment - 15 December 2026

Local .51 accepts the repeated flat records and optional temporal union sequences described in the linked review. Capacity applies to actual occurrences. For open035 up to three five-field records fit. The temporal union particles share sixteen values. Exceeding capacity returns Unsupported. [Scope and evidence](schema-rc-readiness/SEQUENCE-BUDGET-ADOPTION.md)

## Standalone catalog defaults - 15 December 2026

With local .50, a standalone catalog entry may reference a default attribute group in its own target namespace, including a schema with no target namespace. Both sessions respect defaultAttributesApply on each type. Existing composition limits remain. [Scope and evidence](schema-rc-readiness/LOCAL-DEFAULT-ADOPTION.md)

## Schema delivery review - 15 December 2026

Local package `0.56.0-beta.11.49` retains the signed beta.11 API. For open201 and open202, direct schema input matches all three cases. Closed catalogs currently return Unsupported during assembly. [Delivery review](schema-rc-readiness/DELIVERY49.md)

## Mixed lax sequences and nested alternatives - 15 December 2026

A named mixed type with an optional lax wildcard can supply the base for direct extensions with one to three required scalar children. Attribute equality can select the extension independently for each repeated local element. Up to four wildcard children can precede the required sequence. Once that sequence starts, extra children fail assessment. Repeated owners share the document budget of 16 typed values. [Scope and evidence](schema-rc-readiness/S3-12V09-ADOPTION.md)

## Integer constructor alternatives - 14 December 2026

For a repeated unqualified local element with a named string-content base, two optional unqualified `xs:anySimpleType` attributes can drive `xs:int` comparisons. Greater-than followed by equality selects direct enumeration restrictions. Missing, malformed, decimal-looking or out-of-range operands leave the declared base in effect. The native limit is sixteen occurrences even for an unbounded declaration. A seventeenth occurrence on that route returns Unsupported. [Scope and evidence](schema-rc-readiness/S3-12V07-ADOPTION.md)

## Finite local type alternatives - 14 December 2026

A single unqualified local element in an inline root sequence can repeat up to sixteen times with a named mixed base and optional unqualified `type` attribute of `xs:anySimpleType`. One to four lexical equality tests select direct string, integer or integer-first union restrictions. The first matching test wins for each occurrence. The explicit final default uses the mixed base. Unbounded repetition and instance type overrides on this table remain Unsupported. [Scope and evidence](schema-rc-readiness/S3-12V01-ADOPTION.md)

## Named sequence skip interleave - 14 December 2026

A named sequence without a target namespace can use explicit or default skip interleave with one to sixteen distinct string particles, each required or optional with maximum one. Use a disjoint wildcard namespace or `notQName="##definedSibling"`. A head and its eligible substitution members share one position. Unrelated text leaves can appear between particles. Nested skipped elements remain Unsupported. [Scope and evidence](schema-rc-readiness/WILD074-SIBLING-ADOPTION.md)

## Required attribute comparison - 14 December 2026

For an inline empty sequence with one required and one optional unqualified implicit attribute, a single assertion such as `@x > 300` can test the required attribute. A value of 300, NaN or an unconvertible value fails assessment. The optional attribute cannot be the comparison operand. Thresholds accept one to six ASCII digits. The 256-character conversion limit remains in force. [Scope and evidence](schema-rc-readiness/VC008-COMPARISON-ADOPTION.md)

## Empty version-availability lists - 14 December 2026

Empty `vc:typeAvailable` and `vc:facetAvailable` lists retain their owner. Empty `vc:typeUnavailable` and `vc:facetUnavailable` lists exclude the owner and its descendants. XML whitespace-only lists count as empty. [Scope and evidence](schema-rc-readiness/VC008-EMPTY-AVAILABILITY-ADOPTION.md)

## Recursive named extension assertions - 14 December 2026

The bounded recursive sequence supports assertion-only and empty named extensions. Each owner evaluates its inherited or local count over its own subtree. The derived type retains its original base and return particle. [Scope and evidence](schema-rc-readiness/D4-3-15II12-RECURSIVE-ASSERTION-ADOPTION.md)

## Distinct named recursive targets - 14 December 2026

The bounded entry sequence can use distinct named targets on its optional particles. Each target keeps its own governing type and optional return particle. All occurrences share the existing traversal limit. [Scope and evidence](schema-rc-readiness/D4-3-15II12-DISTINCT-CYCLE-ADOPTION.md)

## Ordered recursive particles with a shared target - 14 December 2026

The entry type in the bounded cycle can declare up to three distinct optional local recursive particles targeting the same named type. Each particle keeps its original declaration, order and occurrence maximum. [Scope and evidence](schema-rc-readiness/D4-3-15II12-ORDERED-CYCLE-ADOPTION.md)

## Optional unbounded edges in a named cycle - 14 December 2026

The bounded two-type cycle accepts an unbounded maximum on either optional edge. A finite edge retains its per-owner maximum, and all edges continue to share the 16-element assessment limit. [Scope and evidence](schema-rc-readiness/D4-3-15II12-UNBOUNDED-CYCLE-ADOPTION.md)

## Finite repeated edges in a named cycle - 14 December 2026

Each optional cycle edge can have a maximum of one or two. Its original maximum applies independently to each owner, and all branches share one 16-element assessment limit including the root. [Scope and evidence](schema-rc-readiness/D4-3-15II12-FINITE-REPEATED-CYCLE-ADOPTION.md)

## Optional singleton cycle between two named types - 14 December 2026

Within the bounded unqualified schema, each of two named types can declare one optional singleton local element of the other type. Assessment uses the original types and local declarations and admits up to sixteen elements, including the root. [Scope and evidence](schema-rc-readiness/D4-3-15II12-MUTUAL-SINGLETON-CYCLE-ADOPTION.md)

## Descendant count inherited from a named base - 14 December 2026

An empty named extension of the bounded finite base retains its original descendant assertion and namespace context. Each derived owner evaluates the assertion against its own subtree. [Scope and evidence](schema-rc-readiness/D4-3-15II12-INHERITED-COUNT-ADOPTION.md)

## Descendant count introduced by a named extension - 14 December 2026

The bounded named extension can introduce one owner-local descendant-count assertion over its inherited finite string particle. Each derived owner evaluates its own subtree, with the original base type and inherited particle retained. [Scope and evidence](schema-rc-readiness/D4-3-15II12-EXTENSION-COUNT-ADOPTION.md)

## Descendant assertion scope on a finite nested owner - 14 December 2026

On the bounded inline local sequence owner, each occurrence evaluates its own descendant assertion. Matching elements in the surrounding sequence or under another owner do not contribute. The absolute and relative forms both use the same owner-local subtree. [Scope and evidence](schema-rc-readiness/D4-3-15II12-NESTED-OWNER-SCOPE-ADOPTION.md)

## Owner-local descendant count on a finite nested sequence - 14 December 2026

The bounded inline root supports `count(//n) eq 1` and `count(.//n) eq 1` for its declared nested string leaf. The assertion default namespace binds the leaf's expanded name. Zero or multiple matches are Invalid. [Scope and evidence](schema-rc-readiness/D4-3-15II12-DESCENDANT-COUNT-ADOPTION.md)

## Named skip-to-lax suffix restriction - 14 December 2026

The bounded named restriction keeps one required occurrence of the base's leading element, removes its optional tail, and strengthens the allowed suffix from skip to lax. The derived type retains its original named base. [Scope and evidence](schema-rc-readiness/OPEN024-SUFFIX-RESTRICTION-ADOPTION.md)

## Unbounded leading particle on a named skip suffix base - 14 December 2026

The bounded named skip suffix owner can have one required unbounded leading anyType particle followed by optional singleton particles. The 16-child assessment capacity applies across leading occurrences, the optional tail and the suffix. [Scope and evidence](schema-rc-readiness/OPEN024-UNBOUNDED-NAMED-SKIP-SUFFIX-ADOPTION.md)

## Explicit skip suffix on a finite named sequence - 13 December 2026

The bounded finite named owner accepts an explicit skip suffix. A matching text-only suffix leaf receives no governing declaration, even when its expanded name matches a global element. The suffix namespace constraint and required particle prefix still apply. [Scope and evidence](schema-rc-readiness/OPEN024-FINITE-NAMED-SKIP-SUFFIX-ADOPTION.md)

## Explicit lax suffix on a finite named sequence - 13 December 2026

A bounded named owner can declare a lax suffix after a finite sequence of disjoint local required or optional singleton anyType elements. The global element retains its named type, and its suffix uses the existing lax wildcard rules. [Scope and evidence](schema-rc-readiness/OPEN024-FINITE-NAMED-LAX-SUFFIX-ADOPTION.md)

## Source-default lax interleave on a named empty child - 13 December 2026

On the bounded inline sequence, an omitted mode defaults to interleave. An omitted or false `appliesToEmpty` keeps the named empty child closed while the outer owner inherits the wildcard. The required child retains its declaration and governing type. [Scope and evidence](schema-rc-readiness/S3-4-1II02-DEFAULT-INTERLEAVE-ADOPTION.md)

## Explicit lax interleave overlap - 13 December 2026

When the wildcard also admits the required local expanded name, its first occurrence uses the local declaration and named empty type. Later same-name elements use the wildcard and its existing lax assessment rules. [Scope and evidence](schema-rc-readiness/S3-4-1II02-INTERLEAVE-OVERLAP-ADOPTION.md)

## Explicit lax interleave around a named empty child - 13 December 2026

On the bounded inline owner, foreign elements admitted by the disjoint lax wildcard can appear before or after a required local element of a named empty type. The required element retains its declaration and governing type. Missing, duplicate or nonempty required elements are Invalid. Ordinary attributes on the closed child retain the existing Unsupported classification. [Scope and evidence](schema-rc-readiness/S3-4-1II02-EXPLICIT-INTERLEAVE-ADOPTION.md)

## Exact QName exclusion for named lax interleave - 13 December 2026

A qualified named empty lax interleave type can declare one explicit QName in `notQName`. The expanded name is excluded even when a global declaration exists. The same local name in another namespace remains eligible for lax lookup. [Scope and evidence](schema-rc-readiness/S3-4-1II04-OPEN-QNAME-ADOPTION.md)

## Equivalent type tables at a strict wildcard overlap - 13 December 2026

Within the qualified strict local wildcard shape, the two ordered lexical type tables must select equivalent named restrictions and the same default at the overlapping local and global positions. Same-name positions retain distinct original declarations. [Scope and evidence](schema-rc-readiness/WILD082-ALTERNATIVE-TABLE-ADOPTION.md)

## Typed global strict wildcard dispatch - 13 December 2026

A qualified typed prefix followed by a strict `##local` wildcard can assess the same-name global declaration with the prefix type or its admitted direct restriction. The suffix validates its own attributes and content assertions. [Scope and evidence](schema-rc-readiness/WILD082-TYPED-GLOBAL-ADOPTION.md)

## Typed prefix of a strict local wildcard - 13 December 2026

A named strict `##local` sequence can assess a required local prefix with the qualified named string simple-content type and optional unqualified integer attribute. The suffix resolves its own global declaration. [Scope and evidence](schema-rc-readiness/WILD082-TYPED-PREFIX-ADOPTION.md)

## Strict local wildcard lookup - 13 December 2026

A named strict singleton wildcard sequence accepts `##local` and resolves the matching no-namespace global declaration. A same-name prefix remains a distinct local declaration. An undeclared wildcard match or foreign namespace is Invalid. [Scope and evidence](schema-rc-readiness/WILD082-STRICT-LOCAL-ADOPTION.md)

## Shared chapter budget on unbounded references - 13 December 2026

Either or both required references in the qualified chapter graph can be unbounded. Assessment applies the 16-chapter budget across all parts. The original source minima still require one part and one chapter per part. [Scope and evidence](schema-rc-readiness/CTA0013-UNBOUNDED-ADOPTION.md)

## Inherited chapter alternatives on finite references - 13 December 2026

A non-inheritable intervening attribute leaves an ancestor's inheritable value available to a chapter selector. A nearer inheritable attribute overrides the same expanded name. A physical chapter attribute takes precedence over inherited context. [Scope and evidence](schema-rc-readiness/CTA0013-INHERITANCE-ADOPTION.md)

## Inline chapter alternatives on finite references - 13 December 2026

A physical chapter selector can select the German or French inline type within the bounded `cta0013` graph. An absent or unmatched selector reaches `xs:error` and returns Invalid. Assessment retains the original local declarations of the selected type. [Scope and evidence](schema-rc-readiness/CTA0013-INLINE-ALTERNATIVE-ADOPTION.md)

## Unbounded temporal event reference - 13 December 2026

Native assessment supports the original unbounded event reference in the qualified three-declaration temporal graph. The original maximum remains unbounded in the schema. An otherwise valid seventeenth event returns Unsupported. [Scope and evidence](schema-rc-readiness/CTA0015-UNBOUNDED-ADOPTION.md)

## Inherited temporal alternatives on finite references - 12 December 2026

The finite `cta0015` profile uses the nearest present inheritable attribute for temporal branch selection. Missing or non-inheritable intervening uses preserve an earlier value. Selection does not insert attributes into the instance. [Scope and evidence](schema-rc-readiness/CTA0015-INHERITANCE-ADOPTION.md)

## Implicit attribute types on temporal reference owners - 12 December 2026

A single optional local attribute on each qualified finite temporal reference owner can omit its type. Assessment keeps the original declaration, assigns canonical `xs:anySimpleType`, and preserves untyped lexical values and attribute absence. [Scope and evidence](schema-rc-readiness/CTA0015-IMPLICIT-ATTRIBUTE-ADOPTION.md)

## Unbounded named anyType restriction - 12 December 2026

Native assessment supports the unbounded form of the qualified sole local anyType particle in a named restriction. It applies the existing 16-occurrence limit and dynamic lax value and input ceilings. Undeclared nested payload still requires projection. [Scope and evidence](schema-rc-readiness/D4-3-15V10-UNBOUNDED-ADOPTION.md)

## Finite named restriction and inherited assertions - 12 December 2026

Native assessment supports a finite named restriction over one local anyType particle and one optional unqualified string attribute. The bounded profile applies inherited and derived assertions on the original assessed element. [Scope and evidence](schema-rc-readiness/D4-3-15V10-FINITE-ADOPTION.md)

## Bounded inner-owner assertions - 12 December 2026

The local candidate admits the two `assert005` expression forms on the qualified nested owner. Descendant count and preceding order are evaluated independently within each assessed element. The existing declaration, attribute and repetition limits still apply. [Scope and evidence](schema-rc-readiness/ASSERT005-ASSERTION-ADOPTION.md)

## Implicit inner attributes and bounded outer repetition - 12 December 2026

The local candidate admits the required and optional implicit attributes on the bounded nested-sequence owner. A sole required outer reference can repeat up to three times, with at most 16 leaf values in total. The bound can be specified on the original reference or on its singleton sequence. [Scope and evidence](schema-rc-readiness/ASSERT005-INNER-ATTRIBUTES-OUTER-ADOPTION.md)

## Finite singleton inner sequence - 12 December 2026

The local candidate admits explicit finite occurrence bounds on a nested inline sequence containing one required local anyType particle. Each owner counts its occurrences independently. The existing nested assessment keeps the original declaration and document order. [Scope and evidence](schema-rc-readiness/ASSERT005-INNER-SEQUENCE-ADOPTION.md)

## Inline date restriction and assertion - 12 December 2026

The local candidate admits a global inline restriction of a named singleton date sequence and a sole required repeated reference to that owner under the existing nested budgets. The optional date castability assertion uses the string value of its own element. Descendant date values and the original declaration paths remain available through both assessment facades. [Scope and evidence](schema-rc-readiness/ASSERT016-ADOPTION.md)

## Bounded empty-owner attribute assertion - 12 December 2026

The local candidate admits one required and one optional implicit attribute on a sole inline empty-sequence owner. Its bounded assertion casts the original required attribute to an integer and compares the quotient against a positive literal. False results, invalid casts and division by zero return Invalid. The integer parser's capacity refusals return Unsupported. [Scope and evidence](schema-rc-readiness/ASSERT012-ADOPTION.md)

## Inline date simple content - 12 December 2026

The local candidate admits one implicit optional unqualified attribute on a sole inline root extending built-in `xs:date`. The original attribute declaration uses `xs:anySimpleType` and its value is preserved as `xs:untypedAtomic`. The bounded document lax suffix leaves this simple-content owner closed to child elements on direct and closed-catalog routes. [Scope and evidence](schema-rc-readiness/OPEN016-ADOPTION.md)

## Document-default lax interleave - 12 December 2026

The local candidate admits a source-document lax interleave default for a sole inline root on the existing bounded sequence route. An omitted default mode means interleave. An explicit open-content declaration takes precedence. Declared particles retain their order while admitted wildcard children can appear before, between or after them. [Scope and evidence](schema-rc-readiness/OPEN006-ADOPTION.md)

## Inline all-group lax suffix - 12 December 2026

The local candidate admits an explicit or document-default lax suffix on a sole inline root with a bounded `all` group of local anyType leaves. Group members may be optional or repeat twice, including at nonadjacent positions. A declared member cannot follow the start of the suffix. An explicit suffix takes precedence over the source document default on direct and closed-catalog routes. [Scope and evidence](schema-rc-readiness/OPEN009-ADOPTION.md)

## Inline lax suffix open content - 11 December 2026

The local candidate admits explicit lax suffixes after a single inline root's bounded sequence of distinct local anyType declarations. A wildcard child can follow the required members and any selected optional members. The declared sequence cannot resume afterward. Both native facades preserve the original child order and values. The supported open-content `id` and annotation are schema metadata. [Scope and evidence](schema-rc-readiness/INLINE-LAX-SUFFIX-ADOPTION.md)

## Suffix instance-type refusal ordering - 28 November 2026

Development 0.54 qualifies correct Unsupported classification for excluded suffix xsi:type before global declaration lookup. All 31,387 source tests (2,226 internal / 29,161 public) and 29,161 overlapping exact-package checks pass. All 31,378 prior names and original fixture bytes remain. 3 authored contracts through both facades plus 3 native proofs add 9 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](suffix-instance-type-refusal/README.md). Earlier entries remain historical.

## Exact upstream dependency closure recovered - 28 November 2026

Recovered the exact upstream dependency closure at 7bc3365c652a322f3d762021b3879eb92dae7e30: 14 original schema files (eight roots plus six dependencies), three original license/notice files and separately hash-recorded linked W3C license text. Git blob SHA1 and SHA256 provenance verify every imported file. One referenced Japanese path is absent at that pin and one import has no original location; neither is guessed. Through both qualified 0.54 facades, all 11 original cases remain Unsupported with recovered catalogs, as in root-only controls; there are zero mismatches or harness errors. Four roots expose chameleon restrictions, one assembles then reaches a version-controlled future facet, one retains the defaultAttributes assembly gap and two retain relative namespace restrictions. Production implementation/API/Core/version/controller are unchanged by this recovery. Full source 31,378 / package 29,155 qualification is reused from the preceding production suffix delivery, not rerun locally here. [Recovery and next contracts](catalog-dependency-recovery/README.md). Earlier entries remain historical.

## Bounded strict suffix open content - 28 November 2026

Development 0.54 qualifies bounded explicit strict suffix open content on original inline root finite atomic sequences. All 31,378 source tests (2,223 internal / 29,155 public) and 29,155 overlapping exact-package checks pass. All 31,260 prior names and original fixture bytes remain. 54 authored contracts through both facades plus 10 native proofs add 118 checks. Historical reconciliations: 0 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](strict-suffix-open-content/README.md). Earlier entries remain historical.

## Strict suffix feasibility and frozen catalog preflight - 28 November 2026

Strict suffix feasibility passes 31,355 isolated source checks: 2,222 internal and 29,133 facade checks. All 31,260 prior names pass without expectation changes; 43 contracts through both facades plus nine native proofs add 95 experimental checks. API 55/663 and nine signed Core 1.86.0 payloads match. All ten unchanged original open-content cases remain Unsupported in production and experiment. Catalog preflight checks eight original roots / 11 case IDs against 687 distinct frozen schema paths through both unchanged production facades; all originals remain Unsupported. Separate included-dependency controls pass and missing-dependency controls refuse. No production source/test/API/Core/version/controller or publication change. [Evidence and next contract](suffix-catalog-feasibility/README.md). Earlier entries remain historical.

## Default-group batch coverage and readiness - 28 November 2026

Development 0.53 remains unpublished. Fresh unchanged-input runs give pilot 21 matches, structural 75 matches / 54 Unsupported and datatype 584 matches / 14 Unsupported, with zero mismatches or harness errors. All 68 remaining original refusals across 53 schema byte sequences are freshly diagnosed: 67 at compile time and 1 at assessment. Full source 31,260 and overlapping package 29,047 qualification are reused from the immediately preceding simple-content delivery, not new full-suite runs. The exact Schema binary and nine signed Core 1.86.0 payloads are freshly checked, and both invoice facades pass. No semantic, product/test/API/Core/version or publication change. Samples are not a normative specification denominator. [Audit and next contracts](default-batch-readiness/README.md). Earlier entries remain historical.

## Default groups on existing noninteger simple-content extensions - 28 November 2026

Development 0.53 qualifies original default-attribute groups on existing noninteger source simple-content extensions, preserving governing complex and actual content identities. All 31,260 source tests (2,213 internal / 29,047 public) and 29,047 overlapping exact-package checks pass. All 31,008 prior names and original fixture bytes remain. 120 authored contracts through both facades plus 12 native proofs add 252 checks. Historical reconciliations: 2 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](simple-content-default-groups/README.md). Earlier entries remain historical.

## Default groups on bounded all and choice owners - 28 November 2026

Development 0.52 qualifies original schema default-attribute groups on existing bounded all/choice complex owners without changing model recognition. All 31,008 source tests (2,201 internal / 28,807 public) and 28,807 overlapping exact-package checks pass. All 30,798 prior names and original fixture bytes remain. 98 authored contracts through both facades plus 14 native proofs add 210 checks. Historical reconciliations: 4 public / 0 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](all-choice-default-groups/README.md). Earlier entries remain historical.

## Closed attributes after a bounded default-group opt-out - 28 November 2026

Development 0.51 qualifies ordinary undeclared-attribute validity on existing empty/finite-sequence complex owners that explicitly opt out of schema defaults, declare no attribute uses and have no wildcard. All 30,798 source tests (2,187 internal / 28,611 public) and 28,611 overlapping exact-package checks pass. All 30,597 prior names and original fixture bytes remain. 96 authored contracts through both facades plus 9 native proofs add 201 checks. Historical reconciliations: 24 public / 1 internal assertions. Pilot: 21 matches; structural: 75 matches / 54 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](default-optout-attributes/README.md). Earlier entries remain historical.

## Schema default-attribute groups - 28 November 2026

Development 0.50 qualifies schema default-attribute groups on existing empty and finite element-only sequence complex owners. Each source type independently applies original group uses unless explicitly opted out. No instance attributes are inserted. All 30,597 source tests (2,178 internal / 28,419 public) and 28,419 overlapping exact-package checks pass. All 30,298 prior names and original fixture bytes remain; 140 authored contracts through both facades plus 19 native proofs add 299 checks. Six historical public assertions are archived and reconciled. Pilot: 21 matches; structural: 74 matches / 55 Unsupported; datatype: 584 matches / 14 Unsupported; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](default-attribute-groups/README.md). Earlier entries remain historical.

## QName length component compatibility - 28 November 2026

Development0.49 qualifies bounded QName length/minLength/maxLength component compatibility. QName values are not measured by prefix spelling, namespace/local-name strings or binary octets; original component inheritance/fixed consistency remains enforced. All30,298 source tests(2,159 internal/28,139 public) and28,139 overlapping exact-package checks pass. All29,913 prior names and original fixture bytes remain;185 authored contracts x2+15native=385new checks. Ten public expectations are archived/reconciled. Pilot21; structural70/59; datatype584/14; zeroerrors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; full XSD1.1/PSVI/C45 acceptance remains pending. [Scope and evidence](qname-length-facets/README.md). Earlier entries remain historical.

## Named integer restriction chains - 28 November 2026

Development 0.48 qualifies bounded named-integer restriction chains through original named type objects and source facets. All 29,913 source tests (2,144 internal / 27,769 public) and 27,769 overlapping exact-package checks pass. All 29,374 prior names and original fixture bytes remain. There are 252 authored contracts through both facades, one unchanged upstream trial through both facades and 33 native proofs: 539 new checks. Four public and one internal expectations are explicitly reconciled. Pilot21; structural 65/64; datatype 583/15; zero errors. API55/663 and nine signed Core1.86.0 payloads remain unchanged. Unpublished; full XSD1.1, PSVI and C45 acceptance remain pending. [Scope and evidence](named-integer-bases/README.md). Earlier entries remain historical.

## Post-anonymous-family coverage review — 28 November 2026

The post-anonymous-family review covers all 80 retained Unsupported cases across 65 distinct schemas. Fresh unchanged-binary checks reproduce 79 compile refusals and 1 assessment refusal, with zero harness errors. Product 0.47, API/Core pins and original fixtures remain unchanged. Full source 29,374 and overlapping package 27,263 counts are reused from PR112 qualification, not new suite runs. Next: bounded named-integer restriction chains, QName length-facet compatibility, then schema default-attribute groups before broader open content/composition. Samples are not a specification denominator; full XSD1.1/PSVI/public Core acceptance remains separate. [Review and next contract](post-anonymous-coverage/README.md). Earlier entries remain historical.

## Anonymous floating restriction bases — 28 November 2026

Development 0.47 qualifies bounded inline anonymous float and double restriction bases. Original unnamed objects, direct base links and facet sources preserve IEEE family mapping/rounding, special values, value/lexical facet ancestry and bounded lifetime rules. All 29,374 source tests (2,111 internal / 27,263 public) and 27,263 overlapping exact-package checks pass. All 28,931 prior names and original test inputs remain; four public expectations are explicitly reconciled and 443 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader simple-type/complex-content derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-floating-bases/README.md). Earlier entries remain historical.

## Anonymous URI and text-derived restriction bases — 28 November 2026

Development 0.46 qualifies bounded inline anonymous anyURI, language, Name, NCName, NMTOKEN, ID and IDREF restriction bases. Original unnamed objects, direct base links and facet sources preserve URI/text normalization, lexical families, Unicode scalar lengths, facet ancestry and validation-root identity checks. All 28,931 source tests (2,080 internal / 26,851 public) and 26,851 overlapping exact-package checks pass. All 28,107 prior names and original test inputs remain; 32 public expectations are explicitly reconciled and 824 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; floating/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-text-bases/README.md). Earlier entries remain historical.

## Anonymous binary and QName restriction bases — 28 November 2026

Development 0.45 qualifies bounded inline anonymous hexBinary, base64Binary and QName restriction bases. Original unnamed objects, direct base links and facet namespace scopes preserve exact octets/length, expanded-name QName equality and fixed/enumeration/whitespace/pattern ancestry. All 28,107 source tests (2,044 internal / 26,063 public) and 26,063 overlapping exact-package checks pass. All 27,708 prior names and original test inputs remain; 26 public expectations are explicitly reconciled and 399 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-interchange-bases/README.md). Earlier entries remain historical.

## Anonymous duration restriction bases — 27 November 2026

Development 0.44 qualifies bounded inline anonymous duration, yearMonthDuration and dayTimeDuration restriction bases. Original unnamed objects, direct base links and original facet sources preserve exact month/second values, family grammar, equality/partial ordering and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,708 source tests (2,025 internal / 25,683 public) and 25,683 overlapping exact-package checks pass. All 27,209 prior names and original test inputs remain; six public expectations are explicitly reconciled and 499 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-duration-bases/README.md). Earlier entries remain historical.

## Anonymous Gregorian restriction bases — 27 November 2026

Development 0.43 qualifies bounded inline anonymous gYear, gYearMonth, gMonth, gMonthDay and gDay restriction bases. Original unnamed objects, direct base links and original facet sources preserve existing Gregorian component/value mapping, timezone equality/partial order and fixed/enumeration/bound/whitespace/pattern ancestry. All 27,209 source tests (2,002 internal / 25,207 public) and 25,207 overlapping exact-package checks pass. All 26,412 prior names and original test inputs remain; six public expectations are explicitly reconciled and 797 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-gregorian-bases/README.md). Earlier entries remain historical.

## Anonymous dateTimeStamp restriction bases — 27 November 2026

Development 0.42 qualifies bounded inline anonymous xs:dateTimeStamp restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve inherited required timezone, exact calendar values and existing fixed/bound/whitespace/pattern ancestry. All 26,412 source tests (1,975 internal / 24,437 public) and 24,437 overlapping exact-package checks pass. All 26,198 prior names and original test inputs remain; two public expectation/kind cases are explicitly reconciled and 214 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-stamp-bases/README.md). Earlier entries remain historical.

## Anonymous dateTime and time restriction bases — 27 November 2026

Development 0.41 qualifies bounded inline anonymous xs:dateTime and xs:time restriction bases. Original unnamed base objects, direct derivation links and exact original facet sources preserve fractional seconds, enumeration equality, partial-order bounds, fixed/timezone/whitespace facets and lexical pattern ancestry. All 26,198 source tests (1,961 internal / 24,237 public) and 24,237 overlapping exact-package checks pass. All 25,834 prior names and original test inputs remain; four public expectations are explicitly reconciled and 364 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; dateTimeStamp, other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-calendar-bases/README.md). Earlier entries remain historical.

## Anonymous date restriction bases — 27 November 2026

Development 0.40 qualifies bounded inline anonymous xs:date restriction bases. Original unnamed base objects, direct derivation links and original facet sources preserve existing date equality, enumeration, partial-order bounds, explicitTimezone and lexical pattern ancestry. All 25,834 source tests (1,939 internal / 23,895 public) and 23,895 overlapping exact-package checks pass. All 25,624 prior names and original test inputs remain; four public expectations are explicitly reconciled and 210 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other calendar/interchange/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-date-bases/README.md). Earlier entries remain historical.

## Anonymous integer and Boolean restriction bases — 27 November 2026

Development 0.39 qualifies bounded inline anonymous integer-family and Boolean restriction bases. Actual unnamed base objects, direct derivation links and original facet sources preserve exact integer bounds/enumeration/digits, numeric patterns and Boolean fixed-collapse/pattern ancestry. All 25,624 source tests (1,925 internal / 23,699 public) and 23,699 overlapping exact-package checks pass. All 25,369 prior names and original test inputs remain; four public expectations are explicitly reconciled and 255 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. Unpublished; other atomic/complex inline bases, assertions, broader named-integer derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-integral-bases/README.md). Earlier entries remain historical.

## Anonymous decimal and string restriction bases — 27 November 2026

Development 0.38 qualifies bounded inline anonymous decimal and xs:string/normalizedString/token restriction bases. Original unnamed base objects, direct derivation links, facet ancestry and original source contexts remain authoritative. All 25,369 source tests (1,910 internal / 23,459 public) and 23,459 overlapping exact-package checks pass. All 25,171 prior names and original test inputs remain; five public expectations and one native case are explicitly reconciled, and 198 checks are added. Pilot 21; structural 65/64; datatype 582/16; zero errors. API 55/663 and nine signed Core 1.86.0 payloads are unchanged. The preceding empty-union rejection is corrected: an empty union is a valid type with no values. Unpublished; other atomic/complex inline bases, broader derivation and full XSD 1.1/PSVI/C45 acceptance remain separate. [Scope and evidence](anonymous-scalar-bases/README.md). Earlier entries remain historical.

## Anonymous compound restriction bases — 27 November2026

Development0.37 qualifies inline anonymous list/union restriction bases at admitted simple-type placements. Original unnamed base objects, direct derivation links, item/member identities and facet/source scopes are preserved without synthetic names or declarations. All25,171 source tests(1,898 internal/23,273 public) and23,273 overlapping exact-package checks pass. All24,979 prior names, expectations and original inputs remain unchanged;192 checks added. Pilot21; structural65/64; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; anonymous atomic/complex bases, broader overrides/derivation and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](anonymous-restriction-bases/README.md). Earlier entries remain historical.

## Documentation annotation language — 27 November2026

Development0.36 qualifies xml:lang on admitted xs:documentation wrappers using the dated XML namespace schema union: collapsed valid xs:language or exact empty undeclaration; whitespace-only is Invalid. Payloads stay opaque and original assessment/component/value/nil authority is unchanged. All24,979 source tests(1,884 internal/23,095 public) and23,095 overlapping exact-package checks pass. All24,733 prior names and original inputs remain;246 checks added. Original MK-084 has two explicitly reconciled facade compile expectations. Pilot21; structural64/65; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; other wrapper attributes/locations, inherited metadata and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](annotation-language/README.md). Earlier entries remain historical.

## Bounded anyType nillability — 27 November2026

Development0.35 qualifies nillability on admitted implicit/explicit anyType roots, sequence particles/references and known-lax matches. True nil preserves original anyType/declaration authority with a typed-empty sequence and independent wildcard-attribute assessment; false/omitted nil retains ordinary untypedAtomic values. All24,733 source tests(1,872 internal/22,861 public) and22,861 overlapping exact-package checks pass. All24,501 prior names and original inputs remain;232 checks added. Original AT-055/056 have four explicitly reconciled facade compile expectations. Pilot21; structural63/66; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; general complex/all-choice nil, broader overrides and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](anytype-nillability/README.md). Earlier entries remain historical.

## Abstract global complex types — 27 November2026

Development0.34 qualifies explicit abstract Boolean flags on admitted global named complex types. Frozen original type identities reject abstract actual governing types after admitted instance-type resolution at roots/references/nested/known-lax paths. All24,501 source tests(1,858 internal/22,643 public) and22,643 overlapping exact-package checks pass. All24,313 prior names and original inputs remain;188 checks added. Original AE-089 has two explicitly reconciled facade expectations. Pilot21; structural61/68; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader complex overrides/nillability, local complex abstract and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](abstract-complex-types/README.md). Earlier entries remain historical.

## Global simple-type final controls — 27 November 2026

Development 0.33 qualifies explicit final controls on global named simple types. Restriction, list, union and simple-content extension edges resolve source-bound names and reject prohibited methods before a compiled schema is published. All 24,313 source tests (1,846 internal /22,467 public) and22,467 overlapping exact-package checks pass. All24,147 prior names and original inputs remain unchanged;166 checks added. Pilot21; structural59/70; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader derivation, finalDefault, complex-type final and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](simple-type-final/README.md). Earlier entries remain historical.

## Abstract global element declarations — 27 November 2026

Development 0.32 qualifies abstract Boolean flags on existing admitted global element declarations. Immutable canonical declaration identities enforce direct-use rejection at roots, references and known-lax matches before type/nil selection, without marking shared types or same-name locals abstract. All24,147 source tests(1,840internal/22,307public) and22,307 overlapping package checks pass. All23,953 prior names and original test inputs remain unchanged;194 checks added with no historical expectation changes. Pilot21; structural55/74; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; substitution groups, abstract complex types and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](abstract-elements/README.md). Earlier entries remain historical.

## Text-only anyType choice alternatives — 27 November 2026

Development 0.31 qualifies direct text-only implicit/explicit anyType alternatives in bounded choice roots and named aliases. One selected expanded-name branch may repeat within existing occurrence bounds; mixed alternatives remain Invalid. Original declarations/canonical anyType and actual untypedAtomic text, including empty strings, retain physical order. All23,953 source tests(1,826internal/22,127public) and22,127 overlapping package checks pass. All23,793 prior names remain;160 checks added. Pilot21; structural53/76; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](choice-anytype-terminals/README.md). Earlier entries remain historical.

## Text-only anyType all-group members — 27 November 2026

Development 0.30 qualifies direct text-only implicit/explicit anyType members in bounded all-group roots and named aliases. Original local declarations and canonical anyType components remain; actual values are original untypedAtomic text, including empty strings. Unordered matching preserves physical-order facts and typed scalar siblings. All23,793 source tests(1,814internal/21,979public) and21,979 overlapping package checks pass. All23,649 prior names remain;144 checks added. Pilot21; structural50/79; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads unchanged. Unpublished; broader composition/projection and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](all-anytype-terminals/README.md). Earlier entries remain historical.

## Empty-owner skip attribute wildcards — 27 November 2026

Development 0.29 qualifies skip attribute wildcards on empty complex owners. Skipped extras have no node declaration, anySimpleType node types and original untypedAtomic values, even when globals exist. Roots with skipped extras project to canonical anyType; no-extra roots retain original empty typing. Explicit uses retain validation. All 23,649 source tests (1,802 internal /21,847 public) and21,847 overlapping package checks pass. All23,485 prior names remain;164 checks are added. Pilot21; structural47/82; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](skip-empty-attributes/README.md). Earlier entries remain historical.

## Empty-owner lax attribute wildcards — 27 November 2026

Development 0.28 qualifies lax attribute wildcards on empty complex owners. Known globals retain their declaration/type constraints. Undeclared attributes at an empty root carry no declaration, anySimpleType node types and untypedAtomic values; partial roots project to canonical anyType while original declared schema components remain. All 23,485 source tests (1,790 internal / 21,695 public) and 21,695 overlapping package checks pass. All 23,313 prior names remain, with 172 checks added. Pilot21; structural44/85; datatype582/16; zero errors. API55/663 and nine signed Core1.86.0 payloads are unchanged. Unpublished; broader projection, full XSD1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](lax-empty-attributes/README.md). Earlier entries remain historical.

## Simple-content strict attribute wildcards — 27 November 2026

Development 0.27 qualifies strict attribute wildcards on existing noninteger simple-content extension owners. Original complex governing components and actual scalar values remain distinct, with independent global attribute validation. All 23,313 source tests (1,776 internal / 21,537 public) and 21,537 overlapping fresh package checks pass. All 23,171 prior test names remain; 142 checks are added. The frozen pilot has 21 matches; structural samples have 43 matches / 86 Unsupported; datatype samples have 582 matches / 16 Unsupported, with zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; full XSD 1.1, PSVI and C45 acceptance remain separate. [Scope and evidence](simple-content-wildcards/README.md). Earlier entries remain historical.

## Mixed-sequence strict attribute wildcards —26November2026

Development0.26 qualifies strict attribute wildcards on existing finite mixed sequence owners, retaining original mixed types/declarations and raw untypedAtomic aggregates independently from normalized child/attribute values. All23,171source tests(1,764internal/21,407public) and21,407overlapping fresh package checks pass. All23,025prior names retained;146controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider models/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](mixed-wildcards/README.md). Earlier entries remain historical.

## All/choice-root strict attribute wildcards —26November2026

Development0.25 qualifies strict attribute wildcards on existing bounded nonempty all/choice root models and named-root aliases. Original particle validation, physical-order values and governing identities remain. All23,025source tests(1,752internal/21,273public) and21,273overlapping fresh package checks pass. All22,843prior names retained;182controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; broader containers/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](group-wildcards/README.md). Earlier entries remain historical.

## Sequence-owner strict attribute wildcards —26November2026

Development0.24 qualifies strict attribute wildcards on finite, direct, nonempty element-only sequence owners, preserving original governing types/declarations and independent child/attribute validation. All22,843source tests(1,740internal/21,103public) and21,103overlapping fresh package consumers pass. All22,704prior names remain;139controls added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads unchanged. Unpublished; wider owners/modes/composition and fullXSD1.1/PSVI/C45 remain separate. [Scope and evidence](sequence-wildcards/README.md). Earlier entries remain historical.

## Strict wildcard exclusions — 26 November 2026

Development 0.23 qualifies bounded notNamespace/notQName exclusions on strict empty-owner attribute wildcards, including source-bound QNames and ##defined. All 22,704 source tests (1,729 internal /20,975 public) and20,975 overlapping fresh package consumers pass. All22,570 prior names remain;134 controls are added. Pilot21matches; structural43matches/86Unsupported; datatype582matches/16Unsupported; zeroerrors. API55types/663rows and nine signed Core1.86.0 payloads are unchanged. Unpublished; wider owners/modes/composition and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](wildcard-exclusions/README.md). Earlier entries remain historical.

## Strict attribute wildcards — 26 November 2026

Development 0.22 qualifies bounded strict attribute wildcards on empty complex owners. All 22,570 source tests (1,719 internal / 20,851 public) and 20,851 overlapping fresh package consumers pass. All 22,426 prior names remain; 144 controls are added. Pilot 21 matches; structural 43 matches / 86 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 rows and nine signed Core 1.86.0 payloads are unchanged. Unpublished; broader wildcard modes, negative constraints, inheritance and full XSD1.1/PSVI/C45 remain separate. [Scope and evidence](strict-attributes/README.md). Earlier entries remain historical.

## Declaration-absent lax content — 26 November 2026

Development 0.21 qualifies declaration-absent lax elements and application attributes beneath uninterrupted anyType ancestor chains. All 22,426 source tests (1,711 internal / 20,715 public) and 20,715 overlapping fresh package consumers pass. All 22,346 prior names remain; 80 controls are added. Pilot 21 matches; structural 41 matches / 88 Unsupported; datatype 582 matches / 16 Unsupported; zero errors. API 55 types / 663 reflection rows and nine signed Core 1.86.0 payloads are unchanged. This candidate is unpublished; broader wildcards, partial-type projection and full XSD 1.1/PSVI/C45 remain separate. [Scope and evidence](absent-lax/README.md). Earlier entries remain historical.

## Known-declaration anyType lax matches —26November2026

Development0.20 qualifies bounded anyType lax matches against original known global element/attribute declarations. Source22,346/internal1,703/public20,643 and fresh package20,643 overlapping checks pass; all22,198 prior names remain with148 added. Pilot21matches; structural41matches/88Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. Unknown/declaration-absent lax nodes remain Unsupported; no publication or fullXSD1.1/PSVI/C45 acceptance. [Contract, guide and evidence](known-lax/README.md). Earlier dated entries remain historical.

## Text-only anyType terminals —26November2026

Development0.19 qualifies text-only implicit/explicit anyType terminals with canonical anyType governing and actual untypedAtomic components. Source22,198/internal1,695/public20,503 and fresh package20,503 overlapping tests pass; all22,030 prior names remain with168 added. Pilot21matches; structural41matches/88Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. Wildcard child/application-attribute assessment remains Unsupported; no publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](anytype-terminals/README.md). Earlier dated entries remain historical.

## Bounded numeric lexical patterns —26November2026

Development0.18 qualifies bounded integer/decimal lexical pattern facets independently from exact numeric normalization. Source22,030/internal1,687/public20,343 and fresh package20,343 overlapping tests pass; all21,870 prior names remain with160 added. Pilot21matches; structural39matches/90Unsupported; datatype582matches/16Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. No publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](numeric-patterns/README.md). Earlier dated entries remain historical.

## Empty complex owners with attributes — 26 November 2026

Development0.17 qualifies declared attributes on bounded empty complex owners, with original empty typed values and independent attribute/member provenance. Source21,870/internal1,679/public20,191 and fresh package20,191 overlapping tests pass; all21,730 prior names remain with140 added. Pilot21matches; structural39matches/90Unsupported; datatype568matches/30Unsupported; zero errors. API55names/663rows and nine signed Core1.86.0 payloads are unchanged. No publication or fullXSD1.1/PSVI/C45 acceptance. [Guide and evidence](empty-owners/README.md). Earlier dated entries remain historical.

## Bounded document identity coverage — 26 November 2026

Development 0.16 qualifies bounded ID/IDREF/IDREFS validation: owner-aware ID bindings, forward references, actual union/list members and assessment-local resolution. Source 21,730 and fresh package 20,059 overlapping tests pass; all 21,544 prior names remain. The frozen datatype sample improves to 558 matches / 40 Unsupported (+21 admissions), with zero errors. Pilot21 and structural39/90 remain unchanged. Public API55 types/663 rows and signed Core1.86.0 are unchanged. No publication or full XSD1.1/C45 acceptance. [Scope and qualification](identity-coverage/README.md). Earlier dated entries below remain historical.

## Original markup and annotation coverage — 26 November 2026

Development0.15 adds original instance comment/PI support and bounded opaque schema annotations before declaration scans/closed assembly. [Guide](markup-coverage/GUIDE.md); [readiness](markup-coverage/BETA-READINESS.md). Source21,544/package19,881overlapping pass; API55names/663rows and signed Core1.86.0 unchanged. Frozen21matches; structural39/90; datatype537/61; zeroerrors. Original invoice workflow passes. Earlier dated entries are historical; publication/fullXSD/C45 remain separate.

## Original markup and annotation coverage — 26 November 2026

Development0.15 adds original instance comment/PI support and bounded opaque schema annotations before declaration scans/closed assembly. [Guide](markup-coverage/GUIDE.md); [readiness](markup-coverage/BETA-READINESS.md). Source21,544/package19,881overlapping pass; API55names/663rows and signed Core1.86.0 unchanged. Frozen21matches; structural39/90; datatype537/61; zeroerrors. Original invoice workflow passes. Earlier dated entries are historical; publication/fullXSD/C45 remain separate.

## Bounded structural coverage â€” 26 November 2026

Development 0.14 adds empty all/optional empty choice and original anonymous attribute simple types on admitted owners. The [guide](structural-coverage/GUIDE.md) records capacities and exclusions; [beta readiness](structural-coverage/BETA-READINESS.md) separates bounded qualification from general XSD1.1/C45 acceptance. All21,358 source/19,701 overlapping package tests pass; API55names/663rows and signed Core1.86.0 are unchanged. Structural sample improves32â†’38 matches; datatype454matches remains co-blocked. Original invoice workflow passes. Earlier dated entries are historical; publication remains separate.

## Evidence-driven coverage checkpoint â€” 26 November 2026

The [current coverage guide](SPECIFICATION_COVERAGE.md) reconciles development 0.13 / signed Core 1.86.0 with historical audits. A separately frozen 598-case datatype sample has 454 matches / 144 Unsupported / zero errors; the structural sample remains 32 / 97. Next are adopted structural fixes and consumer trials within an up-to-400-contract ceiling. Published beta.1 remains narrower; no publication or full-conformance claim. Earlier dated entries below are historical.

<div align="center">
  <img src="../assets/logos/fytala-logo-color-dark.svg" width="100" alt="Fytala Bosak.Schema Integration">
  <h1>Bosak.Schema Integration</h1>
  <p>Use schema services without activation and with explicit supported coverage.</p>
</div>

## Native Gregorian fragment candidate â€” 26 November 2026

The 0.13 development candidate adds bounded gYear/gYearMonth/gMonth/gMonthDay/gDay with exact nullable components, REC timezone-aware comparisons, finite facets and original typed/member facts on signed Core1.86.0. GR-901â€“GR-1300 track400 behavioral contracts, including the shared equal-exclusive-endpoint schema correction. Qualification passes21,147 source/19,497 overlapping package tests; API55types/663rows adds15 without removals. Frozen21 and expanded32matches/97Unsupported retain zero errors. Existing lifetime/XML and explicit Unsupported boundaries remain. General legacy operators, ID graphs, full XSD1.1/C45 and publication remain separate. [Scope, bounds and example](gregorian-400/GUIDE.md).

## Exact native duration candidate â€” 26 November 2026

The 0.12 development candidate adds bounded duration, yearMonthDuration and dayTimeDuration with exact independent months/seconds, finite facets and original selected-member facts on signed Core 1.86.0. Immutable DurationMonths, DurationSeconds and collapsed DurationValue reads retain owner/lifetime and XML boundaries. DU-701â€“DU-900 track 200 behavioral contracts. Qualification passes17,866 source tests and16,249 overlapping package tests; API55 type names/648 rows adds9 without removals. Frozen21 and expanded32matches/97Unsupported retain zero errors. Partial-order and lexical ambiguity exclusions remain explicit; general legacy duration operators, full XSD1.1/C45 and publication remain separate. [Scope, capacities and example](duration-200/GUIDE.md).

## Native URI and IEEE candidate â€” 26 November 2026

The 0.11 development candidate adds bounded anyURI, float and double validation and immutable typed reads on signed Core1.86.0. URI collapse/ordinal equality and IEEE signed-zero/NaN/rounding semantics retain original nodes, member provenance and owner lifetime. NU-501â€“NU-700 track 200 behavioral contracts, not 200 new specification features. Qualification passes 16,196 source tests and 14,611 overlapping fresh package tests; API adds nine rows with no removals. Frozen 21 and expanded 32 matches / 97 Unsupported have zero errors. All nine signed Core dependencies verify. Reviewed green PR merge and exact-main CI remain delivery gates. Full XSD1.1, general PSVI/C45, augmentation and publication remain separate. [Scope, bounds and example](numeric-uri-200/GUIDE.md).

## Exact native calendars - 25 November 2026

The 0.7 development candidate admits bounded dateTime/time/dateTimeStamp on signed Core 1.86.0 through both native facades, with exact fractional seconds, applicable finite facets, original typed facts and preserved lifetime/capacity gates. All 100 [calendar contracts](calendar-100/README.md) are qualified: 11,024 source tests and 9,516 overlapping package-only public tests pass. API additions are three enum values and CalendarValue; existing exported type names and members are preserved. The frozen pilot is 21/21; the expanded sample remains 19 matches/110 Unsupported/zero errors. This supersedes earlier calendar-refusal/planned notices below. Published beta.1 and its controller remain historical; no Schema publication or general C45/full-XSD acceptance.

## Calendar batch: signed Core 1.86.0 baseline - 25 November 2026

The approved 100-contract [calendar batch](calendar-100/README.md) first qualifies signed Core 1.86.0: all 10,248 source cases and 8,778 overlapping package-only public cases pass; all nine resolved Core DLLs match the verified signed publication. Development dependencies now select one Core baseline, 1.86.0. Existing calendar refusals and public APIs are unchanged at this checkpoint. Historical dossiers, the published beta.1 and its release controller remain unchanged. Ninety native calendar contracts remain planned; no Schema package publication.

The [calendar transport prerequisite assessment](calendar-transport-prerequisites/README.md) completes item 20 of the approved batch. Its 48 handled observations confirm current millisecond precision loss and native dateTime/time/dateTimeStamp refusals against the qualified package. Next is a separately adopted additive exact fractional-second Core contract. No production source/API/pin or publication changes occur; slice 19 qualification is reused without a new execution claim. The batch stops at 20.


## Current XSD 1.1 coverage audit - 25 November 2026

The [current audit](specification-coverage-current/README.md) reconciles 24 areas against qualified source revisions, normative section references and hashed evidence. It distinguishes bounded native support, legacy descriptors, explicit refusals and unpublished Core prerequisites. Selected expanded sample: 19 matches / 110 Unsupported / zero mismatches or harness errors; no conformance percentage. Schema native calendars await signed Core availability and separate adoption. The 19 November matrix remains historical and unchanged.


## Mixed sequence content - 25 November 2026

Batch slice 19 admits finite sequence mixed content with actual complex governing types and xs:untypedAtomic aggregate facts. Original interleaved text, child order/types/attributes and physical paths remain; invalid children still prevent all fact publication. Empty mixed aggregate is one empty string atom, distinct from nil/Empty/FOTY0012. Existing original-node transport preserves payload annotation and actual atomic provenance. Mixed all/choice/empty/simple-content/assertion/default augmentation/complex nil remain excluded. The16value-bearing budget includes mixed aggregates, each under MaxStringCharacters. REQ-009 remains In Progress; API55types/413rows and signed Core 1.81.17 are unchanged. [Contract and Core transport review](mixed-sequences/README.md).


## Provided attribute default/fixed constraints - 25 November 2026

Batch slice 18 admits provided attribute default/fixed constraints across existing local/global/reference/group owners. Complete-type literals are checked eagerly, effective use/global fixed values compare exactly, and overrides of global fixed require identical values, including date calendar/offset identity. Explicit default+required and fixed+prohibited are Invalid. Provided defaults remain original; optional missing constrained attributes remain Unsupported pending augmented nodes, while required absence stays Invalid. REQ-009 remains In Progress; API55types/413rows and signed Core 1.81.17 are unchanged. [Contract and qualification](attribute-value-constraints/README.md).


## Provided element default/fixed constraints - 25 November 2026

Batch slice 17 admits default/fixed metadata on existing simple element declarations, validates literals against complete actual types/facets and compares provided fixed values with exact family equality. Original provided values and XML remain unchanged; default metadata does not replace provided content. Empty-present default/fixed application remains Unsupported pending augmented XDM text/provenance; optional absent elements remain absent. Nil suppresses default while fixed forbids nil. Complex constraints and reference overrides remain excluded. REQ-009 remains In Progress; API55types/413rows and signed Core 1.81.17 are unchanged. [Contract and qualification](element-value-constraints/README.md).


## Simple nillability and empty typed values - 25 November 2026

Batch slice 16 adds nillability on existing simple-valued element declarations with actual Core IsNilled facts and supported zero-atomic typed values. Any xsi:nil attribute on a nonnillable declaration is Invalid, including false. True nil requires no text/element children; complex nillability and assertion+nillability combinations remain Unsupported. Detached Empty=6, scalar IsRootNilled and node-data IsNilled(path) add three reviewed API rows. Opt-in scalar reads share captured original-node atomization; legacy decimal identity and FOTY0012 boundaries remain. REQ-009 remains In Progress; Core 1.81.17 is unchanged. [Contract and transport review](simple-nillability/README.md).


## Closed named simple-type imports - 25 November 2026

Batch slice 15 extends the explicit catalog overloads with closed imports of named simple-type libraries. Private immutable component namespace metadata preserves actual foreign type/derivation identities and same-local-name distinctions; source QName bindings remain intact. Includes/imports validate expected namespaces even on reused documents. Foreign global elements, complex owners, attributes/groups and no-namespace imports remain Unsupported. Current catalog/component/value bounds apply. All8,788prior outcomes remain unchanged. REQ-009 remains In Progress; public API remains55types/410rows and signed Core 1.81.17 is unchanged. [Contract and qualification](simple-type-imports/README.md).


## Closed schema inclusion - 25 November 2026

Batch slice 14 adds explicit closed schema catalogs to both owned facades through two additive Create overloads. Matching-namespace/context includes resolve relative identifiers and deduplicate cycles/diamonds without external I/O. Original per-source prefix bindings survive private assembly; chameleon conversion, differing effective form/assertion contexts and imports remain Unsupported. Catalog8/32KiB-per-source/64KiB-total/32KiB-aggregate limits apply. All 8,554 prior outcomes remain unchanged; original instance nodes and canonical declaration identities are retained. REQ-009 remains In Progress; nine signed Core 1.81.17 payloads are unchanged. [Contract and API review](closed-includes/README.md).


## Named sequence model groups - 25 November 2026

Batch slice 13 adds closed named sequence groups at owner content roots and inside sequences, with exactly-one group occurrences. Forward/nested groups cache their original source particles; actual local declarations and anonymous types remain shared across owners. Circular model groups are Invalid under the REC; recursive element graphs through groups are separately Unsupported. Current scalar facets, attribute/assertion exclusions, namespaces and finite budgets remain. All 8,260 earlier outcomes are unchanged; 48 authored cases across both facades/three contexts and six native identity controls qualify the candidate. REQ-009 remains In Progress; API and Core 1.81.17 are unchanged. [Contract and qualification](model-groups/README.md).



## Global element references - 25 November 2026

Batch slice 12 adds closed global element reference particles with canonical global declaration identity and independent occurrence bounds. Scalar references work in admitted sequence/all/choice shapes; admitted complex containers and simple-content terminals work in sequences. Forward references and eager globals preserve source-order root selection, original nodes and values. Recursive graphs and broader metadata remain Unsupported. All 7,966 previous tests retain their outcomes; 48 cases across both facades/three contexts plus six native identity controls bring source tests to 8,260. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads remain unchanged. [Contract and qualification](global-element-references/README.md).


## Attribute-group review correction - 25 November 2026

The corrected candidate preserves the existing nested structural-assertion/application-attribute exclusion for group members. A supported namespace-uri(.) probe reproduced six unintended compile-Valid outcomes; the shared member predicate now retains Unsupported. Original candidate receipts remain sealed, and the final candidate passes7,966source/6,550reviewed package cases. No API/Core/publication change. [Corrected evidence](attribute-groups-review/README.md).


## Attribute groups with component-preserving union - 25 November 2026

Batch slice 11 adds closed acyclic named groups and actual attribute-use set union on existing owners. Repeated/shared diamond components deduplicate by identity; distinct same-name uses are Invalid. Required flags, global/group-local declarations, original facts and private compilation contexts remain intact. Cycles are Unsupported rather than Invalid because XSD1.1 permits circular groups. Nine measured old results are reconciled without input/ID changes: six valid group cases, two Invalid duplicate-use schemas and one refined missing-group refusal reason. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](attribute-groups/README.md).


## Global attribute declarations and references - 25 November 2026

Batch slice 10 adds closed typed globals and optional/required reference uses on existing attribute owners. Canonical global declaration handles remain shared across uses; each owner keeps its presence constraint and original node origin. Private per-schema context and lookup avoid ambient state or per-use authoritative copies. One measured old malformed ref+name/type case now returns Invalid with unchanged input. Global namespaces, scalar facets, eager unused declarations and capacities are qualified. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](global-attribute-references/README.md).


## Decimal complex enumeration restriction - 25 November 2026

Batch slice 9 enables local/inherited exact enumeration on the existing attribute/assertion-free decimal complex restriction route, using qualified native base-value validity and narrowing rules. Actual governing complex and anonymous atomic components keep their bases and authority. Fourteen measured old results are reconciled without changing payloads/IDs: six base-invalid schemas are Invalid and eight valid cases compile/assess successfully. Integer/date routes and legacy decimal-only grammar remain unchanged. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](decimal-complex-restriction/README.md).


## Named decimal restriction chains - 24 November 2026

Batch slice 8 adds closed named decimal bases and forward references with actual DerivationBase identity, inherited exact enumeration/range/digit constraints and base-valid declaration checks. Bounds and digit facets narrow the base; same-side exclusive endpoint repetition follows the REC exception. Six measured old results are reconciled with unchanged payloads/IDs. The explicit native derivation path leaves the prior complex/legacy route separate until slice 9. REQ-009 remains In Progress; public API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](decimal-chains/README.md).


## Direct decimal enumeration - 24 November 2026

Batch slice 7 adds bounded enumeration on direct decimal restrictions in the opt-in facades. Normalized exact coefficient/scale membership preserves original instance XML and typed values, including signed zero and equivalent lexical forms beyond System.Decimal precision. Sixteen source entries and existing raw numeric/digit/scale limits apply before normalization. Legacy enumeration refusal remains; complex restrictions over enumerated decimal bases are explicitly deferred. Two measured IE-093 results are reconciled with actual Decimal reads and unchanged inputs. REQ-009 remains In Progress; API and signed Core 1.81.17 payloads are unchanged. [Contract and qualification](decimal-enumeration/README.md).


## Named Boolean restriction chains - 24 November 2026

Batch slice 6 adds closed named Boolean bases, forward references and facet-free aliases with inherited pattern conjunctions and actual DerivationBase identity. Same-step alternatives, fixed-collapse whitespace, primitive lexical validity and original Boolean/XML facts remain. Automata are compiled once per definition; inherited matching shares the assessment budget/cancellation. Six measured old refusal outcomes are reconciled without changing payloads/IDs. REQ-009 remains In Progress; API and Core 1.81.17 are unchanged. [Contract and qualification](boolean-chains/README.md).


## Direct Boolean restrictions - 24 November 2026

Batch slice 5 adds direct Boolean patterns, facet-free aliases and explicit collapse whitespace on existing scalar placements. Primitive validity and patterns precede original Boolean fact issuance. Boolean enumeration is inapplicable under XSD 1.1 and is Invalid; assertions, named Boolean base chains, fixed attribute syntax and Boolean complex content stay separate. Nine measured original outcomes are reconciled with original payloads/IDs unchanged, including actual Boolean reads in two older catalogs. REQ-009 remains In Progress; Core 1.81.17 and API are unchanged. [Contract and qualification](boolean-patterns/README.md).


## Bounded date patterns - 24 November 2026

Batch slice 4 admits the existing finite pattern grammar on direct, named and bounded complex date restrictions. Same-step alternatives and inherited conjunctions check normalized literals; original date components, timezone presence and XML stay intact. New bounds over a patterned ancestor remain Unsupported pending a separate value-space contract. String/date states and matching work share their respective schema/assessment budgets. Numeric complex patterns retain their existing refusal. REQ-009 remains In Progress; Core 1.81.17 and the public API are unchanged. [Contract and qualification](date-patterns/README.md).



## Packaged guidance reconciled after M1 - 19 November 2026

PR16package guidance is reconciled with merged M1. The0.6candidate supports bounded namespaces/form rules, QName assertions and zero-to-eight assertions; published0.5.0-beta.1 is unchanged. Earlier365/53prerelease planning and alpha.0.2example receipts remain historical. Current M1 source qualification is409(315+94), with94minimum-Core and42current-Core package cases. Release packaging remains secondary to specification coverage; no tag/controller/publication change. [Reconciliation](package-readme06-reconciled/README.md).


## M1 namespace candidate - 19 November 2026

The local M1 candidate adds namespace-aware expanded declaration names, qualified/unqualified local forms, QName assertion binding and zero-to-eight assertions within the finite decimal shape. All409source cases pass (315implementation/94public), including41authored clause-mapped cases and three real Core-session controls. Package-only94cases pass with Core1.81.2; a separate42case public lane passes with published Core 1.81.17. Retained124/23/33binary catalogs pass with onlySchema.dll replaced; these lanes overlap. No Core runtime/API/source-wrapper pin, published package, version/tag or release-controller change. [Evidence](m1-namespaces/README.md).


## Shared specification coverage priority - 19 November 2026

Owner priority is specification coverage and useful external application workflows across Bosak and Bosak.Schema. The shared24-area matrix separates bounded native behavior, legacy/descriptor support, refusal and unassessed work;365historical Schema case IDs are indexed without claiming conformance. M1 proposes namespace-aware decimal documents with optional assertions, followed by coherent named-type/attribute/datatype and structural slices. No runtime or release change. [Programme](specification-coverage/PROGRAM.md), [owner requirement](REQ-009-SPECIFICATION-COVERAGE.md).


## Bounded Unsupported-reason candidate - 19 November 2026

The local development candidate adds `NativeDecimalDiagnostic.UnsupportedReason` and the fixed `NativeDecimalUnsupportedReason` enum. Existing stage codes/messages, outcomes and grammar are preserved; categories describe one detected refusal and may be Unspecified. All365source cases pass (312 implementation/53public, including20new controls), as do53package-only cases and retained124/23 unchanged-binary replacement catalogs. These lanes overlap and are not additive. The54release and six workload-integrity controls pass. MinVer minimum advances to0.6 for this additive feature;0.6.0-alpha.0.2 is local/unsigned only. Published0.5.0-beta.1 and allCore1.81.2 pins remain unchanged. No commit/push, tag or publication. [Candidate](unsupported-reasons/README.md).


## Beta.2 gap assessment - 19 November 2026

A public-example beta.2 gap assessment finds no confirmed new beta.1 defect. Namespace support alone would not admit the existing sku/orders schemas. The proposed first bounded slice is clearer Unsupported reason categories, preserving stage codes, input-free diagnostics and current grammar; API/design acceptance and a concrete application priority remain pending. Beta.1 stays current; no implementation or release change. [Assessment](beta2-gap-assessment/README.md).


# Bosak.Schema Integration

24 November 2026: authorized batch slice3 adds attribute/assertion-free date complex simple-content restriction with distinct governing/atomic components and exact caller capacities. [Contract](date-complex-restriction/CONTRACT.md). Ten measured old results change without changing fixtures/IDs, including two unused-definition schemas whose string roots remain string-valued. No public API/Core/publication change.

24 November 2026: authorized batch slice2 adds named date restriction chains, closed forward references and inherited facet/timezone validation. [Contract](date-chains/CONTRACT.md). Six measured original results change; original inputs/IDs remain. Core 1.81.17, public API and publication boundaries remain unchanged.

24 November 2026: authorized specification batch slice1 adds bounded date bounds/explicitTimezone on Core 1.81.17. [Contract](date-bounds/CONTRACT.md); 25measured original results reconciled without changing stimuli/IDs. Full XSD1.1 and publication remain separate. Batch commit/push/PR/green-merge authorization persists for up to20slices.

24 November 2026: [bounded date enumeration production candidate](date-enumeration-implementation/README.md) adopts direct date membership with preserved timezone presence/original values on Core 1.81.17. Source4,874cases, package3,509public/20native, six examples and unchanged55type/408rowAPI qualify. Expanded sample16matches/113Unsupported/zeroerrors. Retained migration passes124/22/32behavior cases; two full historical catalogs retain their explicit old-Core pin assertion failures. REQ-009 remains In Progress; no publication.

24 November 2026: [isolated date-enumeration feasibility](date-enumeration-feasibility/README.md) passes428native controls and4,442regression results after three measured expectation updates. API55types/408rows unchanged; expanded sample16matches/113Unsupported/zero errors. Original container comments are already admitted; scalar comments remain refused. Production enumeration behavior and earlier sealed evidence are unchanged.

24 November 2026: [date-enumeration/value-equality contract](date-enumeration/README.md) prepared for review on the Core 1.81.17 baseline candidate. Proposed direct date restrictions preserve timezone presence and original typed representations; no implementation/adoption or new semantic execution is claimed. REQ-009 remains In Progress.

24 November 2026: the development candidate now requires **Core 1.81.17**. New qualification uses this single baseline; earlier two-pin evidence and published beta.1 remain historical and unchanged. [Dependency adoption](core-18117-baseline/README.md).

> Use schema services without activation and with explicit supported coverage.


## 1. Dependency and Availability

**Current release â€” 18 November 2026:** [Bosak.Schema 0.5.0-beta.1](https://www.nuget.org/packages/Bosak.Schema/0.5.0-beta.1) is published and independently verified. [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.5.0-beta.1), [scope and publication receipt](BETA1_RELEASE.md).

Build this source with .NET 10. The development project references Bosak XPath API/providers, XSLT and XQuery 1.81.17; earlier dependency-adoption and published beta receipts retain 1.81.2. Install the published package with `dotnet add package Bosak.Schema --version 0.5.0-beta.1`. Source builds use MinVer; the product release tag and later documentation/controller commits have distinct identities.

## 2. Compile and Validate

```csharp
using System.Xml.Linq;
using Bosak.Schema;

var options = SchemaCompileOptions.Default(XsdLanguageVersion.Xsd11);
var compiler = SchemaServices.CreateSchemaCompiler();
using var stream = File.OpenRead("schema.xsd");
var schema = compiler.Compile(stream, new Uri(Path.GetFullPath("schema.xsd")), options);
var result = SchemaServices.CreateValidationService()
    .Validate(schema, XElement.Load("candidate.xml"));
```

Always inspect compile/validation diagnostics and the [coverage status](FEATURE_REQUESTS.md). A successful supported assertion evaluation is not a claim of complete XSD 1.1 structural validation. The stream compiler prohibits DTD resolution; imports/includes require an explicit `ISchemaResourceResolver`. The caller owns its input stream/tree.

### Native scalar development profile

Use `NativeSchemaSession` for the bounded 0.6 development profile. Published
0.5.0-beta.1 retains its reviewed decimal-session scope.

| Integer route | Development behavior | Boundary |
|---|---|---|
| Built-in xs:integer | Exact BigInteger values | Supplied-digit, lexical and query-read capacities |
| Direct named/local anonymous restriction | Exact range facets, totalDigits and fixed fractionDigits zero | No chains, derived integer families, pattern or integer assertions |
| Named restricted local application attributes | Same integer facets on root and descendant uses | Existing owner/use counts and declared attribute rules |
| Owned scalar reads | Original named/anonymous type evidence and detached values | General native node-query/C45 acceptance remains separate |

[Integer contract and qualification](integer-restrictions/README.md) records
Unsupported capacity/profile refusal separately from Invalid facet violations.

## 3. Schema-Aware XSLT

`SchemaAwareXslt.CreateCompiler()` enables the existing schema-aware compiler path. Its directory overload preserves the existing resolver behavior; pass an appropriate directory and resource policy for your host. This path still uses the core's established `XmlSchemaSet` integration and does not turn it into a complete XSD 1.1 processor.

The [current Core integration guide](https://github.com/Fytala-Charles/Bosak/tree/main/integrations/Schema) builds an optional nonpackable source wrapper at an exact Schema revision. It does not install a new Schema NuGet package or make Core depend on this repository. The 135-case suite includes the standalone 124 cases, eight price/assertion cases and three caller stream/reader ownership cases; they are not 259 independent tests. Full structural XSD 1.1 validation remains incomplete.

## 4. Owned Native Decimal Workflow

The published **0.5.0-beta.1** provides owned `NativeDecimalSession` and `NativeDecimalDocument` APIs with explicit capacities/context, exact decimal reads and detached XML export. ADR009/010 are accepted for this bounded Schema application scope. Qualification passed 345 source cases (312 implementation/33 public),33 package-only cases and retained 124/23 binary lanes using Core 1.81.2. These catalogs overlap. [Release, exclusions and receipt](BETA1_RELEASE.md). Full XSD 1.1, general Core C45/ADR006 and production SLA acceptance remain separate.

```csharp
using Bosak.Schema;

var options = new NativeDecimalSessionOptions(256, 256, 1, 4, 1, 256, 256);
var episode = new NativeDecimalAssessmentContext(
    new DateTimeOffset(2026, 11, 17, 12, 0, 0, TimeSpan.Zero), 60);
var compiled = NativeDecimalSession.Create(File.ReadAllText("native-decimal.xsd"), options);
if (compiled.Outcome != NativeDecimalOutcome.Valid)
    throw new InvalidOperationException(compiled.Diagnostics[0].Code);
using var session = compiled.Value!;
var result = session.Assess(File.ReadAllText("native-decimal.xml"), episode);
if (result.Outcome == NativeDecimalOutcome.Valid)
{
    using var document = result.Value!;
    for (var index = 0; index < document.DecimalCount; index++)
        Console.WriteLine(document.ReadDecimal(index).ToInvariantString(256));
}
```

Use only the finite [grammar](NATIVE-DECIMAL-GRAMMAR.md). Instances and schemas are strings; the API takes no ownership of caller streams/readers. Operations on a session must be sequential. Dispose waits for admitted synchronous work and revokes owned access; detached values and XML remain usable. Inspect Invalid/Unsupported before using Value. Cancellation, invalid arguments, capacity exhaustion and lifecycle faults throw; they are not schema-invalid results. Read the [complete contract](NATIVE-DECIMAL-PUBLIC-API.md) before depending on diagnostics, disposal or numerical limits.

[Representative package-only invoice trial](BETA1_INVOICE_TRIAL.md) exercises the public fixture with exact scalar/export and refusal/recovery checks. It does not establish production acceptance or full schema/XPath coverage.

## 5. Activation Migration

Historical 15 November internal checkpoint (superseded for public entry by the [current contract](NATIVE-DECIMAL-PUBLIC-API.md)): use the [decimal session profile](NATIVE-SESSION-PROFILE.md). It defines a future explicit assessor-bound scalar route and twelve paired planned acceptance groups. The public bounded decimal factory is available in0.5.0-beta.1; broader component/provider adoption remains outside that contract.

Remove `License.Activate(...)` from new applications. Existing binaries can retain that call: the public shim ignores the supplied value, stores no credential and never contacts a service. `IsActivated` is always true; `Current` is a perpetual Apache compatibility marker. It grants no entitlement to any other Fytala product. `GracePeriod`, `ActivatedLicense`, `LicenseTier` and `LicenseValidationException` remain legacy compatibility shapes, without schema access enforcement.

The public source contains no internal HMAC/product key, signing implementation, key issuer, billing pipeline or private deployment configuration. Those remain private infrastructure. Do not use the shim to authorize another product.

## 6. Version History and Limitations

| Date | Change |
|---|---|
| 2026-11-18 | Beta.1 published on NuGet.org and GitHub Releases; bounded ADR009/010 accepted; signed payload and registry-only consumer verified |
| 2026-11-17 | Local0.5 prerelease package review:272 source cases,23 repeated package cases and124 retained legacy binary cases pass; seven additive public types; package-only README correction; no publication |
| 2026-11-17 | Public owned decimal entry candidate, explicit options/context, fixed diagnostics, deterministic lifecycle controls and separate consumer; 272 solution cases; Core remains 1.81.2, development minimum 0.5, no publication |
| 2026-11-15 | Adapter committed as 939ba9a; internal owned-facade prototype and public proposal delivered; default component lookup names now throw ArgumentException; 243 tests, audited Release build and official docs check pass |
| 2026-11-15 | Backend committed as aba6967; internal native authority/advisor/input/lifetime adapter and sequential runner delivered with 20 cases; 227 standalone tests pass; public API/package pins unchanged |
| 2026-11-15 | Internal native decimal backend and finite grammar delivered; 76 backend cases and 207 total standalone tests pass; public APIs/package pins unchanged; authority/advisor/session qualification pending |
| 2026-11-15 | Published Core `$value` transport probe passes seven cases; 131 standalone tests pass. Test-only issuance, not native assessment; [receipt](native-session-probe/2026-11-15/README.md) and [specification basis](NATIVE-DECIMAL-SPECIFICATION-ADOPTION.md) recorded |
| 2026-11-15 | First native decimal session profile defined with proposed ADR-009; implementation and qualification pending; no API, dependency or runtime change |
| 2026-11-09 | Core 1.81.2 dependencies merged in Schema PR #1; 124 existing regression cases and separate source/binary compatibility evidence retained |
| 2026-11-09 | Core optional source wrapper refreshed to merged Schema c953ebe in Core PR #472; 135 cases and typed-price example pass, with exact LF/CRLF input hashes |
| 2026-10-30 | REQ-009 decision evidence (ADR-005/006, ADR-001/002, XSD 11_SOURCE_AUDIT, XSD 11_GAP_MATRIX, XSD 11_S4_DESIGN_PREP, SEAM_DESIGN, XSD 1.1 design handover) transferred from the private repository with dated historical-context notes; all source references to docs/ADR-005 and docs/XSD 11_S4_DESIGN_PREP.md now resolve |
| 2026-10-30 | REQ-009 S5c: open-content wildcards record the XSD 1.1 negative constraints notNamespace/notQName with explicit representation diagnostics (BSK-XSD-016); content-model wildcards remain explicit BSK-XSD-003; 124 tests pass |
| 2026-10-29 | Owner-approved Apache-2.0/public schema-only source, activation-free factories and credential-free compatibility shim; 114 tests pass |
| Before transition | Private proprietary development, preserved separately with its original Git history |

Public factory/type signatures are retained, with the intentional licensing behavior change documented above. The separate dependency-adoption dossier records the exercised unchanged-Schema/test-binary replacement lane. It does not certify arbitrary previously compiled consumers or full schema-session ABI/provider acceptance.

*Last updated: 2026-11-27*


## M2A scope proposal - 19 November 2026

M1 is merged (Schema PR17/Core PR504), with packaged guidance reconciled in Schema PR16. The next [bounded named-complex-type proposal](m2a-named-types/PLAN.md) defines QName references, component reuse, actual Core identity/atomization and explicit refusal controls. Planning only; no runtime/API/pin/publication change or additional passed-test claim. REQ-009 remains In Progress.


## M2A implementation candidate - 19 November 2026

The [named-complex-type slice](m2a-named-types/README.md) is locally implemented and qualified:465source cases(320implementation/145public),145minimum-Core package cases,52current-Core cases and retained124/23/33binary catalogs pass; scopes overlap. Up to16global types and16root declarations, full expanded-name lookup, eager unused-type checks, shared type identity and original Core facts are supported within the decimal-only profile. No Core engine/API/pin or published package/controller change. REQ-009 remains In Progress; broader M2 datatypes/facets/attributes and official W3C qualification remain pending.


## M2B decimal restriction proposal - 19 November 2026

M2A merged in PR18 at6861c04. The next [named-decimal restriction proposal](m2b-decimal-restrictions/PLAN.md) defines direct xs:decimal simple types, selected range/digit facets, actual Core provenance and distinct capacity/Invalid/refusal gates. Planning only: no new runtime/API, semantic adoption, passed-test count or publication. Broader datatypes and attributes follow in separate slices; REQ-009 remains In Progress.


## M2B implementation candidate - 19 November 2026

The [adopted decimal-restriction slice](m2b-decimal-restrictions/README.md) implements named simple types directly based on xs:decimal and six selected range/digit facets, with named original Core provenance.534source cases(324implementation/210public)pass; source/package/retained qualification is recorded in the dossier with overlapping lanes kept separate. Combined16global type ceiling; explicit facet integer capacity256. Named nondecimal types, restriction chains, other facets and attributes/imports remain excluded. No Core engine/API/pin or release/publication change; REQ-009 remains In Progress.


## M2C datatype and owned-value proposal - 19 November 2026

M2B merged in PR19 atfbb4c13. The [next datatype proposal](m2c-builtin-datatypes/PLAN.md) stages strings with an additive owned scalar facade, then Boolean/integer, followed by selected string facets and attributes. Existing DecimalCount/ReadDecimal semantics stay bounded to decimals. Planning only: no new API, datatype adoption, runtime, passed-test count or release change. Exact surface/contract and published-Core feasibility proof are required before implementation. REQ-009 remains In Progress.


## M2C1 concrete surface and Core feasibility - 19 November 2026

The [API review package](m2c-builtin-datatypes/api-review/README.md) and [proposed ADR011](ADR-011-owned-native-scalar-facade.md) define an additive ten-type string/decimal facade without changing old decimal semantics.14synthetic public transport cases pass separately on signed Core1.81.2 and1.81.17, with18package signatures/source/payload identities verified. No new Schema validation or API implementation/acceptance, engine/pin or publication change. Scalar provenance is snapshot-bound; complete-container views are operation-local. Actual mixed Schema node/facade qualification and exact string semantic adoption remain next; REQ-009 is In Progress.


## M2C1 string/decimal implementation candidate - 19 November 2026

The [adopted string/decimal facade](m2c-string-facade/README.md) adds the ten reviewed public types under explicit opt-in and shares the existing owner/gate/cleanup path.614source cases(334implementation/280public)pass, including47authored string cases,23public contract controls,6mixed lifecycle and4actual Core/writer controls. Primitive string text is preserved with explicit UTF16capacity; typed reads retain original facts internally and bounded export preserves parsed CR references on reopen. NativeDecimalSession remains decimal-only. No Boolean/integer/facet/attribute/import expansion, Core engine/pin or release/publication; REQ-009 and overall API/C45 acceptance remain In Progress.


## M2C2 Boolean implementation candidate - 19 November 2026

M2C1 merged in PR20 at16355ea; fresh main CI passes614source cases and54release controls. The [bounded Boolean candidate](m2c-boolean/README.md) adds Boolean=3 and a checked BooleanValue getter to the opt-in facade, actual Boolean provenance/atomization and a fixed256code-unit lexical ceiling before XML-whitespace collapse.671source cases(340implementation/331public)pass locally, with intentional prior-refusal deltas recorded separately. Legacy decimal facade unchanged; Boolean assertions/restrictions and integer support remain excluded. No Core engine/pin or release/publication change; REQ-009 and overall API/C45 acceptance remain In Progress.

## M2C3 exact integer implementation candidate - 19 November 2026

M2C2 merged in PR21 at20cc520; fresh main CI44602002427 passed671source cases and54release controls. The [bounded integer candidate](m2c-integer/README.md) admits built-in xs:integer (a decimal restriction, not a primitive datatype), checked detached BigInteger values and original integer provenance/atomization.748source cases(347implementation/401public)pass locally. Raw lexical ceiling256UTF16code units; MaxNativeCoefficientDigits includes supplied leading zeroes, excludes sign and is enforced before normalization. Existing separate query digit limits can refuse a read without poisoning export/smaller reads. Legacy decimal facade remains decimal-only. Integer assertions, derived families and named integer restrictions/facets remain excluded. Local qualification is not a new release, official W3C-suite conformance or general API/C45 acceptance; no Core engine/pin/controller/publication change. REQ-009 remains In Progress.

## M2D1 named string restriction candidate - 19 November 2026

M2C3 merged in PR22 at014cb28; fresh main CI44609515923 passed748source cases,54release controls and6workload controls. The [named string candidate](m2d-string-restrictions/README.md) adds opt-in direct xs:string restrictions with length/minLength/maxLength and enumeration.837source cases(355implementation/482public)pass locally. Length counts Unicode scalar values; UTF16leaf/enumeration representation limits stay distinct. Exact ordinal enumeration preserves parsed whitespace and Unicode sequence, including XML-normalized facet attributes; duplicate entries are admitted under a16entry ceiling. Named original typed facts/provenance remain; no public API member change. Legacy decimal facade, decimal sibling constraints and assertions remain unchanged. Pattern/regex, whitespace overrides, restriction chains and string assertions remain excluded. REQ-009 stays In Progress; no Core engine/pin or release/controller/publication change or general API/C45 acceptance.

## M2E1 root attribute contract proposal - 19 November 2026

M2D1 merged in PR23 at098fdaf; fresh main CI44614488088 passed837source cases,54release controls and6workload controls. The [root attribute contract](m2e-attributes/CONTRACT.md) and [ADR012](ADR-012-owned-root-attribute-reads.md) propose required/optional local root attributes with separate AttributeCount/ReadAttribute and detached namespace/local-name/scalar entries, preserving leaf indexes.27public-only synthetic Core probes pass on each signed1.81.2/1.81.17 lane, including original attribute facts/provenance and foreign/lifetime refusals. Those overlapping feasibility controls are not new Schema cases or attribute validation. Product source/API/pins and delivered837suite remain unchanged. New API/semantic adoption, actual native validation/atomization and consumer/retained qualification remain required; general API/C45 acceptance and registry publication are not inferred. REQ-009 stays In Progress.

## M2E1 root attribute implementation candidate - 19 November 2026

The [adopted root attribute slice](m2e-root-attributes/README.md) implements the concrete ADR012 proposal locally on098fdaf.950source cases(372implementation/578public)pass, including all837prior outcomes unchanged. Only opt-in local required/optional root attributes are admitted; separate AttributeCount/ReadAttribute and detached NativeAttributeValue name/scalar entries preserve existing leaf indexes. Declaration-order indexing skips absent optionals, distinguishes false/zero/empty, respects namespace forms/XML normalization and uses original native typed facts/provenance. Scalar representation/query/cache and ownership/cancellation/cleanup/export rules remain. Legacy decimal facade, no-attribute root refusal and leaf-attribute exclusion stay unchanged. Defaults/fixed/global refs/groups/wildcards/attribute assertions remain excluded. Local qualification is not hosted CI/new publication or general API/C45 acceptance; no Core engine/pin/controller change. REQ-009 remains In Progress.

## Decimal simple-content root candidate - 20 November 2026

PR24 merged atd4eca99; main CI44689935935 passed950source/54release/6workload controls. The [adopted decimal simple-content slice](decimal-simple-content/README.md) locally adds HasRootScalar/ReadRootScalar, preserving leaf/attribute indexes.1036source cases(386implementation/650public)pass with all950prior outcomes unchanged. Direct xs:decimal/admitted named decimal bases and current root attributes support the isolated unchanged PriceType; the full orders fixture still refuses its other unsupported definitions. Complex root annotation/governing provenance stays distinct from actual decimal atomic type; complex status is independent of no-typed-value, and root string-value uses schema whitespace collapse. Existing element-only FOTY0012, original facts, capacity/cache/gate/disposal and detached export semantics remain. Restriction/complex-base chains, other base families, nested/mixed content and simple-content assertions remain excluded. REQ-009 stays In Progress; no Core engine/pin, new release or general API/C45 acceptance.


## Bounded nested-sequence proposal - 20 November 2026

PR25 merged at c34e9fe; fresh main CI44695518279 passed 1,036 source cases,
54 release controls and six workload controls. The [nested-sequence proposal](nested-sequences/PLAN.md)
defines acyclic named/anonymous element-only nesting, finite occurrences and an
internal terminal-scalar projection preserving existing flat indexes. Proposed
limits are depth 4, 64 expanded element nodes and 16 terminal scalar occurrences
per root. Root attributes remain separate; nested attributes/simple content,
choice/all, recursion, unbounded repetition and nested-profile assertions remain
excluded. Planning only: no new implementation, API, semantic adoption, passed
feature count, Core pin or publication. REQ-009 remains In Progress.


## Nested transport feasibility and semantic adoption - 20 November 2026

The [nested dossier](nested-sequences/FEASIBILITY.md) records 50 public-only synthetic controls per signed
Core1.81.2/1.81.17 lane (13 new, 37 inherited), 18 package signature/source/payload
checks and an actual pre-implementation Schema refusal. These are transport and
baseline controls, not new product cases or nested validation. A separate exact
Structures/XDM adoption now precedes production changes. All production files,
the 1,036-case source catalog, public API and Core pins remain unchanged. Actual
nested assessment and terminal-only projection implementation are next; REQ-009
remains In Progress. No commit/push or publication.


## Nested-sequence implementation candidate - 20 November 2026

The [adopted nested-sequence candidate](nested-sequences/README.md) locally implements acyclic named/
anonymous element-only nesting, finite occurrence rules and separate terminal
scalar reads. Existing root attributes/scalar datatypes are reused; complete
original element facts include containers, while ScalarCount/ReadScalar exclude
them. All 1,036 prior source outcomes remain unchanged. The full local suite is
1,125 cases (395 implementation/730 public), including 76 authored nested cases,
four public operation controls and nine actual provider/lifecycle controls.
Depth 4, 16 terminal scalars, defensive 64 element nodes and 16 local anonymous
types are explicit profile ceilings. Nested attributes/simple content, choice/all,
recursion, unbounded repetition and assertions in nested schemas remain excluded.
No new public API, Core pin or published package/controller change; REQ-009 and
general API/C45 acceptance remain In Progress. Package/retained/API evidence is
recorded separately in the candidate dossier, not inferred from source tests.


## Nested container attribute proposal - 20 November 2026

PR26 merged at3e067cd; fresh main CI44706432874 passed1,125source cases,
54release controls and six workload controls. The [nested-attribute proposal](nested-attributes/PLAN.md)
and proposed ADR014 define separate descendant reads plus immutable owner-element
paths, preserving existing root/terminal indexes. Reuse current local attribute
semantics on nested element-only complex containers, with64potential attribute
uses including root/optional expansions. Planning only: no runtime/API, semantic
adoption or new passed product case. Nested simple content/leaf attributes remain
excluded. REQ-009 and general API/C45 acceptance remain In Progress; published
beta.1, Core pins and release controller are unchanged.


## Nested attribute feasibility and before-code adoption - 20 November 2026

The [nested attribute evidence](nested-attributes/FEASIBILITY.md) records69public-only controls per signed
Core1.81.2/1.81.17lane (19new/50inherited),18signature/source/payload identities
and four actual pre-implementation Schema/API controls. Exact node/fact binding
rejects authentic same-authority facts swapped across owners. Path prototypes
are detached locators, not facade implementation or authority. Separate dated
Structures/Datatypes/XML/XDM semantic adoption now precedes production edits.
Product source/API and1,125source catalog remain unchanged; broader API/C45,
official suite and publication acceptance remain separate. REQ-009 is In Progress.


## Owner-aware nested attribute candidate - 20 November 2026

The [adopted nested-attribute candidate](nested-attributes/README.md) implements separate descendant
reads and detached immutable owner-element paths with unchanged root/terminal
indexes. Source1,200cases(404implementation/796public)pass:1,123prior outcomes
unchanged, exactly NS-049/NS-075former refusals deliberately admitted,75new cases.
Original owner/path/index/name checks precede fact publication; aggregate64uses
include root/optional/repeated branches, with16perowner and existing nested limits.
Three additive members/no new public type; nested simple content and scalar-leaf
attributes remain excluded. Package/API/retained proof is separate from source
counts. REQ-009 remains In Progress; no Core pin or publication/controller change.


## Nested decimal simple-content proposal - 20 November 2026

PR27 merged at32f8214; fresh main CI44726412611 passed1,200source cases,
54release/sixworkload controls and documentation hygiene. The [next proposal](nested-simple-content/PLAN.md)
and proposedADR015 define complex decimal simple-content terminals in existing
ReadScalar order, original complex/atomic provenance and depth4three-segment
attribute-owner paths, with unchanged root reads/budgets and zero public API delta.
Planning only: no production change, semantic adoption or new passed feature case.
Potential NS-062/NA-046compile admissions need explicit before-code baselines and
instance outcomes. REQ-009/generalAPI/C45 remain In Progress; publishedbeta.1 and
Core pins/controller unchanged.


## Nested decimal simple-content implementation - 20 November2026

The [adopted nested decimal candidate](nested-simple-content/README.md) implements direct decimal/named-decimal
complex scalar-bearing terminals and existing owner-aware attributes.1,255source
cases(415implementation/840public)pass;1,198prior unchanged, exact NS-062/NA-046
compile admissions now have Invalid supplied instances,55new controls. Root reads
and existing valid indexes remain separate. Complex/atomic provenance, normalized
node text versus lexical export and depth4three-segment owners are explicit;
original budgets and zero public API delta remain. Signed Core feasibility and
adoption precede implementation; compatibility/retained/API evidence is separate.
No Core pin/controller/publication change; REQ-009/generalAPI/C45 stay In Progress.

## Upstream conformance pilot â€” 20 November 2026

20 November 2026: the unchanged PR28 engine was measured against a frozen,
clause-mapped upstream XSD 1.1 pilot (21 cases / 15 groups / 42 original files).
All 21 are Unsupported: 16 during compilation and five during assessment;
zero Valid/Invalid comparisons means no positive conformance claim. Source
regression remains 1,255 passing cases (415 implementation / 840 public), with
10 separate harness integrity controls. No engine/API/Core pin or release change.
Next: adopt a scoped schema-location hint policy under an explicitly supplied
schema, keeping xsi:type separate, then assess anonymous decimal/string restrictions.
[Pilot and gap evidence](conformance-pilot/README.md). REQ-009 remains In Progress.

## Explicit-schema location hints â€” 20 November 2026

The opt-in NativeSchemaSession preserves exact xsi location-hint attributes
without fetching them or changing the explicitly supplied schema. Legacy decimal
refusals and xsi:type/nil refusal remain unchanged. Original parsed hints are
exported but do not enter typed application-attribute indexes; built-in hint PSVI
is outside this bounded policy. All 1,255 previous source outcomes are unchanged;
47 new public cases give 1,302 passing tests (415 implementation / 887 public).
The unchanged upstream pilot advances to one validity match / zero mismatches /
20 Unsupported / zero errors; four invalid xsi:type cases remain Unsupported.
One case is not whole-suite conformance. No API/Core pin or publication change.
[Adoption and qualification](schema-location-hints/README.md). REQ-009 remains In Progress.

## Anonymous restriction adoption ? 20 November 2026

PR29 merged at1438f719863d0c13f976f1b0eb683e146a3511e5 with the exact reviewed tree.
Main CI44752564556 passes1,302source cases(415implementation/887public), release
refusal controls, six workload controls and documentation hygiene. The next
anonymous local decimal/string restriction adoption is recorded before production
edits. Anonymous identity/provenance transport requires feasibility qualification;
no implementation or new upstream matches yet. NS-051 and six original upstream
eligibility targets are pinned, preserving integer and other profile exclusions.
[Adoption and qualification plan](anonymous-simple-restrictions/README.md). REQ-009 remains In Progress.

## Anonymous restriction feasibility â€” 20 November 2026

Before-code public Core feasibility passes90controls per separately restored
signed1.81.2/1.81.17lane(13newanonymous/77inherited), with18package signatures
and source/archive/cache/runtime identities verified. Original anonymous simple
type handles survive node atomization/direct reads, repeated/distinct identity,
foreign refusal and expiry. Six separate actual Schema baseline controls pass;
anonymous types still refuse. No production/API/pin/package or upstream outcome
change. Native implementation and source/package/retained qualification remain.
[Before-code evidence](anonymous-simple-restrictions/FEASIBILITY.md). REQ-009 remains In Progress.

## Anonymous restriction implementation â€” 20 November 2026

Anonymous local decimal/string restrictions are locally implemented under the
original adoption: shared facets, original unnamed identities and combined16local
definition budget. Source1,373passes(421implementation/952public),1,301prior
unaffected/NS-051adopted admission/71new. Package-only952minimum/952current and
retained124/23/33pass with exact signature/payload checks. Frozenpilot now7matches,
14Unsupported,0mismatches/errors; six targeted cases advance unchanged. Public
API52types/392rows unchanged. Owned scalar reads are qualified; native general
node queries remain refused and legacy null-QName data(.) is unqualified.
No Corepin, published beta.1, tag/controller or generalC45/full-XSD acceptance change.
[Implementation and qualification](anonymous-simple-restrictions/implementation/README.md). REQ-009 remains In Progress.

## Specification priorities after PR30 ? 20 November 2026

PR30 is merged at5bfbb1e798cdf18bac6ac7bb15705b1a0e50bc65 with the exact reviewed
a637a5d tree. The remaining frozen14Unsupported cases comprise10schema compile
refusals and4instance refusals; the pilot stays7validitymatches/0mismatches/errors.
Next recommendation is bounded direct integer restrictions, followed by separately
contracted typed-node integration and other ranked gaps. The integer contract is
proposed only: no adoption, engine change or new outcomes. GeneralCoreC45/query
acceptance remains separate; published beta.1 and all Core pins remain unchanged.
[Ranked gaps and next contract](specification-next/README.md). REQ-009 remains In Progress.

## Integer restriction implementation â€” 20 November 2026

Bounded direct named/anonymous xs:integer restrictions are locally qualified:
exact BigInteger bounds/totalDigits/fixedfractionDigits0, including named root
and descendant attribute uses. Source1,482passes(427implementation/1,055public),
1,371prior unaffected/twoadopted admissions/109new. M2B-54legacyrow stays unchanged;
its separate opt-in payload becomes Invalid. Package-only1,055minimum/1,055current
and retained124/23/33pass; all18Core signatures/payloads and API52types/392rows
verify. Frozenpilot9matches/12Unsupported/0mismatches/errors, exactlytwointeger
validity advances with unchanged fixtures. No Corepin, publicAPI, query-profile,
publishedbeta.1/tag/controller or generalC45/fullXSDacceptance change.
[Adoption and qualification](integer-restrictions/README.md). REQ-009 remains In Progress.

## Original-node data contract proposal ? 20 November 2026

PR31 is merged at43f14dbf56c36e5185e705af901678c42c8d1aff with the exact reviewed
21939a1tree. Main CI44774979540 passes1,482source(427implementation/1,055public),
release controls, sixworkload and documentation hygiene. The next proposed API
is a separate owned original-node data session, not arbitrary XPath. It binds
released Core's exact original-node-data profile before native assessment,
resolves original element/attribute targets, and returns detached scalars. Old
scalar guards/episodes remain unchanged; feasibility/adoption/API review pending.
Frozenpilot9matches/12Unsupported unchanged. No production/API/Corepin or
published beta.1/tag/controller change, and no new generalC45/PSVI acceptance.
[Contract, proposed API and qualification](typed-node-contract/README.md). REQ-009 remains In Progress.

## Actual native node-data feasibility â€” 20 November 2026

Actual native original-node data feasibility passes73controls per signed
Core1.81.2/1.81.17lane and eight before-code controls. The isolated two-file
candidate preserves all1,482existing named test outcomes on minimum Core and
API52types/392rows;18Core signatures/payload identities verify. Native nodes need
the guarded original-fact interface in addition to explicit provider mode/context.
Core FOTY0012 is InvalidOperationException; proposed facade mapping/adoption/API
review remain pending. Production source/guards/API/Corepins and frozen9/12pilot
are unchanged; this is native transport feasibility, not new XSD conformance.
[Native evidence and remaining decisions](typed-node-contract/FEASIBILITY.md). REQ-009 remains In Progress.


## Original-node scalar data (0.6 development candidate)

`NativeSchemaNodeDataSession` is a separate owned session for fixed original-node
atomization. Create it with existing explicit `NativeSchemaSessionOptions`, then
Assess with `NativeSchemaAssessmentContext`. A valid assessment returns an owned
`NativeSchemaNodeDataDocument`. `ReadElement(ImmutableArray<int>)` selects original
element-child indexes (empty selects root, maximum three segments).
`ReadAttribute(ownerElementPath, namespaceUri, localName)` selects a present original
attribute by expanded name. Both return one detached `NativeScalarValue`.
`ExportXml` returns bounded parsed lexical XML. Dispose documents and session.

The existing bounded schema grammar and native scalar families apply. Element-only
containers refuse reads with NotSupportedException carrying FOTY0012. Default paths,
invalid names and missing targets throw documented argument exceptions; query/cache
capacity and unassessed hint attributes are Unsupported read operations, not Invalid
instance assessments. Operations are sequential; overlap is refused and disposal
waits for admitted synchronous work. No expression, raw node, provider authority,
callback, general XPath, list/nil support or transferable PSVI is exposed.

This additive API is implemented locally for review. ADR-016 owner API acceptance,
general Core C45 and full XSD 1.1 conformance remain pending. Published 0.5.0-beta.1
and the existing decimal/scalar facades are unchanged. See [implementation adoption](native-node-data/ADOPTION.md).


## Owned node-data qualification ? 20 November 2026

Local candidate on base `43f14dbf56c36e5185e705af901678c42c8d1aff` passes
1,615 source cases (503 implementation / 1,112 public), preserving all 1,482 prior
named outcomes. Package-only minimum Core 1.81.2 passes 1,112; Core 1.81.17 passes
1,111 shared cases plus its explicit current-version check. The deliberately
minimum-version-only surface test is excluded only from that current lane.
Retained 124/23/33 unchanged callers pass with only Schema.dll replaced. Counts
overlap. All 392 prior public surface rows are preserved; two sealed owned types
add nine rows (54 types / 401 rows total). Frozen pilot remains 9 matches / 12
Unsupported / zero mismatch or harness error. No new XSD expectations or grammar.

The local unsigned package is `0.6.0-alpha.0.19`; published beta.1, Core source/pins,
release controllers and tags are unchanged. The earlier sealed proposal and
feasibility packets are unchanged. Owner API acceptance/ADR-016 and delivery
remain pending. No commit or push has been performed for this candidate.


## Owned node-data contract review ? 20 November 2026

The local code/API self-review found no blocking implementation issue. The current
review addendum supersedes the sealed original ADR's historical pending-implementation
wording; ADR-016 owner acceptance and explicit commit/push/PR authorization are
still pending. Qualification and sealed packets are unchanged. [Review and prepared delivery](native-node-data-review/README.md).


## Bounded ADR-016/API accepted ? 20 November 2026

The owner accepted the reviewed two-type/seven-method owned original-node data
contract and authorized commit, push and PR delivery. This dated acceptance
supersedes historical pending-owner-acceptance wording in the sealed ADR/proposal,
feasibility, implementation and review packets; those originals remain unchanged.
All qualified source/binary identities remain unchanged. General C45/ADR006,
full-XSD/general XPath and release/publication decisions remain separate.
[Owner acceptance](<native-node-data-acceptance/README.md>).


## Bounded string assertions (0.6 development)

The opt-in scalar and owned node-data sessions admit string equality assertions
on declared immediate children of flat complex content. Primitive and existing
named/anonymous string restrictions use exact parsed string values. Quoted XPath
literals support doubled quote escaping. `eq`/`ne` require at most one value per
operand; multiple values make assessment Invalid. `=`/`!=` test whether any pair
matches the comparison; an empty operand gives false. Equality uses codepoint
semantics, without trimming, case folding or Unicode normalization.

Existing exists/empty/count checks now accept string children, including present
empty strings. They compose with existing decimal comparisons and and/or under
the original namespace and capacity rules. Attribute expressions, nested
assertions, string ordering, Boolean/integer operands, general XPath and
configurable collation remain outside this slice. The decimal-only facade keeps
its previous grammar. False assertions publish no document or native facts.

See [bounded string assertion evidence](string-assertions/README.md) for adoption, seven explicit authored admissions and qualification.
The frozen W3C fixtures/expectations are unchanged. No public API, Core source/pin,
release-controller, tag or published-package change is included.


### String assertion qualification ? 20 November 2026

The local string-assertion candidate passes 1,886 source cases (520 implementation /
1,366 public), including 271 added controls and seven explicitly recorded authored
admissions. Both package-only Core lanes pass 1,366; retained 124/23/33 callers
pass, with no public API delta (54 types / 401 rows). Nine pure-string controls
agree with published minimum Core. The unchanged frozen pilot is now 10 matches /
11 Unsupported / zero mismatch or harness errors. Counts overlap. Core pins and
published beta.1 stay unchanged; alpha.0.20 is local unsigned qualification only.
No commit/push has been performed. See [string assertion evidence](string-assertions/README.md).


### String assertion delivery review ? 20 November 2026

Local code/contract review found no blocking implementation issue. The six sealed
packets, qualified source/binary identities, exact seven authored admissions and
unchanged frozen corpus verify. Other 180 rows in the three amended fixture files
are unchanged. PR title/body are prepared; explicit commit/push/PR authorization
is pending. No implementation or qualification result changed in this review.
[Review and prepared delivery](string-assertions-review/README.md).


### String assertion delivery authorized ? 20 November 2026

The owner approved commit, push and open PR for the reviewed bounded slice.
The qualified implementation and sealed evidence are unchanged. Earlier pending
statements are historical; merge and publication remain separate.
[Delivery authorization](string-assertions-delivery/README.md).


### PR33 lifecycle-test correction ? 20 November 2026

The initial hosted run failed two pre-existing lifecycle entry waits under
concurrent blocking-worker load. Dedicated test-only workers now run the same
barrier protocol across eight lifecycle classes; assertions/timeouts are unchanged.
All25focused lifecycle and1,886full source cases pass with unchanged named outcomes.
Product source/API and prior package/pilot/signature evidence are unchanged.
[Original failure and correction](<string-assertions-ci/README.md>).


## Next bounded xsi:type contract ? 20 November 2026

PR33 is merged at b1759d22761587b2abe507d12aacf3f5b6b33535; main CI44819529110
passed 1,886 source cases and supporting controls. The next slice is a proposed
instance-type contract, not an implementation or new admission. It covers exact
type identity and current same-family direct restrictions, with explicit QName
resolution, component derivation and separate original declaration/declared type /
effective governing type. Cross-family and new complex projections are deferred.

Static review records all 51 built-in names to distinguish absent names from known
unsupported types, both pinned Core contracts, four original negative pilot cases,
33 well-formed proposed payloads and 27 scenario gates. These are planned controls,
not executed product tests or new pilot matches. Current frozen results stay
10 matches / 11 Unsupported/zero mismatches or harness errors. Next gate is actual
native feasibility on both Core pins, then separate adoption before source edits.
[Contract and qualification plan](<xsi-type-contract/README.md>).


## Actual native xsi:type feasibility ? 21 November 2026

An isolated copied-source candidate passes 169 controls on each pinned Core version
(96 type-selection controls plus 73 retained original-node controls). It preserves
original declaration D/declared T and supplies effective governing G to guarded
facts, annotations and atomic evidence; selected facets are enforced and failed
requests publish no facts. Fixed node-data operations still refuse ReadTypedValue;
separate native typed-identity sessions prove that route without rebinding origins.

The unmodified source comparison has 1,882 passes and four expected xsi:type=true
Unsupported-to-Invalid differences. With exactly four scratch-only expectation
changes, all 1,886 stable source cases pass. Production tests/fixtures are unchanged.
All 18 Core signatures/source/cache/runtime identities verify; public API remains
54 types / 401 rows. These lanes overlap and are not a new product test count.

Production src/tests/tools/configuration and the sealed original proposal remain
unchanged. No new pilot/package/publication/commit/push. Original pilot remains
10 matches / 11 Unsupported / zero mismatches or harness errors. Next: record
production semantic adoption, implement the measured mapping, then full consumer,
retained-binary and frozen-pilot qualification. ADR017 review remains separate.
[Native feasibility and preserved iterations](<xsi-type-contract/FEASIBILITY.md>).


## Bounded xsi:type production candidate - 21 November 2026

The two mixed owned facades now admit same-component requests and existing direct
same-family restrictions using instance-scoped QNames and an immutable compiled
base graph. Original D/T remain distinct from effective G; selected facets,
annotations and original atomic provenance agree. Failed requests publish no facts.
Legacy decimal-only refusal and the54-type/401-row public API remain unchanged.

Qualification:2,024source passes(550implementation/1,474public),1,474package-only
passes per Core1.81.2/1.81.17,30overlapping current-package native controls and
retained124/23/33passes. Four authored absent-type expectations are explicitly
reconciled. The unchanged frozen pilot now measures14matches/7Unsupported/zero
mismatches or harness errors; positive selected restrictions are tested separately.
Signed dependencies and published beta.1 baseline verify. These lanes overlap.

Production adoption is recorded; original proposal/feasibility dossiers remain
historical. ADR017 owner review and Git delivery remain pending. Published beta.1,
Core pins and release controller are unchanged. No commit/push/publication.
[Implementation qualification](<xsi-type-contract/implementation/README.md>).


## PR34 merged and next specification gaps - 21 November 2026

PR34 is merged as ee32ac81c7a704c95647b121d1cde23cfa32dcbd; its tree equals the
reviewed9d48071 tree. Main CI44871576728 passes2,024source tests(550/1,474),
release controls, docs and workload integrity. Existing bounded xsi:type scope,
API and publication boundaries remain unchanged. No new package/pilot measurement.

The seven frozen Unsupported cases span four schemas. The next proposed slice
is schema namespace/form declarations: review relative namespace-name support
and admit legal attributeFormDefault without requiring application attributes.
One such gate currently masks the assert006 family's independent integer content,
complex restriction and inherited assertion gaps. Decimal complex simple-content
restriction follows; context-item/nested assertions remain separate. Analyse
original inputs and record exact adoption before implementation; no forecast pass
count or full-conformance percentage. This step changes documentation only.
[Merge receipt, ranked gaps and next contract](<post-xsi-type/README.md>).


## Namespace/form development candidate - 21 November 2026

The mixed owned facades now accept bounded relative target namespace references
as exact strings, with no URI resolution/normalization/acquisition. Legal schema
attributeFormDefault no longer requires application attribute uses. Explicit
assertion-default URI literals and legacy decimal-only limits/diagnostics remain
unchanged. Actual adoption follows31native controls per signed Core pin.

Final qualification:2,143source passes(581implementation/1,562public),1,562public
package-only passes per Core1.81.2/1.81.17,31overlapping current-package native
controls and retained124/23/33. Two authored expectation admissions are recorded;
the prior2,024stable source IDs remain. API54types/401rows has zero delta, and
18Core signatures/source/runtime identities plus signed beta.1 verify. Frozen
pilot16matches/5Unsupported/zero mismatch/harness errors; assert006 remains
Unsupported at its next assertion gate. All lanes overlap; no full-XSD percentage.

One production source file changes. Local unsigned alpha.0.25 is qualification
only; no commit/push, Core pin, tag/controller or publication change. Next after
review/delivery: bounded decimal complex simple-content restriction. Original
post-xsi-type proposal remains historical; corrected schema representation section
is Structures3.17.2. [Contract, adoption and receipts](<namespace-form/README.md>).


## PR35 merged; decimal complex restriction contract - 21 November 2026

PR35 merged as7ce8ada7ca78a77a13e07151b199639fa757317a, exactly preserving the
reviewed313fc1c tree. Main CI44884962349 passes2,143source tests(581/1,562),
release/docs/workload checks. Existing frozen qualification remains16matches/
5Unsupported/zero errors; no new package, controller/pin or publication change.

The next bounded contract proposes one direct attribute-free/assertion-free decimal
complex simple-content restriction, using the six existing facets. It preserves
separate G->complex B and anonymous C1->content C0 identities, including a distinct
C1 when no facets are supplied. Static inherited facet validity precedes runtime
checks; equal exclusive endpoints may define a valid empty type, whereas mixed
endpoint equality is invalid. Proposed new admitted facet/reference errors are
schema-Invalid; excluded grammar/dependencies/capacity stay Unsupported. Legacy
routes and deferred complex xsi:type substitution policy remain unchanged.

53concrete payloads,25separate gates and16facet relations are proposed artifacts,
not executed tests or conformance passes. Exact normative review pins and source/
upstream hashes are recorded. No semantic adoption or production/source/test/tool
change. Next: experimental scope + actual native copied-source feasibility on both
signed Core pins, then production adoption only after the gate passes. General
inheritance, integer assertions, full-XSD/PSVI/C45 remain separate.
[Merge evidence and contract](<complex-simple-restriction/README.md>).


## Complex restriction native feasibility - 21 November 2026

An isolated copied-source candidate passes 176 controls per signed Core pin,
including all 53 proposed payloads through both facades, 48 normative facet-bound
conditions and exact native D/T/G/B/C0/C1 ownership/provenance gates. Static facet
validity, valid empty types, anonymous/sibling contexts, no-target namespaces,
limits, query rollback and fresh assessment origins are demonstrated. Data-profile
ReadTypedValue refusal and independent typed-identity evidence stay separate.

Original source comparison: 581 implementation + 1,561 public pass, with exactly
one existing refusal-reason difference. SC-058 still refuses its restriction
attribute, now as Attributes rather than DeclarationShape. With that one explicit
scratch-only overlay, all 2,143 stable cases pass. Production fixtures/source are
unchanged. API stays 54 types / 401 rows; all 18 signed Core source/runtime/archive
identities verify. These scopes overlap and are not new product coverage totals.

Production adoption and implementation remain pending. Original proposal and
sealed prior dossiers remain historical. No new package/retained-binary/pilot
execution, Core change, commit/push or publication. Current production pilot stays
16 matches / 5 Unsupported / zero errors. Next: separate production adoption,
implement the measured mapping with explicit admission review, then full product
consumer/binary/pilot qualification. [Feasibility and receipts](<complex-simple-restriction/FEASIBILITY.md>).


## Decimal complex restriction production candidate - 21 November 2026

Production adoption followed176actual-native controls per signed Core pin. The
mixed owned facades now admit one direct decimal complex simple-content restriction
with attribute/assertion-free base/derived types and six existing numeric facets.
Static inherited-facet validity, G->B versus anonymous C1->C0 identities and original
D/T/G/actual-C1 provenance are enforced. No public API/Core profile expansion; legacy
and deferred complex xsi:type policies remain intact. SC-058 has one explicit
refusal-reason reconciliation, preserving schema/instance/ID and Unsupported.

Qualification:2,319source passes(651implementation/1,668public),1,668public
package-only passes per Core1.81.2/1.81.17,70overlapping current-package native
controls, retained124/23/33, API54types/401rows zero delta,18verified signed Core
archives/source/runtime payloads and signed beta.1 baseline. All2,143oldcase IDs
remain;176new source cases are70internal+106public. The unchanged frozen corpus
measures17matches/4Unsupported/zero mismatch/harness errors; onlyctD017.v becomes
a new match. Remaining assertion-family cases retain independent unsupported requirements.

Six production source files change. Local unsigned alpha.0.26 is qualification
only; published beta.1, Core pins and release controllers are unchanged. No commit/
push/tag/publication requested. Original proposal and feasibility seals remain
historical. Next: review/deliver, then assess integer complex content separately
from context-item/inherited assertions. [Implementation and exact receipts](<complex-simple-restriction/IMPLEMENTATION.md>).


## PR36 merged; proposed integer simple content - 21 November 2026

PR36 merged as ab7e20afacd83edf93e71be2123fb40235c4f646, preserving reviewed
7cfe414 tree. Main CI44896328993 passes 2,319 source cases (651/1,668), release,
docs and workload controls. Frozen qualification remains 17 matches/4 Unsupported/
zero errors. The next proposal covers exact integer complex extension plus one
direct restriction, with attribute/assertion-free types and fixed fractionDigits=0.
Actual G->B and anonymous C1->C0 identities, inherited static facet validity,
valid-empty integer ranges and raw digit capacities remain distinct requirements.
SC-053 remains excluded; any refusal reason change needs measured reconciliation.
Assert006 still needs inherited/contextual assertions, so no new matches forecast.
No implementation/adoption/new engine execution, Core/API/controller or publication
change. Next: experiment-only adoption and actual signed-Core native feasibility.
[Contract and review evidence](<integer-simple-content/README.md>).


## Actual native integer simple-content feasibility - 21 November 2026

An isolated three-file copied-source candidate passes 203 controls per signed Core
pin:120public-facade payloads,48normative bound comparisons and35native identity/
resource controls. Exact50digit integer atomics, G->B/C1->C0, anonymous/sibling/
namespace contexts, no-facet C1, fixed fractionDigits0 and valid-empty ranges pass.
Data-profile ReadTypedValue refusal and separate typed-identity evidence remain.
All18Core signatures/source/cache/runtime identities verify; API54types/401rows
has zero delta. Unmodified source comparison651implementation+1665public pass,
with3expected failures across SC-053(reason) and CR-042(schema admitted, original
fractional instance Invalid through both facades). With two scratch-only fixture
expectation reconciliations, all2319stable source identities pass. Original source/
fixtures unchanged; lanes overlap. No new package/retained-binary/pilot execution.
Production adoption remains pending; frozen pilot stays17matches/4Unsupported/zero
errors. Next: separate production adoption, measured implementation/reconciliations
and full consumer/binary/pilot qualification. No commit/push/publication.
[Native feasibility and preserved evidence](<integer-simple-content/FEASIBILITY.md>).


## Integer simple-content production candidate - 21 November 2026

Production adoption followed203actual-native controls per signed Core pin. Three
source files now admit attribute/assertion-free integer complex extension and one
direct restriction. BigInteger values, static inherited facets/fixedfractionDigits0,
G->B versus anonymousC1->C0, original authority and existing quotas are retained.
SC-053 staysUnsupported/Attributes;CR-042 schemaValid/original4.5instanceInvalid;
explicit authored receipts preserve schema/instance/IDs and all2319stablecases.
Qualification:2522source(734implementation/1788public),1788package-only perCore,
83overlapping current-package native controls, retained124/23/33,API54types/401rows
zero delta,18signedCore identities and signedbeta.1baseline. README example passes.
Frozenpilot17matches/4Unsupported/zeroerrors with no classificationchanges;
42originalcorpusfiles unchanged. Localunsignedalpha.0.27 only;noCore/API/controller
or publishedbeta.1change. No commit/push/tag/publication requested. Originalproposal/
feasibility seals remain historical. Next: review/deliver, then contextual/inherited
assertion contract with separate exact adoption;no fullXSD/PSVI/C45/SLAacceptance.
[Implementation and exact qualification receipts](<integer-simple-content/IMPLEMENTATION.md>).


## PR37 merged; contextual/inherited assertion proposal - 21 November 2026

PR37 merged as2e8d6102e10e9ccbddee87249eaefa2fdfaa4468; reviewed16694d1tree
preserved and mainCI44910612674 passes2522source(734/1788),release/docs/workload
checks. Next proposed slice:attribute-free integer simple-content assertions with
inherited base/local conjunction, dot versus typed$value, bounded sequence/range/
mod and existing original type/authority semantics. XSD's partial context normally
atomizes dot as untypedAtomic, not integer; numeric comparison/arithmetic conversions
and value-comparison type errors need separate controls.71planned payloads/25gates
are not executed tests/admissions. No new pilot/package/source/API/Core/controller
change;current frozen17matches/4Unsupported/zeroerrors. Separate namespace-uri/
nested-empty-content case remains deferred. Next:experiment-only adoption then
actual signed-Core native feasibility. No commit/push/publication requested.
[Proposed assertion contract and review evidence](<contextual-assertions/README.md>).


## Actual native contextual assertion feasibility - 21 November 2026

An isolated five-overlay candidate passes248native controls per signedCore pin:
142proposal/facade+48facet+58context/ownership/grammar controls. Partial dot
untypedAtomic versus exact typed$value, inherited/static contexts, original final
G/C1provenance, invalid/no-publication, capacities and retained ownership guards
are verified. API54types/401rows zero delta;18Core signatures/source/cache/runtime
identities verify. True source comparison734implementation+1784public pass/4fail
across exactlyIC-046/IC-050. Their unchanged `. gt 0` instances fail value-comparison
type errors after schema admission. With2scratch-only expectation reconciliations,
all2522stable source identities pass. Initial nested-gate failures, probe build
errors and stale historical fixture wiring are preserved separately;SC-053 has
no product delta. Production source/fixtures remain unchanged;no new package,
retained-binary or frozen-pilot execution. Frozen17matches/4Unsupported/zeroerrors.
Next:separate production adoption, measured implementation/reconciliations and full
consumer/binary/pilot qualification. No commit/push/tag/publication requested.
[Native feasibility and preserved evidence](<contextual-assertions/FEASIBILITY.md>).


## Contextual/inherited integer assertion production candidate - 21 November 2026

Production adoption followed248native controls per signedCore pin. Five source
files now admit bounded integer simple-content assertions with inherited base/local
conjunction, distinct dot untypedAtomic/typed$value, original static bindings and
finalG/C1provenance. No public API/Core/profile change. IC-046/IC-050 schemasValid,
original `. gt 0` instancesInvalid;explicit receipts preserve schema/instance/IDs.
All2522priorstablecases retained. Qualification:2770source(840/1930),1930package-only
perCore,106overlapping current-package native controls,retained124/23/33,API54types/
401rows zero delta,18signedCore identities and signedbeta.1baseline. README example
passes bothfacades and separate inherited/local negatives. Frozen21casepilot now
20matches/1Unsupported/zeroerrors:three originalassert006cases newlymatch;42corpus
files/expectations unchanged. namespace-uri structural/empty-content case remains
Unsupported. Localunsignedalpha.0.28only;publishedbeta.1/pins/controllers unchanged.
Originalproposal/feasibilityseals preserved. Next:review/deliver,then separate
structural-context/namespace-uri contract. No commit/push/tag/publication or
fullXSD/PSVI/C45/SLAacceptance requested.
[Implementation and exact qualification receipts](<contextual-assertions/IMPLEMENTATION.md>).


## PR38 merged; structural assertion contract - 21 November 2026

PR38 merged as `2effee5bf9daa317599c9285ba2de5e333bc786f`; reviewed tree preserved. Main CI44944736601
passes2,770source(840/1,930) plus release/docs/workload checks. Frozen pilot remains
20matches/1Unsupported/zeroerrors; all42original files remain unchanged.
Next proposed slice: bounded namespace-uri structural assertions and genuine empty
complex content. Empty typed sequence differs from absent element-only typed value;
actual original-node fidelity on both signed Core pins is a mandatory feasibility
gate. Current provider/session assumes single atomics; public Core XML documentation
also needs reconciliation. 27proposed XML payloads/18native gates are unexecuted plans.
No semantic adoption, source/API/Core/package/controller or published-beta change.
Next: isolated native feasibility, retaining Unsupported if empty typing cannot be
represented faithfully. No commit/push/publication requested for this proposal.
[Contract and review evidence](<structural-assertions/README.md>).


## Empty typed-value native gate - 21 November 2026

The first structural-assertion feasibility gate passes 29 actual-native controls
per signed Core pin (1.81.2/1.81.17); unchanged baseline passes four per pin.
Five scratch-only overlays faithfully issue present non-list empty typed sequences.
Original-node data atomizes them to empty; typed identity and scalar APIs refuse
without fabricating atomics. Element-only FOTY0012, original ownership, invalid/no
publication, export/reopen, cancellation and lifetime controls pass. All 18 Core
signatures/archive/cache/runtime identities verify; initial harness failures remain
preserved. No Core change is needed for this measured path; its public XML example
still needs separate correction. Namespace assertions, quotas, full stable-case
comparison and production adoption remain pending. Product source/API/pins/packages,
frozen pilot (20 matches/1 Unsupported/zero errors) and published beta.1 unchanged.
Next: full isolated structural namespace-assertion candidate and qualification.
No commit/push/publication requested for this step.
[Scoped native results and preserved receipts](<structural-assertions/EMPTY-VALUE-FEASIBILITY.md>).


## Structural namespace assertion feasibility - 22 November 2026

The isolated six-overlay candidate passes 114 native controls per signed Core pin
(1.81.2/1.81.17), including all 27 proposal payloads through both facades, retained
empty-value controls, static/context/authority guards and exact expression/node limits.
All 2,770 unchanged source identities pass (840 implementation/1,930 public), without
expectation changes. API remains 54 types/401 rows; all 18 signed Core identities verify.
The original remaining assert_027_2 passes a direct native probe, distinct from a
frozen-pilot run. Initial named-root empty-whitespace failure and its scratch-only
plan-copy correction are retained separately; earlier evidence remains sealed.
Production source/API/pins/packages/controllers unchanged; frozen pilot stays
20 matches/1 Unsupported/zero errors. Next: separate production adoption and measured
implementation/package/retained/pilot qualification. No commit/push/publication.
[Native feasibility and exact preserved receipts](<structural-assertions/FEASIBILITY.md>).


## Structural namespace assertion production candidate - 22 November 2026

Exact production adoption follows the retained native feasibility. Six source files
now implement opt-in bounded namespace-uri assertions and faithful empty complex typed
values, preserving element-only FOTY0012, original authority, scalar refusal and limits.
The established decimal-only facade retains its profile, with two new refusal controls.
All2,770priorstablecases preserved without expectation changes; source2,886(900/1,986),
package-only1,986per signedCore pin,60current-package native controls,retained124/23/33
pass. API54types/401rows zero delta;18Core identities and signedbeta.1baseline verify.
Frozen21casepilot now21matches/0Unsupported/zeroerrors; only originalassert_027_2
newlymatches. All42corpus files/expectations unchanged. This is not fullXSDcoverage.
Packaged README/example and source/package/runner payloads agree. Initial legacy
profile refusal failure and qualification-project error remain separately retained.
Localunsignedalpha.0.29only; publishedbeta.1,Corepins,controllers unchanged. Next:
review/deliver on explicitGit request,then mainCIverification and broader gap ranking.
No commit/push/tag/publication or fullXSD/PSVI/C45/SLAacceptance requested.
[Implementation and qualification receipts](<structural-assertions/IMPLEMENTATION.md>).


## Expanded public coverage assessment - 22 November 2026

PR39 merged/mainCI45002890073verified at677b5628be9b22c993dddb6ff8dce1b268a282db.
A separate statically selected assessment measures129original instances/108groups,
18feature buckets across12matrix areas, on both signedCore1.81.2/1.81.17. Each pin
reports0matches/129Unsupported/zeroerrors, with identical classifications; refusal
is not positive validation coverage. Frozenpilot remains21matches/zeroUnsupported/
zeroerrors;all42files and the historical matrix remain unchanged. This is not a
fullsuite run or coverage percentage. Original metadata, selection, product/runtime
hashes, W3C notices, raw receipts and co-feature dependencies are retained separately.
Recommendation: boundedXSDstring-pattern facet contract/publicCorefeasibility first,
then simple-typed roots, derivedintegerfamilies and choice/all. SKU independently needs
both pattern and simple root; particle examples also contain implicitanyType. No
single-feature admission forecast or new semantic adoption. Product/API/Corepins/
packages/controllers unchanged. No commit/push/publication requested for assessment.
[Expanded sample, rankings and exact evidence](<expanded-conformance/README.md>).


## String-pattern contract and public Core review - 22 November 2026

A new bounded pattern-facet proposal follows the preserved expanded assessment.
Exact XSD/F&O sources confirm whole-literal XSD matching, literal caret/dollar and
same-restriction pattern OR.20safe public-Core sentinels per signed1.81.2/1.81.17
agree after experimental wrapping;7rawdifferences are specified XPath semantics,
not Core defects. The caller-bounded execution gate is not met: pinned sources use
ambient regex timeout and probes observe infinity. No adversarial patterns, private
calls, machine settings or product source changes. Proposed route: Schema-owned
Unicode-scalar bounded automaton, existing String transport, deterministic work and
cancellation budgets.58XML payloads/12nativegates are plans, not Schema test passes.
Unicode property/name/digit classes, class subtraction, new chains and simple roots
remain outside the first proposed subset. SKU remains excluded; no admission forecast.
Next: isolated automaton/accounting prototype then actual-native feasibility, before
separate production adoption. No commit/push/package/publication or fullXSDacceptance.
[Contract, exact review pins and measured Core capability](<string-patterns/README.md>).


## Native string-pattern feasibility - 22 November 2026

An isolated six-overlay Unicode-scalar automaton candidate passes164controls per
signedCore1.81.2/1.81.17, with37147finite-oracle comparisons within one control.
Exact syntax/state/work bounds, shared element/attribute work exhaustion, cancellation/
recovery, original emptyString/named/anonymous provenance and disposal/export pass.
The three unchanged original pattern examples pass direct native probes, not full
corpus runs. Source comparison:900implementation pass;1984public pass/2authored
admissions (M2D1-66/M2D1-80 nowValid/abc). Copied runtime expectation reconciliation
passes1986public;all2886stable identities retained,productionfixtures unchanged.
API54types/401rows zero delta;18Core signatures/source/runtime identities verify.
Initial class-escape/hyphen prototype defect and harness setup errors preserved;
finalnativecontrols pass. No product/Core/API/pin/package/controller/corpus change.
Next: separate production adoption and implementation,then full package/retained/
frozen/expanded qualification. No commit/push/publication or fullXSD/PSVIacceptance.
[Native feasibility and exact preserved receipts](<string-patterns/FEASIBILITY.md>).


## Bounded string-pattern production candidate - 22 November 2026

The qualified candidate implements bounded scalar pattern automata on existing
`xs:string` placements. It preserves whole-literal matching, OR between patterns
in one restriction, String provenance, shared work limits and cancellation.
Source qualification passes 3,050 tests (948 internal and 2,102 public). All 2,886
prior test identities remain; the two authored expectation admissions are recorded
separately, with schema, instance and case IDs unchanged.

Package consumers pass 2,102 tests on each Core pin; 48 package-native controls and
retained callers (124/23/33) pass. The public API remains 54 types / 401 rows.
The frozen pilot remains 21 matches with zero errors. The expanded 129-case sample
now has 3 matches and 126 Unsupported on both pins, with zero mismatches or harness
errors. Original corpus inputs and expectations remain unchanged.

This is an unsigned local alpha.0.30 candidate. Published beta.1, Core pins and
release controllers remain unchanged. Broader regex syntax, new roots and type
chains remain outside this slice. Git delivery awaits an explicit request.
See the [implementation and qualification](string-patterns/IMPLEMENTATION.md).


## PR40 merged; simple-root contract - 22 November 2026

PR40 merges as `1f2cca34ce8dc93b25f11b402bbe60330b8ee1cf`, preserving the reviewed
tree. Main CI45027251051 passes 3,050 source tests plus release, documentation and
workload controls. Pattern qualification remains sealed: frozen pilot 21 matches,
expanded sample 3 matches / 126 Unsupported, zero mismatches or harness errors.

Next proposed slice: global simple-typed roots for existing bounded decimal,
integer, boolean and string families. Exact specification and source reviews,
38 XML payloads and 17 actual-native gates are prepared, unexecuted. Preserve root
scalar/leaf separation, original declaration/governing/atomic identity, selected
xsi:type facets, string whitespace, shared limits and both compiler routes.
Original SKU remains excluded by its unsupported digit escape. No product source,
API, Core pin, package/controller or semantic-adoption change in this proposal.
[Contract and next feasibility gates](simple-typed-roots/README.md).


## Native simple-root feasibility - 22 November 2026

The isolated three-overlay candidate passes 135 actual-native controls per signed
Core pin (1.81.2/1.81.17), with four unchanged-production baseline controls per pin.
Original simple root declaration/type/atomic evidence, root/leaf separation, string
whitespace, selected governing facets, mixed catalogs, budgets and lifetime pass.
Two proposal boolean restrictions remain Unsupported; built-in boolean roots pass.
All 3,050 prior source identities remain: 948 implementation pass; public comparison
2,101 pass / one authored admission (AS-050), then scratch reconciliation 2,102 pass.
Original schema/instance/ID and product fixture remain unchanged. API54/401 has zero
delta; all 18 signed Core identities verify. Product source/pins/packages/controllers
and frozen/expanded results remain unchanged. Next: separate production adoption
and complete package/retained/corpus qualification. No commit/push/publication.
[Feasibility and preserved receipts](simple-typed-roots/FEASIBILITY.md).


## Bounded simple-root production candidate - 22 November 2026

Production adoption precedes the qualified simple-root implementation. Existing
bounded scalar families now work at declared global roots through both opt-in
facades, preserving original type evidence, root/leaf separation, string whitespace,
selected governing facets, compiler routes, limits and lifetime. Boolean restrictions
and new datatype/type-chain breadth remain excluded; legacy grammar is unchanged.

All 3,050 prior source identities remain, with explicit AS-050 compile/label
reconciliation and 135 new cases. Source 3,185 (1,007 internal / 2,178 public), package
consumers 2,178 per Core, 59 current-package native controls and retained 124/23/33 pass.
API 54 types / 401 rows has zero delta; 18 signed Core identities and signed beta.1 verify.
Frozen pilot stays 21 matches; expanded 129 cases stay 3 matches / 126 Unsupported, zero errors
on both pins. Eight first-refusal reason changes are recorded explicitly; all 42 frozen
and 274 expanded original files/expectations remain unchanged. Packaged example passes.
Local unsigned alpha.0.31 only; published beta.1, pins and controllers unchanged.
Next: review/deliver on explicit Git request, then merge/main verification and the
next ranked derived-integer family contract. No commit/push/tag/publication.
[Implementation and exact qualification](simple-typed-roots/IMPLEMENTATION.md).


## PR41 merged; derived-integer contract - 22 November 2026

PR41 merges as `f9e9ad7c0599ba7b36b6d8d71704875990b54b98`, preserving the reviewed
tree. Main CI45039993274 passes 3,185 source tests plus release, documentation and
workload controls. Earlier simple-root qualification and all original evidence stay
sealed; frozen pilot 21 matches, expanded 3 matches / 126 Unsupported / zero errors unchanged.

Next proposed slice: all twelve built-in integer descendants, existing placements,
original type graph/provenance and inherited bounds/fixed semantics. Exact normative
ranges/parents and four spec bodies, ten Schema/eight Core source files are reviewed.
158 XML payloads and 18 native gates are unexecuted plans. Enumeration and other facet/
datatype breadth remain separate; no corpus-admission forecast. Capacity, legacy
profile, ownership and type-selection distinctions remain mandatory. No production
source/API/Core pin/package/controller or semantic-adoption change in this proposal.
[Contract and next feasibility gates](derived-integer-types/README.md).


## Native derived-integer feasibility - 22 November 2026

The isolated three-overlay/59-file candidate passes 435 actual-native controls per
signed Core pin (1.81.2/1.81.17), with 24 unchanged-production baseline controls per
pin. All 158 proposed payloads run through both facades; 84 original identity gates
per pin retain builtin/named/anonymous and complex/atomic distinctions, node QNames,
BigInteger values beyond Int64, inherited bounds and selection. Descriptive type
names are recorded separately; no general typed-query or closure acceptance.

All 3,185 original source stimuli remain. Scratch reconciliation passes 1,007 internal
and 2,178 public tests after 11 logical expectations / 14 executed admissions, with one
explicit outcome-argument display rename. Production fixtures unchanged. Initial
identity-selector harness failures are preserved; candidate source needed no fix.
18 signed Core identities verify; API 54/401 zero delta. Direct original totalDigits
probe matches invalid expectation; two enumeration schemas remain Unsupported.
No full corpus/package/retained run here; product source/pins/packages/controllers
and earlier frozen/expanded measurements unchanged. Next: separate production
adoption and full qualification. No commit/push/publication.
[Native feasibility and preserved receipts](derived-integer-types/FEASIBILITY.md).


## Bounded derived-integer production candidate - 22 November 2026

Production adoption precedes the qualified twelve-type builtin integer registry and
two compiler/restriction overlays. Existing placements preserve original type graph,
inherited bounds, exact BigInteger values, selected governing identity, limits and
lifetime. No public API/Core pin or legacy grammar change. Excluded facet/type-chain
breadth remains separate.

All 3,185 original stimuli remain; 11 logical expectations / 14 executed cases are
explicitly reconciled, with one expected-outcome display rename and no schema/XML/ID
change. Source 3,620 (1,126 internal / 2,494 public), package consumers 2,494 per Core,
119 current-package native controls and retained 124/23/33 pass. API 54 types / 401 rows zero
delta; 18 signed Core identities and signed beta.1 verify. Exact packaged unsignedLong
example passes. Frozen stays 21 matches / zero errors; expanded 129 cases now 8 matches /
121 Unsupported / zero errors on both pins, five new matches and no other detail changes.
All 42 frozen and 274 expanded original files/expectations unchanged. Local unsigned
alpha.0.32 only; published beta.1, pins and controllers unchanged. Next: explicit Git
delivery/review, merge/main checks, then bounded choice/all contract with UPA and
implicit-anyType co-blockers. No commit/push/tag/publication.
[Implementation and exact qualification](derived-integer-types/IMPLEMENTATION.md).


## Reviewed PR42; bounded particle contract - 23 November 2026

PR42 remains open at reviewed `442f742cebf98b9c4818be51edffc760c6b85ee9`, with
CI45130016318 passing 3,620 source tests plus release/docs/workload controls. Merge
is pending explicit owner approval. This reversible contract uses that reviewed
head rather than claiming a merged-main base. Existing qualification remains sealed.

Next proposal: bounded nonempty choice first, direct all second, with 50 unexecuted
XML payloads and 18 actual-native gates. Expanded-name UPA/occurrences, physical-order
facts, root/leaf and nullable element-only typed-value distinctions are mandatory.
All six ranked original examples also require implicit anyType, still excluded.
No original admission forecast, source/API/Corepin/package/controller change or
semantic adoption. Product source remains unchanged in this contract step.
[Contract and next feasibility gates](particles/README.md).


### 23 November 2026 â€” merged integer support; isolated choice feasibility

PR #42 merged as `aa07e801ad5f2d89ebccd7299a4f539800e20df1`; main CI `45139587221` passed 3,620 source tests. The [bounded choice experiment](particles/CHOICE-FEASIBILITY.md) passes 119 controls per Core pin and all 3,620 unchanged source tests, with zero public API delta. Production inputs and published packages remain unchanged. Choice production adoption and full qualification are next; `xs:all` remains a separate deferred phase. Earlier pre-merge contract receipts remain historical evidence.


### 23 November 2026 - bounded choice production candidate

The [bounded root choice implementation](particles/IMPLEMENTATION.md) is qualified: 3,739 source tests (1,191 internal / 2,548 public), 2,548 package consumers per Core pin, 65 current-package native controls and retained callers 124/23/33 pass. All 3,620 prior source names/outcomes remain unchanged; 119 controls are added. API 54/401 has zero delta. Frozen pilot stays 21 matches; expanded stays 8 matches / 121 Unsupported / zero errors, with six explicit first-refusal reason changes per pin. Eighteen signed Core identities and signed beta.1 verify. Local unsigned alpha.0.34 only; published beta, pins and controllers unchanged. NuGet advisory endpoints were unavailable; no fresh vulnerability-data assessment is claimed. Choice is bounded and opt-in; xs:all remains excluded and is the next separate phase after review/delivery and merge verification. No commit/push/publication.


### 23 November 2026 - choice merged; separate all-group contract

PR43 merged as `724d834b7e2cf1353bdacf100802ff29866c8c71`; main CI45168029488 passes all 3,739 source tests and supporting checks. Next is the [bounded root all-group proposal](all-particles/README.md): 43 unexecuted XML plans, 20 actual-native gates and three unchanged original co-blocked examples. It explicitly records 18 proposed changes among 23 existing authored refusal controls, preserving payloads and IDs. This is contract review only: all semantics, production source/tests, API, Core pins, packages and release controllers are unchanged. Native feasibility precedes separate production adoption and qualification. No new commit, push or publication.


### 23 November 2026 - isolated all-group feasibility

The [bounded all-group scratch candidate](all-particles/FEASIBILITY.md) passes 146 controls per signed Core pin, with 86 unchanged-production baseline refusals per pin. All 3,739 original source names/stimuli remain: the initial run has exactly 18 predeclared all-refusal failures; scratch-only expected compile reconciliation passes 1,191 internal and 2,548 public tests. Production source/tests remain unchanged. Original physical order, declaration/governing type, optional-group/member rules, FOTY0012, sum budgets and lifetime pass; API54/401zero delta and18signed Core identities verify. Three original all schemas remain Unsupported; no new full corpus/package/retained run or publication. Next is separate production adoption and full qualification, explicitly recording the18authored admissions. No commit/push.


### 23 November 2026 - bounded all-group production candidate

The [bounded all-group implementation](all-particles/IMPLEMENTATION.md) is qualified: 3,885 source tests (1,251 internal / 2,634 public), 2,634 package consumers per Core pin, 60 current-package native controls and retained 124/23/33 pass. All 3,739 previous names/stimuli remain, with 18 explicit measured compile expectation changes and 146 new controls. API 54/401 zero delta; 18 signed Core identities and signed beta.1 verify. Frozen stays 21 matches; expanded stays 8 matches / 121 Unsupported / zero errors, with six explicit first-refusal changes per pin. Exact packaged all/unsignedLong examples pass; advisory checks enabled after network retry. Local unsigned alpha.0.35 only; beta/pins/controllers unchanged. Next: explicit Git delivery/review and merge/main verification, then re-rank remaining specification coverage. No commit/push/publication.


### 24 November 2026 - all groups merged; specification priorities reassessed

PR44 merged as `b08187d5f59f47a068737154ecdd6872506d3a88`; main CI45382084851 passes 3,885 source tests and supporting checks. The [post-particle coverage reassessment](post-particle-coverage/README.md) reuses the qualified 23 November sample: 8 matches / 121 Unsupported / zero errors, with no new corpus run or coverage percentage. Next recommended contract is bounded integer enumeration, followed by date/time transport design and wider Unicode regex support; schema assembly and implicit anyType remain separate dependencies. Source/test/build inputs, API, Core pins and packages are unchanged. Earlier matrices, rankings and seals remain historical; no new semantic adoption, commit/push or publication.


### 24 November 2026 - integer-enumeration contract prepared

The [bounded integer-enumeration contract](integer-enumeration/README.md) proposes value-space membership for existing integer families and placements, with 105 unexecuted XML cases and 18 native gates. Exact specification/source pins distinguish base-type entry validity from sibling intersections, preserve inheritance and define capacities. Static expectation impacts and a retained original-fixture Invalid-only harness assumption are recorded for measured reconciliation; upstream validities and payloads stay unchanged. No semantic adoption or product/API/Core/package change. Next: isolated native feasibility, then separate production adoption and qualification. No commit/push/publication.


### 24 November 2026 - isolated integer-enumeration feasibility

The [isolated candidate](integer-enumeration/FEASIBILITY.md) passes 261 controls per signed Core pin and 210 unchanged-baseline refusals per pin. One authored attribute-only root is retained as Unsupported; IE-073Q explicitly qualifies the supported attribute placement without widening grammar. Initial source regression has 10 measured expectation failures; scratch-only expectation/upstream-validity reconciliation passes all 3,885 prior test names with no removal or rename. Two original schemas compile Valid and their instances match preserved upstream valid/invalid outcomes. API 54/401 has zero delta and 18 signed Core identities verify. Production source/tests and earlier seals remain unchanged. Next: separate production adoption and full qualification; no commit/push/publication.


### 24 November 2026 - integer-enumeration production qualification

The [bounded integer-enumeration implementation](integer-enumeration/IMPLEMENTATION.md) passes 4,146 source tests (1,300 internal / 2,846 public), 2,846 package consumers per Core pin, 49 packaged native controls and retained callers 124/23/33. All 3,885 prior source names remain; 261 controls are added and ten measured expectations plus the original-fixture harness assumption are explicitly reconciled. API54/401 zero delta; 18 signed Core identities and published beta.1 verify. Frozen stays 21 matches; expanded is now 10 matches /119 Unsupported /zero errors, with exactly two original integer-enumeration admissions per pin. Integer membership is bounded to existing types/placements; original IE-073 remains Unsupported and its qualified variant is separate. Local unsigned alpha.0.37 only; no publication, pin/controller change or full XSD/PSVI claim. Next: explicit Git delivery/review and merge verification, then separate date/time transport design.


### 24 November 2026 - PR45 merged; date/time transport proposal

PR45 merged as 2eb999052188a872a54548c71c378d6a05a8cc3c; main CI45407113398 passes 4,146 source tests and supporting checks. The [calendar representation contract](date-time-transport/README.md) and proposed ADR018 recommend xs:date feasibility first, with exact year/month/day and optional timezone; dateTime/time need separate exact fractional-second transport review because both pinned Core carriers store milliseconds. There are 37 unexecuted root XML plans and 18 unexecuted native gates. Nine original calendar cases retain additional obligations; no admission forecast or new corpus execution. All 323 production inputs and earlier seals remain unchanged. No semantic adoption, public API, Core pin, source/test/package change or publication. Next: isolated package-only date transport feasibility and API review before native semantic adoption.


### 24 November 2026 - date transport preflight reaches boundary stop

The [package-only date preflight](date-transport-preflight/README.md) measures32 component round-trips and28 expected formatter results per Core pin; all four long.MinValue/zone combinations throw caught OverflowException. Both actual Schema facades still refuse xs:date. No native facts, detached facade, lifetime or validation success is claimed. The original full-Int64 proposal is preserved; a separate bound revision proposes excluding long.MinValue before the next isolated native experiment. All18 native gates remain pending. Eighteen unchanged Core archives/runtime payloads and two fresh Core signatures verify; all323 production inputs and59 earlier packets stay unchanged. No production/API/pin/package change, semantic adoption, commit/push or publication.


### 24 November 2026 - revised native date feasibility

The [isolated date candidate](native-date-feasibility/README.md) passes 99 uniquely labelled native controls and 4,147 scratch source cases per signed Core pin (1,301 internal / 2,846 public). All 4,146 original logical cases remain, with one explicit expected-outcome display rename and one newly eligible AL-008 identity case. Nine measured semantic failures are reconciled in isolated copies; the current lane additionally adjusts its hard-coded minimum-version assertion. The revised interval excludes long.MinValue; original sealed proposal and formatter failures remain intact. API preserves 401 rows and proposes seven additions (55 types / 408 rows). Eighteen signed Core payloads and two fresh Core signatures verify. All 323 production inputs and 60 prior seals stay unchanged. Native original-node facts, both public facades, ownership, cancellation, export and lifetime are measured; full packaged/retained/corpus qualification remains. Date complex simple content and temporal facets remain excluded. No production adoption, source/API/pin/package change, commit/push or publication. Next: separate production adoption and full qualification.


### 24 November 2026 - bounded native date production candidate

The [native date implementation](native-date-implementation/README.md) passes 4,246 source tests (1,308 internal / 2,938 public), 2,938 package consumers per Core pin, seven packaged native identity controls and retained124/23/33. Original4,146 logical cases remain with one explicit display rename,99 new controls and one newly eligible original AL-008 identity case; measured expectations are reconciled explicitly. API preserves401rows and adds seven (55types/408rows);18signed Core identities and published beta.1 verify. Frozen stays21matches; expanded now12matches/117Unsupported/zeroerrors: two original date admissions and one unchanged wildcard refusal with changed first reason. Exact packaged date/enumeration/all/unsignedLong examples pass; normal advisory checks stay enabled. Year interval excludes only long.MinValue within the signed representation; temporal facets and dateTime/time remain separate. Local unsigned alpha.0.40 only. Earlier61packets stay intact; no publication or Corepin/controller change. Next: explicit Git delivery/review and merge verification, then updated coverage reassessment.


The date development API exposes NativeScalarKind.Date and NativeScalarValue.DateValue. NativeDateValue has readonly Year (long), Month/Day (int) and TimezoneOffsetMinutes (int?). A null offset is absent, not UTC. Handle the new enum value explicitly. There is no public constructor or authority handle on the detached date; read it only after a Valid result from an owned session. [Usage, capacities and exact package example](native-date-implementation/README.md).


### 24 November 2026 - PR46 merged; calendar gaps reassessed

PR46 merged as 383914562d89d3f7fad3a6a60cf4e29884cce912; main CI45426915018 passes 4,246 source tests. The [post-date reassessment](post-date-coverage/README.md) reuses the qualified sample of 12 matches / 117 Unsupported / zero errors, with no new execution. Nine calendar cases split into two delivered date matches, two date simple-content extensions, two mixed-content cases, two enumerations and one bound. Recommended next contract is bounded date simple-content extension with accurate complex-governing/atomic-date identity and an explicit guard against decimal restriction fallback. Date equality/facets and exact-seconds Core transport remain distinct follow-ups. All 328 production inputs and 62 earlier packets remain unchanged. No semantic adoption, API/source/test/pin/package change, commit/push or publication.


### 24 November 2026 - date simple-content contract prepared

The [bounded date simple-content contract](date-simple-content/README.md) defines named/anonymous roots and terminals, existing attribute uses, distinct complex G versus atomic date A, retained capacities and explicit derivation exclusions. It contains 77 unexecuted XML proposals and 18 native gates plus two unchanged original trials, without an admission forecast. Ordinary extra attributes are Invalid within this proposed date-extension closure even with zero uses; older profile behavior stays unchanged. Date complex restriction must be refused before decimal fallback. Static expectation impacts are recorded; no source/native/corpus execution or semantic adoption occurs. All 328 production inputs and 63 prior packets remain unchanged. Next: separate experimental adoption and isolated native feasibility on both signed Core pins. No API/pin/package change, commit/push or publication.


### 24 November 2026 - date simple-content isolated feasibility

The [isolated date extension candidate](date-simple-content-feasibility/README.md) passes 196 native controls per signed Core pin, including all 77 authored payloads on both facades, actual G/atomic-A identities and both unchanged original upstream trials matching their validities. All 4,246 original source names pass after one measured date-extension expectation correction in scratch copies; the current lane also adjusts its known minimum-version assertion. API remains55types/408rows with zero delta;18signed Core payloads and two fresh Core signatures verify. Three isolated source overlays implement date extension, scoped ordinary attribute closure and the date-restriction fallback guard. An initial nested-operation diagnostic error was corrected without source bypass; all receipts remain. All 328 production inputs and64 earlier packets remain unchanged. No production semantic adoption, source/API/pin/package change or full corpus/package/retained run. Next: separate production adoption and full qualification. No commit/push/publication.


### 24 November 2026 - date simple-content production candidate

The [date extension implementation](date-simple-content-implementation/README.md) passes 4,442 source tests (1,345 internal / 3,097 public), 3,097 package consumers per Core pin, 37 packaged identity controls and retained124/23/33. All4,246 prior source names/stimuli remain;196 controls are added, and the single measured factory refusal is explicitly reconciled. Actual complex G versus atomic date A, scoped closed attributes including zero uses and date-restriction fallback refusal are qualified. API55types/408rows has zero delta;18signed Core identities and published beta.1 verify. Frozen stays21matches; expanded now14matches/115Unsupported/zeroerrors, with exactlytwo original date-extension admissions per pin and no other row changes. Five exact packaged examples pass after a stale README exclusion was corrected without changing the DLL. Local unsigned alpha.0.43 only;65earlier packets intact. No publication/Corepin/controller change. Next: explicit Git delivery/review and merge verification, then separate date-enumeration/equality work.


Date simple-content extensions use the existing DateValue accessor at complex roots and terminal paths; attributes use existing owner-aware reads. No new scalar kind or constructor is added. The governing complex component and atomic date content component remain distinct. Ordinary undeclared attributes are Invalid in this date-extension closure even with zero uses; older scalar/decimal behavior is unchanged. [Exact packaged example and limits](date-simple-content-implementation/README.md).

## Datatype composition candidate â€” 25 November 2026

The 0.8 development candidate qualifies DT-101â€“DT-180: bounded hexBinary/base64Binary/QName values through both native facades, finite facets, original namespace contexts, actual owned Core provenance and detached immutable reads. All 11,848 source tests and 10,308 overlapping fresh package-only tests pass; all nine Core1.86.0 signed archives/DLLs match publication. API review preserves 55 exported type names and all existing members, adding seven reflection rows. The frozen pilot remains 21 matches; expanded samples now have20matches/109Unsupported/zero errors. Lists/unions (DT-181â€“DT-300) remain planned. No Schema publication, public query factory or full-XSD/C45 acceptance. [Scope and evidence](datatypes-200/README.md).

## Native list and union candidate â€” 25 November 2026

All 200 datatype contracts (DT-101â€“DT-300) are qualified in the 0.9 development candidate: binary/QName values plus bounded lists/unions, original member provenance and six immutable item-read methods. All 12,907 source tests (1,551 internal / 11,356 public) and 11,356 overlapping fresh package-only public tests pass; all nine signed Core 1.86.0 archives/DLLs match publication. API review preserves 55 exported type names and all earlier members, adding six item-read methods in this phase. The frozen pilot remains 21 matches; the expanded 129 cases now have 25 matches / 104 Unsupported / zero errors. Prior atomic/calendar packets and original upstream fixtures remain unchanged. These are behavioral contracts; they do not represent 200 new XSD features or complete specification coverage. No registry publication, public query factory or full-XSD/C45 acceptance. [Scope and sealed evidence](datatypes-200/README.md).

## Native text datatype candidate â€” 26 November 2026

The 0.10 development candidate qualifies all 200 text contracts, TX-301â€“TX-500: normalizedString, token, language, XML Name/NCName/NMTOKEN, nonempty NMTOKENS and inherited finite string facets. All 14,548 source tests (1,567 internal / 12,981 public) and 12,981 overlapping fresh package-only public tests pass. Sixteen actual Core proof controls and 25 lifecycle/context controls supplement the 1,600 catalog checks. The public API remains 55 exported type names / 630 reflection rows, with zero additions or removals. All nine Core1.86.0 signed archives/DLLs match publication. Frozen21 and expanded25matches/104Unsupported retain zero mismatches or harness errors. Thirty historical contexts are reconciled with original fixture bytes unchanged. This is bounded behavioral coverage; no full-XSD/C45, public query factory or registry publication. [Scope and evidence](text-200/README.md).

## Conditional inclusion feasibility and chameleon preflight - 28 November 2026

The isolated minVersion/maxVersion experiment passes 31,533 source tests (2,234 internal / 29,299 public), preserving all 31,387 prior names and fixtures. Its 69 authored contracts through both facades plus eight native proofs add 146 experimental checks. Identical authored payloads have 138 passing production-baseline checks with explicit baseline expectations. API 55/663 and nine signed Core 1.86.0 payloads match. The unchanged original vc004/vc003 recovered-catalog case now matches through both experimental facades; shipping production still refuses it. Single-text samples remain pilot 21, structural 75 matches / 54 Unsupported and datatype 584 / 14, with zero mismatches/errors. Production source/tests/API/Core/version/controllers are unchanged; no new full package qualification or publication is claimed. [Scope and evidence](conditional-inclusion-feasibility/README.md). Next is separate production adoption/full qualification, followed by bounded chameleon context feasibility.

## Bounded schema version filtering (29 November 2026)

Development 0.55 applies bounded minVersion and maxVersion filtering at fixed XSD 1.1 before native schema checks and catalog discovery. The local candidate passes 31,533 source tests and 29,299 overlapping exact-package consumer tests. The original recovered vc004 case passes through both catalog facades. Type and facet availability predicates remain Unsupported on retained nodes. API 55/663 and nine signed Core 1.86.0 payloads match the prior qualified identities. [Scope and qualification](version-filtering/README.md).

## Bounded chameleon source contexts (29 November 2026)

Development 0.56 supports bounded chameleon projection for named scalar restrictions in explicit closed catalogs. The source URI and effective namespace govern reuse. Canonical projected types retain a private original-source coordinate. Version filtering precedes projection, and QName literals retain their source scope. [Scope and adoption](chameleon-context/README.md).

## Unicode digit escape candidate (1 December 2026)

The Unicode digit escape candidate admits the checked-in SKU schema through `NativeSchemaSession` and `NativeSchemaNodeDataSession`. String pattern `\d` accepts Unicode decimal digits and the resulting scalar preserves the original string. [Scope and evidence](unicode-digit-pattern/README.md).

## XSD word escape candidate (1 December 2026)

The bounded regex candidate accepts XSD word and nonword escapes through both public facades. Their categories include combining marks and symbols as word characters, and classify underscore as punctuation. [Scope and evidence](word-pattern-escapes/README.md).

## XSD name and nondigit escape candidate (1 December 2026)

The bounded regex candidate supports XML name-start, name-character and nondigit pattern escapes and their defined complement behavior. [Scope and evidence](name-and-nondigit-pattern-escapes/README.md).

## XSD Unicode general-category escape candidate (1 December 2026)

The bounded regex candidate supports positive and complement Unicode category escapes in patterns and classes. Classification uses the runtime Unicode database. [Scope and evidence](unicode-general-category-patterns/README.md).

## XSD Unicode block and class subtraction candidate (1 December 2026)

The bounded regex candidate supports positive and complement Unicode block escapes and character-class subtraction. Block names use the case-sensitive XSD grammar and the embedded Unicode 17.0.0 table. [Unicode block evidence](unicode-block-patterns/README.md) ? [Subtraction evidence](character-class-subtraction/README.md).

## Atomic xsi:type selection on anyType roots (1 December 2026)

A document root declared as xs:anyType can select a supported built-in atomic simple type through xsi:type. The selected type governs the value and rejects element children and ordinary attributes. [Scope and evidence](anytype-root-scalar-selection/README.md).

## Extended sequence terminal occurrences (1 December 2026)

A single simple-valued sequence particle can declare a large or unbounded maximum. An instance with more than 16 occurrences receives a representation-capacity diagnostic. [Scope and evidence](extended-terminal-occurrences/README.md).

## Integer assertion facets (1 December 2026)

Integer-family simple-type restrictions can use supported assertions against $value. False assertions and dynamic type errors yield Invalid. [Scope and evidence](integer-assertion-facets/README.md).

## String assertion facets (1 December 2026)

String-family simple-type restrictions can assert comparisons or suffix checks against $value. Explicit normalize-space affects the assertion and leaves the typed string unchanged. [Scope and evidence](string-assertion-facets/README.md).

## Provided value constraints on xs:anyType (1 December 2026)

Supported anyType roots and sequence terminals validate supplied fixed text and permit supplied content with a default. Empty content requiring insertion remains Unsupported. [Scope and evidence](anytype-provided-value-constraints/README.md).

## Integer-list simple-content assertions (1 December 2026)

Supported integer-list simple-content extensions can assert count($value) and a bounded every-item modulo predicate. Item reads preserve ordered typed values and original XML. [Scope and evidence](integer-list-content-assertions/README.md).

## Global substitution member type inheritance (1 December 2026)

A global substitution group member without its own type can use a single same-namespace simple-typed head. Particle substitution remains outside the profile. [Scope and evidence](substitution-member-root-type/README.md).

## Closed sequence substitution (1 December 2026)

A supported sequence reference can assess direct same-type substitution members. The actual matched declaration supplies value constraints and abstractness, while occurrence bounds come from the reference. [Scope and evidence](sequence-substitution-members/README.md).

## Closed choice and all substitution (1 December 2026)

Supported choice and all references can assess direct same-type substitution members. A head and its member share one reference particle and keep their own declarations. [Scope and evidence](choice-all-substitution-members/README.md).

## Explicit block controls on global atomic elements (1 December 2026)

Supported global atomic elements honor explicit block flags for head substitution and restricted xsi:type overrides. Members remain independently assessable. [Scope and evidence](global-element-substitution-blocks/README.md).

## Substitution-only schema block defaults (1 December 2026)

A substitution-only blockDefault applies to declarations without block. An explicit empty block clears it. Ordinary same-namespace catalog includes require equivalent defaults. [Scope and evidence](schema-substitution-block-default/README.md).

## Direct restriction substitution members (1 December 2026)

A direct substitution member may name an admitted atomic type that immediately restricts the head type. Assessment uses member facets and retains the actual declaration. [Scope and evidence](direct-restriction-substitution-members/README.md).

## Atomic restriction-chain substitution (2 December 2026)

A direct substitution member can use a supported atomic type derived through multiple recorded restriction steps. Head restriction blocking still applies. [Scope and evidence](atomic-restriction-chain-substitution/README.md).

## Transitive substitution affiliations (2026-12-02)

A reference to a global head can match a member affiliated through intermediate heads. The referenced head controls blocking, and the matched member supplies the type and value constraints. [Scope and evidence](substitution-affiliation-chains/ADOPTION.md).

## Multiple substitution heads (2026-12-02)

A global member can list several substitution heads. When the member omits its type, it inherits the type of the first named head. That type must qualify for each head. [Scope and evidence](multiple-substitution-heads/ADOPTION.md).

## Inline substitution member types (2026-12-02)

A member can declare an inline atomic restriction. The member?s inline type supplies its facets, and the head?s blocking still controls particle matching. [Scope and evidence](inline-substitution-member-types/ADOPTION.md).

## Element final for substitution affiliations (2026-12-02)

A global atomic head with final="restriction" rejects direct affiliations that derive their type by restriction. The block attribute controls whether a qualifying member can match a particle. [Scope and evidence](element-substitution-final/ADOPTION.md).

## Integer substitution under decimal heads (2026-12-02)

A decimal head can accept an eligible integer-family member. The member retains its integer lexical rules, bounds, and typed value. [Scope and evidence](integer-decimal-substitution/ADOPTION.md).

## Schema-wide element blocking (2026-12-02)

Set blockDefault on the schema to control element substitutions and restricted atomic instance-type overrides. An explicit block on a supported element declaration replaces that default. [Scope and evidence](schema-block-default/ADOPTION.md).

## Empty substitution-head lists (2026-12-02)

A global declaration with an empty substitutionGroup list has no affiliations. Its explicit or inline type applies, and the usual anyType default applies when it has neither. [Scope and evidence](empty-substitution-head-lists/ADOPTION.md).

## List restrictions in substitution groups (2026-12-02)

A restricted list can substitute for a head declared with its base list type. Validation and typed-item reads use the matched member?s facets and item type. [Scope and evidence](list-restriction-substitution/ADOPTION.md).

## Union restrictions in substitution groups (2026-12-02)

A restricted union can substitute for a head declared with its base union type. Assessment applies the matched member?s facets and returns the selected atomic value. [Scope and evidence](union-restriction-substitution/ADOPTION.md).

## Union membership in substitution groups (2026-12-02)

A union-typed head can accept a member whose type derives from an eligible union member type. Assessment uses the matched element declaration and preserves its typed value. [Scope and evidence](union-membership-substitution/ADOPTION.md).

## Explicit blocking on list and union elements (2026-12-02)

List and union heads can declare block for particle matching and final for direct affiliation checks. An explicit block value overrides the schema default. [Scope and evidence](compound-element-substitution-controls/ADOPTION.md).

## Atomic xsi:type selection through union membership (2026-12-02)

A union-typed element can use xsi:type to select an eligible atomic type. The declaration?s restriction block and the selected type?s lexical and value constraints apply. [Scope and evidence](union-member-instance-type/ADOPTION.md).

## List xsi:type selection through union membership (2026-12-02)

A union-typed element can use xsi:type to select an eligible list. The selected list supplies its facets, and the typed-item readers return its items in order. [Scope and evidence](list-member-instance-type/ADOPTION.md).

## Union-valued xsi:type through union membership (2026-12-02)

A union-typed element can use xsi:type to select an eligible union. The selected union supplies its own facets and determines whether the result is atomic or a list. [Scope and evidence](nested-union-instance-type/ADOPTION.md).

## Integer xsi:type on decimal declarations (2026-12-02)

An xs:decimal declaration can use xsi:type to select an eligible integer type. The selected type supplies its lexical rules and bounds, and the original declaration retains its blocking and fixed-value checks. [Scope and evidence](integer-decimal-instance-type/ADOPTION.md).

## Orders catalog mixed-content occurrences (2026-12-02)

A mixed parent with a single simple-valued sequence particle whose maximum is extended can assess up to 15 children. An instance exceeding that capacity returns Unsupported with RepresentationCapacity. [Scope and evidence](orders-mixed-occurrences/ADOPTION.md).

## Explicit closed content - 2 December 2026

Both native facades accept explicit mode="none" on supported inline root atomic sequences. Extra children fail instance validation, and an xs:any child under mode="none" fails schema compilation. [Adoption and verification](closed-open-content/ADOPTION.md)

## Strict suffix on an empty sequence - 2 December 2026

Both native facades accept an inline root with an empty sequence and an explicit strict suffix. A matching child with an original global atomic declaration is assessed using that declaration. [Adoption and verification](empty-strict-suffix/ADOPTION.md)

## Lax suffix on an empty sequence - 2 December 2026

Both native facades can read matching undeclared text leaves under an explicit lax suffix on a bare empty sequence. Matching declared children retain typed assessment and validation errors. [Adoption and verification](empty-lax-suffix/ADOPTION.md)

## Explicit open content precedence - 2 December 2026

Both native facades can assess schemas in the bounded inline-root profile where each owner explicitly overrides the validated schema default. [Adoption and verification](open010-default-precedence/ADOPTION.md)

## Schema default on a bare empty sequence - 2 December 2026

Both native facades can assess a single inline root with a bare empty sequence under a strict or lax schema suffix. An applicable default uses the same suffix rules as an explicit declaration. [Adoption and verification](default-open-empty/ADOPTION.md)

## Schema default suffix on a mixed root - 2 December 2026

Both native facades preserve the mixed root text and wildcard child order on export under the bounded schema-default suffix profile. [Adoption and verification](default-open-mixed/ADOPTION.md)

## Repeated required sequence particles - 2 December 2026

Both native facades can assess bounded local sequence particles with minima above one. Counts below the minimum or above the maximum are rejected. [Adoption and verification](required-repeated-particles/ADOPTION.md)

## Explicit interleave on a local sequence - 2 December 2026

Both native facades preserve the original child order under the bounded explicit interleave profile, and reject counts outside the declared sequence bounds. [Adoption and verification](open007-interleave/ADOPTION.md)

## Implicit lax interleave on a named type - 2 December 2026

Both native facades expose wildcard leaves from admitted named interleave owners. The node-data facade preserves the leaf path through the original owner. [Adoption and verification](named-empty-interleave/ADOPTION.md)

## Imported named empty complex types - 2 December 2026

Both native catalog facades resolve references to an admitted imported empty complex type by its expanded name, even when a local type has the same local name. [Adoption and verification](imported-empty-complex/ADOPTION.md)

## Imported attribute groups - 2 December 2026

Both native catalog facades accept explicit references to bounded imported attribute groups. Qualified uses and explicit unqualified overrides retain their source names. [Adoption and verification](foreign-attribute-groups/ADOPTION.md)

## Source-local catalog default attributes - 2 December 2026

Both native catalog facades accept the original open205 positive input and reject double application of its foreign attributes on the imported owner. [Adoption and verification](catalog-source-defaults/ADOPTION.md)

## Chameleon attribute wildcard - 3 December 2026

Both native catalog facades accept the bounded empty chameleon owner and evaluate its negative attribute namespace constraint against the effective namespace. [Adoption and verification](chameleon-wild011/ADOPTION.md)

## Chameleon element wildcard - 3 December 2026

Both native facades accept a sole optional lax negative wildcard on a supported inline root, including the bounded chameleon include route. [Adoption and verification](chameleon-wild012/ADOPTION.md)

## Chameleon simple-content extension - 3 December 2026

Both native facades can assess a named simple-content extension with a local attribute group supplied by a supported chameleon source. [Adoption and verification](chameleon-cte018/ADOPTION.md)

## Text restriction attribute references - 3 December 2026

Both native facades expose explicit and inherited attributes on the supported text restriction path and assess each against its original type. [Adoption and verification](simple-restriction-attributes/ADOPTION.md)

## Chameleon restriction attribute references - 3 December 2026

Both native catalog facades assess the original qualified integer and ID attributes on the ctE019 restriction. [Adoption and verification](chameleon-cte019/ADOPTION.md)

## Unused location-free imports - 3 December 2026

Both native facades accept the bounded unused import while retaining literal namespace comparison for the entry element. [Adoption and verification](location-free-import/ADOPTION.md)

## Literal relative wildcard namespaces - 3 December 2026

Both native facades distinguish a literal relative target namespace from other lexical spellings in positive and negative wildcard constraints. [Adoption and verification](relative-wildcard-namespace/ADOPTION.md)

## Unused notation declarations - 3 December 2026

Both native facades can compile schemas with supported unused notation declarations. Notation identifiers do not trigger resource retrieval. [Adoption and verification](unused-notation/ADOPTION.md)

## Empty redefine - 3 December 2026

The native catalog facades accept empty redefine with a location permitted by the closed-catalog URI policy. If the location matches a supplied document, the facades apply the existing include compatibility checks. [Adoption and verification](empty-redefine/ADOPTION.md)

## Unresolved include - 3 December 2026

Native catalog requests can compile with an unmatched include when the assembled declarations suffice. A referenced but undeclared component still prevents compilation. [Adoption and verification](unresolved-include/ADOPTION.md)

## Unresolved relative import - 3 December 2026

A nonempty relative import namespace with a supplied, unmatched catalog location can compile when the assembled declarations suffice. Matching a supplied catalog key still requires an absolute import namespace. [Adoption and verification](unresolved-relative-import/ADOPTION.md)

## Inherited scalar type alternatives - 3 December 2026

Both native facades can select nonNegativeInteger for a local integer sequence child using an explicit inheritable string attribute on the immediate parent. Export preserves the original XML attributes. [Adoption and verification](cta-inherited-scalar/ADOPTION.md)

## Integer child parity assertion - 4 December 2026

The native nested sequence profile accepts child-name mod 2 = 0 on a single required local integer child without changing its exported XML. [Adoption and verification](cta-inherited-complex/PARITY-ADOPTION.md)

## Assertion-only complex extension - 4 December 2026

A named complex type can extend a bounded named integer sequence with a parity assertion alone. The derived type keeps the base child declaration and applies the parity test during assessment. [Adoption and verification](cta-inherited-complex/EXTENSION-ADOPTION.md)

## Inherited Boolean complex alternative - 4 December 2026

An admitted Boolean discriminator can select an inline parity extension on a fixed local complex child. The inherited value stays in the selector context and child export preserves its physical attributes. [Adoption and verification](cta-inherited-complex/BOOLEAN-ADOPTION.md)

## Extended complex occurrence - 4 December 2026

The native catalog can assess an extended maximum on one bounded complex sequence owner. An exceeded finite maximum is Invalid, and exceeding native capacity within the declared maximum is Unsupported. [Adoption and verification](cta-inherited-integer/OCCURRENCE-ADOPTION.md)

## Finite inherited integer type table - 4 December 2026

The bounded native table selects string at or below 10 and integer above 10 for one text-only anyType child. An absent parent attribute leaves the declared type in effect. [Adoption and verification](cta-inherited-integer/FINITE-CTA-ADOPTION.md)

## Extended inherited integer alternatives - 4 December 2026

The bounded native integer table works on extended sole complex particles under the existing per-document capacity. The selected type and original declaration remain separately available in native facts. [Adoption and verification](cta-inherited-integer/EXTENDED-CTA-ADOPTION.md)

## Retained attributes on string restrictions - 4 December 2026

The bounded named restriction preserves the original optional integer attribute and validates its supplied lexical value through the normal attribute path. [Adoption and verification](cta0042-beta6/ATTRIBUTE-ADOPTION.md)

## String castability predicates - 4 December 2026

Native string restrictions admit $value castable as xs:integer and $value castable as xs:double with an in-scope schema namespace prefix. Malformed lexical values make the predicate false and parser capacity refusals propagate. [Adoption and verification](cta0042-beta6/CASTABILITY-ADOPTION.md)

## Complex simple-content castability - 4 December 2026

The bounded named complex restriction accepts one integer or double castability assertion over its string content with the inherited optional integer attribute. The string value and original attribute declaration are preserved in native facts. [Adoption and verification](cta0042-beta6/COMPLEX-CASTABILITY-ADOPTION.md)

## Ordered local lexical type alternatives - 4 December 2026

A local sequence position in the bounded profile selects the first matching branch using the XML attribute value. For example, `01` goes to the declared fallback when the table tests for `1`. The chosen plan still validates the attribute as an integer. [Adoption and verification](cta0042-beta6/LOCAL-TYPE-TABLE-ADOPTION.md)

## Fixed-one same-name type tables - 4 December 2026

A direct fixed-one sequence can bind separate original declarations for the same expanded name when their lexical type tables are equivalent. Governing types and attribute ownership follow the position of each instance element. [Adoption and verification](cta0042-beta6/SAME-NAME-TYPE-TABLE-ADOPTION.md)

## Named element-only sequence restriction - 4 December 2026

A named element-only restriction in the bounded profile can make retained string children required and omit optional base positions. The base’s optional unqualified Boolean attribute is retained and validated through the original declaration. [Adoption and verification](cta-boolean-global/RESTRICTION-ADOPTION.md)

## Global Boolean-cast type alternative - 4 December 2026

A typed root with the bounded Boolean-cast alternative selects its named restriction for true or 1. False, 0 and absence use the declared type. The original root and attribute declarations remain available with the governing type. [Adoption and verification](cta-boolean-global/GLOBAL-SELECTOR-ADOPTION.md)

## Root integer uniqueness - 5 December 2026

A root can declare one unique constraint on a qualified integer child sequence using a prefixed direct child selector and a self field. Integer lexical aliases collide, and the existing sequence capacity still applies. [Adoption and verification](schema-identity-unique-preflight/ADOPTION.md)

## Optional attributes on named integer content - 5 December 2026

A bounded named integer simple-content type accepts one optional unqualified integer attribute and one optional unqualified string attribute. The typed content and attributes retain their original declaration identities. [Adoption and verification](schema-identity-unique-preflight/INTEGER-ATTRIBUTE-ADOPTION.md)

## Extended named content occurrence - 5 December 2026

A sole bounded-profile sequence particle with named integer simple content or empty content can declare an extended maximum. With the two supported attributes the assessment covers up to sixteen occurrences. A larger valid sequence receives the existing representation capacity refusal. [Adoption and verification](schema-identity-unique-preflight/NAMED-REPETITION-ADOPTION.md)

## Root uniqueness with two attribute fields - 5 December 2026

The bounded root unique selector can compare an optional integer and optional string attribute on the same selected child. Missing fields omit the tuple. Empty strings participate, and integer lexical aliases compare as the same value. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-TUPLE-ADOPTION.md)

## Root uniqueness with an integer attribute and self field - 5 December 2026

A two-field root unique constraint can pair an optional unqualified integer attribute with the integer simple content selected by a self field. Either field order is supported and a missing attribute omits that tuple. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-SELF-ADOPTION.md)

## Extended named two-child occurrence - 5 December 2026

The bounded repeated named element-only shape accepts up to eight instances of its two-child sequence. A schema-valid ninth occurrence exceeds native capacity. Counts beyond a finite schema maximum are invalid. [Adoption and verification](schema-identity-unique-preflight/KEY-REPETITION-ADOPTION.md)

## Root keys over required scalar children - 5 December 2026

A root key can select the sole named repeated two-child sequence and compare the required integer child alone or together with the required string child. The descendant selector abbreviation is admitted when it can match only those sequence owners. [Adoption and verification](schema-identity-unique-preflight/ROOT-KEY-ADOPTION.md)

## Extended named two-child occurrence with an optional attribute - 5 December 2026

The bounded named two-child particle admits one optional unqualified integer attribute. The two scalar children still limit assessment to eight occurrences under the existing native budget. [Adoption and verification](schema-identity-unique-preflight/MIXED-KEY-REPETITION-ADOPTION.md)

## Root key over a child and attribute - 5 December 2026

A root key can pair the required integer child with the admitted unqualified integer attribute. The key requires an attribute value on every selected owner even when the schema declares the attribute optional. [Adoption and verification](schema-identity-unique-preflight/MIXED-KEY-ADOPTION.md)

## Shared occurrence budget for two named sequences - 5 December 2026

The bounded department and employee sequence shapes charge three and four scalar slots per occurrence against one sixteen-slot document budget. A finite maximum remains independently enforced. [Adoption and verification](schema-identity-unique-preflight/SHARED-REPETITION-ADOPTION.md)

## Independent keys on the shared root sequence - 5 December 2026

The bounded shared sequence accepts two root keys, each with a required built-in int child field on its own selected owner. Equal values are allowed across the two different keys. [Adoption and verification](schema-identity-unique-preflight/SHARED-ROOT-KEYS-ADOPTION.md)

## Root key reference on the shared sequence - 5 December 2026

Both native assessment facades support a root keyref from the second owner?s required xs:int child to the first owner?s named xs:int child key on the closed shared sequence. A missing matching key value makes the instance invalid. [Adoption and verification](schema-identity-unique-preflight/ROOT-KEYREF-ADOPTION.md)

## Expanded shared occurrence for department and employee - 5 December 2026

Both native assessment facades can assess the expanded repeated scalar sequences with a single optional unqualified integer attribute on the first owner and a fifth required integer child on the second. Element scalars still share a sixteen-slot capacity. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-SHARED-SEQUENCE-ADOPTION.md)

## Attribute-backed key on the shared root - 5 December 2026

With three admitted root keys, the first owner’s optional unqualified integer attribute becomes required on every selected owner. Integer aliases count as duplicates within that key. [Adoption and verification](schema-identity-unique-preflight/ATTRIBUTE-ROOT-KEY-ADOPTION.md)

## Two references on the expanded shared root - 5 December 2026

Both native assessment facades can enforce two root references from distinct required integer children to the element-backed and attribute-backed keys on the first owner. Matching uses the referenced key’s typed value set. [Adoption and verification](schema-identity-unique-preflight/DUAL-ROOT-KEYREF-ADOPTION.md)

## Bounded five-level sequence for nested identity constraints - 5 December 2026

Both native assessment facades can assess the bounded five-level sequence shape with text-only anyType terminals using the existing canonical anyType projection. [Adoption and verification](schema-identity-unique-preflight/NESTED-KEYREF-STRUCTURE-ADOPTION.md)

## Outer key on the bounded five-level sequence - 6 December 2026

The bounded outer key accepts empty selections and selected string values, including the empty string. A selected field governed by anyType makes the instance invalid. [Adoption and verification](schema-identity-unique-preflight/OUTER-KEY-ADOPTION.md)

## Nested keyref scope for idZ008 - 6 December 2026

An admitted nested keyref with a typed value cannot use a key table on an ancestor. The profile also accepts an empty selection and rejects an ineligible anyType field. [Adoption and verification](schema-identity-unique-preflight/SCOPED-KEYREF-ADOPTION.md)

## Direct NOTATION enumeration - 6 December 2026

Direct restrictions of xs:NOTATION with a finite enumeration can assess declared notation names, including prefix aliases. A QName outside the enumeration is invalid. [Adoption and verification](coverage-driven-400/NOTATION-ENUMERATION-ADOPTION.md)

## Derived NOTATION enumeration on nested attributes - 6 December 2026

The native profile can assess a nested attribute whose NOTATION type adds one enumeration-only restriction over a direct NOTATION enumeration. [Adoption and verification](coverage-driven-400/NOTATION-DERIVED-ADOPTION.md)

## Lexical NOTATION pattern over an enumeration - 6 December 2026

A NOTATION restriction over an admitted enumeration can apply a lexical pattern. An alternative prefix can satisfy enumeration equality and still fail the pattern. [Adoption and verification](coverage-driven-400/NOTATION-PATTERN-ADOPTION.md)

## Deprecated NOTATION length facets - 6 December 2026

The bounded NOTATION restriction profile accepts length, minLength and maxLength on a derived enumeration type. The facets check schema component consistency under the XSD 1.1 rules. [Adoption and verification](coverage-driven-400/NOTATION-LENGTH-ADOPTION.md)

## Bounded repeated choice of product records - 6 December 2026

Bounded repeated choices over the closed flattened product layouts accept mixed and recurring branches. Duplicate IDs across products make the document invalid. [Adoption and verification](coverage-driven-400/PRODUCT-CHOICE-ADOPTION.md)

## Direct extension of the abstract product type - 6 December 2026

The direct product extension validates the inherited scalar prefix before the two appended string children. Its original optional ID participates in document-wide uniqueness. [Adoption and verification](coverage-driven-400/PRODUCT-EXTENSION-ADOPTION.md)

## Concrete string and date extensions of the abstract media type - 6 December 2026

The bounded product profile admits concrete media types with required string and date suffixes over the abstract product extension. ID uniqueness applies across all choices and extension branches. [Adoption and verification](coverage-driven-400/PRODUCT-MEDIA-ADOPTION.md)

## Required local skip particle after a date - 6 December 2026

The native profile can assess a required built-in date followed by one text-only local skip wildcard leaf, including a leaf whose name also has a global declaration. [Adoption and verification](expanded-conformance/WILD080-SKIP-ADOPTION.md)

## Global unconditional integer type alternative - 6 December 2026

The bounded global default integer alternative applies when the declaration is used as the validation root. A same-name skip occurrence retains its untyped value and has no governing declaration. [Adoption and verification](expanded-conformance/WILD080-ALTERNATIVE-ADOPTION.md)

## Named mixed types without explicit particles - 7 December 2026

Both native facades can assess a directly declared named mixed type with no particles or attribute uses. The element accepts character content or an empty instance and rejects element children. Its aggregate text is available through the existing untypedAtomic value surface. [Scope and fixture replay](expanded-conformance/PARTICLE-FREE-MIXED-ADOPTION.md)

## Fixed anyType roots with a named mixed xsi:type - 7 December 2026

Both facades can select a named mixed type with no particles or attribute uses from an anyType validation root. When the original root declaration carries a fixed value, the supplied character content must match exactly. A fixed value on an empty instance requires augmentation and reports Unsupported. [Scope and fixture replay](expanded-conformance/FIXED-ANYTYPE-MIXED-ADOPTION.md)

## Patterned string types on undeclared validation roots - 7 December 2026

Both native facades can assess a root against a schema-defined named string restriction identified by xsi:type in a type-only schema. The root facts retain the original name and governing type with no element declaration. An absent xsi:type reports Unsupported and an unknown type in the closed schema reports Invalid. [Scope and verification](expanded-conformance/TYPE-ONLY-PATTERN-ADOPTION.md)

## Self-selecting global identity constraints - 7 December 2026

Both facades support a single named key or unique with a self selector and self field on an implicit-anyType global when used as the validation root. The field rejects an effective anyType and accepts an admitted simple override. The constraint remains scoped to its declaring element. [Scope and verification](expanded-conformance/SELF-IDENTITY-ADOPTION.md)

## Optional sequences on inline mixed roots - 7 December 2026

Both facades support a single optional sequence of two required local anyType or string particles on an admitted inline mixed root. A root can omit both children or contain both once in schema order. Character data is permitted in either form and contributes to the existing mixed aggregate. [Scope and replay](expanded-conformance/OPTIONAL-MIXED-SEQUENCE-ADOPTION.md)

## Fixed values on optional mixed sequences - 7 December 2026

Both facades accept a fixed declaration on the supported optional mixed root shape. Supplied character content must match the fixed value exactly, and element children are invalid. Fixed-value application for empty roots is described in the following section. [Scope and verification](expanded-conformance/OPTIONAL-MIXED-FIXED-ADOPTION.md)

## Fixed value application on an empty optional mixed root - 7 December 2026

Both facades expose the schema-supplied fixed value through their existing root value reads. Export writes the applied text after any original comments or processing instructions, and reassessing that export returns the same value. The original captured node retains its physical content and identity. [Scope and verification](expanded-conformance/OPTIONAL-MIXED-FIXED-APPLICATION-ADOPTION.md)

## Defaults on empty string validation roots - 7 December 2026

Both facades expose a schema-supplied default for an empty validation root declared and governed by xs:string. The existing bounded export writes the applied text after original comments or processing instructions, and reassessing that export returns the same value. Supplied text and an explicit true nil retain their existing behavior. [Scope and verification](schema-rc-readiness/STRING-ROOT-DEFAULT-ADOPTION.md)

## Defaults on referenced anonymous string children - 7 December 2026

Both facades expose the schema-supplied default for an empty child on the admitted sequence path when its reference resolves to a global declaration with an anonymous direct restriction of xs:string. Detached export writes the value at the child's original position, retaining the siblings and markup. [Scope and verification](schema-rc-readiness/REFERENCED-DEFAULT-ADOPTION.md)

## Floating-point value constraints under instance overrides - 7 December 2026

On the admitted empty, non-nilled child path, both facades report Invalid when the stored schema lexical value fails validation under the same-kind floating-point restriction selected by xsi:type. A compatible empty constraint still reports Unsupported pending schema-supplied value application. [Scope and verification](schema-rc-readiness/FLOATING-OVERRIDE-CONSTRAINT-ADOPTION.md)

## Compatible floating-point child defaults under instance overrides - 7 December 2026

Both facades expose the typed default on the admitted empty, non-nilled child route when the schema lexical form validates and denotes the declared value under the same-kind floating-point restriction selected by xsi:type. Detached export writes the retained schema text after any original comments or processing instructions, so the exported value still satisfies lexical patterns. [Scope and verification](schema-rc-readiness/FLOATING-OVERRIDE-DEFAULT-ADOPTION.md)

## Compatible floating-point child fixed values under instance overrides - 7 December 2026

Both facades expose a compatible schema-supplied fixed value on the admitted empty, non-nilled child override route. Detached export preserves the schema lexical form. Supplied contents retain their own spelling and must compare equal to the fixed value. [Scope and verification](schema-rc-readiness/FLOATING-OVERRIDE-FIXED-ADOPTION.md)

## Optional fixed attributes on empty validation roots - 7 December 2026

The existing attribute readers expose schema-supplied values for omitted optional unqualified local fixed uses of xs:int, xs:string and xs:boolean on admitted anonymous empty complex validation roots with directly declared attributes and without a group, schema default attributes, attribute wildcard or xsi:nil request. Detached export includes the retained schema lexical forms and preserves supplied attribute spelling. [Scope and verification](schema-rc-readiness/FIXED-ATTRIBUTE-OMISSION-ADOPTION.md)

## Optional union defaults on simple-content children - 8 December 2026

Both facades expose schema-supplied values for omitted optional local union attributes on the admitted named xs:string extension path. Assessment retains the original named union member selected during compilation. Detached export writes each schema lexical form on its own child and preserves existing supplied attributes. [Scope and verification](schema-rc-readiness/UNION-ATTRIBUTE-DEFAULT-ADOPTION.md)

## Defaults on empty optional mixed roots - 8 December 2026

Both facades expose the schema-supplied default for an empty root on the admitted optional mixed sequence. Detached export appends the value after original markup. Supplied character content and complete ordered child groups retain ordinary mixed-content assessment. [Scope and verification](schema-rc-readiness/OPTIONAL-MIXED-DEFAULT-ADOPTION.md)

## Direct global xs:anySimpleType declarations - 8 December 2026

A direct global xs:anySimpleType element declaration can retain a bounded lexical default alongside other assessable roots. The original component remains available. Assessment of the element itself remains Unsupported while the typed-value mapping is unresolved. [Scope and verification](schema-rc-readiness/ANY-SIMPLE-TYPE-DEFAULT-ADOPTION.md)

## Unbounded references to simple-content children with optional IDs - 8 December 2026

The admitted direct root sequence can use a sole unbounded global reference to an anonymous xs:string simple-content child with one unconstrained optional local xs:ID. The existing nested assessment limits such a sequence to 16 child values, and supplied IDs participate in validation-root identity checks. [Scope and verification](schema-rc-readiness/ID-UNBOUNDED-REFERENCE-ADOPTION.md)

## Optional local ID defaults on referenced simple-content children - 8 December 2026

Both facades expose the schema-supplied xs:ID on the admitted child route and export its retained lexical form. The validation-root ID table counts the default against the original owner, so collisions with supplied IDs or with defaults on other children report Invalid. [Scope and verification](schema-rc-readiness/ID-ATTRIBUTE-DEFAULT-ADOPTION.md)

## Optional local ID defaults on named validation roots - 8 December 2026

Both facades expose an omitted optional local ID default on the admitted named root with one required local xs:IDREF child. The default binds to the original root and detached export writes its lexical form. Supplied IDs take precedence, and unbound child references report Invalid. [Scope and verification](schema-rc-readiness/ROOT-ID-DEFAULT-ADOPTION.md)

## Paired optional ID and IDREF defaults on named empty roots - 8 December 2026

Both facades expose schema-supplied values for the admitted pair of optional local ID and IDREF defaults, and detached export writes both lexical forms on the root. Reference resolution uses supplied values when present and rejects unbound references. [Scope and verification](schema-rc-readiness/ROOT-ID-IDREF-DEFAULT-ADOPTION.md)

## Optional local IDREFS defaults on anonymous empty roots - 8 December 2026

Both facades expose the schema-supplied list through their attribute item readers on the admitted anonymous empty-root route. Validation checks each IDREF against the root table. Detached export writes the retained list spelling, and a supplied list takes precedence. [Scope and verification](schema-rc-readiness/IDREFS-DEFAULT-ADOPTION.md)

## Multiple local ID defaults on a named nested owner - 8 December 2026

Both facades expose the schema-supplied ID facts on the admitted nested shape with two local ID uses and two required IDREF children. The original child owns both bindings, and detached export writes both lexical forms on that child. Supplied IDs retain precedence. [Scope and verification](schema-rc-readiness/NESTED-MULTIPLE-ID-DEFAULT-ADOPTION.md)

## Supplied fixed values on qualified named mixed roots - 8 December 2026

Both facades enforce fixed-value equality on the admitted named mixed root with one optional local xs:byte particle. Supplied text and markup are preserved, and element children report Invalid. Empty-content application remains outside this assessment slice. [Scope and verification](schema-rc-readiness/NAMED-MIXED-FIXED-ADOPTION.md)

## Fixed values on empty qualified named mixed roots - 8 December 2026

Both facades apply the fixed value to empty content on the qualified named mixed root when its original type governs assessment. Detached export appends the schema-supplied text after original markup. Supplied contents retain the existing fixed-value checks. [Scope and verification](schema-rc-readiness/NAMED-MIXED-FIXED-APPLICATION-ADOPTION.md)

## Single required choice over a named empty complex child - 8 December 2026

Both facades assess the admitted single required choice branch through its named empty complex type and check the supplied local fixed xs:string attribute. The original child type and owner are preserved. [Scope and verification](schema-rc-readiness/SINGLE-COMPLEX-CHOICE-ADOPTION.md)

## Implicit xs:anySimpleType on qualified local fixed attributes - 8 December 2026

Both facades assess supplied fixed attributes on the admitted named empty child route with canonical xs:anySimpleType identity. Bosak compares the schema and supplied lexical forms ordinally and exposes the XDM value as xs:untypedAtomic. [Scope and verification](schema-rc-readiness/IMPLICIT-FIXED-ATTRIBUTE-ADOPTION.md)

## Omitted optional implicit fixed attributes on named children - 8 December 2026

Both facades expose an omitted optional fixed value on the admitted qualified child attribute route. Detached export associates the schema-supplied value with the original attribute namespace and child. Required absence remains Invalid. [Scope and verification](schema-rc-readiness/IMPLICIT-FIXED-ATTRIBUTE-APPLICATION-ADOPTION.md)

## Grouped attributes on a single named choice branch - 8 December 2026

Both facades assess the explicitly typed grouped choice shape. Supplied fixed text and optional global integer references on the root and child use the existing attribute checks and preserve their original declaration identities. [Scope and verification](schema-rc-readiness/ATTRIBUTE-GROUP-CHOICE-ADOPTION.md)

## Implicit xs:anySimpleType in grouped choice attributes - 8 December 2026

Both facades expose the supplied values of the admitted implicit local and group-declared attributes as xs:untypedAtomic under their canonical xs:anySimpleType declarations. Fixed lexical equality and both global references retain the existing checks. [Scope and verification](schema-rc-readiness/GROUPED-IMPLICIT-ATTRIBUTE-ADOPTION.md)

## Omitted optional grouped fixed attributes on named children - 8 December 2026

Both facades expose the schema-supplied optional grouped fixed value on the admitted child route and export it with the original attribute namespace. Supplied attributes and markup are retained. [Scope and verification](schema-rc-readiness/GROUPED-FIXED-ATTRIBUTE-APPLICATION-ADOPTION.md)

## Bounded two-item purchase-order sequence - 8 December 2026

The admitted finite two-item purchase-order shape retains both addresses and their existing attribute checks. Its compile budget admits the 21-scalar schema maximum while retaining the existing node, depth and attribute ceilings. [Scope and verification](schema-rc-readiness/PURCHASE-ORDER-BOUNDED-ITEMS-ADOPTION.md)

## Unbounded purchase-order items with explicit assessment capacity - 8 December 2026

The qualified named item sequence retains the original unbounded declaration. Native assessment accepts up to two items while preserving ordinary order and value checks. A third matching item reports Unsupported for capacity. [Scope and verification](schema-rc-readiness/PURCHASE-ORDER-UNBOUNDED-ITEMS-ADOPTION.md)

## Omitted optional fixed country on purchase-order addresses - 8 December 2026

Both facades expose the schema-supplied xs:NMTOKEN country value on the admitted nested address route. Detached export writes the retained spelling on the corresponding address. Supplied country values still require fixed-value equality. [Scope and verification](schema-rc-readiness/PURCHASE-ORDER-COUNTRY-FIXED-ADOPTION.md)

## Explicit lax suffix on a named empty-sequence type - 8 December 2026

Both native facades accept a matching lax wildcard child on a named type with an explicit suffix and a bare empty sequence. A sibling using a closed type from an included document rejects extra children. Schema-document default inheritance for this shape remains pending. [Scope and specification pin](schema-rc-readiness/DOCUMENT-SCOPED-OPEN-CONTENT-NEXT-CONTRACT.md)

## Document-scoped default lax suffix - 8 December 2026

A closed same-namespace catalog can apply a lax default suffix on a named empty-sequence type and a supported inline mixed root sequence from the declaring document. An included source may declare its own default. A default from the including document leaves types declared in an included source without a default closed. [Scope and upstream replay](schema-rc-readiness/DOCUMENT-SCOPED-OPEN-CONTENT-NEXT-CONTRACT.md)

## Direct catalog override of a named complex type - 8 December 2026

A closed same-namespace catalog can replace a named complex type with a bare empty sequence through a single entry-schema override. The replacement uses the transformed target's default open content. The target's other declarations remain in scope. [Scope and replay](schema-rc-readiness/OVERRIDE-OPEN-CONTENT-NEXT-CONTRACT.md)

## Repeated typed sequence through direct override - 8 December 2026

A direct same-namespace override can replace a named complex type with a bare sequence of three required integer leaves. A sole unbounded local particle can use that named type under the existing nested assessment budget. Five occurrences fit this shape. A sixth reports Unsupported. [Scope and verification](schema-rc-readiness/OVERRIDE-TYPED-SEQUENCE-NEXT-CONTRACT.md)

## Integer simple-type restriction through direct override - 8 December 2026

A direct same-namespace closed-catalog override can replace one named simple type with a restriction of built-in xs:integer carrying a single maxInclusive facet. The replacement's QName bindings follow it into the target and the existing integer restriction compiler enforces the inclusive bound. [Scope and verification](schema-rc-readiness/OVERRIDE-INTEGER-FACET-NEXT-CONTRACT.md)

## Named-type global element replacement through direct override - 8 December 2026

A direct same-namespace closed-catalog override can replace one global element whose replacement supplies a name and a type reference in the same schema namespace. The normal global reference path applies the replacement type at each occurrence. [Scope and verification](schema-rc-readiness/OVERRIDE-GLOBAL-DATE-NEXT-CONTRACT.md)

## Bounded recursive global section through direct override - 8 December 2026

A single global element can declare a required string child, an optional unbounded reference to itself and a required decimal attribute. The same shape can replace a global declaration through direct same-namespace override. Assessment reuses the declaration at every level and allows three recursive owner levels and sixteen owners. Larger instances report Unsupported. [Scope and verification](schema-rc-readiness/OVERRIDE-RECURSIVE-SECTION-NEXT-CONTRACT.md)

## Finite choice of named records or a NOTATION scalar - 8 December 2026

A direct root choice can select a branch containing up to two occurrences of a named record with three required text-only anyType leaves and an optional NOTATION attribute, or a single scalar NOTATION branch. Both facades preserve the attribute owner paths of repeated records. [Scope and verification](schema-rc-readiness/OVERRIDE-NOTATION-CHOICE-NEXT-CONTRACT.md)

## Unbounded record branch of a NOTATION choice - 8 December 2026

The supported direct root choice also admits an unbounded named record branch. The existing nested scalar budget allows five three-leaf records and reports Unsupported at the sixth. A single scalar NOTATION branch remains an exclusive alternative. [Scope and verification](schema-rc-readiness/OVERRIDE-NOTATION-CHOICE-NEXT-CONTRACT.md)

## Multi-declaration NOTATION choice through direct override - 8 December 2026

A direct same-namespace closed-catalog override can replace two notation declarations, one NOTATION enumeration type and one root choice together. The replacements keep the surrounding target and entry declarations in scope. The choice uses the existing record assessment budget. [Scope and verification](schema-rc-readiness/OVERRIDE-NOTATION-CHOICE-NEXT-CONTRACT.md)

## Named lax interleave with a bare empty sequence - 8 December 2026

A supported named complex type with implicit lax interleave may explicitly contain a bare empty sequence. Both native facades preserve the original type and apply the existing wildcard namespace and assessment limits. [Scope and verification](schema-rc-readiness/REDEFINE-OPEN-CONTENT-NEXT-CONTRACT.md)

## Named empty restriction of a lax interleave base - 8 December 2026

A closed same-namespace catalog can apply a source-local default suffix to a separately named empty-sequence restriction of a named lax interleave type. The finite suffix namespace set must fit within the base wildcard, and the derived type keeps its base link. The restriction remains closed when its source default does not apply to empty content. [Scope and verification](schema-rc-readiness/REDEFINE-OPEN-CONTENT-NEXT-CONTRACT.md)

## Direct redefine of a named lax interleave type - 8 December 2026

A closed same-namespace catalog can redefine one included named lax interleave type through a bare empty-sequence restriction. Named references use the redefined type. Its derivation retains the anonymous original base, and the redefining document supplies the applicable default suffix. [Scope and verification](schema-rc-readiness/REDEFINE-OPEN-CONTENT-NEXT-CONTRACT.md)

## Attribute-group self-reference through direct redefine - 8 December 2026

A closed same-namespace catalog can redefine one attribute group by combining its original direct typed attribute uses with one group declared in the redefining document. The original namespace bindings and canonical uses are retained, and duplicate expanded-name checks apply to the resulting group. [Scope and verification](schema-rc-readiness/REDEFINE-ATTRIBUTE-GROUP-NEXT-CONTRACT.md)

## Direct integer enumeration redefine - 8 December 2026

A closed same-namespace catalog can redefine one named xs:int enumeration through another integer enumeration. The original component remains the anonymous base in its source namespace, and the declared type enforces the narrower inherited value space. [Scope and verification](schema-rc-readiness/REDEFINE-INTEGER-ENUMERATION-NEXT-CONTRACT.md)

## Two-level integer enumeration redefine - 8 December 2026

A closed same-namespace catalog can apply two successive redefinitions of the same named xs:int enumeration. Both retained global roots use the final named type. The two original types remain anonymous in the derivation chain, and each restriction must stay within its immediate base enumeration. [Scope and verification](schema-rc-readiness/REDEFINE-INTEGER-CHAIN-NEXT-CONTRACT.md)

## Named empty complex restriction with local attribute prohibition

Both native facades can assess a named empty complex restriction that explicitly prohibits the sole optional unqualified local xs:string attribute inherited from its empty base. Omitting the attribute validates. Supplying it produces Invalid at the root or through a finite sequence with a global reference. Prohibiting the matching required attribute fails schema compilation. [Scope and adoption](schema-rc-readiness/REDEFINE-PROHIBITED-ATTRIBUTE-NEXT-CONTRACT.md)

## Unbounded singleton choice over a global reference

Both native facades can assess a global root whose inline type consists of one unbounded choice referencing the named empty restriction with a prohibited local attribute. The choice accepts a group minimum of zero or one and assesses up to sixteen matching siblings. The seventeenth matching sibling exceeds representation capacity. The prohibited attribute remains invalid on any assessed child. [Scope and adoption](schema-rc-readiness/REDEFINE-REPEATED-REFERENCE-NEXT-CONTRACT.md)

### Direct redefine of an empty type with a prohibited attribute

Both native catalog facades support the bounded no-namespace self-restriction that removes one optional unqualified string attribute. Global references use the redefined type. The original type remains private to the derivation. [Scope and replay](schema-rc-readiness/REDEFINE-PROHIBITED-ATTRIBUTE-ADOPTION.md)

### Single-field root identity-constraint pairs

Both native catalog facades support a root key or unique constraint paired with a keyref over two distinct unbounded global references in a bare sequence. Assessment supports eight occurrences per particle. Selectors use a single name step with an optional descendant prefix, and fields select an unqualified string attribute or a required string child. Unprefixed XPath names select the local namespace. [Scope and replay](schema-rc-readiness/IDENTITY-PAIR-SEQUENCE-ADOPTION.md)

### Two-field root key with an equivalent forward keyref

The native catalog facades admit a two-string-field key over a no-namespace repeated table and a same-root keyref using the same selector and fields in the same order. Assessment permits up to sixteen owner elements and sixteen string children in total while preserving both schema maxima. [Scope and replay](schema-rc-readiness/IDENTITY-TUPLE-ADOPTION.md)

### Scalar self-key with a qualified table keyref

Both native catalog facades admit a scalar string self-key and a same-root keyref selecting a direct or descendant string row within the bounded named table profile. The table rows and keys share the sixteen-scalar assessment limit. [Scope and package replay](schema-rc-readiness/SCALAR-SELF-KEY-ADOPTION.md)

### Local single-field key and unique over repeated owners

Both native catalog facades admit a root key or unique with a local descendant selector and a local direct string child field on the bounded no-namespace repeated owner. Key fields must be present. Unique fields may be absent. Multiple field matches and duplicate string values produce Invalid. [Scope and replay](schema-rc-readiness/LOCAL-IDENTITY-PATH-ADOPTION.md)

### Local string self-key

Both native catalog facades admit a root key with a local descendant selector and a self field over the bounded repeated string reference. String comparison preserves whitespace. [Scope and replay](schema-rc-readiness/LOCAL-STRING-SELF-KEY-ADOPTION.md)

### Typed self-unique over explicit anyType references

Both native catalog facades admit a bounded unique self field over repeated no-namespace anyType leaves explicitly selected as built-in Boolean or Decimal. Matching lexical text in different admitted types remains distinct. Equivalent values within a type are duplicate fields. [Scope and replay](schema-rc-readiness/TYPED-SELF-UNIQUE-ADOPTION.md)

### Local attribute key over nillable empty owners

Both native catalog facades admit a root key selecting repeated empty owners and their optional unqualified string attribute. A selected owner must supply the key attribute, including when nilled. Assessment permits up to sixteen owners and preserves the unbounded schema maximum. [Scope and replay](schema-rc-readiness/LOCAL-ATTRIBUTE-KEY-ADOPTION.md)
