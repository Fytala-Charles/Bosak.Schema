// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 November 2026
// PURPOSE              : Compiles and assesses the internal finite native decimal schema profile.
// SPECIAL NOTES        : Internal finite native profile; no Core adapter or full XSD 1.1 conformance claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-11-2026     | Implement bounded native decimal backend                                                 |
//                      | Charles Korthout | 0.2   | 15-11-2026     | Share hardened bounded input capture with the internal Core adapter                       |
//                      | Charles Korthout | 0.3   | 19-11-2026     | Carry bounded Unsupported reasons without changing refusal outcomes                       |
//                      | Charles Korthout | 0.4   | 19-11-2026     | Adopt bounded expanded names and optional native assertions                              |
//                      | Charles Korthout | 0.5   | 19-11-2026     | Adopt bounded named complex types and shared expanded component identity                  |
//                      | Charles Korthout | 0.6   | 19-11-2026     | Adopt named decimal restrictions and original named scalar type identity                  |
//                      | Charles Korthout | 0.7   | 19-11-2026     | Share explicit mixed scalar profile with preserved decimal compatibility                  |
//                      | Charles Korthout | 0.8   | 19-11-2026     | Add bounded opt-in Boolean values while preserving decimal and string contracts             |
//                      | Charles Korthout | 0.9   | 19-11-2026     | Add bounded exact integer leaves with original typed provenance                           |
//                      | Charles Korthout | 1.0   | 19-11-2026     | Add bounded named string restrictions with Unicode length and exact enumeration facets      |
//                      | Charles Korthout | 1.1   | 19-11-2026     | Adopt opt-in local root attributes without changing leaf indexes or legacy profiles         |
//                      | Charles Korthout | 1.2   | 20-11-2026     | Adopt bounded decimal simple-content roots with original complex type identity             |
//                      | Charles Korthout | 1.3   | 20-11-2026     | Adopt bounded nested sequences and preserve complete original element assessment         |
//                      | Charles Korthout | 1.4   | 20-11-2026     | Capture original nested attribute owner paths and indexes without changing scalar order  |
//                      | Charles Korthout | 1.5   | 20-11-2026     | Admit unfetched location hints only under the explicitly supplied mixed scalar schema    |
//                      | Charles Korthout | 1.6   | 20-11-2026     | Reuse direct facets for original anonymous local decimal and string definitions          |
//                      | Charles Korthout | 1.7   | 20-11-2026     | Enforce exact integer facets on original element and attribute scalar facts                 |
//                      | Charles Korthout | 1.8   | 20-11-2026     | Assess bounded string assertions from original immediate scalar child values             |
//                      | Charles Korthout | 1.9   | 21-11-2026     | Adopt bounded instance selection with original declaration and governing type identity |
//                      | Charles Korthout | 1.10  | 21-11-2026     | Adopt mixed relative target namespaces and form defaults independently of attribute uses     |
//                      | Charles Korthout | 1.11  | 21-11-2026     | Adopt bounded complex restriction with original and atomic component identities |
//                      | Charles Korthout | 1.12  | 21-11-2026     | Adopt bounded integer simple content with actual component identity |
//                      | Charles Korthout | 1.13  | 21-11-2026     | Adopt bounded contextual and inherited integer assertions |
//                      | Charles Korthout | 1.14   | 21-11-2026     | Probe empty complex typing in isolated copies only |
//                      | Charles Korthout | 1.15   | 22-11-2026     | Probe bounded structural assertions in isolated copies |
//                      | Charles Korthout | 1.16   | 22-11-2026     | Adopt qualified bounded structural and empty-content semantics |
//                      | Charles Korthout | 1.17   | 22-11-2026     | Prototype bounded string patterns and per-assessment accounting |
//                      | Charles Korthout | 1.18   | 22-11-2026     | Adopt qualified bounded native string patterns |
//                      | Charles Korthout | 1.19   | 22-11-2026     | Probe simple scalar roots in isolated source copies only |
//                      | Charles Korthout | 1.20   | 22-11-2026     | Adopt qualified native simple scalar root assessment |
//                      | Charles Korthout | 1.21   | 22-11-2026     | Probe derived integer builtins in isolated source copies |
//                      | Charles Korthout | 1.22   | 22-11-2026     | Adopt qualified bounded builtin integer family |
//                      | Charles Korthout | 1.23   | 23-11-2026     | Adopt qualified bounded native choice |
//                      | Charles Korthout | 1.24   | 23-11-2026     | Adopt qualified bounded root all groups |
//                      | Charles Korthout | 1.25   | 24-11-2026     | Probe revised bounded date transport in isolated source copy |
//                      | Charles Korthout | 1.26   | 24-11-2026     | Adopt qualified bounded native date transport |
//                      | Charles Korthout | 1.27   | 24-11-2026     | Probe bounded date simple content in isolated source copy |
//                      | Charles Korthout | 1.28   | 24-11-2026     | Adopt qualified bounded date simple-content extension |
//                      | Charles Korthout | 1.29   | 24-11-2026     | Probe bounded date enumeration in isolated source only                                      |
//                      | Charles Korthout | 1.30   | 24-11-2026     | Adopt qualified bounded date enumeration and internal value equality |
//                      | Charles Korthout | 1.31   | 24-11-2026     | Resolve named simple date dependencies with bounded cycle guards |
//                      | Charles Korthout | 1.32   | 24-11-2026     | Propagate date restriction character limits through complex compilation |
//                      | Charles Korthout | 1.33   | 24-11-2026     | Propagate shared date pattern contexts through every compilation and assessment route |
//                      | Charles Korthout | 1.34   | 24-11-2026     | Assess Boolean lexical patterns before issuing typed facts |
//                      | Charles Korthout | 1.35   | 25-11-2026     | Compile global attribute catalogs and owner-specific canonical reference uses |
//                      | Charles Korthout | 1.36   | 25-11-2026     | Apply component-preserving attribute-group set union across admitted owners |
//                      | Charles Korthout | 1.37   | 25-11-2026     | Admit bounded closed named sequence model groups |
//                      | Charles Korthout | 1.38   | 25-11-2026     | Preserve imported named simple-type namespaces through private compile metadata |
//                      | Charles Korthout | 1.39   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 1.40   | 25-11-2026     | Validate scalar element constraints against provided original values |
//                      | Charles Korthout | 1.41   | 25-11-2026     | Validate provided effective attribute constraints and fixed override identity |
//                      | Charles Korthout | 1.42   | 25-11-2026     | Preserve mixed sequence content and actual untypedAtomic provenance |
//                      | Charles Korthout | 1.43   | 25-11-2026     | Admit bounded exact native calendar values and original typed transport |
//                      | Charles Korthout | 0.10   | 25-11-2026     | Add bounded binary and namespace-sensitive QName transport |
//                      | Charles Korthout | 0.11   | 25-11-2026     | Preserve bounded list/union types and ordered selected member facts |
//                      | Charles Korthout | 0.12   | 26-11-2026     | Support bounded text datatypes and inherited normalization facets |
//                      | Charles Korthout | 1.44   | 26-11-2026     | Preserve native URI and IEEE floating-point datatype values |
//                      | Charles Korthout | 1.45   | 26-11-2026     | Preserve bounded exact native duration values and provenance |
//                      | Charles Korthout | 1.46   | 26-11-2026     | Add bounded native Gregorian fragments with original typed provenance |
//                      | Charles Korthout | 1.47 | 26-11-2026     | Admit bounded empty groups and original anonymous attribute types |
//                      | Charles Korthout | 1.48 | 26-11-2026     | Preserve original comment and PI nodes while validating content contributions |
//                      | Charles Korthout | 1.49 | 26-11-2026     | Validate identity bindings before returning successful native assessment |
//                      | Charles Korthout | 1.50 | 26-11-2026     | Admit existing declared attributes on bounded empty complex owners |
//                      | Charles Korthout | 1.51 | 26-11-2026     | Check original collapsed integer and decimal lexical patterns before issuing facts |
//                      | Charles Korthout | 1.52 | 26-11-2026     | Carry actual bounded anyType identity separately from ordinary mixed complex types |
//                      | Charles Korthout | 1.53 | 26-11-2026     | Bound actual anyType input and defer wildcard attributes to original owner assessment |
//                      | Charles Korthout | 1.111 | 08-12-2026     | Validate closed attributes on empty named restrictions |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 1.60 | 27-11-2026     | Enforce bounded simple-type final derivation controls.                                   |
//                      | Charles Korthout | 1.61 | 27-11-2026     | Enforce abstract complex types after admitted type resolution.                           |
//                      | Charles Korthout | 1.62 | 27-11-2026     | Preserve bounded anyType nil states and independent wildcard attributes.                |
//                      | Charles Korthout | 1.63 | 27-11-2026     | Preserve original anonymous compound restriction bases and inherited facets.             |
//                      | Charles Korthout | 1.64 | 28-11-2026 | Apply original schema default groups to bounded source complex owners. |
//                      | Charles Korthout | 1.65 | 28-11-2026 | Route scoped zero-use opt-outs through closed attribute validation. |
//                      | Charles Korthout | 1.66 | 28-11-2026 | Adopt original global scalar strict suffix assessment. |
//                      | Charles Korthout | 1.67  | 28-11-2026     | Adopt bounded version-condition preprocessing                                         |
//                      | Charles Korthout | 1.68  | 29-11-2026     | Carry original chameleon source coordinates.                                             |
//                      | Charles Korthout | 1.69  | 02-12-2026     | Share QName resolution with substitution head lists                                     |
//                      | Charles Korthout | 1.70  | 02-12-2026     | Record the canonical integer restriction of decimal                                     |
//                      | Charles Korthout | 1.110  | 08-12-2026     | Carry a private redefine base into nested schema compilation.                            |
// ===========================================================================================================================================================
//                      | Charles Korthout | 0.21  | 26-11-2026     | Preserve absent lax declarations and original node identity.                              |

//                      | Charles Korthout | 1.54  | 26-11-2026     | Add bounded strict attribute wildcards on empty complex owners.                           |
//                      | Charles Korthout | 1.55  | 26-11-2026     | Retain strict wildcard metadata on finite sequence owners.                               |
//                      | Charles Korthout | 1.56  | 26-11-2026     | Retain strict wildcard plans on bounded all/choice roots.                                 |
//                      | Charles Korthout | 1.57  | 27-11-2026     | Preserve strict wildcard plans on bounded noninteger simple-content extensions.           |
//                      | Charles Korthout | 1.58  | 27-11-2026     | Admit lax attribute plans only on the qualified empty-owner path.                         |
//                      | Charles Korthout | 1.59  | 27-11-2026     | Freeze abstract global declarations and reject direct root use before type selection.     |
//                      | Charles Korthout | 1.60  | 01-12-2026     | Validate anyType roots using their selected atomic types                                 |
//                      | Charles Korthout | 1.61  | 01-12-2026     | Guard anyType constraints when an atomic override is requested                           |
//                      | Charles Korthout | 1.62  | 01-12-2026     | Compile and retain bounded assertions over integer list content                          |
//                      | Charles Korthout | 1.63  | 01-12-2026     | Store direct sequence alternatives with original global declarations                     |
//                      | Charles Korthout | 1.64  | 01-12-2026     | Unify direct particle declaration matching across compositors                            |
//                      | Charles Korthout | 1.65  | 01-12-2026     | Keep block controls on the canonical element declaration                                 |
//                      | Charles Korthout | 1.66  | 01-12-2026     | Admit substitution-only schema defaults and atomic local declarations                    |
//                      | Charles Korthout | 1.67  | 02-12-2026     | Compile empty particles for explicit strict suffixes                                     |
//                      | Charles Korthout | 1.68  | 02-12-2026     | Resolve explicitly shadowed schema defaults before compiling globals                     |
//                      | Charles Korthout | 1.69  | 02-12-2026     | Resolve bounded schema defaults on bare empty sequences                                  |
//                      | Charles Korthout | 1.70  | 02-12-2026     | Preserve mixed root assessment with bounded suffixes                                      |
//                      | Charles Korthout | 1.71  | 02-12-2026     | Admit repeated required local sequence particles                                        |
//                      | Charles Korthout | 1.72  | 02-12-2026     | Attach source namespaces to imported empty complex types                                 |
//                      | Charles Korthout | 1.73  | 02-12-2026     | Attach source namespaces to imported attribute groups                                    |
//                      | Charles Korthout | 1.74  | 03-12-2026     | Compile and assess an optional lax element wildcard particle                            |
//                      | Charles Korthout | 1.75  | 03-12-2026     | Validate unused notation declarations in the native profile                             |
//                      | Charles Korthout | 1.76  | 03-12-2026     | Compile the scoped inheritable string attribute use                                     |
//                      | Charles Korthout | 1.77  | 04-12-2026     | Store ordered lexical type alternatives on the original declaration                      |
//                      | Charles Korthout | 1.78  | 04-12-2026     | Assess a selected global sequence while retaining the original root declaration          |
//                      | Charles Korthout | 1.79  | 05-12-2026     | Validate integer uniqueness over assessed values before publishing facts                 |
//                      | Charles Korthout | 1.80  | 05-12-2026     | Admit scoped optional integer and string attributes on named integer content             |
//                      | Charles Korthout | 1.81  | 05-12-2026     | Check assessed attribute tuples before issuing document facts                            |
//                      | Charles Korthout | 1.82  | 05-12-2026     | Pass existing typed child values to mixed unique assessment                              |
//                      | Charles Korthout | 1.83  | 05-12-2026     | Check typed root keys before returning assessed document facts                           |
//                      | Charles Korthout | 1.84  | 05-12-2026     | Supply assessed attribute facts for root key tuples                                      |
//                      | Charles Korthout | 1.85  | 05-12-2026     | Validate both shared root keys before returning document facts                           |
//                      | Charles Korthout | 1.86  | 05-12-2026     | Pass assessed attributes to shared root identity checks.                                 |
//                      | Charles Korthout | 1.87  | 05-12-2026     | Select the root plan before applying the input depth budget.                             |
//                      | Charles Korthout | 1.88  | 06-12-2026     | Assess the bounded outer key after structural assessment.                                |
//                      | Charles Korthout | 1.89  | 06-12-2026     | Assess the bounded nested reference after the outer key.                                 |
//                      | Charles Korthout | 1.90  | 06-12-2026     | Retain validated notation names for scalar compilation.                                  |
//                      | Charles Korthout | 1.91  | 06-12-2026     | Pass original attribute states through repeated choice assessment.                       |
//                      | Charles Korthout | 1.92  | 06-12-2026     | Assess the required skip particle after its typed date.                                  |
//                      | Charles Korthout | 1.93  | 06-12-2026     | Select the global integer alternative before assessment.                                 |
//                      | Charles Korthout | 1.94  | 07-12-2026     | Assess a selected particle-free mixed type against its original declaration.             |
//                      | Charles Korthout | 1.95  | 07-12-2026     | Compile and assess bounded type-only schemas without a root declaration.                 |
//                      | Charles Korthout | 1.96  | 07-12-2026     | Check the effective root type for a self-selecting identity field.                       |
//                      | Charles Korthout | 1.97  | 07-12-2026     | Carry the schema-supplied flag with the assessed element state.                          |
//                      | Charles Korthout | 1.98  | 07-12-2026     | Apply the declared xs:string default to an empty non-nilled validation root.             |
//                      | Charles Korthout | 1.99  | 07-12-2026     | Carry schema-supplied lexical text independently of typed values. |
//                      | Charles Korthout | 1.100 | 07-12-2026     | Carry schema-supplied optional local fixed attributes on empty validation roots.         |
//                      | Charles Korthout | 1.101 | 08-12-2026     | Carry schema-supplied local union defaults on admitted simple-content children.          |
//                      | Charles Korthout | 1.102 | 08-12-2026     | Apply optional local ID defaults with original owner identity.                           |
//                      | Charles Korthout | 1.103 | 08-12-2026     | Apply optional local ID defaults on qualified named validation roots.                    |
//                      | Charles Korthout | 1.104 | 08-12-2026     | Apply paired optional local ID and IDREF defaults on named empty roots.                  |
//                      | Charles Korthout | 1.105 | 08-12-2026     | Apply optional local IDREFS defaults on admitted anonymous empty roots.                  |
//                      | Charles Korthout | 1.106 | 08-12-2026     | Apply optional local ID defaults on the admitted named nested sequence.                  |
//                      | Charles Korthout | 1.107 | 08-12-2026     | Admit a single required choice branch with a named empty complex type.                   |
//                      | Charles Korthout | 1.108 | 08-12-2026     | Preserve implicit anySimpleType and compare supplied fixed attribute text.               |
//                      | Charles Korthout | 1.109 | 08-12-2026     | Preserve implicit anySimpleType on local attributes in the grouped choice profile.       |
//                      | Charles Korthout | 1.112 | 09-12-2026     | Carry the private original complex type through catalog compilation.                     |
//                      | Charles Korthout | 1.113 | 09-12-2026     | Preserve nillability when compiling the admitted empty owner declaration.               |
//                      | Charles Korthout | 1.114 | 09-12-2026     | Compile the scoped implicit attribute on a selected integer field.                        |
//                      | Charles Korthout | 1.115 | 09-12-2026     | Read private namespace metadata for the bounded foreign global element.                   |
//                      | Charles Korthout | 1.116 | 09-12-2026     | Accept private foreign element metadata for the reciprocal import.                        |
//                      | Charles Korthout | 1.117 | 10-12-2026     | Apply the scoped six-level input bound for a nested lax sequence.                          |
//                      | Charles Korthout | 1.118 | 12-12-2026     | Bind one implicit optional attribute on a sole inline date extension.                   |
//                      | Charles Korthout | 1.119 | 12-12-2026     | Bind required and optional implicit attributes on a bounded empty owner.                 |
//                      | Charles Korthout | 1.120 | 12-12-2026     | Compile one integer division assertion on the bounded implicit pair.                     |
//                      | Charles Korthout | 1.121 | 12-12-2026     | Preserve inheritable flags on the admitted local attribute uses.                         |
//                      | Charles Korthout | 1.122 | 13-12-2026     | Assess a directly validated chapter with its selected inline type.                       |
//                      | Charles Korthout | 1.123 | 13-12-2026     | Assess a directly validated lexical table with its selected named restriction.           |
//                      | Charles Korthout | 1.124 | 14-12-2026     | Route the implicit attribute pair to the numeric assertion compiler.                     |
//                      | Charles Korthout | 1.125 | 14-12-2026     | Bind explicit anySimpleType uses on guarded local alternative owners.                    |
//                      | Charles Korthout | 1.126 | 15-12-2026     | Initialize date assertion context once per assessment.                                   |
//                      | Charles Korthout | 1.127 | 15-12-2026     | Keep scalar key references scoped to the current assessed subtree.                       |
//                      | Charles Korthout | 1.128 | 15-12-2026     | Project partially validated mixed XML attribute owners after strict validation.          |
//                      | Charles Korthout | 1.129 | 15-12-2026     | Compile bounded repeated identity owners and check typed fields before publication.      |
//                      | Charles Korthout | 1.130 | 15-12-2026     | Preserve imported namespaces on global attribute declarations.                           |
//                      | Charles Korthout | 1.131 | 15-12-2026     | Separate a recursive group wildcard before ordinary ID use compilation.                  |
//                      | Charles Korthout | 1.132 | 15-12-2026     | Compile XML group catalogs and enforce assessment limits on recursive references.        |
//                      | Charles Korthout | 1.133 | 15-12-2026     | Compare exact integer children and assess Boolean-selected positive integer extensions.  |
//                      | Charles Korthout | 1.134 | 15-12-2026     | Project unconstrained anySimpleType text and compile string selector extensions.         |
//                      | Charles Korthout | 1.135 | 15-12-2026     | Compile a local int attribute or a required global string use on named int content.      |
//                      | Charles Korthout | 1.136 | 15-12-2026     | Bind direct string operands and singleton integer comparisons for finite sequences.      |
//                      | Charles Korthout | 1.137 | 15-12-2026     | Route required skip sequences through bounded subtree assessment.                        |
//                      | Charles Korthout | 1.138 | 15-12-2026     | Bind optional attribute assertions and compare dates using the assessment episode.       |
//                      | Charles Korthout | 1.139 | 15-12-2026     | Admit paired anySimpleType selectors on a standalone named string extension.             |
//                      | Charles Korthout | 1.140 | 15-12-2026     | Share the episode date across attribute assertions and date facets.                     |
//                      | Charles Korthout | 1.141 | 15-12-2026     | Assess temporal alternatives at document roots.                                         |
//                      | Charles Korthout | 1.142 | 16-12-2026     | Retain the inheritable flag on admitted global attribute references.                    |
//                      | Charles Korthout | 1.143 | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      | Charles Korthout | 1.144 | 17-12-2026     | Distinguish unsupported omitted attribute types from malformed QNames.                   |
//                      | Charles Korthout | 1.145 | 18-12-2026     | Keep direct ID admission separate from assembled catalog text.                           |
//                      | Charles Korthout | 1.146 | 18-12-2026     | Allow one optional local int attribute on a namespaced int root type.                    |
//                      | Charles Korthout | 1.147 | 19-12-2026     | Admit an optional implicit local attribute on a standalone named string extension.       |
//                      | Charles Korthout | 1.148 | 19-12-2026     | Allow simple relative namespace lists for empty skip wildcard owners.                    |
//                      | Charles Korthout | 1.149 | 19-12-2026     | Retain the source namespace on imported model group declarations.                        |
//                      | Charles Korthout | 1.150 | 20-12-2026     | Use the selected switch attribute uses at the root and retain its target namespace.     |
//                      | Charles Korthout | 1.151 | 20-12-2026     | Project partial roots after child wildcard assessment.                                   |
//                      | Charles Korthout | 1.152 | 20-12-2026     | Bound strict wildcard recursion even for schemas without anyType.                        |
//                      | Charles Korthout | 1.153 | 20-12-2026     | Apply dynamic input bounds to singleton and repeated strict wildcard owners.             |
//                      | Charles Korthout | 1.154 | 20-12-2026     | Bound local key trees by actual document depth, elements and attributes.                 |
//                      | Charles Korthout | 1.155 | 20-12-2026     | Use the shared anySimpleType component for marked choice attributes.                     |
//                      | Charles Korthout | 1.156 | 21-12-2026     | Apply bounded fixed integer constraints at the document root.                            |
//                      | Charles Korthout | 1.157 | 21-12-2026     | Preserve terminal choice bounds when binding named types.                                |
//                      | Charles Korthout | 1.158 | 21-12-2026     | Evaluate empty-root ID and IDREF equalities after attribute augmentation.                |
//                      | Charles Korthout | 1.159 | 21-12-2026     | Compile one required QName equality on an anonymous empty sequence child.                |
//                      | Charles Korthout | 1.160 | 21-12-2026     | Compare a singleton date child with the current assessment date.                         |
//                      | Charles Korthout | 1.161 | 21-12-2026     | Compile a required string suffix on a restricted integer extension.                      |
//                      | Charles Korthout | 1.162 | 21-12-2026     | Allow one optional implicit attribute after local version filtering.                     |
//                      | Charles Korthout | 1.163 | 21-12-2026     | Project the aggregate mixed value for a root all group.                                  |
//                      | Charles Korthout | 1.164 | 22-12-2026     | Represent a tested error branch without a type plan.                                     |
//                      | Charles Korthout | 1.165 | 22-12-2026     | Use the chapter selector declaration flag unless the reference overrides it.             |
//                      | Charles Korthout | 1.166 | 23-12-2026     | Preserve catalog namespaces on notation declarations and scalar root elements.            |
//                      | Charles Korthout | 1.167 | 23-12-2026     | Bind fixed Boolean simple content and one optional implicit attribute.                  |
//                      | Charles Korthout | 1.168 | 23-12-2026     | Retain named wildcard bounds and assess each child against its expanded name.           |
//                      | Charles Korthout | 1.169 | 24-12-2026     | Retain the sequence branch when binding a named choice.                                 |
//                      | Charles Korthout | 1.170 | 25-12-2026     | Bind an optional string extension to an empty numeric base.                             |
//                      | Charles Korthout | 1.171 | 25-12-2026     | Share numeric base resolution with required string child extensions.                    |
//                      | Charles Korthout | 1.172 | 25-12-2026     | Allow finite occurrence attributes on a local numeric extension particle.               |
//                      | Charles Korthout | 1.173 | 25-12-2026     | Share numeric attribute and price facet checks with repeated direct items.              |
//                      | Charles Korthout | 1.174 | 25-12-2026     | Resolve numeric extensions referenced by local type alternatives.                       |
//                      | Charles Korthout | 1.175 | 25-12-2026     | Use the price declaration selected by the enclosing order.                              |
//                      | Charles Korthout | 1.176 | 26-12-2026     | Validate standalone built-in attribute library metadata before binding.                 |
//                      | Charles Korthout | 1.177 | 26-12-2026     | Check undeclared attributes on recursive choice roots.                                   |
//                      | Charles Korthout | 1.178 | 26-12-2026     | Support explicit four-step paths while retaining the default three-step limit.           |
using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Bosak.XPath.Core.Xdm;

namespace Bosak.Schema;

/// <summary>Compiles and assesses the internal finite native decimal schema profile.</summary>
internal sealed partial class NativeDecimalSchema
{
    private static readonly XNamespace Xs = "http://www.w3.org/2001/XMLSchema";
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private static readonly Regex DecimalLexical = new(@"^[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    private readonly ImmutableArray<NativeDecimalAssertion> assertions;
    private NativeDateAssertion? dateChildAssertion { get; init; }
    private XName? currentDateAttribute { get; init; }
    private XName? presenceAttribute { get; init; }
    private readonly NativeNumericLimits limits;

    private readonly NativeDeclaration? primaryRoot;

    private NativeDecimalSchema(NativeDeclaration? root, ImmutableArray<NativeDeclaration> children,
        ImmutableArray<NativeDecimalAssertion> assertions, NativeNumericLimits limits)
    {
        primaryRoot = root;
        Children = children;
        this.assertions = assertions;
        this.limits = limits;
    }

    private ImmutableDictionary<XName, NativeDecimalSchema> roots = ImmutableDictionary<XName, NativeDecimalSchema>.Empty;
    internal IEnumerable<NativeDecimalSchema> Roots => roots.Values;
    internal ImmutableArray<NativeType> NamedTypes { get; private set; } = [];
    internal NativeType DecimalType { get; private set; } = null!;
    internal NativeType? StringType { get; private set; }
    internal NativeType? BooleanType { get; private set; }
    internal NativeType? IntegerType { get; private set; }
    internal NativeType? UntypedAtomicType { get; private set; }
    internal NativeType? LaxAttributeType { get; private set; }
    internal bool HasStrictAttributeWildcards { get; private set; }
    internal NativeStrictAttributeWildcard? CompiledAttributeWildcard { get; init; }
    internal NativeStrictAttributeWildcard? SequenceAttributeWildcard => CompiledAttributeWildcard;
    internal NativeStrictAttributeWildcard? AttributeWildcard => xmlRootDefault ?? CompiledAttributeWildcard ?? Root.Type.AttributeWildcard;
    private int? maxStringCharacters;
    internal NativeDeclaration Root => primaryRoot ?? throw new InvalidOperationException("The schema has no root declaration.");
    internal ImmutableArray<NativeDeclaration> Children { get; }
    internal ImmutableArray<NativeDeclaration> AttributeUses { get; private set; } = [];
    internal ImmutableArray<NativeDeclaration> GlobalAttributeDeclarations { get; private set; } = [];

    internal static NativeResult<NativeDecimalSchema> Compile(string schema, NativeNumericLimits limits, CancellationToken cancellationToken = default, int? maxStringCharacters = null, IReadOnlyDictionary<int,string>? importedTypeNamespaces = null,
        IReadOnlyDictionary<XName, NativeChameleonOrigin>? chameleonOrigins = null) =>
        Compile(schema, limits, cancellationToken, maxStringCharacters, importedTypeNamespaces, chameleonOrigins, null);

    internal static NativeResult<NativeDecimalSchema> Compile(string schema, NativeNumericLimits limits,
        CancellationToken cancellationToken, int? maxStringCharacters, IReadOnlyDictionary<int, string>? importedTypeNamespaces,
        IReadOnlyDictionary<XName, NativeChameleonOrigin>? chameleonOrigins, NativeRedefinedComplexBase? redefinedBase, bool fourSteps = false)
    {
        ArgumentNullException.ThrowIfNull(schema);
        if (limits.MaxDigits <= 0 || limits.MaxScale < 0) throw new ArgumentOutOfRangeException(nameof(limits));
        if (maxStringCharacters is <= 0 or > 65536) throw new ArgumentOutOfRangeException(nameof(maxStringCharacters));
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var patternCompilation = new NativePatternCompilation(cancellationToken);
            var document = Parse(schema, 32768, cancellationToken);
            var root = document.Root!;
            Require(root.Name == Xs + "schema", "Schema root or namespace is unsupported.", NativeDecimalUnsupportedReason.DeclarationShape);
            var mixedProfile = maxStringCharacters is not null;
            var contentId = mixedProfile && importedTypeNamespaces is null ? SimpleContentIdCandidate(root) : null;
            if (mixedProfile) PrepareConditionalInclusion(root, cancellationToken);
            if (mixedProfile) PrepareSchemaAnnotations(root, cancellationToken, contentId);
            if (mixedProfile) PrepareRepeatedChoiceMetadata(root);
            if (mixedProfile && importedTypeNamespaces is null) PrepareBuiltinAttributeLibrary(root);
            if (mixedProfile) root.AddAnnotation(new NativeValueConstraintCompilation(limits, maxStringCharacters!.Value, cancellationToken));
            if (mixedProfile)
            {
                Attributes(root, "version", "xpathDefaultNamespace", "targetNamespace", "elementFormDefault", "attributeFormDefault", "defaultAttributes", "blockDefault");
                _ = ReadSchemaBlockDefault(root);
            }
            else Attributes(root, "version", "xpathDefaultNamespace", "targetNamespace", "elementFormDefault");
            var attributeForm = mixedProfile ? Form(root, "attributeFormDefault", "unqualified") : "unqualified";
            Require(root.Attribute("version") is null || (string?)root.Attribute("version") == "1.1", "Only schema version 1.1 is admitted.");
            var targetNamespace = TargetNamespace(root, mixedProfile);
            var defaultForm = Form(root, "elementFormDefault", "unqualified");
            var assertionNamespace = AssertionNamespace(root, targetNamespace, "");
            var globals = Elements(root);
            if (mixedProfile && importedTypeNamespaces is null) PrepareDefaultOpenContent(globals, targetNamespace);
            Require(globals.All(e => e.Name == Xs + "element" || e.Name == Xs + "complexType" || e.Name == Xs + "simpleType" || mixedProfile && (e.Name == Xs + "attribute" || e.Name == Xs + "attributeGroup" || e.Name == Xs + "group" || e.Name == Xs + "notation")),
                "Only global roots and named complex types are supported.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (importedTypeNamespaces is not null)
            {
                Require(mixedProfile, "Imported type metadata requires the native scalar profile.");
                foreach (var entry in importedTypeNamespaces)
                {
                    Require(entry.Key >= 0 && entry.Key < globals.Count && (globals[entry.Key].Name == Xs + "simpleType" || globals[entry.Key].Name == Xs + "complexType" ||
                        globals[entry.Key].Name == Xs + "notation" || globals[entry.Key].Name == Xs + "group" || globals[entry.Key].Name == Xs + "attributeGroup" || globals[entry.Key].Name == Xs + "attribute" || globals[entry.Key].Name == Xs + "element"), "Invalid private imported-component projection.");
                    globals[entry.Key].AddAnnotation(new NativeImportedTypeNamespace(entry.Value));
                }
            }
            if (mixedProfile) root.AddAnnotation(ReadNotations(globals, targetNamespace, cancellationToken));
            if (mixedProfile && root.Descendants(Xs + "element").Any(ReadNillable))
                Require(!root.Descendants().Any(e => e.Name == Xs + "assert" || e.Name == Xs + "assertion"), "Nillability with assertions is outside the current profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            if (mixedProfile && root.Descendants(Xs + "complexType").Any(ReadMixedContent))
                Require(!root.Descendants().Any(e => e.Name == Xs + "assert" || e.Name == Xs + "assertion"), "Mixed content with assertions is outside the current profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var types = globals.Where(e => e.Name == Xs + "complexType" || e.Name == Xs + "simpleType").ToArray();
            var declarations = globals.Where(e => e.Name == Xs + "element").ToArray();
            Require(types.Length <= 16 && declarations.Length <= 16, "Global component ceiling exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var typeOnly = declarations.Length == 0;
            Require(!typeOnly || mixedProfile && globals.Count != 0 && globals.All(e => e.Name == Xs + "simpleType") &&
                root.Attribute("defaultAttributes") is null,
                "At least one root declaration is required outside the type-only string profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            var decimalType = new NativeType("decimal", false, Xs.NamespaceName);
            var stringType = maxStringCharacters is null ? null : new NativeType("string", false, Xs.NamespaceName, isString: true);
            var booleanType = maxStringCharacters is null ? null : new NativeType("boolean", false, Xs.NamespaceName, isBoolean: true);
            var integerType = maxStringCharacters is null ? null : new NativeType("integer", false, Xs.NamespaceName, isInteger: true, derivationBase: decimalType);
            var named = new Dictionary<XName, NativeDecimalSchema>();
            var simple = CreateBuiltinIntegerTypes(integerType);
            if (maxStringCharacters is not null)
            {
                simple.Add(Xs + "decimal", decimalType); simple.Add(Xs + "string", stringType!); simple.Add(Xs + "boolean", booleanType!); simple.Add(Xs + "integer", integerType!);
                Require(root.Descendants(Xs + "simpleType").Count(e => e.Parent?.Name == Xs + "list" || e.Parent?.Name == Xs + "union" || e.Parent?.Name == Xs + "restriction") <= 16, "Inline compound/base type capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                RegisterTextBuiltins(simple, stringType!);
                simple.Add(Xs + "anyURI", new NativeType("anyURI", false, Xs.NamespaceName, isUri: true, textKind: NativeTextKind.Token));
                foreach (var kind in Enum.GetValues<NativeGregorianKind>()) simple.Add(Xs + NativeGregorianValue.TypeNameFor(kind), new NativeType(NativeGregorianValue.TypeNameFor(kind), false, Xs.NamespaceName, gregorianKind: kind));
                var durationType = new NativeType("duration", false, Xs.NamespaceName, durationKind: NativeDurationKind.Duration);
                simple.Add(Xs + "duration", durationType);
                simple.Add(Xs + "yearMonthDuration", new NativeType("yearMonthDuration", false, Xs.NamespaceName, durationKind: NativeDurationKind.YearMonthDuration, derivationBase: durationType));
                simple.Add(Xs + "dayTimeDuration", new NativeType("dayTimeDuration", false, Xs.NamespaceName, durationKind: NativeDurationKind.DayTimeDuration, derivationBase: durationType));
                simple.Add(Xs + "float", new NativeType("float", false, Xs.NamespaceName, floatingKind: NativeFloatingKind.Float));
                simple.Add(Xs + "double", new NativeType("double", false, Xs.NamespaceName, floatingKind: NativeFloatingKind.Double));
                foreach (var kind in new[] { NativeInterchangeKind.HexBinary, NativeInterchangeKind.Base64Binary, NativeInterchangeKind.QName })
                    simple.Add(Xs + InterchangeName(kind), new NativeType(InterchangeName(kind), false, Xs.NamespaceName, interchangeKind: kind));
                simple.Add(Xs + "date", new NativeType("date", false, Xs.NamespaceName, isDate: true));
                var calendarDateTime = new NativeType("dateTime", false, Xs.NamespaceName, calendarKind: XdmExactCalendarKind.DateTime);
                simple.Add(Xs + "dateTime", calendarDateTime);
                simple.Add(Xs + "time", new NativeType("time", false, Xs.NamespaceName, calendarKind: XdmExactCalendarKind.Time));
                simple.Add(Xs + "dateTimeStamp", new NativeType("dateTimeStamp", false, Xs.NamespaceName, calendarKind: XdmExactCalendarKind.DateTimeStamp, derivationBase: calendarDateTime));
            }
            var typeNames = new HashSet<XName>();
            foreach (var type in types)
            {
                Require(typeNames.Add(XName.Get(Name(type, NativeDecimalUnsupportedReason.DeclarationShape), DefinitionNamespace(type, targetNamespace))),
                    "Duplicate named type.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
            // Resolve closed simple-type dependencies eagerly, including forward date bases.
            var simpleDefinitions = types.Where(t => t.Name == Xs + "simpleType")
                .ToDictionary(t => XName.Get(Name(t), DefinitionNamespace(t, targetNamespace)));
            Require(!simpleDefinitions.Keys.Any(key => key.Namespace == Xs && KnownBuiltinNames.Contains(key.LocalName)), "Built-in type redeclaration is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (mixedProfile) ValidateSimpleTypeFinal(root, targetNamespace, cancellationToken);
            var resolvingSimple = new HashSet<XName>();
            NativeType ResolveSimple(XName key)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (simple.TryGetValue(key, out var known)) return known;
                Require(resolvingSimple.Add(key), "Simple dependency cycle is outside the profile.", NativeDecimalUnsupportedReason.ValueType);
                var type = simpleDefinitions[key];
                Attributes(type, maxStringCharacters is null ? ["name"] : ["name", "final"]);
                foreach (var dependency in CompoundDependencies(type))
                    if (!simple.ContainsKey(dependency) && simpleDefinitions.ContainsKey(dependency)) ResolveSimple(dependency);
                var restricted = CompileRestriction(type, Name(type), DefinitionNamespace(type, targetNamespace), limits, maxStringCharacters, patternCompilation, simple);
                if (chameleonOrigins?.TryGetValue(key, out var origin) == true)
                    restricted.ChameleonOrigin = origin;
                simple.Add(key, restricted);
                resolvingSimple.Remove(key);
                return restricted;
            }
            foreach (var key in simpleDefinitions.Keys) ResolveSimple(key);
            if (typeOnly)
                Require(simpleDefinitions.Keys.All(key => IsTypeOnlyString(key, simple[key])),
                    "Type-only schemas require supported named string restrictions.", NativeDecimalUnsupportedReason.ValueType);
            var anonymousSimple = CompileAnonymousRestrictions(root, limits, maxStringCharacters, cancellationToken, patternCompilation, simple);
            var globalAttributes = CompileGlobalAttributeDeclarations(root, targetNamespace, decimalType, stringType, booleanType, integerType, simple, cancellationToken);
            if (mixedProfile) PrepareRecursiveIdGroup(root, targetNamespace);
            if (stringType is not null) PrepareAttributedChoice(root, types, targetNamespace);
            CompileAttributeGroups(root, targetNamespace, attributeForm, decimalType, stringType, booleanType, integerType, simple, cancellationToken);
            if (mixedProfile && globals.Any(e => e.Annotation<NativeImportedTypeNamespace>()?.NamespaceUri == XNamespace.Xml.NamespaceName))
                return NativeResult<NativeDecimalSchema>.Valid(CompileXmlContent(root, targetNamespace, declarations,
                    simple, limits, maxStringCharacters!.Value, globalAttributes, cancellationToken));
            if (mixedProfile) PrepareDefaultAttributeGroup(root, cancellationToken);
            if (mixedProfile && RepeatedIdentityShape(root) is { } repeated)
                return NativeResult<NativeDecimalSchema>.Valid(CompileRepeatedIdentity(root, declarations.Single(),
                    repeated, targetNamespace, simple, anonymousSimple, limits, maxStringCharacters!.Value, cancellationToken));
            if (stringType is not null && HasNestedDeclarations(root, types, targetNamespace))
            {
                var nested = CompileNestedSchema(root, types, declarations, targetNamespace,
                    defaultForm, attributeForm, assertionNamespace, decimalType, stringType, booleanType!, integerType!, simple,
                    limits, maxStringCharacters!.Value, cancellationToken, anonymousSimple, patternCompilation, redefinedBase, fourSteps);
                if (root.Elements(Xs + "attribute").Any(a => a.Attribute("inheritable") is not null))
                {
                    var selector = globalAttributes.Values.Single();
                    Require(nested.roots.Values.Any(owner => IsChapterReferenceOwner(owner) &&
                        owner.Children[0].Container?.chapterSelector == selector.ExpandedName &&
                        owner.AttributeUses is [var use] && ReferenceEquals(use.CanonicalDeclaration, selector)),
                        "Global inheritance requires the original chapter selector reference.",
                        NativeDecimalUnsupportedReason.Attributes);
                }
                nested.GlobalAttributeDeclarations = globalAttributes.Values;
                nested.HasStrictAttributeWildcards = root.Descendants(Xs + "anyAttribute").Any();
                nested.CompleteAbstractMetadata(root, cancellationToken);
                nested.CompleteAbstractComplexMetadata(root, cancellationToken);
                return NativeResult<NativeDecimalSchema>.Valid(nested);
            }
            // Compile all complex types eagerly, including unused declarations.
            var complexDefinitions = types.Where(t => t.Name == Xs + "complexType")
                .ToDictionary(t => XName.Get(Name(t), targetNamespace));
            var resolvingComplex = new HashSet<XName>();
            NativeDecimalSchema ResolveComplex(XName key)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (named.TryGetValue(key, out var known)) return known;
                Require(resolvingComplex.Add(key), "Complex dependency cycle is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                var type = complexDefinitions[key];
                Attributes(type, mixedProfile ? ["name", "abstract", "defaultAttributesApply"] : ["name"]);
                var name = Name(type);
                var identity = new NativeType(name, true, targetNamespace);
                var declaration = new NativeDeclaration(name, identity, 1, 1, targetNamespace);
                var plan = mixedProfile && targetNamespace.Length == 0 && complexDefinitions.Count == 2 &&
                    declarations.Length == 1 && types.Length == 3 && globals.Count == 4
                    ? TryCompileNumericBaseExtension(type, root, declarations[0], complexDefinitions,
                        ResolveComplex, decimalType, stringType!, booleanType!, integerType!, simple, limits, cancellationToken)
                    : null;
                plan ??= mixedProfile && ReadRepeatedLaxWildcard(type, targetNamespace) is { } constraint
                    ? new NativeDecimalSchema(declaration, [], [], limits) { repeatedLaxWildcard = constraint }
                    : CompileComplex(type, declaration, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                        decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, anonymousSimple,
                        requested => complexDefinitions.ContainsKey(requested) ? ResolveComplex(requested) : null,
                        maxStringCharacters: maxStringCharacters, patternCompilation: patternCompilation);
                resolvingComplex.Remove(key);
                named.Add(key, plan);
                return plan;
            }
            var integerAlternative = mixedProfile && targetNamespace.Length == 0 && globals.Count == 2 &&
                declarations is [var owner] && complexDefinitions.Count == 1 && root.Attribute("defaultAttributes") is null
                ? CompileBooleanIntegerAlternative(owner, complexDefinitions.Single().Value, named, simple,
                    decimalType, stringType!, booleanType!, integerType!, attributeForm, assertionNamespace, limits, cancellationToken)
                : null;
            foreach (var key in complexDefinitions.Keys) ResolveComplex(key);
            var compiled = ImmutableDictionary.CreateBuilder<XName, NativeDecimalSchema>();
            NativeDecimalSchema? first = null;
            foreach (var declaration in declarations)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (mixedProfile) Attributes(declaration, "name", "type", "nillable", "default", "fixed", "abstract"); else Attributes(declaration, "name", "type");
                var name = Name(declaration);
                var key = XName.Get(name, DefinitionNamespace(declaration, targetNamespace));
                Require(!compiled.ContainsKey(key), "Duplicate root declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
                NativeDecimalSchema plan;
                var scalarRoot = integerAlternative ?? TryCompileSimpleRoot(declaration, key.NamespaceName, decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits);
                Require(scalarRoot is not null || !ReadNillable(declaration), "Complex nillability is outside the simple-valued profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                var fixedBoolean = scalarRoot is null && mixedProfile && declaration.Attribute("fixed") is not null &&
                    declaration.Attribute("type") is not null && named.TryGetValue(ResolveTypeName(declaration), out var ownerPlan) &&
                    ownerPlan.Root.Type.ContentType is { IsBoolean: true };
                Require(scalarRoot is not null || fixedBoolean || !HasValueConstraint(declaration), "Complex value constraints are outside the provided-content profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                if (scalarRoot is not null) plan = scalarRoot;
                else if (declaration.Attribute("type") is not null)
                {
                    Require(Elements(declaration).Count == 0, "Inline and named types cannot coexist.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Require(named.TryGetValue(ResolveTypeName(declaration), out var shared), "Unresolved root complex type.", NativeDecimalUnsupportedReason.ValueType);
                    var global = new NativeDeclaration(name, shared!.Root.Type, 1, 1, targetNamespace)
                    {
                        ValueConstraint = fixedBoolean ? CompileValueConstraint(declaration, shared.Root.Type.ContentType!) : null
                    };
                    plan = new NativeDecimalSchema(global, shared.Children, shared.assertions, limits) { currentDateAttribute = shared.currentDateAttribute, dateChildAssertion = shared.dateChildAssertion, presenceAttribute = shared.presenceAttribute, AttributeUses = shared.AttributeUses, CompiledAttributeWildcard = shared.CompiledAttributeWildcard, integerAssertions = shared.integerAssertions, integerListAssertions = shared.integerListAssertions, structuralAssertions = shared.structuralAssertions, NestedProfile = shared.NestedProfile, ChoiceMinimum = shared.ChoiceMinimum, hasSequenceBranch = shared.hasSequenceBranch, TerminalChoiceMaximum = shared.TerminalChoiceMaximum, AllMinimum = shared.AllMinimum, ClosedDefaultAttributeOptOut = shared.ClosedDefaultAttributeOptOut, RequiredLocalSkipParticle = shared.RequiredLocalSkipParticle, repeatedLaxWildcard = shared.repeatedLaxWildcard };
                }
                else
                {
                    var complex = Single(declaration, "complexType");
                    if (mixedProfile) Attributes(complex, "defaultAttributesApply"); else Attributes(complex);
                    plan = CompileComplex(complex, new NativeDeclaration(name, new NativeType(null, true), 1, 1, targetNamespace),
                        targetNamespace, defaultForm, attributeForm, assertionNamespace, decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, anonymousSimple, requested => complexDefinitions.ContainsKey(requested) ? ResolveComplex(requested) : null, maxStringCharacters: maxStringCharacters, patternCompilation: patternCompilation);
                }
                compiled.Add(key, plan);
                first ??= plan;
            }
            first ??= new NativeDecimalSchema(null, [], [], limits);
            first.roots = compiled.ToImmutable();
            first.GlobalAttributeDeclarations = globalAttributes.Values;
            first.HasStrictAttributeWildcards = root.Descendants(Xs + "anyAttribute").Any();
            first.NamedTypes = simple.Values.Concat(named.Values.Select(p => p.Root.Type)).ToImmutableArray();
            first.CompleteAnyTypeMetadata(root);
            first.DecimalType = decimalType;
            first.StringType = stringType;
            first.BooleanType = booleanType;
            first.IntegerType = integerType;
            first.maxStringCharacters = maxStringCharacters;
            first.PrepareInstanceTypes();
            first.CompleteAbstractMetadata(root, cancellationToken);
            if (mixedProfile) first.CompleteAbstractComplexMetadata(root, cancellationToken);
            return NativeResult<NativeDecimalSchema>.Valid(first);
        }
        catch (NativeProfileException ex)
        {
            return NativeResult<NativeDecimalSchema>.Failure(ex.Outcome, ex.Message, ex.UnsupportedReason);
        }
    }

    private static bool OptionalNumericMember(XElement field) => IsOptionalDirectAttribute(field) && field.Attribute("type") is not null &&
        field.Attribute("name") is not null && Elements(field).Count == 0 &&
        field.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type" || a.Name == "use");

    private static bool IsNumericPair(XElement numeric, XElement first, XElement second)
    {
        if (!OptionalNumericMember(first) || !OptionalNumericMember(second) ||
            Elements(numeric) is not [var restriction] || restriction.Name != Xs + "restriction" ||
            ResolveTypeName(restriction, "base") != Xs + "decimal" ||
            Elements(restriction) is not [var minimum] || minimum.Name != Xs + "minInclusive" ||
            (string?)minimum.Attribute("value") != "0")
            return false;
        var numericName = XName.Get(Name(numeric));
        var left = ResolveTypeName(first);
        var right = ResolveTypeName(second);
        return left == Xs + "positiveInteger" && right == numericName ||
            right == Xs + "positiveInteger" && left == numericName;
    }

    private static NativeDecimalSchema? TryCompileNumericBaseExtension(XElement type, XElement schema,
        XElement element, Dictionary<XName, XElement> definitions, Func<XName, NativeDecimalSchema> resolve,
        NativeType decimalType, NativeType stringType, NativeType booleanType, NativeType integerType,
        Dictionary<XName, NativeType> simple, NativeNumericLimits limits, CancellationToken token,
        XElement? orderPrice = null)
    {
        var stringSequence = StringRowExtension(type);
        if (schema.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            Elements(type) is not [var content] || content.Name != Xs + "complexContent" ||
            Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
            Elements(extension) is not [var extra] ||
            stringSequence is null && (!OptionalNumericMember(extra) || ResolveTypeName(extra) != Xs + "string") ||
            element.Attribute("type") is null || ResolveTypeName(element) != XName.Get(Name(type)) ||
            (orderPrice ?? schema.Elements(Xs + "simpleType").SingleOrDefault()) is not { } numeric)
            return null;

        if (element.Name == Xs + "alternative") Attributes(element, "test", "type");
        else if (element.Parent == schema) Attributes(element, "name", "type");
        else Attributes(element, "name", "type", "minOccurs", "maxOccurs");
        Attributes(type, "name");
        Attributes(content);
        Attributes(extension, "base");
        var key = ResolveTypeName(extension, "base");
        if (!definitions.TryGetValue(key, out var original) || Elements(original) is not [var first, var second] ||
            !IsNumericPair(numeric, first, second)) return null;
        Attributes(original, "name");
        var basis = resolve(key);
        Require(basis.Root.Type.EmptyContent && basis.AttributeUses.Length == 2,
            "Expected two attributes on an empty base.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (stringSequence is not null)
        {
            Attributes(extra);
            var leaf = Single(extra, "element");
            var child = ElementDeclaration(leaf, Name(leaf), stringType, 1, 1, "");
            var row = new NativeType(Name(type), true, "", baseName: key, derivationBase: basis.Root.Type);
            return new NativeDecimalSchema(new NativeDeclaration(Name(type), row, 1, 1), [child], [], limits)
                { NestedProfile = true, AttributeUses = basis.AttributeUses };
        }

        var added = CompileAttributes([extra], "", "unqualified", decimalType, stringType, booleanType,
            integerType, simple, token).Single();
        Check(!basis.AttributeUses.Any(a => a.ExpandedName == added.ExpandedName), "Duplicate inherited attribute.");
        var derived = new NativeType(Name(type), false, "", baseName: key, derivationBase: basis.Root.Type)
            { EmptyContent = true };
        return new NativeDecimalSchema(new NativeDeclaration(Name(type), derived, 1, 1), [], [], limits)
            { NestedProfile = true, AttributeUses = basis.AttributeUses.Add(added) };
    }

    private static HashSet<XName> ReadNotations(IEnumerable<XElement> globals, string targetNamespace, CancellationToken cancellationToken)
    {
        var names = new HashSet<XName>();
        foreach (var notation in globals.Where(e => e.Name == Xs + "notation"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            Attributes(notation, "name", "public", "system");
            var name = Name(notation, NativeDecimalUnsupportedReason.DeclarationShape);
            Check(names.Add(XName.Get(name, DefinitionNamespace(notation, targetNamespace))), "Duplicate global notation.");
            Check(Elements(notation).Count == 0, "Notation content must contain only an admitted annotation.");
            var publicId = notation.Attribute("public");
            var systemId = notation.Attribute("system");
            Check(publicId is not null || systemId is not null, "Notation requires a public or system identifier.");
            if (publicId is not null)
            {
                const string punctuation = "-'()+,./:=?;!*#@$_% ";
                Require(Collapse(publicId.Value).All(ch => char.IsAsciiLetterOrDigit(ch) || punctuation.Contains(ch)),
                    "Notation public identifier is outside the XML repertoire.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
        }
        return names;
    }

    private static NativeDecimalSchema? TryCompileEmpty(XElement complex, NativeDeclaration root, NativeNumericLimits limits, string targetNamespace, string assertionNamespace, CancellationToken cancellationToken, string attributeForm, NativeType decimalType, NativeType stringType, NativeType? booleanType, NativeType? integerType, Dictionary<XName, NativeType> simple)
    {
        var members = Elements(complex);
        var hasGroup = members.Count != 0 && (members[0].Name == Xs + "sequence" || members[0].Name == Xs + "all" || members[0].Name == Xs + "choice");
        if (hasGroup && Elements(members[0]).Count != 0) return null;
        var remaining = members.Skip(hasGroup ? 1 : 0).ToArray();
        var attributeMembers = remaining.TakeWhile(IsAttributeUseMember).ToArray();
        var tail = remaining.Skip(attributeMembers.Length).ToArray();
        var wildcardSource = tail.FirstOrDefault()?.Name == Xs + "anyAttribute" ? tail[0] : null;
        var assertions = tail.Skip(wildcardSource is null ? 0 : 1).ToArray();
        if (assertions.Any(a => a.Name != Xs + "assert")) return null;
        if (hasGroup)
        {
            var group = members[0];
            Attributes(group, "minOccurs", "maxOccurs");
            var minimum = Collapse((string?)group.Attribute("minOccurs") ?? "1");
            var maximum = Collapse((string?)group.Attribute("maxOccurs") ?? "1");
            Require(minimum is "0" or "1" && maximum == "1", "Empty group occurrence bounds are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(group.Name != Xs + "choice" || minimum == "0", "Required empty choice is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        var emptyImplicitAttributes = hasGroup && members[0].Name == Xs + "sequence" &&
            members[0].Attributes().All(a => a.IsNamespaceDeclaration) &&
            complex.Attributes().All(a => a.IsNamespaceDeclaration) &&
            root.Type.Name is null && !root.IsNillable && wildcardSource is null &&
            complex.Parent is { } inlineOwner && inlineOwner.Name == Xs + "element" &&
            inlineOwner.Parent is { } inlineSchema && inlineSchema.Name == Xs + "schema" &&
            inlineSchema.Attribute("defaultAttributes") is null && Elements(inlineSchema) is [var soleRoot] &&
            inlineOwner == soleRoot && attributeMembers.Length is 1 or 2 &&
            attributeMembers.All(a => a.Name == Xs + "attribute" && a.Attribute("ref") is null &&
                a.Attribute("type") is null && !HasValueConstraint(a) && Elements(a).Count == 0 &&
                Form(a, "form", attributeForm) == "unqualified") &&
            (attributeMembers.Length == 1
                ? assertions.Length == 0 && Collapse((string?)attributeMembers[0].Attribute("use") ?? "optional") == "optional"
                : attributeMembers.Count(a => Collapse((string?)a.Attribute("use") ?? "optional") == "required") == 1);
        var hasNumericAttributeAssertion = emptyImplicitAttributes && assertions.Length == 1;
        var allowsIdentityDefaults = !hasGroup && root.Type.Name is not null && wildcardSource is null &&
            complex.Parent is { } schema && schema.Name == Xs + "schema" && schema.Attribute("defaultAttributes") is null &&
            attributeMembers.Length == 2 && attributeMembers.All(attribute => attribute.Name == Xs + "attribute" &&
                attribute.Attribute("ref") is null && attribute.Attribute("type") is not null &&
                Form(attribute, "form", attributeForm) == "unqualified") &&
            attributeMembers.Select(attribute => ResolveTypeName(attribute)).ToHashSet().SetEquals([Xs + "ID", Xs + "IDREF"]);
        var identityEqualities = allowsIdentityDefaults && targetNamespace.Length == 0 && assertions.Length == 2;
        var qnameEquality = !hasGroup && root.Type.Name is null && targetNamespace.Length == 0 &&
            wildcardSource is null && attributeMembers.Length == 1 && assertions.Length == 1 &&
            attributeMembers[0].Name == Xs + "attribute" && attributeMembers[0].Attribute("type") is not null &&
            ResolveTypeName(attributeMembers[0]) == Xs + "QName";
        Require(attributeMembers.Length == 0 || assertions.Length == 0 || hasNumericAttributeAssertion ||
            identityEqualities || qnameEquality,
            "Empty-owner attributes with structural assertions are excluded.", NativeDecimalUnsupportedReason.Attributes);
        var localIdRefsDefault = !hasGroup && root.Type.Name is null && wildcardSource is null &&
            complex.Parent is { } element && element.Name == Xs + "element" &&
            element.Parent is { } ownerSchema && ownerSchema.Name == Xs + "schema" &&
            ownerSchema.Attribute("defaultAttributes") is null
            ? FindEmptyRootIdRefsDefault(attributeMembers, attributeForm)
            : null;
        var implicitFixedAttribute = !hasGroup && root.Type.Name is not null && wildcardSource is null &&
            complex.Parent is { } typeSchema && typeSchema.Name == Xs + "schema" && typeSchema.Attribute("defaultAttributes") is null &&
            attributeMembers is [var attribute] && attribute.Name == Xs + "attribute" &&
            attribute.Attribute("ref") is null && attribute.Attribute("type") is null &&
            attribute.Attribute("fixed") is not null && attribute.Attribute("default") is null &&
            Elements(attribute).Count == 0 && Form(attribute, "form", attributeForm) == "qualified" && targetNamespace.Length != 0
            ? attribute : null;
        var allowImplicitGroupChoiceTypes = !hasGroup && root.Type.Name is not null && wildcardSource is null &&
            targetNamespace.Length != 0 && complex.Parent?.Name == Xs + "schema" &&
            attributeMembers.Count(attribute => IsOptionalDirectAttribute(attribute) && !HasValueConstraint(attribute)) == 2 &&
            attributeMembers.Count(attribute => attribute.Name == Xs + "attributeGroup") == 1 &&
            (attributeMembers.Length == 3 || attributeMembers.Length == 4 &&
                attributeMembers.Count(attribute => attribute.Name == Xs + "attribute" && attribute.Attribute("ref") is not null) == 1);
        var uses = CompileAttributes(attributeMembers, targetNamespace, attributeForm, decimalType, stringType,
            booleanType, integerType, simple, cancellationToken, allowPairedIdentityDefaults: allowsIdentityDefaults,
            localIdRefsDefault: localIdRefsDefault, implicitAttribute: implicitFixedAttribute,
            allowImplicitTypes: allowImplicitGroupChoiceTypes || emptyImplicitAttributes);
        Require(!qnameEquality || uses.Length == 1, "QName equality requires one active attribute.",
            NativeDecimalUnsupportedReason.AssertionGrammar);
        Require(wildcardSource is null || assertions.Length == 0 && !ReadMixedContent(complex), "Strict attribute wildcard assertions/mixed content are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        var wildcard = wildcardSource is null ? null : CompileStrictAttributeWildcard(wildcardSource,
            targetNamespace, allowLax: true, allowRelativeSkipList: uses.IsEmpty);
        var type = new NativeType(root.Type.Name, false, root.Type.NamespaceUri)
        {
            EmptyContent = true,
            IdentityEqualities = identityEqualities ? CompileIdentityEqualities(complex, assertions, uses) : null,
            AttributeWildcard = wildcard,
            AllowsLocalFixedAttributeApplication = !hasGroup && root.Type.Name is null && wildcard is null &&
                complex.Ancestors(Xs + "schema").FirstOrDefault()?.Attribute("defaultAttributes") is null &&
                attributeMembers.All(a => a.Name == Xs + "attribute" && a.Attribute("ref") is null)
        };
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, root.MinOccurs, root.MaxOccurs, root.NamespaceUri)
            { IsNillable = root.IsNillable }, [], [], limits)
        {
            AttributeUses = uses,
            NestedProfile = true,
            numericAttributeAssertion = hasNumericAttributeAssertion
                ? CompileNumericAttributeAssertion(assertions[0], uses.Single(use => use.MinOccurs == 1)) : null,
            QNameAttributeEquality = qnameEquality ? CompileQNameEquality(complex, assertions[0], uses.Single()) : null,
            structuralAssertions = hasNumericAttributeAssertion || identityEqualities || qnameEquality ? []
                : CompileStructuralAssertions(assertions, targetNamespace, assertionNamespace, cancellationToken)
        };
    }

    private static NativeDecimalSchema CompileComplexCore(XElement complex, NativeDeclaration root, bool hasStrictSuffix,
        string targetNamespace, string defaultForm, string attributeForm, string assertionNamespace, NativeType decimalType, NativeType? stringType, NativeType? booleanType, NativeType? integerType,
        Dictionary<XName, NativeType> simple, NativeNumericLimits limits, CancellationToken cancellationToken, Dictionary<XElement, NativeType> anonymousSimple, Func<XName, NativeDecimalSchema?>? complexResolver = null, bool nestedContext = false, int? maxStringCharacters = null, NativePatternCompilation? patternCompilation = null)
    {
        var members = StrictSuffixContentMembers(complex);
        if (stringType is not null && !hasStrictSuffix && ReadDateAndLocalSkipParticle(complex) is { } date)
        {
            var ns = Form(date, "form", defaultForm) == "qualified" ? targetNamespace : "";
            var type = ResolveScalarType(date, decimalType, stringType, booleanType, integerType, simple);
            return new NativeDecimalSchema(root, [ElementDeclaration(date, Name(date), type, 1, 1, ns)], [], limits)
                { RequiredLocalSkipParticle = true };
        }
        if (!hasStrictSuffix && stringType is not null && ReadRequiredSkipSequence(complex, targetNamespace, assertionNamespace) is { } skip)
            return new NativeDecimalSchema(root, [], [], limits) { requiredSkip = skip };
        if (stringType is not null && ReadOptionalElementWildcard(complex, targetNamespace) is { } optionalWildcard)
            return new NativeDecimalSchema(root, [], [], limits) { OptionalElementWildcard = optionalWildcard };
        if (!hasStrictSuffix && stringType is not null && TryCompileEmpty(complex, root, limits, targetNamespace, assertionNamespace, cancellationToken, attributeForm, decimalType, stringType, booleanType, integerType, simple) is { } empty) return empty;
        if (stringType is not null && TryCompileAll(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
            decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken) is { } all) return all;
        if (stringType is not null && TryCompileChoice(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
            decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken, complexResolver) is { } choice) return choice;
        if (stringType is not null && members.Count == 1 && members[0].Name == Xs + "simpleContent")
            return CompileSimpleContent(members[0], root, targetNamespace, attributeForm, decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, complexResolver, assertionNamespace, nestedContext, maxStringCharacters, patternCompilation);
        var tail = CompileContentWildcardTail(complex, targetNamespace);
        Require(tail.Wildcard is null || stringType is not null, "Sequence wildcard requires the opt-in native profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        var attributeMembers = tail.Uses;
        var assertionMembers = tail.Assertions;
        if (assertionMembers.Any(IsStructuralAssertion))
        {
            Require(stringType is not null, "Structural assertions require the opt-in profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
            Require(attributeMembers.Length == 0, "Structural assertions with application attributes are excluded.", NativeDecimalUnsupportedReason.Attributes);
            Require(assertionMembers.Length <= 8, "Structural assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        }
        Require(members.Count >= 1 && members[0].Name == Xs + "sequence" && assertionMembers.Length <= 8 &&
            assertionMembers.All(e => e.Name == Xs + "assert") && (stringType is not null || attributeMembers.Length == 0),
            "Expected sequence, admitted attributes then zero to eight assertions.", NativeDecimalUnsupportedReason.DeclarationShape);
        Require(attributeMembers.Length <= 16, "Root attribute use ceiling exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var sequence = members[0];
        Attributes(sequence);
        var declarations = Elements(sequence);
        Require(declarations.Count <= 16 && (declarations.Count != 0 || hasStrictSuffix),
            "Expected one to sixteen declarations, or an empty sequence with a strict suffix.", NativeDecimalUnsupportedReason.DeclarationShape);
        var children = ImmutableArray.CreateBuilder<NativeDeclaration>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        var maximum = 0;
        foreach (var declaration in declarations)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Require(declaration.Name == Xs + "element", "Only local decimal elements are supported.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (stringType is not null) Attributes(declaration, "name", "type", "minOccurs", "maxOccurs", "form", "nillable", "default", "fixed", "block"); else Attributes(declaration, "name", "type", "minOccurs", "maxOccurs", "form");
            var inline = Elements(declaration);
            var name = Name(declaration);
            var namespaceUri = Form(declaration, "form", defaultForm) == "qualified" ? targetNamespace : "";
            var expandedName = XName.Get(name, namespaceUri).ToString();
            Require(names.Add(expandedName), "Local declaration names must be unique.", NativeDecimalUnsupportedReason.DeclarationShape);
            NativeType localType;
            if (inline.Count == 0) localType = ResolveScalarType(declaration, decimalType, stringType, booleanType, integerType, simple);
            else
            {
                Require(inline.Count == 1 && declaration.Attribute("type") is null && anonymousSimple.ContainsKey(inline[0]),
                    "Expected one admitted anonymous simple type.", NativeDecimalUnsupportedReason.DeclarationShape);
                localType = anonymousSimple[inline[0]];
            }
            var min = Occurs(declaration, "minOccurs", 1);
            var max = Occurs(declaration, "maxOccurs", 1);
            Require((stringType is not null || min <= 1) && max is >= 1 and <= 16 && min <= max, "Occurrence limits are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            maximum += max;
            Require(maximum <= 16, "Aggregate maximum exceeds sixteen.", NativeDecimalUnsupportedReason.DeclarationShape);
            children.Add(ElementDeclaration(declaration, name, localType, min, max, namespaceUri));
        }

        var localIdDefault = !hasStrictSuffix && tail.Wildcard is null && assertionMembers.Length == 0
            ? FindNamedRootIdDefault(complex, root, children.Count == 1 ? children[0] : null, attributeMembers)
            : null;
        var attributeUses = CompileAttributes(attributeMembers, targetNamespace, attributeForm, decimalType, stringType,
            booleanType, integerType, simple, cancellationToken, localIdDefault: localIdDefault);

        var assertionNames = children.Where(c => !c.Type.IsBoolean && !c.Type.IsInteger && !c.Type.IsDate && c.Type.CalendarKind is null && c.Type.InterchangeKind is null && !c.Type.IsCompound && !c.Type.IsUri && c.Type.FloatingKind is null && c.Type.DurationKind is null && c.Type.GregorianKind is null).Select(c => c.ExpandedName.ToString()).ToHashSet(StringComparer.Ordinal);
        var stringNames = stringType is null ? null : children.Where(c => c.Type.IsString).Select(c => c.ExpandedName.ToString()).ToHashSet(StringComparer.Ordinal);
        string? integerName = null;
        if (stringType is not null && integerType is not null && children.Count == 2 &&
            children.All(c => c.MinOccurs == 1 && c.MaxOccurs == 1 && c.ValueConstraint is null) &&
            ReferenceEquals(children[0].Type, stringType) && ReferenceEquals(children[1].Type, integerType))
        {
            integerName = children[1].ExpandedName.ToString();
            assertionNames.Add(integerName);
        }
        var structuralPlans = CompileStructuralAssertions(assertionMembers.Where(IsStructuralAssertion), targetNamespace, assertionNamespace, cancellationToken);
        NativeDateAssertion? childDate = null;
        XName? dateAttribute = null;
        var plans = ImmutableArray.CreateBuilder<NativeDecimalAssertion>();
        foreach (var assertion in assertionMembers.Where(a => !IsStructuralAssertion(a)))
        {
            cancellationToken.ThrowIfCancellationRequested();
            Attributes(assertion, "test", "xpathDefaultNamespace");
            var defaultNamespace = AssertionNamespace(assertion, targetNamespace, assertionNamespace);
            Require(Elements(assertion).Count == 0, "Assertion children are unsupported.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var expression = (string?)assertion.Attribute("test");
            Require(expression is not null, "Assertion test is required.", NativeDecimalUnsupportedReason.AssertionGrammar);
            if (children.Count == 1 && children[0] is { MinOccurs: 1, MaxOccurs: 1, Type.IsInteger: true, Type.Name: null } child)
            {
                Require(expression!.Length <= 512, "Integer child assertion exceeds capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                Require(Regex.IsMatch(expression, @"\A[ \t\r\n]*[A-Za-z_][A-Za-z0-9._:-]*[ \t\r\n]+(?:eq|ne|lt|le|gt|ge)[ \t\r\n]+[+-]?[0-9]+[ \t\r\n]*\z",
                    RegexOptions.CultureInvariant | RegexOptions.NonBacktracking),
                    "Expected a singleton integer child compared with an integer literal.", NativeDecimalUnsupportedReason.AssertionGrammar);
                assertionNames.Add(child.ExpandedName.ToString());
            }
            if (!nestedContext && stringType is not null && !hasStrictSuffix && tail.Wildcard is null &&
                complex.Ancestors(Xs + "schema").FirstOrDefault() is { } dateSchema &&
                dateSchema.Attribute("defaultAttributes") is null &&
                Elements(dateSchema).Count == (complex.Parent == dateSchema ? 2 : 1) &&
                dateSchema.Element(Xs + "element") is { } dateOwner && !ReadNillable(dateOwner) &&
                (complex.Parent == dateOwner || complex.Parent == dateSchema && dateOwner.Attribute("type") is not null &&
                    ResolveTypeName(dateOwner) == XName.Get(Name(complex))) &&
                targetNamespace.Length == 0 && defaultNamespace.Length == 0 && !root.Type.MixedContent &&
                assertionMembers.Length == 1 && attributeUses.IsEmpty &&
                children is [{ MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null,
                    Type: { IsDate: true, Name: "date" } } dateChild] &&
                dateChild.Type.NamespaceUri == Xs.NamespaceName && ReferenceEquals(dateChild, dateChild.CanonicalDeclaration) &&
                expression!.Length <= 512 && Regex.Match(expression,
                    @"\A[ \t\r\n]*current-date[ \t\r\n]*\([ \t\r\n]*\)[ \t\r\n]+gt[ \t\r\n]+(?<child>[A-Za-z_][A-Za-z0-9._-]*)[ \t\r\n]*\z",
                    RegexOptions.CultureInvariant | RegexOptions.NonBacktracking) is { Success: true } match &&
                match.Groups["child"].Value == dateChild.Name)
            {
                // current-date() gt child is the same strict comparison as child lt current-date().
                childDate = new NativeDateAssertion("lt", useCurrentDate: true);
                continue;
            }
            if (!nestedContext && stringType is not null && !hasStrictSuffix && tail.Wildcard is null && assertionMembers.Length == 1 &&
                children.Count == 1 && children[0] is { MinOccurs: 1, MaxOccurs: 1 } && ReferenceEquals(children[0].Type, stringType) &&
                attributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null, Type.IsDate: true } dateUse] &&
                dateUse.Type.Name == "date" && dateUse.Type.NamespaceUri == Xs.NamespaceName &&
                expression!.Length <= 512 && Regex.IsMatch(expression,
                    @"\A[ \t\r\n]*current-date[ \t\r\n]*\([ \t\r\n]*\)[ \t\r\n]+le[ \t\r\n]+@" +
                    Regex.Escape(dateUse.Name) + @"[ \t\r\n]*\z", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking))
            {
                dateAttribute = dateUse.ExpandedName;
                continue;
            }
            if (stringType is not null && expression!.Length <= 512 && !hasStrictSuffix &&
                expression.Contains('(') && StringCallPattern.Value.Match(expression) is { Success: true } call)
            {
                var quoted = call.Groups["literal"].Value;
                var delimiter = quoted[0].ToString();
                var literal = quoted[1..^1].Replace(delimiter + delimiter, delimiter, StringComparison.Ordinal);
                if (call.Groups["attribute"].Success)
                {
                    var name = call.Groups["attribute"].Value;
                    Require(attributeUses.Any(use => use.Name == name && use.NamespaceUri == "" &&
                        ReferenceEquals(use.Type, stringType) && use.ValueConstraint is null &&
                        ReferenceEquals(use, use.CanonicalDeclaration)),
                        "Expected an unconstrained local string attribute.", NativeDecimalUnsupportedReason.AssertionGrammar);
                    plans.Add(NativeDecimalAssertion.AttributePrefix(name, literal));
                }
                else
                {
                    Require(children.Count == 1 && children[0].MaxOccurs == 1 && children[0].ValueConstraint is null &&
                        ReferenceEquals(children[0].Type, stringType),
                        "Expected one singleton string declaration.", NativeDecimalUnsupportedReason.AssertionGrammar);
                    var token = call.Groups["child"].Value;
                    var colon = token.IndexOf(':');
                    Require(colon < 0 || assertion.GetNamespaceOfPrefix(token[..colon]) is not null,
                        "Unbound assertion prefix.", NativeDecimalUnsupportedReason.AssertionGrammar);
                    // A bound name in a different namespace selects nothing. string(()) is the empty string.
                    plans.Add(NativeDecimalAssertion.ChildStringEquals(
                        ResolveAssertionName(assertion, token, defaultNamespace, assertionNames), literal));
                }
                continue;
            }
            plans.Add(NativeDecimalAssertion.Compile(expression!, assertionNames, limits,
                name => ResolveAssertionName(assertion, name, defaultNamespace, assertionNames), stringNames, integerName));
        }

        return new NativeDecimalSchema(root, children.ToImmutable(), plans.ToImmutable(), limits) { currentDateAttribute = dateAttribute, dateChildAssertion = childDate, AttributeUses = attributeUses, CompiledAttributeWildcard = tail.Wildcard, structuralAssertions = structuralPlans };
    }

    private static ImmutableArray<NativeDeclaration> CompileAttributes(IReadOnlyList<XElement> attributeMembers,
        string targetNamespace, string attributeForm, NativeType decimalType, NativeType? stringType, NativeType? booleanType,
        NativeType? integerType, Dictionary<XName, NativeType> simple, CancellationToken cancellationToken,
        XElement? inheritableAttribute = null, XElement? localIdDefault = null, bool allowPairedIdentityDefaults = false,
        XElement? localIdRefsDefault = null, bool allowMultipleIdDefaults = false, XElement? implicitAttribute = null,
        bool allowImplicitTypes = false, bool allowExplicitAnySimpleType = false)
    {
        Require(attributeMembers.All(IsAttributeUseMember), "Only admitted attribute/group uses are supported here.", NativeDecimalUnsupportedReason.DeclarationShape);
        Require(attributeMembers.Count <= 16, "Root attribute use ceiling exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var attributeUses = ImmutableArray.CreateBuilder<NativeDeclaration>();
        var attributeNames = new Dictionary<XName, NativeDeclaration>();
        void AddUse(NativeDeclaration use)
        {
            if (attributeNames.TryGetValue(use.ExpandedName, out var previous))
            {
                Check(ReferenceEquals(previous, use), "Distinct attribute uses have the same expanded name.");
                return;
            }
            Require(attributeUses.Count < 16, "Effective attribute use capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            attributeNames.Add(use.ExpandedName, use); attributeUses.Add(use);
        }
        foreach (var attribute in attributeMembers)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (attribute.Name == Xs + "attributeGroup")
            {
                Check(attribute.Attribute("name") is null && attribute.Attribute("ref") is not null, "Attribute group reference requires only ref.");
                Attributes(attribute, "ref");
                Require(Elements(attribute).Count == 0, "Attribute group reference children unsupported.", NativeDecimalUnsupportedReason.DeclarationShape);
                var context = NativeAttributeGroups.For(attribute);
                Require(context is not null, "Attribute group context unavailable.", NativeDecimalUnsupportedReason.Attributes);
                foreach (var groupUse in context!.Resolve(AttributeReferenceName(attribute))) AddUse(groupUse);
                continue;
            }
            if (attribute.Attribute("ref") is not null)
            {
                Check(attribute.Attribute("name") is null && attribute.Attribute("type") is null && attribute.Attribute("form") is null,
                    "An attribute reference cannot redefine name, type or form.");
                Attributes(attribute, attribute == inheritableAttribute
                    ? ["ref", "use", "inheritable"]
                    : ["ref", "use", "default", "fixed"]);
                AttributeConstraintRepresentation(attribute);
                Require(Elements(attribute).Count == 0, "Reference children are unsupported.", NativeDecimalUnsupportedReason.DeclarationShape);
                var key = AttributeReferenceName(attribute);
                var context = NativeAttributeDeclarations.For(attribute);
                Require(context is not null && context.Declarations.ContainsKey(key), "Unresolved closed attribute reference.", NativeDecimalUnsupportedReason.Attributes);
                var global = context!.Declarations[key];
                Require(attribute != inheritableAttribute || global.Type.IsString && global.ValueConstraint is null,
                    "Inheritance requires a string reference without a value constraint.", NativeDecimalUnsupportedReason.Attributes);
                var referenceUse = Collapse((string?)attribute.Attribute("use") ?? "optional");
                Require(referenceUse is "optional" or "required", "Unsupported attribute reference use.", NativeDecimalUnsupportedReason.DeclarationShape);
                AddUse(new NativeDeclaration(global.Name, global.Type, referenceUse == "required" ? 1 : 0, 1,
                    global.NamespaceUri, isAttribute: true, referencedDeclaration: global)
                {
                    ValueConstraint = CompileAttributeConstraint(attribute, global.Type, global),
                    IsInheritable = attribute == inheritableAttribute && attribute.Attribute("inheritable") is { } flag
                        ? Collapse(flag.Value) is "true" or "1"
                        : global.IsInheritable
                });
                continue;
            }
            Attributes(attribute, attribute == inheritableAttribute
                ? ["name", "type", "use", "form", "inheritable"]
                : ["name", "type", "use", "form", "default", "fixed"]);
            AttributeConstraintRepresentation(attribute);
            Require(Elements(attribute).Count == 0 || attribute.Attribute("type") is null && Elements(attribute).Count == 1 && Elements(attribute)[0].Name == Xs + "simpleType", "Attribute children are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            var name = Name(attribute, NativeDecimalUnsupportedReason.DeclarationShape);
            var ns = Form(attribute, "form", attributeForm) == "qualified" ? targetNamespace : "";
            Require(name != "xmlns" && ns is not "http://www.w3.org/2000/xmlns/" and not "http://www.w3.org/2001/XMLSchema-instance" and not "http://www.w3.org/XML/1998/namespace",
                "Reserved attribute declaration.", NativeDecimalUnsupportedReason.Attributes);
            var use = Collapse((string?)attribute.Attribute("use") ?? "optional");
            Require(use is "optional" or "required", "Unsupported attribute use.", NativeDecimalUnsupportedReason.DeclarationShape);
            var useAnySimpleType = ReferenceEquals(attribute, implicitAttribute) ||
                attribute.Annotation<ImplicitChoiceAttribute>() is not null ||
                allowExplicitAnySimpleType && attribute.Attribute("type") is not null &&
                    ResolveTypeName(attribute) == Xs + "anySimpleType" ||
                allowImplicitTypes && attribute.Attribute("type") is null && Elements(attribute).Count == 0 &&
                attribute.Attribute("default") is null;
            var type = useAnySimpleType
                ? AnyTypeCompilation(attribute).UseSimpleType()
                : ResolveScalarType(attribute, decimalType, stringType, booleanType, integerType, simple);
            AddUse(new NativeDeclaration(name, type, use == "required" ? 1 : 0, 1, ns, isAttribute: true) { ValueConstraint = CompileAttributeConstraint(attribute, type,
                allowIdentityDefault: ns.Length == 0 && attribute.Attribute("default") is not null &&
                    ((ReferenceEquals(attribute, localIdDefault) || allowMultipleIdDefaults) && IsBuiltInId(type) ||
                        ReferenceEquals(attribute, localIdRefsDefault) && IsBuiltInIdRefs(type) ||
                        allowPairedIdentityDefaults && (IsBuiltInId(type) || IsBuiltInIdRef(type)))),
                IsInheritable = attribute == inheritableAttribute &&
                    Collapse((string?)attribute.Attribute("inheritable") ?? "") is "true" or "1"
            });
        }

        return attributeUses.ToImmutable();
    }

    private static bool IsNamespacedIntRoot(XElement schema, XElement content, XElement attribute,
        string targetNamespace, string typeName)
    {
        if (schema.Elements().Count() != 2 || schema.Element(Xs + "element") is not { } owner ||
            owner.HasElements || owner.Attribute("type") is null ||
            ResolveTypeName(owner) != XName.Get(typeName, targetNamespace) ||
            attribute.HasElements || attribute.Attribute("ref") is not null || attribute.Attribute("type") is null)
            return false;

        Attributes(schema, "targetNamespace", "elementFormDefault", "attributeFormDefault");
        Attributes(owner, "name", "type");
        Attributes(content.Parent!, "name");
        return true;
    }

    private static NativeDecimalSchema CompileSimpleContent(XElement content, NativeDeclaration root,
        string targetNamespace, string attributeForm, NativeType decimalType, NativeType stringType, NativeType? booleanType,
        NativeType? integerType, Dictionary<XName, NativeType> simple, NativeNumericLimits limits, CancellationToken cancellationToken, Func<XName, NativeDecimalSchema?>? complexResolver, string assertionNamespace, bool nestedContext, int? maxStringCharacters, NativePatternCompilation? patternCompilation)
    {
        Attributes(content);
        var contentMembers = Elements(content);
        if (contentMembers.Count == 1 && contentMembers[0].Name == Xs + "restriction")
            return CompileComplexRestriction(contentMembers[0], root, targetNamespace, simple, limits, complexResolver, cancellationToken, assertionNamespace, maxStringCharacters, patternCompilation);
        var extension = Single(content, "extension");
        Attributes(extension, "base");
        var baseName = ResolveTypeName(extension, "base");
        NativeType? baseType = baseName == Xs + "decimal" ? decimalType : baseName == Xs + "integer" ? integerType : simple.GetValueOrDefault(baseName);
        var extensionMembers = Elements(extension);
        if (!nestedContext && maxStringCharacters is not null && (baseName == Xs + "string" || baseName == Xs + "anyAtomicType") &&
            extensionMembers is [var local, var assertion] && local.Name == Xs + "attribute" && assertion.Name == Xs + "assert")
        {
            Attributes(local, "name", "type", "use", "form");
            Attributes(assertion, "test", "xpathDefaultNamespace");
            _ = AssertionNamespace(assertion, targetNamespace, assertionNamespace);
            var test = (string?)assertion.Attribute("test") ?? "";
            Require(test.Length <= 512, "Presence assertion exceeds capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            Require(Elements(assertion).Count == 0 && Collapse(test) == "@" + Name(local),
                "Expected a direct attribute presence test.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var localUses = CompileAttributes([local], targetNamespace, attributeForm, decimalType, stringType,
                booleanType, integerType, simple, cancellationToken);
            Require(localUses is [{ NamespaceUri: "", MinOccurs: 0 }] && ReferenceEquals(localUses[0].Type, stringType),
                "Expected an optional local string attribute.", NativeDecimalUnsupportedReason.Attributes);
            var textType = baseName == Xs + "string" ? stringType : AnyTypeCompilation(content).UseAtomicType();
            var assertedType = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, contentType: textType);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, assertedType, root.MinOccurs, root.MaxOccurs, root.NamespaceUri),
                [], [], limits) { AttributeUses = localUses, presenceAttribute = localUses[0].ExpandedName };
        }
        if (baseName == Xs + "anySimpleType")
        {
            Require(maxStringCharacters is not null && extensionMembers is [var selector] &&
                selector.Name == Xs + "attribute" && selector.Attribute("type") is not null &&
                ResolveTypeName(selector) == Xs + "string" && Elements(selector).Count == 0 &&
                Form(selector, "form", attributeForm) == "unqualified" &&
                Collapse((string?)selector.Attribute("use") ?? "optional") == "optional",
                "anySimpleType extensions require one optional unqualified string attribute.",
                NativeDecimalUnsupportedReason.Attributes);
            Attributes(extensionMembers[0], "name", "type", "use", "form");
            baseType = AnyTypeCompilation(content).UseSimpleType();
        }
        bool hasListAssertions = baseType?.ListItemType?.IsInteger == true && extensionMembers.Any(e => e.Name == Xs + "assert");
        if (nestedContext && baseType?.IsInteger != true && !hasListAssertions && extensionMembers.Any(e => e.Name == Xs + "assert"))
            Require(false, "Noninteger nested assertions are outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        if (baseName == Xs + "boolean" && booleanType is not null && maxStringCharacters is not null &&
            root.Type.Name is not null && content.Parent?.Parent is { } booleanSchema &&
            booleanSchema.Name == Xs + "schema" && booleanSchema.Attribute("defaultAttributes") is null &&
            booleanSchema.Elements().All(e => e == content.Parent || e.Name == Xs + "element" && !e.HasElements) &&
            extensionMembers is [var implicitUse] && implicitUse.Name == Xs + "attribute" &&
            implicitUse.Attribute("name") is not null && implicitUse.Attribute("type") is null &&
            Elements(implicitUse).Count == 0 &&
            Form(implicitUse, "form", attributeForm) == "unqualified" &&
            Collapse((string?)implicitUse.Attribute("use") ?? "optional") == "optional")
        {
            Attributes(implicitUse, "name", "form", "use");
            var booleanUses = CompileAttributes(extensionMembers, targetNamespace, attributeForm,
                decimalType, stringType, booleanType, integerType, simple, cancellationToken, implicitAttribute: implicitUse);
            var booleanOwner = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, contentType: booleanType);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, booleanOwner, 1, 1, root.NamespaceUri),
                [], [], limits) { AttributeUses = booleanUses };
        }
        Require(baseType is not null && !baseType.IsBoolean,
            "Only direct admitted decimal simple-content bases are supported.", NativeDecimalUnsupportedReason.ValueType);
        if (baseType!.IsInteger)
        {
            var integerTypePlan = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, contentType: baseType);
            var declaration = new NativeDeclaration(root.Name, integerTypePlan, root.MinOccurs, root.MaxOccurs, root.NamespaceUri);
            if (baseName == Xs + "int" && root.Type.Name is not null &&
                content.Parent?.Parent is { } source && source.Name == Xs + "schema" &&
                source.Attribute("defaultAttributes") is null &&
                extensionMembers is [var intUse] && intUse.Name == Xs + "attribute" &&
                (targetNamespace.Length == 0 || !nestedContext &&
                    IsNamespacedIntRoot(source, content, intUse, targetNamespace, root.Type.Name)))
            {
                Attributes(intUse, "name", "ref", "type", "use", "form");
                var reference = intUse.Attribute("ref") is not null;
                var typeSource = intUse.Element(Xs + "simpleType")?.Element(Xs + "restriction");
                Require(reference || (intUse.Attribute("type") is not null
                    ? ResolveTypeName(intUse) == Xs + "int"
                    : typeSource?.Attribute("base") is not null && ResolveTypeName(typeSource, "base") == Xs + "int"),
                    "Expected a local int use or a global string reference.", NativeDecimalUnsupportedReason.Attributes);
                var intUses = CompileAttributes(extensionMembers, targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                var use = intUses.Single();
                Require(use.NamespaceUri == "" && use.ValueConstraint is null && (reference
                    ? use.MinOccurs == 1 && ReferenceEquals(use.Type, stringType)
                    : use.MinOccurs == 0 && use.Type.IsInteger),
                    "Expected an optional int or required global string use.", NativeDecimalUnsupportedReason.Attributes);
                return new NativeDecimalSchema(declaration, [], [], limits) { AttributeUses = intUses };
            }
            if (ReferenceEquals(baseType, integerType) && root.Type.Name is not null &&
                content.Ancestors(Xs + "schema").FirstOrDefault()?.Attribute("defaultAttributes") is null &&
                extensionMembers.Count == 2 && extensionMembers.All(e => e.Name == Xs + "attribute" && e.Attribute("type") is not null))
            {
                foreach (var member in extensionMembers)
                    Attributes(member, "name", "type", "use", "form");
                var integerAttributeUses = CompileAttributes(extensionMembers, targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                Require(integerAttributeUses.All(use => use is { NamespaceUri: "", MinOccurs: 0 }) &&
                    integerAttributeUses.Count(use => ReferenceEquals(use.Type, integerType)) == 1 &&
                    integerAttributeUses.Count(use => ReferenceEquals(use.Type, stringType)) == 1,
                    "Integer extension requires one optional unqualified integer attribute and one string attribute.",
                    NativeDecimalUnsupportedReason.Attributes);
                return new NativeDecimalSchema(declaration, [], [], limits) { AttributeUses = integerAttributeUses };
            }
            if (nestedContext && targetNamespace.Length == 0 && ReferenceEquals(baseType, integerType) &&
                content.Parent?.Parent is { } terminal &&
                terminal.Ancestors(Xs + "element").LastOrDefault() is { } top &&
                RootIdentityConstraints(top) is [var unique] && top.Element(Xs + "complexType") is { } topType &&
                ReferenceEquals(FindLocalIntegerContentUniqueField(topType, unique), terminal))
            {
                var fieldUses = CompileAttributes(extensionMembers, targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken,
                    allowImplicitTypes: true);
                return new NativeDecimalSchema(declaration, [], [], limits) { AttributeUses = fieldUses };
            }
            if (nestedContext && targetNamespace.Length == 0 && extensionMembers is [var suffix] &&
                content.Parent?.Parent is { } sourceSchema && sourceSchema.Name == Xs + "schema" &&
                IsSuffixExtension(sourceSchema, content.Parent, suffix))
            {
                var suffixUses = CompileAttributes(extensionMembers, targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                Require(suffixUses is [{ MinOccurs: 1, NamespaceUri: "", ValueConstraint: null }],
                    "Expected one required suffix attribute.", NativeDecimalUnsupportedReason.Attributes);
                return new NativeDecimalSchema(declaration, [], [], limits) { AttributeUses = suffixUses, suffixItem = true };
            }
            Require(!extensionMembers.Any(e => e.Name == Xs + "attribute" || e.Name == Xs + "attributeGroup" || e.Name == Xs + "anyAttribute"),
                "Integer extension attributes are outside the profile.", NativeDecimalUnsupportedReason.Attributes);
            Require(extensionMembers.All(e => e.Name == Xs + "assert"), "Integer extension children are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(declaration, [], [], limits)
            { integerAssertions = CompileIntegerAssertions(extensionMembers, targetNamespace, assertionNamespace, limits, cancellationToken) };
        }
        if (hasListAssertions)
        {
            Require(extensionMembers.All(e => e.Name == Xs + "assert"),
                "Integer list assertions require an extension without application attributes or wildcards.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var governing = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, contentType: baseType);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, governing, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits)
            {
                integerListAssertions = CompileIntegerListAssertions(extensionMembers, targetNamespace, assertionNamespace, limits, cancellationToken)
            };
        }

        var wildcardSource = extensionMembers.LastOrDefault()?.Name == Xs + "anyAttribute" ? extensionMembers[^1] : null;
        var attributeMembers = wildcardSource is null ? extensionMembers.ToArray() : extensionMembers.Take(extensionMembers.Count - 1).ToArray();
        var schema = content.Ancestors(Xs + "schema").FirstOrDefault();
        var localIdDefault = root.Type.Name is null && baseName == Xs + "string" && wildcardSource is null &&
            schema is not null && schema.Attribute("defaultAttributes") is null &&
            content.Parent?.Parent is { } owner && owner.Name == Xs + "element" && owner.Parent == schema &&
            attributeMembers is [var attribute] && attribute.Name == Xs + "attribute" &&
            attribute.Attribute("ref") is null && attribute.Attribute("default") is not null
                ? attribute : null;
        var implicitStringAttribute = !nestedContext && baseName == Xs + "string" &&
            targetNamespace.Length == 0 && root.Type.Name is not null && wildcardSource is null &&
            schema is not null && schema.Attribute("defaultAttributes") is null &&
            content.Parent is { } namedType && namedType.Parent == schema && namedType.Name == Xs + "complexType" &&
            Elements(schema).Count == 2 && schema.Elements(Xs + "element").Count() == 1 &&
            attributeMembers is [var stringUse] && stringUse.Name == Xs + "attribute" &&
            stringUse.Attribute("name") is not null && stringUse.Attribute("ref") is null &&
            stringUse.Attribute("type") is null && stringUse.Attribute("inheritable") is null &&
            Elements(stringUse).Count == 0 && !HasValueConstraint(stringUse) &&
            Collapse((string?)stringUse.Attribute("use") ?? "optional") == "optional" &&
            Form(stringUse, "form", attributeForm) == "unqualified"
                ? stringUse : null;
        var implicitDateAttribute = root.Type.Name is null && baseName == Xs + "date" && wildcardSource is null &&
            schema is not null && schema.Attribute("defaultAttributes") is null &&
            content.Parent?.Parent is { } dateOwner && Elements(schema) is [var soleRoot] && dateOwner == soleRoot &&
            FindInlineDateAttribute(dateOwner) is { } dateAttribute &&
            dateAttribute.Attribute("type") is null && dateAttribute.Attribute("default") is null &&
            dateAttribute.Attribute("fixed") is null && Elements(dateAttribute).Count == 0 &&
            Collapse((string?)dateAttribute.Attribute("use") ?? "optional") == "optional" &&
            (targetNamespace.Length == 0 || Form(dateAttribute, "form", attributeForm) == "unqualified")
                ? dateAttribute : null;
        var uses = CompileAttributes(attributeMembers, targetNamespace, attributeForm, decimalType, stringType,
            booleanType, integerType, simple, cancellationToken, localIdDefault: localIdDefault,
            implicitAttribute: implicitDateAttribute ?? implicitStringAttribute,
            allowExplicitAnySimpleType: !nestedContext && baseName == Xs + "string" && root.Type.Name is not null &&
                targetNamespace.Length != 0 && wildcardSource is null && attributeMembers.Length == 2 &&
                attributeMembers.All(member => member.Name == Xs + "attribute" && member.Attribute("type") is not null &&
                    ResolveTypeName(member) == Xs + "anySimpleType" && Form(member, "form", attributeForm) == "unqualified" &&
                    Collapse((string?)member.Attribute("use") ?? "optional") == "optional" && !HasValueConstraint(member)));
        var wildcard = wildcardSource is null ? null : CompileStrictAttributeWildcard(wildcardSource, targetNamespace);
        var type = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, contentType: baseType)
        {
            AllowsLocalUnionAttributeDefaults = root.Type.Name is not null && baseName == Xs + "string" && wildcard is null &&
                content.Ancestors(Xs + "schema").FirstOrDefault()?.Attribute("defaultAttributes") is null &&
                attributeMembers.All(a => a.Name == Xs + "attribute" && a.Attribute("ref") is null)
        };
        return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits) { AttributeUses = uses, CompiledAttributeWildcard = wildcard };
    }

    private static XElement? FindInlineDateAttribute(XElement element)
    {
        if (element.Name != Xs + "element" || Elements(element) is not [var owner] ||
            owner.Name != Xs + "complexType" || Elements(owner) is not [var content] ||
            content.Name != Xs + "simpleContent" || Elements(content) is not [var extension] ||
            extension.Name != Xs + "extension" || extension.Attribute("base") is null ||
            ResolveTypeName(extension, "base") != Xs + "date" ||
            Elements(extension) is not [var attribute] || attribute.Name != Xs + "attribute" ||
            attribute.Attribute("ref") is not null)
            return null;
        return attribute;
    }

    private static NativeType ResolveScalarType(XElement declaration, NativeType decimalType, NativeType? stringType,
        NativeType? booleanType, NativeType? integerType, Dictionary<XName, NativeType> simple)
    {
        if (declaration.Name == Xs + "attribute" && declaration.Attribute("type") is null)
        {
            var members = Elements(declaration);
            if (members.Count == 1 && members[0].Name == Xs + "simpleType")
            {
                var anonymous = members[0].Annotation<NativeType>();
                Require(anonymous is not null, "Anonymous attribute type was not compiled.", NativeDecimalUnsupportedReason.ValueType);
                return anonymous!;
            }
            if (members.Count == 0 && declaration.Attribute("name") is not null && declaration.Attribute("ref") is null)
                throw new NativeProfileException(NativeOutcome.Unsupported,
                    "Attribute without an explicit or inline type is outside this profile.", NativeDecimalUnsupportedReason.ValueType);
        }
        if (IsDecimalType(declaration)) return decimalType;
        var name = ResolveTypeName(declaration);
        if (stringType is not null && name == Xs + "string") return stringType;
        if (booleanType is not null && name == Xs + "boolean") return booleanType;
        if (integerType is not null && name == Xs + "integer") return integerType;
        Require(simple.TryGetValue(name, out var resolved), "The local type must resolve to an admitted scalar type.", NativeDecimalUnsupportedReason.ValueType);
        return resolved!;
    }

    private static XName ResolveTypeName(XElement element, string attribute = "type")
        => ResolveTypeQName(element, Collapse((string?)element.Attribute(attribute) ?? ""));

    private static XName ResolveTypeQName(XElement element, string token)
    {
        var parts = token.Split(':');
        Require(parts.Length is 1 or 2 && parts.All(p => p.Length != 0), "Malformed type QName.", NativeDecimalUnsupportedReason.ValueType);
        try { foreach (var part in parts) XmlConvert.VerifyNCName(part); }
        catch (XmlException) { throw new NativeProfileException(NativeOutcome.Unsupported, "Malformed type QName.", NativeDecimalUnsupportedReason.ValueType); }
        var ns = parts.Length == 1 ? element.GetDefaultNamespace().NamespaceName : element.GetNamespaceOfPrefix(parts[0])?.NamespaceName;
        Require(ns is not null, "Undefined type prefix.", NativeDecimalUnsupportedReason.ValueType);
        return XName.Get(parts[^1], ns!);
    }

    private NativeResult<NativeAssessedDocument> AssessCore(string instance, CancellationToken cancellationToken, int implicitTimezoneMinutes, DateTimeOffset? currentDateTime)
    {
        ArgumentNullException.ThrowIfNull(instance);
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var patternBudget = new NativePatternBudget(cancellationToken)
            {
                ImplicitTimezoneMinutes = implicitTimezoneMinutes,
                CurrentDateTime = currentDateTime
            };
            var document = Parse(instance, 65536, cancellationToken);
            var root = document.Root!;
            if (primaryRoot is null)
            {
                var state = AssessTypeOnlyRoot(root, patternBudget);
                cancellationToken.ThrowIfCancellationRequested();
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, [state]));
            }

            var found = roots.TryGetValue(root.Name, out var selected);
            if (!found) RequireProjectedForeignDeclaration(root.Name);
            if (selected?.localKeys is not null)
            {
                CheckKnownLaxInput(document, 6, cancellationToken);
                Require(!root.DescendantsAndSelf().Any(e => e.Attribute(Xsi + "type") is not null),
                    "Instance type overrides are outside the local key profile.", NativeDecimalUnsupportedReason.ValueType);
            }
            else if (xmlContent is not null)
            {
                CheckKnownLaxInput(document, 6, cancellationToken);
                Require(!root.DescendantsAndSelf().Any(e => e.Attribute(Xsi + "type") is not null),
                    "Instance type overrides are outside the XML group profile.", NativeDecimalUnsupportedReason.ValueType);
            }
            else if (selected?.strictElements is not null || HasStrictAttributeWildcards || NamedTypes.Any(t => t.IsAnyType))
                CheckKnownLaxInput(document,
                    selected?.Children.Any(child => child.Container?.nestedLaxSequence is not null) == true ? 6 :
                    selected?.boundedDeepSequence == true || selected?.requiredSkip is not null ? 5 : 4, cancellationToken);
            if (found) CheckConcreteDeclaration(selected!.Root);
            if (selected is not null && (!selected.temporalContent.IsEmpty || !selected.chapterAlternatives.IsEmpty || !selected.Root.LocalTypeAlternatives.IsEmpty))
            {
                var alternativeStates = ImmutableArray.CreateBuilder<NativeElementState>();
                var alternativeAttributes = ImmutableArray.CreateBuilder<NativeElementState>();
                var lexicalPlan = SelectLexicalAlternative(root, selected.Root);
                AssessContainer(root, selected.Root, lexicalPlan ?? selected, alternativeStates, alternativeAttributes, [],
                    cancellationToken, patternBudget, conditionalType: lexicalPlan?.Root.Type);
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document,
                    alternativeStates.ToImmutable(), alternativeAttributes.ToImmutable()));
            }
            var stringBranch = selected?.SelectStringBranch(root);
            var conditionalRoot = stringBranch ?? selected?.SelectGlobalBooleanAlternative(root);
            if (selected?.globalBooleanAlternative is not null && !selected.Root.Type.IsComplex)
                Check(conditionalRoot is not null, "The default type alternative selects xs:error.");
            var rootType = conditionalRoot?.Root.Type ??
                (found ? ResolveInstanceType(root, selected!.Root, allowAnyTypeRootOverride: true,
                    selectedByAlternative: selected.DefaultGlobalAtomicAlternative) : null);
            if (selected?.selfIdentityConstraint is { } constraintName)
                Check(!rootType!.IsComplex, $"The field of identity constraint '{constraintName}' requires a simple governing type.");

            if (found && selected!.Root.Type.IsAnyType && !rootType!.IsAnyType)
            {
                if (rootType.IsParticleFreeMixed)
                {
                    var declaration = selected.Root;
                    Require(declaration.ValueConstraint is not { IsFixed: false },
                        "Default constraints on mixed instance type overrides are outside the profile.", NativeDecimalUnsupportedReason.ValueType);
                    Check(root.Attributes().All(IsAdmittedInstanceAttribute), "The selected mixed type has no attribute uses.");
                    _ = NilledState(root, declaration, rootType);
                    Check(!root.HasElements, "The selected mixed type has no element particles.");
                    var mixed = ContainerValueState(root, declaration, rootType);
                    cancellationToken.ThrowIfCancellationRequested();
                    return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, [mixed], []));
                }

                Require(selected.Root.ValueConstraint is null,
                    "Instance type overrides on constrained anyType roots await separate qualification.", NativeDecimalUnsupportedReason.ValueType);
                Check(root.Attributes().All(IsAdmittedInstanceAttribute), "A simple type cannot govern application attributes.");
                Check(!root.HasElements, "Simple root cannot contain child elements.");
                var scalar = AssessElementScalar(root, selected.Root, patternBudget, rootType);
                if (!scalar.IsNilled)
                    scalar = scalar with { NormalizedStringValue = NormalizedScalarText(scalar, root.Value) };
                cancellationToken.ThrowIfCancellationRequested();
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, [scalar], []));
            }
            var attributeStates = ImmutableArray.CreateBuilder<NativeElementState>();
            if (found && rootType!.IsAnyType) { /* Actual global wildcard attributes are assessed with the anyType owner below. */ }
            else if (found && (selected!.recursiveIntChoice || selected.xmlContent is not null || selected.xmlLanguageSequence || selected.Root.Type.HasProhibitedLocalAttribute || selected.ClosedDefaultAttributeOptOut || selected.AttributeUses.Length != 0 || selected.Root.Type.ContentType?.IsDate == true || selected.AttributeWildcard is not null))
            {
                Require(root.Attributes().All(CanAssessAttribute),
                    "Special attribute requests are unsupported.", NativeDecimalUnsupportedReason.Attributes);
                foreach (var use in (stringBranch ?? selected).AttributeUses)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var attribute = root.Attribute(use.ExpandedName);
                    Check(attribute is not null || use.MinOccurs == 0, "Required root attribute is missing.");
                    if (attribute is not null) attributeStates.Add(AssessAttributeValue(attribute.Value, use, patternBudget, root));
                    else if ((rootType is { AllowsLocalFixedAttributeApplication: true } ||
                        stringBranch is null && ReferenceEquals(rootType, selected.Root.Type) &&
                        AdmitsBoundedFixedInteger(selected, use)) &&
                        root.Attribute(Xsi + "nil") is null &&
                        TryAssessOmittedLocalFixedAttribute(use, patternBudget, root) is { } supplied)
                        attributeStates.Add(supplied);
                    else if (ReferenceEquals(rootType, selected.Root.Type) && rootType!.ContentType is null &&
                        root.Attribute(Xsi + "nil") is null && OmittedLocalIdentityDefault(use) is { } identityDefault)
                        attributeStates.Add(identityDefault);
                    else RequireUnconstrainedAttributeAbsence(use);
                }
                AssessStrictAttributeExtras(root, stringBranch ?? selected, attributeStates, [], 0, cancellationToken, patternBudget);
                // The admitted empty owner has no descendant elements. Include schema-supplied values.
                if (rootType?.IdentityEqualities is { } equalities)
                    foreach (var (name, expected) in equalities)
                        Check(attributeStates.Any(state => state.ExpandedName == name &&
                            state.NormalizedStringValue == expected), "Identity attribute assertion failed.");
            }
            else InstanceAttributes(root);
            Check(found, "Unexpected root element.");
            if (NilledState(root, selected!.Root, rootType!) is { } nilled)
            {
                if (rootType!.IsAnyType) AssessKnownLaxAttributes(root, attributeStates, [], 0, cancellationToken, patternBudget, true);
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, [nilled], attributeStates.ToImmutable()));
            }
            if (!selected!.Root.Type.IsComplex && conditionalRoot is null)
            {
                Check(!root.HasElements, "Simple root cannot contain child elements.");
                Require(root.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "Simple-root comments or processing instructions are unsupported.");
                // A scalar root has no descendants to supply a sibling declaration's key table.
                Check(selected.scalarReferenceTarget is null, "No referenced key table exists in this scalar subtree.");
                var declaration = selected.Root;
                var scalar = ReferenceEquals(declaration.Type, StringType) && ReferenceEquals(rootType, StringType) &&
                    declaration.CanonicalDeclaration.ValueConstraint is { IsFixed: false, Text: { } defaultText } &&
                    !HasProvidedElementContent(root)
                    ? new NativeElementState(declaration, null, StringValue: defaultText, NormalizedStringValue: defaultText)
                        { EffectiveType = rootType, IsSchemaSpecified = true }
                    : AssessElementScalar(root, declaration, patternBudget, rootType);
                if (!scalar.IsSchemaSpecified)
                    scalar = scalar with { NormalizedStringValue = NormalizedScalarText(scalar, root.Value) };
                cancellationToken.ThrowIfCancellationRequested();
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, [scalar], []));
            }
            if ((conditionalRoot ?? selected).Root.Type.ContentType is { } contentType)
            {
                Check(!root.HasElements, "Simple-content root cannot contain child elements.");
                Require(root.Nodes().All(n => n is XText || maxStringCharacters is not null && (n is XComment or XProcessingInstruction)), "Simple-content XML node is outside the profile.");
                var scalarDeclaration = new NativeDeclaration(selected.Root.Name, contentType, 1, 1, selected.Root.NamespaceUri);
                var supplied = contentType.IsBoolean && selected.Root.ValueConstraint is { IsFixed: true } fixedValue &&
                    !HasProvidedElementContent(root) ? fixedValue.LexicalForm : null;
                var text = supplied ?? root.Value;
                var state = AssessScalar(text, scalarDeclaration, patternBudget, root) with
                {
                    Declaration = selected.Root, EffectiveType = rootType,
                    IsSchemaSpecified = supplied is not null, SchemaSpecifiedLexicalForm = supplied
                };
                if (contentType.IsBoolean)
                    CheckFixedValue(selected.Root, state);
                state = state with { NormalizedStringValue = NormalizedScalarText(state, text) };
                if ((conditionalRoot ?? selected).presenceAttribute is { } required)
                    Check(root.Attribute(required) is not null, "Simple-content attribute assertion evaluated false.");
                (conditionalRoot ?? selected).AssessSimpleContentAssertions(root, state, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, [state], attributeStates.ToImmutable()));
            }
            if (selected.ChoiceMinimum is not null)
            {
                var states = ImmutableArray.CreateBuilder<NativeElementState>();
                states.Add(new NativeElementState(selected.Root, null) { EffectiveType = rootType });
                AssessChoice(root, selected, states, attributeStates, patternBudget, cancellationToken);
                selected.ProjectPartialWildcardRoot(root, states, attributeStates);
                selected.AssessStructuralAssertions(root, cancellationToken);
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, states.ToImmutable(), attributeStates.ToImmutable()));
            }
            if (selected.AllMinimum is not null)
            {
                var states = ImmutableArray.CreateBuilder<NativeElementState>();
                states.Add(selected.MixedAll
                    ? ContainerValueState(root, selected.Root, rootType!)
                    : new NativeElementState(selected.Root, null) { EffectiveType = rootType });
                AssessAll(root, selected, states, patternBudget, cancellationToken);
                selected.AssessStructuralAssertions(root, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, states.ToImmutable(), attributeStates.ToImmutable()));
            }
            if (selected.NestedProfile)
            {
                var nestedElements = ImmutableArray.CreateBuilder<NativeElementState>();
                AssessContainer(root, selected.Root, conditionalRoot ?? selected, nestedElements, attributeStates, [],
                    cancellationToken, patternBudget, isRoot: true, conditionalType: conditionalRoot?.Root.Type);
                selected.ProjectPartialWildcardRoot(root, nestedElements, attributeStates);
                selected.CheckRepeatedIdentity(nestedElements, attributeStates);
                if (selected.rootIntegerUnique)
                {
                    var uniqueValues = new HashSet<BigInteger>();
                    for (var childIndex = 1; childIndex < nestedElements.Count; childIndex++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        var value = nestedElements[childIndex].IntegerValue;
                        Require(value.HasValue, "Unique requires an assessed integer value.", NativeDecimalUnsupportedReason.ValueType);
                        Check(uniqueValues.Add(value!.Value), "Unique constraint has a duplicate integer value.");
                    }
                }
                selected.AssessRootAttributeUnique(nestedElements, attributeStates, cancellationToken);
                selected.AssessRootKey(nestedElements, attributeStates, cancellationToken);
                selected.AssessSharedRootKeys(nestedElements, attributeStates, cancellationToken);
                selected.AssessBoundedOuterKey(nestedElements);
                selected.AssessBoundedNestedKeyReference(nestedElements);
                cancellationToken.ThrowIfCancellationRequested();
                return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, nestedElements.ToImmutable(), attributeStates.ToImmutable()));
            }
            var contentTypeForSuffix = rootType ?? selected.Root.Type;
            if (!contentTypeForSuffix.MixedContent)
                foreach (var text in root.Nodes().OfType<XText>()) Check(IsWhitespace(text.Value), "Element-only root contains non-whitespace text.");
            var values = new Dictionary<string, List<XdmExactDecimal>>(StringComparer.Ordinal);
            var strings = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            var elements = ImmutableArray.CreateBuilder<NativeElementState>();
            elements.Add(ContainerValueState(root, selected.Root, contentTypeForSuffix));
            var nodes = root.Elements().ToArray();
            if (selected.StrictSuffix is not null)
                Require(nodes.Length <= ExtendedSequenceCapacity(contentTypeForSuffix), "Suffix total value capacity exceeded.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
            var index = 0;
            if (selected.RequiredLocalSkipParticle)
                Check(nodes.Length == 2, "The date and required local skip particle require exactly two children.");
            if (selected.requiredSkip is { } skip)
            {
                Check(nodes.Length >= 1 && nodes.Length <= skip.Maximum, "Required skip wildcard occurrence mismatch.");
                AssessRequiredSkip(root, skip, elements, cancellationToken);
                index = nodes.Length;
            }
            if (selected.repeatedLaxWildcard is { } repeated)
            {
                Check(nodes.Length > 0, "Required wildcard needs at least one child.");
                Require(nodes.Length <= ScalarSequenceOccurrenceLimit, "Repeated wildcard capacity exceeded.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
                while (index < nodes.Length)
                    AssessOpenContentChild(nodes[index++], repeated, elements, patternBudget, cancellationToken);
            }
            if (selected.OptionalElementWildcard is { } elementWildcard)
            {
                Check(nodes.Length <= 1, "Optional element wildcard allows at most one child.");
                if (nodes.Length == 1)
                    AssessOpenContentChild(nodes[index++], elementWildcard, elements, patternBudget, cancellationToken);
            }

            foreach (var declaration in selected.Children)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var present = new List<XdmExactDecimal>();
                var textValues = new List<string>();
                var occurrences = 0;
                while (index < nodes.Length && nodes[index].Name == declaration.ExpandedName && (selected.StrictSuffix is null && !selected.RequiredLocalSkipParticle || occurrences < declaration.MaxOccurs))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var leaf = nodes[index++];
                    InstanceAttributes(leaf);
                    Check(!leaf.HasElements, "Decimal leaf contains nested elements.");
                    Require(leaf.Nodes().All(n => n is XText || maxStringCharacters is not null && (n is XComment or XProcessingInstruction)), "Scalar XML node is outside the profile.");
                    var state = AssessElementScalar(leaf, declaration, patternBudget);
                    if (selected.dateChildAssertion is { } comparison)
                        Check(state.DateValue is { } childDate && comparison.Accepts(childDate, patternBudget),
                            "Expected the child date to precede the current date.");
                    if (state.TypedValue is { } numeric) present.Add(numeric);
                    else if (!selected.assertions.IsEmpty && state.IntegerValue is { } integer)
                        present.Add(new XdmExactDecimal(integer, 0, limits.MaxDigits, limits.MaxScale));
                    if (state.StringValue is { } textValue) textValues.Add(textValue);
                    elements.Add(state);
                    Check(++occurrences <= declaration.MaxOccurs, "Maximum occurrence exceeded.");
                }

                Check(occurrences >= declaration.MinOccurs, "Required child is missing or out of order.");
                values.Add(declaration.ExpandedName.ToString(), present);
                if (declaration.Type.IsString) strings.Add(declaration.ExpandedName.ToString(), textValues);
            }

            if (selected.RequiredLocalSkipParticle)
                elements.Add(AssessLocalSkipLeaf(nodes[index++]));
            if(selected.StrictSuffix is not null)AssessStrictSuffix(nodes,ref index,selected,elements,patternBudget,cancellationToken);
            Check(index == nodes.Length, "Unexpected child or sequence order.");
            if (selected.currentDateAttribute is { } dateName)
            {
                var value = attributeStates.FirstOrDefault(state => state.ExpandedName == dateName)?.DateValue;
                Check(value.HasValue, "Current date comparison has no attribute value.");
                var today = NativeDateFacets.Key(NativeDateAssertion.CurrentDate(patternBudget));
                var deadline = NativeDateFacets.Key(value.GetValueOrDefault());
                Check(today.Minutes <= deadline.Minutes - (deadline.Zoned ? 0 : implicitTimezoneMinutes),
                    "Current date exceeds the attribute date.");
            }
            selected!.AssessStructuralAssertions(root, cancellationToken);
            foreach (var assertion in selected.assertions)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (assertion.PrefixAttribute is { } name)
                    strings["@" + name] = [(string?)root.Attribute(name) ?? ""];
                Check(assertion.Evaluate(values, strings), "Assertion evaluated false.");
            }

            cancellationToken.ThrowIfCancellationRequested();
            return NativeResult<NativeAssessedDocument>.Valid(new NativeAssessedDocument(document, elements.ToImmutable(), attributeStates.ToImmutable()));
        }
        catch (NativeProfileException ex)
        {
            return NativeResult<NativeAssessedDocument>.Failure(ex.Outcome, ex.Message, ex.UnsupportedReason);
        }
    }

    private static string NormalizedScalarText(NativeElementState state, string text) =>
        (state.ActualAtomicType ?? state.GoverningType.ContentType ?? state.GoverningType) is { IsString: true } type ? NativeTextRules.Normalize(text, type.TextWhitespace) : Collapse(text);

    internal static string InterchangeName(NativeInterchangeKind kind) => kind switch { NativeInterchangeKind.HexBinary => "hexBinary", NativeInterchangeKind.Base64Binary => "base64Binary", NativeInterchangeKind.Notation => "NOTATION", _ => "QName" };

    private NativeElementState AssessScalar(string text, NativeDeclaration declaration, NativePatternBudget patternBudget, XElement? scope = null)
    {
        if (IsAnySimpleType(declaration.Type) ||
            declaration.Type.Name == "anyAtomicType" && declaration.Type.NamespaceUri == Xs.NamespaceName)
        {
            Require(UntypedAtomicType is not null && maxStringCharacters is not null && text.Length <= maxStringCharacters,
                "Untyped text capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            return new NativeElementState(declaration, null, StringValue: text, NormalizedStringValue: text)
                { ActualAtomicType = UntypedAtomicType };
        }
        if (declaration.Type.IsCompound) return AssessCompound(text, declaration, patternBudget, scope);
        if (declaration.Type.GregorianKind is { } gregorianKind)
        {
            var value = NativeGregorianValue.Parse(text, gregorianKind, maxStringCharacters!.Value);
            Check(declaration.Type.GregorianFacets?.Accepts(value, Collapse(text), patternBudget) ?? true, "Gregorian facet violation.");
            return new NativeElementState(declaration, null, GregorianValue: value);
        }
        if (declaration.Type.DurationKind is { } durationKind)
        {
            var value = NativeDurationValue.Parse(text, durationKind, limits, maxStringCharacters!.Value);
            Check(declaration.Type.DurationFacets?.Accepts(value, Collapse(text), patternBudget) ?? true, "Duration facet violation.");
            return new NativeElementState(declaration, null, DurationValue: value);
        }
        if (declaration.Type.FloatingKind is { } floatingKind)
        {
            var number = NativeFloatingValue.Parse(text, floatingKind, maxStringCharacters!.Value);
            Check(declaration.Type.FloatingFacets?.Accepts(number, Collapse(text), patternBudget) ?? true, "Floating facet violation.");
            return new NativeElementState(declaration, null, FloatingValue: number);
        }
        if (declaration.Type.IsUri)
        {
            Require(text.Length <= maxStringCharacters!.Value, "URI capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var uri = Collapse(text);
            Check(declaration.Type.TextFacets?.Accepts(uri, patternBudget) ?? true, "URI facet violation.");
            return new NativeElementState(declaration, null, UriValue: uri, NormalizedStringValue: uri);
        }
        if (declaration.Type.InterchangeKind is { } interchangeKind)
        {
            var value = NativeInterchangeParser.Parse(text, interchangeKind, maxStringCharacters!.Value, scope);
            Check(declaration.Type.InterchangeFacets?.Accepts(value, patternBudget) ?? true, "Interchange facet violation.");
            return new NativeElementState(declaration, null, InterchangeValue: value);
        }
        else if (declaration.Type.IsString)
        {
            var normalized = AssessStringValue(text, declaration.Type, patternBudget);
            return new NativeElementState(declaration, null, normalized, NormalizedStringValue: normalized);
        }
        else if (declaration.Type.IsBoolean)
        {
            Require(text.Length <= 256, "Boolean lexical capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var lexical = Collapse(text);
            Check(lexical is "true" or "false" or "1" or "0", "Invalid Boolean lexical form.");
            Check(declaration.Type.BooleanFacets?.Accepts(lexical, patternBudget) ?? true, "Boolean pattern violation.");
            return new NativeElementState(declaration, null, BooleanValue: lexical is "true" or "1");
        }
        else if (declaration.Type.CalendarKind is { } calendarKind)
        {
            var calendar = NativeCalendarParser.Parse(text, calendarKind, limits, maxStringCharacters!.Value);
            Check(declaration.Type.CalendarFacets?.Accepts(calendar, NativeCalendarParser.Collapse(text), patternBudget) ?? true, "Calendar facet violation.");
            return new NativeElementState(declaration, null, CalendarValue: calendar);
        }
        else if (declaration.Type.IsDate)
        {
            if (declaration.Type.DateFacets is not null) Require(text.Length <= maxStringCharacters!.Value, "Date enumeration value capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var value = NativeDateParser.Parse(text);
            Check(declaration.Type.DateFacets?.Accepts(value, text, patternBudget) ?? true, "Date enumeration violation.");
            return new NativeElementState(declaration, null, DateValue: value);
        }
        else if (declaration.Type.IsInteger)
        {
            var value = NativeIntegerFacets.ParseValue(text, limits, NativeOutcome.Invalid);
            Check(declaration.Type.IntegerFacets?.Accepts(value) ?? true, "Integer facet violation.");
            Check(declaration.Type.NumericPatterns?.Accepts(Collapse(text), patternBudget) ?? true, "Integer lexical pattern violation.");
            return new NativeElementState(declaration, null, IntegerValue: value);
        }
        else
        {
            Require(text.Length <= 256, "Decimal lexical length exceeds 256 characters.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var value = ParseDecimal(Collapse(text), limits, NativeOutcome.Invalid);
            Check(declaration.Type.Facets?.Accepts(value) ?? true, "Decimal facet violation.");
            Check(declaration.Type.NumericPatterns?.Accepts(Collapse(text), patternBudget) ?? true, "Decimal lexical pattern violation.");
            return new NativeElementState(declaration, value);
        }
    }

    internal static XdmExactDecimal ParseDecimal(string lexical, NativeNumericLimits limits, NativeOutcome lexicalFailure)
    {
        Require(lexical.Length <= 256, "Decimal lexical length exceeds 256 characters.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (!DecimalLexical.IsMatch(lexical)) throw new NativeProfileException(lexicalFailure, "Invalid decimal lexical form.");
        var digits = lexical.Count(c => c is >= '0' and <= '9');
        var point = lexical.IndexOf('.');
        var scale = point < 0 ? 0 : lexical.Length - point - 1;
        Require(digits <= limits.MaxDigits && scale <= limits.MaxScale, "Decimal capacity exceeded before normalization.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var coefficient = BigInteger.Parse(lexical.Replace(".", "", StringComparison.Ordinal), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
        return new XdmExactDecimal(coefficient, scale, limits.MaxDigits, limits.MaxScale);
    }

    internal static XDocument Parse(string input, int bytes, CancellationToken cancellationToken)
    {
        Require(input.Length <= bytes, "Input length exceeds the byte ceiling.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        try
        {
            Require(Utf8.GetByteCount(input) <= bytes, "UTF-8 input exceeds the byte ceiling.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            using var text = new StringReader(input);
            using var reader = XmlReader.Create(text, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = bytes,
                MaxCharactersFromEntities = 1
            });
            var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
            cancellationToken.ThrowIfCancellationRequested();
            Require(document.Declaration is null || document.Declaration.Version == "1.0", "Only XML 1.0 is supported.");
            Require(document.DescendantNodes().Take(257).Count() <= 256, "Descendant node ceiling exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            return document;
        }
        catch (EncoderFallbackException)
        {
            throw new NativeProfileException(NativeOutcome.Invalid, "Invalid Unicode input.");
        }
        catch (XmlException)
        {
            var refused = input.Contains("<!DOCTYPE", StringComparison.Ordinal) ||
                Regex.IsMatch(input, """^\s*<\?xml\s+version\s*=\s*['"]1\.[1-9]""", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            throw new NativeProfileException(refused ? NativeOutcome.Unsupported : NativeOutcome.Invalid, "XML parsing refused the document.");
        }
    }

    internal static List<XElement> Elements(XElement element)
    {
        Require(element.Nodes().All(n => n is XElement or XComment or XProcessingInstruction || n is XText text && IsWhitespace(text.Value)),
            "Schema text content is unsupported.", NativeDecimalUnsupportedReason.DeclarationShape);
        return element.Elements().ToList();
    }

    private static XElement Single(XElement element, string name)
    {
        var children = Elements(element);
        Require(children.Count == 1 && children[0].Name == Xs + name, "Unexpected schema child structure.", NativeDecimalUnsupportedReason.DeclarationShape);
        return children[0];
    }

    internal static void Attributes(XElement element, params string[] permitted)
    {
        var refused = element.Attributes().FirstOrDefault(a => !a.IsNamespaceDeclaration &&
            !(a.Name.NamespaceName.Length == 0 && permitted.Contains(a.Name.LocalName, StringComparer.Ordinal)) &&
            !(element.Annotation<NativeConditionalControl>() is not null && a.Name.Namespace == Versioning && a.Name.LocalName is "minVersion" or "maxVersion"));
        Require(refused is null, "Unsupported schema attribute.",
            refused is not null && refused.Name.NamespaceName.Length == 0 &&
                refused.Name.LocalName is "targetNamespace" or "elementFormDefault" or "attributeFormDefault"
                ? NativeDecimalUnsupportedReason.Namespace : NativeDecimalUnsupportedReason.Attributes);
    }

    private bool IsNamespaceOrLocationHint(XAttribute attribute) => attribute.IsNamespaceDeclaration ||
        maxStringCharacters is not null && attribute.Name.NamespaceName == "http://www.w3.org/2001/XMLSchema-instance" &&
        attribute.Name.LocalName is "schemaLocation" or "noNamespaceSchemaLocation";

    private void InstanceAttributes(XElement element) =>
        Require(element.Attributes().All(IsAdmittedInstanceAttribute), "Instance application attributes and xsi requests are unsupported.", NativeDecimalUnsupportedReason.Attributes);

    private static string TargetNamespace(XElement schema, bool allowRelative)
    {
        var attribute = schema.Attribute("targetNamespace");
        if (attribute is null) return "";
        var value = Collapse(attribute.Value);
        Require(value.Length != 0 && value is not "http://www.w3.org/2001/XMLSchema" and
            not "http://www.w3.org/2001/XMLSchema-instance" and not "http://www.w3.org/XML/1998/namespace" and
            not "http://www.w3.org/2000/xmlns/", "Target namespace is outside the admitted profile.", NativeDecimalUnsupportedReason.Namespace);
        return NamespaceUri(value, allowRelative);
    }

    private static string NamespaceUri(string value, bool allowRelative = false)
    {
        Require(!value.Any(char.IsWhiteSpace) && Uri.TryCreate(value, allowRelative ? UriKind.RelativeOrAbsolute : UriKind.Absolute, out _),
            allowRelative ? "Namespace reference is outside the admitted lexical profile." :
                "Only absolute namespace URIs without whitespace are admitted.", NativeDecimalUnsupportedReason.Namespace);
        return value; // Compare supplied strings, not Uri normalization or resource identities.
    }

    private static string Form(XElement element, string attribute, string fallback)
    {
        var value = element.Attribute(attribute);
        if (value is null) return fallback;
        var form = Collapse(value.Value);
        Require(form is "qualified" or "unqualified", "Element form is outside the admitted profile.", NativeDecimalUnsupportedReason.Namespace);
        return form;
    }

    private const string AssertionLiteral = """(?<literal>'(?:[^']|'')*'|"(?:[^"]|"")*")""";
    private const string AssertionLocalName = @"[A-Za-z_][A-Za-z0-9._-]*";
    private static readonly Lazy<Regex> StringCallPattern = new(static () => new Regex(
        @"\A[ \t\r\n]*(?:string[ \t\r\n]*\([ \t\r\n]*(?<child>(?:" + AssertionLocalName + ":)?" + AssertionLocalName +
        @")[ \t\r\n]*\)[ \t\r\n]*=[ \t\r\n]*" + AssertionLiteral +
        @"|starts-with[ \t\r\n]*\([ \t\r\n]*@(?<attribute>" + AssertionLocalName + @")[ \t\r\n]*,[ \t\r\n]*" + AssertionLiteral + @"[ \t\r\n]*\))[ \t\r\n]*\z",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private static string AssertionNamespace(XElement element, string targetNamespace, string inherited)
    {
        var value = element.Attribute("xpathDefaultNamespace");
        if (value is null) return inherited;
        var setting = Collapse(value.Value);
        if (setting == targetNamespace && targetNamespace.Length != 0 && FindStringSwitch(element) is not null)
            return targetNamespace;
        return setting switch
        {
            "##local" => "",
            "##targetNamespace" => targetNamespace,
            "##defaultNamespace" => element.GetDefaultNamespace().NamespaceName,
            _ => NamespaceUri(setting)
        };
    }

    private static string? ResolveAssertionName(XElement assertion, string token, string defaultNamespace, HashSet<string> names)
    {
        var parts = token.Split(':');
        if (parts.Length is < 1 or > 2 || parts.Any(part => part.Length == 0)) return null;
        try { foreach (var part in parts) XmlConvert.VerifyNCName(part); }
        catch (XmlException) { return null; }
        var ns = parts.Length == 1 ? defaultNamespace : assertion.GetNamespaceOfPrefix(parts[0])?.NamespaceName;
        if (ns is null) return null;
        var name = XName.Get(parts[^1], ns).ToString();
        return names.Contains(name) ? name : null;
    }

    private static string Name(XElement element, NativeDecimalUnsupportedReason invalidReason = NativeDecimalUnsupportedReason.Unspecified)
    {
        var name = (string?)element.Attribute("name");
        Require(!string.IsNullOrEmpty(name), "Declaration name is required.", NativeDecimalUnsupportedReason.DeclarationShape);
        try { XmlConvert.VerifyNCName(name!); }
        catch (XmlException) { throw new NativeProfileException(NativeOutcome.Unsupported, "Declaration name is not an NCName.", invalidReason); }
        return name!;
    }

    private static bool IsDecimalType(XElement element)
    {
        var type = ((string?)element.Attribute("type"))?.Trim(' ', '\t', '\r', '\n');
        if (type is null) return false;
        var parts = type.Split(':');
        if (parts.Length > 2 || parts[^1] != "decimal") return false;
        if (parts.Length == 1) return element.GetDefaultNamespace() == Xs;
        try { XmlConvert.VerifyNCName(parts[0]); }
        catch (XmlException) { return false; }
        return element.GetNamespaceOfPrefix(parts[0]) == Xs;
    }

    private static int Occurs(XElement element, string name, int fallback)
    {
        var attribute = element.Attribute(name);
        if (attribute is null) return fallback;
        Require(int.TryParse(attribute.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var result), "Occurrence is not a bounded integer.", NativeDecimalUnsupportedReason.DeclarationShape);
        return result;
    }

    private static bool IsWhitespace(string text) => text.All(c => c is ' ' or '\t' or '\r' or '\n');
    private static string Collapse(string text) => string.Join(" ", text.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries));
    internal static void Require(bool condition, string message,
        NativeDecimalUnsupportedReason reason = NativeDecimalUnsupportedReason.Unspecified)
    {
        if (!condition) throw new NativeProfileException(NativeOutcome.Unsupported, message, reason);
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new NativeProfileException(NativeOutcome.Invalid, message);
    }
}

internal enum NativeOutcome { Valid, Invalid, Unsupported }
internal readonly record struct NativeNumericLimits(int MaxDigits, int MaxScale);
internal sealed record NativeResult<T>(NativeOutcome Outcome, T? Value, string? Diagnostic) where T : class
{
    internal static NativeResult<T> Valid(T value) => new(NativeOutcome.Valid, value, null);
    internal NativeDecimalUnsupportedReason UnsupportedReason { get; init; }
    internal static NativeResult<T> Failure(NativeOutcome outcome, string diagnostic,
        NativeDecimalUnsupportedReason reason = NativeDecimalUnsupportedReason.Unspecified) =>
        new(outcome, null, diagnostic) { UnsupportedReason = outcome == NativeOutcome.Unsupported ? reason : NativeDecimalUnsupportedReason.Unspecified };
}

// Identity is deliberate: independently compiled equal schemas do not share components.
internal sealed class NativeType(string? name, bool hasNoTypedValue, string namespaceUri = "", NativeDecimalFacets? facets = null, bool isString = false, bool isBoolean = false, bool isInteger = false, NativeStringFacets? stringFacets = null, NativeType? contentType = null, NativeIntegerFacets? integerFacets = null, XName? baseName = null, NativeType? derivationBase = null, bool isComplexRestriction = false, bool isDate = false, NativeDateFacets? dateFacets = null, NativeBooleanFacets? booleanFacets = null, bool isMixed = false, XdmExactCalendarKind? calendarKind = null, NativeCalendarFacets? calendarFacets = null, NativeInterchangeKind? interchangeKind = null, NativeInterchangeFacets? interchangeFacets = null, NativeType? listItemType = null, ImmutableArray<NativeType> unionMembers = default, NativeCompoundFacets? compoundFacets = null, NativeTextKind textKind = NativeTextKind.String, NativeTextFacets? textFacets = null, bool isUri = false, NativeFloatingKind? floatingKind = null, NativeFloatingFacets? floatingFacets = null, NativeDurationKind? durationKind = null, NativeDurationFacets? durationFacets = null, NativeGregorianKind? gregorianKind = null, NativeGregorianFacets? gregorianFacets = null, NativeNumericPatterns? numericPatterns = null, bool isAnyType = false)
{
    internal NativeChameleonOrigin? ChameleonOrigin { get; set; }
    internal bool IsUri { get; } = isUri;
    internal NativeGregorianKind? GregorianKind { get; } = gregorianKind;
    internal NativeGregorianFacets? GregorianFacets { get; } = gregorianFacets;
    internal NativeDurationKind? DurationKind { get; } = durationKind;
    internal NativeDurationFacets? DurationFacets { get; } = durationFacets;
    internal NativeFloatingKind? FloatingKind { get; } = floatingKind;
    internal NativeFloatingFacets? FloatingFacets { get; } = floatingFacets;
    internal NativeTextKind TextKind { get; } = textKind;
    internal NativeTextFacets? TextFacets { get; } = textFacets;
    internal int TextWhitespace => TextFacets?.Whitespace ?? (TextKind == NativeTextKind.String ? 0 : TextKind == NativeTextKind.NormalizedString ? 1 : 2);
    internal NativeType? ListItemType { get; } = listItemType;
    internal ImmutableArray<NativeType> UnionMembers { get; } = unionMembers;
    internal bool IsUnion => !UnionMembers.IsDefault;
    internal bool IsCompound => ListItemType is not null || IsUnion;
    internal NativeCompoundFacets? CompoundFacets { get; } = compoundFacets;
    internal NativeInterchangeKind? InterchangeKind { get; } = interchangeKind;
    internal NativeInterchangeFacets? InterchangeFacets { get; } = interchangeFacets;
    internal NativeType? DerivationBase { get; } = derivationBase;
    internal bool IsComplexRestriction { get; } = isComplexRestriction;
    internal XName? BaseName { get; } = baseName;
    internal NativeIntegerFacets? IntegerFacets { get; } = integerFacets;
    internal NativeNumericPatterns? NumericPatterns { get; } = numericPatterns;
    internal NativeType? ContentType { get; } = contentType;
    internal bool EmptyContent { get; init; }
    internal bool HasProhibitedLocalAttribute { get; init; }
    internal ImmutableDictionary<XName, string>? IdentityEqualities { get; init; }
    internal bool AllowsLocalFixedAttributeApplication { get; init; }
    internal bool AllowsLocalUnionAttributeDefaults { get; init; }
    internal bool IsParticleFreeMixed { get; set; }
    internal NativeStrictAttributeWildcard? AttributeWildcard { get; init; }
    internal bool MixedContent { get; } = isMixed;
    internal bool IsAnyType { get; } = isAnyType;
    internal bool IsComplex => MixedContent || EmptyContent || HasNoTypedValue || ContentType is not null;
    internal NativeStringFacets? StringFacets { get; } = stringFacets;
    internal bool IsDate { get; } = isDate;
    internal XdmExactCalendarKind? CalendarKind { get; } = calendarKind;
    internal NativeCalendarFacets? CalendarFacets { get; } = calendarFacets;
    internal NativeDateFacets? DateFacets { get; } = dateFacets;
    internal bool IsInteger { get; } = isInteger;
    internal bool IsBoolean { get; } = isBoolean;
    internal NativeBooleanFacets? BooleanFacets { get; } = booleanFacets;
    internal bool IsString { get; } = isString;
    internal NativeDecimalFacets? Facets { get; } = facets;
    internal string? Name { get; } = name;
    internal bool HasNoTypedValue { get; } = hasNoTypedValue;
    internal string NamespaceUri { get; } = namespaceUri;
}
// A matching branch with no plan selects xs:error. No matching branch keeps the declared type.
internal sealed record NativeLocalTypeAlternative(string Value, NativeDecimalSchema? Plan);

internal sealed class NativeDeclaration(string name, NativeType type, int minOccurs, int maxOccurs, string namespaceUri = "", bool isAttribute = false, NativeDeclaration? referencedDeclaration = null)
{
    internal NativeDecimalSchema? Container { get; init; }
    internal ImmutableArray<NativeLocalTypeAlternative> LocalTypeAlternatives { get; init; } = [];
    internal ImmutableDictionary<XName, NativeDeclaration> SubstitutionMembers { get; init; } =
        ImmutableDictionary<XName, NativeDeclaration>.Empty;
    internal NativeDeclaration? MatchParticleName(XName name) =>
        name == ExpandedName ? this : SubstitutionMembers.GetValueOrDefault(name);

    internal bool RegisterParticleNames(HashSet<XName> names) =>
        names.Add(ExpandedName) && SubstitutionMembers.Keys.All(names.Add);

    internal bool IsAttribute { get; } = isAttribute;
    internal bool IsInheritable { get; init; }
    internal NativeDeclaration CanonicalDeclaration => referencedDeclaration ?? this;
    internal NativeElementBlock Block { get; init; }
    internal string Name { get; } = name;
    internal string NamespaceUri { get; } = namespaceUri;
    internal XName ExpandedName { get; } = XName.Get(name, namespaceUri);
    internal NativeType Type { get; } = type;
    internal bool IsNillable { get; init; }
    internal NativeValueConstraint? ValueConstraint { get; init; }
    internal int MinOccurs { get; } = minOccurs;
    internal int MaxOccurs { get; } = maxOccurs;
}
internal sealed record NativeElementState(NativeDeclaration? Declaration, XdmExactDecimal? TypedValue, string? StringValue = null, bool? BooleanValue = null, BigInteger? IntegerValue = null, string? NormalizedStringValue = null, XPathDateTime? DateValue = null, XdmExactCalendarValue? CalendarValue = null, NativeInterchangeValue? InterchangeValue = null, string? UriValue = null, NativeFloatingValue? FloatingValue = null, NativeDurationValue? DurationValue = null, NativeGregorianValue? GregorianValue = null)
{
    internal NativeType? ActualAtomicType { get; init; }
    internal ImmutableArray<NativeElementState> Items { get; init; }
    internal bool IsListValue => !Items.IsDefault;
    internal NativeType? EffectiveType { get; init; }
    internal NativeType GoverningType => EffectiveType ?? Declaration!.Type;
    internal XName? OriginalName { get; init; }
    internal XName ExpandedName => OriginalName ?? Declaration!.ExpandedName;
    internal ImmutableArray<int> OwnerElementPath { get; init; } = [];
    internal int OwnerElementIndex { get; init; }
    internal bool IsNilled { get; init; }
    internal bool IsSchemaSpecified { get; init; }
    internal string? SchemaSpecifiedLexicalForm { get; init; }
}
internal sealed class NativeAssessedDocument(XDocument document, ImmutableArray<NativeElementState> elements, ImmutableArray<NativeElementState> attributes = default)
{
    private readonly XDocument document = document;
    internal ImmutableArray<NativeElementState> Elements { get; } = elements;
    internal ImmutableArray<NativeElementState> Attributes { get; } = attributes.IsDefault ? [] : attributes;
    internal void CheckIdentity(CancellationToken token) => NativeDecimalSchema.CheckIdentity(document, Elements, Attributes, token);
    internal XDocument CreateDocumentCopy() => new(document);
}
internal sealed class NativeProfileException(NativeOutcome outcome, string message,
    NativeDecimalUnsupportedReason reason = NativeDecimalUnsupportedReason.Unspecified) : Exception(message)
{
    internal NativeOutcome Outcome { get; } = outcome;
    internal NativeDecimalUnsupportedReason UnsupportedReason { get; } = reason;
}
