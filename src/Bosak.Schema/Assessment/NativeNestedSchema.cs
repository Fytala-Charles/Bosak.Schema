// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 November 2026
// PURPOSE              : Compiles and assesses bounded acyclic nested element-only sequences.
// SPECIAL NOTES        : Internal finite native profile; no Core adapter or full XSD 1.1 conformance claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 20-11-2026     | Adopt nested local attributes with bounded total uses and original owner identity        |
//                      | Charles Korthout | 0.3   | 20-11-2026     | Adopt nested decimal simple content as original complex scalar-bearing terminals         |
//                      | Charles Korthout | 0.4   | 20-11-2026     | Preserve unfetched location hints separately from descendant application attributes      |
//                      | Charles Korthout | 0.5   | 20-11-2026     | Share original anonymous simple definitions and the eager combined local type budget      |
//                      | Charles Korthout | 0.6   | 21-11-2026     | Adopt bounded instance selection with original declaration and governing type identity |
//                      | Charles Korthout | 0.7   | 21-11-2026     | Adopt bounded complex restriction with original and atomic component identities |
//                      | Charles Korthout | 0.8   | 21-11-2026     | Adopt bounded contextual and inherited integer assertions |
//                      | Charles Korthout | 0.9   | 21-11-2026     | Probe empty complex typing in isolated copies only |
//                      | Charles Korthout | 0.10   | 22-11-2026     | Probe bounded structural assertions in isolated copies |
//                      | Charles Korthout | 0.11   | 22-11-2026     | Adopt qualified bounded structural and empty-content semantics |
//                      | Charles Korthout | 0.12   | 22-11-2026     | Prototype bounded string patterns and per-assessment accounting |
//                      | Charles Korthout | 0.13   | 22-11-2026     | Adopt qualified bounded native string patterns |
//                      | Charles Korthout | 0.14   | 22-11-2026     | Probe simple scalar roots in isolated source copies only |
//                      | Charles Korthout | 0.15   | 22-11-2026     | Adopt qualified native simple scalar root assessment |
//                      | Charles Korthout | 0.16   | 23-11-2026     | Adopt qualified bounded native choice |
//                      | Charles Korthout | 0.17   | 23-11-2026     | Adopt qualified bounded root all groups |
//                      | Charles Korthout | 0.18   | 24-11-2026     | Probe bounded date simple content in isolated source copy |
//                      | Charles Korthout | 0.19   | 24-11-2026     | Adopt qualified bounded date simple-content extension |
//                      | Charles Korthout | 0.20   | 24-11-2026     | Preserve caller character capacity for nested date restrictions |
//                      | Charles Korthout | 0.21   | 24-11-2026     | Share date/string pattern compilation across nested date restrictions |
//                      | Charles Korthout | 0.22   | 25-11-2026     | Recognize admitted attribute-group references before owner assertions |
//                      | Charles Korthout | 0.23   | 25-11-2026     | Preserve nested structural assertion exclusion for attribute groups |
//                      | Charles Korthout | 0.24   | 25-11-2026     | Resolve cached closed global elements with canonical particle uses and cycle budgets |
//                      | Charles Korthout | 0.25   | 25-11-2026     | Share actual particles across closed named sequence groups |
//                      | Charles Korthout | 0.26   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 0.27   | 25-11-2026     | Validate scalar element constraints against provided original values |
//                      | Charles Korthout | 0.28   | 25-11-2026     | Validate provided effective attribute constraints and fixed override identity |
//                      | Charles Korthout | 0.29   | 25-11-2026     | Preserve mixed sequence content and actual untypedAtomic provenance |
//                      | Charles Korthout | 0.30   | 25-11-2026     | Add bounded binary and namespace-sensitive QName transport |
//                      | Charles Korthout | 0.31   | 25-11-2026     | Preserve compound selected-member text and original typed reads |
//                      | Charles Korthout | 0.32 | 26-11-2026     | Preserve original comment and PI nodes while validating content contributions |
//                      | Charles Korthout | 0.33 | 26-11-2026     | Preserve attribute facts on admitted nested empty complex owners |
//                      | Charles Korthout | 0.34 | 26-11-2026     | Admit text-only anyType sequence terminals and refuse unqualified wildcard content |
//                      | Charles Korthout | 0.35 | 26-11-2026     | Assess known global declarations beneath anyType without inventing wildcard-use components |
//                      | Charles Korthout | 0.102 | 07-12-2026     | Compile named mixed types with an effective empty sequence.                              |
//                      | Charles Korthout | 0.134 | 08-12-2026     | Compile bounded local attribute prohibition for empty restrictions |
//                      | Charles Korthout | 0.135 | 08-12-2026     | Compile unbounded singleton choice over a global empty restriction.                     |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.21  | 26-11-2026     | Preserve absent lax declarations and original node identity.                              |
//                      | Charles Korthout | 0.42 | 27-11-2026     | Enforce abstract complex types after admitted type resolution.                           |
//                      | Charles Korthout | 0.43 | 27-11-2026     | Preserve bounded anyType nil states and independent wildcard attributes.                |
//                      | Charles Korthout | 0.44 | 28-11-2026 | Apply independent default groups before nested effective-attribute budgets. |
//                      | Charles Korthout | 0.45 | 28-11-2026 | Retain scoped opt-out closure on aliases and descendant assessment. |
//                      | Charles Korthout | 0.124  | 08-12-2026     | Admit bounded explicit lax suffixes on named empty sequences.                            |
//                      | Charles Korthout | 0.125 | 08-12-2026     | Assess a bounded lax suffix after a mixed root sequence.                                  |
//                      | Charles Korthout | 0.126 | 08-12-2026     | Qualify a bounded repeated sequence of three integer leaves.                            |
//                      | Charles Korthout | 0.127 | 08-12-2026     | Assess a bounded optional global self-reference with shared identity.                   |
//                      | Charles Korthout | 0.128 | 08-12-2026     | Compile a finite choice of a named record and a NOTATION scalar.                        |
//                      | Charles Korthout | 0.129 | 08-12-2026     | Compile an unbounded NOTATION choice record within the scalar budget.                   |
//                      | Charles Korthout | 0.130 | 08-12-2026     | Share NOTATION choice source checks with direct override assembly.                      |
//                      | Charles Korthout | 0.131 | 08-12-2026     | Admit named lax interleave with its original bare empty sequence.                       |
//                      | Charles Korthout | 0.132 | 08-12-2026     | Preserve the base of an empty open-content restriction.                                 |
//                      | Charles Korthout | 0.133 | 08-12-2026     | Bind the redefinition to its anonymous original interleave type.                        |
// ===========================================================================================================================================================
//                      | Charles Korthout | 0.36  | 26-11-2026     | Add bounded strict attribute wildcards on empty complex owners.                           |
//                      | Charles Korthout | 0.37  | 26-11-2026     | Retain strict wildcard metadata on finite sequence owners.                               |
//                      | Charles Korthout | 0.38  | 26-11-2026     | Retain strict wildcard plans on bounded all/choice roots.                                 |
//                      | Charles Korthout | 0.39  | 27-11-2026     | Project partial empty roots without changing declared schema components.                  |
//                      | Charles Korthout | 0.40  | 27-11-2026     | Project empty roots containing skipped extras while preserving declared components.       |
//                      | Charles Korthout | 0.41  | 27-11-2026     | Preserve abstract global declaration enforcement through container references.             |
//                      | Charles Korthout | 0.46  | 01-12-2026     | Bound extended simple-valued particle occurrences at assessment                          |
//                      | Charles Korthout | 0.47  | 01-12-2026     | Retain typed integer list assertions across nested and named owners                      |
//                      | Charles Korthout | 0.48  | 01-12-2026     | Resolve global member type defaults from a single closed simple head                     |
//                      | Charles Korthout | 0.49  | 01-12-2026     | Match closed same-type members and preserve actual declaration attribution               |
//                      | Charles Korthout | 0.50  | 01-12-2026     | Share particle matching and registration with choice and all groups                      |
//                      | Charles Korthout | 0.51  | 01-12-2026     | Admit explicit block attributes on supported global atomic elements                      |
//                      | Charles Korthout | 0.52  | 01-12-2026     | Accept explicit block overrides on admitted atomic sequence elements                     |
//                      | Charles Korthout | 0.53  | 01-12-2026     | Admit direct atomic restriction types on closed global substitution members              |
//                      | Charles Korthout | 0.54  | 02-12-2026     | Admit recorded transitive atomic restrictions in closed substitution groups              |
//                      | Charles Korthout | 0.55  | 02-12-2026     | Resolve bounded transitive substitution affiliations                                     |
//                      | Charles Korthout | 0.56  | 02-12-2026     | Resolve multiple substitution heads and inherit the first head type                      |
//                      | Charles Korthout | 0.57  | 02-12-2026     | Admit inline atomic restrictions on substitution members                                 |
//                      | Charles Korthout | 0.58  | 02-12-2026     | Enforce explicit element final on direct substitution affiliations                       |
//                      | Charles Korthout | 0.59  | 02-12-2026     | Treat empty QName lists as having no substitution affiliations                           |
//                      | Charles Korthout | 0.60  | 02-12-2026     | Describe list restriction eligibility for substitution                                 |
//                      | Charles Korthout | 0.61  | 02-12-2026     | Describe recorded simple-type restriction eligibility                                   |
//                      | Charles Korthout | 0.62  | 02-12-2026     | Describe union membership eligibility for substitution                                     |
//                      | Charles Korthout | 0.63  | 02-12-2026     | Admit explicit final for list and union element declarations                           |
//                      | Charles Korthout | 0.64  | 02-12-2026     | Reserve one scalar slot for the parent of an extended mixed sequence                     |
//                      | Charles Korthout | 0.65  | 02-12-2026     | Compile the bounded mixed root through the existing suffix plan                        |
//                      | Charles Korthout | 0.66  | 02-12-2026     | Admit bounded minima on nested local sequence particles                                 |
//                      | Charles Korthout | 0.67  | 02-12-2026     | Compile and assess bounded lax interleave in document order                             |
//                      | Charles Korthout | 0.68  | 02-12-2026     | Compile implicit lax interleave on named empty complex types                             |
//                      | Charles Korthout | 0.69  | 02-12-2026     | Resolve imported empty complex types by original expanded name                          |
//                      | Charles Korthout | 0.70  | 03-12-2026     | Select a bounded scalar type using an inherited root attribute                          |
//                      | Charles Korthout | 0.71  | 04-12-2026     | Assess bounded parity assertions on original integer sequence children                  |
//                      | Charles Korthout | 0.72  | 04-12-2026     | Preserve base sequence declarations through assertion-only extension                     |
//                      | Charles Korthout | 0.73  | 04-12-2026     | Select an inline extension using an inherited Boolean cast                               |
//                      | Charles Korthout | 0.74  | 04-12-2026     | Bound extended repetitions of an admitted complex sequence particle                    |
//                      | Charles Korthout | 0.75  | 04-12-2026     | Select finite anyType leaf alternatives from inherited integer values                  |
//                      | Charles Korthout | 0.76  | 04-12-2026     | Allow the admitted integer CTA table on bounded extended owners                        |
//                      | Charles Korthout | 0.77  | 04-12-2026     | Select bounded local lexical alternatives before attribute validation                    |
//                      | Charles Korthout | 0.78  | 04-12-2026     | Keep fixed-one same-name positions with equivalent local type tables                     |
//                      | Charles Korthout | 0.79  | 04-12-2026     | Compile bounded named element-only sequence restrictions                                 |
//                      | Charles Korthout | 0.80  | 04-12-2026     | Compile a bounded Boolean-cast alternative on a global declaration                       |
//                      | Charles Korthout | 0.81  | 05-12-2026     | Compile root-scoped uniqueness for native integer children                               |
//                      | Charles Korthout | 0.82  | 05-12-2026     | Budget repeated attributed integer-content and empty particles                                           |
//                      | Charles Korthout | 0.83  | 05-12-2026     | Bind two unique attribute fields to their canonical declarations                         |
//                      | Charles Korthout | 0.84  | 05-12-2026     | Bind and assess unique integer attribute and self-field tuples                           |
//                      | Charles Korthout | 0.85  | 05-12-2026     | Budget repeated named sequences with two required scalar children                        |
//                      | Charles Korthout | 0.86  | 05-12-2026     | Bind root key fields to the required scalar children and assess typed keys               |
//                      | Charles Korthout | 0.87  | 05-12-2026     | Reserve one optional integer attribute per repeated named sequence                      |
//                      | Charles Korthout | 0.88  | 05-12-2026     | Bind mixed key fields and require integer attributes on each selected owner              |
//                      | Charles Korthout | 0.89  | 05-12-2026     | Apply one shared scalar budget to the qualified pair of repeated named particles         |
//                      | Charles Korthout | 0.90  | 05-12-2026     | Compile and assess independent integer keys for the shared sequence                      |
//                      | Charles Korthout | 0.91  | 05-12-2026     | Assess the bounded root key reference.                                                   |
//                      | Charles Korthout | 0.92  | 05-12-2026     | Admit expanded named sequences under shared occurrence.                                  |
//                      | Charles Korthout | 0.93  | 05-12-2026     | Assess the attribute-backed third root key.                                              |
//                      | Charles Korthout | 0.94  | 05-12-2026     | Validate both root references against separate key sets.                                 |
//                      | Charles Korthout | 0.95  | 05-12-2026     | Admit the bounded depth-five sequence with anyType leaves.                               |
//                      | Charles Korthout | 0.96  | 06-12-2026     | Bind and assess the bounded key on the outer container.                                  |
//                      | Charles Korthout | 0.97  | 06-12-2026     | Bind and enforce the nested reference scope.                                             |
//                      | Charles Korthout | 0.98  | 06-12-2026     | Compile the bounded repeated choice of closed product records.                           |
//                      | Charles Korthout | 0.99  | 06-12-2026     | Reuse original product declarations in the direct extension.                             |
//                      | Charles Korthout | 0.100 | 06-12-2026     | Qualify concrete string and date extensions of abstract media.                           |
//                      | Charles Korthout | 0.101 | 06-12-2026     | Keep the global default alternative scoped to validation roots.                          |
//                      | Charles Korthout | 0.103 | 07-12-2026     | Identify qualified particle-free named mixed types during compilation.                   |
//                      | Charles Korthout | 0.104 | 07-12-2026     | Bind a self-selecting key or unique to its original global declaration.                  |
//                      | Charles Korthout | 0.105 | 07-12-2026     | Preserve optional group occurrence on a bounded mixed root sequence.                     |
//                      | Charles Korthout | 0.106 | 07-12-2026     | Bind bounded fixed content to the optional mixed root declaration.                       |
//                      | Charles Korthout | 0.107 | 07-12-2026     | Scope empty fixed-value application to the admitted mixed validation root.               |
//                      | Charles Korthout | 0.108 | 07-12-2026     | Enable referenced string defaults on the admitted scalar sequence terminals.             |
//                      | Charles Korthout | 0.109 | 08-12-2026     | Carry schema-supplied local union defaults on admitted simple-content children.          |
//                      | Charles Korthout | 0.110 | 08-12-2026     | Qualify default application on empty optional mixed validation roots.                    |
//                      | Charles Korthout | 0.111 | 08-12-2026     | Admit bounded assessment of the unbounded reference to an optional-ID child.             |
//                      | Charles Korthout | 0.112 | 08-12-2026     | Apply optional local ID defaults with original owner identity.                           |
//                      | Charles Korthout | 0.113 | 08-12-2026     | Apply optional local ID defaults on qualified named validation roots.                    |
//                      | Charles Korthout | 0.114 | 08-12-2026     | Apply optional local ID defaults on the admitted named nested sequence.                  |
//                      | Charles Korthout | 0.115 | 08-12-2026     | Admit supplied fixed values on the qualified named mixed type.                           |
//                      | Charles Korthout | 0.116 | 08-12-2026     | Apply schema-supplied fixed text on the qualified empty named mixed root.                |
//                      | Charles Korthout | 0.117 | 08-12-2026     | Admit a single required choice branch with a named empty complex type.                   |
//                      | Charles Korthout | 0.118 | 08-12-2026     | Apply optional implicit fixed attribute values on their original child.                  |
//                      | Charles Korthout | 0.119 | 08-12-2026     | Preserve implicit anySimpleType on local attributes in the grouped choice profile.       |
//                      | Charles Korthout | 0.120 | 08-12-2026     | Apply omitted optional grouped fixed values on their original child.                     |
//                      | Charles Korthout | 0.121 | 08-12-2026     | Qualify the finite two-item purchase-order representation budget.                       |
//                      | Charles Korthout | 0.122 | 08-12-2026     | Preserve unbounded item occurrence under explicit assessment capacity.                  |
//                      | Charles Korthout | 0.123 | 08-12-2026     | Apply optional fixed country on admitted purchase-order addresses.                       |
//                      | Charles Korthout | 0.136 | 09-12-2026     | Preserve the private original identity on prohibited-attribute restrictions.             |
//                      | Charles Korthout | 0.137 | 09-12-2026     | Bind a bounded root identity pair over two unbounded global references.                       |
//                      | Charles Korthout | 0.138 | 09-12-2026     | Bound repeated string table occurrences and compile the two-field key pair.              |
//                      | Charles Korthout | 0.139 | 09-12-2026     | Share the bounded string table budget with the scalar key tail.                          |
//                      | Charles Korthout | 0.140 | 09-12-2026     | Bind local key and unique constraints within the repeated string table budget.           |
//                      | Charles Korthout | 0.141 | 09-12-2026     | Route a bounded local string self-key into identity assessment.                          |
//                      | Charles Korthout | 0.142 | 09-12-2026     | Assess typed scalar leaves under the bounded repeated self-unique sequence.              |
//                      | Charles Korthout | 0.143 | 09-12-2026     | Bind local attribute keys and assess declared attributes on admitted nilled owners.      |
//                      | Charles Korthout | 0.144 | 09-12-2026     | Experiment with bounded qualified child-axis uniqueness.                                  |
//                      | Charles Korthout | 0.145 | 09-12-2026     | Dispatch a standalone local table tuple unique.                                           |
//                      | Charles Korthout | 0.146 | 09-12-2026     | Reuse the bounded table budget for a foreign selector unique.                             |
//                      | Charles Korthout | 0.147 | 09-12-2026     | Bind a schema-default integer key by captured declaration.                                |
//                      | Charles Korthout | 0.148 | 09-12-2026     | Admit the bounded scalar choice plan and account for its leaves.                          |
//                      | Charles Korthout | 0.149 | 09-12-2026     | Bind and assess the required complex integer unique field.                                |
//                      | Charles Korthout | 0.150 | 09-12-2026     | Compile the bounded catalog choice and its exact structural budget.                       |
//                      | Charles Korthout | 0.151 | 09-12-2026     | Budget strict scalar choice separately from complex record choice.                        |
//                      | Charles Korthout | 0.152 | 09-12-2026     | Verify same-order singleton anyType particles restrict the projected base.                |
//                      | Charles Korthout | 0.153 | 09-12-2026     | Assess a bounded optional singleton reference to the projected global root.               |
//                      | Charles Korthout | 0.154 | 09-12-2026     | Assess the scoped recursive empty child-path assertion and total element budget.          |
//                      | Charles Korthout | 0.155 | 09-12-2026     | Compile bounded named strict wildcard derivation and its local choice.                   |
//                      | Charles Korthout | 0.156 | 09-12-2026     | Keep the projected foreign declaration in its original namespace.                         |
//                      | Charles Korthout | 0.157 | 09-12-2026     | Preserve a required leading particle before a named strict wildcard.                     |
//                      | Charles Korthout | 0.158 | 09-12-2026     | Bind one reference through a singleton sequence-tail choice.                              |
//                      | Charles Korthout | 0.159 | 09-12-2026     | Assess a named singleton leaf choice under a qualified local owner.                       |
//                      | Charles Korthout | 0.160 | 09-12-2026     | Bind reciprocal imported declarations and distinct lax wildcard type.                     |
//                      | Charles Korthout | 0.161 | 10-12-2026     | Assess finite nested lax children with original declaration lookup.                       |
//                      | Charles Korthout | 0.162 | 10-12-2026     | Qualify recursive string-attributed records and bounded lax reference series.             |
//                      | Charles Korthout | 0.163 | 10-12-2026     | Bind root key and keyref to the bounded nested lax sequence. |
//                      | Charles Korthout | 0.164 | 10-12-2026     | Compile a named required all group with a disjoint lax suffix. |
//                      | Charles Korthout | 0.165 | 10-12-2026     | Compile explicit and default lax interleave on named all groups.                         |
//                      | Charles Korthout | 0.166 | 10-12-2026     | Preserve original declarations in bounded closed all extensions.                        |
//                      | Charles Korthout | 0.167 | 10-12-2026     | Compile lax interleaved all extension over an unrestricted lax suffix.                  |
//                      | Charles Korthout | 0.168 | 10-12-2026     | Assess the named interleaved all extension under a singleton local owner.                |
//                      | Charles Korthout | 0.169 | 10-12-2026     | Compile a named closed all restriction of a lax interleaved all base.                   |
//                      | Charles Korthout | 0.170 | 10-12-2026     | Assess the named closed all restriction under a singleton local owner.                  |
//                      | Charles Korthout | 0.171 | 11-12-2026     | Compile bounded inline lax suffix sequences.                                             |
//                      | Charles Korthout | 0.172 | 12-12-2026     | Route a sole inline all group to bounded lax suffix compilation.                         |
//                      | Charles Korthout | 0.173 | 12-12-2026     | Compile a bounded inline restriction of a singleton date sequence.                       |
//                      | Charles Korthout | 0.174 | 12-12-2026     | Bind one date castability assertion to the inline restricted owner.                      |
//                      | Charles Korthout | 0.175 | 12-12-2026     | Apply finite singleton sequence bounds to the original local particle.                   |
//                      | Charles Korthout | 0.176 | 12-12-2026     | Bind implicit attributes on the bounded nested singleton owner.                         |
//                      | Charles Korthout | 0.177 | 12-12-2026     | Assess the required outer reference with shared leaf and node limits.                    |
//                      | Charles Korthout | 0.178 | 12-12-2026     | Route the qualified inner owner to bounded subtree assertions.                           |
//                      | Charles Korthout | 0.179 | 12-12-2026     | Preserve original uses in a bounded named sequence restriction.                          |
//                      | Charles Korthout | 0.180 | 12-12-2026     | Carry finite base and derived assertions into the named root plan.                       |
//                      | Charles Korthout | 0.181 | 12-12-2026     | Budget the unbounded anyType particle in a named sequence restriction.                 |
//                      | Charles Korthout | 0.182 | 12-12-2026     | Retain implicit attribute types on the finite temporal reference owners.              |
//                      | Charles Korthout | 0.183 | 12-12-2026     | Propagate inherited attributes through the finite temporal reference chain.              |
//                      | Charles Korthout | 0.184 | 13-12-2026     | Admit the original unbounded temporal reference under the sequence budget.               |
//                      | Charles Korthout | 0.185 | 13-12-2026     | Select bounded inline chapter types and the explicit error default.                      |
//                      | Charles Korthout | 0.186 | 13-12-2026     | Inherit the original ancestor attributes for finite chapter selection.                 |
//                      | Charles Korthout | 0.187 | 13-12-2026     | Share the chapter assessment budget across both original reference levels.               |
//                      | Charles Korthout | 0.188 | 13-12-2026     | Admit the local namespace token on named strict singleton wildcards.                   |
//                      | Charles Korthout | 0.189 | 13-12-2026     | Preserve the typed local prefix of the strict local wildcard sequence.                  |
//                      | Charles Korthout | 0.190 | 13-12-2026     | Dispatch a strict local wildcard to its original typed global declaration.             |
//                      | Charles Korthout | 0.191 | 13-12-2026     | Bind and compare the original lexical alternatives at strict wildcard overlap.           |
//                      | Charles Korthout | 0.192 | 13-12-2026     | Admit the original exact QName exclusion on named empty interleave.                      |
//                      | Charles Korthout | 0.193 | 13-12-2026     | Admit disjoint inline lax interleave around a required named empty child.                  |
//                      | Charles Korthout | 0.194 | 13-12-2026     | Give the available required singleton precedence over overlapping open content.          |
//                      | Charles Korthout | 0.195 | 13-12-2026     | Share bounded singleton lax suffix compilation with a finite named sequence owner.      |
//                      | Charles Korthout | 0.196 | 13-12-2026     | Allow skip processing on the finite named sequence suffix.                               |
//                      | Charles Korthout | 0.197 | 14-12-2026     | Preserve unbounded leading anyType on the qualified skip suffix base.                     |
//                      | Charles Korthout | 0.198 | 14-12-2026     | Bind the original narrowed sequence and strengthened suffix in a named restriction.     |
//                      | Charles Korthout | 0.199 | 14-12-2026     | Bind the descendant assertion to a finite nested string particle.                       |
//                      | Charles Korthout | 0.200 | 14-12-2026     | Bind finite descendant counts on an inline local sequence owner.                        |
//                      | Charles Korthout | 0.201 | 14-12-2026     | Compile a bounded descendant count introduced by a named extension.                    |
//                      | Charles Korthout | 0.202 | 14-12-2026     | Preserve original descendant assertions across an empty named extension.                |
//                      | Charles Korthout | 0.203 | 14-12-2026     | Bind optional named cycle edges without a cyclic compiled object graph.                 |
//                      | Charles Korthout | 0.204 | 14-12-2026     | Allow finite repeated cycle edges under one total traversal budget.                      |
//                      | Charles Korthout | 0.205 | 14-12-2026     | Preserve unbounded cycle edges under the existing total traversal budget.               |
//                      | Charles Korthout | 0.206 | 14-12-2026     | Admit distinct ordered recursive particles sharing the same named target.               |
//                      | Charles Korthout | 0.207 | 14-12-2026     | Bind ordered recursive edges to distinct original named target types.                   |
//                      | Charles Korthout | 0.208 | 14-12-2026     | Preserve assertion scope and base identity on recursive named extensions.              |
//                      | Charles Korthout | 0.209 | 14-12-2026     | Compile named skip interleave against the resolved sequence particles.                   |
//                      | Charles Korthout | 0.210 | 14-12-2026     | Bind finite local alternatives to mixed fallback and restricted simple content.          |
//                      | Charles Korthout | 0.211 | 14-12-2026     | Bind two integer constructor tests to repeated string-content uses and select per child. |
//                      | Charles Korthout | 0.212 | 15-12-2026     | Assess named mixed lax prefixes and repeated local alternatives over direct extensions.  |
//                      | Charles Korthout | 0.213 | 15-12-2026     | Budget unbounded inline records and optional temporal union sequences.                  |
//                      | Charles Korthout | 0.214 | 15-12-2026     | Bind isolated string self keys and compare repeated duration references by month count.  |
//                      | Charles Korthout | 0.215 | 15-12-2026     | Apply scoped XML defaults to mixed owners and redefining restrictions.                   |
//                      | Charles Korthout | 0.216 | 15-12-2026     | Assess bounded repeated choices on original child paths and limit total row values.      |
//                      | Charles Korthout | 0.217 | 15-12-2026     | Bind required ID groups and project partial recursive owners at subtree exit.            |
//                      | Charles Korthout | 0.218 | 15-12-2026     | Dispatch closed group choices on original child paths after content checks.              |
//                      | Charles Korthout | 0.219 | 15-12-2026     | Select local enumerations with paired float attribute constructors.                      |
//                      | Charles Korthout | 0.220 | 15-12-2026     | Retain repeated anyType children on a required global date attribute owner.              |
//                      | Charles Korthout | 0.221 | 15-12-2026     | Bind a recursive group to its owner and admit disjoint inline all interleave.            |
//                      | Charles Korthout | 0.222 | 15-12-2026     | Preserve suffix placement through sequence and all extensions and nested defaults.       |
//                      | Charles Korthout | 0.223 | 15-12-2026     | Assess required nested integer groups with independent suffixes and a shared value limit. |
//                      | Charles Korthout | 0.224 | 15-12-2026     | Select anonymous extensions on repeated records and bound their combined leaf count.     |
//                      | Charles Korthout | 0.225 | 15-12-2026     | Select named floating restrictions from exact string attribute values.                   |
//                      | Charles Korthout | 0.226 | 15-12-2026     | Compile concrete integer extensions with attribute alternatives and typed comparisons.   |
//                      | Charles Korthout | 0.227 | 15-12-2026     | Assess numeric record restrictions with bounded repeated parents and children.           |
//                      | Charles Korthout | 0.228 | 15-12-2026     | Assess a repeated string extension with a self key and local attribute references.       |
//                      | Charles Korthout | 0.229 | 15-12-2026     | Compile closed attribute rows and scoped choice sequences.                               |
//                      | Charles Korthout | 0.230 | 15-12-2026     | Share the integer and date sequence budget and prefer available particles to local skip. |
//                      | Charles Korthout | 0.231 | 15-12-2026     | Select explicit temporal defaults and bounded one-owner chapter alternatives.            |
//                      | Charles Korthout | 0.232 | 15-12-2026     | Bound repeated int content and select named simple-content types by a string use.        |
//                      | Charles Korthout | 0.233 | 15-12-2026     | Select mixed restrictions by attribute presence and bind ordered integer cast tests.     |
//                      | Charles Korthout | 0.234 | 15-12-2026     | Assess repeated anyType base sequences with restricted or extended lax suffixes.         |
//                      | Charles Korthout | 0.235 | 15-12-2026     | Validate empty mixed restrictions and derived integer all groups with a lax suffix.      |
//                      | Charles Korthout | 0.236 | 15-12-2026     | Bind local integer keys to qualified rows and bound unbounded row assessment.            |
//                      | Charles Korthout | 0.237 | 15-12-2026     | Assess repeated named string rows and retain private extension bases.                   |
//                      | Charles Korthout | 0.238 | 15-12-2026     | Allow closed restrictions and empty element-only restrictions of optional suffix bases. |
//                      | Charles Korthout | 0.239 | 15-12-2026     | Select temporal simple content on the actual global declaration.                        |
//                      | Charles Korthout | 0.240 | 16-12-2026     | Support inherited language selectors and explicit open-content exclusions.              |
//                      | Charles Korthout | 0.241 | 16-12-2026     | Extend lax interleaved all groups and combine complementary skip namespaces.            |
//                      | Charles Korthout | 0.242 | 16-12-2026     | Assess local and global repeated string-content rows within one key scope.              |
//                      | Charles Korthout | 0.243 | 16-12-2026     | Resolve paired key references in either order and enforce each particle maximum.        |
//                      | Charles Korthout | 0.244 | 16-12-2026     | Resolve same-type named row substitutions and assess the actual declaration.            |
//                      | Charles Korthout | 0.245 | 16-12-2026     | Share a bounded child budget across repeated identity rows.                             |
//                      | Charles Korthout | 0.246 | 16-12-2026     | Route a single global row with a nested attribute selector to string binding.           |
//                      | Charles Korthout | 0.247 | 16-12-2026     | Compile mixed string leaves and apply a single attribute extension on nested rows.      |
//                      | Charles Korthout | 0.248 | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      | Charles Korthout | 0.249 | 18-12-2026     | Support an optional singleton sequence on a named root type.                            |
//                      | Charles Korthout | 0.250 | 18-12-2026     | Compile local string self fields for both key and unique constraints.                    |
//                      | Charles Korthout | 0.251 | 18-12-2026     | Compile local attribute uniqueness while keeping nillable owners specific to keys.       |
//                      | Charles Korthout | 0.252 | 18-12-2026     | Apply qualified table limits to wildcard keys and existing unique constraints.           |
//                      | Charles Korthout | 0.253 | 19-12-2026     | Assess schema-specified fixed string values on bounded reference owners.                 |
//                      | Charles Korthout | 0.254 | 19-12-2026     | Dispatch the bound named all reference through the existing all compiler.                |
//                      | Charles Korthout | 0.255 | 19-12-2026     | Dispatch named choices and reserve terminal states using the reference maximum.          |
//                      | Charles Korthout | 0.256 | 19-12-2026     | Route nested typed groups through scalar choice validation.                              |
//                      | Charles Korthout | 0.257 | 19-12-2026     | Supply the omitted local fixed integer on bounded empty children.                        |
//                      | Charles Korthout | 0.258 | 19-12-2026     | Share the bounded duration sequence budget with day-time keys and direct pairs.          |
//                      | Charles Korthout | 0.259 | 19-12-2026     | Assess singleton root lax content and share typed choice declarations across owners.     |
//                      | Charles Korthout | 0.260 | 19-12-2026     | Bind sibling wildcards and enforce the required sequence tail.                          |
//                      | Charles Korthout | 0.261 | 19-12-2026     | Bind and assess repeated scalar key and reference particles.                            |
//                      | Charles Korthout | 0.262 | 19-12-2026     | Compile and attribute a required local lax tail after two integers.                     |
//                      | Charles Korthout | 0.263 | 20-12-2026     | Allow an even direct child count on the bounded inner series.                           |
//                      | Charles Korthout | 0.264 | 20-12-2026     | Select the decimal message restriction independently for each occurrence.               |
//                      | Charles Korthout | 0.265 | 20-12-2026     | Bind and select ordered restricted string alternatives on global references.            |
//                      | Charles Korthout | 0.266 | 20-12-2026     | Compile bounded inline choice alternatives with empty wildcard owners.                   |
//                      | Charles Korthout | 0.267 | 20-12-2026     | Compile and assess required singleton strict element wildcards.                          |
//                      | Charles Korthout | 0.268 | 20-12-2026     | Extend empty attribute owners and required string rows while retaining base identity.    |
//                      | Charles Korthout | 0.269 | 20-12-2026     | Assess repeated strict wildcard lists using the actual expanded child names.             |
//                      | Charles Korthout | 0.270 | 20-12-2026     | Apply paired occurrence budgets to qualified nested attribute references.                |
//                      | Charles Korthout | 0.271 | 20-12-2026     | Compile required string and mixed child rows with private redefinition bases.            |
//                      | Charles Korthout | 0.272 | 20-12-2026     | Bind local keys per particle and assess each occurrence in a separate scope.             |
//                      | Charles Korthout | 0.273 | 20-12-2026     | Bind one required attribute-only child through the nested choice evaluator.              |
//                      | Charles Korthout | 0.274 | 20-12-2026     | Bind omitted attribute types only within the selected complex choice and direct groups.  |
//                      | Charles Korthout | 0.275 | 20-12-2026     | Compile anonymous mixed roots with attribute uses and no element particles.             |
//                      | Charles Korthout | 0.276 | 21-12-2026     | Bind group-only choice children when the group references supplied foreign attributes.   |
//                      | Charles Korthout | 0.277 | 21-12-2026     | Supply one omitted fixed int on bounded nested anonymous empty owners.                   |
//                      | Charles Korthout | 0.278 | 21-12-2026     | Share bounded fixed integer admission with named owners.                                 |
//                      | Charles Korthout | 0.279 | 21-12-2026     | Preserve terminal choice bounds when binding named types.                                |
//                      | Charles Korthout | 0.280 | 21-12-2026     | Compare each child QName by expanded name under the repeated owner budget.               |
//                      | Charles Korthout | 0.281 | 21-12-2026     | Check strict ascending order across a repeated integer particle.                         |
//                      | Charles Korthout | 0.282 | 21-12-2026     | Bind count and adjacent numeric suffix assertions to their declarations.                 |
//                      | Charles Korthout | 0.283 | 21-12-2026     | Bind a finite attribute count to an optional local string use.                           |
//                      | Charles Korthout | 0.284 | 21-12-2026     | Bind optional string attributes on two named cycle targets.                              |
//                      | Charles Korthout | 0.285 | 21-12-2026     | Route a standalone mixed all group and reserve the root string value.                    |
//                      | Charles Korthout | 0.286 | 22-12-2026     | Apply zero-or-more mixed sequence bounds to a required local string child.               |
//                      | Charles Korthout | 0.287 | 22-12-2026     | Check both implicit anyType members against their individual base ranges.                |
//                      | Charles Korthout | 0.288 | 22-12-2026     | Assess tested error alternatives in order and preserve the declared fallback.            |
//                      | Charles Korthout | 0.289 | 22-12-2026     | Compile and register a required child for the inline chapter default.                    |
//                      | Charles Korthout | 0.290 | 22-12-2026     | Admit a single tested branch on the floating simple-content profile.                     |
//                      | Charles Korthout | 0.291 | 22-12-2026     | Compile anonymous string and integer restrictions in mixed alternative tables.           |
//                      | Charles Korthout | 0.292 | 22-12-2026     | Compile anonymous mixed restriction branches with a distinct inline default.             |
//                      | Charles Korthout | 0.293 | 22-12-2026     | Honor required wildcard prefixes before selecting mixed extension particles.             |
//                      | Charles Korthout | 0.294 | 23-12-2026     | Preserve inherited declarations and qualified leaf namespaces in imported extensions.    |
//                      | Charles Korthout | 0.295 | 23-12-2026     | Compile fixed Boolean content on named global declarations beside anyType roots.         |
//                      | Charles Korthout | 0.296 | 23-12-2026     | Assess repeated local anySimpleType children with explicit string uniqueness.            |
//                      | Charles Korthout | 0.297 | 23-12-2026     | Bind an anonymous extension to its named base and one required group leaf.               |
//                      | Charles Korthout | 0.298 | 24-12-2026     | Admit one direct xs:int member of a bare implicit anyType head in a qualified sequence.  |
//                      | Charles Korthout | 0.299 | 24-12-2026     | Bind inherited anyType members to a bounded repeated global reference.                   |
//                      | Charles Korthout | 0.300 | 24-12-2026     | Admit bounded named lax sequences and empty restrictions.                                |
//                      | Charles Korthout | 0.301 | 24-12-2026     | Retain the sequence branch when binding a named choice.                                  |
//                      | Charles Korthout | 0.302 | 25-12-2026     | Resolve a required string child extension over inherited numeric attributes.             |
//                      | Charles Korthout | 0.303 | 25-12-2026     | Bind a fixed numeric extension type under a finite sequence wrapper.                     |
//                      | Charles Korthout | 0.304 | 25-12-2026     | Admit unbounded fixed numeric items within the existing sequence budget.                 |
//                      | Charles Korthout | 0.305 | 25-12-2026     | Select short or long numeric item types independently by attribute presence.             |
//                      | Charles Korthout | 0.306 | 25-12-2026     | Budget the longest nested sequence choice and assess it at its original path.            |
//                      | Charles Korthout | 0.307 | 25-12-2026     | Allow numeric item alternatives in one direct order and reserve four outer values.       |
//                      | Charles Korthout | 0.308 | 25-12-2026     | Bind one required buyer before the item order and reserve its longest branch.            |
//                      | Charles Korthout | 0.309 | 25-12-2026     | Bind required billing and shipping sequences in orders with both alternatives.           |
//                      | Charles Korthout | 0.310 | 25-12-2026     | Bind the empty named base of an eight-field order extension.                             |
//                      | Charles Korthout | 0.311 | 25-12-2026     | Preserve and evaluate a single address assertion inherited by an order.                  |
//                      | Charles Korthout | 0.312 | 25-12-2026     | Bind inherited price sums and compare exact tax and bill values.                         |
//                      | Charles Korthout | 0.313 | 26-12-2026     | Validate strict choice membership and budget shared fixed attribute uses.                |
//                      | Charles Korthout | 0.314 | 26-12-2026     | Assess bounded repeating root groups using the original global declaration.              |
//                      | Charles Korthout | 0.315 | 26-12-2026     | Bind recursive local choices with int leaves and shared depth and element limits.        |
//                      | Charles Korthout | 0.316 | 26-12-2026     | Allow 18 elements in recursive int choices while preserving four levels.                 |
//                      | Charles Korthout | 0.317 | 26-12-2026     | Support explicit four-step paths while retaining the default three-step limit.           |
using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Bosak.XPath.Core.Xdm;

namespace Bosak.Schema;

internal sealed partial class NativeDecimalSchema
{
    private const int ScalarSequenceOccurrenceLimit = 16;
    private static readonly Regex InheritedAttributeEquality = new(
        """\A[ \t\r\n]*@(?<name>[A-Za-z_][A-Za-z0-9._-]*)[ \t\r\n]*=[ \t\r\n]*(?:'(?<value>[^'"]*)'|"(?<value>[^'"]*)")[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private sealed record InheritedScalarAlternative(XName Attribute, string Value, NativeType Type);
    private InheritedScalarAlternative? inheritedScalarAlternative;
    private ImmutableArray<InheritedScalarAlternative> temporalAlternatives = [];
    private bool temporalReferenceOwner;
    private sealed record TemporalContentAlternative(string Value, NativeDecimalSchema Plan);
    private ImmutableArray<TemporalContentAlternative> temporalContent = [];
    internal IEnumerable<NativeDecimalSchema> TemporalContentPlans => temporalContent.Select(branch => branch.Plan);

    private static bool HasTemporalContentTable(XElement element) =>
        element.Attribute("type") is null && element.Elements(Xs + "alternative").Any(choice =>
            choice.Attribute("test") is { Value.Length: <= 1024 } test &&
            InheritedAttributeEquality.Match(test.Value) is { Success: true } match &&
            match.Groups["name"].Value == "type" && match.Groups["value"].Value is "date" or "dateTime" or "time" &&
            (choice.Attribute("type") is not null ||
             choice.Element(Xs + "complexType")?.Element(Xs + "simpleContent") is not null));
    private ImmutableArray<(string Value, NativeDecimalSchema Plan)> chapterAlternatives = [];
    private XName? chapterSelector;
    private bool chapterReferenceOwner;
    private bool implicitChapterDefault;
    private NativeDecimalSchema? chapterDefault;
    internal IEnumerable<NativeDecimalSchema> ChapterAlternativePlans
    {
        get
        {
            foreach (var branch in chapterAlternatives) yield return branch.Plan;
            if (chapterDefault is not null) yield return chapterDefault;
        }
    }

    private static string NumericOperandPattern(string side)
    {
        const string space = @"[ \t\r\n]";
        var attribute = $"@(?<{side}>{AssertionLocalName})";
        var type = $"(?<{side}Type>{AssertionLocalName}:";
        var constructor = type + @"(?:int|float))" + space + @"*\(" + space + "*" + attribute + space + @"*\)";
        var cast = attribute + space + "+cast" + space + "+as" + space + "+" + type + "int)";
        return "(?:" + constructor + "|" + cast + ")";
    }

    private static readonly Lazy<Regex> NumericConstructorTest = new(static () => new Regex(
        @"\A[ \t\r\n]*" + NumericOperandPattern("left") + @"[ \t\r\n]*(?<operator>[>=])[ \t\r\n]*" +
        NumericOperandPattern("right") + @"[ \t\r\n]*\z", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private bool numericItemSelection;
    private sealed record OrderAmounts(XName Price, bool Tax, bool Bill);
    private OrderAmounts? orderAmounts;
    private bool presenceAlternatives;
    private bool repeatedAnySequence;

    private static NativeDecimalSchema? SelectPresenceAlternative(XElement element, NativeDeclaration declaration)
    {
        Require(element.Attribute(Xsi + "type") is null, "Instance type overrides on presence alternatives are excluded.",
            NativeDecimalUnsupportedReason.ValueType);
        var branches = declaration.LocalTypeAlternatives;
        var first = element.Attribute(branches[0].Value) is not null;
        var second = element.Attribute(branches[1].Value) is not null;
        // The conjunction and the implicit default both select the declared mixed type.
        return first == second ? null : branches[first ? 0 : 1].Plan;
    }

    private NumericConstructorTable? numericConstructorTable;
    private sealed record NumericConstructorTable(XName Left, XName Right, NativeDecimalSchema Greater,
        NativeDecimalSchema Equal, bool UseFloat, int MaxCharacters)
    {
        internal NativeDecimalSchema? Select(XElement element)
        {
            Require(element.Attribute(Xsi + "type") is null, "Instance type overrides on constructor alternatives are excluded.",
                NativeDecimalUnsupportedReason.ValueType);
            // Both tests use the same operands. Missing values and dynamic cast errors make both false.
            if (UseFloat)
            {
                if (element.Attribute(Left) is not { } x || element.Attribute(Right) is not { } y) return null;
                try
                {
                    var a = NativeFloatingValue.Parse(x.Value, NativeFloatingKind.Float, MaxCharacters).Number;
                    var b = NativeFloatingValue.Parse(y.Value, NativeFloatingKind.Float, MaxCharacters).Number;
                    // XPath equality is false for NaN, including when both operands are NaN.
                    return a > b ? Greater : a == b ? Equal : null;
                }
                catch (NativeProfileException error) when (error.Outcome == NativeOutcome.Invalid)
                {
                    return null;
                }
            }
            if (!TryInt(element.Attribute(Left), out var left) || !TryInt(element.Attribute(Right), out var right))
                return null;
            return left > right ? Greater : left == right ? Equal : null;
        }

        private static bool TryInt(XAttribute? attribute, out int value) =>
            int.TryParse((attribute?.Value).AsSpan().Trim(" \t\r\n"),
                NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
    }

    private static NativeDecimalSchema? SelectLexicalAlternative(XElement element, NativeDeclaration declaration, XName? selector = null)
    {
        if (declaration.LocalTypeAlternatives.IsEmpty) return null;
        Require(element.Attribute(Xsi + "type") is null, "Instance type overrides on lexical alternatives are outside the profile.",
            NativeDecimalUnsupportedReason.ValueType);
        var value = (string?)element.Attribute(selector ?? "type");
        var selected = declaration.LocalTypeAlternatives.FirstOrDefault(branch => branch.Value == value);
        Check(selected is not { Plan: null }, "The lexical type alternative selects xs:error.");
        return selected?.Plan;
    }

    private static bool HasFollowingParticle(ImmutableArray<NativeDeclaration> children, int position, XName name)
    {
        for (var i = position + 1; i < children.Length; i++)
        {
            if (children[i].ExpandedName == name) return true;
            if (children[i].MinOccurs != 0) break;
        }
        return false;
    }

    private NativeDecimalSchema SelectChapterAlternative(XElement element, ImmutableDictionary<XName, string>? inheritedAttributes)
    {
        Require(element.Attribute(Xsi + "type") is null, "Chapter instance type override is outside the profile.",
            NativeDecimalUnsupportedReason.ValueType);
        var value = (string?)element.Attribute(chapterSelector!) ?? inheritedAttributes?.GetValueOrDefault(chapterSelector!);
        var selected = chapterAlternatives.FirstOrDefault(branch => branch.Value == value).Plan ?? chapterDefault;
        if (selected is not null)
        {
            Check(!selected.AttributeUses.IsEmpty || element.Attribute(chapterSelector!) is null,
                "The selected chapter type does not declare the selector attribute.");
            return selected;
        }
        Check(implicitChapterDefault, "The chapter type alternative selects xs:error.");
        return this;
    }
    private static readonly Regex InheritedBooleanCast = new(
        """\A[ \t\r\n]*@(?<name>[A-Za-z_][A-Za-z0-9._-]*)[ \t\r\n]+cast[ \t\r\n]+as[ \t\r\n]+(?<prefix>[A-Za-z_][A-Za-z0-9._-]*):boolean[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private sealed record InheritedComplexAlternative(XName Attribute, NativeDecimalSchema Plan);
    private InheritedComplexAlternative? inheritedComplexAlternative;
    private InheritedComplexAlternative? globalBooleanAlternative;
    private bool rootIntegerUnique;
    private (NativeDeclaration Integer, NativeDeclaration? Text)? rootAttributeUnique;
    private (int IntegerOffset, int? TextOffset, NativeDeclaration? Attribute)? rootKey;
    private NativeDeclaration? schemaDefaultIntegerKey;
    private NativeDeclaration? localIntegerContentUnique;
    private sealed record SharedRootKey(XName Name, NativeDeclaration Owner, int FieldOffset, NativeDeclaration? Attribute);
    private ImmutableArray<SharedRootKey> sharedRootKeys = [];
    private sealed record SharedRootKeyReference(NativeDeclaration Owner, int FieldOffset, int KeyIndex);
    private ImmutableArray<SharedRootKeyReference> sharedRootKeyReferences = [];
    private bool optionalMixedSequence;
    private XName? selfIdentityConstraint;
    private bool pairedChildFields;
    private bool HasRootIdentityConstraint =>
        attributeRowKey is not null || integerTableKey is not null || durationReferences || selfIdentityConstraint is not null || nestedLaxIdentity is not null || rootIntegerUnique || rootAttributeUnique is not null || rootKey is not null || schemaDefaultIntegerKey is not null || localIntegerContentUnique is not null || scalarChoiceUnionKey || scalarPair?.Key is not null || !sharedRootKeys.IsEmpty || rootStringIdentity is not null || rootStringTuple is not null || typedSelfUnique || localStringUnique;

    private void AssessSharedRootKeys(ImmutableArray<NativeElementState>.Builder elements,
        ImmutableArray<NativeElementState>.Builder attributes, CancellationToken token)
    {
        var referencedValues = sharedRootKeyReferences.IsEmpty ? null : new HashSet<BigInteger>?[sharedRootKeys.Length];
        for (var keyIndex = 0; keyIndex < sharedRootKeys.Length; keyIndex++)
        {
            var key = sharedRootKeys[keyIndex];
            BigInteger?[]? attributeValues = null;
            if (key.Attribute is { } declaration)
            {
                attributeValues = new BigInteger?[elements.Count];
                foreach (var attribute in attributes)
                {
                    token.ThrowIfCancellationRequested();
                    if (ReferenceEquals(attribute.Declaration, declaration))
                        attributeValues[attribute.OwnerElementIndex] = attribute.IntegerValue;
                }
            }

            var values = new HashSet<BigInteger>();
            for (var index = 1; index < elements.Count; index++)
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(elements[index].Declaration, key.Owner)) continue;
                var value = attributeValues is null ? elements[index + key.FieldOffset].IntegerValue : attributeValues[index];
                Check(value.HasValue, "Key requires every selected field.");
                Check(values.Add(value!.Value), "Key constraint has a duplicate value.");
            }
            if (referencedValues is not null) referencedValues[keyIndex] = values;
        }

        foreach (var reference in sharedRootKeyReferences)
        {
            var targetValues = referencedValues![reference.KeyIndex]!;
            for (var index = 1; index < elements.Count; index++)
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(elements[index].Declaration, reference.Owner)) continue;
                if (elements[index + reference.FieldOffset].IntegerValue is { } value)
                    Check(targetValues.Contains(value), "Key reference has no matching key value.");
            }
        }
    }

    private void AssessRootKey(ImmutableArray<NativeElementState>.Builder elements,
        ImmutableArray<NativeElementState>.Builder attributes, CancellationToken cancellationToken)
    {
        if (integerTableKey is { } table) table.Assess(elements, attributes, cancellationToken);
        if ((schemaDefaultIntegerKey ?? localIntegerContentUnique) is { } keyDeclaration)
        {
            var integers = new HashSet<BigInteger>();
            foreach (var element in elements)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!ReferenceEquals(element.Declaration, keyDeclaration)) continue;
                Check(element.IntegerValue.HasValue, "Key requires every selected field.");
                Check(integers.Add(element.IntegerValue.GetValueOrDefault()), "Key constraint has a duplicate value tuple.");
            }
        }

        if (rootKey is not { } fields) return;
        BigInteger?[]? attributeValues = null;
        if (fields.Attribute is { } declaration)
        {
            attributeValues = new BigInteger?[elements.Count];
            foreach (var attribute in attributes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (ReferenceEquals(attribute.Declaration, declaration))
                    attributeValues[attribute.OwnerElementIndex] = attribute.IntegerValue;
            }
        }
        var values = new HashSet<(BigInteger Integer, string? Text, BigInteger? Attribute)>();
        // Each selected owner contributes its own state followed by two required scalar child states.
        for (var index = 1; index < elements.Count; index += 3)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var integer = elements[index + fields.IntegerOffset].IntegerValue;
            var text = fields.TextOffset is { } offset ? elements[index + offset].StringValue : null;
            var attribute = attributeValues?[index];
            Check(integer.HasValue && (fields.TextOffset is null || text is not null) &&
                (fields.Attribute is null || attribute.HasValue), "Key requires every selected field.");
            Check(values.Add((integer!.Value, text, attribute)), "Key constraint has a duplicate value tuple.");
        }
    }

    private void AssessRootAttributeUnique(ImmutableArray<NativeElementState>.Builder elements,
        ImmutableArray<NativeElementState>.Builder attributes, CancellationToken cancellationToken)
    {
        if (rootAttributeUnique is not { } fields) return;
        var owners = new (BigInteger? Integer, string? Text)[elements.Count];
        foreach (var attribute in attributes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ref var owner = ref owners[attribute.OwnerElementIndex];
            if (ReferenceEquals(attribute.Declaration, fields.Integer))
                owner.Integer = attribute.IntegerValue;
            else if (ReferenceEquals(attribute.Declaration, fields.Text))
                owner.Text = attribute.StringValue;
        }
        var values = new HashSet<(BigInteger Attribute, BigInteger? Self, string? Text)>();
        for (var index = 1; index < owners.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var owner = owners[index];
            var self = fields.Text is null ? elements[index].IntegerValue : null;
            if (owner.Integer is { } integer && (self.HasValue || owner.Text is not null))
                Check(values.Add((integer, self, owner.Text)), "Unique constraint has a duplicate field tuple.");
        }
    }
    internal NativeDecimalSchema? GlobalBooleanAlternativePlan => globalBooleanAlternative?.Plan;

    private NativeDecimalSchema? SelectGlobalBooleanAlternative(XElement element)
    {
        if (globalBooleanAlternative is not { } alternative) return null;
        Require(element.Attribute(Xsi + "type") is null,
            "Instance type overrides on global alternatives are outside the profile.", NativeDecimalUnsupportedReason.ValueType);
        return element.Attribute(alternative.Attribute) is { } attribute && Collapse(attribute.Value) is "true" or "1"
            ? alternative.Plan
            : null;
    }
    internal NativeType? InheritedComplexAlternativeType => inheritedComplexAlternative?.Plan.Root.Type;
    private static readonly Regex IntegerParityExpression = new(
        """\A[ \t\r\n]*(?<name>[A-Za-z_][A-Za-z0-9._-]*)[ \t\r\n]+mod[ \t\r\n]+2[ \t\r\n]*=[ \t\r\n]*0[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private bool assertEvenIntegerChild;
    private bool assertAscendingIntegers;
    private static readonly Lazy<Regex> AscendingIntegerPattern = new(static () => new Regex(
        @"\Aevery \$(?<var>[A-Za-z_][A-Za-z0-9._-]*) in (?<child>[A-Za-z_][A-Za-z0-9._-]*)" +
        @"\[position\(\) lt last\(\)\] satisfies \(\$(?<left>[A-Za-z_][A-Za-z0-9._-]*) lt " +
        @"\$(?<right>[A-Za-z_][A-Za-z0-9._-]*)/following-sibling::(?<next>[A-Za-z_][A-Za-z0-9._-]*)\[1\]\)\z",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private static Match? AscendingIntegerMatch(XElement assertion) =>
        assertion.Attribute("test") is { Value.Length: <= 512 } test &&
        AscendingIntegerPattern.Value.Match(Collapse(test.Value)) is { Success: true } match ? match : null;

    private bool suffixItem;
    private bool orderedSuffixes;

    private static bool IsSuffixExtension(XElement schema, XElement type, XElement use)
    {
        if (use.Name != Xs + "attribute" || use.Attribute("type") is null || use.Attribute("ref") is not null ||
            schema.Attribute("defaultAttributes") is not null || Elements(schema).Count != 4 ||
            schema.Elements(Xs + "element").ToArray() is not [var owner] ||
            owner.Element(Xs + "complexType") is not { } body ||
            body.Elements(Xs + "assert").Count() != 2 ||
            body.Element(Xs + "sequence")?.Elements().ToArray() is not [var particle] ||
            particle.Attribute("type") is null || ResolveTypeName(particle) != XName.Get(Name(type)))
            return false;
        var name = ResolveTypeName(use);
        return schema.Elements(Xs + "simpleType").Any(t => name == XName.Get(Name(t)) &&
            t.Element(Xs + "restriction") is { } restriction && restriction.Attribute("base") is not null &&
            ResolveTypeName(restriction, "base") == Xs + "string" &&
            Elements(restriction) is [var pattern, var length] && pattern.Name == Xs + "pattern" &&
            (string?)pattern.Attribute("value") == "val[1-9][0-9]*" && length.Name == Xs + "maxLength" &&
            (string?)length.Attribute("value") == "20");
    }

    private static bool MatchesSuffixAssertions(XElement count, XElement order, string child, string total, string label)
    {
        Attributes(count, "test");
        Attributes(order, "test");
        if (Elements(count).Count != 0 || Elements(order).Count != 0 ||
            count.Attribute("test") is not { Value.Length: <= 512 } first ||
            Collapse(first.Value) != $"@{total} eq count(./{child})" ||
            order.Attribute("test") is not { Value.Length: <= 512 } second)
            return false;
        var expression = Collapse(second.Value);
        if (expression.Split(' ') is not ["every", var variable, ..] ||
            !Regex.IsMatch(variable, @"^\$[A-Za-z_][A-Za-z0-9._-]*$", RegexOptions.CultureInvariant))
            return false;
        var path = $"/@{label}/substring-after(.,'val')";
        return expression == $"every {variable} in {child}[position() lt last()] satisfies " +
            $"number({variable}{path}) lt number({variable}/following-sibling::{child}[1]{path})";
    }

    private bool canExtendIntegerSequence;
    private bool directProductExtension;
    private int? extendedComplexCapacity;
    private bool boundedStringTable;
    private bool allowsMultipleIdDefaults;
    private bool sharedSequenceBudget;
    private bool integerDateSeries;

    private static bool IsIntegerDateSeries(XElement sequence) =>
        sequence.Name == Xs + "sequence" && Elements(sequence) is [var first, var second] &&
        IsSeriesParticle(first, "integer", 1) && IsSeriesParticle(second, "date", 0);

    private static bool IsSeriesParticle(XElement item, string type, int minimum) =>
        item.Name == Xs + "element" && item.Attribute("name") is not null &&
        item.Attribute("type") is not null && item.Attribute("maxOccurs") is not null &&
        item.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type" ||
            a.Name == "minOccurs" || a.Name == "maxOccurs") && Elements(item).Count == 0 &&
        ResolveTypeName(item) == Xs + type && Occurs(item, "minOccurs", 1) == minimum;
    private bool boundedDeepSequence;
    private (NativeDeclaration Selector, NativeDeclaration Field)? boundedOuterKey;
    private (NativeDeclaration Owner, NativeDeclaration Field)? boundedNestedKeyReference;

    private void AssessBoundedNestedKeyReference(ImmutableArray<NativeElementState>.Builder elements)
    {
        if (boundedNestedKeyReference is not { } reference ||
            !elements.Any(state => ReferenceEquals(state.Declaration, reference.Owner)))
            return;

        var field = elements.FirstOrDefault(state => ReferenceEquals(state.Declaration, reference.Field));
        if (field is null) return;
        Check(!field.GoverningType.IsComplex, "The nested reference requires a field with a simple governing type.");
        Check(field.StringValue is null, "The nested reference has no matching key in its subtree.");
    }

    private void AssessBoundedOuterKey(ImmutableArray<NativeElementState>.Builder elements)
    {
        if (boundedOuterKey is not { } key || !elements.Any(state => ReferenceEquals(state.Declaration, key.Selector)))
            return;

        var field = elements.FirstOrDefault(state => ReferenceEquals(state.Declaration, key.Field));
        Check(field is not null && !field.GoverningType.IsComplex && field.StringValue is not null,
            "The outer key requires a field with a simple governing type and a schema value.");
    }
    private static readonly Regex InheritedIntegerComparison = new(
        """\A[ \t\r\n]*@(?<name>[A-Za-z_][A-Za-z0-9._-]*)[ \t\r\n]*(?<operator><=|>)[ \t\r\n]*10[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private sealed record InheritedIntegerAlternatives(XName Attribute, NativeType String, NativeType Integer);
    private InheritedIntegerAlternatives? inheritedIntegerAlternatives;

    private static bool HasSimpleContentChoices(XElement item) =>
        item.Attribute("type") is not null && ResolveTypeName(item) == Xs + "anyType" &&
        Elements(item) is [_, _, _, var last] && last.Name == Xs + "alternative" &&
        last.Attribute("type") is not null && ResolveTypeName(last) == Xs + "error";

    private static bool HasExtendedSequenceMaximum(XElement element)
    {
        var maximum = (string?)element.Attribute("maxOccurs");
        return maximum == "unbounded" ||
            int.TryParse(maximum, NumberStyles.None, CultureInfo.InvariantCulture, out var value) &&
            value > ScalarSequenceOccurrenceLimit;
    }

    private static bool IsRepeatedChoice(XElement choice) =>
        choice.Attribute("maxOccurs") is { } maximum &&
        (Collapse(maximum.Value) == "unbounded" ||
         int.TryParse(Collapse(maximum.Value), out var count) && count > 1);

    private static int SequenceMaximum(XElement element, bool allowExtended) =>
        allowExtended && (string?)element.Attribute("maxOccurs") == "unbounded"
            ? int.MaxValue : Occurs(element, "maxOccurs", 1);

    internal bool NestedProfile { get; private set; }
    private bool inlineDateRestriction { get; init; }
    private bool boundedSingletonSequence { get; init; }
    private bool boundedInnerOwner { get; init; }
    private bool boundedInnerSeries { get; init; }

    private static XElement? NamedSequenceRestriction(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        type.Element(Xs + "complexContent")?.Element(Xs + "restriction") is { } restriction &&
        restriction.Element(Xs + "sequence") is not null ? restriction : null;

    private static XElement? NamedAllRestriction(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        Elements(type) is [var content] && content.Name == Xs + "complexContent" &&
        Elements(content) is [var restriction] && restriction.Name == Xs + "restriction" &&
        (Elements(restriction) is [var all] && all.Name == Xs + "all" ||
         Elements(restriction) is [var open, var restricted] && open.Name == Xs + "openContent" &&
            restricted.Name == Xs + "all" && Collapse((string?)open.Attribute("mode") ?? "") == "suffix")
            ? restriction : null;

    private static XElement? NamedAllExtension(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        Elements(type) is [var content] && content.Name == Xs + "complexContent" &&
        Elements(content) is [var extension] && extension.Name == Xs + "extension" &&
        (Elements(extension) is [var all] && all.Name == Xs + "all" ||
         Elements(extension) is [var open, var appended] && open.Name == Xs + "openContent" &&
            appended.Name == Xs + "all" && Collapse((string?)open.Attribute("mode") ?? "") is "interleave" or "suffix")
            ? extension : null;

    private static XElement? NamedProhibitedAttributeRestriction(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        Elements(type) is [var content] && content.Name == Xs + "complexContent" &&
        Elements(content) is [var restriction] && restriction.Name == Xs + "restriction" &&
        Elements(restriction) is [var attribute] && attribute.Name == Xs + "attribute" &&
        Collapse((string?)attribute.Attribute("use") ?? "") == "prohibited" ? attribute : null;

    private static XElement? FindSelfIdentityConstraint(XElement element) =>
        element.Attribute("type") is null && Elements(element) is [var constraint] &&
        (constraint.Name == Xs + "key" || constraint.Name == Xs + "unique") ? constraint : null;

    private static bool IsRepeatedNamedRow(XElement particle) =>
        particle.Name == Xs + "element" && particle.Attribute("name") is not null &&
        particle.Attribute("type") is not null && Collapse((string?)particle.Attribute("maxOccurs") ?? "") == "unbounded" &&
        Elements(particle).Count == 0 && particle.Attributes().All(a =>
            a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type" || a.Name == "maxOccurs");

    private static bool IsBareStringLeaf(XElement leaf, bool optional) =>
        leaf.Name == Xs + "element" && leaf.Attribute("name") is not null && leaf.Attribute("type") is not null &&
        Elements(leaf).Count == 0 && leaf.Attributes().All(a => a.IsNamespaceDeclaration ||
            a.Name == "name" || a.Name == "type" || optional && a.Name == "minOccurs") &&
        (!optional || Collapse((string?)leaf.Attribute("minOccurs") ?? "") == "0") &&
        ResolveTypeName(leaf) == Xs + "string";

    private static XElement? OptionalStringBase(XElement type) =>
        type.Name == Xs + "complexType" && type.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
        Elements(type) is [var sequence] && sequence.Name == Xs + "sequence" &&
        sequence.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(sequence) is [var leaf] &&
        IsBareStringLeaf(leaf, true) ? leaf : null;

    private static XElement? RequiredStringBase(XElement type) =>
        type.Name == Xs + "complexType" && type.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
        Elements(type) is [var sequence] && sequence.Name == Xs + "sequence" &&
        sequence.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(sequence) is [var leaf] &&
        IsBareStringLeaf(leaf, false) ? leaf : null;

    private static bool IsMixedAttributeLeaf(XElement leaf) =>
        leaf.Name == Xs + "element" && leaf.Attribute("name") is not null &&
        leaf.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
        Elements(leaf) is [var type] && type.Name == Xs + "complexType" && ReadMixedContent(type) &&
        type.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "mixed") &&
        Elements(type) is [var use] && use.Name == Xs + "attribute" && use.Attribute("name") is not null &&
        use.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type") &&
        use.Attribute("type") is not null && ResolveTypeName(use) == Xs + "string";

    private static XElement? MixedRowExtension(XElement type) =>
        type.Name == Xs + "complexType" && type.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
        Elements(type) is [var content] && content.Name == Xs + "complexContent" &&
        content.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(content) is [var extension] &&
        extension.Name == Xs + "extension" && extension.Attribute("base") is not null &&
        Elements(extension) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var leaf] && IsMixedAttributeLeaf(leaf) ? extension : null;

    private static XElement? StringRowExtension(XElement type) =>
        type.Name == Xs + "complexType" && type.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
        Elements(type) is [var content] && content.Name == Xs + "complexContent" &&
        content.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(content) is [var extension] &&
        extension.Name == Xs + "extension" && extension.Attribute("base") is not null &&
        Elements(extension) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var leaf] && IsBareStringLeaf(leaf, false) ? extension : null;

    private static XElement? EmptyGroupExtension(XElement type) =>
        type.Name == Xs + "complexType" && type.Attribute("name") is not null &&
        Elements(type) is [var content] && content.Name == Xs + "complexContent" &&
        Elements(content) is [var extension] && extension.Name == Xs + "extension" &&
        extension.Attribute("base") is not null && Elements(extension) is [var group] &&
        group.Name == Xs + "attributeGroup" ? extension : null;

    private static bool AdmitsStringRow(NativeDecimalSchema row) =>
        row.Root.Type is { Name: not null, NamespaceUri: "", MixedContent: false, IsComplexRestriction: false } &&
        row.AttributeUses.IsEmpty && row.AttributeWildcard is null && row.Interleave is null && row.StrictSuffix is null &&
        row.OptionalElementWildcard is null && row.AllMinimum is null && row.ChoiceMinimum is null &&
        row.structuralAssertions.IsEmpty && !row.assertEvenIntegerChild &&
        row.Children is [{ MinOccurs: 1 }] or [{ MinOccurs: 0 }, { MinOccurs: 1 }] &&
        row.Children.All(c => c is { NamespaceUri: "", MaxOccurs: 1, Container: null, IsNillable: false,
            ValueConstraint: null, Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } &&
            ReferenceEquals(c, c.CanonicalDeclaration) && c.SubstitutionMembers.IsEmpty && c.LocalTypeAlternatives.IsEmpty);

    private static bool IsUnboundedGlobalReference(XElement particle) =>
        particle.Name == Xs + "element" && particle.Attribute("ref") is not null &&
        Collapse((string?)particle.Attribute("maxOccurs") ?? "") == "unbounded";

    private static bool IsUnboundedTableAndKey(XElement[] particles) =>
        particles is [var table, var key] && IsUnboundedGlobalReference(table) &&
        key.Name == Xs + "element" && key.Attribute("ref") is null && key.Attribute("type") is not null &&
        Collapse((string?)key.Attribute("maxOccurs") ?? "") == "unbounded";

    private static bool HasScalarSelfKeySequence(XElement complex) =>
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        (IsUnboundedTableAndKey(sequence.Elements().ToArray()) ||
         Elements(sequence) is [var table, var key] && table.Name == Xs + "element" && table.Attribute("ref") is not null &&
         key.Name == Xs + "element" && key.Attribute("ref") is null && key.Attribute("type") is not null &&
         ResolveTypeName(key) == Xs + "string" && complex.Parent?.Element(Xs + "key") is { } constraint &&
         Elements(constraint) is [_, var field] && IsRootSelfField(field));

    private static bool IsPairedIdentitySequence(XElement complex) =>
        complex.Name == Xs + "complexType" && Elements(complex) is [var sequence] &&
        sequence.Name == Xs + "sequence" && Elements(sequence) is [var first, var second] &&
        (first.Name == Xs + "element" && first.Attribute("ref") is not null &&
            second.Name == Xs + "element" && second.Attribute("ref") is not null ||
         IsRepeatedNamedRow(first) && IsUnboundedGlobalReference(second));

    private static XElement[] RootIdentityConstraints(XElement element)
    {
        if (element.Name != Xs + "element" || element.Attribute("type") is not null) return [];
        return element.Elements().Take(7).ToArray() switch
        {
            [var complex, var constraint] when complex.Name == Xs + "complexType" &&
                (constraint.Name == Xs + "unique" || constraint.Name == Xs + "key") => [constraint],
            [var complex, var first, var second] when complex.Name == Xs + "complexType" &&
                Elements(complex) is [var tableSequence] && tableSequence.Name == Xs + "sequence" &&
                Elements(tableSequence) is [var table] && (IsUnboundedGlobalReference(table) ||
                    table.Name == Xs + "element" && table.Attribute("ref") is not null && IsNestedAttributeReference(first) ||
                    IsAttributeRowSequence(complex) || StringAttributeParticle(complex) is not null) &&
                first.Name == Xs + "keyref" && second.Name == Xs + "key" => [second, first],
            [var complex, var first, var second] when complex.Name == Xs + "complexType" &&
                Elements(complex) is [var tableSequence] && tableSequence.Name == Xs + "sequence" &&
                Elements(tableSequence) is [var table] && (IsUnboundedGlobalReference(table) ||
                    table.Name == Xs + "element" && table.Attribute("ref") is not null && IsNestedAttributeReference(second) ||
                    IsAttributeRowSequence(complex) || StringAttributeParticle(complex) is not null) &&
                first.Name == Xs + "key" && second.Name == Xs + "keyref" => [first, second],
            [var complex, var key, var reference] when complex.Name == Xs + "complexType" &&
                key.Name == Xs + "key" && reference.Name == Xs + "keyref" &&
                (IsScalarPair(complex) || HasScalarSelfKeySequence(complex) || RepeatedStringContent(complex) is not null || IsNestedLaxIdentityOwner(complex) || IsDurationPair(complex)) =>
                    [key, reference],
            [var complex, var target, var reference] when reference.Name == Xs + "keyref" &&
                (target.Name == Xs + "key" || target.Name == Xs + "unique") &&
                IsPairedIdentitySequence(complex) => [target, reference],
            [var complex, var reference, var target] when reference.Name == Xs + "keyref" &&
                (target.Name == Xs + "key" || target.Name == Xs + "unique") &&
                IsPairedIdentitySequence(complex) => [target, reference],
            [var complex, var first, var second] when complex.Name == Xs + "complexType" &&
                first.Name == Xs + "key" && second.Name == Xs + "key" => [first, second],
            [var complex, var first, var second, var reference] when complex.Name == Xs + "complexType" &&
                first.Name == Xs + "key" && second.Name == Xs + "key" &&
                (reference.Name == Xs + "keyref" || reference.Name == Xs + "key") =>
                    [first, second, reference],
            [var complex, var first, var second, var third, var firstReference, var secondReference]
                when complex.Name == Xs + "complexType" && first.Name == Xs + "key" && second.Name == Xs + "key" &&
                    third.Name == Xs + "key" && firstReference.Name == Xs + "keyref" && secondReference.Name == Xs + "keyref" =>
                    [first, second, third, firstReference, secondReference],
            _ => []
        };
    }

    private static XElement? FindBoundedNestedKeyReference(XElement owner)
    {
        if (owner.Element(Xs + "complexType")?.Element(Xs + "sequence") is not { } outerSequence ||
            Elements(outerSequence) is not [var inner] || inner.Name != Xs + "element" ||
            inner.Element(Xs + "complexType")?.Element(Xs + "sequence") is not { } innerSequence ||
            Elements(innerSequence) is not [var referenceOwner, _] || referenceOwner.Name != Xs + "element" ||
            Elements(referenceOwner) is not [var type, var reference] || type.Name != Xs + "complexType" ||
            reference.Name != Xs + "keyref")
            return null;

        return reference;
    }

    private static bool IsSchemaDefaultIntegerKey(XElement schema, XElement complex, XElement constraint, string targetNamespace) =>
        targetNamespace.Length != 0 && schema.Attribute("xpathDefaultNamespace") is { } xpathDefault &&
        Collapse(xpathDefault.Value) == targetNamespace && constraint.Name == Xs + "key" &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var owner] && owner.Name == Xs + "element" &&
        owner.Attribute("type") is not null && owner.Attribute("ref") is null &&
        Collapse((string?)owner.Attribute("maxOccurs") ?? "") == "unbounded" &&
        Elements(constraint) is [var selector, var field] &&
        selector.Name == Xs + "selector" && field.Name == Xs + "field" &&
        IsUnprefixedIdentityStep(selector) && IsUnprefixedIdentityStep(field);

    private static bool IsUnprefixedIdentityStep(XElement step) =>
        Elements(step).Count == 0 && step.Attribute("xpath") is { Value.Length: <= 256 } path &&
        IsLocalIdentityName(Collapse(path.Value));

    private static XName ResolveSchemaDefaultIdentityStep(XElement step, string targetNamespace)
    {
        Attributes(step, "xpath");
        Require(IsUnprefixedIdentityStep(step), "Expected an unprefixed identity-constraint name step.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        return XName.Get(Collapse(step.Attribute("xpath")!.Value), targetNamespace);
    }

    private static XName ResolveIdentityConstraintName(XElement host, bool allowDescendantSelector = false, bool allowSelfStep = false, bool allowChildAxis = false, string? unionStep = null)
    {
        var path = unionStep ?? (string?)host.Attribute("xpath") ?? "";
        Require(path.Length <= 256, "Identity constraint path capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var token = Collapse(path);
        if (allowDescendantSelector && token.StartsWith(".//", StringComparison.Ordinal)) token = token[3..];
        if (allowSelfStep && token.StartsWith("./", StringComparison.Ordinal)) token = token[2..];
        if (allowChildAxis && token.StartsWith("child::", StringComparison.Ordinal)) token = token[7..];
        var parts = token.Split(':');
        Require(parts.Length == 2, "Identity constraint path must name a prefixed child.", NativeDecimalUnsupportedReason.DeclarationShape);
        try
        {
            foreach (var part in parts) XmlConvert.VerifyNCName(part);
        }
        catch (Exception error) when (error is XmlException or ArgumentException)
        {
            throw new NativeProfileException(NativeOutcome.Unsupported, "Identity constraint path must name a prefixed child.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        var ns = host.GetNamespaceOfPrefix(parts[0]);
        Check(ns is not null, "Identity constraint prefix is unbound.");
        return ns! + parts[1];
    }

    private (NativeStrictAttributeWildcard Constraint, int Minimum)? namedStrictWildcard;
    private bool namedStrictWildcardRestriction;
    private bool singleContainerChoice;
    private string? boundedForeignElementNamespace;

    private void RequireProjectedForeignDeclaration(XName name) =>
        Require(name.NamespaceName != boundedForeignElementNamespace,
            "Foreign global declaration is outside the projected import profile.", NativeDecimalUnsupportedReason.DeclarationShape);

    private NativeStrictAttributeWildcard? importedLaxLeafChoice;
    private const int NestedLaxWildcardLimit = 4;
    private (int Minimum, int Maximum)? nestedLaxSequence;
    private XName? mixedLaxSelector;
    private bool repeatedRecordOwner;
    private XName? lexicalSelector;
    private bool simpleContentErrorDefault;
    private bool inlineMixedDefault;
    private int mixedLaxSeriesDepth;

    private static bool IsNamedMixedLaxBase(XElement complex) =>
        complex.Parent?.Name == Xs + "schema" && complex.Attribute("name") is not null &&
        complex.Attribute("mixed") is not null && complex.Elements().FirstOrDefault() is { } group &&
        group.Name == Xs + "sequence" && Elements(group) is [var wildcard] && wildcard.Name == Xs + "any" &&
        ReadMixedContent(complex) &&
        Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax";

    private bool recursiveLaxRecord;
    private bool namedCycleRoot;
    private bool namedCycleBackEdge;

    private static bool AdmitsNestedNamedLeafChoice(NativeDecimalSchema plan) =>
        plan.Root.Type is { Name: not null, NamespaceUri.Length: > 0, MixedContent: false } &&
        plan.ChoiceMinimum == 1 && plan.RepeatedChoiceMaximum is null &&
        plan.AttributeUses.IsEmpty && plan.AttributeWildcard is null && plan.structuralAssertions.IsEmpty &&
        !plan.ClosedDefaultAttributeOptOut && plan.Children.Length is >= 2 and <= 8 &&
        plan.Children.All(child =>
            child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Type.IsAnyType: true,
                Container: null } &&
            child.NamespaceUri == plan.Root.Type.NamespaceUri &&
            ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty);

    private static XElement? OptionalSingletonMember(XElement schema, XElement complex, XElement sequence)
    {
        if (complex.Parent != schema || complex.Attribute("name") is not { } typeName ||
            schema.Elements().Count() != 2 || schema.Element(Xs + "element") is not { } owner ||
            owner.HasElements || owner.Attribute("type") is null ||
            ResolveTypeName(owner) != XName.Get(Collapse(typeName.Value)) ||
            Elements(sequence) is not [var member] || member.Name != Xs + "element" ||
            member.Attribute("name") is null || Elements(member).Count != 0)
            return null;

        // Only a required, non-repeating child can take the bounds of this group.
        Attributes(schema);
        Attributes(owner, "name", "type");
        Attributes(complex, "name");
        Attributes(sequence, "minOccurs");
        Attributes(member, "name");
        return Occurs(sequence, "minOccurs", 1) == 0 ? member : null;
    }

    private sealed record StrictElementParticle(NativeStrictAttributeWildcard Constraint, int Maximum);

    private StrictElementParticle? strictElements;

    private static string? LocalForeignList(XElement wildcard)
    {
        var tokens = Collapse((string?)wildcard.Attribute("namespace") ?? "").Split(' ');
        if (tokens.Length != 2 || !tokens.Contains("##local")) return null;
        var foreign = tokens[0] == "##local" ? tokens[1] : tokens[0];
        return Uri.TryCreate(foreign, UriKind.Absolute, out _) ? foreign : null;
    }

    private static string? StrictImportNamespace(XElement schema)
    {
        var imports = schema.Elements(Xs + "import").ToArray();
        if (imports.Length is not (1 or 2) || imports.Any(i => i.Attribute("schemaLocation") is null) ||
            schema.Attribute("targetNamespace") is null ||
            StrictElementOwner(schema, allowImports: true) is not { } owner) return null;
        return LocalForeignList(owner.Element(Xs + "sequence")!.Element(Xs + "any")!);
    }

    private static XElement? StrictElementOwner(XElement schema, bool allowImports = false)
    {
        if (schema.Attribute("defaultAttributes") is not null) return null;
        XElement? owner = null;
        foreach (var global in schema.Elements())
        {
            if (allowImports && global.Name == Xs + "import") continue;
            if (global.Name != Xs + "element" ||
                global.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type"))
                return null;
            if (!global.HasElements) continue;
            if (owner is not null || global.Annotation<NativeImportedTypeNamespace>() is not null || global.Attribute("type") is not null ||
                Elements(global) is not [var type] || type.Name != Xs + "complexType" ||
                Elements(type) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var wildcard] || wildcard.Name != Xs + "any" ||
                Collapse((string?)wildcard.Attribute("processContents") ?? "strict") != "strict")
                return null;
            owner = type;
        }
        return owner;
    }

    private static StrictElementParticle CompileStrictElements(XElement complex, string targetNamespace)
    {
        Attributes(complex);
        var sequence = Single(complex, "sequence");
        Attributes(sequence);
        var wildcard = Single(sequence, "any");
        Attributes(wildcard, "namespace", "processContents", "minOccurs", "maxOccurs");
        var constraint = Collapse((string?)wildcard.Attribute("namespace") ?? "##any");
        var maximum = Occurs(wildcard, "maxOccurs", 1);
        var singleNamespace = constraint is "##any" or "##local" or "##targetNamespace" ||
            !constraint.Any(char.IsWhiteSpace) && Uri.TryCreate(constraint, UriKind.Absolute, out _);
        Require(Occurs(wildcard, "minOccurs", 1) == 1 &&
            (maximum == 1 && singleNamespace || maximum is >= 1 and <= 10 && LocalForeignList(wildcard) is not null),
            "Strict wildcard requires an admitted namespace and occurrence range.",
            NativeDecimalUnsupportedReason.DeclarationShape);
        var source = new XElement(wildcard);
        source.Attribute("minOccurs")?.Remove();
        source.Attribute("maxOccurs")?.Remove();
        return new StrictElementParticle(CompileStrictAttributeWildcard(source, targetNamespace), maximum);
    }

    private static bool IsRootLaxSequence(XElement schema) =>
        schema.Attribute("targetNamespace") is not null && schema.Attribute("defaultAttributes") is null &&
        Elements(schema) is [var root] && root.Name == Xs + "element" &&
        Elements(root) is [var complex] && complex.Name == Xs + "complexType" &&
        Elements(complex) is [var sequence] && sequence.Name == Xs + "sequence" &&
        Elements(sequence) is [var wildcard] && wildcard.Name == Xs + "any" &&
        Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax" &&
        Collapse((string?)wildcard.Attribute("namespace") ?? "##any") == "##any" &&
        ((string?)wildcard.Attribute("minOccurs") ?? "1") == "1" &&
        ((string?)wildcard.Attribute("maxOccurs") ?? "1") == "1";

    private sealed record AttributedChoice(XElement Branch);
    private sealed class ImplicitChoiceAttribute;

    private static void PrepareAttributedChoice(XElement schema, IEnumerable<XElement> types, string targetNamespace)
    {
        if (schema.Attribute("defaultAttributes") is not null ||
            schema.Elements(Xs + "element").ToArray() is not [var entry] ||
            Elements(entry) is not [var owner] || owner.Name != Xs + "complexType" ||
            owner.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            Elements(owner) is not [var choice, ..] || choice.Name != Xs + "choice" ||
            Elements(owner).Skip(1).Any(e => !IsUse(e) || e.Attribute("ref") is null && e.Attribute("type") is null) || !RequiredOnce(choice) ||
            Elements(choice) is not [var local] || local.Name != Xs + "element" ||
            local.Attribute("name") is null || !RequiredOnce(local) ||
            local.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type" &&
                a.Name != "form" && a.Name != "minOccurs" && a.Name != "maxOccurs")) return;

        XElement? child;
        if (local.Attribute("type") is not null && Elements(local).Count == 0)
        {
            var name = ResolveTypeName(local);
            child = types.FirstOrDefault(t => t.Name == Xs + "complexType" &&
                XName.Get(Name(t), DefinitionNamespace(t, targetNamespace)) == name);
        }
        else if (local.Attribute("type") is null && Elements(local) is [var inline] && inline.Name == Xs + "complexType")
            child = inline;
        else return;
        // Other group-only children retain the dedicated fixed-use and redefine routes.
        var importedGroup = schema.Elements(Xs + "attribute").Any(a => a.Annotation<NativeImportedTypeNamespace>() is not null) &&
            ChoiceAttributeNamespace(schema) is not null;
        if (child is null || child.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
            (!importedGroup && child.Element(Xs + "attribute") is null) || !Elements(child).All(IsUse)) return;

        schema.AddAnnotation(new AttributedChoice(local));
        MarkOmissions(child);
        // Group definitions compile eagerly, before the named or inline child is bound.
        var groups = owner.Elements(Xs + "attributeGroup").Concat(child.Elements(Xs + "attributeGroup"))
            .Select(AttributeReferenceName).ToHashSet();
        foreach (var group in schema.Elements(Xs + "attributeGroup"))
            if (groups.Contains(XName.Get(Name(group), DefinitionNamespace(group, targetNamespace))) &&
                Elements(group).All(e => e.Name == Xs + "attribute" && IsUse(e)))
                MarkOmissions(group);

        static void MarkOmissions(XElement type)
        {
            foreach (var use in type.Elements(Xs + "attribute"))
                if (use.Attribute("name") is not null && use.Attribute("type") is null &&
                    use.Attribute("ref") is null && Elements(use).Count == 0 && !HasValueConstraint(use))
                    use.AddAnnotation(new ImplicitChoiceAttribute());
        }

        static bool IsUse(XElement e) => e.Name == Xs + "attributeGroup" || e.Name == Xs + "attribute" &&
            (e.Attribute("ref") is not null || e.Attribute("type") is not null ||
                e.Attribute("name") is not null && Elements(e).Count == 0) && !HasValueConstraint(e);
        static bool RequiredOnce(XElement e) =>
            Collapse((string?)e.Attribute("minOccurs") ?? "1") == "1" &&
            Collapse((string?)e.Attribute("maxOccurs") ?? "1") == "1";
    }

    private static XElement? RepeatedLaxBase(XElement schema, XElement[] types, string targetNamespace)
    {
        if (targetNamespace.Length != 0 || types.Length is not (1 or 2) ||
            schema.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            schema.Elements().Count() != types.Length + 1 ||
            schema.Elements(Xs + "element").ToArray() is not [var element] ||
            element.Attribute("type") is null || element.HasElements ||
            element.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type"))
            return null;

        foreach (var type in types)
        {
            if (type.Name != Xs + "complexType" || type.Attribute("name") is null ||
                type.Elements().ToArray() is not [var sequence] || sequence.Name != Xs + "sequence" ||
                sequence.Elements().ToArray() is not [var any] || any.Name != Xs + "any" ||
                (string?)any.Attribute("minOccurs") != "0" || (string?)any.Attribute("maxOccurs") != "unbounded" ||
                (string?)any.Attribute("processContents") != "lax") continue;
            if (types.Length == 1 || ReadEmptyComplexContentRestriction(types[0] == type ? types[1] : types[0]) is not null)
                return type;
        }
        return null;
    }

    private static bool HasNestedDeclarations(XElement schema, XElement[] types, string targetNamespace)
    {
        if (types.Any(type => type.Elements(Xs + "assert").Any(a => AscendingIntegerMatch(a) is not null)))
            return true;
        if (schema.Annotation<AttributedChoice>() is not null) return true;
        if (targetNamespace.Length == 0 && schema.Elements(Xs + "element").Any(HasTemporalContentTable)) return true;
        if (RepeatedLaxBase(schema, types, targetNamespace) is not null ||
            HasBoundedStrictCatalogChoice(schema) || IsRootLaxSequence(schema) ||
            StrictElementOwner(schema) is not null || WildcardChildGroup(schema) is not null) return true;
        if (targetNamespace.Length == 0 && (types.Any(HasSiblingWildcard) || types.Any(HasLocalLaxTail))) return true;
        if (targetNamespace.Length == 0 && types.Any(type => StringRowExtension(type) is not null || MixedRowExtension(type) is not null || EmptyGroupExtension(type) is not null)) return true;
        if (targetNamespace.Length == 0 && schema.Elements(Xs + "element").Any(element =>
            element.Element(Xs + "complexType")?.Element(Xs + "complexContent")?
                .Element(Xs + "restriction")?.Element(Xs + "sequence") is { } sequence &&
            ReadSingletonDateParticle(sequence) is not null))
            return true;
        if (schema.Descendants(Xs + "element").Any(IsAnyTypeElement) ||
            schema.Elements(Xs + "element").Any(e => e.Attribute("substitutionGroup") is not null ||
                e.Attribute("block") is not null || e.Attribute("final") is not null)) return true;
        if (schema.Descendants(Xs + "complexType").Any(t => t.Attribute("mixed") is not null)) return true;
        if (types.Any(t => NamedSequenceRestriction(t) is not null || NamedProhibitedAttributeRestriction(t) is not null ||
                NamedAllExtension(t) is not null || NamedAllRestriction(t) is not null) ||
            schema.Elements(Xs + "element").Any(e => RootIdentityConstraints(e).Length != 0 ||
                e.Element(Xs + "complexType") is { } scalarOwner && IsScalarPair(scalarOwner) ||
                FindSelfIdentityConstraint(e) is not null || HasTypedSelfConstraint(e))) return true;
        if (schema.Elements(Xs + "group").Any() || types.Any(t => t.Name == Xs + "complexType" &&
            (t.Element(Xs + "openContent") is not null || t.Annotation<NativeImportedTypeNamespace>() is not null))) return true;
        if (schema.Descendants(Xs + "element").Any(e => e.Attribute("ref") is not null &&
            (e.Parent?.Name == Xs + "sequence" || e.Parent?.Name == Xs + "all" || e.Parent?.Name == Xs + "choice"))) return true;
        if (schema.Descendants(Xs + "assert").Any(assertion =>
            (assertion.Parent?.Name == Xs + "complexType" && assertion.Parent.Element(Xs + "sequence") is not null ||
                assertion.Parent?.Name == Xs + "extension" && assertion.Parent.Parent?.Name == Xs + "complexContent") &&
            assertion.Attribute("test") is { Value.Length: <= 512 } test && IntegerParityExpression.IsMatch(test.Value)))
            return true;
        var names = types.Where(t => t.Name == Xs + "complexType")
            .Select(t => XName.Get(Name(t), DefinitionNamespace(t, targetNamespace))).ToHashSet();
        if (types.Any(type => type.Element(Xs + "choice") is { } choice && IsRepeatedChoice(choice) &&
            choice.Elements(Xs + "element").Any(branch => branch.Attribute("type") is not null &&
                names.Contains(ResolveTypeName(branch))))) return true;
        foreach (var local in schema.Descendants(Xs + "element").Where(e => e.Parent?.Name == Xs + "sequence"))
        {
            if (HasExtendedSequenceMaximum(local) || HasSimpleContentChoices(local) || local.Elements(Xs + "complexType").Any()) return true;
            if (local.Attribute("type") is not null && names.Contains(ResolveTypeName(local))) return true;
        }
        return false;
    }

    private bool optionalGlobalSelfReference;
    private bool singletonGlobalSelfReference;
    private bool repeatedGlobalSelfReference;
    private bool recursiveIntChoice;
    private int RecursiveChoiceDepth { get; init; } = 4;
    private const int RecursiveChoiceElements = 18;
    private bool recursiveEmptinessAssertion;
    private NativeDecimalSchema? recursiveAssertionChild;

    private static (XElement Head, XElement Attribute)? ReadOptionalGlobalSelfReference(XElement element, string targetNamespace, XElement? modelGroup = null)
    {
        if (element.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
            Elements(element) is not [var owner] || owner.Name != Xs + "complexType" ||
            owner.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
            Elements(owner).Where(e => e != element.Annotation<RecursiveIdGroup>()?.Reference).ToArray()
                is not [var sequence, var attribute] ||
            attribute.Name != Xs + "attribute") return null;
        if (modelGroup is not null)
        {
            if (sequence.Name != Xs + "group" || sequence.Attribute("ref") is null ||
                AttributeReferenceName(sequence) != XName.Get(Name(modelGroup), targetNamespace) ||
                Elements(sequence).Count != 0 || Elements(modelGroup) is not [var body]) return null;
            Attributes(sequence, "ref");
            Attributes(modelGroup, "name");
            sequence = body;
        }
        if (sequence.Name != Xs + "sequence" || Elements(sequence) is not [var head, var reference] ||
            head.Name != Xs + "element" || reference.Name != Xs + "element" ||
            head.Attribute("type") is null || reference.Attribute("ref") is null || attribute.Attribute("type") is null ||
            Elements(head).Count != 0 || Elements(reference).Count != 0 || Elements(attribute).Count != 0 ||
            Collapse((string?)attribute.Attribute("use") ?? "") != "required" ||
            Collapse((string?)reference.Attribute("minOccurs") ?? "") != "0" ||
            Collapse((string?)reference.Attribute("maxOccurs") ?? "") != "unbounded" ||
            ResolveTypeName(reference, "ref") != XName.Get(Name(element), targetNamespace) ||
            ResolveTypeName(head) != Xs + "string" || ResolveTypeName(attribute) != Xs + "decimal")
            return null;

        Attributes(sequence);
        Attributes(head, "name", "type");
        Attributes(reference, "ref", "minOccurs", "maxOccurs");
        Attributes(attribute, "name", "type", "use");
        return (head, attribute);
    }

    private static List<XElement>? ReadNotationChoiceAlternatives(XElement complex)
    {
        if (complex.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration) ||
            Elements(complex) is not [var choice] || choice.Name != Xs + "choice" ||
            choice.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration) ||
            Elements(choice) is not { Count: 2 } alternatives ||
            alternatives.Any(branch => branch.Name != Xs + "element" ||
                branch.Attribute("type") is null || branch.Attribute("ref") is not null || Elements(branch).Count != 0))
            return null;

        return alternatives;
    }

    private static NativeDecimalSchema CompileNestedSchema(XElement schema, XElement[] types, XElement[] declarations,
        string targetNamespace, string defaultForm, string attributeForm, string assertionNamespace,
        NativeType decimalType, NativeType stringType, NativeType booleanType, NativeType integerType,
        Dictionary<XName, NativeType> simple, NativeNumericLimits limits, int maxStringCharacters, CancellationToken cancellationToken, Dictionary<XElement, NativeType> anonymousSimple, NativePatternCompilation patternCompilation,
        NativeRedefinedComplexBase? redefinedBase, bool fourSteps)
    {
        // Structural assertions are parsed eagerly on each complex owner below.
        var attributedLeaves = new List<NativeDecimalSchema>();
        var definitions = types.Where(t => t.Name == Xs + "complexType")
            .ToDictionary(t => XName.Get(Name(t), DefinitionNamespace(t, targetNamespace)));
        var chainedSequence = definitions.Count == 3 && defaultForm == "qualified" &&
            definitions.Keys.Where(key => key.NamespaceName != targetNamespace)
                .Select(key => key.NamespaceName).Distinct(StringComparer.Ordinal).Count() == 2;
        var localKeyTree = IsLocalKeyTree(schema, declarations, definitions);
        XElement? orderExtension = null;
        XElement? orderRuleBase = null;
        NativeStructuralAssertion? addressRule = null;
        OrderAmounts? amounts = null;
        XElement? orderBuyer = null;
        XElement? orderPrice = null;
        var numericSelection = FindNumericSelection();
        var repeatedLaxBase = RepeatedLaxBase(schema, types, targetNamespace);
        var hasMixedLaxBase = definitions.Values.Any(IsNamedMixedLaxBase);
        var numericRecord = FindNumericRecords(schema, declarations, definitions, defaultForm, attributeForm);
        var messageShape = FindDecimalMessage(schema, declarations, definitions, targetNamespace, defaultForm, attributeForm);
        var stringSwitch = FindStringSwitch(schema);
        var integerRecord = FindIntegerRecord();
        var recordUse = FindRecordUse();
        var floatingUse = FindFloatingUse();
        var mixedTitle = MixedTitleUse(schema);
        var alternativeUse = floatingUse ?? FindAlternativeUse();
        var alternativeBase = alternativeUse is null ? null : AlternativeBase(alternativeUse);

        XName AlternativeBase(XElement use) => use == mixedTitle
            ? ResolveTypeName(use.Elements().First().Element(Xs + "complexType")!
                .Element(Xs + "complexContent")!.Element(Xs + "restriction")!, "base")
            : ResolveTypeName(use);

        (XElement Basis, XElement Use)? FindIntegerRecord()
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                definitions.Count is < 1 or > 2 || Elements(schema).Count != definitions.Count + 1 ||
                declarations is not [var entry] || Elements(entry) is not [var owner] || owner.Name != Xs + "complexType" ||
                Elements(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var use] || use.Name != Xs + "element" || use.Attribute("type") is null ||
                !definitions.TryGetValue(ResolveTypeName(use), out _) ||
                definitions.Values.Where(IntegerRecordBase).ToArray() is not [var basis])
                return null;
            if (definitions.Count == 1 && Collapse((string?)use.Attribute("maxOccurs") ?? "") != "unbounded")
                return null;
            if (definitions.Count == 2 && definitions.Values.Single(t => t != basis).Element(Xs + "complexContent")?.Element(Xs + "extension") is null)
                return null;
            return (basis, use);
        }

        XElement? FindRecordUse()
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                definitions.Count != 1 || declarations is not [var entry] || Elements(schema).Count != 2 ||
                Elements(entry) is not [var owner] || owner.Name != Xs + "complexType" ||
                Elements(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var use] || use.Name != Xs + "element" || use.Attribute("type") is null ||
                !definitions.TryGetValue(ResolveTypeName(use), out var basis) ||
                Elements(basis) is not [var group, var attribute] || group.Name != Xs + "sequence" ||
                attribute.Name != Xs + "attribute" || attribute.Attribute("type") is null ||
                ResolveTypeName(attribute) != Xs + "string" ||
                Elements(group) is not [var first, var repeated, var last] ||
                !Elements(group).All(child => child.Name == Xs + "element" &&
                    child.Attribute("type") is not null && Elements(child).Count == 0) ||
                ResolveTypeName(first) != Xs + "string" || ResolveTypeName(repeated) != Xs + "string" ||
                Collapse((string?)repeated.Attribute("minOccurs") ?? "") != "0" ||
                ResolveTypeName(last) != Xs + "gYear")
                return null;
            return use;
        }

        XElement? FindFloatingUse()
        {
            if (declarations is not [var entry] || schema.Attribute("defaultAttributes") is not null ||
                definitions.Count is < 2 or > 5 || Elements(schema).Count != definitions.Count + 1 ||
                Elements(entry) is not [var owner] || owner.Name != Xs + "complexType" ||
                Elements(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var use] || use.Name != Xs + "element" ||
                use.Attribute("type") is null || Elements(use).Count == 0 ||
                !definitions.TryGetValue(ResolveTypeName(use), out var basis) ||
                Elements(basis) is not [var content] || content.Name != Xs + "simpleContent" ||
                Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
                extension.Attribute("base") is null || ResolveTypeName(extension, "base") != Xs + "anySimpleType")
                return null;
            return use;
        }

        bool IsPresenceBase(XElement basis) =>
            ReadMixedContent(basis) && Elements(basis) is { Count: 2 } members && members.All(member =>
                member.Name == Xs + "attribute" && member.Attribute("type") is not null &&
                ResolveTypeName(member) == Xs + "boolean");

        NativeDecimalSchema CompilePresenceBase(XElement basis, NativeDeclaration root)
        {
            Attributes(basis, "name", "mixed");
            var attributes = Elements(basis);
            foreach (var attribute in attributes)
            {
                Attributes(attribute, "name", "type", "use", "form");
                Require(Elements(attribute).Count == 0 && Form(attribute, "form", attributeForm) == "unqualified" &&
                    Collapse((string?)attribute.Attribute("use") ?? "optional") == "optional",
                    "Expected optional unqualified boolean attributes.", NativeDecimalUnsupportedReason.Attributes);
            }
            var uses = CompileAttributes(attributes, targetNamespace, attributeForm, decimalType, stringType,
                booleanType, integerType, simple, cancellationToken);
            return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, AttributeUses = uses };
        }

        XElement? FindAlternativeUse()
        {
            if (targetNamespace.Length == 0 || declarations is not [var entryElement] ||
                definitions.Count is < 1 or > 5 || Elements(schema).Count != definitions.Count + 1 ||
                schema.Attribute("defaultAttributes") is not null ||
                Elements(entryElement) is not [var owner] || owner.Name != Xs + "complexType" ||
                Elements(owner) is not [var group] || group.Name != Xs + "sequence" ||
                Elements(group) is not [var use] || use.Name != Xs + "element" ||
                (use != mixedTitle && use.Attribute("type") is null) || use.Attribute("name") is null ||
                !definitions.TryGetValue(AlternativeBase(use), out var basis))
                return null;
            if (use != mixedTitle && Elements(basis) is [var content] && content.Name == Xs + "simpleContent" &&
                Elements(content) is [var extension] && extension.Name == Xs + "extension" &&
                extension.Attribute("base") is not null && ResolveTypeName(extension, "base") == Xs + "string" &&
                Elements(extension) is { Count: 2 } attributes && attributes.All(a =>
                    a.Name == Xs + "attribute" && a.Attribute("type") is not null &&
                    ResolveTypeName(a) == Xs + "anySimpleType"))
                return use;
            if (use != mixedTitle && IsPresenceBase(basis)) return use;
            if (!ReadMixedContent(basis) ||
                Elements(basis) is not [var attribute] || attribute.Name != Xs + "attribute" ||
                (string?)attribute.Attribute("name") != "type" || attribute.Attribute("type") is null ||
                ResolveTypeName(attribute) != Xs + "anySimpleType")
                return null;
            return use;
        }

        if (TryCompileOptionalNamedCycle() is { } cycle)
            return cycle;

        var named = new Dictionary<XName, NativeDecimalSchema>();
        var integerGroupOwner = schema.Attribute("defaultAttributes") is null
            ? FindIntegerGroupOwner(Elements(schema)) : null;
        XElement? suffixExtensionBase = null;
        if (Elements(schema).Count == 3 && definitions.Count == 2 && declarations is [var extensionOwner] &&
            extensionOwner.Attribute("type") is not null &&
            definitions.TryGetValue(ResolveTypeName(extensionOwner), out var derivedOwner) &&
            derivedOwner.Element(Xs + "complexContent")?.Element(Xs + "extension") is { } derivation &&
            derivation.Element(Xs + "sequence") is not null && derivation.Attribute("base") is not null &&
            definitions.TryGetValue(ResolveTypeName(derivation, "base"), out var sourceType) &&
            sourceType != derivedOwner && sourceType.Element(Xs + "openContent") is not null)
            suffixExtensionBase = sourceType;
        XElement? admittedSuffixRestrictionBase = null;
        if (Elements(schema).Count == 3 && definitions.Count == 2 &&
            declarations is [var entry] && entry.Attribute("type") is not null &&
            definitions.TryGetValue(ResolveTypeName(entry), out var derivedDefinition) &&
            NamedSequenceRestriction(derivedDefinition) is { } entryRestriction &&
            entryRestriction.Attribute("base") is not null &&
            Elements(entryRestriction) is [var entryOpen, var entrySequence] &&
            entryOpen.Name == Xs + "openContent" && entrySequence.Name == Xs + "sequence" &&
            Collapse((string?)entryOpen.Attribute("mode") ?? "") == "suffix" &&
            Elements(entrySequence).Count == 1 &&
            definitions.TryGetValue(ResolveTypeName(entryRestriction, "base"), out var entryBase) &&
            entryBase != derivedDefinition && entryBase.Element(Xs + "openContent") is not null)
            admittedSuffixRestrictionBase = entryBase;
        var repeatedBase = FindRepeatedBase();
        var visiting = new HashSet<XName>();

        var modelGroups = CompileModelGroups(schema, targetNamespace, cancellationToken);
        NativeDecimalSchema? sharedTypedChoice = null;
        // Bind the head from its original group. The recursive reference returns to the global owner.
        var selfGroup = targetNamespace.Length == 0 && Elements(schema).Count == 2 &&
            schema.Element(Xs + "group") is { } groupDefinition && declarations is [var selfOwner] &&
            schema.Attribute("defaultAttributes") is null &&
            ReadOptionalGlobalSelfReference(selfOwner, targetNamespace, groupDefinition) is not null
            ? groupDefinition : null;
        var particles = new Dictionary<XElement, NativeDeclaration>();
        var compilingParticles = new HashSet<XElement>();
        var elementDefinitions = new Dictionary<XName, XElement>();
        var integerTable = FindIntegerTable(schema, targetNamespace, defaultForm, attributeForm);
        var scopedShape = ScopedChoiceShape(schema);
        var identityNames = new HashSet<string>(StringComparer.Ordinal);
        var temporalProfile = FindTemporalContent();

        (XElement Head, XElement? Member, XElement? Owner, XElement? Use)? FindTemporalContent()
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                declarations.Length is < 1 or > 3 || definitions.Count > 3 ||
                Elements(schema).Count != declarations.Length + definitions.Count) return null;
            var tables = declarations.Where(HasTemporalContentTable).ToArray();
            var direct = tables.Length == 0;
            var candidates = direct ? declarations.Where(e =>
                e.Element(Xs + "complexType")?.Element(Xs + "simpleContent")?.Element(Xs + "extension")?
                    .Element(Xs + "attribute")?.Attribute("name")?.Value == "type").ToArray() : tables;
            if (candidates.Where(e => e.Attribute("substitutionGroup") is null).ToArray() is not [var head] ||
                candidates.Length > 2 || direct && candidates.Length != 1) return null;
            var member = candidates.FirstOrDefault(e => e != head);
            if (member is not null && ResolveTypeName(member, "substitutionGroup") != XName.Get(Name(head))) return null;
            var others = declarations.Except(candidates).ToArray();
            if (others.Length == 0 && !direct && member is null) return (head, null, null, null);
            if (others is not [var owner] || Elements(owner) is not [var body] || body.Name != Xs + "complexType" ||
                Elements(body) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var use] || use.Name != Xs + "element" || use.Attribute("ref") is null ||
                ResolveTypeName(use, "ref") != XName.Get(Name(head)) || Elements(use).Count != 0 ||
                direct && ((string?)use.Attribute("maxOccurs") != "unbounded" ||
                    !TemporalExtension(head.Element(Xs + "complexType")!, "dateTime"))) return null;
            Attributes(owner, "name");
            Attributes(body);
            Attributes(sequence);
            Attributes(use, "ref", "maxOccurs");
            return (head, member, owner, use);
        }

        static bool TemporalExtension(XElement body, string label)
        {
            if (Elements(body) is not [var content] || content.Name != Xs + "simpleContent" ||
                Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
                extension.Attribute("base") is null || Elements(extension) is not [var selector] ||
                selector.Name != Xs + "attribute" || (string?)selector.Attribute("name") != "type" ||
                selector.Attribute("type") is null || Elements(selector).Count != 0) return false;
            var basis = ResolveTypeName(extension, "base");
            var type = ResolveTypeName(selector);
            return (type == Xs + "NCName" || type == Xs + "string") &&
                (basis == Xs + label || label == "dateTime" && basis == Xs + "dateTimeStamp");
        }

        NativeDecimalSchema CompileTemporalContent(XElement entry)
        {
            Attributes(entry, "name", "substitutionGroup");
            var table = Elements(entry);
            Require(table.Count is 1 or 3 && table.All(item => item.Name == Xs + "alternative"),
                "Expected a temporal alternative table.", NativeDecimalUnsupportedReason.DeclarationShape);
            var branches = ImmutableArray.CreateBuilder<TemporalContentAlternative>();
            foreach (var item in table)
            {
                Attributes(item, "test", "type");
                var test = (string?)item.Attribute("test") ?? "";
                Require(test.Length <= 1024, "Temporal selector capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                var label = match.Groups["value"].Value;
                Require(match.Groups["name"].Value == "type" && label is "date" or "dateTime" or "time" &&
                    !branches.Any(branch => branch.Value == label),
                    "Expected distinct temporal selectors.", NativeDecimalUnsupportedReason.DeclarationShape);
                var key = item.Attribute("type") is null ? null : ResolveTypeName(item);
                var body = key is null ? Single(item, "complexType") : definitions.GetValueOrDefault(key);
                Require(body is not null && (key is null || Elements(item).Count == 0) && TemporalExtension(body, label),
                    "Expected a temporal simple-content extension.", NativeDecimalUnsupportedReason.DeclarationShape);
                if (key is null) Attributes(body!);
                var branch = key is null ? Complex(body!, new NativeDeclaration(Name(entry),
                    MixedComplexType(body!, null, ""), 1, 1)) : Resolve(key);
                branches.Add(new TemporalContentAlternative(label, branch));
            }
            var result = CompileAnyTypeTerminal(entry, Name(entry), 1, 1, "", limits);
            result.temporalContent = branches.ToImmutable();
            return result;
        }

        var attributeKeyOwners = new HashSet<XName>();
        if (targetNamespace.Length == 0)
            foreach (var declaration in declarations)
                if (RootIdentityConstraints(declaration) is [var identity] &&
                    declaration.Element(Xs + "complexType") is { } shape &&
                    identity.Name == Xs + "key" && FindLocalAttributeIdentityParticle(shape, identity) is { } owner)
                    attributeKeyOwners.Add(ResolveTypeName(owner, "ref"));
        var admittedNestedReferences = new HashSet<XElement>();
        var affiliations = new Dictionary<XName, XName[]>();
        var restrictionFinal = new HashSet<XName>();
        foreach (var declaration in declarations)
        {
            var key = XName.Get(Name(declaration), DefinitionNamespace(declaration, targetNamespace));
            Require(elementDefinitions.TryAdd(key, declaration), "Duplicate root declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (declaration.Attribute("final") is { } final)
            {
                Require(final.Value.Length <= 256, "Element final capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var value = Collapse(final.Value);
                var finalTokens = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Check(value == "#all" || finalTokens.All(token => token is "extension" or "restriction"), "Invalid element final token.");
                if (value == "#all" || finalTokens.Contains("restriction")) restrictionFinal.Add(key);
            }
            if (declaration.Attribute("substitutionGroup") is not { } affiliation) continue;
            cancellationToken.ThrowIfCancellationRequested();
            Require(affiliation.Value.Length <= 256, "Substitution affiliation capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var tokens = Collapse(affiliation.Value).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) continue;
            var heads = tokens.Select(token => ResolveTypeQName(declaration, token)).ToArray();
            Require(heads.All(head => head.NamespaceName == targetNamespace),
                "Cross-namespace substitution affiliation is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            affiliations.Add(key, heads);
        }
        var substitutionMembers = new Dictionary<XName, ImmutableArray<XName>.Builder>();
        foreach (var member in affiliations.Keys)
        {
            var visited = new HashSet<XName>();
            var path = new HashSet<XName> { member };
            VisitHeads(affiliations[member]);

            void VisitHeads(XName[] heads)
            {
                foreach (var head in heads)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Check(elementDefinitions.ContainsKey(head), "The substitution head is absent from the closed schema.");
                    Check(!path.Contains(head), "Circular substitution affiliations are invalid.");
                    if (!visited.Add(head)) continue;
                    if (!substitutionMembers.TryGetValue(head, out var alternatives))
                    {
                        alternatives = ImmutableArray.CreateBuilder<XName>();
                        substitutionMembers.Add(head, alternatives);
                    }
                    alternatives.Add(member);
                    if (affiliations.TryGetValue(head, out var next))
                    {
                        path.Add(head);
                        VisitHeads(next);
                        path.Remove(head);
                    }
                }
            }
        }

        var inheritedReference = FindInheritedReference();

        XElement? FindInheritedReference()
        {
            if (targetNamespace.Length == 0 || defaultForm != "qualified" || affiliations.Count is < 1 or > 2 ||
                declarations.Length != affiliations.Count + 2 || Elements(schema).Count != declarations.Length ||
                schema.Attribute("blockDefault") is not null || schema.Attribute("defaultAttributes") is not null ||
                declarations.Where(e => e.HasElements).ToArray() is not [var owner] ||
                Elements(owner) is not [var complex] || complex.Name != Xs + "complexType" ||
                Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var use] || use.Name != Xs + "element" || use.Attribute("ref") is null ||
                use.HasElements || owner.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
                complex.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                sequence.Attributes().Any(a => !a.IsNamespaceDeclaration)) return null;

            // Cycle and missing-head checks have already run. One unaffiliated leaf
            // and one edge per member give every member the same anyType ancestor.
            foreach (var (name, heads) in affiliations)
            {
                var member = elementDefinitions[name];
                if (heads.Length != 1 || member == owner || member.Attributes().Any(a =>
                    !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "substitutionGroup")) return null;
            }
            if (declarations.Where(e => e != owner && e.Attribute("substitutionGroup") is null).ToArray() is not [var head] ||
                !IsAnyTypeElement(head) || head.Attributes().Any(a => !a.IsNamespaceDeclaration &&
                a.Name != "name" && a.Name != "type" && a.Name != "block") ||
                !affiliations.Values.Any(heads => heads[0] == XName.Get(Name(head), targetNamespace)) ||
                affiliations.Values.Any(heads => elementDefinitions[heads[0]] == owner) ||
                Occurs(use, "minOccurs", 1) != 1 || ResolveTypeName(use, "ref") != XName.Get(Name(head), targetNamespace))
                return null;
            return use;
        }

        bool IsPairedRowMember(XElement member, XName head)
        {
            if (targetNamespace.Length != 0 || declarations.Length != 4 || definitions.Count != 1 ||
                affiliations.Count != 1 || schema.Attribute("blockDefault") is not null ||
                schema.Attribute("defaultAttributes") is not null ||
                !elementDefinitions.TryGetValue(head, out var owner) || owner.Attribute("type") is null ||
                member.Attribute("type") is null || Elements(member).Count != 0 || Elements(owner).Count != 0 ||
                ResolveTypeName(member) != ResolveTypeName(owner) || !definitions.ContainsKey(ResolveTypeName(owner)))
                return false;
            return declarations.Any(entry => entry.Element(Xs + "complexType") is { } complex &&
                IsPairedIdentitySequence(complex) && Elements(complex.Element(Xs + "sequence")!) is [var first, var second] &&
                first.Attribute("ref") is not null && ResolveTypeName(first, "ref") == head &&
                ResolveTypeName(second, "ref") != head);
        }

        var roots = new Dictionary<XName, NativeDecimalSchema>();
        var visitingElements = new HashSet<XName>();
        bool AdmitsIntegerMember(XElement member, XName headName)
        {
            if (targetNamespace.Length == 0 || defaultForm != "qualified" || affiliations.Count != 1 ||
                declarations.Length != 3 || schema.Attribute("blockDefault") is not null ||
                member.Attribute("type") is null || member.HasElements || ResolveTypeName(member) != Xs + "int")
                return false;
            var head = elementDefinitions[headName];
            if (head.HasElements || head.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name"))
                return false;
            var owner = declarations.Single(e => e != member && e != head);
            if (Elements(owner) is not [var complex] || complex.Name != Xs + "complexType" ||
                Elements(complex) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var particle] || particle.Name != Xs + "element" || particle.HasElements)
                return false;
            Attributes(member, "name", "type", "substitutionGroup");
            Attributes(owner, "name");
            Attributes(complex);
            Attributes(sequence);
            if (particle.Attribute("ref") is not null)
            {
                Attributes(particle, "ref");
                return ResolveTypeName(particle, "ref") == headName;
            }
            Attributes(particle, "name", "type");
            return Name(particle) == headName.LocalName && particle.Attribute("type") is not null &&
                ResolveTypeName(particle) == Xs + "string";
        }

        NativeDecimalSchema ResolveElement(XName key)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (roots.TryGetValue(key, out var existing)) return existing;
            Require(elementDefinitions.TryGetValue(key, out var element), "Unresolved closed global element.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(visitingElements.Add(key), "Recursive global element graph is outside the finite profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(element!, "name", "type", "nillable", "default", "fixed", "abstract", "substitutionGroup", "block", "final");
            var name = Name(element!);
            NativeDecimalSchema plan;
            NativeDecimalSchema? scalarRoot;
            if (temporalProfile is { } profile && element == profile.Owner)
            {
                var head = ResolveElement(XName.Get(Name(profile.Head)));
                var members = ImmutableDictionary<XName, NativeDeclaration>.Empty;
                if (profile.Member is { } member)
                {
                    var actual = ResolveElement(XName.Get(Name(member))).Root;
                    members = members.Add(actual.ExpandedName, actual);
                }
                var maximum = SequenceMaximum(profile.Use!, true);
                Require(maximum is 1 or 2 or int.MaxValue, "Expected a bounded temporal reference or unbounded repetition.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var particle = new NativeDeclaration(head.Root.Name, head.Root.Type, 1, maximum, referencedDeclaration: head.Root)
                    { Container = head, SubstitutionMembers = members };
                var root = new NativeDeclaration(name, MixedComplexType(Single(element!, "complexType"), null, ""), 1, 1);
                scalarRoot = new NativeDecimalSchema(root, [particle], [], limits)
                    { NestedProfile = true, extendedComplexCapacity = maximum == int.MaxValue ? ScalarSequenceOccurrenceLimit : null };
            }
            else if (temporalProfile is not null && HasTemporalContentTable(element!))
                scalarRoot = CompileTemporalContent(element!);
            else if (HasTypedSelfConstraint(element!))
            {
                Require(Elements(schema).All(HasTypedSelfConstraint),
                    "Typed self keys require isolated scalar declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
                scalarRoot = CompileStringSelfConstraint(element!, targetNamespace, stringType, limits, identityNames);
            }
            else if (FindSelfIdentityConstraint(element!) is { } selfConstraint)
            {
                scalarRoot = CompileSelfIdentityConstraint(element!, selfConstraint);
            }
            else if (affiliations.TryGetValue(key, out var rowHeads) && rowHeads is [var rowHead] &&
                IsPairedRowMember(element!, rowHead))
            {
                Attributes(element!, "name", "type", "substitutionGroup");
                Attributes(elementDefinitions[rowHead], "name", "type");
                var head = ResolveElement(rowHead);
                Require(AdmitsPairedComplexReference(head) && head.Root.Type.Name is not null &&
                    ReferenceEquals(head.Root.Type, Resolve(ResolveTypeName(element!)).Root.Type),
                    "A paired substitution member requires the same named empty string row type.",
                    NativeDecimalUnsupportedReason.ValueType);
                scalarRoot = new NativeDecimalSchema(new NativeDeclaration(name, head.Root.Type, 1, 1), [], [], limits)
                    { NestedProfile = true, AttributeUses = head.AttributeUses };
            }
            else if (inheritedReference is not null && affiliations.TryGetValue(key, out var inheritedHeads))
            {
                var inherited = ResolveElement(inheritedHeads[0]).Root.Type;
                Require(inherited.IsAnyType, "Expected an anyType substitution head.", NativeDecimalUnsupportedReason.ValueType);
                scalarRoot = new NativeDecimalSchema(ElementDeclaration(element!, name, inherited, 1, 1, targetNamespace),
                    [], [], limits) { NestedProfile = true };
            }
            else if (affiliations.TryGetValue(key, out var directHeads) && directHeads is [var directHead] &&
                AdmitsIntegerMember(element!, directHead))
            {
                Require(ResolveElement(directHead).Root.Type.IsAnyType, "Expected an implicit anyType head.",
                    NativeDecimalUnsupportedReason.ValueType);
                scalarRoot = TryCompileSimpleRoot(element!, targetNamespace, decimalType, stringType,
                    booleanType, integerType, simple, anonymousSimple, limits);
                Require(scalarRoot is not null, "Expected an integer substitution member.",
                    NativeDecimalUnsupportedReason.ValueType);
            }
            else if (affiliations.TryGetValue(key, out var heads))
            {
                var firstHeadType = ResolveElement(heads[0]).Root.Type;
                Require(!firstHeadType.IsComplex, "The substitution head must have an admitted simple type.", NativeDecimalUnsupportedReason.ValueType);
                scalarRoot = element!.Attribute("type") is null && Elements(element).Count == 0
                    ? new NativeDecimalSchema(ElementDeclaration(element, name, firstHeadType, 1, 1, targetNamespace), [], [], limits)
                    : TryCompileSimpleRoot(element, targetNamespace, decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits);
                Require(scalarRoot is not null, "A substitution member must have an admitted simple type.", NativeDecimalUnsupportedReason.ValueType);
                foreach (var head in heads)
                {
                    var headType = ResolveElement(head).Root.Type;
                    Require(!headType.IsComplex && IsAdmittedSubstitutionType(scalarRoot!.Root.Type, headType, simple),
                        "The member type must qualify for each head through identity, recorded restriction, or unfaceted union membership.", NativeDecimalUnsupportedReason.ValueType);
                    Check(!restrictionFinal.Contains(head) || ReferenceEquals(scalarRoot!.Root.Type, headType),
                        "The substitution head excludes restriction-derived affiliations.");
                }
            }
            else scalarRoot = element!.Element(Xs + "alternative") is null
                ? TryCompileSimpleRoot(element, key.NamespaceName, decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits)
                : CompileTemporalAlternatives(element) ?? CompileChapterAlternatives(element);
            Require(element!.Attribute("final") is null || scalarRoot is not null && !scalarRoot.Root.Type.IsComplex,
                "Final is supported only on global simple element declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(scalarRoot is not null || element!.Attribute("block") is null,
                "Block is supported only on global simple or anyType element declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
            var nillableEmptyOwner = scalarRoot is null && ReadNillable(element!) && attributeKeyOwners.Contains(key) &&
                element!.Attribute("type") is null && Elements(element) is [var ownerType] &&
                ownerType.Name == Xs + "complexType";
            Require(scalarRoot is not null || !ReadNillable(element!) || nillableEmptyOwner,
                "Complex nillability is outside the simple-valued profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            var hasNamedFixed = element!.Attribute("type") is not null &&
                element.Attribute("fixed") is not null && element.Attribute("default") is null;
            Require(scalarRoot is not null || !HasValueConstraint(element) || hasNamedFixed ||
                element.Element(Xs + "complexType")?.Element(Xs + "sequence")?.Attribute("minOccurs") is not null,
                "Complex value constraints are outside the provided-content profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (scalarRoot is not null) plan = scalarRoot;
            else if (element!.Attribute("type") is not null)
            {
                var members = Elements(element);
                var lexicalTable = key.NamespaceName.Length == 0 && members.Count == 2 &&
                    members.All(member => member.Name == Xs + "alternative");
                var switchTable = element == stringSwitch?.Entry && members.Count == 2 &&
                    members.All(member => member.Name == Xs + "alternative");
                Require(members.Count == 0 || members is [var alternative] && alternative.Name == Xs + "alternative" || lexicalTable || switchTable,
                    "Inline and named types cannot coexist.", NativeDecimalUnsupportedReason.DeclarationShape);
                var shared = Resolve(ResolveTypeName(element));
                var required = members.Count == 1 && element == messageShape?.Message
                    ? BindMessageAlternative(element, members[0], shared, Resolve) : null;
                var selector = members.Count == 1 && required is null ? CompileGlobalBooleanAlternative(element, members[0], shared) : null;
                if (lexicalTable) Attributes(element, "name", "type");
                var table = lexicalTable ? CompileLocalTypeAlternatives(element, members, shared, 1, 1) : [];
                NativeValueConstraint? fixedValue = null;
                if (hasNamedFixed && members.Count == 0 && shared.Root.Type.ContentType is { IsBoolean: true } booleanContent)
                    fixedValue = CompileValueConstraint(element, booleanContent);
                else if (hasNamedFixed && selector is null && AdmitsNamedMixedFixedValue(shared))
                    fixedValue = CompileValueConstraint(element, shared.Root.Type, allowMixedConstraint: true);
                if (element.Annotation<NativeImportedTypeNamespace>() is not null)
                    Require(AdmitsNestedNamedLeafChoice(shared) || modelGroups.LibraryOwner is not null &&
                        modelGroups.LibraryOwner.Owner == definitions[ResolveTypeName(element)],
                        "Imported named element requires the admitted entry leaf choice.", NativeDecimalUnsupportedReason.DeclarationShape);
                plan = new NativeDecimalSchema(new NativeDeclaration(name, shared.Root.Type, 1, 1, key.NamespaceName)
                    { ValueConstraint = fixedValue, LocalTypeAlternatives = table }, shared.Children, shared.assertions, limits)
                    { AttributeUses = shared.AttributeUses, CompiledAttributeWildcard = shared.CompiledAttributeWildcard, integerAssertions = shared.integerAssertions, integerListAssertions = shared.integerListAssertions, structuralAssertions = shared.structuralAssertions, finiteSequenceAssertions = shared.finiteSequenceAssertions, NestedProfile = shared.NestedProfile, ChoiceMinimum = shared.ChoiceMinimum, hasSequenceBranch = shared.hasSequenceBranch, TerminalChoiceMaximum = shared.TerminalChoiceMaximum, RepeatedChoiceMaximum = shared.RepeatedChoiceMaximum, AllMinimum = shared.AllMinimum, ClosedDefaultAttributeOptOut = shared.ClosedDefaultAttributeOptOut, Interleave = shared.Interleave, StrictSuffix = shared.StrictSuffix, namedStrictWildcard = shared.namedStrictWildcard, importedLaxLeafChoice = shared.importedLaxLeafChoice, assertEvenIntegerChild = shared.assertEvenIntegerChild, assertAscendingIntegers = shared.assertAscendingIntegers, globalBooleanAlternative = selector, singletonGlobalSelfReference = shared.singletonGlobalSelfReference,
                        repeatedGlobalSelfReference = shared.repeatedGlobalSelfReference,
                        recursiveIntChoice = shared.recursiveIntChoice, RecursiveChoiceDepth = shared.RecursiveChoiceDepth,
                        StringBranches = switchTable ? BindStringBranches(element, shared, Resolve) : [],
                        requiredMessage = required, siblingWildcard = shared.siblingWildcard, localLaxTail = shared.localLaxTail,
                        numericItemSelection = shared.numericItemSelection, orderAmounts = shared.orderAmounts,
                        repeatedAnySequence = shared.repeatedAnySequence,
                        integerDateSeries = shared.integerDateSeries,
                        nestedLaxSequence = shared.nestedLaxSequence, mixedLaxSelector = shared.mixedLaxSelector,
                        mixedLaxSeriesDepth = shared.mixedLaxSeriesDepth,
                        localKeys = shared.localKeys,
                        extendedComplexCapacity = shared.mixedLaxSeriesDepth == 0 && shared.localKeys is null
                            ? null : shared.extendedComplexCapacity };
            }
            else
            {
                var constraints = RootIdentityConstraints(element!);
                var complex = constraints.Length == 0 ? Single(element!, "complexType") : element!.Element(Xs + "complexType")!;
                Attributes(complex, "mixed", "defaultAttributesApply");
                var root = new NativeDeclaration(name, MixedComplexType(complex, null, key.NamespaceName), 1, 1, key.NamespaceName)
                    { IsNillable = nillableEmptyOwner };
                var attributeParticle = targetNamespace.Length == 0 && (constraints.Length == 0 &&
                    (string?)complex.Element(Xs + "sequence")?.Element(Xs + "element")?.Attribute("maxOccurs") == "unbounded" ||
                    constraints.Length > 0 && constraints[0].Name == Xs + "key" && (constraints.Length == 1 ||
                        constraints is [_, var paired] && paired.Name == Xs + "keyref"))
                    ? StringAttributeParticle(complex) : null;
                if (constraints is [var unique] && LocalStringUniqueChild(element!, unique) is { } localString)
                {
                    Check(identityNames.Add(Name(unique)), "Duplicate identity-constraint name.");
                    var declared = AnyTypeCompilation(localString).UseSimpleType();
                    var particle = ElementDeclaration(localString, Name(localString), declared, 1, int.MaxValue, "");
                    plan = new NativeDecimalSchema(root, [particle], [], limits)
                        { NestedProfile = true, localStringUnique = true };
                    constraints = [];
                }
                else if (IsScalarPair(complex) && schema.Attribute("defaultAttributes") is null &&
                    schema.Attribute("xpathDefaultNamespace") is null &&
                    (targetNamespace.Length == 0 || defaultForm == "qualified"))
                    plan = CompileScalarPair(complex, root, constraints, identityNames,
                        targetNamespace.Length == 0 ? stringType : decimalType, targetNamespace, limits);
                else if (attributeParticle is not null)
                {
                    Attributes(element, "name");
                    Attributes(complex);
                    Attributes(attributeParticle.Parent!);
                    var maximum = ScopedMaximum(attributeParticle);
                    NativeDecimalSchema row;
                    NativeDeclaration particle;
                    if (attributeParticle.Attribute("ref") is not null)
                    {
                        Attributes(attributeParticle, "ref", "maxOccurs");
                        var rowName = ResolveTypeName(attributeParticle, "ref");
                        Require(elementDefinitions.TryGetValue(rowName, out var definition),
                            "Unknown attribute row.", NativeDecimalUnsupportedReason.DeclarationShape);
                        Attributes(definition!, "name");
                        row = ResolveElement(rowName);
                        particle = new NativeDeclaration(row.Root.Name, row.Root.Type, 1, maximum,
                            referencedDeclaration: row.Root) { Container = row };
                    }
                    else
                    {
                        Attributes(attributeParticle, "name", "maxOccurs");
                        var body = Single(attributeParticle, "complexType");
                        Attributes(body);
                        var rowName = Name(attributeParticle);
                        row = Complex(body, new NativeDeclaration(rowName, MixedComplexType(body, null, ""), 1, 1));
                        particle = ElementDeclaration(attributeParticle, rowName, row.Root.Type, 1, maximum, "", row);
                    }
                    Require(row.AttributeUses is [{ MinOccurs: 1, ValueConstraint: null }, { MinOccurs: 0, ValueConstraint: null }] &&
                        row.AttributeUses.All(use => use.NamespaceUri == "") && row.Root.Type.ContentType?.IsString == true,
                        "Expected a required key and an optional reference on string content.", NativeDecimalUnsupportedReason.DeclarationShape);
                    plan = new NativeDecimalSchema(root, [particle], [], limits)
                        { NestedProfile = true, extendedComplexCapacity = ScalarSequenceOccurrenceLimit };
                }
                else if (Elements(schema).Count == 1 && schema.Attribute("defaultAttributes") is null &&
                    RepeatedStringContent(complex) is { } item && (constraints.Length == 0 ||
                        constraints is [_, var contentReference] && contentReference.Name == Xs + "keyref"))
                {
                    Attributes(element, "name");
                    Attributes(complex);
                    Attributes(item.Parent!, "maxOccurs");
                    Attributes(item, "name", "maxOccurs", "form");
                    var inline = Single(item, "complexType");
                    Attributes(inline);
                    var attribute = inline.Element(Xs + "simpleContent")!.Element(Xs + "extension")!.Element(Xs + "attribute")!;
                    Attributes(attribute, "name", "type", "use", "form");
                    Require(Form(attribute, "form", attributeForm) == "unqualified",
                        "String references require an unqualified attribute.", NativeDecimalUnsupportedReason.Attributes);
                    var ns = Form(item, "form", defaultForm) == "qualified" ? targetNamespace : "";
                    var child = Complex(inline, new NativeDeclaration(Name(item), MixedComplexType(inline, null, ns), 1, 1, ns));
                    var particle = ElementDeclaration(item, Name(item), child.Root.Type, 1, int.MaxValue, ns, child);
                    plan = new NativeDecimalSchema(root, [particle], [], limits)
                        { NestedProfile = true, extendedComplexCapacity = ScalarSequenceOccurrenceLimit };
                }
                else if (constraints.Length == 0 && targetNamespace.Length == 0 && IsDurationPair(complex, dayTimeOnly: true) ||
                    constraints is [_, var referenceConstraint] && referenceConstraint.Name == Xs + "keyref" &&
                    IsDurationPair(complex))
                {
                    Require(targetNamespace.Length == 0 && Elements(schema).Count == 1 &&
                        schema.Attribute("xpathDefaultNamespace") is null,
                        "Duration sequences require one unqualified root.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Attributes(element, "name");
                    Attributes(complex);
                    var sequence = Single(complex, "sequence");
                    Attributes(sequence);
                    var particles = Elements(sequence).ToArray();
                    foreach (var particle in particles) Attributes(particle, "name", "type", "minOccurs", "maxOccurs");
                    var uses = CompileParticles(particles, sharedBudget: true);
                    Require(uses[0].MinOccurs == 1 && uses[0].MaxOccurs == 1 && uses[1].MinOccurs <= 1 &&
                        uses[1].MaxOccurs == int.MaxValue && uses[0].ExpandedName != uses[1].ExpandedName &&
                        uses[0].Type.DurationKind == uses[1].Type.DurationKind && uses.All(use => use.Container is null &&
                            use.Type.DurationKind is NativeDurationKind.YearMonthDuration or NativeDurationKind.DayTimeDuration),
                        "Expected one duration target and repeated references.", NativeDecimalUnsupportedReason.DeclarationShape);
                    plan = new NativeDecimalSchema(root, uses, [], limits)
                    {
                        NestedProfile = true, sharedSequenceBudget = true, durationReferences = constraints.Length != 0
                    };
                }
                else if ((Elements(schema).Count == 1 || selfGroup is not null || element.Annotation<RecursiveIdGroup>() is not null) &&
                    schema.Attribute("defaultAttributes") is null &&
                    ReadOptionalGlobalSelfReference(element, targetNamespace, selfGroup) is { } recursive)
                {
                    Require(XName.Get(Name(recursive.Head), defaultForm == "qualified" ? targetNamespace : "") != root.ExpandedName,
                        "The required child must be distinct from the self-reference.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var group = element.Annotation<RecursiveIdGroup>();
                    plan = new NativeDecimalSchema(root, CompileParticles([recursive.Head]), [], limits)
                    {
                        NestedProfile = true,
                        optionalGlobalSelfReference = true,
                        recursiveIdGroup = group is not null,
                        CompiledAttributeWildcard = group?.Wildcard,
                        AttributeUses = CompileAttributes(group is null ? [recursive.Attribute] : [group.Reference, recursive.Attribute],
                            targetNamespace, attributeForm,
                            decimalType, stringType, booleanType, integerType, simple, cancellationToken)
                    };
                }
                else if (IsAttributeRowSequence(complex) && (constraints.Length == 0 || constraints.Length == 2))
                {
                    var particle = complex.Element(Xs + "sequence")!.Element(Xs + "element")!;
                    Attributes(complex);
                    Attributes(particle.Parent!);
                    Attributes(particle, "ref", "maxOccurs");
                    var row = ResolveElement(ResolveTypeName(particle, "ref"));
                    var maximum = ScopedMaximum(particle);
                    Require(row.Children.IsEmpty && row.AttributeUses.Length == 2 &&
                        row.AttributeUses.All(use => use.NamespaceUri == "" && use.MinOccurs == 0 &&
                            use.Type.Name == "string" && use.Type.NamespaceUri == Xs.NamespaceName),
                        "Expected two optional local string attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var use = new NativeDeclaration(row.Root.Name, row.Root.Type, 1, maximum, "",
                        referencedDeclaration: row.Root) { Container = row };
                    plan = new NativeDecimalSchema(root, [use], [], limits)
                        { NestedProfile = true, extendedComplexCapacity = ScalarSequenceOccurrenceLimit };
                }
                else if (integerTable is { } source && source.Owner.Parent?.Parent == complex && Elements(source.Owner).Count != 0)
                {
                    Attributes(element, "name");
                    Attributes(complex);
                    Attributes(source.Owner.Parent!);
                    Attributes(source.Owner, "name", "type");
                    var table = Resolve(ResolveTypeName(source.Owner));
                    var use = ElementDeclaration(source.Owner, Name(source.Owner), table.Root.Type, 1, 1, targetNamespace, table);
                    plan = new NativeDecimalSchema(root, [use], [], limits)
                    {
                        NestedProfile = true,
                        integerTableKey = BindIntegerTableKey(source.Owner, table.Children[0], targetNamespace, identityNames)
                    };
                }
                else plan = Complex(complex, root);
                Require(!nillableEmptyOwner || AdmitsLocalAttributeIdentityOwner(plan),
                    "The nillable attribute-key owner must be an empty type with one optional string attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                if (plan.scalarPair is not null) constraints = []; // Already bound with the particles.
                if (attributeParticle is not null && constraints.Length != 0)
                    plan.BindAttributeRowKey(element!, complex, constraints, identityNames);
                else if (constraints is [var constraint])
                {
                    if (plan.scalarChoiceUnionKey)
                    {
                        Attributes(element!, "name");
                        Attributes(constraint, "name", "id");
                        Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
                        _ = ReadIdentityConstraintId(constraint);
                    }
                    else if (IsQualifiedTableIdentity(complex, constraint, targetNamespace))
                        CompileQualifiedTableIdentity(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && FindLocalAttributeIdentityParticle(complex, constraint) is not null)
                        CompileLocalAttributeIdentity(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && IsLocalTypedSelfUnique(complex, constraint))
                        CompileLocalTypedSelfUnique(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && IsLocalStringSelfConstraint(complex, constraint))
                        CompileLocalStringSelfConstraint(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && IsLocalTableTupleUnique(complex, constraint))
                        CompileLocalTableTupleUnique(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && FindLocalIntegerContentUniqueField(complex, constraint) is not null)
                        CompileLocalIntegerContentUnique(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && IsNestedMixedKey(complex, constraint))
                        CompileNestedMixedKey(element!, complex, constraint, plan, identityNames);
                    else if (targetNamespace.Length == 0 && IsLocalStringFieldConstraint(complex, constraint))
                        CompileLocalStringFieldConstraint(element!, complex, constraint, plan, identityNames);
                    else
                        CompileRootIdentityConstraint(element!, complex, constraint, plan);
                }
                else if (constraints is [var keyConstraint, var reference] && reference.Name == Xs + "keyref")
                {
                    if (plan.durationReferences)
                        plan.BindDurationKeys(keyConstraint, reference, identityNames);
                    else if (IsNestedLaxIdentityOwner(complex))
                        plan.CompileNestedLaxIdentity(element!, keyConstraint, reference, ResolveElement, identityNames);
                    else if (RepeatedStringContent(complex) is not null)
                        CompileStringContentReference(element!, complex, keyConstraint, reference, plan, targetNamespace, identityNames);
                    else if (targetNamespace.Length == 0 && plan.Children.Length == 1 &&
                        complex.Element(Xs + "sequence")?.Element(Xs + "element")?.Attribute("ref") is not null &&
                        IsNestedAttributeReference(reference))
                        CompileNestedAttributeReference(element!, complex, keyConstraint, reference, plan, identityNames);
                    else if (plan.boundedStringTable && plan.Children.Length == 2)
                        CompileScalarSelfKey(element!, complex, keyConstraint, reference, plan, targetNamespace, identityNames);
                    else if (plan.boundedStringTable || IsAttributeRowSequence(complex))
                        CompileRootStringTuple(element!, complex, keyConstraint, reference, plan, identityNames);
                    else
                        CompileRootStringIdentityPair(element!, complex, keyConstraint, reference, plan, targetNamespace, identityNames);
                }
                else if (constraints.Length >= 2) CompileSharedRootKeys(element!, complex, constraints, plan);
            }
            Require(scalarRoot is not null || !HasValueConstraint(element!) || plan.optionalMixedSequence || plan.Root.ValueConstraint is { IsFixed: true },
                "Complex value constraints are outside the provided-content profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            NestedBudget(plan, cancellationToken); visitingElements.Remove(key); roots.Add(key, plan); return plan;
        }
        schema.AddAnnotation(new NativeElementDeclarations(ResolveElement,
            substitutionMembers.ToDictionary(pair => pair.Key, pair => pair.Value.ToImmutable())));

        NativeDecimalSchema? CompileTemporalAlternatives(XElement element)
        {
            if (targetNamespace.Length != 0 || element.Attribute("type") is null ||
                Elements(element) is not [var first, var second, var third, ..] ||
                first.Name != Xs + "alternative" || second.Name != Xs + "alternative" || third.Name != Xs + "alternative" ||
                !simple.TryGetValue(ResolveTypeName(element), out var fallback) || !IsTemporalUnion(fallback))
                return null;
            Attributes(element, "name", "type");
            NativeType? defaultType = null;
            var members = Elements(element);
            if (members.Count != 3)
            {
                Require(members.Count == 4 && members[3].Name == Xs + "alternative" &&
                    members[3].Attribute("type") is not null && ResolveTypeName(members[3]) == Xs + "gYearMonth" &&
                    Elements(members[3]).Count == 0, "Expected a final year-month alternative.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(members[3], "type");
                defaultType = fallback.UnionMembers.Single(member => member.Name == "gYearMonth");
            }
            var alternatives = ImmutableArray.CreateBuilder<InheritedScalarAlternative>(3);
            foreach (var alternative in new[] { first, second, third })
            {
                Attributes(alternative, "test", "type");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 1024, "Alternative test exceeds the native character ceiling.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                var name = ResolveTypeName(alternative);
                Require(match.Success && Elements(alternative).Count == 0 && name.Namespace == Xs &&
                    name.LocalName is "date" or "dateTime" or "time" &&
                    match.Groups["value"].Value == name.LocalName,
                    "Temporal alternatives require the admitted attribute comparisons and built-in types.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var member = fallback.UnionMembers.Single(type => type.Name == name.LocalName);
                alternatives.Add(new InheritedScalarAlternative(XName.Get(match.Groups["name"].Value), name.LocalName, member));
            }
            Require(alternatives.Select(branch => branch.Attribute).Distinct().Count() == 1 &&
                alternatives.Select(branch => branch.Type).Distinct().Count() == 3,
                "Temporal alternatives require one selector and three distinct branches.", NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(ElementDeclaration(element, Name(element), fallback, 1, 1, ""), [], [], limits)
                { temporalAlternatives = alternatives.MoveToImmutable(), DefaultGlobalAtomicAlternative = defaultType };
        }

        NativeDecimalSchema? CompileChapterAlternatives(XElement element)
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                element.Attribute("type") is not null ||
                Elements(element) is not [var first, var second, ..] ||
                first.Name != Xs + "alternative" || second.Name != Xs + "alternative" ||
                first.Element(Xs + "complexType") is null || second.Element(Xs + "complexType") is null)
                return null;

            var choices = Elements(element);
            var singleOwner = declarations.Length == 2;
            NativeDecimalSchema? defaultPlan = null;
            if (choices.Count == 3)
            {
                var fallback = choices[2];
                if (fallback.Name != Xs + "alternative") return null;
                if (singleOwner && fallback.Element(Xs + "complexType") is not null &&
                    fallback.Attribute("test") is null && fallback.Attribute("type") is null)
                {
                    Attributes(fallback);
                    var body = Single(fallback, "complexType");
                    Attributes(body);
                    var sequence = Single(body, "sequence");
                    Attributes(sequence);
                    var child = Single(sequence, "element");
                    Attributes(child, "name");
                    Require(IsAnyTypeElement(child), "Chapter default requires a single anyType child.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    var declaration = new NativeDeclaration(Name(element), MixedComplexType(body, null, ""), 1, 1, "");
                    defaultPlan = new NativeDecimalSchema(declaration, CompileParticles([child]), [], limits)
                        { NestedProfile = true };
                }
                else
                {
                    if (fallback.Attribute("type") is null || ResolveTypeName(fallback) != Xs + "error") return null;
                    Attributes(fallback, "type");
                    Require(Elements(fallback).Count == 0, "The chapter default requires an empty xs:error alternative.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                }
            }
            else if (!singleOwner || choices.Count != 2) return null;
            Attributes(element, "name");
            var alternatives = ImmutableArray.CreateBuilder<(string Value, NativeDecimalSchema Plan)>(2);
            var chapter = CompileAnyTypeTerminal(element, Name(element), 1, 1, "", limits);
            XName? selector = null;
            foreach (var alternative in new[] { first, second })
            {
                Attributes(alternative, "test");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 1024, "Alternative test exceeds the native character ceiling.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                var value = match.Groups["value"].Value;
                var attributeName = XName.Get(match.Success ? match.Groups["name"].Value : "_");
                Require(match.Success && value is "de" or "fr" && (selector is null || selector == attributeName),
                    "Chapter alternatives require the admitted comparisons on one attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                selector = attributeName;
                var complex = Single(alternative, "complexType");
                Attributes(complex);
                var members = Elements(complex);
                Require(members is [var sequence, ..] && sequence.Name == Xs + "sequence" &&
                    (singleOwner && members.Count == 1 || members.Count == 2 && members[1].Name == Xs + "attribute"),
                    "Expected a chapter sequence and an optional selector declaration.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(members[0]);
                var child = Single(members[0], "element");
                Attributes(child, "name");
                Require(Name(child) == value && IsAnyTypeElement(child), "Chapter branch requires its original anyType child.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                ImmutableArray<NativeDeclaration> uses = [];
                if (members.Count == 2)
                {
                    var use = members[1];
                    Attributes(use, "name", "type", "use", "form", "inheritable");
                    if (use.Attribute("inheritable") is { } flag)
                        Check(Collapse(flag.Value) is "true" or "1" or "false" or "0", "Invalid inheritable attribute flag.");
                    Require(Name(use) == attributeName.LocalName && Elements(use).Count == 0 &&
                        Collapse((string?)use.Attribute("use") ?? "optional") == "optional" &&
                        (use.Attribute("type") is null || ResolveTypeName(use) == Xs + "string" ||
                            ResolveTypeName(use) == Xs + "language"),
                        "Chapter branch requires its optional selector attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
                    uses = CompileAttributes([use], "", attributeForm, decimalType, stringType, booleanType, integerType,
                        simple, cancellationToken, inheritableAttribute: use,
                        implicitAttribute: use.Attribute("type") is null ? use : null);
                }
                var branchRoot = new NativeDeclaration(chapter.Root.Name, MixedComplexType(complex, null, ""), 1, 1, "");
                alternatives.Add((value, new NativeDecimalSchema(branchRoot, CompileParticles([child]), [], limits)
                    { NestedProfile = true, AttributeUses = uses }));
            }
            Require(alternatives[0].Value != alternatives[1].Value, "Chapter alternatives require distinct tests.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            chapter.chapterDefault = defaultPlan;
            chapter.implicitChapterDefault = choices.Count == 2;
            chapter.chapterSelector = selector;
            chapter.chapterAlternatives = alternatives.MoveToImmutable();
            return chapter;
        }

        NativeDecimalSchema CompileSelfIdentityConstraint(XElement element, XElement constraint)
        {
            Attributes(element, "name");
            Attributes(constraint, "name");
            var members = Elements(constraint);
            Require(members is [_, _] && members[0].Name == Xs + "selector" && members[1].Name == Xs + "field",
                "A self identity constraint requires one selector and one field.", NativeDecimalUnsupportedReason.DeclarationShape);
            foreach (var member in members)
            {
                Attributes(member, "xpath");
                var path = (string?)member.Attribute("xpath") ?? "";
                Require(path.Length <= 256, "Identity constraint path capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                Require(Collapse(path) == "." && Elements(member).Count == 0,
                    "The identity constraint selector and field must both be self steps.", NativeDecimalUnsupportedReason.DeclarationShape);
            }

            var name = Name(constraint);
            Check(identityNames.Add(name), "Duplicate identity-constraint name.");
            var plan = CompileAnyTypeTerminal(element, Name(element), 1, 1, targetNamespace, limits);
            plan.selfIdentityConstraint = XName.Get(name, targetNamespace);
            return plan;
        }

        void CompileSharedRootKeys(XElement element, XElement complex, XElement[] constraints, NativeDecimalSchema plan)
        {
            Attributes(element, "name");
            Attributes(complex);
            Require(plan.sharedSequenceBudget, "Multiple root keys require the admitted shared sequence.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var first = BindSharedRootKey(constraints[0], plan.Children);
            var second = BindSharedRootKey(constraints[1], plan.Children);
            Require(!ReferenceEquals(first.Owner, second.Owner), "The two root keys require distinct owners.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            plan.sharedRootKeys = [first, second];

            if (constraints.Length == 2) return;
            var third = constraints[2];
            if (third.Name == Xs + "keyref")
            {
                plan.sharedRootKeyReferences = [BindSharedRootKeyReference(third, plan)];
                return;
            }

            var attributeKey = BindSharedRootKey(third, plan.Children, allowAttribute: true);
            Require(attributeKey.Attribute is not null && ReferenceEquals(attributeKey.Owner, plan.Children[0]),
                "The third root key must select the first owner's integer attribute.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            plan.sharedRootKeys = [first, second, attributeKey];
            if (constraints.Length == 3) return;

            var firstReference = BindSharedRootKeyReference(constraints[3], plan);
            var secondReference = BindSharedRootKeyReference(constraints[4], plan);
            Require(firstReference.KeyIndex != secondReference.KeyIndex && firstReference.FieldOffset != secondReference.FieldOffset,
                "The two root references require distinct fields and targets.", NativeDecimalUnsupportedReason.DeclarationShape);
            plan.sharedRootKeyReferences = [firstReference, secondReference];
        }

        SharedRootKeyReference BindSharedRootKeyReference(XElement reference, NativeDecimalSchema plan)
        {
            Attributes(reference, "name", "refer");
            Check(identityNames.Add(Name(reference)), "Duplicate identity-constraint name.");
            Check(reference.Attribute("refer") is not null, "Key reference requires a refer QName.");
            var referencedName = ResolveTypeName(reference, "refer");
            var target = plan.sharedRootKeys.FirstOrDefault(key => key.Name == referencedName);
            Check(target is not null, "Key reference must name an identity constraint on the root.");
            var (owner, fieldOffset, _) = BindSharedIntegerField(reference, plan.Children);
            Require(ReferenceEquals(owner, plan.Children[1]) && ReferenceEquals(target!.Owner, plan.Children[0]),
                "Root key reference is outside the admitted owner scope.", NativeDecimalUnsupportedReason.DeclarationShape);
            return new SharedRootKeyReference(owner, fieldOffset, plan.sharedRootKeys.IndexOf(target!));
        }

        SharedRootKey BindSharedRootKey(XElement constraint, ImmutableArray<NativeDeclaration> owners,
            bool allowAttribute = false)
        {
            Attributes(constraint, "name");
            var name = Name(constraint);
            Check(identityNames.Add(name), "Duplicate identity-constraint name.");
            var (owner, fieldOffset, attribute) = BindSharedIntegerField(constraint, owners, allowAttribute);
            return new SharedRootKey(XName.Get(name, targetNamespace), owner, fieldOffset, attribute);
        }

        (NativeDeclaration Owner, int FieldOffset, NativeDeclaration? Attribute) BindSharedIntegerField(
            XElement constraint, ImmutableArray<NativeDeclaration> owners, bool allowAttribute = false)
        {
            var members = Elements(constraint);
            Require(members.Count == 2 && members[0].Name == Xs + "selector" && members[1].Name == Xs + "field",
                "Shared root key requires one selector and one field.", NativeDecimalUnsupportedReason.DeclarationShape);
            var selector = members[0];
            var field = members[1];
            Attributes(selector, "xpath");
            Attributes(field, "xpath");
            Require(Elements(selector).Count == 0 && Elements(field).Count == 0,
                "Shared root key requires plain selector and field declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
            var ownerName = ResolveIdentityConstraintName(selector, allowDescendantSelector: true);
            var owner = owners.FirstOrDefault(child => child.ExpandedName == ownerName);
            Require(owner is not null && owners.All(candidate =>
                    candidate.Container!.Children.All(child => child.ExpandedName != ownerName)),
                "Shared root key selector must select only one direct owner particle.", NativeDecimalUnsupportedReason.DeclarationShape);

            var container = owner!.Container!;
            var path = Collapse((string?)field.Attribute("xpath") ?? "");
            if (allowAttribute && path.StartsWith('@'))
            {
                var attribute = BindIdentityAttribute(path, container.AttributeUses);
                Require(attribute is { NamespaceUri: "", MinOccurs: 0, ValueConstraint: null, Type: { Name: "int" } attributeType } &&
                    attributeType.NamespaceUri == Xs.NamespaceName, "Shared root key requires the optional unqualified int attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                return (owner, 0, attribute);
            }

            var fieldName = ResolveIdentityConstraintName(field);
            var terminals = container.Children;
            var declaration = terminals.FirstOrDefault(child => child.ExpandedName == fieldName);
            Require(declaration?.Type is { Name: "int" } type && type.NamespaceUri == Xs.NamespaceName,
                "Shared root key field must select a required built-in int child.", NativeDecimalUnsupportedReason.DeclarationShape);
            return (owner, terminals.IndexOf(declaration!) + 1, null);
        }

        void CompileRootIdentityConstraint(XElement element, XElement complex, XElement constraint, NativeDecimalSchema plan)
        {
            Attributes(element, "name");
            Attributes(complex);
            Attributes(constraint, "name");
            Check(identityNames.Add(Name(constraint)), "Duplicate identity-constraint name.");
            Require(schema.Attribute("defaultAttributes") is null &&
                plan.Children is [{ IsNillable: false, ValueConstraint: null }],
                "Identity constraint requires one direct particle.", NativeDecimalUnsupportedReason.DeclarationShape);
            var sequence = Single(complex, "sequence");
            var local = Single(sequence, "element");
            Require(local.Attribute("ref") is null, "Identity constraint requires a local particle.", NativeDecimalUnsupportedReason.DeclarationShape);
            var child = plan.Children[0];
            var members = Elements(constraint);
            Require(members.Count is 2 or 3 && members[0].Name == Xs + "selector" &&
                members.Skip(1).All(field => field.Name == Xs + "field"),
                "Identity constraint requires one selector and one or two fields.", NativeDecimalUnsupportedReason.DeclarationShape);
            var selector = members[0];
            Attributes(selector, "xpath");
            if (IsSchemaDefaultIntegerKey(schema, complex, constraint, targetNamespace))
            {
                var keyContainer = child.Container;
                Require(keyContainer is not null && AdmitsSchemaDefaultKeySequence(local, keyContainer) &&
                    ResolveSchemaDefaultIdentityStep(selector, targetNamespace) == child.ExpandedName &&
                    ResolveSchemaDefaultIdentityStep(members[1], targetNamespace) == keyContainer.Children[1].ExpandedName,
                    "Key requires the bounded named sequence and its required integer field.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                plan.schemaDefaultIntegerKey = keyContainer!.Children[1];
                return;
            }

            var isKey = constraint.Name == Xs + "key";
            Require(Elements(selector).Count == 0 && ResolveIdentityConstraintName(selector, isKey) == child.ExpandedName,
                "Identity constraint requires a matching child selector.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (isKey)
            {
                CompileRootKey(local, child, members, plan);
                return;
            }

            if (members.Count == 2)
            {
                var field = members[1];
                Attributes(field, "xpath");
                Require(child.Container is null && ReferenceEquals(child.Type, integerType) &&
                    Elements(field).Count == 0 && Collapse((string?)field.Attribute("xpath") ?? "") == ".",
                    "Unique requires a direct built-in integer particle and self field.", NativeDecimalUnsupportedReason.DeclarationShape);
                plan.rootIntegerUnique = true;
                return;
            }

            var container = child.Container;
            Require(container is not null && AdmitsRepeatedNamedContent(local, container) &&
                container.AttributeWildcard is null && !container.ClosedDefaultAttributeOptOut,
                "Attribute uniqueness requires an admitted named attributed particle.", NativeDecimalUnsupportedReason.DeclarationShape);
            var firstPath = ReadIdentityField(members[1]);
            var secondPath = ReadIdentityField(members[2]);
            if (firstPath == "." || secondPath == ".")
            {
                Require(ReferenceEquals(child.Type.ContentType, integerType) && firstPath != secondPath,
                    "Unique self field requires built-in integer content and an integer attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var integerField = BindIdentityAttribute(firstPath == "." ? secondPath : firstPath, container!.AttributeUses);
                Require(ReferenceEquals(integerField.Type, integerType),
                    "Unique self field requires an integer attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
                plan.rootAttributeUnique = (integerField, null);
                return;
            }

            var first = BindIdentityAttribute(firstPath, container!.AttributeUses);
            var second = BindIdentityAttribute(secondPath, container.AttributeUses);
            Require(!ReferenceEquals(first, second),
                "Unique requires separate integer and string attribute fields.", NativeDecimalUnsupportedReason.DeclarationShape);
            plan.rootAttributeUnique = first.Type.IsInteger ? (first, second) : (second, first);
        }

        void CompileRootKey(XElement local, NativeDeclaration owner, List<XElement> members, NativeDecimalSchema plan)
        {
            var container = owner.Container;
            Require(container is not null && AdmitsRepeatedNamedSequence(local, container) &&
                container.Children.All(child => child.ExpandedName != owner.ExpandedName),
                "Key selector requires a sole named two-child sequence and cannot select a field child.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var terminals = container!.Children;
            int integerOffset = 0;
            int? textOffset = null;
            NativeDeclaration? attributeField = null;
            foreach (var field in members.Skip(1))
            {
                var path = ReadIdentityField(field);
                if (path.StartsWith('@'))
                {
                    Require(attributeField is null, "Key admits one integer attribute field.", NativeDecimalUnsupportedReason.DeclarationShape);
                    attributeField = BindIdentityAttribute(path, container.AttributeUses);
                    Require(ReferenceEquals(attributeField.Type, integerType),
                        "Key attribute field must have built-in integer type.", NativeDecimalUnsupportedReason.DeclarationShape);
                    continue;
                }
                var name = ResolveIdentityConstraintName(field);
                var offset = terminals[0].ExpandedName == name ? 1 : terminals[1].ExpandedName == name ? 2 : 0;
                Require(offset != 0, "Key field must select a required child.", NativeDecimalUnsupportedReason.DeclarationShape);
                if (ReferenceEquals(terminals[offset - 1].Type, integerType))
                {
                    Require(integerOffset == 0, "Key repeats the integer field.", NativeDecimalUnsupportedReason.DeclarationShape);
                    integerOffset = offset;
                }
                else
                {
                    Require(textOffset is null, "Key repeats the string field.", NativeDecimalUnsupportedReason.DeclarationShape);
                    textOffset = offset;
                }
            }
            Require(integerOffset != 0, "Key requires an integer child field.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(container.AttributeUses.IsEmpty || attributeField is not null,
                "Key on an attributed sequence must use its integer attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
            plan.rootKey = (integerOffset, textOffset, attributeField);
        }

        string ReadIdentityField(XElement field)
        {
            Attributes(field, "xpath");
            var path = Collapse((string?)field.Attribute("xpath") ?? "");
            Require(path.Length <= 256 && Elements(field).Count == 0,
                "Identity constraint field is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            return path;
        }

        NativeDeclaration BindIdentityAttribute(string path, ImmutableArray<NativeDeclaration> uses)
        {
            Require(path.Length > 1 && path[0] == '@',
                "Identity constraint field must name a direct unqualified attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
            var use = uses.FirstOrDefault(candidate => candidate.Name == path[1..]);
            Require(use is not null, "Identity constraint field must name a declared attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
            return use!;
        }

        NativeDecimalSchema? TryCompileOptionalNamedCycle()
        {
            if (targetNamespace.Length != 0 || schema.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                definitions.Count is < 2 or > 7 || Elements(schema).Count != definitions.Count + 1 ||
                declarations is not [var entry] || entry.Attributes().Any(a =>
                    !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type") ||
                entry.Attribute("type") is null || Elements(entry).Count != 0 ||
                !definitions.TryGetValue(ResolveTypeName(entry), out var firstTypeSource))
                return null;

            var firstEdges = ReadCycleEdges(firstTypeSource);
            if (firstEdges is null ||
                firstEdges.Select(edge => Name(edge)).Distinct(StringComparer.Ordinal).Count() != firstEdges.Count)
                return null;

            var firstName = XName.Get(Name(firstTypeSource));
            var firstType = MixedComplexType(firstTypeSource, firstName.LocalName, "");
            var targets = new Dictionary<XName, NativeDecimalSchema>();
            if (firstEdges is [var firstEdge, var secondEdge] && definitions.Count == 3)
            {
                var leftName = ResolveTypeName(firstEdge);
                var rightName = ResolveTypeName(secondEdge);
                if (leftName != rightName && leftName != firstName && rightName != firstName &&
                    definitions.TryGetValue(leftName, out var left) && definitions.TryGetValue(rightName, out var right) &&
                    BindAttributeTarget(leftName, left, null) is { } leftPlan &&
                    BindAttributeTarget(rightName, right, leftPlan.AttributeUses[0].ExpandedName) is { } rightPlan)
                {
                    targets.Add(leftName, leftPlan);
                    targets.Add(rightName, rightPlan);
                }
            }
            var forwardEdges = ImmutableArray.CreateBuilder<NativeDeclaration>(firstEdges.Count);
            foreach (var edge in firstEdges)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var targetName = ResolveTypeName(edge);
                if (!targets.TryGetValue(targetName, out var target))
                {
                    target = BindCycleTarget(targetName);
                    if (target is null) return null;
                    targets.Add(targetName, target);
                }

                forwardEdges.Add(new NativeDeclaration(Name(edge), target.Root.Type, 0, CycleMaximum(edge))
                    { Container = target });
            }
            if (targets.Count != definitions.Count - 1) return null;

            var global = new NativeDeclaration(Name(entry), firstType, 1, 1);
            var first = new NativeDecimalSchema(global, forwardEdges.MoveToImmutable(), [], limits)
            {
                NestedProfile = true,
                namedCycleRoot = true,
                NamedTypes = [.. simple.Values, firstType, .. targets.Values.Select(target => target.Root.Type)],
                DecimalType = decimalType,
                StringType = stringType,
                BooleanType = booleanType,
                IntegerType = integerType,
                maxStringCharacters = maxStringCharacters
            };
            first.roots = ImmutableDictionary<XName, NativeDecimalSchema>.Empty.Add(global.ExpandedName, first);
            first.PrepareInstanceTypes();
            return first;

            NativeDecimalSchema? BindAttributeTarget(XName name, XElement source, XName? countedAttribute)
            {
                var members = Elements(source);
                if (source.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
                    members.Count is < 2 or > 3 || members[0].Name != Xs + "sequence" ||
                    members[0].Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                    Elements(members[0]) is not [var edge] || !IsCycleEdge(edge) || ResolveTypeName(edge) != firstName)
                    return null;
                var use = members[1];
                if (use.Name != Xs + "attribute" || use.Attribute("name") is null ||
                    use.Attribute("type") is null || ResolveTypeName(use) != Xs + "string" ||
                    use.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" &&
                        a.Name != "type" && a.Name != "use") || Elements(use).Count != 0 ||
                    Collapse((string?)use.Attribute("use") ?? "optional") != "optional")
                    return null;
                var uses = CompileAttributes([use], targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                if (uses[0].ExpandedName == countedAttribute) return null;
                ImmutableArray<NativeStructuralAssertion> assertions = [];
                if (members.Count == 3)
                {
                    if (countedAttribute is null || members[2].Name != Xs + "assert" ||
                        members[2].Attribute("test") is not { Value.Length: <= 512 } expression ||
                        !expression.Value.TrimStart().StartsWith("count(", StringComparison.Ordinal))
                        return null;
                    assertions = CompileStructuralAssertions([members[2]], targetNamespace, assertionNamespace,
                        cancellationToken, countedAttribute: countedAttribute);
                }
                var type = MixedComplexType(source, name.LocalName, "");
                var backEdge = new NativeDeclaration(Name(edge), firstType, 0, CycleMaximum(edge));
                return new NativeDecimalSchema(new NativeDeclaration(name.LocalName, type, 1, 1), [backEdge], [], limits)
                {
                    NestedProfile = true, namedCycleBackEdge = true, AttributeUses = uses,
                    structuralAssertions = assertions
                };
            }

            NativeDecimalSchema? BindCycleTarget(XName name)
            {
                if (name == firstName || !definitions.TryGetValue(name, out var source))
                    return null;
                if (ReadCycleEdges(source, allowAssertion: true) is not null)
                    return BindCycleBase(name, source);
                if (source.Attributes().Any(attribute => !attribute.IsNamespaceDeclaration && attribute.Name != "name") ||
                    Elements(source) is not [var content] || content.Name != Xs + "complexContent" ||
                    Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
                    extension.Attribute("base") is null)
                    return null;

                Attributes(content);
                Attributes(extension, "base");
                var baseName = ResolveTypeName(extension, "base");
                if (baseName == firstName || !definitions.TryGetValue(baseName, out var baseSource))
                    return null;
                if (!targets.TryGetValue(baseName, out var basis))
                {
                    basis = BindCycleBase(baseName, baseSource);
                    if (basis is null) return null;
                    targets.Add(baseName, basis);
                }
                var assertions = basis.structuralAssertions;
                var members = Elements(extension);
                if (members.Count != 0)
                {
                    if (!assertions.IsEmpty || members is not [var assertion] || !TryBindCycleCount(assertion, out assertions))
                        return null;
                }
                var derivedType = new NativeType(name.LocalName, true, "", baseName: baseName, derivationBase: basis.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(name.LocalName, derivedType, 1, 1), basis.Children, [], limits)
                    { NestedProfile = true, namedCycleBackEdge = true, structuralAssertions = assertions };
            }

            NativeDecimalSchema? BindCycleBase(XName name, XElement source)
            {
                if (ReadCycleEdges(source, allowAssertion: true) is not [var returnEdge] ||
                    ResolveTypeName(returnEdge) != firstName)
                    return null;
                ImmutableArray<NativeStructuralAssertion> assertions = [];
                if (Elements(source) is [_, var assertion] && !TryBindCycleCount(assertion, out assertions))
                    return null;
                var type = MixedComplexType(source, name.LocalName, "");
                var backEdge = new NativeDeclaration(Name(returnEdge), firstType, 0, CycleMaximum(returnEdge));
                return new NativeDecimalSchema(new NativeDeclaration(name.LocalName, type, 1, 1), [backEdge], [], limits)
                    { NestedProfile = true, namedCycleBackEdge = true, structuralAssertions = assertions };
            }

            bool TryBindCycleCount(XElement assertion, out ImmutableArray<NativeStructuralAssertion> compiled)
            {
                compiled = [];
                if (assertion.Name != Xs + "assert" || assertion.Attribute("test") is not { Value.Length: <= 512 } test ||
                    AssertionNamespace(assertion, targetNamespace, assertionNamespace).Length != 0)
                    return false;
                foreach (var edge in firstEdges)
                {
                    var name = XName.Get(Name(edge));
                    for (var expected = 1; expected <= 2; expected++)
                    {
                        if (!NativeStructuralAssertion.MatchesDescendantCount(test.Value, name, expected)) continue;
                        compiled = CompileStructuralAssertions([assertion], targetNamespace, assertionNamespace,
                            cancellationToken, name, expected);
                        return true;
                    }
                }
                return false;
            }

            static int CycleMaximum(XElement edge) =>
                Collapse((string?)edge.Attribute("maxOccurs") ?? "1") == "unbounded"
                    ? int.MaxValue : Occurs(edge, "maxOccurs", 1);

            static List<XElement>? ReadCycleEdges(XElement definition, bool allowAssertion = false)
            {
                var members = Elements(definition);
                if (members.Count != 1 && (!allowAssertion || members is not [_, { Name.LocalName: "assert" } assertion] ||
                    assertion.Name != Xs + "assert"))
                    return null;

                var sequence = members[0];
                return definition.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                    sequence.Name == Xs + "sequence" &&
                    sequence.Attributes().All(a => a.IsNamespaceDeclaration) &&
                    Elements(sequence) is { Count: >= 1 and <= 3 } edges && edges.All(IsCycleEdge)
                    ? edges : null;
            }

            static bool IsCycleEdge(XElement particle) => particle.Name == Xs + "element" &&
                    particle.Attribute("name") is not null && particle.Attribute("type") is not null &&
                    particle.Attributes().All(a => a.IsNamespaceDeclaration ||
                        a.Name == "name" || a.Name == "type" || a.Name == "minOccurs" || a.Name == "maxOccurs") &&
                    Elements(particle).Count == 0 &&
                    Collapse((string?)particle.Attribute("minOccurs") ?? "") == "0" &&
                    Collapse((string?)particle.Attribute("maxOccurs") ?? "1") is "1" or "2" or "unbounded";
        }

        NativeDecimalSchema Resolve(XName name)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (named.TryGetValue(name, out var existing)) return existing;
            Require(definitions.TryGetValue(name, out var definition), "Unresolved complex type.", NativeDecimalUnsupportedReason.ValueType);
            Require(visiting.Add(name), "Recursive complex types are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(definition!, "name", "mixed", "abstract", "defaultAttributesApply");
            var plan = Complex(definition!, new NativeDeclaration(name.LocalName, MixedComplexType(definition!, name.LocalName, name.NamespaceName), 1, 1, name.NamespaceName));
            named.Add(name, plan);
            visiting.Remove(name);
            return plan;
        }

        XElement? FindRepeatedBase()
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                definitions.Count is < 1 or > 2 || Elements(schema).Count != definitions.Count + 1 ||
                declarations is not [var entry] || entry.Attribute("type") is null ||
                !definitions.TryGetValue(ResolveTypeName(entry), out var owner)) return null;

            var basis = owner;
            if (definitions.Count == 2)
            {
                if (Elements(owner) is not [var content] || content.Name != Xs + "complexContent" ||
                    Elements(content) is not [var step] || step.Attribute("base") is null ||
                    step.Name != Xs + "restriction" && step.Name != Xs + "extension" ||
                    !definitions.TryGetValue(ResolveTypeName(step, "base"), out basis) || basis == owner ||
                    step.Element(Xs + "sequence") is null) return null;
                // The existing extension path handles suffixes inherited from an open base.
                if (step.Name == Xs + "extension" && basis.Element(Xs + "openContent") is not null) return null;
            }
            if (basis.Element(Xs + "openContent") is { } open &&
                (string?)open.Element(Xs + "any")?.Attribute("processContents") != "lax") return null;
            if (basis.Element(Xs + "sequence") is not { } group || Elements(group) is not { Count: 3 } members ||
                !members.All(p => p.Name == Xs + "element" && IsAnyTypeElement(p) && p.Attribute("ref") is null) ||
                members[0].Attribute("maxOccurs") is null || (string?)members[0].Attribute("maxOccurs") == "1" ||
                members.Skip(1).Any(p => (string?)p.Attribute("minOccurs") != "0")) return null;
            return basis;
        }

        NativeDecimalSchema CompileRepeatedSequence(XElement complex, NativeDeclaration root, XElement basis)
        {
            var mixed = ReadMixedContent(basis);
            if (mixed) Attributes(complex, "name", "mixed");
            else Attributes(complex, "name");
            var source = complex;
            var restriction = false;
            if (complex != basis)
            {
                var content = Single(complex, "complexContent");
                if (mixed)
                {
                    Attributes(content, "mixed");
                    Require((content.Attribute("mixed") is null ? ReadMixedContent(complex) : ReadMixedContent(content)) &&
                        (content.Attribute("mixed") is null || complex.Attribute("mixed") is null || ReadMixedContent(complex)),
                        "Expected a mixed restriction of the optional base sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
                }
                else Attributes(content);
                source = Elements(content).Single();
                Attributes(source, "base");
                restriction = source.Name == Xs + "restriction";
            }

            var members = Elements(source);
            var sequence = members.Last();
            Require(sequence.Name == Xs + "sequence" && (members.Count == 1 ||
                members.Count == 2 && members[0].Name == Xs + "openContent"),
                "Expected a sequence with an optional leading suffix declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(sequence);
            var locals = Elements(sequence);
            var emptyRestriction = restriction && locals.Count == 0;
            Require((!mixed || complex == basis || emptyRestriction) && locals.Count == (complex == basis ? 3 : emptyRestriction ? 0 : 1) && locals.All(p => p.Name == Xs + "element" &&
                p.Attribute("ref") is null && IsAnyTypeElement(p) && Elements(p).Count == 0),
                "Expected local anyType sequence particles.", NativeDecimalUnsupportedReason.DeclarationShape);
            foreach (var local in locals) Attributes(local, "name", "type", "form", "minOccurs", "maxOccurs");
            var unbounded = complex == basis && (string?)locals[0].Attribute("maxOccurs") == "unbounded";
            var children = emptyRestriction ? ImmutableArray<NativeDeclaration>.Empty :
                CompileParticles(locals.ToArray(), unboundedAnyTypeParticle: unbounded ? locals[0] : null);
            NativeSuffixOpenContent? suffix = null;
            if (members.Count == 2)
            {
                var open = members[0];
                Attributes(open, "mode");
                var any = Single(open, "any");
                Attributes(any, "namespace", "processContents");
                var constraint = CompileStrictAttributeWildcard(any, targetNamespace, allowLax: true);
                Require(((string?)open.Attribute("mode") == "suffix" ||
                    emptyRestriction && Collapse((string?)open.Attribute("mode") ?? "interleave") == "interleave") && constraint is { IsLax: true, Mode: "enumeration" } &&
                    !constraint.Allows(""), "Expected a disjoint lax suffix namespace list.", NativeDecimalUnsupportedReason.DeclarationShape);
                suffix = new NativeSuffixOpenContent(constraint);
            }
            if (complex == basis)
            {
                var optionalBase = mixed || suffix is not null && definitions.Values.Any(definition =>
                    definition.Element(Xs + "complexContent")?.Element(Xs + "restriction")?.Element(Xs + "sequence") is { } group &&
                    Elements(group).Count == 0);
                Require(children[0].MinOccurs == (optionalBase ? 0 : 1) && (!mixed || suffix is not null) && children[0].MaxOccurs > 1 &&
                    children.Skip(1).All(p => p.MinOccurs == 0 && p.MaxOccurs == 1),
                    "Expected a required repeated particle and optional singletons.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
            else
            {
                var baseName = ResolveTypeName(source, "base");
                var inherited = Resolve(baseName);
                if (emptyRestriction)
                {
                    Require(suffix is not null && inherited.StrictSuffix is not null && inherited.Children.All(c => c.MinOccurs == 0),
                        "An empty restriction requires an emptiable open base.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Check(suffix!.NamespaceConstraint.Namespaces.All(inherited.StrictSuffix!.NamespaceConstraint.Allows),
                        "Restricted wildcard exceeds the base namespace set.");
                    var restrictedType = new NativeType(root.Type.Name, !mixed, root.Type.NamespaceUri, baseName: baseName,
                        derivationBase: inherited.Root.Type, isComplexRestriction: true, isMixed: mixed);
                    var interleaved = Collapse((string?)members[0].Attribute("mode") ?? "interleave") == "interleave";
                    return new NativeDecimalSchema(new NativeDeclaration(root.Name, restrictedType, 1, 1, root.NamespaceUri), [], [], limits)
                    {
                        NestedProfile = true,
                        Interleave = interleaved ? suffix.NamespaceConstraint : null,
                        StrictSuffix = interleaved ? null : suffix
                    };
                }
                var child = children[0];
                if (restriction)
                {
                    Require(suffix is null || inherited.StrictSuffix is not null,
                        "A restriction cannot introduce a suffix on a closed base.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Check(child.MinOccurs == 1 && child.MaxOccurs == 1 && child.ExpandedName == inherited.Children[0].ExpandedName &&
                        ReferenceEquals(child.Type, inherited.Children[0].Type),
                        "Restriction must preserve the required leading particle.");
                    Check(suffix is null || suffix.NamespaceConstraint.Namespaces.All(inherited.StrictSuffix!.NamespaceConstraint.Allows),
                        "Restricted wildcard exceeds the base namespace set.");
                }
                else
                {
                    Require(child.MinOccurs == 0 && child.MaxOccurs == 1 &&
                        inherited.Children.All(p => p.ExpandedName != child.ExpandedName),
                        "Extension requires a distinct optional singleton.", NativeDecimalUnsupportedReason.DeclarationShape);
                    children = inherited.Children.Add(child);
                }
                var derived = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                    derivationBase: inherited.Root.Type, isComplexRestriction: restriction);
                root = new NativeDeclaration(root.Name, derived, root.MinOccurs, root.MaxOccurs, root.NamespaceUri);
            }
            return new NativeDecimalSchema(root, children, [], limits)
                { NestedProfile = true, repeatedAnySequence = true, StrictSuffix = suffix };
        }

        // Keep the extension local to the two global declarations of the string table.
        NativeDecimalSchema? TryCompileAttributedLeaf(XElement complex, NativeDeclaration root)
        {
            if (complex.Parent != schema || targetNamespace.Length != 0 || root.NamespaceUri.Length != 0 ||
                declarations.Length != 2 || definitions.Count is not (2 or 3) ||
                schema.Attribute("defaultAttributes") is not null || schema.Attribute("finalDefault") is not null ||
                !declarations.Any(e => e.Element(Xs + "complexType")?.Element(Xs + "sequence") is { } sequence &&
                    Elements(sequence) is [var row] && row.Name == Xs + "element" && row.Attribute("ref") is not null))
                return null;

            var members = Elements(complex);
            NativeDecimalSchema? basis = null;
            if (members is [var content] && content.Name == Xs + "complexContent" &&
                Elements(content) is [var extension] && extension.Name == Xs + "extension" &&
                Elements(extension) is [var added] && OptionalString(added))
            {
                Attributes(content);
                Attributes(extension, "base");
                var baseName = ResolveTypeName(extension, "base");
                Require(definitions.TryGetValue(baseName, out var source) && Elements(source) is [var original] &&
                    OptionalString(original), "Expected one local string attribute on the base type.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                basis = Resolve(baseName);
                Require(basis.Root.Type.MixedContent == root.Type.MixedContent && basis.AttributeUses.Length == 1 &&
                    basis.AttributeExtension is null, "Expected one extension preserving the content variety.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                members = Elements(extension);
            }
            else if (!root.Type.MixedContent || members.Count is not (1 or 2) || !members.All(OptionalString))
                return null;

            Attributes(complex, "name", "mixed");
            var uses = CompileAttributes(members, targetNamespace, attributeForm, decimalType, stringType,
                booleanType, integerType, simple, cancellationToken);
            if (basis is not null)
            {
                Check(basis.AttributeUses[0].ExpandedName != uses[0].ExpandedName, "Duplicate extended attribute.");
                uses = basis.AttributeUses.AddRange(uses);
                var type = new NativeType(root.Type.Name, false, "", derivationBase: basis.Root.Type,
                    isMixed: root.Type.MixedContent) { EmptyContent = !root.Type.MixedContent };
                root = new NativeDeclaration(root.Name, type, 1, 1);
            }
            var plan = new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, AttributeUses = uses };
            attributedLeaves.Add(plan);
            if (basis is not null) basis.AttributeExtension = plan;
            return plan;

            static bool OptionalString(XElement use) =>
                use.Name == Xs + "attribute" && use.Attribute("name") is not null &&
                use.Attribute("type") is not null && ResolveTypeName(use) == Xs + "string" &&
                use.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type");
        }

        bool IsOrderAddressPair(XElement billing, XElement shipping, XName contact, XName price)
        {
            var key = ResolveTypeName(billing);
            if (ResolveTypeName(shipping) != key || !definitions.TryGetValue(key, out var address) ||
                Elements(address) is not [var sequence] || sequence.Name != Xs + "sequence") return false;
            var fields = Elements(sequence);
            if (fields.Count != 6) return false;
            Attributes(address, "name");
            Attributes(sequence);
            XName? location = null;
            for (var index = 0; index < fields.Count; index++)
            {
                var field = fields[index];
                if (field.Name != Xs + "element" || field.HasElements || field.Attribute("name") is null ||
                    field.Attribute("type") is null || Occurs(field, "minOccurs", 1) != 0 ||
                    Occurs(field, "maxOccurs", 1) != 1) return false;
                Attributes(field, "name", "type", "minOccurs", "maxOccurs");
                var type = ResolveTypeName(field);
                if (index == 2) location = type;
                if (type != (index < 2 ? Xs + "string" : location)) return false;
            }
            return location != contact && location != price && schema.Elements(Xs + "simpleType").Any(t =>
                XName.Get(Name(t)) == location && Elements(t) is [var restriction] &&
                restriction.Name == Xs + "restriction" && restriction.Attribute("base") is not null &&
                ResolveTypeName(restriction, "base") == Xs + "string");
        }

        XElement? OrderCollection(XElement entry)
        {
            if (entry.HasElements || entry.Attribute("type") is null ||
                !definitions.TryGetValue(ResolveTypeName(entry), out var order)) return null;
            var body = order;
            if (definitions.Count == 8 && types.Length == 11 &&
                Elements(order) is [var content] && content.Name == Xs + "complexContent" &&
                Elements(content) is [var extension] && extension.Name == Xs + "extension" &&
                extension.Attribute("base") is not null &&
                definitions.TryGetValue(ResolveTypeName(extension, "base"), out var basis) &&
                Elements(basis).Count <= 3)
            {
                var rules = Elements(basis);
                if (rules.Count != 0)
                {
                    if (assertionNamespace.Length != 0 || rules.Any(r => r.Name != Xs + "assert" ||
                        r.Attribute("test") is null || Elements(r).Count != 0)) return null;
                    orderRuleBase = basis;
                }
                Attributes(basis, "name");
                Attributes(content);
                Attributes(extension, "base");
                body = extension;
            }
            if (Elements(body) is not [var sequence, ..] || sequence.Name != Xs + "sequence") return null;
            var fields = Elements(sequence);
            if (body != order)
            {
                if (fields.Count != 8) return null;
                orderExtension = body;
            }
            else if ((fields.Count, definitions.Count, types.Length) is not ((5, 5, 7) or (6, 6, 8) or (8, 7, 10)))
                return null;
            if (fields.Count >= 6)
            {
                if (fields[0].Name != Xs + "element" || fields[0].Attribute("type") is null ||
                    !definitions.TryGetValue(ResolveTypeName(fields[0]), out var buyer) ||
                    Elements(buyer) is not [var choice] || choice.Name != Xs + "choice" ||
                    choice.Element(Xs + "sequence") is not { } names || Elements(names).Count != 3 ||
                    Occurs(choice, "minOccurs", 1) != 1 || Occurs(choice, "maxOccurs", 1) != 1) return null;
                orderBuyer = buyer;
            }
            var contact = fields[^5];
            var collection = fields[^4];
            var tax = fields[^3];
            var bill = fields[^2];
            var currency = fields[^1];
            var members = Elements(body);
            if (members.Count > 1)
            {
                if (members is not [_, var id] || id.Name != Xs + "attribute" || id.HasElements ||
                    (string?)id.Attribute("use") != "required" || id.Attribute("type") is null ||
                    ResolveTypeName(id) != Xs + "string") return null;
                Attributes(id, "name", "type", "use");
            }
            Attributes(entry, "name", "type");
            Attributes(order, "name");
            Attributes(sequence);
            foreach (var field in Elements(sequence))
            {
                if (field.Name != Xs + "element" || field.HasElements ||
                    field.Attribute("type") is null || field.Attribute("name") is null) return null;
                Attributes(field, "name", "type");
            }
            var price = ResolveTypeName(tax);
            var email = ResolveTypeName(contact);
            var simpleTypes = schema.Elements(Xs + "simpleType");
            if (ResolveTypeName(currency) != Xs + "string" || ResolveTypeName(bill) != price || price == email ||
                !simpleTypes.Any(t => XName.Get(Name(t)) == email)) return null;
            if (fields.Count == 8 && !IsOrderAddressPair(fields[1], fields[2], email, price)) return null;
            orderPrice = simpleTypes.SingleOrDefault(t => XName.Get(Name(t)) == price);
            if (orderPrice is null || NumericWrapperParticle(collection, definitions.Count - 1,
                alternatives: true) is not { } particle) return null;
            if (orderRuleBase is null) return particle;

            var assertions = Elements(orderRuleBase);
            foreach (var assertion in assertions) Attributes(assertion, "test");
            var address = definitions[ResolveTypeName(fields[1])];
            var parts = Elements(Single(address, "sequence"));
            addressRule = NativeStructuralAssertion.TryAddressPair(assertions[0], Name(fields[1]), Name(fields[2]),
                Name(parts[0]), Name(parts[2]), Name(parts[5]));
            var next = addressRule is null ? 0 : 1;
            if (next == assertions.Count) return particle;
            if (!definitions.TryGetValue(ResolveTypeName(particle), out var item) ||
                Elements(item) is not [var first, var second] || !IsNumericPair(orderPrice, first, second))
                return null;
            var priceUse = ResolveTypeName(first) == price ? first : second;
            var sum = $"sum({Name(collection)}/{Name(particle)}/@{Name(priceUse)})";
            bool Take(string expected)
            {
                if (next == assertions.Count || assertions[next].Attribute("test")?.Value is not { Length: <= 512 } text ||
                    Collapse(text) != expected) return false;
                next++;
                return true;
            }
            var checkTax = Take($"{Name(tax)} = {sum} * 0.1");
            var checkBill = Take($"{Name(bill)} = {sum} + {Name(tax)}");
            if (next != assertions.Count) return null;
            amounts = new OrderAmounts(XName.Get(Name(priceUse)), checkTax, checkBill);
            return particle;
        }

        XElement? FindNumericSelection()
        {
            if (targetNamespace.Length != 0 || declarations is not [var entry] ||
                schema.Attributes().Any(a => !a.IsNamespaceDeclaration) || Elements(schema).Count != types.Length + 1 ||
                !schema.Descendants(Xs + "alternative").Any() ||
                (definitions.Count is 3 or 4 && types.Length == definitions.Count + 1
                    ? NumericWrapperParticle(entry, 3, alternatives: true)
                    : OrderCollection(entry)) is not { } particle ||
                Elements(particle) is not [var test, var fallback] || test.Name != Xs + "alternative" ||
                fallback.Name != Xs + "alternative" || Elements(test).Count != 0 || Elements(fallback).Count != 0 ||
                test.Attribute("type") is null || fallback.Attribute("type") is null || fallback.Attribute("test") is not null ||
                !definitions.TryGetValue(ResolveTypeName(test), out var shortType) ||
                !definitions.TryGetValue(ResolveTypeName(fallback), out var longType) ||
                StringRowExtension(longType) is not { } longExtension ||
                shortType.Element(Xs + "complexContent")?.Element(Xs + "extension") is not { } shortExtension ||
                Elements(shortExtension) is not [var selector] || !OptionalNumericMember(selector) ||
                ResolveTypeName(selector) != Xs + "string" ||
                Collapse((string?)test.Attribute("test") ?? "") != "@" + Name(selector)) return null;

            Attributes(particle, "name", "type", "minOccurs", "maxOccurs");
            Attributes(test, "test", "type");
            Attributes(fallback, "type");
            var declared = ResolveTypeName(particle);
            Require(ResolveTypeName(shortExtension, "base") == declared &&
                ResolveTypeName(longExtension, "base") == declared,
                "Numeric alternatives must directly extend the declared type.", NativeDecimalUnsupportedReason.ValueType);
            return particle;
        }

        NativeDecimalSchema CompileNumericSelection(NativeDeclaration root, XElement particle)
        {
            var alternatives = Elements(particle);
            var basis = Resolve(ResolveTypeName(particle));
            var present = Resolve(ResolveTypeName(alternatives[0]));
            var absent = Resolve(ResolveTypeName(alternatives[1]));
            Require(ReferenceEquals(present.Root.Type.DerivationBase, basis.Root.Type) &&
                ReferenceEquals(absent.Root.Type.DerivationBase, basis.Root.Type) &&
                present.AttributeUses.Length == 3 && absent.Children.Length == 1,
                "Expected numeric item extensions.", NativeDecimalUnsupportedReason.DeclarationShape);
            var selector = present.AttributeUses[^1].Name;
            var item = ElementDeclaration(particle, Name(particle), basis.Root.Type, 1, SequenceMaximum(particle, true),
                "", basis, [new NativeLocalTypeAlternative(selector, present), new NativeLocalTypeAlternative("", absent)]);
            return new NativeDecimalSchema(root, [item], [], limits) { NestedProfile = true, numericItemSelection = true };
        }

        XElement? NumericExtensionParticle(XElement derived)
        {
            if (targetNamespace.Length != 0 || derived.Parent != schema || declarations is not [var entry] ||
                definitions.Count is not (2 or 3) || types.Length != definitions.Count + 1 ||
                Elements(schema).Count != types.Length + 1 || derived.Element(Xs + "complexContent") is null)
                return null;

            if (definitions.Count == 2 && entry.Attribute("type") is not null)
                return StringRowExtension(derived) is not null ? entry : null;

            return NumericWrapperParticle(entry, 2);
        }

        XElement? NumericWrapperParticle(XElement entry, int itemTypes, bool alternatives = false)
        {
            XElement owner;
            if (definitions.Count == itemTypes + 1 && entry.Attribute("type") is not null && !entry.HasElements &&
                definitions.TryGetValue(ResolveTypeName(entry), out var namedOwner))
                owner = namedOwner;
            else if (definitions.Count == itemTypes && entry.Attribute("type") is null &&
                Elements(entry) is [var inline] && inline.Name == Xs + "complexType")
                owner = inline;
            else return null;

            if (entry.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type") ||
                owner.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
                Elements(owner) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                sequence.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                Elements(sequence) is not [var particle] || particle.Name != Xs + "element" ||
                particle.Attribute("name") is null || particle.Attribute("type") is null || particle.HasElements != alternatives ||
                !int.TryParse((string?)particle.Attribute("minOccurs") ?? "1", NumberStyles.None,
                    CultureInfo.InvariantCulture, out var minimum) || minimum != 1 ||
                (string?)particle.Attribute("maxOccurs") != "unbounded" &&
                (!int.TryParse((string?)particle.Attribute("maxOccurs") ?? "1", NumberStyles.None,
                    CultureInfo.InvariantCulture, out var maximum) || maximum is < 1 or > ScalarSequenceOccurrenceLimit))
                return null;
            return particle;
        }

        bool IsUnboundedNumericItem(XElement local, NativeDecimalSchema container)
        {
            if (targetNamespace.Length != 0 || declarations is not [var entry] ||
                (string?)local.Attribute("maxOccurs") != "unbounded" || local.Attribute("type") is null ||
                local.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name" && a.Name != "type" &&
                    a.Name != "minOccurs" && a.Name != "maxOccurs") ||
                schema.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                types.Length != definitions.Count + 1 || Elements(schema).Count != types.Length + 1 ||
                !definitions.TryGetValue(ResolveTypeName(local), out var item) ||
                item.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
                schema.Element(Xs + "simpleType") is not { } numeric) return false;

            if (item.Element(Xs + "complexContent") is not null)
                return NumericWrapperParticle(entry, 2) == local &&
                    container.Root.Type.DerivationBase is { EmptyContent: true, Name: not null } basis &&
                    definitions.TryGetValue(XName.Get(basis.Name), out var original) &&
                    Elements(original) is [var quantity, var price] && IsNumericPair(numeric, quantity, price);
            if (NumericWrapperParticle(entry, 1) != local) return false;
            var members = Elements(item);
            if (members is [var first, var second]) return IsNumericPair(numeric, first, second);
            if (members is not [var head, var middle, var last]) return false;
            if (head.Name == Xs + "sequence")
                return head.Attributes().All(a => a.IsNamespaceDeclaration) && Elements(head) is [var leaf] &&
                    IsBareStringLeaf(leaf, false) && IsNumericPair(numeric, middle, last);
            return OptionalNumericMember(last) && ResolveTypeName(last) == Xs + "string" &&
                IsNumericPair(numeric, head, middle);
        }

        NativeDecimalSchema Complex(XElement complex, NativeDeclaration root)
        {
            if (numericSelection is not null)
            {
                if (complex == orderRuleBase)
                {
                    var basis = new NativeType(root.Type.Name, false, root.Type.NamespaceUri) { EmptyContent = true };
                    return new NativeDecimalSchema(new NativeDeclaration(root.Name, basis, 1, 1, root.NamespaceUri),
                        [], [], limits)
                    {
                        NestedProfile = true, structuralAssertions = addressRule is null ? [] : [addressRule],
                        orderAmounts = amounts
                    };
                }
                if (complex == numericSelection.Parent!.Parent)
                    return CompileNumericSelection(root, numericSelection);
                if (complex.Parent == schema && complex.Element(Xs + "complexContent") is not null)
                {
                    var branch = Elements(numericSelection).FirstOrDefault(a => ResolveTypeName(a) == root.ExpandedName);
                    if (branch is not null)
                    {
                        var selected = TryCompileNumericBaseExtension(complex, schema, branch, definitions, Resolve,
                            decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, orderPrice);
                        Require(selected is not null, "Unsupported numeric alternative extension.",
                            NativeDecimalUnsupportedReason.DeclarationShape);
                        return selected!;
                    }
                }
            }
            if (NumericExtensionParticle(complex) is { } numericParticle &&
                TryCompileNumericBaseExtension(complex, schema, numericParticle, definitions, Resolve, decimalType,
                    stringType, booleanType, integerType, simple, limits, cancellationToken) is { } numericRow)
                return numericRow;

            if (inheritedReference is not null && inheritedReference.Parent?.Parent == complex)
            {
                var use = CompileElementReference(inheritedReference, allowComplex: true,
                    allowExtendedSequence: true, allowInheritedAnyType: true)!;
                return new NativeDecimalSchema(root, [use], [], limits)
                    { NestedProfile = true, extendedComplexCapacity = Math.Min(use.MaxOccurs, ScalarSequenceOccurrenceLimit) };
            }
            if (TryCompileAttributedLeaf(complex, root) is { } attributedLeaf) return attributedLeaf;
            if (root.Type.MixedContent && targetNamespace.Length == 0 && schema.Attribute("defaultAttributes") is null &&
                complex.Parent is { } leaf && leaf.Parent is { } rowSequence && rowSequence.Name == Xs + "sequence" &&
                rowSequence.Parent is { } owner && IsMixedAttributeLeaf(leaf) &&
                (owner.Parent == schema && owner.Name == Xs + "complexType" && owner.Attribute("name") is not null &&
                    Elements(owner).Count == 1 && Elements(rowSequence) is [var prefix, var last] && last == leaf &&
                    IsBareStringLeaf(prefix, false) ||
                 owner.Parent?.Parent is { } derived && derived.Parent == schema && MixedRowExtension(derived) == owner))
            {
                var uses = CompileAttributes(Elements(complex), "", attributeForm, decimalType, stringType,
                    booleanType, integerType, simple, cancellationToken);
                Require(uses.Length == 1 && uses[0].NamespaceUri.Length == 0,
                    "Expected one local mixed child attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
                return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, AttributeUses = uses };
            }
            if (repeatedBase is not null && complex.Parent == schema)
                return CompileRepeatedSequence(complex, root, repeatedBase);
            if (complex.Parent?.Parent == schema && targetNamespace.Length == 0 &&
                schema.Attribute("defaultAttributes") is null && declarations.Length == 1 && definitions.Count == 3 &&
                Elements(complex) is [var choiceSeries] && choiceSeries.Name == Xs + "sequence" &&
                Elements(choiceSeries) is [var choiceItem] && choiceItem.Name == Xs + "element" &&
                HasSimpleContentChoices(choiceItem))
            {
                Attributes(complex);
                Attributes(choiceSeries);
                return CompileSimpleContentChoices(root, choiceItem);
            }
            if (complex.Parent == schema && targetNamespace.Length == 0 && Elements(schema).Count == 2 &&
                schema.Attribute("defaultAttributes") is null && complex.Attribute("name") is not null &&
                Elements(complex) is [var closedSeries] && IsIntegerDateSeries(closedSeries) &&
                Elements(closedSeries).Any(particle => (string?)particle.Attribute("maxOccurs") == "unbounded"))
            {
                Attributes(complex, "name");
                Attributes(closedSeries);
                var series = CompileParticles(Elements(closedSeries).ToArray(), sharedBudget: true);
                return new NativeDecimalSchema(root, series, [], limits)
                    { NestedProfile = true, integerDateSeries = true };
            }
            if (scopedShape is { } shape)
            {
                var ns = defaultForm == "qualified" ? targetNamespace : "";
                if (complex == shape.Type)
                {
                    Attributes(complex, "name");
                    var item = shape.Item;
                    Attributes(item.Parent!, "maxOccurs");
                    Attributes(item, "name");
                    var inline = Single(item, "complexType");
                    Attributes(inline);
                    var container = Complex(inline, new NativeDeclaration(Name(item), MixedComplexType(inline, null, ns), 1, 1, ns));
                    var particle = ElementDeclaration(item, Name(item), container.Root.Type, 1,
                        ScopedMaximum(item.Parent!), ns, container);
                    return new NativeDecimalSchema(root, [particle], [], limits)
                        { NestedProfile = true, extendedComplexCapacity = ScalarSequenceOccurrenceLimit };
                }
                if (complex == shape.Choice.Parent)
                {
                    Attributes(complex);
                    Attributes(shape.Choice, "maxOccurs");
                    var shared = Resolve(ResolveTypeName(shape.First));
                    var branches = new[] { shape.First, shape.Second };
                    foreach (var branch in branches) Attributes(branch, "name", "type");
                    Check(Name(shape.First) != Name(shape.Second), "Choice names must be distinct.");
                    var particles = branches.Select(branch => ElementDeclaration(branch, Name(branch),
                        shared.Root.Type, 1, 1, ns, shared)).ToImmutableArray();
                    return new NativeDecimalSchema(root, particles, [], limits)
                    {
                        NestedProfile = true, ChoiceMinimum = 1, RepeatedChoiceMaximum = ScopedMaximum(shape.Choice),
                        scopedChoice = true, scopedKey = BindScopedKeys(shape, shared.Children[0], targetNamespace, identityNames)
                    };
                }
            }
            if (hasMixedLaxBase && schema.Attribute("defaultAttributes") is null &&
                TryCompileMixedLax(complex, root) is { } mixedLax)
            {
                NestedBudget(mixedLax, cancellationToken);
                return mixedLax;
            }

            if (stringSwitch is { } switchSource && complex.Parent == schema && complex != switchSource.Basis)
                return CompileSwitchRestriction(complex, root, switchSource,
                    Resolve(XName.Get(Name(switchSource.Basis), targetNamespace)), stringType, limits,
                    uses => CompileAttributes(uses, targetNamespace, attributeForm, decimalType, stringType,
                        booleanType, integerType, simple, cancellationToken));

            if (messageShape is { } messages)
            {
                if (complex == messages.Required)
                    return CompileMessageRestriction(messages, root, Resolve(XName.Get(Name(messages.Basis), targetNamespace)), limits);
                if (complex.Parent == messages.Wrapper)
                    return CompileMessageSeries(complex, root, ResolveElement(XName.Get(Name(messages.Message), targetNamespace)), limits);
            }

            if (numericRecord is not null)
                return CompileNumericRecord(numericRecord, complex, root, limits, Resolve,
                    uses => CompileAttributes(uses, targetNamespace, attributeForm, decimalType, stringType,
                        booleanType, integerType, simple, cancellationToken, allowExplicitAnySimpleType: true));

            if (integerRecord is { } integerModel)
                return CompileIntegerRecord(complex, root, integerModel.Basis, integerModel.Use);

            if (recordUse is not null)
                return CompileRecordSequence(complex, root, recordUse);

            if (alternativeUse is not null)
            {
                var alternativePlan = floatingUse is null && definitions[alternativeBase!].Element(Xs + "simpleContent") is not null
                    ? CompileConstructorOwner(complex, root, alternativeUse, alternativeBase!)
                    : CompileLexicalAlternativeOwner(complex, root, alternativeUse, alternativeBase!);
                NestedBudget(alternativePlan, cancellationToken);
                return alternativePlan;
            }

            if (complex.Annotation<NativeSuffixOpenContent>() is not null)
                return CompileComplex(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                    decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, anonymousSimple,
                    maxStringCharacters: maxStringCharacters, patternCompilation: patternCompilation);

            var apply = ReadDefaultAttributesApply(complex);
            var plan = ApplyDefaultAttributeUses(complex, ComplexCore(complex, root), apply, cancellationToken);
            NestedBudget(plan, cancellationToken);
            return plan;
        }

        NativeDecimalSchema CompileSimpleContentChoices(NativeDeclaration root, XElement item)
        {
            Attributes(item, "name", "type", "minOccurs", "maxOccurs");
            var min = Occurs(item, "minOccurs", 1);
            var max = SequenceMaximum(item, true);
            Require(min is 0 or 1 && max >= 1, "Expected a positive simple-content maximum.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var choices = Elements(item);
            Attributes(choices[3], "type");
            Require(Elements(choices[3]).Count == 0, "Expected an empty error default.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var table = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>(3);
            var kinds = new HashSet<string>(StringComparer.Ordinal);
            NativeDeclaration? selector = null;
            foreach (var choice in choices.Take(3))
            {
                Attributes(choice, "test", "type");
                var test = (string?)choice.Attribute("test") ?? "";
                Require(choice.Name == Xs + "alternative" && Elements(choice).Count == 0 && test.Length <= 128,
                    "Expected a named alternative with a bounded test.", NativeDecimalUnsupportedReason.DeclarationShape);
                var match = InheritedAttributeEquality.Match(test);
                Require(match.Success, "Expected a literal attribute comparison.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var branch = Resolve(ResolveTypeName(choice));
                Require(branch.Root.Type is { IsComplexRestriction: false, ContentType: { } content } &&
                    content.NamespaceUri == Xs.NamespaceName && content.Name is "int" or "decimal" or "string" &&
                    kinds.Add(content.Name) && branch.AttributeWildcard is null &&
                    branch.AttributeUses is [{ NamespaceUri: "", MinOccurs: 1, ValueConstraint: null } use] &&
                    use.Name == match.Groups["name"].Value && ReferenceEquals(use.Type, stringType) &&
                    !ReferenceEquals(use, use.CanonicalDeclaration) && use.CanonicalDeclaration.ValueConstraint is null,
                    "Expected int, decimal and string extensions with a required global string selector.",
                    NativeDecimalUnsupportedReason.ValueType);
                var global = branch.AttributeUses[0].CanonicalDeclaration;
                selector ??= global;
                Require(ReferenceEquals(selector, global), "All alternatives must reference the same selector.",
                    NativeDecimalUnsupportedReason.Attributes);
                table.Add(new NativeLocalTypeAlternative(match.Groups["value"].Value, branch));
            }
            var fallback = CompileAnyTypeTerminal(item, Name(item), 1, 1, "", limits);
            var child = ElementDeclaration(item, Name(item), fallback.Root.Type, min, max, "", fallback, table.MoveToImmutable());
            return new NativeDecimalSchema(root, [child], [], limits)
            {
                NestedProfile = true, lexicalSelector = selector!.ExpandedName, simpleContentErrorDefault = true,
                extendedComplexCapacity = ScalarSequenceOccurrenceLimit
            };
        }

        NativeDecimalSchema CompileIntegerRecord(XElement complex, NativeDeclaration root, XElement basis, XElement use)
        {
            if (complex == basis)
            {
                Attributes(basis, "name");
                var sequence = basis.Element(Xs + "sequence")!;
                Attributes(sequence);
                var attribute = basis.Element(Xs + "attribute")!;
                Attributes(attribute, "name", "type", "use");
                Require(Elements(attribute).Count == 0, "Record selector must be a bare string attribute.",
                    NativeDecimalUnsupportedReason.Attributes);
                var uses = CompileAttributes([attribute], targetNamespace, attributeForm, decimalType, stringType,
                    booleanType, integerType, simple, cancellationToken);
                return new NativeDecimalSchema(root, CompileParticles(Elements(sequence).ToArray()), [], limits)
                    { NestedProfile = true, AttributeUses = uses };
            }
            if (complex.Parent == schema)
            {
                Attributes(complex, "name");
                var content = Single(complex, "complexContent");
                Attributes(content);
                var extension = Single(content, "extension");
                Attributes(extension, "base");
                var baseName = ResolveTypeName(extension, "base");
                var members = Elements(extension);
                Require(definitions.GetValueOrDefault(baseName) == basis && members.Count is >= 1 and <= 3 &&
                    members[0].Name == Xs + "sequence" && Elements(members[0]) is [var field] && PositiveField(field),
                    "Expected a direct extension adding one positive integer.", NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(members[0]);
                var inherited = Resolve(baseName);
                var fields = inherited.Children.AddRange(CompileParticles(Elements(members[0]).ToArray()));
                Require(fields.Select(child => child.ExpandedName).Distinct().Count() == fields.Length,
                    "Record fields must be distinct.", NativeDecimalUnsupportedReason.DeclarationShape);
                var attribute = inherited.AttributeUses.Single().ExpandedName;
                var rules = members.Skip(1).Select(a => BindConditionalFields(a, attribute, fields, assertionNamespace)).ToImmutableArray();
                var derived = new NativeType(root.Type.Name, false, "", baseName: baseName, derivationBase: inherited.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, 1, 1), fields, [], limits)
                    { NestedProfile = true, AttributeUses = inherited.AttributeUses, conditionalEqualities = rules };
            }

            Attributes(complex);
            Attributes(use.Parent!);
            Attributes(use, "name", "type", "maxOccurs");
            var maximum = SequenceMaximum(use, true);
            Require(maximum >= 1, "Expected a positive record maximum.", NativeDecimalUnsupportedReason.DeclarationShape);
            var fallback = Resolve(ResolveTypeName(use));
            var selector = fallback.AttributeUses.Single().ExpandedName;
            ImmutableArray<NativeLocalTypeAlternative> table = [];
            if (Elements(use).Count != 0)
            {
                var alternative = Single(use, "alternative");
                Attributes(alternative, "test", "type");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 256 && Elements(alternative).Count == 0 && alternative.Attribute("type") is not null,
                    "Expected one named record alternative.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var branch = Resolve(ResolveTypeName(alternative));
                Require(ReferenceEquals(branch.Root.Type.DerivationBase, fallback.Root.Type),
                    "Alternative must directly extend the declared type.", NativeDecimalUnsupportedReason.ValueType);
                var terms = test.Split(" or ", StringSplitOptions.None);
                Require(terms.Length is 1 or 2, "Expected one or two record tests.", NativeDecimalUnsupportedReason.AssertionGrammar);
                table = terms.Select(term => new NativeLocalTypeAlternative(RecordLiteral(term, selector), branch)).ToImmutableArray();
            }
            var record = ElementDeclaration(use, Name(use), fallback.Root.Type, 1, maximum, "", fallback, table);
            return new NativeDecimalSchema(root, [record], [], limits)
                { NestedProfile = true, repeatedRecordOwner = true, lexicalSelector = selector };
        }

        NativeDecimalSchema CompileRecordSequence(XElement complex, NativeDeclaration root, XElement use)
        {
            var baseName = ResolveTypeName(use);
            if (complex == definitions[baseName])
            {
                Attributes(complex, "name");
                var sequence = complex.Element(Xs + "sequence")!;
                Attributes(sequence);
                var members = Elements(sequence);
                Attributes(members[0], "name", "type");
                Attributes(members[1], "name", "type", "minOccurs", "maxOccurs");
                Attributes(members[2], "name", "type");
                var attribute = complex.Element(Xs + "attribute")!;
                Attributes(attribute, "name", "type");
                Require(Elements(attribute).Count == 0 && attributeForm == "unqualified",
                    "Record selector requires an unqualified string attribute.", NativeDecimalUnsupportedReason.Attributes);
                var uses = CompileAttributes([attribute], targetNamespace, attributeForm, decimalType, stringType,
                    booleanType, integerType, simple, cancellationToken);
                return new NativeDecimalSchema(root, CompileParticles(members.ToArray(), sharedBudget: true), [], limits)
                    { NestedProfile = true, AttributeUses = uses };
            }

            Attributes(complex);
            Attributes(use.Parent!);
            Attributes(use, "name", "type", "maxOccurs");
            var maximum = SequenceMaximum(use, true);
            Require(maximum >= 1, "Expected a positive record maximum.", NativeDecimalUnsupportedReason.DeclarationShape);
            var fallback = Resolve(baseName);
            var alternatives = Elements(use);
            ImmutableArray<NativeLocalTypeAlternative> table = [];
            XName? selector = null;
            if (alternatives.Count != 0)
            {
                var alternative = Single(use, "alternative");
                Attributes(alternative, "test");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 128, "Record selector capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                selector = fallback.AttributeUses.Single().ExpandedName;
                Require(match.Success && match.Groups["name"].Value == selector.LocalName,
                    "Expected equality on the record attribute.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var inline = Single(alternative, "complexType");
                Attributes(inline);
                var content = Single(inline, "complexContent");
                Attributes(content);
                var extension = Single(content, "extension");
                Attributes(extension, "base");
                Require(extension.Attribute("base") is not null && ResolveTypeName(extension, "base") == baseName,
                    "Record extension requires the declared base.", NativeDecimalUnsupportedReason.ValueType);
                var appended = Single(extension, "sequence");
                Attributes(appended);
                var leaves = Elements(appended);
                Require(leaves.Count is >= 1 and <= 3 && leaves.All(leaf => leaf.Name == Xs + "element" &&
                    leaf.Attribute("type") is not null && ResolveTypeName(leaf) == Xs + "string" && Elements(leaf).Count == 0),
                    "Record extension requires direct string leaves.", NativeDecimalUnsupportedReason.DeclarationShape);
                foreach (var leaf in leaves) Attributes(leaf, "name", "type");
                var children = fallback.Children.AddRange(CompileParticles(leaves.ToArray()));
                Require(children.Select(child => child.ExpandedName).Distinct().Count() == children.Length,
                    "Overlapping record member names are excluded.", NativeDecimalUnsupportedReason.DeclarationShape);
                var derived = new NativeType(null, false, "", baseName: baseName, derivationBase: fallback.Root.Type);
                var branch = new NativeDecimalSchema(new NativeDeclaration(Name(use), derived, 1, 1, ""),
                    children, [], limits) { NestedProfile = true, AttributeUses = fallback.AttributeUses };
                table = [new NativeLocalTypeAlternative(match.Groups["value"].Value, branch)];
            }
            var record = ElementDeclaration(use, Name(use), fallback.Root.Type, 1, maximum, "", fallback, table);
            return new NativeDecimalSchema(root, [record], [], limits)
                { NestedProfile = true, repeatedRecordOwner = true, lexicalSelector = selector };
        }

        NativeDecimalSchema? TryCompileMixedLax(XElement complex, NativeDeclaration root)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var members = Elements(complex);
            if (IsNamedMixedLaxBase(complex))
            {
                Attributes(complex, "name", "mixed");
                var group = members[0];
                Attributes(group);
                var wildcard = Single(group, "any");
                Attributes(wildcard, "processContents", "minOccurs", "maxOccurs");
                var maximum = SequenceMaximum(wildcard, true);
                var minimum = Occurs(wildcard, "minOccurs", 1);
                Require(Elements(wildcard).Count == 0 && minimum <= maximum &&
                    maximum >= 1 && members.Count <= 3 && members.Skip(1).All(a => a.Name == Xs + "attribute"),
                    "Mixed lax content requires a valid wildcard interval and at most two attributes.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Require(minimum <= NestedLaxWildcardLimit, "Mixed wildcard minimum exceeds assessment capacity.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
                foreach (var attribute in members.Skip(1))
                    Attributes(attribute, "name", "type", "form", "use");
                var uses = CompileAttributes(members.Skip(1).ToArray(), targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                Require(uses.All(a => a.NamespaceUri.Length == 0 && a.MinOccurs == 0 && a.Type.IsString),
                    "Mixed lax selectors require optional unqualified string attributes.", NativeDecimalUnsupportedReason.Attributes);
                AnyTypeCompilation(complex).Use();
                return new NativeDecimalSchema(root, [], [], limits)
                    { NestedProfile = true, AttributeUses = uses, nestedLaxSequence = (minimum, maximum) };
            }

            if (complex.Parent == schema && root.Type.MixedContent &&
                members is [var content] && content.Name == Xs + "complexContent" &&
                Elements(content) is [var extension] && extension.Name == Xs + "extension" &&
                definitions.TryGetValue(ResolveTypeName(extension, "base"), out var source) && IsNamedMixedLaxBase(source))
            {
                Attributes(complex, "name", "mixed");
                Attributes(content);
                Attributes(extension, "base");
                var baseName = ResolveTypeName(extension, "base");
                var basis = Resolve(baseName);
                var sequence = Single(extension, "sequence");
                Attributes(sequence);
                var leaves = Elements(sequence);
                Require(leaves.Count is >= 1 and <= 3 && leaves.All(e => e.Name == Xs + "element" &&
                    (e.Attribute("type") is not null || Elements(e) is [var inline] && anonymousSimple.ContainsKey(inline))),
                    "Mixed extension requires one to three local scalar particles.", NativeDecimalUnsupportedReason.DeclarationShape);
                foreach (var leaf in leaves) Attributes(leaf, "name", "type", "form");
                var children = CompileParticles(leaves.ToArray());
                Require(children.All(c => c.Container is null && (c.Type.IsString || c.Type.IsInteger)),
                    "Mixed extension supports only string and integer leaves.", NativeDecimalUnsupportedReason.ValueType);
                var derived = new NativeType(root.Type.Name, false, root.NamespaceUri, baseName: baseName,
                    derivationBase: basis.Root.Type, isMixed: true);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, 1, 1, root.NamespaceUri),
                    children, [], limits)
                    { NestedProfile = true, AttributeUses = basis.AttributeUses, nestedLaxSequence = basis.nestedLaxSequence };
            }

            if (root.Type.MixedContent || members is not [var outer] || outer.Name != Xs + "sequence" ||
                Elements(outer) is not [var local] || local.Name != Xs + "element" || local.Attribute("type") is null ||
                !definitions.ContainsKey(ResolveTypeName(local)))
                return null;
            var fallback = Resolve(ResolveTypeName(local));
            if (fallback.nestedLaxSequence is null && fallback.mixedLaxSeriesDepth == 0) return null;
            Attributes(complex, "name");
            Attributes(outer);
            Attributes(local, "name", "type", "minOccurs", "maxOccurs", "form");
            var min = Occurs(local, "minOccurs", 1);
            var max = SequenceMaximum(local, true);
            var alternatives = Elements(local);
            Require(min is 0 or 1 && max >= 1 && fallback.mixedLaxSeriesDepth < 2 &&
                alternatives.Count <= 4 && (alternatives.Count == 0 || fallback.nestedLaxSequence is not null),
                "Mixed lax alternatives require a bounded local sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
            XName? selector = null;
            var branches = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>(alternatives.Count);
            foreach (var branch in alternatives)
            {
                Attributes(branch, "test", "type");
                var test = (string?)branch.Attribute("test") ?? "";
                Require(test.Length <= 128, "Mixed selector capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                Require(branch.Name == Xs + "alternative" && Elements(branch).Count == 0 && match.Success,
                    "Expected lexical attribute equality.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var attribute = XName.Get(match.Groups["name"].Value);
                selector ??= attribute;
                var target = Resolve(ResolveTypeName(branch));
                Require(selector == attribute && fallback.AttributeUses.Any(a => a.ExpandedName == attribute) &&
                    target.nestedLaxSequence is not null && ReferenceEquals(target.Root.Type.DerivationBase, fallback.Root.Type),
                    "Expected a declared selector and direct mixed extension.", NativeDecimalUnsupportedReason.ValueType);
                branches.Add(new NativeLocalTypeAlternative(match.Groups["value"].Value, target));
            }
            var ns = Form(local, "form", defaultForm) == "qualified" ? targetNamespace : "";
            var particle = ElementDeclaration(local, Name(local), fallback.Root.Type, min, max, ns, fallback, branches.MoveToImmutable());
            var budget = NestedBudget(fallback, cancellationToken);
            // The input and assessed-value guards also count dynamic wildcard children and selected extensions.
            var capacity = Math.Min(NestedLaxWildcardLimit,
                Math.Min(63 / budget.Nodes, ScalarSequenceOccurrenceLimit / Math.Max(1, budget.Scalars)));
            Require(capacity >= 1, "Mixed sequence capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            return new NativeDecimalSchema(root, [particle], [], limits)
            {
                NestedProfile = true, mixedLaxSelector = selector, mixedLaxSeriesDepth = fallback.mixedLaxSeriesDepth + 1,
                extendedComplexCapacity = Math.Min(max, capacity)
            };
        }

        NativeDecimalSchema CompileConstructorOwner(XElement complex, NativeDeclaration root, XElement use, XName baseName)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (complex.Parent == schema)
            {
                Attributes(complex, "name");
                var content = Single(complex, "simpleContent");
                Attributes(content);
                if (complex != definitions[baseName])
                {
                    var restriction = Single(content, "restriction");
                    Require(ResolveTypeName(restriction, "base") == baseName,
                        "Constructor targets must directly restrict the declared type.", NativeDecimalUnsupportedReason.ValueType);
                    return CompileComplexRestriction(restriction, root, targetNamespace, simple, limits, Resolve,
                        cancellationToken, assertionNamespace, maxStringCharacters, patternCompilation, retainConstructorAttributes: true);
                }

                var extension = Single(content, "extension");
                Attributes(extension, "base");
                var attributes = Elements(extension);
                foreach (var attribute in attributes)
                {
                    Attributes(attribute, "name", "type", "use", "form");
                    Require(Elements(attribute).Count == 0 && Form(attribute, "form", attributeForm) == "unqualified" &&
                        Collapse((string?)attribute.Attribute("use") ?? "optional") == "optional",
                        "Constructor selectors must be optional unqualified attributes.", NativeDecimalUnsupportedReason.Attributes);
                }
                var uses = CompileAttributes(attributes, targetNamespace, attributeForm, decimalType, stringType,
                    booleanType, integerType, simple, cancellationToken, allowExplicitAnySimpleType: true);
                var governing = new NativeType(root.Type.Name, false, targetNamespace, contentType: stringType);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, governing, 1, 1, targetNamespace), [], [], limits)
                    { AttributeUses = uses };
            }

            Attributes(complex);
            Attributes(use.Parent!);
            Attributes(use, "name", "type", "minOccurs", "maxOccurs", "form");
            var min = Occurs(use, "minOccurs", 1);
            var unbounded = Collapse((string?)use.Attribute("maxOccurs") ?? "") == "unbounded";
            var max = unbounded ? int.MaxValue : Occurs(use, "maxOccurs", 1);
            var alternatives = Elements(use);
            Require(min is 0 or 1 && (unbounded || max is >= 1 and <= ScalarSequenceOccurrenceLimit) &&
                Form(use, "form", defaultForm) == "unqualified" && alternatives.Count is 0 or 2 &&
                alternatives.All(item => item.Name == Xs + "alternative" && Elements(item).Count == 0),
                "Constructor selection requires a single repeated local use.", NativeDecimalUnsupportedReason.DeclarationShape);
            var fallback = Resolve(baseName);
            var particle = ElementDeclaration(use, Name(use), fallback.Root.Type, min, max, "", fallback);
            var owner = new NativeDecimalSchema(root, [particle], [], limits) { NestedProfile = true };
            if (alternatives.Count == 0) return owner;

            (XName Left, XName Right, NativeDecimalSchema Target, bool UseFloat) Bind(XElement branch, string op)
            {
                Attributes(branch, "test", "type");
                var test = (string?)branch.Attribute("test") ?? "";
                Require(test.Length <= 256, "Constructor test capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = NumericConstructorTest.Value.Match(test);
                Require(match.Success && match.Groups["operator"].Value == op,
                    "Expected ordered numeric attribute comparisons.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var kind = ResolveTypeQName(branch, match.Groups["leftType"].Value);
                Require((kind == Xs + "int" || kind == Xs + "float") &&
                    ResolveTypeQName(branch, match.Groups["rightType"].Value) == kind,
                    "Both constructors must bind to the same supported numeric type.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var left = XName.Get(match.Groups["left"].Value);
                var right = XName.Get(match.Groups["right"].Value);
                Require(left != right && fallback.AttributeUses.All(a => a.ExpandedName == left || a.ExpandedName == right),
                    "Both selector attributes must be declared.", NativeDecimalUnsupportedReason.Attributes);
                var target = Resolve(ResolveTypeName(branch));
                Require(ReferenceEquals(target.Root.Type.DerivationBase, fallback.Root.Type),
                    "Constructor target must derive from the declared type.", NativeDecimalUnsupportedReason.ValueType);
                return (left, right, target, kind == Xs + "float");
            }

            var greater = Bind(alternatives[0], ">");
            var equal = Bind(alternatives[1], "=");
            Require(greater.Left == equal.Left && greater.Right == equal.Right && greater.UseFloat == equal.UseFloat,
                "Constructor comparisons require the same ordered operands.", NativeDecimalUnsupportedReason.AssertionGrammar);
            owner.numericConstructorTable = new(greater.Left, greater.Right, greater.Target, equal.Target, greater.UseFloat, maxStringCharacters);
            return owner;
        }

        NativeDecimalSchema CompileMixedTitleOwner(XElement complex, NativeDeclaration root,
            XElement use, NativeDecimalSchema basis)
        {
            Attributes(complex);
            Attributes(use.Parent!);
            Attributes(use, "name", "type", "minOccurs", "maxOccurs", "form");
            var min = Occurs(use, "minOccurs", 1);
            var max = SequenceMaximum(use, false);
            var baseName = basis.Root.ExpandedName;
            Require(basis.Root.Type.MixedContent && min is 0 or 1 && max is >= 1 and <= ScalarSequenceOccurrenceLimit &&
                Form(use, "form", defaultForm) == "unqualified" &&
                (use.Attribute("type") is null || ResolveTypeName(use) == baseName),
                "Expected a bounded mixed title with an optional declared base.", NativeDecimalUnsupportedReason.DeclarationShape);
            var branches = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>(2);
            NativeDecimalSchema? defaultPlan = null;
            foreach (var alternative in Elements(use))
            {
                Attributes(alternative, "test", "id");
                var body = Single(alternative, "complexType");
                Attributes(body, "mixed", "id");
                var content = Single(body, "complexContent");
                Attributes(content);
                var restriction = Single(content, "restriction");
                Attributes(restriction, "base");
                Require(ReadMixedContent(body) && ResolveTypeName(restriction, "base") == baseName,
                    "Mixed alternatives require a common mixed base.", NativeDecimalUnsupportedReason.ValueType);
                var attribute = Single(restriction, "attribute");
                Attributes(attribute, "name", "type");
                var test = alternative.Attribute("test");
                Require(Name(attribute) == "type" && attributeForm == "unqualified" && Elements(attribute).Count == 0 &&
                    ResolveTypeName(attribute) == Xs + (test is null ? "anySimpleType" : "string"),
                    "Expected the original unqualified selector restriction.", NativeDecimalUnsupportedReason.Attributes);
                var uses = CompileAttributes([attribute], targetNamespace, attributeForm, decimalType, stringType,
                    booleanType, integerType, simple, cancellationToken, allowExplicitAnySimpleType: true);
                var type = new NativeType(null, false, isMixed: true, isComplexRestriction: true,
                    derivationBase: basis.Root.Type);
                var branch = new NativeDecimalSchema(new NativeDeclaration(Name(use), type, 1, 1), [], [], limits)
                    { NestedProfile = true, AttributeUses = uses };
                if (test is null)
                {
                    defaultPlan = branch;
                    continue;
                }
                Require(test.Value.Length <= 128, "Alternative test capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test.Value);
                Require(match.Success && match.Groups["name"].Value == "type",
                    "Expected lexical type equality.", NativeDecimalUnsupportedReason.AssertionGrammar);
                branches.Add(new NativeLocalTypeAlternative(match.Groups["value"].Value, branch));
            }
            var declared = use.Attribute("type") is null ? AnyTypeCompilation(use).Use() : basis.Root.Type;
            var particle = ElementDeclaration(use, Name(use), declared, min, max, "", defaultPlan, branches.MoveToImmutable());
            return new NativeDecimalSchema(root, [particle], [], limits) { NestedProfile = true, inlineMixedDefault = true };
        }

        NativeDecimalSchema CompileLexicalAlternativeOwner(XElement complex, NativeDeclaration root,
            XElement use, XName baseName)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var basis = definitions[baseName];
            var floating = floatingUse is not null;
            var presence = !floating && IsPresenceBase(basis);
            if (presence && complex == basis) return CompilePresenceBase(basis, root);
            if (floating && complex == basis)
            {
                Attributes(basis, "name");
                return CompileSimpleContent(Single(basis, "simpleContent"), root, targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, Resolve,
                    assertionNamespace, true, maxStringCharacters, patternCompilation);
            }
            if (complex == basis)
            {
                Attributes(basis, "name", "mixed");
                var attribute = Single(basis, "attribute");
                Attributes(attribute, "name", "type", "use", "form");
                Require(Elements(attribute).Count == 0 && Form(attribute, "form", attributeForm) == "unqualified" &&
                    Collapse((string?)attribute.Attribute("use") ?? "optional") == "optional",
                    "Mixed alternatives require an optional unqualified selector.", NativeDecimalUnsupportedReason.Attributes);
                // The explicit xs:anySimpleType selector uses the same canonical type as an implicit attribute.
                var uses = CompileAttributes([attribute], targetNamespace, attributeForm, decimalType, stringType,
                    booleanType, integerType, simple, cancellationToken, allowExplicitAnySimpleType: true);
                return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, AttributeUses = uses };
            }

            var fallback = Resolve(baseName);
            if (use == mixedTitle) return CompileMixedTitleOwner(complex, root, use, fallback);
            if (complex.Parent == schema)
                return CompileBranch(complex, root.Type.Name, root.Name, targetNamespace);

            NativeDecimalSchema CompileBranch(XElement body, string? typeName, string elementName, string elementNamespace)
            {
                if (typeName is null) Attributes(body);
                else Attributes(body, "name");
                var content = Single(body, "simpleContent");
                Attributes(content);
                var restriction = Single(content, "restriction");
                Attributes(restriction, "base");
                Require(ResolveTypeName(restriction, "base") == baseName,
                    "Alternative must restrict the declared base.", NativeDecimalUnsupportedReason.ValueType);
                var definition = Single(restriction, "simpleType");
                var variety = Elements(definition);
                Require(variety is [var item] && Elements(item).Count == 0 &&
                    (presence ? item.Name == Xs + "restriction" && item.Attribute("base") is not null &&
                        (ResolveTypeName(item, "base") == Xs + "boolean" || ResolveTypeName(item, "base") == Xs + "int")
                        : floating ? item.Name == Xs + "restriction" && item.Attribute("base") is not null &&
                        (ResolveTypeName(item, "base") == Xs + "float" || ResolveTypeName(item, "base") == Xs + "double")
                        : typeName is not null && item.Name == Xs + "union" || item.Name == Xs + "restriction" &&
                        (ResolveTypeName(item, "base") == Xs + "integer" || ResolveTypeName(item, "base") == Xs + "string")),
                    "Expected a bare restriction compatible with the alternative base.", NativeDecimalUnsupportedReason.ValueType);
                var atomic = CompileRestriction(definition, null, "", limits, maxStringCharacters, patternCompilation, simple);
                Require(!atomic.IsUnion || atomic.UnionMembers is [var firstMember, var secondMember] &&
                    ReferenceEquals(firstMember, integerType) && ReferenceEquals(secondMember, stringType),
                    "Expected the ordered integer and string union.", NativeDecimalUnsupportedReason.ValueType);
                var governing = new NativeType(typeName, false, typeName is null ? "" : targetNamespace, contentType: atomic,
                    derivationBase: fallback.Root.Type, isComplexRestriction: true);
                return new NativeDecimalSchema(new NativeDeclaration(elementName, governing, 1, 1, elementNamespace), [], [], limits)
                    { NestedProfile = true, AttributeUses = fallback.AttributeUses };
            }

            Attributes(complex);
            Attributes(use.Parent!);
            Attributes(use, "name", "type", "minOccurs", "maxOccurs", "form");
            var min = Occurs(use, "minOccurs", 1);
            var max = SequenceMaximum(use, presence);
            var alternatives = Elements(use);
            if (presence)
            {
                Require(min is 0 or 1 && (max is >= 1 and <= ScalarSequenceOccurrenceLimit || max == int.MaxValue) &&
                    Form(use, "form", defaultForm) == "unqualified" && alternatives.Count is 0 or 3 &&
                    alternatives.All(item => item.Name == Xs + "alternative" && Elements(item).Count == 0),
                    "Expected a local presence table or its declared type.", NativeDecimalUnsupportedReason.DeclarationShape);
                var tests = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>();
                if (alternatives.Count == 3)
                {
                    foreach (var branch in alternatives)
                    {
                        Attributes(branch, "test", "type");
                        Require(((string?)branch.Attribute("test"))?.Length <= 128,
                            "Expected a bounded presence test.", NativeDecimalUnsupportedReason.AssertionGrammar);
                    }
                    foreach (var branch in alternatives.Skip(1))
                    {
                        var test = Collapse(branch.Attribute("test")!.Value);
                        Require(fallback.AttributeUses.Any(a => test == "@" + a.Name),
                            "Expected a declared boolean selector.", NativeDecimalUnsupportedReason.AssertionGrammar);
                        var target = Resolve(ResolveTypeName(branch));
                        Require(ReferenceEquals(target.Root.Type.DerivationBase, fallback.Root.Type),
                            "Presence branch must restrict the mixed base.", NativeDecimalUnsupportedReason.ValueType);
                        tests.Add(new NativeLocalTypeAlternative(test[1..], target));
                    }
                    var both = Collapse(alternatives[0].Attribute("test")!.Value);
                    Require(tests[0].Value != tests[1].Value && ResolveTypeName(alternatives[0]) == baseName &&
                        (both == $"@{tests[0].Value} and @{tests[1].Value}" || both == $"@{tests[1].Value} and @{tests[0].Value}"),
                        "The conjunction must select the declared type.", NativeDecimalUnsupportedReason.AssertionGrammar);
                }
                var item = ElementDeclaration(use, Name(use), fallback.Root.Type, min, max, "", fallback, tests.ToImmutable());
                return new NativeDecimalSchema(root, [item], [], limits) { NestedProfile = true, presenceAlternatives = tests.Count != 0 };
            }
            Require(min is 0 or 1 && max is >= 1 and <= ScalarSequenceOccurrenceLimit &&
                Form(use, "form", defaultForm) == "unqualified" &&
                alternatives.Count <= 5 && (floating || alternatives.Count != 1) &&
                alternatives.All(item => item.Name == Xs + "alternative"),
                "Expected a finite local mixed alternative table.", NativeDecimalUnsupportedReason.DeclarationShape);
            var selector = floating ? fallback.AttributeUses.Single().ExpandedName : XName.Get("type");
            var branches = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>();
            var hasError = false;
            for (var index = 0; index < alternatives.Count; index++)
            {
                var alternative = alternatives[index];
                Attributes(alternative, "test", "type");
                var children = Elements(alternative);
                if (children.Count != 0)
                {
                    Require(!floating && children is [var body] && body.Name == Xs + "complexType" &&
                        alternative.Attribute("type") is null && alternative.Attribute("test") is not null,
                        "Expected one tested inline complex type.", NativeDecimalUnsupportedReason.DeclarationShape);
                }
                var target = children.Count == 0 ? ResolveTypeName(alternative) : null;
                if (!floating && index == alternatives.Count - 1 && alternative.Attribute("test") is null)
                {
                    Require(target == baseName,
                        "Expected the declared mixed type as default.", NativeDecimalUnsupportedReason.ValueType);
                    break;
                }
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 128, "Alternative test capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                var error = !floating && target == Xs + "error";
                Require(match.Success && match.Groups["name"].Value == selector.LocalName &&
                    (target is null || error || definitions.ContainsKey(target)),
                    "Expected lexical type equality and a supported target.", NativeDecimalUnsupportedReason.AssertionGrammar);
                if (error)
                {
                    branches.Add(new NativeLocalTypeAlternative(match.Groups["value"].Value, null));
                    hasError = true;
                    continue;
                }
                var branch = target is null
                    ? CompileBranch(children[0], null, Name(use), "")
                    : Resolve(target);
                Require(ReferenceEquals(branch.Root.Type.DerivationBase, fallback.Root.Type),
                    "Alternative target must restrict the declared type.", NativeDecimalUnsupportedReason.ValueType);
                branches.Add(new NativeLocalTypeAlternative(match.Groups["value"].Value, branch));
            }
            Require(floating || hasError || branches.Count < alternatives.Count,
                "Expected the declared mixed type as default.", NativeDecimalUnsupportedReason.ValueType);
            var particle = ElementDeclaration(use, Name(use), fallback.Root.Type, min, max, "", fallback, branches.ToImmutable());
            return new NativeDecimalSchema(root, [particle], [], limits) { NestedProfile = true, lexicalSelector = selector };
        }

        NativeDecimalSchema ComplexCore(XElement complex, NativeDeclaration root)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (complex.Parent == schema && targetNamespace.Length == 0 && HasLocalLaxTail(complex))
            {
                Attributes(complex, "name");
                Require(schema.Attribute("defaultAttributes") is null && types.Length == 1 &&
                    Elements(schema).Count == declarations.Length + 1,
                    "Local lax tail requires a standalone named type.", NativeDecimalUnsupportedReason.DeclarationShape);
                foreach (var declaration in declarations)
                {
                    Attributes(declaration, "name", "type", "substitutionGroup");
                    Require(Elements(declaration).Count == 0 && declaration.Attribute("type") is not null &&
                        declaration.Annotation<NativeImportedTypeNamespace>() is null,
                        "Expected a direct global declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var typeName = ResolveTypeName(declaration);
                    Require(typeName == XName.Get(Name(complex)) || typeName == Xs + "decimal" ||
                        typeName.NamespaceName == Xs.NamespaceName && simple.TryGetValue(typeName, out var scalar) && scalar.IsInteger,
                        "Expected the named owner or a built-in numeric global.", NativeDecimalUnsupportedReason.ValueType);
                }
                var localSequence = Elements(complex)[0];
                Attributes(localSequence);
                var terms = Elements(localSequence);
                var prefix = terms.Take(2).ToArray();
                foreach (var term in prefix) Attributes(term, "name", "type");
                Attributes(terms[2], "namespace", "processContents");
                var constraint = CompileStrictAttributeWildcard(terms[2], "", allowLax: true);
                var integerPrefix = CompileParticles(prefix);
                AnyTypeCompilation(schema).Use();
                return new NativeDecimalSchema(root, integerPrefix, [], limits)
                    { NestedProfile = true, localLaxTail = constraint };
            }
            if (complex.Parent == schema && targetNamespace.Length == 0 && HasSiblingWildcard(complex))
            {
                Attributes(complex, "name");
                Require(schema.Attribute("defaultAttributes") is null && types.Length == 1 &&
                    Elements(schema).Count == declarations.Length + 1 &&
                    declarations.All(e => Elements(e).Count == 0 && e.Annotation<NativeImportedTypeNamespace>() is null),
                    "Sibling wildcard requires a standalone named type.", NativeDecimalUnsupportedReason.DeclarationShape);
                var compositor = Elements(complex)[0];
                Attributes(compositor);
                var terms = Elements(compositor);
                var declared = terms.Take(3).ToArray();
                foreach (var term in declared)
                    Attributes(term, "ref", "name", "type", "minOccurs", "maxOccurs");
                var siblings = CompileParticles(declared);
                var unordered = compositor.Name == Xs + "all";
                var skip = CompileSiblingWildcard(terms[3], siblings, stringType, unordered ? 0 : 1);
                AnyTypeCompilation(schema).Use();
                return new NativeDecimalSchema(root, siblings, [], limits)
                    { NestedProfile = true, siblingWildcard = skip, AllMinimum = unordered ? 1 : null };
            }
            if (complex.Parent?.Parent == schema && StrictElementOwner(schema) == complex)
            {
                return new NativeDecimalSchema(root, [], [], limits)
                {
                    NestedProfile = true, strictElements = CompileStrictElements(complex, targetNamespace)
                };
            }
            if (complex.Parent?.Parent == schema && IsRootLaxSequence(schema))
            {
                Attributes(complex.Parent, "name");
                Attributes(complex);
                var rootSequence = Single(complex, "sequence");
                Attributes(rootSequence);
                var wildcard = Single(rootSequence, "any");
                Attributes(wildcard, "namespace", "processContents", "minOccurs", "maxOccurs");
                Require(Elements(wildcard).Count == 0, "Expected a bare singleton lax wildcard.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                AnyTypeCompilation(complex).Use();
                return new NativeDecimalSchema(root, [], [], limits)
                    { NestedProfile = true, nestedLaxSequence = (1, 1) };
            }
            if (complex.Parent is { } localOwner && localOwner.Name == Xs + "element" &&
                localOwner.Parent?.Name == Xs + "sequence" &&
                localOwner.Parent.Parent?.Parent?.Parent == schema &&
                schema.Attribute("defaultAttributes") is null &&
                Elements(complex) is [var laxSequence] && laxSequence.Name == Xs + "sequence" &&
                Elements(laxSequence) is [var laxParticle] && laxParticle.Name == Xs + "any" &&
                Collapse((string?)laxParticle.Attribute("processContents") ?? "") == "lax")
            {
                Attributes(complex);
                Attributes(localOwner, "name", "form");
                Attributes(laxSequence);
                Attributes(laxParticle, "processContents", "minOccurs", "maxOccurs");
                Require(Elements(laxParticle).Count == 0,
                    "Nested lax wildcard requires a bare particle.", NativeDecimalUnsupportedReason.DeclarationShape);
                var minimum = Occurs(laxParticle, "minOccurs", 1);
                var maximum = SequenceMaximum(laxParticle, allowExtended: true);
                Require(minimum <= Math.Min(maximum, NestedLaxWildcardLimit) &&
                    (maximum is >= 1 and <= NestedLaxWildcardLimit || maximum == int.MaxValue),
                    "Nested lax wildcard occurrence is outside the profile.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                AnyTypeCompilation(complex).Use();
                return new NativeDecimalSchema(root, [], [], limits)
                    { NestedProfile = true, nestedLaxSequence = (minimum, maximum) };
            }

            if (complex.Annotation<NativeImportedTypeNamespace>() is not null &&
                Elements(complex) is [var importedChoice] && importedChoice.Name == Xs + "choice" &&
                Elements(importedChoice) is [var importedWildcard] && importedWildcard.Name == Xs + "any")
            {
                return new NativeDecimalSchema(root, [], [], limits)
                {
                    NestedProfile = true,
                    importedLaxLeafChoice = CompileStrictAttributeWildcard(importedWildcard, root.Type.NamespaceUri, allowLax: true)
                };
            }

            if (complex == repeatedLaxBase)
            {
                Attributes(complex, "name");
                var repeatedSequence = Single(complex, "sequence");
                Attributes(repeatedSequence);
                var particle = Single(repeatedSequence, "any");
                Attributes(particle, "namespace", "processContents", "minOccurs", "maxOccurs");
                var wildcardSource = new XElement(particle);
                wildcardSource.Attribute("minOccurs")!.Remove();
                wildcardSource.Attribute("maxOccurs")!.Remove();
                var constraint = CompileStrictAttributeWildcard(wildcardSource, targetNamespace, allowLax: true);
                Require(constraint.Mode == "enumeration" && !constraint.Namespaces.Contains(""),
                    "Repeated lax sequence requires explicit namespace URIs.", NativeDecimalUnsupportedReason.DeclarationShape);
                // With no other particles, interleave accepts exactly the same zero-or-more language.
                return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, Interleave = constraint };
            }

            if (complex.Parent == schema && complex.Attribute("name") is not null &&
                Elements(complex) is [var wildcardSequence] && wildcardSequence.Name == Xs + "sequence" &&
                Elements(wildcardSequence) is { Count: 1 or 2 } wildcardMembers &&
                wildcardMembers[^1] is { } wildcardParticle && wildcardParticle.Name == Xs + "any" &&
                Collapse((string?)wildcardParticle.Attribute("namespace") ?? "##any") is "##any" or "##other" or "##local" &&
                Collapse((string?)wildcardParticle.Attribute("processContents") ?? "strict") == "strict")
            {
                Require(schema.Attribute("defaultAttributes") is null,
                    "Named strict wildcard requires a schema without default attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(complex, "name");
                Attributes(wildcardSequence);
                Attributes(wildcardParticle, "namespace", "processContents", "minOccurs", "maxOccurs");
                var minimum = Occurs(wildcardParticle, "minOccurs", 1);
                Require(minimum <= 1 && Occurs(wildcardParticle, "maxOccurs", 1) == 1,
                    "Named strict wildcard requires a singleton maximum.", NativeDecimalUnsupportedReason.DeclarationShape);
                var constraintSource = new XElement(wildcardParticle);
                constraintSource.Attribute("minOccurs")?.Remove();
                constraintSource.Attribute("maxOccurs")?.Remove();
                var prefix = wildcardMembers.Count == 2
                    ? CompileStrictWildcardPrefix(wildcardMembers[0], allowTypedLocalPrefix: targetNamespace.Length == 0 &&
                        Collapse((string?)wildcardParticle.Attribute("namespace") ?? "") == "##local")
                    : [];
                return new NativeDecimalSchema(root, prefix, [], limits)
                {
                    NestedProfile = true,
                    namedStrictWildcard = (CompileStrictAttributeWildcard(constraintSource, root.Type.NamespaceUri), minimum)
                };
            }

            if (complex == integerGroupOwner)
            {
                var groupSequence = complex.Element(Xs + "sequence")!;
                Attributes(groupSequence);
                NativeSuffixOpenContent? outerSuffix = null;
                if (complex.Element(Xs + "openContent") is { } outer)
                {
                    Attributes(outer, "mode");
                    Require(Elements(complex) is [var firstMember, _] && firstMember == outer &&
                        Collapse((string?)outer.Attribute("mode") ?? "") == "suffix",
                        "Nested integer groups require a leading suffix.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var wildcard = CompileLaxInterleaveWildcard(outer, targetNamespace);
                    Require(wildcard.Mode == "##any", "Nested integer groups require an unrestricted suffix.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    outerSuffix = new NativeSuffixOpenContent(wildcard);
                }
                var groups = CompileParticles(Elements(groupSequence).ToArray());
                Require(groups.All(child => child.Container is { Interleave: null } group &&
                    (group.AllMinimum == 1 && (group.StrictSuffix is null ||
                        group.StrictSuffix.NamespaceConstraint is { Mode: "##any", IsLax: true }) ||
                     group.AllMinimum is null && group.StrictSuffix is not null)),
                    "Nested groups require named integer models.", NativeDecimalUnsupportedReason.DeclarationShape);
                return new NativeDecimalSchema(root, groups, [], limits)
                    { NestedProfile = true, StrictSuffix = outerSuffix, nestedIntegerGroups = true };
            }
            if (complex.Element(Xs + "openContent") is { } openContent)
            {
                var openMembers = Elements(complex);
                if (openMembers is [var firstOpen, var inlineAll] && firstOpen == openContent &&
                    inlineAll.Name == Xs + "all" && complex.Parent?.Name == Xs + "element" &&
                    complex.Parent.Parent == schema &&
                    Elements(schema).Count(member => member.Name != Xs + "defaultOpenContent") == 1 &&
                    Collapse((string?)openContent.Attribute("mode") ?? "interleave") is "suffix" or "interleave")
                {
                    Attributes(complex);
                    Attributes(openContent, "mode");
                    Require(schema.Attribute("defaultAttributes") is null,
                        "Inline open all requires a schema without default attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var wildcard = CompileLaxInterleaveWildcard(openContent, targetNamespace);
                    Require(Elements(Single(openContent, "any")).Count == 0,
                        "Inline open all requires a bare lax wildcard.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var suffixMode = Collapse((string?)openContent.Attribute("mode") ?? "interleave") == "suffix";
                    return TryCompileAll(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                        decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken,
                        suffix: suffixMode ? new NativeSuffixOpenContent(wildcard) : null,
                        interleave: suffixMode ? null : wildcard, inlineLaxOpen: true)!;
                }
                if (complex.Parent == schema && complex.Attribute("name") is not null)
                {
                    var mode = Collapse((string?)openContent.Attribute("mode") ?? "interleave");
                    if (mode == "interleave" && targetNamespace.Length == 0 &&
                        openMembers is [var leading, var skipSequence] && leading == openContent &&
                        skipSequence.Name == Xs + "sequence" && Elements(skipSequence).Count != 0 &&
                        Collapse((string?)openContent.Element(Xs + "any")?.Attribute("processContents") ?? "") == "skip")
                    {
                        Attributes(complex, "name");
                        Attributes(skipSequence);
                        Require(schema.Attribute("defaultAttributes") is null &&
                            Elements(skipSequence).All(item => item.Name == Xs + "element" && Elements(item).Count == 0),
                            "Named skip interleave requires a flat sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
                        if (complex == suffixExtensionBase && Elements(skipSequence) is [var firstSkip, ..] &&
                            (string?)firstSkip.Attribute("maxOccurs") == "unbounded" && IsAnyTypeElement(firstSkip))
                            return CompileRepeatedSkipBase(root, openContent, skipSequence, firstSkip);
                        if (Elements(schema).Count == 2 && IsIntegerDateSeries(skipSequence) &&
                            openContent.Element(Xs + "any") is { } any &&
                            Collapse((string?)any.Attribute("namespace") ?? "") == "##local")
                        {
                            Attributes(openContent, "mode");
                            Attributes(Single(openContent, "any"), "namespace", "processContents");
                            var wildcard = CompileStrictAttributeWildcard(any, "", allowLax: true);
                            Require(wildcard.IsSkip, "Expected local skip interleave.",
                                NativeDecimalUnsupportedReason.DeclarationShape);
                            var series = CompileParticles(Elements(skipSequence).ToArray(), sharedBudget: true);
                            return new NativeDecimalSchema(root, series, [], limits)
                                { NestedProfile = true, integerDateSeries = true, Interleave = wildcard };
                        }
                        var skipChildren = CompileParticles(Elements(skipSequence).ToArray());
                        var skipConstraint = CompileSkipInterleave(openContent, skipChildren, stringType);
                        return new NativeDecimalSchema(root, skipChildren, [], limits)
                            { NestedProfile = true, Interleave = skipConstraint };
                    }
                    if (openMembers is [var allOpenContent, var allGroup] && allOpenContent == openContent &&
                        allGroup.Name == Xs + "all" && mode is "suffix" or "interleave")
                    {
                        Require(schema.Attribute("defaultAttributes") is null,
                            "Named open all requires a schema without default attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                        Attributes(complex, "name");
                        Attributes(openContent, "mode");
                        var wildcard = CompileLaxInterleaveWildcard(openContent, targetNamespace);
                        return TryCompileAll(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                            decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken,
                            suffix: mode == "suffix" ? new NativeSuffixOpenContent(wildcard) : null,
                            interleave: mode == "interleave" ? wildcard : null)!;
                    }
                    var emptySequence = openMembers is [var first, var candidateSequence] && first == openContent &&
                        candidateSequence.Name == Xs + "sequence" && Elements(candidateSequence).Count == 0 ? candidateSequence : null;
                    if (emptySequence is not null && Collapse((string?)openContent.Attribute("mode") ?? "") == "suffix")
                    {
                        Require(complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                            schema.Attribute("defaultAttributes") is null,
                            "Named suffix requires an otherwise empty complex type.", NativeDecimalUnsupportedReason.DeclarationShape);
                        Attributes(openContent, "mode");
                        Attributes(emptySequence);
                        var wildcard = Single(openContent, "any");
                        Attributes(wildcard, "namespace", "processContents");
                        Require(Collapse((string?)wildcard.Attribute("processContents") ?? "") == "lax",
                            "Named suffix requires lax processing.", NativeDecimalUnsupportedReason.DeclarationShape);
                        return new NativeDecimalSchema(root, [], [], limits)
                        {
                            NestedProfile = true,
                            StrictSuffix = new NativeSuffixOpenContent(
                                CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true))
                        };
                    }

                    if (mode == "interleave" && complex == suffixExtensionBase &&
                        openMembers is [var explicitOpen, var baseSequence] && explicitOpen == openContent &&
                        baseSequence.Name == Xs + "sequence" && definitions.Values.Any(HasClosedEmptyExtension) &&
                        schema.Attribute("defaultAttributes") is null)
                    {
                        Attributes(complex, "name");
                        Attributes(openContent, "mode");
                        return CompileOpenSequence(root, openContent, baseSequence, ownerKind: "Named",
                            extendedBase: true, interleaveBase: true);
                    }

                    if (mode == "suffix" && openMembers is [var suffix, var namedSequence] &&
                        suffix == openContent && namedSequence.Name == Xs + "sequence" &&
                        (Elements(schema).Count == 2 && definitions.Count == 1 && declarations.Length == 1 ||
                            complex == admittedSuffixRestrictionBase || complex == suffixExtensionBase || integerGroupOwner is not null) &&
                        schema.Attribute("defaultAttributes") is null &&
                        complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name"))
                    {
                        Attributes(openContent, "mode");
                        return CompileOpenSequence(root, openContent, namedSequence, allowSkip: true, ownerKind: "Named",
                            extendedBase: complex == suffixExtensionBase, strictIntegers: IsStrictIntegerSuffix(complex));
                    }

                    Require(schema.Attribute("defaultAttributes") is null,
                        "Named interleave requires a type without default attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                    return new NativeDecimalSchema(root, [], [], limits)
                    {
                        NestedProfile = true,
                        Interleave = CompileNamedEmptyInterleave(complex, targetNamespace, allowExactExclusion: true)
                    };
                }

                if (root.Type.MixedContent && complex.Parent?.Name == Xs + "element" &&
                    complex.Parent.Parent == schema && openMembers is [var firstMember, var mixedSequence] &&
                    firstMember == openContent && mixedSequence.Name == Xs + "sequence" &&
                    Elements(mixedSequence).Count > 0 &&
                    Collapse((string?)openContent.Attribute("mode") ?? "") == "suffix")
                {
                    Require(complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "mixed") &&
                        schema.Attribute("defaultAttributes") is null,
                        "Mixed suffix owner is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Attributes(openContent, "mode");
                    Attributes(mixedSequence);
                    var wildcard = Single(openContent, "any");
                    Attributes(wildcard, "namespace", "processContents");
                    var suffixConstraint = CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true);
                    Require(suffixConstraint.IsLax, "Mixed suffix requires lax processing.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var suffixParticles = Elements(mixedSequence);
                    Require(suffixParticles.All(p => p.Name == Xs + "element" && p.Attribute("ref") is null &&
                        p.Attribute("type") is not null && Elements(p).Count == 0),
                        "Mixed suffix requires local named-type particles.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var suffixChildren = CompileParticles(suffixParticles.ToArray());
                    Require(suffixChildren.All(child => child.MinOccurs == 1 && child.MaxOccurs == 1 &&
                        !suffixConstraint.AllowsName(child.ExpandedName, false)),
                        "Mixed suffix particles must be required and disjoint from the wildcard.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    return new NativeDecimalSchema(root, suffixChildren, [], limits)
                    {
                        NestedProfile = true,
                        StrictSuffix = new NativeSuffixOpenContent(suffixConstraint)
                    };
                }

                var openMode = Collapse((string?)openContent.Attribute("mode") ?? "");
                var schemaMembers = Elements(schema);
                if (openMode == "none") schemaMembers.RemoveAll(member => member.Name == Xs + "defaultOpenContent");
                var namedIntegerOwner = openMode == "interleave" && schema.Attribute("defaultAttributes") is null &&
                    schemaMembers.Count == 2 && definitions.Count == 1 && IsStrictIntegerSuffix(definitions.Values.Single());
                var namedEmptyChildOwner = openMode == "interleave" && schema.Attribute("defaultAttributes") is null &&
                    schemaMembers.Count == 2 && definitions.Count == 1 &&
                    definitions.Values.Single() is { } emptyDefinition &&
                    Elements(emptyDefinition).Count == 0 &&
                    emptyDefinition.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name");
                Require(complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                    (schemaMembers.Count == 1 || namedEmptyChildOwner || namedIntegerOwner) && complex.Attributes().All(a => a.IsNamespaceDeclaration) &&
                    openMembers.Count == 2 && openMembers[0] == openContent && openMembers[1].Name == Xs + "sequence",
                    "Inline open content owner is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                if (openMode == "none" && schema.Attribute("defaultAttributes") is null)
                {
                    Attributes(openContent, "mode");
                    Check(Elements(openContent).Count == 0, "Closed content cannot declare a wildcard.");
                    Attributes(openMembers[1]);
                    var closedLocals = Elements(openMembers[1]);
                    Require(closedLocals.Count > 0 && closedLocals.All(local => local.Name == Xs + "element" &&
                        local.Attribute("ref") is null && IsAnyTypeElement(local) && Elements(local).Count == 0),
                        "Closed content requires local anyType particles.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var closed = CompileParticles(closedLocals.ToArray());
                    Require(closed.All(p => p.MaxOccurs == 1) && closed.Select(p => p.ExpandedName).Distinct().Count() == closed.Length,
                        "Closed content requires distinct singleton names.", NativeDecimalUnsupportedReason.DeclarationShape);
                    return new NativeDecimalSchema(root, closed, [], limits) { NestedProfile = true };
                }
                if (openMode == "suffix")
                {
                    Require(schema.Attribute("defaultAttributes") is null,
                        "Inline suffix requires a schema without default attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Attributes(openContent, "mode", "id");
                    if (openContent.Attribute("id") is { } id)
                        _ = ReadSchemaMetadataId(id, "Invalid open-content ID.");
                    return CompileOpenSequence(root, openContent, openMembers[1]);
                }

                Attributes(openContent, "mode");
                Require(openMode == "interleave",
                    "Only explicit interleave is supported on this owner.", NativeDecimalUnsupportedReason.DeclarationShape);
                var constraint = CompileLaxInterleaveWildcard(openContent, targetNamespace, allowRelativeName: namedIntegerOwner);
                Attributes(openMembers[1]);
                var localParticles = Elements(openMembers[1]);
                Require(localParticles.All(e => e.Name == Xs + "element" && e.Attribute("ref") is null),
                    "Interleave requires local element particles.", NativeDecimalUnsupportedReason.DeclarationShape);
                if (namedEmptyChildOwner || namedIntegerOwner)
                {
                    Require(localParticles.Count == 1 && localParticles[0].Attribute("type") is not null &&
                        Elements(localParticles[0]).Count == 0 && definitions.ContainsKey(ResolveTypeName(localParticles[0])),
                        "Interleave requires a single local particle of the admitted named type.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    Attributes(localParticles[0], "name", "type", "form", "minOccurs", "maxOccurs");
                }

                var particles = CompileParticles(localParticles.ToArray());
                var admitsParticles = namedIntegerOwner
                    ? particles is [{ MinOccurs: 1, MaxOccurs: 1, Container.StrictSuffix: not null }]
                    : namedEmptyChildOwner
                    ? particles is [{ MinOccurs: 1, MaxOccurs: 1, Container: { } emptyChild }] &&
                        emptyChild.Root.Type.EmptyContent && emptyChild.Children.IsEmpty &&
                        emptyChild.AttributeUses.IsEmpty && emptyChild.AttributeWildcard is null
                    : particles.Any(p => p.Type.IsAnyType) &&
                        particles.All(p => p.MaxOccurs <= ScalarSequenceOccurrenceLimit &&
                            (p.Type.IsAnyType || p.Container is null && !p.Type.IsComplex && !p.Type.IsCompound));
                Require(admitsParticles && (namedEmptyChildOwner ||
                    particles.All(p => !constraint.AllowsName(p.ExpandedName, false))),
                    "Interleave requires bounded leaf particles disjoint from the wildcard.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                if (namedEmptyChildOwner || namedIntegerOwner)
                    AnyTypeCompilation(schema).Use();
                return new NativeDecimalSchema(root, particles, [], limits)
                    { NestedProfile = true, Interleave = constraint };
            }
            if (root.Type.MixedContent)
            {
                var mixedMembers = Elements(complex);
                if (mixedMembers is [var optionalSequence] && optionalSequence.Name == Xs + "sequence" &&
                    optionalSequence.Attribute("minOccurs") is not null)
                {
                    Require(complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                        schema.Attribute("defaultAttributes") is null,
                        "An optional mixed sequence requires a direct inline root.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    Attributes(optionalSequence, "minOccurs", "maxOccurs");
                    Require(Occurs(optionalSequence, "minOccurs", 1) == 0 && Occurs(optionalSequence, "maxOccurs", 1) == 1,
                        "An optional mixed sequence permits zero or one group.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    var requiredMembers = Elements(optionalSequence);
                    Require(requiredMembers.Count == 2 && requiredMembers.All(member =>
                        member.Name == Xs + "element" && member.Attribute("ref") is null &&
                        Elements(member).Count == 0 &&
                        (IsAnyTypeElement(member) || ResolveTypeName(member) == Xs + "string")),
                        "An optional mixed sequence requires two local anyType or string particles.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    foreach (var member in requiredMembers)
                        Attributes(member, "name", "type", "form", "minOccurs", "maxOccurs");
                    var requiredChildren = CompileParticles(requiredMembers.ToArray());
                    Require(requiredChildren.All(child => child is { MinOccurs: 1, MaxOccurs: 1 }),
                        "Members of an optional mixed sequence must each occur exactly once.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    if (HasValueConstraint(complex.Parent!))
                        root = new NativeDeclaration(root.Name, root.Type, root.MinOccurs, root.MaxOccurs, root.NamespaceUri)
                        {
                            ValueConstraint = CompileValueConstraint(complex.Parent!, root.Type, allowMixedConstraint: true)
                        };

                    return new NativeDecimalSchema(root, requiredChildren, [], limits)
                    {
                        NestedProfile = true,
                        optionalMixedSequence = true
                    };
                }

                if (complex.Parent == schema && definitions.Count == 1 && declarations.Length == 1 &&
                    schema.Attribute("defaultAttributes") is null && IsPresenceBase(complex))
                    return CompilePresenceBase(complex, root);

                if (targetNamespace.Length == 0 && schema.Attribute("defaultAttributes") is null &&
                    complex.Parent is { } mixedEntry && mixedEntry.Name == Xs + "element" && mixedEntry.Parent == schema &&
                    mixedEntry.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                    complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "mixed") &&
                    complex.Element(Xs + "attributeGroup") is not null &&
                    mixedMembers.All(e => e.Name == Xs + "attributeGroup" || e.Name == Xs + "attribute"))
                {
                    var uses = CompileAttributes(mixedMembers, targetNamespace, attributeForm,
                        decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                    Require(uses.All(a => a.ValueConstraint is null),
                        "Mixed attribute value constraints are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                    // The mixed container supplies the text value. An empty particle list rejects all element children.
                    return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true, AttributeUses = uses };
                }

                if (mixedMembers.Count == 0 && complex.Parent == schema && root.Type.Name is not null)
                {
                    root.Type.IsParticleFreeMixed = true;
                    return new NativeDecimalSchema(root, [], [], limits) { NestedProfile = true };
                }

                if (mixedMembers is [var unordered] && unordered.Name == Xs + "all" &&
                    targetNamespace.Length == 0 && schema.Attribute("defaultAttributes") is null &&
                    Elements(schema) is [var soleOwner] && complex.Parent == soleOwner &&
                    soleOwner.Name == Xs + "element" && Elements(soleOwner).Count == 1 &&
                    soleOwner.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                    complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "mixed"))
                    return TryCompileAll(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                        decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits,
                        cancellationToken, mixedAll: true)!;

                Require(mixedMembers.Count > 0 && (mixedMembers[0].Name == Xs + "sequence" && Elements(mixedMembers[0]).Count > 0 || mixedMembers[0].Name == Xs + "group"), "Mixed content requires a supported sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
            var importedOwner = complex.Parent?.Annotation<NativeImportedTypeNamespace>();
            if (TryCompileEmpty(complex, root, limits, importedOwner?.NamespaceUri ?? targetNamespace, assertionNamespace,
                cancellationToken, importedOwner is null ? attributeForm : "unqualified",
                decimalType, stringType, booleanType, integerType, simple) is { } empty) return empty;
            var binding = modelGroups.BindingFor(complex);
            if (binding?.TypedAlternatives is not null && sharedTypedChoice is not null)
                return new NativeDecimalSchema(root, sharedTypedChoice.Children, [], limits) { ChoiceMinimum = 1 };
            if (binding?.Particle.Name == Xs + "choice" && binding.TypedAlternatives is null)
                return CompileNamedChoice(binding, root, targetNamespace, limits);
            if (TryCompileAll(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken,
                namedAll: binding?.Particle) is { } all) return all;
            if (complex.Parent?.Parent == schema && WildcardChildGroup(schema) is { } group &&
                group.Parent == complex && group.Name == Xs + "choice")
            {
                Attributes(group, "minOccurs", "maxOccurs");
                var minimum = Occurs(group, "minOccurs", 1);
                var maximum = Collapse((string?)group.Attribute("maxOccurs") ?? "") == "unbounded"
                    ? int.MaxValue : Occurs(group, "maxOccurs", 1);
                Check(minimum <= maximum, "Choice minimum exceeds maximum.");
                Require(minimum <= ScalarSequenceOccurrenceLimit && maximum > 0,
                    "Choice bounds exceed the wildcard profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                var alternatives = CompileParticles(Elements(group).ToArray());
                Require(alternatives.All(a => a.Container?.AttributeWildcard is not null && a.Type.EmptyContent),
                    "Expected empty wildcard alternatives.", NativeDecimalUnsupportedReason.DeclarationShape);
                return new NativeDecimalSchema(root, alternatives, [], limits)
                {
                    ChoiceMinimum = minimum, RepeatedChoiceMaximum = maximum,
                    NestedProfile = true, childAttributeWildcards = true
                };
            }
            if (complex.Parent == schema && complex.Attribute("name") is not null &&
                Elements(complex) is [var repeatedChoice] && repeatedChoice.Name == Xs + "choice" && IsRepeatedChoice(repeatedChoice) &&
                Elements(repeatedChoice).Any(branch => branch.Attribute("type") is not null &&
                    definitions.ContainsKey(ResolveTypeName(branch))))
                return TryRecursiveIntChoice(complex, root, repeatedChoice) ?? CompileRepeatedProductChoice(root, repeatedChoice);
            if (complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                schema.Attribute("defaultAttributes") is null &&
                Elements(complex) is [var singletonChoice] && singletonChoice.Name == Xs + "choice" &&
                Collapse((string?)singletonChoice.Attribute("maxOccurs") ?? "") == "unbounded" &&
                Elements(singletonChoice) is [var branch] && branch.Name == Xs + "element" &&
                branch.Attribute("ref") is not null)
                return CompileUnboundedSingletonChoice(complex, root, singletonChoice, branch);
            if (complex.Parent?.Parent == schema && !root.Type.MixedContent &&
                schema.Attribute("defaultAttributes") is null && schema.Attribute("xpathDefaultNamespace") is null &&
                RootIdentityConstraints(complex.Parent!) is [var unionKey] &&
                FindScalarChoiceUnionKey(complex, unionKey, targetNamespace) is { } scalarChoice)
                return CompileScalarChoiceUnionKey(complex, root, scalarChoice, unionKey, targetNamespace, limits);
            if (complex.Parent?.Parent == schema && !root.Type.MixedContent && HasBoundedStrictCatalogChoice(schema) &&
                FindStrictCatalogChoice(complex.Parent!) is { } strictChoice)
            {
                Attributes(complex);
                Attributes(strictChoice, "maxOccurs");
                Attributes(Single(strictChoice, "any"), "namespace", "processContents");
                return new NativeDecimalSchema(root, [], [], limits)
                    { NestedProfile = true, ChoiceMinimum = 1, strictCatalogChoice = true,
                      restrictedGroupChoice = HasRestrictedGroupChoice(schema),
                      strictCatalogChoiceScalarWidth = HasRestrictedGroupChoice(schema) || HasStringStrictCatalogChoice(schema, targetNamespace) ? 1 : 2 };
            }
            if (complex.Parent?.Parent == schema && Elements(complex) is [var boundedChoice] &&
                boundedChoice.Name == Xs + "choice" && Elements(boundedChoice) is [var restrictedBranch] &&
                restrictedBranch.Name == Xs + "element" && restrictedBranch.Attribute("type") is not null &&
                definitions.TryGetValue(ResolveTypeName(restrictedBranch), out var branchDefinition) &&
                NamedSequenceRestriction(branchDefinition) is { } branchRestriction &&
                definitions.TryGetValue(ResolveTypeName(branchRestriction, "base"), out var branchBase) &&
                branchBase.Element(Xs + "sequence")?.Element(Xs + "any") is not null)
            {
                Attributes(complex);
                Attributes(boundedChoice);
                Attributes(restrictedBranch, "name", "type");
                var choiceChildren = CompileParticles([restrictedBranch]);
                Require(choiceChildren[0].Container?.namedStrictWildcardRestriction == true,
                    "Named choice requires the bounded strict wildcard restriction.", NativeDecimalUnsupportedReason.DeclarationShape);
                return new NativeDecimalSchema(root, choiceChildren, [], limits)
                    { NestedProfile = true, ChoiceMinimum = 1, singleContainerChoice = true };
            }

            if (complex.Parent?.Parent == schema && complex.Element(Xs + "choice") is { } singleChoice &&
                schema.Annotation<AttributedChoice>()?.Branch is { } attributedBranch &&
                attributedBranch.Parent == singleChoice)
            {
                Attributes(singleChoice, "minOccurs", "maxOccurs");
                var uses = CompileAttributes(Elements(complex).Skip(1).ToArray(), targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                var alternatives = CompileParticles([attributedBranch]);
                Require(alternatives[0].Container?.Root.Type.EmptyContent == true,
                    "Expected an attribute-only complex choice child.", NativeDecimalUnsupportedReason.DeclarationShape);
                return new NativeDecimalSchema(root, alternatives, [], limits)
                    { NestedProfile = true, ChoiceMinimum = 1, singleContainerChoice = true, AttributeUses = uses };
            }
            if (TryCompileNotationChoice(complex, root) is { } notationChoice) return notationChoice;
            if (TryCompileChoice(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken,
                requested => definitions.ContainsKey(requested) ? Resolve(requested) : null,
                binding?.TypedAlternatives, orderBuyer: numericSelection is not null && complex == orderBuyer) is { } choice)
            {
                if (binding?.TypedAlternatives is not null && modelGroups.LibraryOwner is not null)
                    sharedTypedChoice = choice;
                return choice;
            }
            var members = Elements(complex);
            if (NamedProhibitedAttributeRestriction(complex) is { } prohibited)
                return CompileProhibitedAttributeRestriction(complex, prohibited, root);
            if (members is [var restrictedContent] && NamedSequenceRestriction(complex) is { } restriction)
                return CompileSequenceRestriction(complex, restrictedContent, restriction, root);
            if (targetNamespace.Length == 0 && complex.Parent == schema && complex.Attribute("name") is not null &&
                schema.Attribute("defaultAttributes") is null &&
                complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                ReadNamedAttributeSequence(complex) is { } namedBase &&
                (namedBase.Assertion is not null || namedBase.Unbounded) &&
                Occurs(namedBase.Particle, "minOccurs", 1) == 0)
            {
                var baseChildren = CompileParticles([namedBase.Particle], unboundedAnyTypeParticle: namedBase.Unbounded ? namedBase.Particle : null);
                var baseAttributes = CompileAttributes([namedBase.Attribute], targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                var assertions = namedBase.Assertion is { } baseAssertion
                    ? ImmutableArray.Create(CompileFiniteSequenceAssertion(baseAssertion, baseAttributes[0], baseChildren[0],
                        targetNamespace, assertionNamespace, isBase: true))
                    : ImmutableArray<FiniteSequenceAssertion>.Empty;
                return new NativeDecimalSchema(root, baseChildren, [], limits)
                {
                    NestedProfile = true, AttributeUses = baseAttributes, finiteSequenceAssertions = assertions
                };
            }
            if (targetNamespace.Length == 0 && schema.Attribute("defaultAttributes") is null &&
                complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                members is [var dateContent] && dateContent.Name == Xs + "complexContent" &&
                Elements(dateContent) is [var dateRestriction] && dateRestriction.Name == Xs + "restriction" &&
                dateRestriction.Element(Xs + "sequence") is { } dateSequence &&
                ReadSingletonDateParticle(dateSequence) is { } dateParticle)
                return CompileInlineDateRestriction(complex, dateContent, dateRestriction, dateSequence, dateParticle, root);
            if (members is [var content] && content.Name == Xs + "complexContent" &&
                content.Element(Xs + "extension") is { } assertionExtension &&
                (assertionExtension.Element(Xs + "assert") is not null ||
                    Elements(assertionExtension).Count == 0 && assertionExtension.Attribute("base") is not null &&
                    definitions.TryGetValue(ResolveTypeName(assertionExtension, "base"), out var assertionBase) &&
                    ReadNamedDescendantAssertion(assertionBase) is not null))
                return CompileAssertionExtension(complex, content, root);
            if (complex.Parent == schema && targetNamespace.Length == 0 &&
                schema.Attribute("defaultAttributes") is null && EmptyGroupExtension(complex) is { } groupExtension)
            {
                Attributes(complex, "name");
                Attributes(groupExtension.Parent!);
                Attributes(groupExtension, "base");
                var basisName = ResolveTypeName(groupExtension, "base");
                Require(definitions.TryGetValue(basisName, out var original) &&
                    Elements(original) is [var use] && IsOptionalDirectAttribute(use) &&
                    use.Attribute("type") is not null && ResolveTypeName(use) == Xs + "string" && !HasValueConstraint(use),
                    "Expected an empty base with one optional string attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
                var basis = Resolve(basisName);
                Require(basis.Root.Type.EmptyContent && basis.AttributeUses is [{ NamespaceUri: "" }],
                    "Expected an unqualified base attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
                var added = CompileAttributes(Elements(groupExtension), targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                Require(added.Length > 0 && added.All(a => a.MinOccurs == 0 && a.NamespaceUri == "" &&
                    ReferenceEquals(a, a.CanonicalDeclaration) && (IsAnySimpleType(a.Type) ||
                    a.Type.NamespaceUri == Xs.NamespaceName && a.Type.Name is "int" or "string") &&
                    (a.ValueConstraint is null || a.ValueConstraint.IsFixed && a.Type.Name == "int")),
                    "Expected optional group-local attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
                Require(added.Length < 16, "Extended attribute capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                Check(!added.Any(a => a.ExpandedName == basis.AttributeUses[0].ExpandedName), "Duplicate inherited attribute.");
                var derived = new NativeType(root.Type.Name, false, "", baseName: basisName, derivationBase: basis.Root.Type)
                    { EmptyContent = true, AllowsLocalFixedAttributeApplication = true };
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, 1, 1), [], [], limits)
                    { NestedProfile = true, AttributeUses = basis.AttributeUses.AddRange(added) };
            }
            if (complex.Parent == schema && NamedAllExtension(complex) is { } allExtension)
                return CompileAllExtension(complex, allExtension, root);
            if (complex.Parent == schema && NamedAllRestriction(complex) is { } allRestriction)
                return CompileAllRestriction(complex, allRestriction, root);
            if (TryCompileInlineGroupExtension(complex, root) is { } inlineGroupPlan)
                return inlineGroupPlan;
            if (complex.Parent == schema && complex.Attribute("name") is not null &&
                members is [var productContent] && productContent.Name == Xs + "complexContent" &&
                productContent.Element(Xs + "extension") is { } productExtension &&
                productExtension.Element(Xs + "sequence") is not null)
                return CompileProductExtension(productContent, productExtension, root);
            if (members.Count == 1 && members[0].Name == Xs + "simpleContent")
                return CompileComplex(complex, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                    decimalType, stringType, booleanType, integerType, simple, limits, cancellationToken, anonymousSimple, requested => definitions.ContainsKey(requested) ? Resolve(requested) : null, nestedContext: true, maxStringCharacters: maxStringCharacters, patternCompilation: patternCompilation);
            if (targetNamespace.Length != 0 && complex.Parent == schema &&
                ReadChameleonRecursiveGroup(schema, targetNamespace) is { } recursive && ReferenceEquals(complex, recursive.Type))
            {
                var uses = CompileAttributes([recursive.AttributeGroupUse], targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                Require(uses is [{ MinOccurs: 0, ValueConstraint: null } use] && use.NamespaceUri == targetNamespace &&
                    use.Type.IsString && (recursive.Repeated || use.Type.StringFacets is not null || use.Type.TextFacets is not null),
                    "Recursive group requires the corresponding optional string attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                return new NativeDecimalSchema(root, [], [], limits)
                    {
                        NestedProfile = true, AttributeUses = uses,
                        singletonGlobalSelfReference = !recursive.Repeated,
                        repeatedGlobalSelfReference = recursive.Repeated
                    };
            }
            if (targetNamespace.Length != 0 && complex.Parent is { } recordOwner &&
                recordOwner.Name == Xs + "element" && recordOwner.Parent == schema &&
                schema.Attribute("defaultAttributes") is null && !root.Type.MixedContent &&
                schema.Descendants(Xs + "any").Any(any => any.Parent?.Parent?.Parent?.Parent?.Name == Xs + "sequence" &&
                    Collapse((string?)any.Attribute("processContents") ?? "") == "lax") &&
                members is [var selfSequence, var stringAttribute] && selfSequence.Name == Xs + "sequence" &&
                stringAttribute.Name == Xs + "attribute" && Elements(stringAttribute).Count == 0 &&
                stringAttribute.Attribute("type") is not null && ResolveTypeName(stringAttribute) == Xs + "string" &&
                Elements(selfSequence) is [var self] && self.Name == Xs + "element" && self.Attribute("ref") is not null &&
                ResolveTypeName(self, "ref") == root.ExpandedName)
            {
                Attributes(recordOwner, "name");
                Attributes(complex);
                Attributes(selfSequence);
                Attributes(self, "ref", "minOccurs", "maxOccurs");
                Attributes(stringAttribute, "name", "type", "use", "form");
                Require(Elements(self).Count == 0 && Occurs(self, "minOccurs", 1) == 0 &&
                    Occurs(self, "maxOccurs", 1) == 1 && Form(stringAttribute, "form", attributeForm) == "unqualified" &&
                    Collapse((string?)stringAttribute.Attribute("use") ?? "optional") == "optional",
                    "Recursive lax records require an optional singleton self-reference and optional local string attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var uses = CompileAttributes([stringAttribute], targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                return new NativeDecimalSchema(root, [], [], limits)
                    { NestedProfile = true, recursiveLaxRecord = true, AttributeUses = uses };
            }
            if (targetNamespace.Length != 0 && complex.Parent?.Parent == schema &&
                schema.Attribute("defaultAttributes") is null && defaultForm == "qualified" &&
                schema.Elements(Xs + "element").ToArray() is [_, _] twoRoots &&
                Elements(schema).Count == 2 && !root.Type.MixedContent &&
                twoRoots.SingleOrDefault(element => !ReferenceEquals(element, complex.Parent)) is { } other)
            {
                var draftDefault = (string?)schema.Attribute("xpathDefaultNamespace") ?? "";
                if (FindRecursiveAssertionReference(complex.Parent!, targetNamespace, draftDefault) is not null &&
                    other.Element(Xs + "complexType") is { } documentType &&
                    Elements(documentType) is [var documentSequence] &&
                    FindRepeatedRecursiveReference(documentSequence) is { } documentReference &&
                    ResolveTypeName(documentReference, "ref") == root.ExpandedName)
                    return new NativeDecimalSchema(root, [], [], limits)
                        { NestedProfile = true, recursiveEmptinessAssertion = true };

                if (Elements(complex) is [var entrySequence] &&
                    FindRepeatedRecursiveReference(entrySequence) is { } entryReference &&
                    FindRecursiveAssertionReference(other, targetNamespace, draftDefault) is not null &&
                    ResolveTypeName(entryReference, "ref") == XName.Get(Name(other), targetNamespace))
                {
                    Attributes(complex);
                    var assertionOwner = ResolveElement(ResolveTypeName(entryReference, "ref"));
                    Require(assertionOwner.recursiveEmptinessAssertion, "Expected the admitted recursive assertion declaration.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    return new NativeDecimalSchema(root, [], [], limits)
                        { NestedProfile = true, recursiveAssertionChild = assertionOwner };
                }
            }
            var tail = CompileContentWildcardTail(complex, targetNamespace);
            Require(members.Count >= 1 && (members[0].Name == Xs + "sequence" || members[0].Name == Xs + "group") && tail.Uses.Length + (tail.Wildcard is null ? 0 : 1) + tail.Assertions.Count(e => e.Name == Xs + "assert") == members.Count - 1,
                "Expected an element-only sequence and root attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
            var sequence = members[0];
            var evenInnerCount = members.Count == 2 && targetNamespace.Length == 0 &&
                tail.Assertions is [var countAssertion] && complex.Parent?.Name == Xs + "element" &&
                complex.Parent.Parent == schema && !root.Type.MixedContent && schema.Attribute("defaultAttributes") is null &&
                HasEvenInnerCount(sequence, countAssertion, assertionNamespace);
            XElement[] locals;
            (int Minimum, int Maximum)? singletonSequenceBounds = null;
            if (root.Type.MixedContent && targetNamespace.Length != 0 && schema.Attribute("defaultAttributes") is null &&
                complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                sequence.Name == Xs + "sequence" && Collapse((string?)sequence.Attribute("maxOccurs") ?? "") == "unbounded" &&
                Occurs(sequence, "minOccurs", 1) == 0 && members.Count == 2 && tail.Uses is [var decimalUse] &&
                decimalUse == members[1] && decimalUse.Name == Xs + "attribute" && decimalUse.Attribute("type") is not null &&
                ResolveTypeName(decimalUse) == Xs + "decimal" && Elements(decimalUse).Count == 0 &&
                Form(decimalUse, "form", attributeForm) == "unqualified" &&
                Collapse((string?)decimalUse.Attribute("use") ?? "optional") == "optional" &&
                Elements(sequence) is [var mixedChild] && mixedChild.Name == Xs + "element" &&
                mixedChild.Attribute("type") is not null && ResolveTypeName(mixedChild) == Xs + "string" &&
                Form(mixedChild, "form", Form(schema, "elementFormDefault", "unqualified")) == "qualified" &&
                Elements(mixedChild).Count == 0)
            {
                Attributes(sequence, "minOccurs", "maxOccurs");
                Attributes(mixedChild, "name", "type", "form");
                Attributes(decimalUse, "name", "type", "form", "use");
                locals = [mixedChild];
                singletonSequenceBounds = (0, int.MaxValue);
            }
            else if (sequence.Name == Xs + "sequence" && members.Count == 1 && !root.Type.MixedContent &&
                schema.Attribute("defaultAttributes") is null &&
                (sequence.Attribute("minOccurs") is not null || sequence.Attribute("maxOccurs") is not null) &&
                complex.Parent is { } sequenceMember && sequenceMember.Name == Xs + "element" &&
                sequenceMember.Parent is { } ownerSequence && ownerSequence.Name == Xs + "sequence" &&
                ownerSequence.Parent?.Parent is { } globalOwner && globalOwner.Name == Xs + "element" &&
                globalOwner.Parent == schema &&
                Elements(sequence) is [var singleton] && singleton.Name == Xs + "element" &&
                singleton.Attribute("ref") is null && IsAnyTypeElement(singleton) && Elements(singleton).Count == 0)
            {
                Attributes(sequence, "minOccurs", "maxOccurs");
                Attributes(singleton, "name", "type", "form", "minOccurs", "maxOccurs");
                Require(Occurs(singleton, "minOccurs", 1) == 1 && Occurs(singleton, "maxOccurs", 1) == 1,
                    "Bounded nested sequence requires a required singleton member.", NativeDecimalUnsupportedReason.DeclarationShape);
                var minimum = Occurs(sequence, "minOccurs", 1);
                var maximum = Occurs(sequence, "maxOccurs", 1);
                Check(minimum <= maximum, "Sequence minimum exceeds its maximum.");
                Require(minimum is 0 or 1 && maximum is >= 1 and <= 4,
                    "Nested singleton sequence occurrence is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                locals = [singleton];
                singletonSequenceBounds = (minimum, maximum);
            }
            else if (targetNamespace.Length == 0 && sequence.Name == Xs + "sequence" &&
                members.Count == 1 && sequence.Attribute("minOccurs") is not null &&
                OptionalSingletonMember(schema, complex, sequence) is { } optionalMember)
            {
                locals = [optionalMember];
                singletonSequenceBounds = (0, 1);
            }
            else if (targetNamespace.Length == 0 && sequence.Name == Xs + "sequence" &&
                (members.Count == 1 || evenInnerCount) && !root.Type.MixedContent && schema.Attribute("defaultAttributes") is null &&
                complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                Collapse((string?)sequence.Attribute("maxOccurs") ?? "") == "unbounded" &&
                Elements(sequence) is [var requiredReference] && requiredReference.Name == Xs + "element" &&
                requiredReference.Attribute("ref") is not null)
            {
                Attributes(sequence, "minOccurs", "maxOccurs");
                Require(Occurs(sequence, "minOccurs", 1) == 1 &&
                    Occurs(requiredReference, "minOccurs", 1) == 1 && Occurs(requiredReference, "maxOccurs", 1) == 1,
                    "Repeated singleton group requires a required singleton reference.", NativeDecimalUnsupportedReason.DeclarationShape);
                locals = [requiredReference];
                singletonSequenceBounds = (1, int.MaxValue);
            }
            else if (complex.Parent == schema && complex.Attribute("name") is not null &&
                sequence.Name == Xs + "sequence" && sequence.Attribute("minOccurs") is not null &&
                HasBoundedStrictCatalogChoice(schema))
            {
                Attributes(sequence, "minOccurs");
                Check(Occurs(sequence, "minOccurs", 1) == 1, "The strict choice sequence requires its default minimum.");
                locals = Elements(sequence).ToArray();
            }
            else locals = modelGroups.Expand(sequence).ToArray();
            var alternative = locals.Length == 1 ? locals[0].Element(Xs + "alternative") : null;
            XElement? inheritable = null;
            InheritedScalarAlternative? selector = null;
            InheritedComplexAlternative? complexSelector = null;
            InheritedIntegerAlternatives? integerSelectors = null;
            if (alternative is not null && locals[0].Elements(Xs + "alternative").Skip(1).Any())
            {
                Require(complex.Parent?.Name == Xs + "element" && complex.Parent.Parent?.Name == Xs + "sequence" &&
                    complex.Attributes().All(a => a.IsNamespaceDeclaration) && schema.Attribute("defaultAttributes") is null &&
                    sequence.Name == Xs + "sequence" && locals[0].Parent == sequence && members.Count == 2 &&
                    tail.Uses.Length == 1 && members[1].Name == Xs + "attribute" && members[1] == tail.Uses[0],
                    "Inherited integer alternatives require a local sequence owner and one attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                inheritable = members[1];
                integerSelectors = CompileInheritedIntegerAlternatives(locals[0], inheritable);
            }
            else if (alternative is not null)
            {
                Require(complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                    complex.Attributes().All(a => a.IsNamespaceDeclaration) && schema.Attribute("defaultAttributes") is null &&
                    locals[0].Parent == sequence && members.Count == 2 && tail.Uses.Length == 1 &&
                    members[1].Name == Xs + "attribute" && members[1] == tail.Uses[0],
                    "Inherited scalar alternatives require an anonymous root sequence and one attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                inheritable = members[1];
                if (alternative.Element(Xs + "complexType") is not null)
                    complexSelector = CompileInheritedComplexAlternative(locals[0], alternative, inheritable);
                else
                    selector = CompileInheritedScalarAlternative(locals[0], alternative, inheritable);
            }
            var directRootSequence = complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                !root.Type.MixedContent && schema.Attribute("defaultAttributes") is null && alternative is null &&
                members.Count == 1 && sequence.Name == Xs + "sequence" && locals.All(local => local.Parent == sequence);
            var repeatedDefaultRecord = complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                schema.Attribute("defaultAttributes") is not null && !ReadDefaultAttributesApply(complex) &&
                !root.Type.MixedContent && alternative is null && members.Count == 1 && sequence.Name == Xs + "sequence" &&
                locals is [var recordUse] && recordUse.Parent == sequence && recordUse.Element(Xs + "complexType") is not null &&
                (string?)recordUse.Attribute("maxOccurs") == "unbounded" && RootIdentityConstraints(complex.Parent).Length == 0;
            var suffixOwner = targetNamespace.Length == 0 && complex.Parent?.Name == Xs + "element" &&
                complex.Parent.Parent == schema && !root.Type.MixedContent && !root.IsNillable && alternative is null &&
                sequence.Name == Xs + "sequence" && locals is [var rowSource] && rowSource.Parent == sequence &&
                rowSource.Attribute("ref") is null && tail.Wildcard is null && tail.Assertions.Length == 2 &&
                tail.Uses is [var total] && total.Name == Xs + "attribute" && total.Attribute("type") is not null &&
                ResolveTypeName(total) == Xs + "nonNegativeInteger" && (string?)total.Attribute("use") == "required" &&
                !HasValueConstraint(total) && schema.Attribute("xpathDefaultNamespace") is null;
            var allowExtendedComplex = (directRootSequence || suffixOwner || evenInnerCount) && locals.Length == 1;
            var localStringField = allowExtendedComplex && targetNamespace.Length == 0 &&
                RootIdentityConstraints(complex.Parent!) is [var fieldConstraint] &&
                IsLocalStringFieldConstraint(complex, fieldConstraint);
            var allowTypedSelfUnique = allowExtendedComplex && targetNamespace.Length == 0 &&
                RootIdentityConstraints(complex.Parent!) is [var typedConstraint] &&
                IsLocalTypedSelfUnique(complex, typedConstraint);
            var allowLocalAttributeIdentity = allowExtendedComplex && targetNamespace.Length == 0 &&
                RootIdentityConstraints(complex.Parent!) is [var attributeKey] &&
                FindLocalAttributeIdentityParticle(complex, attributeKey) is not null;
            var namedRowPair = directRootSequence && targetNamespace.Length == 0 && locals.Length == 2 &&
                IsRepeatedNamedRow(locals[0]) && IsUnboundedGlobalReference(locals[1]);
            var pairedComplexReferences = namedRowPair || directRootSequence && locals.Length == 2 &&
                (locals.All(IsUnboundedGlobalReference) || IsPairedIdentitySequence(complex) &&
                    RootIdentityConstraints(complex.Parent!) is [_, var pairedReference] && pairedReference.Name == Xs + "keyref");
            var qualifiedTableIdentity = allowExtendedComplex && schema.Attribute("xpathDefaultNamespace") is null &&
                RootIdentityConstraints(complex.Parent!) is [var tableConstraint] &&
                IsQualifiedTableIdentity(complex, tableConstraint, targetNamespace);
            var localContentUnique = allowExtendedComplex && targetNamespace.Length == 0 &&
                RootIdentityConstraints(complex.Parent!) is [var contentUnique] &&
                FindLocalIntegerContentUniqueField(complex, contentUnique) is not null;
            var schemaDefaultKey = allowExtendedComplex &&
                RootIdentityConstraints(complex.Parent!) is [var defaultKey] &&
                IsSchemaDefaultIntegerKey(schema, complex, defaultKey, targetNamespace);
            var tableAndKey = directRootSequence && (targetNamespace.Length != 0 && IsUnboundedTableAndKey(locals) ||
                HasScalarSelfKeySequence(complex) && RootIdentityConstraints(complex.Parent!) is [_, var tableReference] &&
                tableReference.Name == Xs + "keyref");
            var laxSeries = directRootSequence && locals is [var laxOwner, var referenceSeries] &&
                laxOwner.Element(Xs + "complexType")?.Element(Xs + "sequence")?.Element(Xs + "any") is { } elementWildcard &&
                Collapse((string?)elementWildcard.Attribute("processContents") ?? "") == "lax" &&
                referenceSeries.Attribute("type") is not null && ResolveTypeName(referenceSeries) == Xs + "string" &&
                Collapse((string?)referenceSeries.Attribute("maxOccurs") ?? "") == "unbounded" &&
                Occurs(referenceSeries, "minOccurs", 1) == 0;
            var unionSeries = directRootSequence && locals.Length > 1 &&
                locals.All(local => (string?)local.Attribute("maxOccurs") == "unbounded" &&
                    local.Attribute("type") is not null && local.Attribute("ref") is null &&
                    simple.TryGetValue(ResolveTypeName(local), out var type) && type.IsUnion &&
                    type.UnionMembers.Any(member => member.CalendarKind == XdmExactCalendarKind.DateTime));
            var sharedBudget = !laxSeries && !pairedComplexReferences && !tableAndKey && directRootSequence && locals.Length == 2 &&
                locals.Any(HasExtendedSequenceMaximum);
            var directLexicalSequence = locals.Length > 1 && members.Count == 1 && !root.Type.MixedContent &&
                sequence.Name == Xs + "sequence" && locals.All(local => local.Parent == sequence) &&
                schema.Attribute("defaultAttributes") is null;
            var allowOuterKey = directRootSequence && locals.Length == 1;
            var nestedReference = allowOuterKey && Elements(locals[0]) is [var ownerType, var candidateKey] &&
                ownerType.Name == Xs + "complexType" && candidateKey.Name == Xs + "key"
                ? FindBoundedNestedKeyReference(locals[0])
                : null;
            if (nestedReference is not null) admittedNestedReferences.Add(nestedReference);
            var inheritableReferenceOwnerShape = targetNamespace.Length == 0 &&
                complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                schema.Attribute("defaultAttributes") is null && !root.Type.MixedContent && !root.IsNillable &&
                sequence.Name == Xs + "sequence" && locals is [var reference] &&
                reference.Parent == sequence && reference.Attribute("ref") is not null &&
                tail.Wildcard is null && tail.Assertions.Length == 0 && tail.Uses is [var temporalUse] &&
                temporalUse.Name == Xs + "attribute" && (temporalUse.Attribute("type") is null ||
                    ResolveTypeName(temporalUse) == Xs + "string" || ResolveTypeName(temporalUse) == Xs + "language") &&
                temporalUse.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "ref" || a.Name == "name" || a.Name == "use" || a.Name == "form" ||
                    a.Name == "type" || a.Name == "inheritable") &&
                Elements(temporalUse).Count == 0 &&
                Collapse((string?)temporalUse.Attribute("use") ?? "optional") == "optional";
            var allowUnboundedInheritedReference = inheritableReferenceOwnerShape && IsUnboundedGlobalReference(locals[0]);
            var repeatedAnyType = complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                !root.Type.MixedContent && schema.Attribute("defaultAttributes") is null && alternative is null &&
                sequence.Name == Xs + "sequence" && locals is [var itemUse] && itemUse.Parent == sequence &&
                IsAnyTypeElement(itemUse) &&
                (string?)itemUse.Attribute("maxOccurs") == "unbounded" && tail.Wildcard is null &&
                tail.Assertions.Length == 0 && tail.Uses is [var requiredDate] && requiredDate.Name == Xs + "attribute" &&
                requiredDate.Attribute("ref") is not null && (string?)requiredDate.Attribute("use") == "required" &&
                schema.Elements(Xs + "attribute").Any(global => global.Attribute("type") is not null &&
                    ResolveTypeName(global) == Xs + "date" &&
                    AttributeReferenceName(requiredDate) == XName.Get(Name(global), targetNamespace));
            var children = CompileParticles(locals, alternative, allowExtendedComplex || repeatedDefaultRecord, integerSelectors is null ? null : locals[0],
                directLexicalSequence, sharedBudget || unionSeries, allowBoundedOuterKey: allowOuterKey,
                pairedComplexReferences: pairedComplexReferences, tableAndKey: tableAndKey, localStringField: localStringField, allowTypedSelfUnique: allowTypedSelfUnique,
                allowLocalAttributeIdentity: allowLocalAttributeIdentity, qualifiedTableIdentity: qualifiedTableIdentity, schemaDefaultKey: schemaDefaultKey,
                localContentUnique: localContentUnique, unboundedChoiceBranch: laxSeries ? locals[1] : null,
                singletonSequenceBounds: singletonSequenceBounds, allowUnboundedInheritedReference: allowUnboundedInheritedReference,
                unboundedAnyTypeParticle: repeatedAnyType ? locals[0] : null);
            Require(!laxSeries || children[0].Container?.nestedLaxSequence is not null,
                "Unbounded string references require the admitted nested lax owner.", NativeDecimalUnsupportedReason.DeclarationShape);
            if (unionSeries)
                Require(RootIdentityConstraints(complex.Parent!).Length == 0 &&
                    children.All(child => child is { Container: null, MinOccurs: 0, MaxOccurs: int.MaxValue,
                        IsNillable: false, ValueConstraint: null } && child.Type.IsUnion && child.LocalTypeAlternatives.IsEmpty),
                    "Expected optional temporal union particles.", NativeDecimalUnsupportedReason.DeclarationShape);
            else if (sharedBudget)
            {
                var originalPair = AdmitsSharedSequenceParticle(locals[0], children[0], ["int", "string", "string"]) &&
                    AdmitsSharedSequenceParticle(locals[1], children[1], ["int", "string", "float", "int"]);
                var expandedPair = AdmitsSharedSequenceParticle(locals[0], children[0], ["int", "string", "string"],
                        allowOptionalIntegerAttribute: true) &&
                    AdmitsSharedSequenceParticle(locals[1], children[1], ["int", "string", "float", "int", "int"]);
                Require(originalPair || expandedPair, "Shared occurrence requires the admitted pair of named scalar sequences.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            }
            int? complexCapacity = children is [{ MinOccurs: 0, MaxOccurs: int.MaxValue, Container: { } purchaseItem }] &&
                IsUnboundedPurchaseItemSource(locals[0]) && AdmitsPurchaseItem(purchaseItem)
                ? PurchaseItemAssessmentCapacity : null;
            if (integerTable is { } source && source.Row.Parent?.Parent == complex && children[0].MaxOccurs == int.MaxValue)
                complexCapacity = ScalarSequenceOccurrenceLimit;
            if (repeatedDefaultRecord)
                Require(children is [{ MinOccurs: 0 or 1, MaxOccurs: int.MaxValue, IsNillable: false, Container: { } recordPlan }] &&
                    AdmitsDefaultRecord(recordPlan), "Expected a flat record with default attributes.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            if (pairedComplexReferences)
            {
                Require(IsQualifiedNestedPair(complex)
                    ? children[0].Container is { } nestedRow && AdmitsQualifiedReferenceRow(nestedRow, targetNamespace) &&
                        children[1].Container is { } keyTarget && AdmitsQualifiedAttributeOwner(keyTarget, targetNamespace)
                    : namedRowPair
                    ? children[0].Container is { } row && AdmitsStringRow(row) &&
                        children[1].Container is { } keyOwner && AdmitsLocalAttributeIdentityOwner(keyOwner) &&
                        AdmitsPairedComplexReference(keyOwner)
                    : children.All(child => child.Container is { } container &&
                        (AdmitsPairedComplexReference(container) || IsAttributeReferencePair(complex) &&
                            (HasTwoOptionalStrings(container) || IsFixedStringOwner(container)))),
                    "Paired references require two admitted complex containers.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                complexCapacity = ScalarSequenceOccurrenceLimit / 2;
            }
            if (tableAndKey)
                Require(children is [{ Container: { } namedTable }, { Container: null, IsNillable: false,
                    ValueConstraint: null, Type: { Name: "string", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } } scalarKey] &&
                    AdmitsUnboundedStringTable(namedTable, named: true, keyTable: true) && scalarKey.NamespaceUri == targetNamespace &&
                    scalarKey.LocalTypeAlternatives.IsEmpty && ReferenceEquals(scalarKey, scalarKey.CanonicalDeclaration),
                    "The string table requires a local string key particle in the table namespace.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            var boundedQualifiedTable = qualifiedTableIdentity && children is [{ Container: { } qualifiedTable }] &&
                AdmitsQualifiedTableIdentity(qualifiedTable);
            var boundedStringTable = tableAndKey || boundedQualifiedTable || allowExtendedComplex && targetNamespace.Length == 0 &&
                children is [{ MaxOccurs: int.MaxValue, Container: { } table }] &&
                IsUnboundedGlobalReference(locals[0]) && AdmitsUnboundedStringTable(table, localField: localStringField);
            if (boundedStringTable || allowTypedSelfUnique || allowLocalAttributeIdentity) complexCapacity = ScalarSequenceOccurrenceLimit;
            var boundedInnerSeries = allowExtendedComplex && children is
                [{ MinOccurs: 1, MaxOccurs: int.MaxValue, Container: { boundedInnerOwner: true } }];
            Require(!evenInnerCount || boundedInnerSeries && children[0].SubstitutionMembers.IsEmpty,
                "Child count requires the bounded inner series.", NativeDecimalUnsupportedReason.AssertionGrammar);
            if (boundedInnerSeries)
                complexCapacity = Math.Min(3, 63 / NestedBudget(children[0].Container!, cancellationToken).Nodes);
            else if (!boundedStringTable && !allowLocalAttributeIdentity && (allowExtendedComplex || repeatedDefaultRecord) && children[0].Container is { } repeated && !children[0].Type.IsAnyType &&
                (children[0].MaxOccurs > ScalarSequenceOccurrenceLimit || AdmitsRepeatedNamedSequence(locals[0], repeated)))
            {
                var budget = NestedBudget(repeated, cancellationToken);
                // The admitted anyType leaf can contribute one value even when its plan has no scalar particles.
                var scalars = Math.Max(1, budget.Scalars);
                var attributeCapacity = budget.Attributes == 0 ? 64 : 64 / budget.Attributes;
                var capacity = Math.Min(63 / budget.Nodes, Math.Min(16 / scalars, attributeCapacity));
                if (children[0].MaxOccurs > capacity) complexCapacity = capacity;
                Require(budget.Depth < 4 && capacity >= children[0].MinOccurs,
                    "Repeated complex sequence capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            }
            var localIdDefault = alternative is null && tail.Wildcard is null && tail.Assertions.Length == 0 &&
                sequence.Name == Xs + "sequence" && locals.Length == 1 && locals[0].Parent == sequence
                ? FindNamedRootIdDefault(complex, root, children[0], tail.Uses)
                : null;
            var allowMultipleIdDefaults = alternative is null && tail.Wildcard is null && tail.Assertions.Length == 0 &&
                sequence.Name == Xs + "sequence" && locals.All(local => local.Parent == sequence) &&
                AllowsMultipleNestedIdDefaults(complex, root, children, tail.Uses, attributeForm);
            var boundedImplicitAttributes = targetNamespace.Length == 0 &&
                complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                sequence.Name == Xs + "sequence" && locals is [var innerParticle] && innerParticle.Parent == sequence &&
                innerParticle.Attribute("ref") is null && innerParticle.Element(Xs + "complexType") is not null &&
                !root.Type.MixedContent && !root.IsNillable && schema.Attribute("defaultAttributes") is null &&
                tail.Wildcard is null &&
                children is [{ MinOccurs: 0, MaxOccurs: 4, IsNillable: false, ValueConstraint: null,
                    Container: { boundedSingletonSequence: true } inner }] &&
                inner.Children is [{ MinOccurs: 0, MaxOccurs: 4 }] &&
                tail.Uses.Length == 2 && tail.Uses.All(attribute => attribute.Name == Xs + "attribute" &&
                    attribute.Attribute("ref") is null && !HasValueConstraint(attribute) && Elements(attribute).Count == 0 &&
                    Form(attribute, "form", attributeForm) == "unqualified" &&
                    (attribute.Attribute("type") is null || ResolveTypeName(attribute) == Xs + "string")) &&
                tail.Uses.Count(attribute => Collapse((string?)attribute.Attribute("use") ?? "optional") == "required") == 1;
            var suffixes = suffixOwner && children is [{ MinOccurs: 1, IsNillable: false, ValueConstraint: null,
                Container: { suffixItem: true } itemPlan } entry] && entry.SubstitutionMembers.IsEmpty &&
                MatchesSuffixAssertions(tail.Assertions[0], tail.Assertions[1], entry.ExpandedName.LocalName,
                    Name(tail.Uses[0]), itemPlan.AttributeUses[0].ExpandedName.LocalName);
            Require(tail.Uses.Length == 0 || tail.Assertions.Length == 0 || boundedImplicitAttributes || suffixes,
                "Structural assertions with application attributes are excluded.", NativeDecimalUnsupportedReason.Attributes);
            var innerAssertions = boundedImplicitAttributes && tail.Assertions.Length != 0
                ? CompileBoundedInnerAssertions(tail.Assertions, children[0], targetNamespace, assertionNamespace, cancellationToken)
                : null;
            var temporalOwner = inheritableReferenceOwnerShape &&
                children is [{ MinOccurs: 1 } referenced] &&
                (referenced.MaxOccurs <= ScalarSequenceOccurrenceLimit ||
                    allowUnboundedInheritedReference && referenced.MaxOccurs == int.MaxValue) &&
                referenced.SubstitutionMembers.IsEmpty &&
                (IsTemporalUnionReference(referenced) ||
                    referenced.Container is { Children: [var temporalTerminal], AttributeUses.Length: 1 } eventOwner &&
                    eventOwner.AttributeUses[0] is { MinOccurs: 0, NamespaceUri: "", ValueConstraint: null } &&
                    IsTemporalUnionReference(temporalTerminal));
            var chapterOwner = inheritableReferenceOwnerShape &&
                children is [{ MinOccurs: 1, Container: { } chapterTarget } chapterReference] &&
                (chapterReference.MaxOccurs <= 4 ||
                    allowUnboundedInheritedReference && chapterReference.MaxOccurs == int.MaxValue) &&
                chapterReference.SubstitutionMembers.IsEmpty &&
                (!chapterTarget.chapterAlternatives.IsEmpty || chapterTarget.chapterReferenceOwner);
            if ((temporalOwner || chapterOwner) && tail.Uses[0].Attribute("inheritable") is { } inheritableFlag)
            {
                Check(Collapse(inheritableFlag.Value) is "true" or "1" or "false" or "0",
                    "Invalid inheritable attribute flag.");
                inheritable = tail.Uses[0];
            }
            var attributes = CompileAttributes(tail.Uses, targetNamespace, attributeForm,
                decimalType, stringType, booleanType, integerType, simple, cancellationToken, inheritable,
                localIdDefault, allowMultipleIdDefaults: allowMultipleIdDefaults, allowImplicitTypes: boundedImplicitAttributes || temporalOwner || chapterOwner);
            var parityEligible = sequence.Name == Xs + "sequence" && locals.Length == 1 && locals[0].Parent == sequence &&
                locals[0].Attribute("ref") is null && alternative is null && attributes.IsEmpty && tail.Wildcard is null &&
                !root.Type.MixedContent &&
                children is [{ MinOccurs: 1, MaxOccurs: 1, IsNillable: false, Container: null } child] &&
                ReferenceEquals(child.Type, integerType) && child.ValueConstraint is null;
            var parity = tail.Assertions is [var assertion] && TryCompileIntegerParity(assertion, children, parityEligible);
            var ascending = false;
            if (tail.Assertions is [var order] && AscendingIntegerMatch(order) is { } match)
            {
                Attributes(order, "test", "xpathDefaultNamespace");
                var variable = match.Groups["var"].Value;
                var name = XName.Get(match.Groups["child"].Value, AssertionNamespace(order, targetNamespace, assertionNamespace));
                Require(variable == match.Groups["left"].Value && variable == match.Groups["right"].Value &&
                    name.LocalName == match.Groups["next"].Value && Elements(order).Count == 0 &&
                    complex.Parent == schema && Elements(schema).Count == 2 && declarations is [var seriesOwner] &&
                    seriesOwner.Attribute("type") is not null && ResolveTypeName(seriesOwner) == XName.Get(Name(complex), targetNamespace) &&
                    !ReadNillable(seriesOwner) && !root.Type.MixedContent && schema.Attribute("defaultAttributes") is null &&
                    sequence.Name == Xs + "sequence" && locals is [var particle] && particle.Parent == sequence &&
                    particle.Attribute("ref") is null && alternative is null && attributes.IsEmpty && tail.Wildcard is null &&
                    children is [{ MinOccurs: 1, Container: null, IsNillable: false, ValueConstraint: null, Type.IsInteger: true } item] &&
                    item.ExpandedName == name && item.SubstitutionMembers.IsEmpty,
                    "Ascending order requires one matching local integer particle.", NativeDecimalUnsupportedReason.AssertionGrammar);
                ascending = true;
            }
            var countedAttribute = targetNamespace.Length == 0 && schema.Attribute("defaultAttributes") is null &&
                complex.Parent?.Name == Xs + "element" && complex.Parent.Parent == schema &&
                !root.IsNillable && !root.Type.MixedContent && alternative is null &&
                sequence.Name == Xs + "sequence" && tail.Assertions.Length == 1 &&
                attributes.IsEmpty && tail.Wildcard is null &&
                locals is [var itemSource] && itemSource.Parent == sequence &&
                Elements(itemSource) is [var itemType] && itemType.Name == Xs + "complexType" &&
                Elements(itemType) is [var labelSource] && labelSource.Name == Xs + "attribute" &&
                labelSource.Attribute("ref") is null && labelSource.Attribute("type") is not null &&
                ResolveTypeName(labelSource) == Xs + "string" &&
                children is [{ MaxOccurs: <= 4, IsNillable: false, Container: { } emptyItem }] &&
                emptyItem.Children.IsEmpty && !emptyItem.Root.Type.MixedContent &&
                emptyItem.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } label]
                ? label.ExpandedName : null;
            var descendantLeaf = complex.Parent?.Name == Xs + "element" &&
                (complex.Parent.Parent == schema || complex.Parent.Parent?.Name == Xs + "sequence") &&
                members.Count == 2 && sequence.Name == Xs + "sequence" && tail.Assertions.Length == 1 && attributes.IsEmpty &&
                tail.Wildcard is null && !root.Type.MixedContent &&
                locals is [var branchSource] && branchSource.Parent == sequence &&
                Elements(branchSource) is [var branchType] && branchType.Name == Xs + "complexType" &&
                Elements(branchType) is [var branchSequence] && branchSequence.Name == Xs + "sequence" &&
                children is [{ MinOccurs: 1, MaxOccurs: 1, IsNillable: false, Container: { } assertionBranch }] &&
                assertionBranch.AttributeUses.IsEmpty && assertionBranch.AttributeWildcard is null &&
                assertionBranch.StrictSuffix is null && assertionBranch.Interleave is null &&
                assertionBranch.ChoiceMinimum is null && assertionBranch.AllMinimum is null &&
                !assertionBranch.Root.Type.MixedContent &&
                assertionBranch.Children is [{ Container: null, MaxOccurs: <= ScalarSequenceOccurrenceLimit } leaf] &&
                ReferenceEquals(leaf.Type, stringType) && leaf.ExpandedName != root.ExpandedName
                ? leaf.ExpandedName : null;
            if (descendantLeaf is null && ReadNamedDescendantAssertion(complex) is not null &&
                children is [{ Container: null, MaxOccurs: <= ScalarSequenceOccurrenceLimit } baseLeaf] &&
                ReferenceEquals(baseLeaf.Type, stringType) && ReferenceEquals(baseLeaf, baseLeaf.CanonicalDeclaration) &&
                baseLeaf.SubstitutionMembers.IsEmpty)
                descendantLeaf = baseLeaf.ExpandedName;
            var plan = new NativeDecimalSchema(root, children, [], limits)
            {
                AttributeUses = attributes,
                CompiledAttributeWildcard = tail.Wildcard,
                NestedProfile = true,
                boundedSingletonSequence = singletonSequenceBounds is not null,
                boundedInnerOwner = boundedImplicitAttributes,
                temporalReferenceOwner = temporalOwner,
                chapterReferenceOwner = chapterOwner,
                boundedInnerSeries = boundedInnerSeries,
                boundedInnerAssertions = innerAssertions,
                assertEvenInnerCount = evenInnerCount,
                assertAscendingIntegers = ascending,
                orderedSuffixes = suffixes,
                structuralAssertions = suffixes || ascending || parity || evenInnerCount || innerAssertions is not null ? []
                    : CompileStructuralAssertions(tail.Assertions, targetNamespace, assertionNamespace, cancellationToken,
                        descendantLeaf, countedAttribute: countedAttribute),
                assertEvenIntegerChild = parity,
                canExtendIntegerSequence = parityEligible,
                localKeys = localKeyTree ? BindLocalKeys(locals, identityNames) : null,
                extendedComplexCapacity = localKeyTree ? 64 : complexCapacity,
                boundedStringTable = boundedStringTable,
                allowsMultipleIdDefaults = allowMultipleIdDefaults,
                sharedSequenceBudget = sharedBudget || unionSeries,
                boundedDeepSequence = directRootSequence && AdmitsBoundedDeepSequence(children, nestedReference is not null),
                inheritedScalarAlternative = selector,
                inheritedComplexAlternative = complexSelector,
                inheritedIntegerAlternatives = integerSelectors
            };
            if (directRootSequence && locals is [var owner] && Elements(owner) is [var inlineType, var outerKey] &&
                inlineType.Name == Xs + "complexType" && outerKey.Name == Xs + "key")
            {
                Require(plan.boundedDeepSequence, "The outer key requires the bounded depth-five sequence.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(outerKey, "name");
                Check(identityNames.Add(Name(outerKey)), "Duplicate identity-constraint name.");
                var parts = Elements(outerKey);
                Require(parts.Count == 2 && parts[0].Name == Xs + "selector" && parts[1].Name == Xs + "field",
                    "The outer key requires one selector and one field.", NativeDecimalUnsupportedReason.DeclarationShape);
                var selectorElement = parts[0];
                var fieldElement = parts[1];
                Attributes(selectorElement, "xpath");
                Attributes(fieldElement, "xpath");
                Require(Elements(selectorElement).Count == 0 && Elements(fieldElement).Count == 0,
                    "The outer key requires plain selector and field declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
                var selectedOwner = children[0].Container!.Children[0];
                var selectedField = selectedOwner.Container!.Children[1];
                Require(ResolveIdentityConstraintName(selectorElement) == selectedOwner.ExpandedName &&
                    ResolveIdentityConstraintName(fieldElement, allowSelfStep: true) == selectedField.ExpandedName,
                    "The outer key must select the optional inner owner and its sibling terminal.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                plan.boundedOuterKey = (selectedOwner, selectedField);
                if (nestedReference is not null)
                {
                    Attributes(nestedReference, "name", "refer");
                    Check(identityNames.Add(Name(nestedReference)), "Duplicate identity-constraint name.");
                    Check(nestedReference.Attribute("refer") is not null, "Key reference requires a refer QName.");
                    Require(ResolveTypeName(nestedReference, "refer") == XName.Get(Name(outerKey), targetNamespace),
                        "The nested reference must name the ancestor key.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var referenceParts = Elements(nestedReference);
                    Require(referenceParts.Count == 2 && referenceParts[0].Name == Xs + "selector" &&
                        referenceParts[1].Name == Xs + "field", "The nested reference requires one selector and one field.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    var referenceSelector = referenceParts[0];
                    var referenceField = referenceParts[1];
                    Attributes(referenceSelector, "xpath");
                    Attributes(referenceField, "xpath");
                    var referenceOwner = selectedOwner.Container.Children[0];
                    var terminal = referenceOwner.Container!.Children[0];
                    Require(Elements(referenceSelector).Count == 0 && Elements(referenceField).Count == 0 &&
                        Collapse((string?)referenceSelector.Attribute("xpath") ?? "") == "." &&
                        ResolveIdentityConstraintName(referenceField, allowSelfStep: true) == terminal.ExpandedName,
                        "The nested reference must select itself and its required terminal.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    plan.boundedNestedKeyReference = (referenceOwner, terminal);
                }
            }
            if (directRootSequence && children is [{ Container: { } sourceRow } sourceUse, { Container: { } targetRow } targetUse] &&
                sourceRow.Children is [{ MaxOccurs: > 1 }] && AdmitsPairedComplexReference(sourceRow) &&
                AdmitsLocalAttributeIdentityOwner(targetRow) && sourceUse.SubstitutionMembers.IsEmpty &&
                targetUse.SubstitutionMembers.IsEmpty && locals.All(local => local.Attribute("ref") is not null))
                plan.pairedChildFields = true;
            NestedBudget(plan, cancellationToken);
            return plan;
        }

        NativeDecimalSchema? TryCompileNotationChoice(XElement complex, NativeDeclaration root)
        {
            if (complex.Parent?.Name != Xs + "element" || complex.Parent.Parent != schema ||
                schema.Attribute("defaultAttributes") is not null ||
                ReadNotationChoiceAlternatives(complex) is not { } alternatives)
                return null;

            var typeNames = alternatives.Select(branch => ResolveTypeName(branch)).ToArray();
            if (!typeNames.Any(definitions.ContainsKey) || !typeNames.Any(name =>
                simple.TryGetValue(name, out var type) && type.InterchangeKind == NativeInterchangeKind.Notation))
                return null;

            foreach (var alternative in alternatives)
                Attributes(alternative, "name", "type", "form", "minOccurs", "maxOccurs");
            var recordSource = alternatives[Array.FindIndex(typeNames, definitions.ContainsKey)];
            var unboundedRecord = (string?)recordSource.Attribute("maxOccurs") == "unbounded" ? recordSource : null;
            var children = CompileParticles(alternatives.ToArray(), unboundedChoiceBranch: unboundedRecord);
            Check(children[0].ExpandedName != children[1].ExpandedName, "Competing direct choice element particles.");
            var record = children.Single(child => child.Container is not null);
            var notation = children.Single(child => child.Container is null);
            var plan = record.Container!;
            Require(record.MinOccurs == 1 && (record.MaxOccurs is 1 or 2 || unboundedRecord is not null) &&
                notation.MinOccurs == 1 && notation.MaxOccurs == 1 &&
                plan.Root.Type is { Name: not null, MixedContent: false, ContentType: null, IsComplexRestriction: false } &&
                plan.ChoiceMinimum is null && plan.AllMinimum is null && plan.Interleave is null &&
                plan.StrictSuffix is null && plan.OptionalElementWildcard is null && plan.AttributeWildcard is null &&
                !plan.ClosedDefaultAttributeOptOut && plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
                plan.AttributeUses is [{ MinOccurs: 0, ValueConstraint: null, Type.InterchangeKind: NativeInterchangeKind.Notation } use] &&
                ReferenceEquals(use, use.CanonicalDeclaration) &&
                plan.Children.Length == 3 && plan.Children.All(child =>
                    child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Type.IsAnyType: true,
                        Container: { Children.IsEmpty: true } } &&
                    ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty),
                "NOTATION choice requires a closed named record with three required anyType leaves.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(root, children, [], limits)
            {
                ChoiceMinimum = 1,
                notationChoice = true,
                notationChoiceRecordCapacity = unboundedRecord is null ? null : ScalarSequenceOccurrenceLimit / plan.Children.Length
            };
        }

        NativeDecimalSchema CompileUnboundedSingletonChoice(XElement complex, NativeDeclaration root,
            XElement choice, XElement source)
        {
            Attributes(complex);
            Attributes(choice, "minOccurs", "maxOccurs");
            var minimum = Occurs(choice, "minOccurs", 1);
            Require(minimum is 0 or 1, "Singleton choice minimum is outside the profile.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var reference = CompileElementReference(source, allowComplex: true);
            Require(reference is
                {
                    MinOccurs: 1, MaxOccurs: 1, SubstitutionMembers.IsEmpty: true,
                    Container.Root: { IsNillable: false, ValueConstraint: null, Type.HasProhibitedLocalAttribute: true }
                },
                "Unbounded singleton choice requires a bare global reference to the named empty attribute restriction.",
                NativeDecimalUnsupportedReason.DeclarationShape);

            // Repeating a choice with exactly one singleton term is equivalent to repeating that term.
            var particle = new NativeDeclaration(reference!.Name, reference.Type, minimum, int.MaxValue,
                reference.NamespaceUri, referencedDeclaration: reference.CanonicalDeclaration)
            {
                Container = reference.Container
            };
            return new NativeDecimalSchema(root, [particle], [], limits)
            {
                NestedProfile = true,
                extendedComplexCapacity = ScalarSequenceOccurrenceLimit
            };
        }

        NativeDecimalSchema? TryRecursiveIntChoice(XElement complex, NativeDeclaration root, XElement choice)
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                Elements(schema).Count != 2 || declarations is not [var entry] ||
                entry.Attribute("type") is null || ResolveTypeName(entry) != XName.Get(Name(complex)) ||
                Elements(entry).Count != 0 || root.Type.MixedContent ||
                Collapse((string?)choice.Attribute("minOccurs") ?? "") != "0" ||
                Collapse((string?)choice.Attribute("maxOccurs") ?? "") != "unbounded" ||
                Elements(choice) is not [var first, var second] ||
                !IsPlainBranch(first) || !IsPlainBranch(second)) return null;

            var (self, leaf) = ResolveTypeName(first) == Xs + "int" ? (second, first) : (first, second);
            if (ResolveTypeName(self) != ResolveTypeName(entry) || ResolveTypeName(leaf) != Xs + "int")
                return null;

            Attributes(entry, "name", "type");
            Attributes(complex, "name");
            Attributes(choice, "minOccurs", "maxOccurs");
            Attributes(self, "name", "type");
            Attributes(leaf, "name", "type");
            Check(Name(self) != Name(leaf), "Recursive choice branches must have distinct names.");

            // Keep the local declaration without constructing a cyclic container graph.
            var bundle = new NativeDeclaration(Name(self), root.Type, 1, 1);
            var item = CompileParticles([leaf]).Single();
            return new NativeDecimalSchema(root, [bundle, item], [], limits)
                { NestedProfile = true, recursiveIntChoice = true, RecursiveChoiceDepth = fourSteps ? 5 : 4 };

            static bool IsPlainBranch(XElement branch) => branch.Name == Xs + "element" &&
                branch.Attribute("name") is not null && branch.Attribute("type") is not null &&
                Elements(branch).Count == 0;
        }

        NativeDecimalSchema CompileRepeatedProductChoice(NativeDeclaration root, XElement choice)
        {
            Attributes(choice, "minOccurs", "maxOccurs");
            var minimum = Occurs(choice, "minOccurs", 1);
            var maximum = Collapse(choice.Attribute("maxOccurs")!.Value) == "unbounded"
                ? int.MaxValue : Occurs(choice, "maxOccurs", 1);
            var alternatives = Elements(choice);
            Require(!root.Type.MixedContent && schema.Attribute("defaultAttributes") is null &&
                minimum is 0 or 1 && maximum >= 2 && alternatives.Count is >= 2 and <= 4 &&
                alternatives.All(branch => branch.Name == Xs + "element" && branch.Attribute("type") is not null &&
                    branch.Attribute("ref") is null && branch.Attribute("block") is null && Elements(branch).Count == 0),
                "Repeated choice requires the bounded product branch shape.", NativeDecimalUnsupportedReason.DeclarationShape);
            var children = CompileParticles(alternatives.ToArray());
            Require(children.All(branch =>
                branch is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: { } plan } &&
                branch.Type is { Name: not null, MixedContent: false, ContentType: null } &&
                plan is { ChoiceMinimum: null, AllMinimum: null, AttributeWildcard: null, Interleave: null,
                    ClosedDefaultAttributeOptOut: false } &&
                plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
                plan.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null, Type.TextKind: NativeTextKind.ID }] &&
                (plan.Children.Select(child => child.Type.Name).SequenceEqual(["decimal", "string", "string", "string"]) ||
                 plan.Children.Select(child => child.Type.Name).SequenceEqual(["decimal", "string", "string", "string", "string", "date"])) &&
                plan.Children.All(child => child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
                    child.Type.NamespaceUri == Xs.NamespaceName && ReferenceEquals(child, child.CanonicalDeclaration) &&
                    child.SubstitutionMembers.IsEmpty)),
                "Repeated choice requires closed named product records with optional ID attributes.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(root, children, [], limits)
            {
                ChoiceMinimum = minimum,
                RepeatedChoiceMaximum = maximum,
                NestedProfile = true
            };
        }

        ImmutableArray<NativeDeclaration> CompileStrictWildcardPrefix(XElement element, bool allowTypedLocalPrefix = false)
        {
            var typed = allowTypedLocalPrefix && element.Attribute("type") is not null;
            var members = Elements(element);
            var lexicalTable = typed && members.Count == 2 && members.All(member => member.Name == Xs + "alternative");
            Require(element.Name == Xs + "element" && element.Attribute("ref") is null &&
                (typed || element.Attribute("type") is null) && (members.Count == 0 || lexicalTable),
                "The strict wildcard prefix requires a local implicit-anyType element.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(element, typed ? ["name", "type", "form", "minOccurs", "maxOccurs"] : ["name", "form", "minOccurs", "maxOccurs"]);
            Require(Occurs(element, "minOccurs", 1) == 1 && Occurs(element, "maxOccurs", 1) == 1,
                "The strict wildcard prefix requires exactly one occurrence.", NativeDecimalUnsupportedReason.DeclarationShape);
            var prefix = CompileParticles([element], directLexicalSequence: lexicalTable);
            if (typed)
                Require(prefix[0].Container is
                    {
                        Root.Type: { Name: not null, IsComplexRestriction: false, ContentType.IsString: true },
                        AttributeUses: [{ Name: "type", NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } use],
                        AttributeWildcard: null
                    } && use.Type.Name == "integer" && use.Type.NamespaceUri == Xs.NamespaceName,
                    "The typed strict wildcard prefix requires named string simple content and an optional integer attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            return prefix;
        }

        NativeDecimalSchema CompileInlineDateRestriction(XElement complex, XElement content, XElement restriction,
            XElement sequence, XElement particle, NativeDeclaration root)
        {
            Attributes(complex);
            Attributes(content);
            Attributes(restriction, "base");
            Attributes(sequence);
            Attributes(particle, "name", "type", "form");
            var members = Elements(restriction);
            Require(members[0] == sequence && (members.Count == 1 ||
                members.Count == 2 && members[1].Name == Xs + "assert"),
                "Inline date restriction admits one sequence and an optional assertion.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            if (members.Count == 2) CompileRootDateCastability(members[1]);
            Require(!root.IsNillable && !HasValueConstraint(complex.Parent!),
                "Inline date restriction requires a non-nillable owner without a value constraint.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var baseName = ResolveTypeName(restriction, "base");
            Require(definitions.TryGetValue(baseName, out var definition) && definition.Parent == schema &&
                Elements(definition) is [var baseSequence] && ReadSingletonDateParticle(baseSequence) is { } baseParticle &&
                baseSequence.Attributes().All(a => a.IsNamespaceDeclaration) &&
                baseParticle.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type" || a.Name == "form"),
                "Inline date restriction requires a named bare singleton date sequence.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var basis = Resolve(baseName);
            var children = CompileParticles([particle]);
            Require(basis.Children is [{ } baseChild] && basis.AttributeUses.IsEmpty &&
                !basis.Root.Type.MixedContent && basis.AttributeWildcard is null &&
                ReferenceEquals(children[0].Type, baseChild.Type),
                "Inline date restriction requires the original built-in date type.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            Check(children[0].ExpandedName == basis.Children[0].ExpandedName,
                "Inline date restriction changes the base particle name.");
            var type = new NativeType(null, true, root.Type.NamespaceUri, baseName: baseName,
                derivationBase: basis.Root.Type, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, root.MinOccurs,
                root.MaxOccurs, root.NamespaceUri), children, [], limits)
                { NestedProfile = true, inlineDateRestriction = true, rootDateCastability = members.Count == 2 };
        }

        NativeDecimalSchema CompileSequenceRestriction(XElement complex, XElement content, XElement restriction, NativeDeclaration root)
        {
            Require(complex.Parent == schema && schema.Attribute("defaultAttributes") is null,
                "Sequence restriction requires a named owner without default attributes.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(complex, "name");
            Attributes(content);
            Attributes(restriction, "base");
            var baseName = ResolveTypeName(restriction, "base");
            if (targetNamespace.Length == 0 && Elements(content).Count == 1 &&
                definitions.TryGetValue(baseName, out var sequenceBaseDefinition) && sequenceBaseDefinition.Parent == schema &&
                sequenceBaseDefinition.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                ReadNamedAttributeSequence(sequenceBaseDefinition) is { } baseShape &&
                Occurs(baseShape.Particle, "minOccurs", 1) == 0 &&
                ReadNamedAttributeSequence(restriction) is { } restrictedShape)
            {
                var basis = Resolve(baseName);
                var restrictedChildren = CompileParticles([restrictedShape.Particle], unboundedAnyTypeParticle: restrictedShape.Unbounded ? restrictedShape.Particle : null);
                var restrictedAttributes = CompileAttributes([restrictedShape.Attribute], targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                var baseChild = basis.Children.Single();
                var derivedChild = restrictedChildren[0];
                Check(derivedChild.ExpandedName == baseChild.ExpandedName &&
                    ReferenceEquals(derivedChild.Type, baseChild.Type),
                    "Named restriction changes the original particle name or type.");
                Check(derivedChild.MinOccurs >= baseChild.MinOccurs && derivedChild.MaxOccurs <= baseChild.MaxOccurs,
                    "Named restriction widens the base particle bounds.");
                var baseUse = basis.AttributeUses.Single();
                Check(restrictedAttributes[0].ExpandedName == baseUse.ExpandedName &&
                    ReferenceEquals(restrictedAttributes[0].Type, baseUse.Type),
                    "Named restriction changes the original attribute name or type.");
                var restrictedType = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                    derivationBase: basis.Root.Type, isComplexRestriction: true);
                var restrictedAssertions = basis.finiteSequenceAssertions;
                if (restrictedShape.Assertion is { } derivedAssertion)
                    restrictedAssertions = restrictedAssertions.Add(CompileFiniteSequenceAssertion(derivedAssertion,
                        restrictedAttributes[0], derivedChild, targetNamespace, assertionNamespace, isBase: false));
                return new NativeDecimalSchema(
                    new NativeDeclaration(root.Name, restrictedType, root.MinOccurs, root.MaxOccurs, root.NamespaceUri),
                    restrictedChildren, [], limits)
                {
                    NestedProfile = true, AttributeUses = restrictedAttributes, finiteSequenceAssertions = restrictedAssertions
                };
            }
            if (Elements(schema).Count == 3 && definitions.Count == 2 && declarations.Length == 1 &&
                Elements(content).Count == 1 &&
                Elements(restriction) is [var restrictedOpen, var restrictedSequence] &&
                restrictedOpen.Name == Xs + "openContent" && restrictedSequence.Name == Xs + "sequence" &&
                Collapse((string?)restrictedOpen.Attribute("mode") ?? "") == "suffix" &&
                Elements(restrictedSequence).Count == 1 &&
                definitions.TryGetValue(baseName, out var suffixBase) && suffixBase != complex &&
                suffixBase == admittedSuffixRestrictionBase)
            {
                var basis = Resolve(baseName);
                Require(basis.StrictSuffix?.NamespaceConstraint is { IsSkip: true, Mode: "enumeration" } &&
                    basis.Children is [{ MinOccurs: 1, MaxOccurs: int.MaxValue }, ..],
                    "Suffix restriction requires a named skip base with an unbounded leading particle.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(restrictedOpen, "mode");
                var derivedType = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                    derivationBase: basis.Root.Type, isComplexRestriction: true);
                var restrictedPlan = CompileOpenSequence(
                    new NativeDeclaration(root.Name, derivedType, root.MinOccurs, root.MaxOccurs, root.NamespaceUri),
                    restrictedOpen, restrictedSequence, ownerKind: "Restricted");
                var child = restrictedPlan.Children.Single();
                var baseChild = basis.Children[0];
                Check(child.MinOccurs == 1 && child.ExpandedName == baseChild.ExpandedName &&
                    ReferenceEquals(child.Type, baseChild.Type),
                    "Restricted suffix sequence must retain one required occurrence of the leading base particle.");
                var constraint = restrictedPlan.StrictSuffix!.NamespaceConstraint;
                Check(constraint.Mode == "enumeration" && constraint.Namespaces.All(basis.StrictSuffix!.NamespaceConstraint.Allows),
                    "Restricted suffix namespaces must be allowed by the base wildcard.");
                return restrictedPlan;
            }

            if (ReadEmptyComplexContentRestriction(complex) is not null)
            {
                if (redefinedBase is NativeXmlAttributeDefaults { Redefine: true, Basis: not null } xml &&
                    xml.Name == baseName && root.ExpandedName == baseName)
                    return CompileXmlRestriction(root, xml, limits);
                if (redefinedBase is NativeRedefinedInterleaveBase interleave && interleave.Name == baseName && root.ExpandedName == baseName)
                    return CompileEmptyOpenContentRestriction(root, restriction, null,
                        new NativeType(null, true, baseName.NamespaceName), interleave.Wildcard);
                if (definitions.TryGetValue(baseName, out var openBase) &&
                    (openBase == repeatedLaxBase || openBase.Element(Xs + "openContent") is not null))
                {
                    var basis = Resolve(baseName);
                    Require(basis.Interleave is { IsLax: true } && basis.Children.IsEmpty && basis.AttributeUses.IsEmpty &&
                        !basis.Root.Type.MixedContent && basis.AttributeWildcard is null,
                        "Empty open-content restriction requires a named lax interleave base.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    return CompileEmptyOpenContentRestriction(root, restriction, baseName, basis.Root.Type, basis.Interleave!,
                        allowInterleave: openBase == repeatedLaxBase);
                }
            }

            var sequence = Single(restriction, "sequence");
            Require(Elements(content).Count == 1 && Elements(restriction).Count == 1,
                "Sequence restriction requires only a direct sequence.", NativeDecimalUnsupportedReason.DeclarationShape);

            if (definitions.TryGetValue(baseName, out var wildcardBasis) &&
                wildcardBasis.Element(Xs + "sequence")?.Element(Xs + "any") is not null &&
                Resolve(baseName) is { namedStrictWildcard: { } wildcard } basisPlan)
            {
                Attributes(sequence);
                var members = Elements(sequence);
                Require(members.Count == basisPlan.Children.Length + 1,
                    "Strict wildcard restriction requires the base prefix followed by one particle.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var candidate = members[^1];
                if (!basisPlan.Children.IsEmpty && candidate.Name == Xs + "choice")
                {
                    Attributes(candidate, "minOccurs", "maxOccurs");
                    Require(Occurs(candidate, "minOccurs", 1) == 1 && Occurs(candidate, "maxOccurs", 1) == 1,
                        "The wildcard restriction choice requires exactly one occurrence.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    candidate = Single(candidate, "element");
                }
                Require(candidate.Name == Xs + "element" && candidate.Attribute("ref") is not null,
                    "Strict wildcard restriction requires one global element reference.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var prefix = basisPlan.Children.IsEmpty ? [] : CompileStrictWildcardPrefix(members[0]);
                if (!prefix.IsEmpty)
                    Check(prefix[0].ExpandedName == basisPlan.Children[0].ExpandedName &&
                        ReferenceEquals(prefix[0].Type, basisPlan.Children[0].Type),
                        "Restriction changes the leading element of the base sequence.");
                var child = CompileElementReference(candidate, allowComplex: true)!;
                Require(prefix.IsEmpty || prefix[0].ExpandedName != child.ExpandedName,
                    "Same-name local and global particles require separate qualification.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Require(child.Type.IsAnyType && !child.IsNillable && child.ValueConstraint is null &&
                    child.SubstitutionMembers.IsEmpty,
                    "Strict wildcard restriction requires an implicit anyType declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
                Check(child.MinOccurs >= wildcard.Minimum && child.MaxOccurs == 1,
                    "Restriction widens the wildcard occurrence interval.");
                Check(wildcard.Constraint.AllowsName(child.ExpandedName, false),
                    "Restriction names an element excluded by the wildcard.");
                var type = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                    derivationBase: basisPlan.Root.Type, isComplexRestriction: true);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, 1, 1, root.NamespaceUri),
                    prefix.Add(child), [], limits) { NestedProfile = true, namedStrictWildcardRestriction = true };
            }

            if (definitions.TryGetValue(baseName, out var implicitBasis) && IsChameleonAnyTypeSequence(implicitBasis))
            {
                Attributes(implicitBasis, "name");
                Attributes(Single(implicitBasis, "sequence"));
                Attributes(sequence);
                var basis = Resolve(baseName);
                Require(basis.AttributeUses.IsEmpty && basis.Children is [_, _] &&
                    basis.Children[0].ExpandedName != basis.Children[1].ExpandedName &&
                    basis.Children.All(child => child.NamespaceUri == targetNamespace && child is { MinOccurs: 1,
                        MaxOccurs: >= 1 and <= 5, IsNillable: false, ValueConstraint: null, Type.IsAnyType: true }),
                    "AnyType sequence restriction requires two distinct bounded base members in the schema namespace.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var particles = Elements(sequence).ToArray();
                Require(particles.All(IsBoundedImplicitAnyTypeParticle),
                    "AnyType sequence restriction requires implicit-anyType particles.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Check(particles.Length == basis.Children.Length, "Restriction omits or adds a sequence particle.");
                var restricted = CompileParticles(particles);
                for (var index = 0; index < restricted.Length; index++)
                {
                    var child = restricted[index];
                    var baseChild = basis.Children[index];
                    Check(child.ExpandedName == baseChild.ExpandedName, "Restriction adds or reorders a sequence particle.");
                    Check(child.MinOccurs >= baseChild.MinOccurs && child.MaxOccurs <= baseChild.MaxOccurs,
                        "Restriction widens a base particle occurrence range.");
                    Require(child.MinOccurs == 1 && ReferenceEquals(child.Type, baseChild.Type),
                        "AnyType sequence restriction requires the original types and required derived particles.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                }

                var type = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                    derivationBase: basis.Root.Type, isComplexRestriction: true);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, root.MinOccurs,
                    root.MaxOccurs, root.NamespaceUri), restricted, [], limits) { NestedProfile = true };
            }

            Require(definitions.TryGetValue(baseName, out var baseDefinition) &&
                Elements(baseDefinition) is [var baseSequence, var baseAttribute] &&
                baseSequence.Name == Xs + "sequence" && baseAttribute.Name == Xs + "attribute",
                "Sequence restriction requires a direct sequence base with one attribute.", NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(baseDefinition!, "name");
            var baseMembers = Elements(baseDefinition!);
            Attributes(baseMembers[1], "name", "type", "use", "form");
            ReadRestrictionSequence(baseMembers[0]);
            var basePlan = Resolve(baseName);
            Require(basePlan.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } use] &&
                ReferenceEquals(use.Type, booleanType),
                "Sequence restriction requires an optional unqualified Boolean base attribute.", NativeDecimalUnsupportedReason.Attributes);

            var children = CompileParticles(ReadRestrictionSequence(sequence));
            var position = 0;
            foreach (var baseChild in basePlan.Children)
            {
                if (position < children.Length && children[position].ExpandedName == baseChild.ExpandedName)
                {
                    Check(children[position].MinOccurs >= baseChild.MinOccurs, "Restriction relaxes a required base particle.");
                    position++;
                }
                else Check(baseChild.MinOccurs == 0, "Restriction omits a required base particle.");
            }
            Check(position == children.Length, "Restriction adds or reorders a sequence particle.");

            var derived = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                derivationBase: basePlan.Root.Type, isComplexRestriction: true);
            return new NativeDecimalSchema(
                new NativeDeclaration(root.Name, derived, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), children, [], limits)
            {
                NestedProfile = true,
                AttributeUses = basePlan.AttributeUses
            };
        }

        (XElement Particle, XElement Attribute, XElement? Assertion, bool Unbounded)? ReadNamedAttributeSequence(XElement source)
        {
            var members = Elements(source);
            if (members.Count is < 2 or > 3 || members.Count == 3 && members[2].Name != Xs + "assert")
                return null;
            var sequence = members[0];
            var attribute = members[1];
            if (sequence.Name != Xs + "sequence" || attribute.Name != Xs + "attribute" ||
                sequence.Attributes().Any(a => !a.IsNamespaceDeclaration) ||
                Elements(sequence) is not [var particle] || particle.Name != Xs + "element" ||
                particle.Attribute("ref") is not null || !IsAnyTypeElement(particle) ||
                particle.Attributes().Any(a => !a.IsNamespaceDeclaration &&
                    a.Name != "name" && a.Name != "type" && a.Name != "form" && a.Name != "minOccurs" && a.Name != "maxOccurs"))
                return null;
            var maximum = Collapse((string?)particle.Attribute("maxOccurs") ?? "1");
            var unbounded = maximum == "unbounded";
            if (!unbounded && (!int.TryParse(maximum, NumberStyles.None, CultureInfo.InvariantCulture, out var max) || max is < 1 or > 4))
                return null;
            if (!int.TryParse(Collapse((string?)particle.Attribute("minOccurs") ?? "1"),
                    NumberStyles.None, CultureInfo.InvariantCulture, out var min) || min is < 0 or > 1 ||
                attribute.Attribute("type") is null || ResolveTypeName(attribute) != Xs + "string" ||
                attribute.Attribute("ref") is not null || Elements(attribute).Count != 0 ||
                Collapse((string?)attribute.Attribute("use") ?? "optional") != "optional" ||
                Form(attribute, "form", attributeForm) != "unqualified" || HasValueConstraint(attribute))
                return null;
            return (particle, attribute, members.Count == 3 ? members[2] : null, unbounded);
        }

        NativeDecimalSchema CompileProhibitedAttributeRestriction(XElement complex, XElement attribute, NativeDeclaration root)
        {
            Require(complex.Parent == schema && schema.Attribute("defaultAttributes") is null &&
                schema.Attribute("finalDefault") is null,
                "Prohibition requires a named restriction without schema attribute or derivation defaults.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var restriction = attribute.Parent!;
            Attributes(complex, "name");
            Attributes(restriction.Parent!);
            Attributes(restriction, "base");
            Attributes(attribute, "name", "use", "form");
            Require(Elements(attribute).Count == 0 && attribute.Attribute("name") is not null &&
                Form(attribute, "form", attributeForm) == "unqualified",
                "Prohibition requires a bare unqualified local attribute.", NativeDecimalUnsupportedReason.Attributes);
            var attributeName = Name(attribute, NativeDecimalUnsupportedReason.Attributes);

            var baseName = ResolveTypeName(restriction, "base");
            NativeType baseType;
            ImmutableArray<NativeDeclaration> baseUses;
            if (redefinedBase is NativeRedefinedAttributeBase original && original.Name == baseName &&
                root.ExpandedName == baseName)
            {
                baseType = new NativeType(null, false, baseName.NamespaceName) { EmptyContent = true };
                baseUses = CompileAttributes([original.Attribute], "", "unqualified",
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
            }
            else
            {
                Require(definitions.TryGetValue(baseName, out var baseDefinition) &&
                    Elements(baseDefinition) is [var baseAttribute] && baseAttribute.Name == Xs + "attribute",
                    "Prohibition requires an empty named base with one local attribute.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(baseDefinition!, "name");
                var basis = Resolve(baseName);
                baseType = basis.Root.Type;
                baseUses = basis.AttributeUses;
            }
            Require(baseType is { EmptyContent: true, MixedContent: false } &&
                baseUses is [{ NamespaceUri: "", ValueConstraint: null } use] &&
                use.Name == attributeName && ReferenceEquals(use, use.CanonicalDeclaration) &&
                ReferenceEquals(use.Type, stringType),
                "Prohibition requires the matching unconstrained local string attribute.",
                NativeDecimalUnsupportedReason.Attributes);
            Check(baseUses[0].MinOccurs == 0, "A required base attribute cannot be prohibited.");

            var derived = new NativeType(root.Type.Name, false, root.Type.NamespaceUri, baseName: baseName,
                derivationBase: baseType, isComplexRestriction: true)
            {
                EmptyContent = true,
                HasProhibitedLocalAttribute = true
            };
            return new NativeDecimalSchema(
                new NativeDeclaration(root.Name, derived, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits)
            {
                NestedProfile = true
            };
        }

        NativeDecimalSchema CompileEmptyOpenContentRestriction(NativeDeclaration root, XElement restriction,
            XName? baseName, NativeType basis, NativeStrictAttributeWildcard baseWildcard,
            bool allowInterleave = false)
        {
            Attributes(restriction.Element(Xs + "sequence")!);

            NativeSuffixOpenContent? suffix = null;
            NativeStrictAttributeWildcard? interleave = null;
            if (restriction.Element(Xs + "openContent") is { } openContent)
            {
                Attributes(openContent, "mode");
                var mode = Collapse((string?)openContent.Attribute("mode") ?? "interleave");
                Require(mode == "suffix" || allowInterleave && mode == "interleave",
                    "Empty open-content restriction requires a suffix.", NativeDecimalUnsupportedReason.DeclarationShape);
                var wildcard = Single(openContent, "any");
                Attributes(wildcard, "namespace", "processContents");
                var constraint = CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true);
                Require(constraint.IsLax && constraint.Mode == "enumeration",
                    mode == "interleave" ? "Restricted interleave requires a finite lax namespace set." :
                        "Restricted suffix requires a finite lax namespace set.", NativeDecimalUnsupportedReason.DeclarationShape);
                Check(constraint.Namespaces.All(baseWildcard.Allows),
                    mode == "interleave" ? "Restricted interleave namespaces must be allowed by the base wildcard." :
                        "Restricted suffix namespaces must be allowed by the base wildcard.");
                if (mode == "interleave") interleave = constraint;
                else suffix = new NativeSuffixOpenContent(constraint);
            }

            var derived = new NativeType(root.Type.Name, true, root.Type.NamespaceUri, baseName: baseName,
                derivationBase: basis, isComplexRestriction: true) { EmptyContent = suffix is null && interleave is null };
            return new NativeDecimalSchema(
                new NativeDeclaration(root.Name, derived, root.MinOccurs, root.MaxOccurs, root.NamespaceUri), [], [], limits)
            {
                NestedProfile = true,
                Interleave = interleave,
                StrictSuffix = suffix
            };
        }

        XElement[] ReadRestrictionSequence(XElement sequence)
        {
            Attributes(sequence);
            var locals = Elements(sequence).ToArray();
            foreach (var local in locals)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Require(local.Name == Xs + "element" && local.Attribute("type") is not null &&
                    ResolveTypeName(local) == Xs + "string" && Elements(local).Count == 0 &&
                    Occurs(local, "maxOccurs", 1) == 1,
                    "Sequence restriction supports only local string particles with maximum one.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Attributes(local, "name", "type", "minOccurs", "maxOccurs", "form");
            }
            return locals;
        }

        NativeDecimalSchema CompileAllRestriction(XElement complex, XElement restriction, NativeDeclaration root)
        {
            Attributes(complex, "name");
            Attributes(restriction.Parent!);
            Attributes(restriction, "base");
            var baseName = ResolveTypeName(restriction, "base");
            Require(schema.Attribute("defaultAttributes") is null &&
                schema.Element(Xs + "defaultOpenContent") is null && schema.Attribute("finalDefault") is null &&
                definitions.TryGetValue(baseName, out var source) &&
                Elements(source) is [var open, var all] && open.Name == Xs + "openContent" && all.Name == Xs + "all",
                "All restriction requires a named open all base and no schema defaults.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var basis = Resolve(baseName);
            NativeSuffixOpenContent? suffix = null;
            if (restriction.Element(Xs + "openContent") is { } openContent)
            {
                Attributes(openContent, "mode");
                var constraint = CompileLaxInterleaveWildcard(openContent, targetNamespace);
                Require(integerGroupOwner is not null && constraint.Mode == "##any" &&
                    basis.Interleave is { IsLax: true, Mode: "##any" },
                    "Derived all suffix requires an unrestricted lax base and wildcard.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                suffix = new NativeSuffixOpenContent(constraint);
            }
            var restricted = TryCompileAll(restriction, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken, suffix: suffix)!;
            Require(basis is { AllMinimum: 1, Interleave.IsLax: true } && restricted.AllMinimum == 1 &&
                basis.Children.All(IsRequiredLocalInteger) && restricted.Children.All(IsRequiredLocalInteger) &&
                basis.Children.Select(child => child.ExpandedName).ToHashSet()
                    .SetEquals(restricted.Children.Select(child => child.ExpandedName)),
                "All restriction requires identical required local integer particles.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var type = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                baseName: baseName, derivationBase: basis.Root.Type, isComplexRestriction: true);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, 1, 1, root.NamespaceUri),
                restricted.Children, [], limits) { AllMinimum = 1, NestedProfile = true, StrictSuffix = suffix };

            bool IsRequiredLocalInteger(NativeDeclaration child) =>
                child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, SubstitutionMembers.IsEmpty: true } &&
                ReferenceEquals(child, child.CanonicalDeclaration) && ReferenceEquals(child.Type, integerType);
        }

        NativeDecimalSchema CompileRepeatedSkipBase(NativeDeclaration root, XElement openContent,
            XElement skipSequence, XElement firstSkip)
        {
            Attributes(openContent, "mode");
            var source = Single(openContent, "any");
            Attributes(source, "namespace", "processContents");
            var constraint = CompileStrictAttributeWildcard(source, "", allowLax: true);
            Require(constraint is { Mode: "enumeration", IsSkip: true } && !constraint.Allows(""),
                "The base skip wildcard must exclude local names.", NativeDecimalUnsupportedReason.DeclarationShape);
            var particles = Elements(skipSequence);
            foreach (var particle in particles)
            {
                Attributes(particle, "name", "minOccurs", "maxOccurs", "type");
                Require(IsAnyTypeElement(particle) || particle.Attribute("type") is not null &&
                    ResolveTypeName(particle) == Xs + "int",
                    "Expected local anyType or int particles.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
            var declared = CompileParticles(particles.ToArray(), unboundedAnyTypeParticle: firstSkip);
            Require(declared[0].MinOccurs == 1 && declared.Skip(1).All(p => p.MinOccurs == 0 && p.MaxOccurs == 1),
                "Expected a required repeated particle followed by optional singletons.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(root, declared, [], limits) { NestedProfile = true, Interleave = constraint };
        }

        NativeDecimalSchema CompileAllExtension(XElement complex, XElement extension, NativeDeclaration root)
        {
            Attributes(complex, "name");
            Attributes(extension.Parent!);
            Attributes(extension, "base");
            var openContent = extension.Element(Xs + "openContent");
            var baseName = ResolveTypeName(extension, "base");
            Require(schema.Attribute("defaultAttributes") is null &&
                schema.Element(Xs + "defaultOpenContent") is null && schema.Attribute("finalDefault") is null &&
                definitions.ContainsKey(baseName),
                "All extension requires a named base and no schema defaults.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var source = definitions[baseName];
            Attributes(source, "name");
            var baseMembers = Elements(source);
            Require(openContent is null
                    ? baseMembers is [var closedAll] && closedAll.Name == Xs + "all"
                    : baseMembers is [var baseOpen, var openAll] && baseOpen.Name == Xs + "openContent" && openAll.Name == Xs + "all",
                "All extension requires a closed or open all base matching the extension profile.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var basis = Resolve(baseName);
            NativeStrictAttributeWildcard? interleave = null;
            NativeSuffixOpenContent? allSuffix = null;
            if (openContent is not null)
            {
                Attributes(openContent, "mode");
                var wildcard = CompileLaxInterleaveWildcard(openContent, targetNamespace);
                if (Collapse((string?)openContent.Attribute("mode") ?? "") == "suffix")
                    allSuffix = new NativeSuffixOpenContent(wildcard);
                else
                    interleave = wildcard;
                var baseWildcard = basis.StrictSuffix?.NamespaceConstraint ?? (interleave is null ? null : basis.Interleave);
                Require(wildcard is { Mode: "##any", IsLax: true } && baseWildcard is { Mode: "##any", IsLax: true },
                    "Open all extension requires unrestricted lax wildcards on the base and extension.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            }
            var append = TryCompileAll(extension, root, targetNamespace, defaultForm, attributeForm, assertionNamespace,
                decimalType, stringType, booleanType, integerType, simple, anonymousSimple, limits, cancellationToken,
                suffix: allSuffix, interleave: interleave)!;
            var children = basis.Children.AddRange(append.Children);
            Require(basis.AllMinimum == 1 && append.AllMinimum == 1 && children.All(child =>
                    child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Type.IsComplex: false,
                        Type.IsCompound: false, Type.IsAnyType: false } &&
                    ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty),
                "All extension requires required direct atomic members.", NativeDecimalUnsupportedReason.DeclarationShape);
            Require(children.Length <= ScalarSequenceOccurrenceLimit, "Extended all member capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            Check(children.Select(child => child.ExpandedName).Distinct().Count() == children.Length,
                "Competing inherited and appended all element particles.");
            var type = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                baseName: baseName, derivationBase: basis.Root.Type);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, 1, 1, root.NamespaceUri), children, [], limits)
                { AllMinimum = 1, NestedProfile = true, Interleave = interleave, StrictSuffix = allSuffix };
        }

        NativeDecimalSchema? TryCompileInlineGroupExtension(XElement complex, NativeDeclaration root)
        {
            if (targetNamespace.Length != 0 || schema.Attribute("defaultAttributes") is not null ||
                complex.Parent is not { } owner || owner.Name != Xs + "element" || owner.Parent != schema ||
                Elements(complex) is not [var content] || content.Name != Xs + "complexContent" ||
                Elements(content) is not [var extension] || extension.Name != Xs + "extension" ||
                extension.Attribute("base") is null || Elements(extension) is not [var group] ||
                group.Name != Xs + "group" || group.Attribute("ref") is null) return null;

            var baseName = ResolveTypeName(extension, "base");
            if (!definitions.TryGetValue(baseName, out var definition) ||
                Elements(definition) is not [var sequence] || sequence.Name != Xs + "sequence" ||
                Elements(sequence) is not [var first] || !RequiredLeaf(first)) return null;

            Attributes(owner, "name");
            Attributes(complex);
            Attributes(content);
            Attributes(extension, "base");
            Attributes(definition, "name");
            Attributes(sequence);
            var particles = modelGroups.Expand(group);
            Require(particles is [var leaf] && RequiredLeaf(leaf) && Name(first) != Name(leaf),
                "Inline extension requires one distinct local group leaf.", NativeDecimalUnsupportedReason.DeclarationShape);

            var basis = Resolve(baseName);
            var added = CompileParticles(particles.ToArray()).Single();
            var derived = new NativeType(null, true, "", baseName: baseName, derivationBase: basis.Root.Type);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, 1, 1, root.NamespaceUri),
                basis.Children.Add(added), [], limits) { NestedProfile = true };

            static bool RequiredLeaf(XElement element) =>
                element.Name == Xs + "element" && element.Attribute("name") is not null && !element.HasElements &&
                element.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name" || a.Name == "type") &&
                (element.Attribute("type") is null || ResolveTypeName(element) == Xs + "string");
        }

        NativeDecimalSchema CompileProductExtension(XElement content, XElement extension, NativeDeclaration root)
        {
            Attributes(content);
            Attributes(extension, "base");
            if (numericSelection is not null && extension == orderExtension)
            {
                var orderBaseName = ResolveTypeName(extension, "base");
                var orderBase = Resolve(orderBaseName);
                Require(orderBase.Root.Type.EmptyContent && orderBase.AttributeUses.IsEmpty &&
                    orderBase.Children.IsEmpty, "Expected an empty order base.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var members = Elements(extension);
                var fields = CompileParticles(Elements(members[0]).ToArray());
                var uses = CompileAttributes(members.Skip(1).ToList(), targetNamespace, attributeForm,
                    decimalType, stringType, booleanType, integerType, simple, cancellationToken);
                var orderType = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                    baseName: orderBaseName, derivationBase: orderBase.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, orderType, 1, 1, root.NamespaceUri),
                    fields, [], limits)
                {
                    NestedProfile = true, AttributeUses = uses, structuralAssertions = orderBase.structuralAssertions,
                    orderAmounts = orderBase.orderAmounts
                };
            }
            if (suffixExtensionBase is not null && Elements(content) is [var sole] && sole == extension &&
                Elements(extension) is [var open, var empty] && open.Name == Xs + "openContent" &&
                empty.Name == Xs + "sequence" && Elements(empty).Count == 0 &&
                !root.Type.MixedContent && schema.Attribute("defaultAttributes") is null)
            {
                Attributes(content.Parent!, "name");
                Attributes(open, "mode");
                Attributes(empty);
                var key = ResolveTypeName(extension, "base");
                var inherited = Resolve(key);
                Require(inherited.Interleave is not null && !inherited.Root.Type.MixedContent &&
                    inherited.Children is [{ MinOccurs: 1, MaxOccurs: int.MaxValue }, ..],
                    "An empty extension requires the repeated interleave base.", NativeDecimalUnsupportedReason.DeclarationShape);
                var combined = inherited.Interleave!;
                if (Collapse((string?)open.Attribute("mode") ?? "interleave") == "none")
                    Check(Elements(open).Count == 0, "Closed content cannot declare a wildcard.");
                else
                {
                    Require(Collapse((string?)open.Attribute("mode") ?? "interleave") == "interleave" &&
                        combined is { Mode: "enumeration", IsSkip: true },
                        "Expected an enumerated skip interleave base.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var exclusion = Single(open, "any");
                    Attributes(exclusion, "notNamespace", "processContents");
                    var additional = CompileStrictAttributeWildcard(exclusion, targetNamespace, allowLax: true);
                    Require(additional is { Mode: "not", IsSkip: true },
                        "Expected a negative skip interleave wildcard.", NativeDecimalUnsupportedReason.DeclarationShape);
                    // A union with the complement of B excludes only the names in B outside A.
                    combined = additional with { Namespaces = additional.Namespaces.Except(combined.Namespaces) };
                }
                var extendedType = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                    baseName: key, derivationBase: inherited.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, extendedType, 1, 1, root.NamespaceUri),
                    inherited.Children, [], limits) { NestedProfile = true, Interleave = combined };
            }
            Require(!root.Type.MixedContent && schema.Attribute("defaultAttributes") is null &&
                Elements(content) is [var member] && member == extension &&
                Elements(extension) is [var suffix] && suffix.Name == Xs + "sequence",
                "Product extension requires a bare element-only sequence.", NativeDecimalUnsupportedReason.DeclarationShape);
            var sequence = extension.Element(Xs + "sequence")!;
            Attributes(sequence);
            var baseName = ResolveTypeName(extension, "base");
            if (chainedSequence && content.Parent!.Annotation<NativeImportedTypeNamespace>() is not null &&
                definitions.TryGetValue(baseName, out var importedBase) &&
                importedBase.Annotation<NativeImportedTypeNamespace>() is not null &&
                baseName.NamespaceName != root.Type.NamespaceUri)
            {
                var inherited = Resolve(baseName);
                var added = CompileParticles([Single(sequence, "element")]).Single();
                Require(inherited.Children is [var first] && first.NamespaceUri == baseName.NamespaceName &&
                    added.NamespaceUri == root.Type.NamespaceUri, "Expected two qualified imported leaves.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var importedType = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                    baseName: baseName, derivationBase: inherited.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, importedType, 1, 1, root.NamespaceUri),
                    inherited.Children.Add(added), [], limits) { NestedProfile = true };
            }
            if (targetNamespace.Length == 0 && MixedRowExtension(content.Parent!) is not null)
            {
                NativeType originalType;
                NativeDeclaration inheritedChild;
                if (redefinedBase is NativeRedefinedStringBase prior && prior.Name == baseName && root.ExpandedName == baseName)
                {
                    Require(IsBareStringLeaf(prior.Particle, false), "Expected a required original string.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    originalType = new NativeType(null, true, "");
                    inheritedChild = CompileParticles([prior.Particle]).Single();
                }
                else
                {
                    Require(definitions.TryGetValue(baseName, out var sourceType) && RequiredStringBase(sourceType) is not null,
                        "Mixed row extension requires a required string base.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var originalPlan = Resolve(baseName);
                    originalType = originalPlan.Root.Type;
                    inheritedChild = originalPlan.Children.Single();
                }
                var addedChild = CompileParticles([Single(sequence, "element")]).Single();
                Require(inheritedChild.ExpandedName != addedChild.ExpandedName,
                    "Mixed row particles must be distinct.", NativeDecimalUnsupportedReason.DeclarationShape);
                var rowType = new NativeType(root.Type.Name, true, "", baseName: baseName, derivationBase: originalType);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, rowType, 1, 1, ""),
                    [inheritedChild, addedChild], [], limits) { NestedProfile = true };
            }
            if (targetNamespace.Length == 0 && StringRowExtension(content.Parent!) is not null &&
                definitions.TryGetValue(baseName, out var rowBase) && Elements(rowBase) is [var originalSequence] &&
                originalSequence.Name == Xs + "sequence" && Elements(originalSequence) is { Count: >= 1 and <= 3 } prefixMembers &&
                prefixMembers.All(p => IsBareStringLeaf(p, false)))
            {
                Attributes(rowBase, "name");
                Attributes(originalSequence);
                var inherited = Resolve(baseName);
                var extra = CompileParticles([Single(sequence, "element")]).Single();
                Require(inherited.Children.All(p => p.ExpandedName != extra.ExpandedName),
                    "The added string child must be distinct.", NativeDecimalUnsupportedReason.DeclarationShape);
                var extendedRow = new NativeType(root.Type.Name, true, "", baseName: baseName, derivationBase: inherited.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, extendedRow, 1, 1),
                    inherited.Children.Add(extra), [], limits) { NestedProfile = true };
            }
            if (targetNamespace.Length == 0 && StringRowExtension(content.Parent!) is not null &&
                (redefinedBase is NativeRedefinedStringBase privateBase && privateBase.Name == baseName && root.ExpandedName == baseName ||
                 definitions.TryGetValue(baseName, out var ordinary) && OptionalStringBase(ordinary) is not null))
            {
                NativeType basisType;
                NativeDeclaration prefix;
                if (redefinedBase is NativeRedefinedStringBase original && original.Name == baseName && root.ExpandedName == baseName)
                {
                    basisType = new NativeType(null, true, "");
                    prefix = CompileParticles([original.Particle]).Single();
                }
                else
                {
                    var basis = Resolve(baseName);
                    basisType = basis.Root.Type;
                    prefix = basis.Children.Single();
                }
                var terminal = CompileParticles([Single(sequence, "element")]).Single();
                Require(prefix.ExpandedName != terminal.ExpandedName, "The optional and required string particles must be distinct.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var type = new NativeType(root.Type.Name, true, "", baseName: baseName, derivationBase: basisType);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, type, 1, 1, ""), [prefix, terminal], [], limits)
                    { NestedProfile = true };
            }
            if (suffixExtensionBase is not null && definitions.TryGetValue(baseName, out var source) && source == suffixExtensionBase)
            {
                Attributes(content.Parent!, "name");
                var basis = Resolve(baseName);
                Require(basis.StrictSuffix?.NamespaceConstraint.IsLax == true &&
                    basis.Children is [{ MinOccurs: 1, MaxOccurs: int.MaxValue }, ..] &&
                    Elements(sequence) is [var leaf] && leaf.Name == Xs + "element" &&
                    leaf.Attribute("ref") is null && IsAnyTypeElement(leaf) && Elements(leaf).Count == 0,
                    "Expected an optional anyType extension of a repeated lax suffix base.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var appended = Elements(sequence)[0];
                Attributes(appended, "name", "type", "form", "minOccurs", "maxOccurs");
                var particle = CompileParticles([appended]).Single();
                Require(particle is { MinOccurs: 0, MaxOccurs: 1 } &&
                    !basis.StrictSuffix!.NamespaceConstraint.AllowsName(particle.ExpandedName, false) &&
                    basis.Children.All(child => child.ExpandedName != particle.ExpandedName),
                    "The extension must be optional and disjoint from the base and wildcard.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var suffixType = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                    baseName: baseName, derivationBase: basis.Root.Type);
                return new NativeDecimalSchema(new NativeDeclaration(root.Name, suffixType, 1, 1, root.NamespaceUri),
                    basis.Children.Add(particle), [], limits) { NestedProfile = true, StrictSuffix = basis.StrictSuffix };
            }
            Require(definitions.TryGetValue(baseName, out var baseDefinition) &&
                Collapse((string?)baseDefinition.Attribute("abstract") ?? "") is "true" or "1",
                "Product extension requires an abstract product base declaration.", NativeDecimalUnsupportedReason.DeclarationShape);
            var basePlan = Resolve(baseName);
            var direct = Elements(baseDefinition!) is [var inheritedSequence, var inheritedAttribute] &&
                inheritedSequence.Name == Xs + "sequence" && inheritedAttribute.Name == Xs + "attribute" &&
                !basePlan.Root.Type.MixedContent && basePlan.Children is [var amount, var description] &&
                IsProductScalar(amount, "decimal") && IsProductScalar(description, "string") &&
                basePlan.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null, Type.TextKind: NativeTextKind.ID }];
            Require(direct || (basePlan.directProductExtension &&
                Collapse((string?)content.Parent!.Attribute("abstract") ?? "") is not ("true" or "1")),
                "Product extension requires the inherited product layout.", NativeDecimalUnsupportedReason.DeclarationShape);
            var locals = Elements(sequence);
            Require(locals.Count == 2 && locals.All(local => local.Name == Xs + "element" &&
                local.Attribute("ref") is null && local.Attribute("block") is null && Elements(local).Count == 0),
                "Product extension requires two direct scalar children.", NativeDecimalUnsupportedReason.DeclarationShape);
            var additions = CompileParticles(locals.ToArray());
            Require(IsProductScalar(additions[0], "string") && IsProductScalar(additions[1], direct ? "string" : "date") &&
                additions.All(child => basePlan.Children.All(inherited => inherited.ExpandedName != child.ExpandedName)),
                "Product extension children must be distinct from the inherited scalar pair.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var derived = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                baseName: baseName, derivationBase: basePlan.Root.Type);
            return new NativeDecimalSchema(new NativeDeclaration(root.Name, derived, 1, 1, root.NamespaceUri),
                basePlan.Children.AddRange(additions), [], limits)
            {
                NestedProfile = true,
                AttributeUses = basePlan.AttributeUses,
                directProductExtension = direct
            };

            static bool IsProductScalar(NativeDeclaration child, string primitive) =>
                child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
                child.Type.Name == primitive && child.Type.NamespaceUri == Xs.NamespaceName &&
                ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty;
        }

        XElement? ReadNamedDescendantAssertion(XElement definition)
        {
            if (definition.Parent != schema || definition.Attribute("name") is null ||
                schema.Attribute("defaultAttributes") is not null ||
                definition.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name != "name") ||
                Elements(definition) is not [var sequence, var assertion] ||
                sequence.Name != Xs + "sequence" || assertion.Name != Xs + "assert" ||
                Elements(sequence) is not [var leaf] || leaf.Name != Xs + "element" ||
                leaf.Attribute("name") is null || leaf.Attribute("type") is null ||
                ResolveTypeName(leaf) != Xs + "string" ||
                assertion.Attribute("test") is not { Value.Length: <= 512 } test ||
                !NativeStructuralAssertion.MatchesDescendantCount(test.Value, XName.Get(Name(leaf))))
                return null;

            return assertion;
        }

        NativeDecimalSchema CompileAssertionExtension(XElement complex, XElement content, NativeDeclaration root, bool inlineAlternative = false)
        {
            Require((inlineAlternative
                    ? complex.Parent?.Name == Xs + "alternative" && complex.Attributes().All(a => a.IsNamespaceDeclaration)
                    : complex.Parent == schema && complex.Attribute("name") is not null &&
                        complex.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name")) &&
                schema.Attribute("defaultAttributes") is null && Elements(content) is [var member] &&
                member.Name == Xs + "extension",
                "Assertion-only extension requires an admitted element-only owner.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(content);
            var extension = content.Element(Xs + "extension")!;
            Attributes(extension, "base");
            var baseName = ResolveTypeName(extension, "base");
            var basePlan = Resolve(baseName);
            var extensionMembers = Elements(extension);
            var descendantLeaf = !inlineAlternative && extensionMembers is [var descendantAssertion] &&
                descendantAssertion.Name == Xs + "assert" && descendantAssertion.Attribute("test") is { Value.Length: <= 512 } test &&
                definitions.TryGetValue(baseName, out var baseDefinition) && baseDefinition.Parent == schema &&
                baseDefinition.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "name") &&
                Elements(baseDefinition) is [var baseSequence] && baseSequence.Name == Xs + "sequence" &&
                basePlan.Children is [{ Container: null, MaxOccurs: <= ScalarSequenceOccurrenceLimit } inheritedLeaf] &&
                ReferenceEquals(inheritedLeaf.Type, stringType) &&
                ReferenceEquals(inheritedLeaf, inheritedLeaf.CanonicalDeclaration) &&
                inheritedLeaf.SubstitutionMembers.IsEmpty &&
                NativeStructuralAssertion.MatchesDescendantCount(test.Value, inheritedLeaf.ExpandedName)
                ? inheritedLeaf.ExpandedName : null;
            var inheritsDescendantCount = !inlineAlternative && extensionMembers.Count == 0 &&
                definitions.TryGetValue(baseName, out var assertedBase) && ReadNamedDescendantAssertion(assertedBase) is not null &&
                basePlan.structuralAssertions.Length == 1;
            Require(descendantLeaf is not null || inheritsDescendantCount ||
                extensionMembers is [var assertion] && assertion.Name == Xs + "assert" &&
                basePlan.canExtendIntegerSequence && basePlan.AttributeUses.IsEmpty &&
                TryCompileIntegerParity(assertion, basePlan.Children, eligible: true),
                "Extension requires only a parity assertion over the inherited integer sequence.",
                NativeDecimalUnsupportedReason.AssertionGrammar);

            var derived = new NativeType(root.Type.Name, true, root.Type.NamespaceUri,
                baseName: baseName, derivationBase: basePlan.Root.Type);
            return new NativeDecimalSchema(
                new NativeDeclaration(root.Name, derived, root.MinOccurs, root.MaxOccurs, root.NamespaceUri),
                basePlan.Children, [], limits)
            {
                NestedProfile = true,
                structuralAssertions = descendantLeaf is null ? basePlan.structuralAssertions
                    : CompileStructuralAssertions(extensionMembers, targetNamespace, assertionNamespace, cancellationToken, descendantLeaf),
                assertEvenIntegerChild = descendantLeaf is null && !inheritsDescendantCount
            };
        }

        bool TryCompileIntegerParity(XElement assertion, ImmutableArray<NativeDeclaration> children, bool eligible)
        {
            if (assertion.Attribute("test") is not { Value.Length: <= 512 } test) return false;
            var match = IntegerParityExpression.Match(test.Value);
            if (!match.Success) return false;

            Attributes(assertion, "test", "xpathDefaultNamespace");
            var childName = XName.Get(match.Groups["name"].Value,
                AssertionNamespace(assertion, targetNamespace, assertionNamespace));
            Require(eligible && Elements(assertion).Count == 0 && children[0].ExpandedName == childName,
                "Integer parity requires one matching, required local integer child.", NativeDecimalUnsupportedReason.AssertionGrammar);
            return true;
        }

        InheritedComplexAlternative CompileGlobalBooleanAlternative(XElement declaration, XElement alternative, NativeDecimalSchema fallback)
        {
            Attributes(declaration, "name", "type");
            Attributes(alternative, "test", "type");
            Require(alternative.Attribute("type") is not null && Elements(alternative).Count == 0,
                "Global alternatives require one tested named type.", NativeDecimalUnsupportedReason.DeclarationShape);
            var test = (string?)alternative.Attribute("test") ?? "";
            Require(test.Length <= 1024, "Alternative test exceeds the native character ceiling.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var match = InheritedBooleanCast.Match(test);
            Require(match.Success && alternative.GetNamespaceOfPrefix(match.Groups["prefix"].Value) == Xs,
                "Expected a Boolean cast of a local attribute.", NativeDecimalUnsupportedReason.AssertionGrammar);

            var branch = Resolve(ResolveTypeName(alternative));
            Require(branch.Root.Type is { IsComplexRestriction: true, ContentType: null } &&
                ReferenceEquals(branch.Root.Type.DerivationBase, fallback.Root.Type) &&
                fallback.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } use] &&
                use.Name == match.Groups["name"].Value && ReferenceEquals(use.Type, booleanType) &&
                branch.AttributeUses.SequenceEqual(fallback.AttributeUses),
                "Global alternative requires a direct sequence restriction that retains the tested Boolean attribute.",
                NativeDecimalUnsupportedReason.ValueType);
            return new InheritedComplexAlternative(XName.Get(match.Groups["name"].Value), branch);
        }

        InheritedComplexAlternative CompileInheritedComplexAlternative(XElement child, XElement alternative, XElement attribute)
        {
            Attributes(child, "name", "type", "minOccurs", "maxOccurs", "form");
            Attributes(alternative, "test");
            var inline = alternative.Element(Xs + "complexType");
            var content = inline?.Element(Xs + "complexContent");
            Require(Occurs(child, "minOccurs", 1) == 1 && Occurs(child, "maxOccurs", 1) == 1 &&
                child.Attribute("type") is not null && content is not null &&
                Elements(alternative).Count == 1 && Elements(inline!).Count == 1,
                "Boolean alternatives require one local complex child and an inline extension.",
                NativeDecimalUnsupportedReason.DeclarationShape);

            var attributeName = CompileInheritedSelectorAttribute(attribute, Xs + "boolean");
            var test = (string?)alternative.Attribute("test") ?? "";
            Require(test.Length <= 1024, "Alternative test exceeds the native character ceiling.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var match = InheritedBooleanCast.Match(test);
            Require(match.Success && match.Groups["name"].Value == attributeName.LocalName &&
                alternative.GetNamespaceOfPrefix(match.Groups["prefix"].Value) == Xs,
                "Expected a Boolean cast of the inherited attribute.", NativeDecimalUnsupportedReason.DeclarationShape);

            var fallback = Resolve(ResolveTypeName(child));
            var inlineType = new NativeType(null, true);
            var plan = CompileAssertionExtension(inline!, content!,
                new NativeDeclaration(Name(child), inlineType, 1, 1), inlineAlternative: true);
            Check(ReferenceEquals(plan.Root.Type.DerivationBase, fallback.Root.Type),
                "The inline extension must derive directly from the alternative fallback.");
            return new InheritedComplexAlternative(attributeName, plan);
        }

        InheritedIntegerAlternatives CompileInheritedIntegerAlternatives(XElement child, XElement attribute)
        {
            Attributes(child, "name", "type", "minOccurs", "maxOccurs", "form");
            var alternatives = Elements(child);
            Require(child.Attribute("type") is not null && ResolveTypeName(child) == Xs + "anyType" &&
                Occurs(child, "minOccurs", 1) == 1 && Occurs(child, "maxOccurs", 1) == 1 &&
                alternatives.Count == 2 && alternatives.All(a => a.Name == Xs + "alternative"),
                "Integer selectors require two ordered alternatives on a fixed anyType leaf.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var attributeName = CompileInheritedSelectorAttribute(attribute, Xs + "integer");
            ValidateComparison(alternatives[0], "<=", "string");
            ValidateComparison(alternatives[1], ">", "integer");
            return new InheritedIntegerAlternatives(attributeName, stringType, integerType);

            void ValidateComparison(XElement alternative, string comparison, string typeName)
            {
                Attributes(alternative, "test", "type");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 1024, "Alternative test exceeds the native character ceiling.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedIntegerComparison.Match(test);
                Require(match.Success && match.Groups["name"].Value == attributeName.LocalName &&
                    match.Groups["operator"].Value == comparison && Elements(alternative).Count == 0 &&
                    alternative.Attribute("type") is not null && ResolveTypeName(alternative) == Xs + typeName,
                    "Integer alternatives require the admitted ordered comparisons and scalar types.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            }
        }

        XName CompileInheritedSelectorAttribute(XElement attribute, XName expectedType)
        {
            Attributes(attribute, "name", "type", "use", "form", "inheritable");
            var attributeName = Name(attribute, NativeDecimalUnsupportedReason.DeclarationShape);
            var inherited = Collapse((string?)attribute.Attribute("inheritable") ?? "");
            Require(inherited is "true" or "1" &&
                (attribute.Attribute("use") is null || Collapse(attribute.Attribute("use")!.Value) == "optional") &&
                Form(attribute, "form", attributeForm) == "unqualified" &&
                attribute.Attribute("type") is not null && ResolveTypeName(attribute) == expectedType &&
                Elements(attribute).Count == 0,
                "The selector requires one optional unqualified inheritable attribute of the admitted type.",
                NativeDecimalUnsupportedReason.Attributes);
            return XName.Get(attributeName);
        }

        InheritedScalarAlternative CompileInheritedScalarAlternative(XElement child, XElement alternative, XElement attribute)
        {
            Attributes(child, "name", "type", "minOccurs", "maxOccurs", "form");
            Attributes(alternative, "test", "type");
            Require(Elements(alternative).Count == 0 &&
                child.Attribute("type") is not null && ResolveTypeName(child) == Xs + "integer" &&
                alternative.Attribute("type") is not null && ResolveTypeName(alternative) == Xs + "nonNegativeInteger",
                "Only the nonNegativeInteger alternative on an integer scalar is supported.",
                NativeDecimalUnsupportedReason.ValueType);
            var attributeName = CompileInheritedSelectorAttribute(attribute, Xs + "string");
            var test = (string?)alternative.Attribute("test") ?? "";
            Require(test.Length <= 1024, "Alternative test exceeds the native character ceiling.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var match = InheritedAttributeEquality.Match(test);
            Require(match.Success && match.Groups["name"].Value == attributeName.LocalName,
                "Expected equality between the inherited attribute and a string literal.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            var selectedType = ResolveScalarType(alternative, decimalType, stringType, booleanType, integerType, simple);
            return new InheritedScalarAlternative(attributeName, match.Groups["value"].Value, selectedType);
        }

        ImmutableArray<NativeLocalTypeAlternative> CompileLocalTypeAlternatives(
            XElement local, IReadOnlyList<XElement> alternatives, NativeDecimalSchema? fallback, int min, int max)
        {
            Require(min == 1 && max == 1 && !ReadNillable(local) && !HasValueConstraint(local) &&
                local.Attribute("block") is null && fallback is not null &&
                fallback.Root.Type is { Name: not null, IsComplexRestriction: false, ContentType: { IsString: true } } &&
                fallback.AttributeUses is [{ Name: "type", NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } use] &&
                use.Type.Name == "integer" && use.Type.NamespaceUri == Xs.NamespaceName && fallback.AttributeWildcard is null,
                "Local alternatives require a fixed string-content position with an optional integer type attribute.",
                NativeDecimalUnsupportedReason.DeclarationShape);

            var branches = ImmutableArray.CreateBuilder<NativeLocalTypeAlternative>(alternatives.Count);
            foreach (var alternative in alternatives)
            {
                Attributes(alternative, "test", "type");
                var test = (string?)alternative.Attribute("test") ?? "";
                Require(test.Length <= 128, "Local alternative test capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var match = InheritedAttributeEquality.Match(test);
                var value = match.Groups["value"].Value;
                Require(match.Success && match.Groups["name"].Value == "type" && value.Length == 1 &&
                    char.IsAsciiDigit(value[0]) && alternative.Attribute("type") is not null && Elements(alternative).Count == 0,
                    "Local alternatives require named targets and lexical type equality.", NativeDecimalUnsupportedReason.AssertionGrammar);
                var name = ResolveTypeName(alternative);
                Require(definitions.ContainsKey(name), "Local alternative target is outside the profile.", NativeDecimalUnsupportedReason.ValueType);
                var branch = Resolve(name);
                Require(ReferenceEquals(branch.Root.Type.DerivationBase, fallback!.Root.Type),
                    "Local alternative target must derive directly from the declared type.", NativeDecimalUnsupportedReason.ValueType);
                Require(branch.Root.Type.IsComplexRestriction && branch.AttributeUses.SequenceEqual(fallback!.AttributeUses),
                    "Local alternative must retain the original simple-content attribute use.", NativeDecimalUnsupportedReason.ValueType);
                branches.Add(new NativeLocalTypeAlternative(value, branch));
            }
            return branches.MoveToImmutable();
        }

        bool AdmitsRepeatedIntContent(XElement local, NativeDecimalSchema plan) =>
            targetNamespace.Length == 0 && schema.Attribute("defaultAttributes") is null &&
            local.Attribute("type") is not null && local.Attribute("block") is null && !HasValueConstraint(local) &&
            plan.Root.Type is { Name: not null, IsComplexRestriction: false, ContentType: { Name: "int" } content } &&
            content.NamespaceUri == Xs.NamespaceName && plan.Children.IsEmpty && plan.AttributeUses.Length <= 1 &&
            plan.integerAssertions.IsEmpty && plan.AttributeWildcard is null;

        bool AdmitsRepeatedNamedContent(XElement local, NativeDecimalSchema plan) =>
            local.Attribute("type") is not null && local.Attribute("block") is null && !HasValueConstraint(local) &&
            plan.Root.Type is { Name: not null, IsComplexRestriction: false } type &&
            (type.EmptyContent || ReferenceEquals(type.ContentType, integerType)) &&
            plan.Children.IsEmpty && plan.assertions.IsEmpty && plan.integerAssertions.IsEmpty &&
            plan.integerListAssertions.IsEmpty && plan.structuralAssertions.IsEmpty &&
            plan.AttributeUses.Length == 2 &&
            plan.AttributeUses.All(use => use is { NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } &&
                ReferenceEquals(use, use.CanonicalDeclaration)) &&
            plan.AttributeUses.Count(use => ReferenceEquals(use.Type, integerType)) == 1 &&
            plan.AttributeUses.Count(use => ReferenceEquals(use.Type, stringType)) == 1;

        bool AdmitsRepeatedNamedSequence(XElement local, NativeDecimalSchema plan) =>
            local.Attribute("ref") is null && local.Attribute("type") is not null &&
            local.Attribute("block") is null && !HasValueConstraint(local) &&
            plan.Root.Type is { Name: not null, ContentType: null, MixedContent: false, EmptyContent: false } &&
            !plan.ClosedDefaultAttributeOptOut && plan.AttributeWildcard is null &&
            (plan.AttributeUses.IsEmpty ||
             plan.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null } use] &&
             ReferenceEquals(use.Type, integerType) && ReferenceEquals(use, use.CanonicalDeclaration)) &&
            plan.Interleave is null && plan.ChoiceMinimum is null && plan.AllMinimum is null &&
            plan.assertions.IsEmpty && plan.integerAssertions.IsEmpty && plan.integerListAssertions.IsEmpty &&
            plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
            plan.Children.Length == 2 && plan.Children.All(child =>
                child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
                ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty) &&
            plan.Children.Count(child => ReferenceEquals(child.Type, integerType)) == 1 &&
            plan.Children.Count(child => ReferenceEquals(child.Type, stringType)) == 1;

        bool AdmitsSchemaDefaultKeySequence(XElement local, NativeDecimalSchema plan) =>
            local.Attribute("ref") is null && local.Attribute("type") is not null && local.Attribute("block") is null &&
            local.Attribute("nillable") is null && !HasValueConstraint(local) &&
            plan.Root.Type is { Name: not null, ContentType: null, MixedContent: false, EmptyContent: false, IsComplexRestriction: false } &&
            !plan.ClosedDefaultAttributeOptOut && plan.AttributeUses.IsEmpty && plan.AttributeWildcard is null &&
            plan.Interleave is null && plan.StrictSuffix is null && plan.OptionalElementWildcard is null &&
            plan.ChoiceMinimum is null && plan.AllMinimum is null && !plan.HasRootIdentityConstraint &&
            plan.assertions.IsEmpty && plan.integerAssertions.IsEmpty && plan.integerListAssertions.IsEmpty &&
            plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
            plan.Children is [{ MinOccurs: 1 } text, { MinOccurs: 1 } key, { MinOccurs: 0 } trailing] &&
            ReferenceEquals(text.Type, stringType) && ReferenceEquals(key.Type, integerType) &&
            ReferenceEquals(trailing.Type, integerType) &&
            plan.Children.All(child =>
                child is { MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
                child.NamespaceUri == targetNamespace && ReferenceEquals(child, child.CanonicalDeclaration) &&
                child.SubstitutionMembers.IsEmpty && child.LocalTypeAlternatives.IsEmpty);

        static bool AdmitsDefaultRecord(NativeDecimalSchema plan) =>
            !plan.AttributeUses.IsEmpty && !plan.ClosedDefaultAttributeOptOut && plan.AttributeWildcard is null &&
            !plan.Root.Type.MixedContent && plan.Interleave is null && plan.StrictSuffix is null &&
            plan.ChoiceMinimum is null && plan.AllMinimum is null && !plan.Children.IsEmpty &&
            plan.Children.All(child => child is { MinOccurs: 1, MaxOccurs: 1, Container: null, IsNillable: false } &&
                !child.Type.IsComplex && ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty);

        bool AdmitsRepeatedIntegerTriple(XElement local, NativeDecimalSchema plan) =>
            local.Attribute("ref") is null && local.Attribute("type") is not null &&
            local.Attribute("block") is null && !HasValueConstraint(local) &&
            plan.Root.Type is { Name: not null, ContentType: null, MixedContent: false, EmptyContent: false, IsComplexRestriction: false } &&
            plan.AttributeUses.IsEmpty && plan.StrictSuffix is null && plan.OptionalElementWildcard is null &&
            plan.assertions.IsEmpty && plan.integerAssertions.IsEmpty && plan.integerListAssertions.IsEmpty &&
            plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
            plan.Children.Length == 3 && plan.Children.All(child =>
                child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
                ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty &&
                ReferenceEquals(child.Type, integerType));

        static bool AdmitsSharedSequenceParticle(XElement local, NativeDeclaration owner, string[] terminalTypes,
            bool allowOptionalIntegerAttribute = false) =>
            local.Attribute("ref") is null && local.Attribute("type") is not null && local.Attribute("block") is null &&
            owner is { IsNillable: false, ValueConstraint: null, Container: { } plan } &&
            owner.Type is { Name: not null, ContentType: null, MixedContent: false, EmptyContent: false } &&
            !plan.ClosedDefaultAttributeOptOut && plan.AttributeWildcard is null &&
            (allowOptionalIntegerAttribute
                ? plan.AttributeUses is [{ NamespaceUri: "", MinOccurs: 0, ValueConstraint: null, Type: { Name: "int" } type }] &&
                    type.NamespaceUri == Xs.NamespaceName
                : plan.AttributeUses.IsEmpty) &&
            plan.Interleave is null && plan.ChoiceMinimum is null && plan.AllMinimum is null &&
            plan.assertions.IsEmpty && plan.integerAssertions.IsEmpty && plan.integerListAssertions.IsEmpty &&
            plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
            plan.Children.Select(child => child.Type.Name).SequenceEqual(terminalTypes) &&
            plan.Children.All(child =>
                child is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null, Container: null } &&
                child.Type.NamespaceUri == Xs.NamespaceName && ReferenceEquals(child, child.CanonicalDeclaration) &&
                child.SubstitutionMembers.IsEmpty);

        NativeDecimalSchema CompileOpenSequence(NativeDeclaration root, XElement openContent, XElement sequence, bool allowSkip = false, string ownerKind = "Inline",
            bool extendedBase = false, bool strictIntegers = false, bool interleaveBase = false)
        {
            var wildcard = Single(openContent, "any");
            Attributes(wildcard, "namespace", "processContents");
            var suffixConstraint = CompileStrictAttributeWildcard(wildcard, targetNamespace, allowLax: true);
            if (strictIntegers)
            {
                Attributes(sequence);
                var members = Elements(sequence);
                foreach (var member in members)
                {
                    Attributes(member, "name", "type", "form");
                    Require(Elements(member).Count == 0, "Strict integer suffix requires bare particles.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                }
                var declared = CompileParticles(members.ToArray());
                return new NativeDecimalSchema(root, declared, [], limits)
                    { NestedProfile = true, StrictSuffix = new NativeSuffixOpenContent(suffixConstraint) };
            }
            Require(suffixConstraint.IsLax || allowSkip && suffixConstraint.IsSkip,
                allowSkip ? "Named suffix requires a bare lax or skip wildcard." : $"{ownerKind} suffix requires a bare lax wildcard.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            Attributes(sequence);
            var suffixParticles = Elements(sequence);
            Require(suffixParticles.Count > 0 && suffixParticles.All(p =>
                p.Name == Xs + "element" && IsAnyTypeElement(p) &&
                p.Attribute("ref") is null && Elements(p).Count == 0),
                $"{ownerKind} suffix requires local anyType particles.", NativeDecimalUnsupportedReason.DeclarationShape);
            foreach (var particle in suffixParticles)
                Attributes(particle, "name", "type", "form", "minOccurs", "maxOccurs");
            var firstParticle = suffixParticles[0];
            var unboundedLeading = (suffixConstraint.IsSkip || extendedBase && suffixConstraint.IsLax) &&
                Collapse((string?)firstParticle.Attribute("maxOccurs") ?? "") == "unbounded";
            var suffixChildren = CompileParticles(suffixParticles.ToArray(),
                unboundedAnyTypeParticle: unboundedLeading ? firstParticle : null);
            Require((unboundedLeading
                    ? suffixChildren[0].MinOccurs == 1 &&
                        suffixChildren.Skip(1).All(child => child.MinOccurs == 0 && child.MaxOccurs == 1)
                    : suffixChildren.All(child => child.MaxOccurs == 1)) &&
                suffixChildren.All(child => !suffixConstraint.AllowsName(child.ExpandedName, false)) &&
                suffixChildren.Select(child => child.ExpandedName).Distinct().Count() == suffixChildren.Length,
                $"{ownerKind} suffix requires distinct singleton particles disjoint from the wildcard.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            return new NativeDecimalSchema(root, suffixChildren, [], limits)
            {
                NestedProfile = true,
                StrictSuffix = interleaveBase ? null : new NativeSuffixOpenContent(suffixConstraint),
                Interleave = interleaveBase ? suffixConstraint : null
            };
        }

        ImmutableArray<NativeDeclaration> CompileParticles(XElement[] locals, XElement? admittedAlternative = null,
            bool allowExtendedComplex = false, XElement? integerAlternativeChild = null, bool directLexicalSequence = false,
            bool sharedBudget = false, bool allowBoundedOuterKey = false, XElement? unboundedChoiceBranch = null,
            bool pairedComplexReferences = false, bool tableAndKey = false, bool localStringField = false, bool allowTypedSelfUnique = false, bool allowLocalAttributeIdentity = false, bool qualifiedTableIdentity = false, bool schemaDefaultKey = false, bool localContentUnique = false,
            (int Minimum, int Maximum)? singletonSequenceBounds = null, XElement? unboundedAnyTypeParticle = null,
            bool allowUnboundedInheritedReference = false)
        {
            Require(locals.Length is >= 1 and <= 16, "Expected one to sixteen local declarations.", NativeDecimalUnsupportedReason.DeclarationShape);
            var children = ImmutableArray.CreateBuilder<NativeDeclaration>();
            var names = new HashSet<XName>();
            var lexicalDeclarations = new Dictionary<XName, NativeDeclaration>();
            void RegisterNames(NativeDeclaration particle)
            {
                Require(particle.RegisterParticleNames(names),
                    "Overlapping expanded sequence particle names are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
            }

            foreach (var local in locals)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Require(local.Name == Xs + "element", "Only local element particles are admitted.", NativeDecimalUnsupportedReason.DeclarationShape);
                var allowExtended = locals.Length == 1 || sharedBudget || pairedComplexReferences || tableAndKey || local == unboundedChoiceBranch;
                if (particles.TryGetValue(local, out var sharedParticle))
                {
                    Require(sharedParticle.MaxOccurs <= ScalarSequenceOccurrenceLimit ||
                        allowExtended && (sharedParticle.Container is null || allowExtendedComplex || pairedComplexReferences || tableAndKey || local == unboundedChoiceBranch),
                        "Extended occurrence requires a sole simple-valued sequence particle.", NativeDecimalUnsupportedReason.DeclarationShape);
                    RegisterNames(sharedParticle);
                    children.Add(sharedParticle); continue;
                }
                Require(compilingParticles.Add(local), "Recursive element graphs through model groups are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                if (CompileElementReference(local, allowComplex: true, allowExtendedSequence: allowExtended,
                    allowExtendedComplex: allowExtendedComplex, allowPairedComplex: pairedComplexReferences, allowNamedStringTable: tableAndKey, allowLocalStringField: localStringField,
                    allowTypedSelfUnique: allowTypedSelfUnique, allowLocalAttributeIdentity: allowLocalAttributeIdentity,
                    allowQualifiedTableIdentity: qualifiedTableIdentity,
                    singletonSequenceBounds: singletonSequenceBounds, allowUnboundedInheritedReference: allowUnboundedInheritedReference) is { } reference)
                {
                    RegisterNames(reference);
                    compilingParticles.Remove(local); particles.Add(local, reference); children.Add(reference); continue;
                }
                Attributes(local, "name", "type", "minOccurs", "maxOccurs", "form", "nillable", "default", "fixed", "block");
                var name = Name(local);
                var ownerNamespace = chainedSequence && local.Ancestors(Xs + "complexType").FirstOrDefault() is { } ownerType
                    ? DefinitionNamespace(ownerType, targetNamespace) : targetNamespace;
                var ns = Form(local, "form", defaultForm) == "qualified" ? ownerNamespace : "";
                var expandedName = XName.Get(name, ns);
                var duplicate = !names.Add(expandedName);
                var min = singletonSequenceBounds?.Minimum ?? Occurs(local, "minOccurs", 1);
                var max = local == unboundedAnyTypeParticle
                    ? int.MaxValue : singletonSequenceBounds?.Maximum ?? SequenceMaximum(local, allowExtended);
                Require(min <= ScalarSequenceOccurrenceLimit && max >= 1 && min <= max &&
                    (allowExtended || local == unboundedAnyTypeParticle || max <= ScalarSequenceOccurrenceLimit),
                    "Occurrence outside the sequence profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                var inline = Elements(local);
                if (localKeyTree && inline is [var key] && key.Name == Xs + "key") inline = [];
                var lexicalTable = directLexicalSequence && inline.Count == 2 && inline.All(e => e.Name == Xs + "alternative") &&
                    local.Attribute("type") is not null;
                Require(!duplicate || lexicalTable && lexicalDeclarations.ContainsKey(expandedName),
                    "Duplicate expanded local name.", NativeDecimalUnsupportedReason.DeclarationShape);
                NativeDecimalSchema? container = null;
                NativeType type;
                if (local == integerAlternativeChild || IsAnyTypeElement(local))
                {
                    container = CompileAnyTypeTerminal(local, name, 1, 1, ns, limits); type = container.Root.Type;
                }
                else if (local.Attribute("type") is not null)
                {
                    Require(inline.Count == 0 || lexicalTable || inline.Count == 1 && inline[0] == admittedAlternative,
                        "Inline and named types cannot coexist.", NativeDecimalUnsupportedReason.DeclarationShape);
                    var typeName = ResolveTypeName(local);
                    if (definitions.ContainsKey(typeName)) { container = Resolve(typeName); type = container.Root.Type; }
                    else type = ResolveScalarType(local, decimalType, stringType, booleanType, integerType, simple);
                }
                else if (inline.Count == 1 && anonymousSimple.TryGetValue(inline[0], out var anonymousType))
                    type = anonymousType;
                else
                {
                    var outerKey = allowBoundedOuterKey && inline.Count == 2 && inline[1].Name == Xs + "key" &&
                        local.Parent?.Parent?.Parent?.Parent == schema;
                    var nestedKeyReference = inline.Count == 2 && admittedNestedReferences.Contains(inline[1]);
                    Require((inline.Count == 1 || outerKey || nestedKeyReference) && inline[0].Name == Xs + "complexType",
                        "Expected an inline complex type.", NativeDecimalUnsupportedReason.DeclarationShape);
                    Attributes(inline[0], "mixed", "defaultAttributesApply");
                    container = Complex(inline[0], new NativeDeclaration(name, MixedComplexType(inline[0], null, ns), 1, 1, ns));
                    type = container.Root.Type;
                }
                Require(min <= 1 || container is null || type.IsAnyType,
                    "Repeated required nested containers are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
                Require(localKeyTree || max <= ScalarSequenceOccurrenceLimit || sharedBudget || container is null && !type.IsComplex ||
                    max == int.MaxValue && container is not null && IsUnboundedNumericItem(local, container) ||
                    local == unboundedAnyTypeParticle && type.IsAnyType ||
                    max == int.MaxValue && min == 1 && locals.Length == 1 && targetNamespace.Length == 0 &&
                        local.Parent?.Parent?.Parent is { } row && row.Parent == schema && row.Name == Xs + "element" &&
                        container is not null && AdmitsLocalAttributeIdentityOwner(container) && declarations.Length == 3 &&
                        declarations.Any(entry => entry.Element(Xs + "complexType") is { } pair &&
                            IsPairedIdentitySequence(pair) && pair.Element(Xs + "sequence")!.Elements().First()
                                .Attribute("ref")?.Value == Name(row)) ||
                    max == int.MaxValue && (local == unboundedChoiceBranch || local == integerTable?.Row) ||
                    (allowExtendedComplex || pairedComplexReferences) && IsRepeatedNamedRow(local) &&
                        container is not null && (AdmitsStringRow(container) ||
                            pairedComplexReferences && IsQualifiedNestedPair(local.Parent!.Parent!) &&
                            AdmitsQualifiedReferenceRow(container, targetNamespace)) ||
                    min == 0 && max == int.MaxValue && container is not null &&
                        IsUnboundedPurchaseItemSource(local) && AdmitsPurchaseItem(container) ||
                    allowExtendedComplex && container is not null &&
                    !type.MixedContent && !container.ClosedDefaultAttributeOptOut &&
                    container.AttributeWildcard is null && container.Interleave is null &&
                    container.ChoiceMinimum is null && container.AllMinimum is null &&
                    container.inheritedComplexAlternative is null && container.inheritedScalarAlternative is null &&
                    (local.Element(Xs + "complexType") is not null &&
                        container.Children is [{ MinOccurs: 1, MaxOccurs: 1, IsNillable: false } terminal] &&
                        ReferenceEquals(terminal.CanonicalDeclaration, terminal) && terminal.SubstitutionMembers.IsEmpty &&
                        (terminal.Container is null && !terminal.Type.IsComplex || terminal.Type.IsAnyType) ||
                     max == int.MaxValue && container.QNameAttributeEquality is not null ||
                     container.suffixItem || AdmitsRepeatedIntContent(local, container) ||
                     AdmitsRepeatedNamedContent(local, container) || AdmitsRepeatedNamedSequence(local, container) ||
                     localContentUnique && AdmitsLocalIntegerContentUniqueOwner(container) ||
                     max == int.MaxValue && (AdmitsRepeatedIntegerTriple(local, container) ||
                         schema.Attribute("defaultAttributes") is not null && AdmitsDefaultRecord(container) ||
                         schemaDefaultKey && AdmitsSchemaDefaultKeySequence(local, container))),
                    "Extended occurrence requires a sole supported sequence particle.", NativeDecimalUnsupportedReason.DeclarationShape);
                Require(container?.AllMinimum is null ||
                    (AdmitsNestedDerivedAll(container) && locals.Length == 1 ||
                        integerGroupOwner is not null && local.Parent?.Parent == integerGroupOwner) &&
                    min == 1 && max == 1 && local.Attribute("type") is not null &&
                    local.Parent is { } sequence && sequence.Name == Xs + "sequence" &&
                    sequence.Parent is { } owner && owner.Name == Xs + "complexType" &&
                    owner.Parent is { } global && global.Name == Xs + "element" && global.Parent == schema &&
                    local.Attributes().All(attribute => attribute.IsNamespaceDeclaration ||
                        attribute.Name.Namespace == XNamespace.None &&
                        attribute.Name.LocalName is "name" or "type" or "form" or "minOccurs" or "maxOccurs"),
                    "Nested all containers are outside the first phase.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Require(container?.ChoiceMinimum is null ||
                    min == 1 && max == 1 && ns == container.Root.Type.NamespaceUri &&
                    local.Attribute("type") is not null &&
                    local.Attributes().All(attribute => attribute.IsNamespaceDeclaration ||
                        attribute.Name.Namespace == XNamespace.None &&
                        attribute.Name.LocalName is "name" or "type" or "form" or "minOccurs" or "maxOccurs") &&
                    (container.hasSequenceBranch || AdmitsNestedNamedLeafChoice(container)),
                    "Nested choice containers are outside the first phase.", NativeDecimalUnsupportedReason.DeclarationShape);
                var table = lexicalTable ? CompileLocalTypeAlternatives(local, inline, container, min, max) : [];
                var particle = ElementDeclaration(local, name, type, min, max, ns, container, table);
                if (lexicalTable && !lexicalDeclarations.TryAdd(expandedName, particle))
                {
                    var first = lexicalDeclarations[expandedName];
                    Check(ReferenceEquals(first.Type, particle.Type) && first.LocalTypeAlternatives.SequenceEqual(table),
                        "Same-name local declarations require equivalent type tables.");
                }
                compilingParticles.Remove(local); particles.Add(local, particle); children.Add(particle);
            }
            return children.ToImmutable();
        }

        // Eager resolution includes unused definitions and catches optional cycles.
        foreach (var name in definitions.Keys) Resolve(name);
        var recursiveGroup = targetNamespace.Length != 0 ? ReadChameleonRecursiveGroup(schema, targetNamespace)?.Group : selfGroup;
        foreach (var name in modelGroups.Names)
            if (recursiveGroup is null || name != XName.Get(Name(recursiveGroup), targetNamespace))
                CompileParticles(modelGroups.Resolve(name).ToArray());
        NativeDecimalSchema? first = null;
        foreach (var element in declarations)
        {
            var plan = ResolveElement(XName.Get(Name(element), DefinitionNamespace(element, targetNamespace)));
            first ??= plan;
        }
        if (attributedLeaves.Count != 0)
        {
            Require(roots.Values.Any(table => table.Children is [{ Container: { } row }] &&
                AdmitsNestedAttributeRow(row) && row.Children[0].Container is { } leaf &&
                attributedLeaves.All(candidate => ReferenceEquals(candidate, leaf) ||
                    ReferenceEquals(candidate, leaf.AttributeExtension) || ReferenceEquals(candidate.AttributeExtension, leaf))),
                "Attributed mixed and extended leaves require the two-child string row.",
                NativeDecimalUnsupportedReason.DeclarationShape);
        }
        foreach (var owner in roots.Values)
            if (owner.scalarReferenceTarget is { } target)
                Check(roots.Values.Any(plan => plan.scalarReferenceTarget is null &&
                    plan.selfIdentityConstraint == target), "Unresolved scalar key reference.");
        var overlappingGlobalTables = new HashSet<NativeDeclaration>();
        foreach (var owner in named.Values.Concat(roots.Values))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (owner.namedStrictWildcard is not { } wildcard || owner.Children is not [var local] ||
                !wildcard.Constraint.AllowsName(local.ExpandedName, false) ||
                !roots.TryGetValue(local.ExpandedName, out var global) ||
                local.LocalTypeAlternatives.IsEmpty && global.Root.LocalTypeAlternatives.IsEmpty)
                continue;
            Check(ReferenceEquals(local.Type, global.Root.Type) &&
                local.LocalTypeAlternatives.SequenceEqual(global.Root.LocalTypeAlternatives),
                "Overlapping strict wildcard declarations require equivalent type tables.");
            overlappingGlobalTables.Add(global.Root);
        }
        Require(roots.Values.All(plan => plan.Root.LocalTypeAlternatives.IsEmpty || overlappingGlobalTables.Contains(plan.Root)),
            "A global lexical type table requires the admitted strict wildcard overlap.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (roots.Values.FirstOrDefault(plan => !plan.chapterAlternatives.IsEmpty) is { } chapter)
        {
            Require(roots.Values.Any(plan => IsChapterReferenceOwner(plan) &&
                (roots.Count == 2 && ReferenceEquals(plan.Children[0].Container, chapter) ||
                 roots.Count == 3 && plan.Children[0].Container is { } middle && IsChapterReferenceOwner(middle) &&
                 ReferenceEquals(middle.Children[0].Container, chapter))),
                "Chapter alternatives require one or two qualified reference owners.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        if (roots.Values.Any(plan => !plan.temporalAlternatives.IsEmpty))
        {
            Require(roots.Count == 3 && roots.Values.Count(plan => !plan.temporalAlternatives.IsEmpty) == 1 &&
                roots.Values.Any(plan => plan.temporalReferenceOwner && !plan.HasRootIdentityConstraint &&
                    plan.Children is [{ Container: { temporalReferenceOwner: true, HasRootIdentityConstraint: false } middle }] &&
                    middle.Children is [var terminal] && roots.TryGetValue(terminal.ExpandedName, out var leaf) &&
                    ReferenceEquals(terminal.CanonicalDeclaration, leaf.Root) && !leaf.temporalAlternatives.IsEmpty),
                "Temporal alternatives require two finite reference owners.", NativeDecimalUnsupportedReason.DeclarationShape);
        }
        if (roots.Values.FirstOrDefault(plan => plan.strictCatalogChoice) is { } strictPlan)
        {
            var members = roots.Values.Where(plan => !plan.strictCatalogChoice).ToArray();
            var restrictedGroup = HasRestrictedGroupChoice(schema);
            Require(members.Length == (restrictedGroup ? 3 : 2), "Unexpected strict choice member count.",
                NativeDecimalUnsupportedReason.DeclarationShape);
            if (restrictedGroup)
            {
                var owners = members.Where(m => m.Root.Type.EmptyContent).ToArray();
                Require(owners.Length == 2 &&
                    members.All(m => !m.Root.IsNillable && m.Root.ValueConstraint is null && !m.HasRootIdentityConstraint) &&
                    members.Count(m => !m.Root.Type.IsComplex && m.Root.Type.IsInteger) == 1 &&
                    owners.All(m => m.AttributeUses is [{ MinOccurs: 0 }, { MinOccurs: 1, ValueConstraint.IsFixed: true }] &&
                        m.AttributeUses.All(a => a.NamespaceUri.Length == 0 && IsAnySimpleType(a.Type))) &&
                    owners[0].AttributeUses.SequenceEqual(owners[1].AttributeUses),
                    "Expected two shared group consumers and an integer.", NativeDecimalUnsupportedReason.DeclarationShape);
            }
            else if (strictPlan.strictCatalogChoiceScalarWidth == 1)
                Require(ReferenceEquals(members[0].Root.Type, members[1].Root.Type) &&
                    members.All(member => member.Root is { IsNillable: false, ValueConstraint: null,
                        Type: { IsString: true, IsComplex: false } type } &&
                        (type.StringFacets is not null || type.TextFacets is not null) &&
                        !member.HasRootIdentityConstraint && member.globalBooleanAlternative is null),
                    "Strict string choice requires the same admitted scalar type on both declarations.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
            else
                Require(members.All(AdmitsStrictCatalogChoiceMember),
                    "Strict choice requires two named int/boolean sequence declarations.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
        }
        first!.roots = roots.ToImmutableDictionary();
        first.boundedForeignElementNamespace = declarations.Where(IsAnyTypeElement)
            .Select(element => element.Annotation<NativeImportedTypeNamespace>()?.NamespaceUri)
            .FirstOrDefault(ns => ns is { Length: > 0 });
        first.NamedTypes = simple.Values.Concat(named.Values.Select(p => p.Root.Type)).ToImmutableArray();
        first.DecimalType = decimalType; first.StringType = stringType; first.BooleanType = booleanType; first.IntegerType = integerType;
        first.maxStringCharacters = maxStringCharacters;
        if (schema.Descendants(Xs + "complexType").Any(ReadMixedContent)) first.UntypedAtomicType = new NativeType("untypedAtomic", false, Xs.NamespaceName, isString: true);
        if (redefinedBase is NativeXmlAttributeDefaults xmlDefaults)
        {
            Require(roots.Count == 1 && first.Root.Type.MixedContent && !first.Children.IsEmpty &&
                first.Children.All(c => c.Container is not null && c.Type.EmptyContent),
                "XML defaults require a mixed sequence of empty children.");
            first.xmlRootDefault = xmlDefaults.Wildcard;
            first.xmlLanguageSequence = true;
        }
        else if (roots.Count == 1 && first.Root.Type.MixedContent && first.AttributeUses.IsEmpty &&
            first.ChoiceMinimum is null && first.AllMinimum is null && first.StrictSuffix is null &&
            first.Interleave is null && first.OptionalElementWildcard is null && !first.HasRootIdentityConstraint &&
            first.AttributeWildcard is null && first.Children.Length is >= 1 and <= 8 &&
            first.Children.All(c => c is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, Type.EmptyContent: true,
                Container.AttributeUses.IsEmpty: true } && (c.Container.AttributeWildcard is null ||
                IsXmlWildcard(c.Container.AttributeWildcard))) &&
            first.Children.Any(c => IsXmlWildcard(c.Container?.AttributeWildcard)))
            first.xmlLanguageSequence = true;
        if (WildcardChildGroup(schema)?.Name == Xs + "sequence" &&
            first.Children is [{ MinOccurs: 1, MaxOccurs: 1, Container.AttributeWildcard: not null }])
            first.childAttributeWildcards = true;
        first.CompleteAnyTypeMetadata(schema, first.xmlLanguageSequence || first.recursiveIdGroup ||
            first.nestedIntegerGroups && first.StrictSuffix is not null || named.Values.Any(plan => plan.Interleave is not null ||
            plan.StrictSuffix?.NamespaceConstraint.IsLax == true || plan.importedLaxLeafChoice is not null));
        first.PrepareInstanceTypes();
        return first;
    }

    private static bool AdmitsBoundedDeepSequence(ImmutableArray<NativeDeclaration> children, bool allowStringReference)
    {
        return children is [{ MinOccurs: 0 } outer] && ClosedContainer(outer) &&
            outer.Container!.Children is [{ MinOccurs: 0 } inner] && ClosedContainer(inner) &&
            inner.Container!.Children is [{ MinOccurs: 1 } required, var sibling] && ClosedContainer(required) &&
            required.Container!.Children is [var leaf] && (AnyTypeLeaf(leaf) || allowStringReference && KeyFieldLeaf(leaf)) && KeyFieldLeaf(sibling);

        static bool SingletonLocal(NativeDeclaration use) =>
            use is { MaxOccurs: 1, IsNillable: false, ValueConstraint: null } &&
            ReferenceEquals(use, use.CanonicalDeclaration) && use.SubstitutionMembers.IsEmpty;

        static bool ClosedContainer(NativeDeclaration use) =>
            SingletonLocal(use) && use.Type is { Name: null, MixedContent: false, ContentType: null, EmptyContent: false } &&
            use.Container is { NestedProfile: true, ChoiceMinimum: null, AllMinimum: null, Interleave: null,
                StrictSuffix: null, OptionalElementWildcard: null, AttributeWildcard: null } plan &&
            plan.AttributeUses.IsEmpty && plan.structuralAssertions.IsEmpty && !plan.assertEvenIntegerChild &&
            plan.inheritedScalarAlternative is null && plan.inheritedComplexAlternative is null &&
            plan.inheritedIntegerAlternatives is null;

        static bool AnyTypeLeaf(NativeDeclaration use) =>
            SingletonLocal(use) && use.MinOccurs == 1 && use.Type.IsAnyType;

        static bool KeyFieldLeaf(NativeDeclaration use) => AnyTypeLeaf(use) ||
            SingletonLocal(use) && use.MinOccurs == 1 && use.Container is null &&
            use.Type.Name == "string" && use.Type.NamespaceUri == Xs.NamespaceName;
    }

    private static bool IsChapterReferenceOwner(NativeDecimalSchema plan) =>
        plan is { Root.Type.MixedContent: false, Root.IsNillable: false, HasRootIdentityConstraint: false,
            Interleave: null, StrictSuffix: null, AllMinimum: null, ChoiceMinimum: null,
            chapterReferenceOwner: true,
            Children: [{ MinOccurs: 1, MaxOccurs: <= 4 or int.MaxValue, IsNillable: false, ValueConstraint: null } child] } &&
        !ReferenceEquals(child, child.CanonicalDeclaration) && child.SubstitutionMembers.IsEmpty;

    private (NativeDeclaration Part, NativeDeclaration Chapter)? SharedChapterReferences() =>
        chapterReferenceOwner && Children is [{ Container: { chapterReferenceOwner: true } middle } part] &&
        middle.Children is [{ Container: { } leaf } chapter] && !leaf.chapterAlternatives.IsEmpty &&
        (part.MaxOccurs == int.MaxValue || chapter.MaxOccurs == int.MaxValue)
            ? (part, chapter) : null;

    private static bool AdmitsTypedStrictLocalGlobal(NativeDecimalSchema owner, NativeStrictAttributeWildcard wildcard,
        NativeDecimalSchema global) =>
        wildcard is { Mode: "enumeration", TargetNamespace: "" } && wildcard.Namespaces.SetEquals([""]) &&
        owner.Children is [{ Type.ContentType: { IsString: true }, Container: { } prefix } local] &&
        global is { Root: { IsNillable: false, ValueConstraint: null }, AttributeWildcard: null, HasRootIdentityConstraint: false } &&
        global.globalBooleanAlternative is null && local.ExpandedName == global.Root.ExpandedName &&
        (ReferenceEquals(global.Root.Type, local.Type) ||
            global.Root.Type.IsComplexRestriction && ReferenceEquals(global.Root.Type.DerivationBase, local.Type)) &&
        global.AttributeUses.SequenceEqual(prefix.AttributeUses);

    private static bool IsTemporalUnionReference(NativeDeclaration use) =>
        !ReferenceEquals(use, use.CanonicalDeclaration) && use.Container is null &&
        use is { MinOccurs: 1, MaxOccurs: 1, IsNillable: false, ValueConstraint: null } &&
        use.SubstitutionMembers.IsEmpty && IsTemporalUnion(use.Type);

    private static bool IsTemporalUnion(NativeType type) =>
        type.CompoundFacets?.HasFacets != true &&
        type is { IsUnion: true, Name: not null, UnionMembers: [var date, var time, var dateTime, var yearMonth] } &&
        date.NamespaceUri == Xs.NamespaceName && date.Name == "date" &&
        time.NamespaceUri == Xs.NamespaceName && time.Name == "time" &&
        dateTime.NamespaceUri == Xs.NamespaceName && dateTime.Name == "dateTime" &&
        yearMonth.NamespaceUri == Xs.NamespaceName && yearMonth.Name == "gYearMonth";

    private static int ExtendedSequenceCapacity(NativeType ownerType) =>
        ScalarSequenceOccurrenceLimit - (ownerType.MixedContent ? 1 : 0);

    private static XElement? ReadSingletonDateParticle(XElement sequence) =>
        sequence.Name == Xs + "sequence" && Elements(sequence) is [var particle] &&
        particle.Name == Xs + "element" && particle.Attribute("ref") is null &&
        particle.Attribute("type") is not null && ResolveTypeName(particle) == Xs + "date" &&
        Elements(particle).Count == 0 ? particle : null;

    private const int PurchaseItemAssessmentCapacity = 2;

    private static bool IsUnboundedPurchaseItemSource(XElement particle) =>
        particle.Parent is { } sequence && sequence.Name == Xs + "sequence" &&
        sequence.Parent is { } owner && owner.Name == Xs + "complexType" && owner.Attribute("name") is not null &&
        owner.Parent is { } schema && schema.Name == Xs + "schema" && schema.Attribute("defaultAttributes") is null &&
        Elements(owner) is [var content] && ReferenceEquals(sequence, content) &&
        Elements(sequence) is [var item] && ReferenceEquals(particle, item) &&
        particle.Attribute("ref") is null && !HasValueConstraint(particle) && !ReadNillable(particle) &&
        Elements(particle) is [var inline] && inline.Name == Xs + "complexType";

    private static bool AdmitsBoundedPurchaseOrder(NativeDecimalSchema plan)
    {
        if (!IsClosedSequence(plan) ||
            plan.Children is not [var shipping, var billing, var comment, var items] ||
            shipping is not { MinOccurs: 1, MaxOccurs: 1, Container: { } address } ||
            billing is not { MinOccurs: 1, MaxOccurs: 1 } || !ReferenceEquals(address, billing.Container) ||
            !IsPurchaseAddressSequence(address) ||
            !IsLeaf(comment, "string", 0) || ReferenceEquals(comment, comment.CanonicalDeclaration) ||
            plan.AttributeUses is not [{ MinOccurs: 0, ValueConstraint: null, Type.IsDate: true }] ||
            address.AttributeUses is not [{ MinOccurs: 0, ValueConstraint.IsFixed: true,
                Type: { Name: "NMTOKEN", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } }] ||
            items is not { MinOccurs: 1, MaxOccurs: 1, Container: { } collection } ||
            !IsClosedSequence(collection) || !collection.AttributeUses.IsEmpty ||
            collection.Children is not [{ MinOccurs: 0, Container: { } item } itemUse] ||
            !(itemUse.MaxOccurs == PurchaseItemAssessmentCapacity ||
                itemUse.MaxOccurs == int.MaxValue && collection.extendedComplexCapacity == PurchaseItemAssessmentCapacity) ||
            !AdmitsPurchaseItem(item))
            return false;

        return ReferenceEquals(comment.CanonicalDeclaration, item.Children[3].CanonicalDeclaration);
    }

    private static bool IsPurchaseAddressSequence(NativeDecimalSchema address) =>
        IsClosedSequence(address) && address.Children is [var name, var street, var city, var state, var zip] &&
        IsLeaf(name, "string", 1) && IsLeaf(street, "string", 1) && IsLeaf(city, "string", 1) &&
        IsLeaf(state, "string", 1) && IsLeaf(zip, "decimal", 1);

    private static bool AdmitsPurchaseItem(NativeDecimalSchema item)
    {
        if (!IsClosedSequence(item) ||
            item.Children is not [var product, var quantity, var price, var itemComment, var shipDate])
            return false;

        return IsLeaf(product, "string", 1) && IsLeaf(price, "decimal", 1) && IsLeaf(itemComment, "string", 0) &&
            !ReferenceEquals(itemComment, itemComment.CanonicalDeclaration) && IsLeaf(shipDate, "date", 0) &&
            quantity is { MinOccurs: 1, MaxOccurs: 1, Container: null, Type: { Name: null, IsInteger: true } } &&
            item.AttributeUses is [{ MinOccurs: 1, ValueConstraint: null, Type: { Name: not null, IsString: true } }];
    }

    private static bool IsClosedSequence(NativeDecimalSchema candidate) =>
            candidate is { NestedProfile: true, ChoiceMinimum: null, AllMinimum: null, Interleave: null,
                AttributeWildcard: null, StrictSuffix: null } &&
            candidate.Root.Type is { MixedContent: false, ContentType: null, EmptyContent: false } &&
            candidate.structuralAssertions.IsEmpty && !candidate.assertEvenIntegerChild;

    private static bool IsLeaf(NativeDeclaration use, string typeName, int minimum) =>
        use.MinOccurs == minimum && use is { MaxOccurs: 1, Container: null, IsNillable: false, ValueConstraint: null } &&
        use.Type.Name == typeName && use.Type.NamespaceUri == Xs.NamespaceName;

    private static bool AdmitsNestedDerivedAll(NativeDecimalSchema plan) =>
        plan is { AllMinimum: 1, Root.Type.DerivationBase: not null } &&
        plan is { Interleave.IsLax: true } or { StrictSuffix.NamespaceConstraint.IsLax: true } or
            { Interleave: null, StrictSuffix: null, Root.Type.IsComplexRestriction: true };

    private static (int Nodes, int Scalars, int Depth, int Attributes) NestedBudget(NativeDecimalSchema plan, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // Local key graphs are depth-checked during binding. Assessment counts
        // actual elements and attributes before traversing these sequences.
        if (plan.numericItemSelection)
        {
            // Reserve the largest branch independently for nodes, scalar values and attributes.
            var count = Math.Min(ScalarSequenceOccurrenceLimit, plan.Children[0].MaxOccurs);
            return (1 + 2 * count, count, 3, 3 * count);
        }
        if (plan.localKeys is not null) return (64, 0, 6, 64);
        if (plan.pairedChildFields)
        {
            // Reserve the combined field budget once, independently of the two outer row counts.
            var rows = plan.extendedComplexCapacity ?? ScalarSequenceOccurrenceLimit;
            return (1 + 2 * rows + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 3,
                3 * rows + ScalarSequenceOccurrenceLimit);
        }
        if (!plan.temporalContent.IsEmpty) return (1, 1, 1, 1);
        if (!plan.chapterAlternatives.IsEmpty) return (2, 1, 2, 1);
        if (plan.SharedChapterReferences() is not null)
            return (1 + 3 * ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 4,
                1 + 2 * ScalarSequenceOccurrenceLimit);
        if (plan.recursiveAssertionChild is not null) return (1 + ScalarSequenceOccurrenceLimit, 0, 4, 0);
        if (plan.recursiveEmptinessAssertion) return (ScalarSequenceOccurrenceLimit, 0, 3, 0);
        if (plan.recursiveIntChoice)
            return (RecursiveChoiceElements, RecursiveChoiceElements - 1, plan.RecursiveChoiceDepth, 0);
        if (plan.repeatedGlobalSelfReference) return (ScalarSequenceOccurrenceLimit, 0, 3, ScalarSequenceOccurrenceLimit);
        if (plan.singletonGlobalSelfReference) return (3, 0, 3, 3);
        if (plan.namedStrictWildcard is not null)
        {
            if (plan.Children is [{ Type.ContentType: not null, Container: { } typedPrefix }])
            {
                var prefix = NestedBudget(typedPrefix, cancellationToken);
                return (2 + prefix.Nodes, 1 + prefix.Scalars, 1 + prefix.Depth, 2 * prefix.Attributes);
            }
            return (2 + plan.Children.Length, 0, 2, 0);
        }
        if (plan.localLaxTail is not null) return (4, 3, 2, 0);
        if (plan.siblingWildcard is not null)
            return (1 + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 2, 0);
        if (plan.importedLaxLeafChoice is not null) return (3, 0, 3, 2);
        if (plan.strictElements is not null) return (64, ScalarSequenceOccurrenceLimit, 4, 64);
        if (plan.nestedLaxSequence is { } lax)
            return (1 + Math.Min(lax.Maximum, NestedLaxWildcardLimit) + plan.Children.Length,
                plan.Root.Type.MixedContent ? 1 + plan.Children.Length : 0, 2, plan.AttributeUses.Length);
        if (plan.recursiveLaxRecord) return (6, 0, 6, 6);
        if (plan.singleContainerChoice)
        {
            var branch = NestedBudget(plan.Children[0].Container!, cancellationToken);
            return (1 + branch.Nodes, branch.Scalars, 1 + branch.Depth, plan.AttributeUses.Length + branch.Attributes);
        }
        if (!plan.Root.Type.IsComplex || plan.Root.Type.ContentType is not null) return (1, 1, 1, plan.AttributeUses.Length);
        if (plan.simpleContentErrorDefault)
            return (1 + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 2, ScalarSequenceOccurrenceLimit);
        if (plan.messageSeries) return (1 + 2 * ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 3, ScalarSequenceOccurrenceLimit);
        if (plan.numericRecords is not null)
            return (1 + 2 * ScalarSequenceOccurrenceLimit, 0, 3, 3 * ScalarSequenceOccurrenceLimit);
        if (plan.repeatedRecordOwner)
        {
            var records = Math.Min(plan.Children[0].MaxOccurs, ScalarSequenceOccurrenceLimit / 2);
            return (1 + records + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 3, records);
        }
        if (plan.nestedIntegerGroups)
        {
            Require(plan.Children.Sum(child => child.Container!.Children.Length) <= ScalarSequenceOccurrenceLimit,
                "Required integer group members exceed capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            return (1 + plan.Children.Length + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 3, 0);
        }
        if (plan.MixedAll)
            return (1 + ExtendedSequenceCapacity(plan.Root.Type), ScalarSequenceOccurrenceLimit, 2, 0);
        if (plan.AllMinimum is not null)
        {
            var maximum = (plan.Interleave is not null || plan.StrictSuffix is not null) && AdmitsNestedDerivedAll(plan)
                ? ScalarSequenceOccurrenceLimit
                : plan.Children.Sum(c => c.MaxOccurs);
            return (1 + maximum, maximum, 2, plan.AttributeUses.Length);
        }
        if (plan.strictCatalogChoice)
            return plan.strictCatalogChoiceScalarWidth == 1
                ? (1 + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 2,
                    plan.restrictedGroupChoice ? 2 * ScalarSequenceOccurrenceLimit : 0)
                : (1 + 3 * (ScalarSequenceOccurrenceLimit / 2), ScalarSequenceOccurrenceLimit, 3, 0);
        if (plan.scalarChoiceUnionKey || plan.integerDateSeries)
            return (1 + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 2, 0);
        if (plan.scopedChoice)
            return (1 + 2 * ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 3, 2 * ScalarSequenceOccurrenceLimit);
        if (plan.childAttributeWildcards)
            return (1 + ScalarSequenceOccurrenceLimit, 0, 2, 64);
        if (plan.RepeatedChoiceMaximum is not null)
        {
            var owners = RepeatedChoiceScalarLimit / 4;
            return (1 + RepeatedChoiceScalarLimit + owners, RepeatedChoiceScalarLimit, 3, owners);
        }
        if (plan.notationChoice)
        {
            var branches = plan.Children.Select(child =>
            {
                var budget = child.Container is { } nested
                    ? NestedBudget(nested, cancellationToken)
                    : (Nodes: 1, Scalars: 1, Depth: 1, Attributes: 0);
                var maximum = Math.Min(child.MaxOccurs, plan.notationChoiceRecordCapacity ?? child.MaxOccurs);
                return (Nodes: maximum * budget.Nodes, Scalars: maximum * budget.Scalars,
                    budget.Depth, Attributes: maximum * budget.Attributes);
            }).ToArray();
            return (1 + branches.Max(branch => branch.Nodes), branches.Max(branch => branch.Scalars),
                1 + branches.Max(branch => branch.Depth), plan.AttributeUses.Length + branches.Max(branch => branch.Attributes));
        }
        if (plan.ChoiceMinimum is not null)
        {
            var maximum = plan.hasSequenceBranch ? plan.Children.Length - 1 :
                plan.TerminalChoiceMaximum ?? plan.Children.Max(c => c.MaxOccurs);
            return (1 + maximum, maximum, 2, plan.AttributeUses.Length);
        }
        if (plan.sharedSequenceBudget)
        {
            if (plan.Children[0].Container is null)
                return (1 + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 2, 0);
            var ownerCapacity = ScalarSequenceOccurrenceLimit / 3;
            var attributesPerOwner = plan.Children[0].Container!.AttributeUses.Length;
            return (1 + ScalarSequenceOccurrenceLimit + ownerCapacity, ScalarSequenceOccurrenceLimit, 3,
                ownerCapacity * attributesPerOwner);
        }
        if (plan.boundedStringTable)
            return (1 + 2 * ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 3,
                ScalarSequenceOccurrenceLimit * plan.Children[0].Container!.AttributeUses.Length);
        if (plan.scalarPair is not null || plan.repeatedAnySequence || (plan.StrictSuffix is not null || plan.Interleave is not null) &&
            plan.Children is [{ MaxOccurs: int.MaxValue }, ..])
            return (1 + ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit, 2, 0);
        var nodes = 1; var scalars = plan.Root.Type.MixedContent ? 1 : 0; var depth = 1; var attributes = (plan.AttributeExtension ?? plan).AttributeUses.Length;
        var depthLimit = plan.boundedDeepSequence ? 5 : 4;
        foreach (var child in plan.Children)
        {
            var budget = child.Container is { } nested ? NestedBudget(nested, cancellationToken) : (Nodes: 1, Scalars: 1, Depth: 1, Attributes: 0);
            var assessedMaximum = plan.extendedComplexCapacity ??
                (child.MaxOccurs <= ScalarSequenceOccurrenceLimit ? child.MaxOccurs : ExtendedSequenceCapacity(plan.Root.Type));
            nodes += assessedMaximum * budget.Nodes;
            // The empty key owner contributes attributes only, leaving both scalar slots for the named row.
            var emptyKeyOwner = plan.extendedComplexCapacity is not null && plan.Children is [{ Container: { } row }, var second] && child == second &&
                child.Container is { Root.Type.EmptyContent: true } && AdmitsStringRow(row);
            scalars += assessedMaximum * (plan.extendedComplexCapacity is null || emptyKeyOwner
                ? budget.Scalars : Math.Max(1, budget.Scalars));
            if (plan.boundedInnerSeries) scalars = Math.Min(scalars, ScalarSequenceOccurrenceLimit);
            depth = Math.Max(depth, 1 + budget.Depth);
            attributes += assessedMaximum * budget.Attributes;
            Require(nodes <= 64 && depth <= depthLimit && attributes <= 64 &&
                (scalars <= ScalarSequenceOccurrenceLimit || scalars <= 21 && AdmitsBoundedPurchaseOrder(plan) ||
                 scalars <= 20 && plan.Children is [_, { Container.numericItemSelection: true }, _, _, _] ||
                 scalars <= 23 && plan.Children is [{ Container.hasSequenceBranch: true }, _,
                     { Container.numericItemSelection: true }, _, _, _] ||
                 scalars <= 35 && plan.Children is [{ Container.hasSequenceBranch: true },
                     { Container.Children.Length: 6 }, { Container.Children.Length: 6 }, _,
                     { Container.numericItemSelection: true }, _, _, _]),
                "Expanded nested representation ceiling exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        }
        return (nodes, scalars, depth, attributes);
    }

    private void CheckSharedSequenceBudget(XElement[] nodes, CancellationToken token)
    {
        var next = 0;
        var scalars = 0;
        foreach (var child in Children)
        {
            var start = next;
            while (next < nodes.Length && nodes[next].Name == child.ExpandedName)
            {
                token.ThrowIfCancellationRequested();
                next++;
            }
            var count = next - start;
            Check(count >= child.MinOccurs, "Required child is missing or out of order.");
            Check(count <= child.MaxOccurs, "Maximum occurrence exceeded.");
            scalars += count * (child.Container?.Children.Length ?? 1);
        }
        Check(next == nodes.Length, "Unexpected child or sequence order.");
        Require(scalars <= ScalarSequenceOccurrenceLimit, "Shared sequence capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
    }

    private static bool AdmitsBoundedFixedInteger(NativeDecimalSchema plan, NativeDeclaration fixedUse)
    {
        if (plan.Root.Type is not { EmptyContent: true } || plan.AttributeWildcard is not null ||
            !plan.Children.IsEmpty || !plan.structuralAssertions.IsEmpty ||
            plan.AttributeUses.Length is < 1 or > 3 || fixedUse.ValueConstraint is not { IsFixed: true } ||
            fixedUse.Type.Name != "int") return false;

        foreach (var use in plan.AttributeUses)
        {
            if (use.MinOccurs != 0 || use.NamespaceUri.Length != 0 || !ReferenceEquals(use, use.CanonicalDeclaration) ||
                use.Type.NamespaceUri != Xs.NamespaceName) return false;
            if (ReferenceEquals(use, fixedUse)) continue;
            if (use.ValueConstraint is not null || use.Type.Name is not ("int" or "string" or "anySimpleType")) return false;
        }
        return true;
    }

    private static void CheckOrderAmounts(OrderAmounts rules, ImmutableArray<NativeElementState>.Builder states,
        ImmutableArray<NativeElementState>.Builder attributes)
    {
        // The validated sequence ends with tax, bill and currency. Only item prices are decimal attributes.
        var tax = states[^3].TypedValue!.Value;
        var bill = states[^2].TypedValue!.Value;
        var scale = Math.Max(tax.Scale, bill.Scale);
        foreach (var attribute in attributes)
            if (attribute.TypedValue is { } price && attribute.ExpandedName == rules.Price)
                scale = Math.Max(scale, price.Scale);

        BigInteger Units(XdmExactDecimal value) => value.Coefficient * BigInteger.Pow(10, scale - value.Scale);
        var total = BigInteger.Zero;
        foreach (var attribute in attributes)
            if (attribute.TypedValue is { } price && attribute.ExpandedName == rules.Price)
                total += Units(price);

        if (rules.Tax) Check(Units(tax) * 10 == total, "Order tax assertion evaluated false.");
        if (rules.Bill) Check(Units(bill) == total + Units(tax), "Order bill assertion evaluated false.");
    }

    private void AssessContainer(XElement element, NativeDeclaration declaration, NativeDecimalSchema plan,
        ImmutableArray<NativeElementState>.Builder states, ImmutableArray<NativeElementState>.Builder attributes,
        ImmutableArray<int> ownerPath, CancellationToken cancellationToken, NativePatternBudget patternBudget, bool isRoot = false, bool allowDeclarationAbsent = true, NativeType? conditionalType = null,
        ImmutableDictionary<XName, string>? inheritedAttributes = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (namedCycleRoot)
            Require(states.Count < ScalarSequenceOccurrenceLimit,
                "Named cycle assessment capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (plan.repeatedGlobalSelfReference)
            Require(ownerPath.Length < 3 && states.Count < ScalarSequenceOccurrenceLimit,
                "Repeating root group capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (plan.optionalGlobalSelfReference || plan.singletonGlobalSelfReference)
            Require(ownerPath.Length < 3 && states.Count < 2 * ScalarSequenceOccurrenceLimit,
                "Recursive element assessment capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        if (plan.recursiveEmptinessAssertion)
        {
            var name = plan.Root.ExpandedName;
            foreach (var child in element.Elements(name))
            {
                cancellationToken.ThrowIfCancellationRequested();
                Check(!child.Elements(name).Any(grandchild => grandchild.Element(name) is not null),
                    "Recursive child-path emptiness assertion evaluated false.");
            }
            var hasWrapper = states.Count != 0 && !ReferenceEquals(states[0].Declaration, plan.Root);
            Require(states.Count < ScalarSequenceOccurrenceLimit + (hasWrapper ? 1 : 0),
                "Recursive element assessment capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        }
        CheckConcreteDeclaration(declaration);
        Require(isRoot || plan.globalBooleanAlternative is null,
            "Global alternatives below the document root are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        Require(isRoot || !plan.sharedSequenceBudget,
            "Shared occurrence below the document root is outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        Require(isRoot || plan.DefaultGlobalAtomicAlternative is null,
            "The global default alternative is outside the nested profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        Require(isRoot || !plan.HasRootIdentityConstraint,
            "Identity constraints below the document root are outside the profile.", NativeDecimalUnsupportedReason.DeclarationShape);
        if (!plan.temporalContent.IsEmpty)
        {
            Require(element.Attribute(Xsi + "type") is null, "Temporal type overrides are outside the profile.",
                NativeDecimalUnsupportedReason.ValueType);
            var temporalSelector = (string?)element.Attribute("type");
            if (plan.temporalContent.FirstOrDefault(branch => branch.Value == temporalSelector) is { } selected)
                plan = selected.Plan;
            else
            {
                Require(!element.HasElements && element.Attributes().All(a => a.Name == "type" || IsAdmittedInstanceAttribute(a)),
                    "Implicit temporal defaults require text content.", NativeDecimalUnsupportedReason.DeclarationShape);
                allowDeclarationAbsent = true;
            }
            conditionalType = plan.Root.Type;
        }
        if (!plan.chapterAlternatives.IsEmpty)
        {
            plan = plan.SelectChapterAlternative(element, inheritedAttributes);
            conditionalType = plan.Root.Type;
            if (conditionalType.IsAnyType)
            {
                Require(element.Elements().Take(2).Count() <= 1 &&
                    element.Elements().All(child => !child.HasElements && !roots.ContainsKey(child.Name) &&
                        child.Attributes().All(IsAdmittedInstanceAttribute)) &&
                    element.Attributes().All(attribute => IsAdmittedInstanceAttribute(attribute) ||
                        attribute.Name == plan.chapterSelector),
                    "The implicit chapter default supports at most one undeclared leaf.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                allowDeclarationAbsent = true;
            }
        }
        if (plan.mixedLaxSeriesDepth != 0 || plan.nestedLaxSequence is not null && plan.Root.Type.MixedContent)
            Require(element.Attribute(Xsi + "type") is null, "Mixed lax instance overrides are outside the profile.",
                NativeDecimalUnsupportedReason.ValueType);
        if (plan.SelectMessage(element) is { } selectedMessage)
        {
            plan = selectedMessage;
            conditionalType = selectedMessage.Root.Type;
        }
        var effectiveType = conditionalType ?? ResolveInstanceType(element, declaration);
        var nilled = NilledState(element, declaration, effectiveType);
        if (nilled is not null && !effectiveType.EmptyContent)
        {
            var ownerIndex = states.Count;
            states.Add(nilled);
            if (effectiveType.IsAnyType) AssessKnownLaxAttributes(element, attributes, ownerPath, ownerIndex, cancellationToken, patternBudget, allowDeclarationAbsent);
            return;
        }
        if (effectiveType.IsAnyType)
        {
            AssessKnownLax(element, declaration, effectiveType, states, attributes, ownerPath, cancellationToken, patternBudget, allowDeclarationAbsent);
            return;
        }
        BigInteger? inheritedInteger = null;
        if (!isRoot)
        {
            if (!plan.recursiveIntChoice && plan.xmlContent is null && !xmlLanguageSequence && !plan.Root.Type.HasProhibitedLocalAttribute && !plan.ClosedDefaultAttributeOptOut &&
                plan.AttributeUses.IsEmpty && plan.Root.Type.ContentType?.IsDate != true && plan.AttributeWildcard is null)
                InstanceAttributes(element);
            else
            {
                Require(element.Attributes().All(CanAssessAttribute),
                    "Special attribute requests are unsupported.", NativeDecimalUnsupportedReason.Attributes);
                foreach (var use in plan.AttributeUses)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var attribute = element.Attribute(use.ExpandedName);
                    Check(attribute is not null || use.MinOccurs == 0, "Required descendant attribute is missing.");
                    if (attribute is not null)
                    {
                        var state = AssessAttributeValue(attribute.Value, use, patternBudget, element) with
                            { OwnerElementPath = ownerPath, OwnerElementIndex = states.Count };
                        if (plan.QNameAttributeEquality is { } expected)
                            Check(state.InterchangeValue is { Kind: NativeInterchangeKind.QName } value &&
                                value.Name.NamespaceUri == expected.NamespaceName && value.Name.LocalName == expected.LocalName,
                                "QName attribute assertion failed.");
                        attributes.Add(state);
                        if (use.ExpandedName == plan.inheritedIntegerAlternatives?.Attribute)
                            inheritedInteger = state.IntegerValue;
                    }
                    else if (ReferenceEquals(effectiveType, plan.Root.Type) && element.Attribute(Xsi + "nil") is null &&
                        (OmittedLocalAttributeDefault(use, effectiveType, plan.allowsMultipleIdDefaults) ??
                            TryAssessOmittedImplicitFixedAttribute(use, plan, patternBudget, element) ??
                            (rootStringIdentity?.Reference is { FixedValue: not null } field &&
                                field.Selector == element.Name && field.Name == use.ExpandedName
                                ? TryAssessOmittedLocalFixedAttribute(use, patternBudget, element) : null) ??
                            (use.ValueConstraint is { IsFixed: true } && (AdmitsFixedIntegerGroup(plan) ||
                                AdmitsBoundedFixedInteger(plan, use) ||
                                plan.Root.Type is { Name: not null, AllowsLocalFixedAttributeApplication: true })
                                ? TryAssessOmittedLocalFixedAttribute(use, patternBudget, element) : null) ??
                            TryAssessOmittedPurchaseCountry(use, plan, patternBudget, element)) is { } supplied)
                        attributes.Add(supplied with { OwnerElementPath = ownerPath, OwnerElementIndex = states.Count });
                    else RequireUnconstrainedAttributeAbsence(use);
                }
                AssessStrictAttributeExtras(element, plan, attributes, ownerPath, states.Count, cancellationToken, patternBudget);
            }
        }
        if (nilled is not null)
        {
            states.Add(nilled);
            return;
        }
        if (plan.Root.Type.ContentType is { } contentType)
        {
            Check(!element.HasElements, "Simple-content terminal cannot contain child elements.");
            Require(element.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "Simple-content comments or processing instructions are unsupported.");
            var atomicDeclaration = new NativeDeclaration(declaration.Name, contentType, 1, 1, declaration.NamespaceUri);
            var scalarState = AssessScalar(element.Value, atomicDeclaration, patternBudget, element) with { Declaration = declaration, EffectiveType = effectiveType };
            scalarState = scalarState with { NormalizedStringValue = NormalizedScalarText(scalarState, element.Value) };
            plan.AssessSimpleContentAssertions(element, scalarState, cancellationToken);
            states.Add(scalarState);
            cancellationToken.ThrowIfCancellationRequested();
            return;
        }
        if (effectiveType.EmptyContent)
        {
            Require(element.Nodes().All(n => n is XElement or XText or XComment or XProcessingInstruction), "Empty-content comments or processing instructions are unsupported.");
            Check(!element.Nodes().Any(n => n is XText or XElement), "Empty content cannot contain character or element children.");
            plan.AssessStructuralAssertions(element, cancellationToken);
            var partial = (isRoot || xmlLanguageSequence || childAttributeWildcards) && plan.AttributeWildcard is { } wildcard &&
                (wildcard.IsLax || wildcard.IsSkip) && attributes.Any(a => a.Declaration is null && a.OwnerElementIndex == states.Count);
            states.Add(partial
                ? new NativeElementState(declaration, null, StringValue: "") { EffectiveType = NamedTypes.Single(t => t.IsAnyType), ActualAtomicType = UntypedAtomicType! }
                : new NativeElementState(declaration, null) { EffectiveType = effectiveType });
            cancellationToken.ThrowIfCancellationRequested();
            return;
        }
        if (!effectiveType.MixedContent) foreach (var text in element.Nodes().OfType<XText>()) Check(IsWhitespace(text.Value), "Element-only container contains non-whitespace text.");
        Require(element.Nodes().All(n => n is XElement or XText or XComment or XProcessingInstruction), "Container comments or processing instructions are unsupported.");
        var applyMixedValueConstraint = isRoot && (plan.optionalMixedSequence ||
            declaration.ValueConstraint is { IsFixed: true } && ReferenceEquals(effectiveType, declaration.Type) &&
            AdmitsNamedMixedFixedValue(plan));
        var containerIndex = states.Count;
        states.Add(ContainerValueState(element, declaration, effectiveType, applyMixedValueConstraint));
        if (plan.recursiveIntChoice)
        {
            var bundle = plan.Children[0];
            var item = plan.Children[1];
            var position = 0;
            foreach (var child in element.Elements())
            {
                cancellationToken.ThrowIfCancellationRequested();
                Require(states.Count < RecursiveChoiceElements && ownerPath.Length + 1 < plan.RecursiveChoiceDepth,
                    "Recursive choice capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                if (child.Name == bundle.ExpandedName)
                    AssessContainer(child, bundle, plan, states, attributes, ownerPath.Add(position),
                        cancellationToken, patternBudget, allowDeclarationAbsent: false);
                else
                {
                    Check(child.Name == item.ExpandedName, "Unexpected recursive choice child.");
                    Require(child.Attributes().All(CanAssessAttribute),
                        "Special attribute requests are unsupported.", NativeDecimalUnsupportedReason.Attributes);
                    Check(child.Attributes().All(IsAdmittedInstanceAttribute), "Undeclared int leaf attribute.");
                    states.Add(AssessElementScalar(child, item, patternBudget));
                }
                position++;
            }
            return;
        }
        if (plan.scalarPair is { } pair)
        {
            AssessScalarPair(element, plan, pair, states, patternBudget, cancellationToken);
            return;
        }
        if (plan.xmlContent is { } content)
        {
            AssessXmlParticles(element, content, states, attributes, ownerPath, cancellationToken, patternBudget);
            return;
        }
        if (!isRoot && (AdmitsNestedDerivedAll(plan) || nestedIntegerGroups && plan.AllMinimum is not null))
        {
            Require(ReferenceEquals(effectiveType, plan.Root.Type) && element.Attribute(Xsi + "type") is null,
                "Instance type overrides on nested all are outside the profile.",
                NativeDecimalUnsupportedReason.ValueType);
            AssessAll(element, plan, states, patternBudget, cancellationToken);
            return;
        }
        if (!isRoot && plan.ChoiceMinimum is not null && (plan.hasSequenceBranch || AdmitsNestedNamedLeafChoice(plan)))
        {
            Require(ReferenceEquals(effectiveType, plan.Root.Type) && element.Attribute(Xsi + "type") is null,
                "Instance type overrides on nested named choices are outside the profile.", NativeDecimalUnsupportedReason.ValueType);
            AssessChoice(element, plan, states, attributes, patternBudget, cancellationToken);
            return;
        }
        var nodes = element.Elements().ToArray();
        var index = 0;
        if (plan.repeatedIdentity is { } repeated)
        {
            Require(nodes.Length <= ScalarSequenceOccurrenceLimit &&
                nodes.Sum(row => row.Elements().Count()) <= ScalarSequenceOccurrenceLimit,
                "Repeated identity table exceeds row or field capacity.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            if (repeated == RepeatedIdentityKind.StringChoice)
            {
                Check(nodes.Length != 0, "A repeated choice requires at least one row.");
                foreach (var node in nodes)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var row = plan.Children.FirstOrDefault(child => child.ExpandedName == node.Name);
                    Check(row is not null, "Unexpected choice row.");
                    AssessContainer(node, row!, row!.Container!, states, attributes, ownerPath.Add(index++),
                        cancellationToken, patternBudget, allowDeclarationAbsent: false);
                }
                return;
            }
        }
        if (plan.strictElements is { } strict)
        {
            Check(nodes.Length >= 1 && nodes.Length <= strict.Maximum, "Strict wildcard occurrence violation.");
            foreach (var child in nodes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Check(strict.Constraint.Allows(child.Name.NamespaceName), "Child namespace does not match the strict wildcard.");
                Check(roots.TryGetValue(child.Name, out var match), "Strict wildcard requires a global declaration.");
                AssessDeclaredWildcardChild(child, match!, states, attributes, ownerPath.Add(index++),
                    cancellationToken, patternBudget, allowDeclarationAbsent: false);
            }
            return;
        }
        if (plan.nestedLaxSequence is { } laxSequence)
        {
            // An eligible declared particle wins immediately. The wildcard cannot resume afterwards.
            var start = plan.Children.IsEmpty ? null : plan.Children[0];
            while (index < nodes.Length && (index < laxSequence.Minimum || start?.MatchParticleName(nodes[index].Name) is null))
            {
                cancellationToken.ThrowIfCancellationRequested();
                index++;
            }
            Check(index >= laxSequence.Minimum && index <= laxSequence.Maximum,
                "Nested lax wildcard occurrence is outside its interval.");
            Require(index <= NestedLaxWildcardLimit, "Nested lax wildcard assessment capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var anyType = NamedTypes.Single(type => type.IsAnyType);
            for (var childIndex = 0; childIndex < index; childIndex++)
                AssessKnownLaxChild(nodes[childIndex], anyType, states, attributes, ownerPath.Add(childIndex),
                    cancellationToken, patternBudget, allowDeclarationAbsent: true);
            if (start is null) return;
        }
        if (plan.importedLaxLeafChoice is { } laxChoice)
        {
            Check(nodes.Length == 1, "Imported lax choice requires exactly one child.");
            var child = nodes[0];
            Check(laxChoice.AllowsName(child.Name, false), "Element name is excluded by the imported lax choice.");
            if (!roots.TryGetValue(child.Name, out var global))
                AssessOpenContentChild(child, laxChoice, states, patternBudget, cancellationToken);
            else
                AssessContainer(child, global.Root, global, states, attributes, ownerPath.Add(0),
                    cancellationToken, patternBudget, allowDeclarationAbsent: false);
            return;
        }
        if (plan.optionalMixedSequence && nodes.Length == 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return;
        }

        if (plan.messageSeries || plan.repeatedRecordOwner || plan.numericRecords is not null)
        {
            Require(!plan.messageSeries && plan.numericRecords is null || nodes.Length <= ScalarSequenceOccurrenceLimit, "Record count capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var values = 0;
            foreach (var record in nodes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                values += record.Elements().Take(ScalarSequenceOccurrenceLimit + 1).Count();
                Require(values <= ScalarSequenceOccurrenceLimit, "Repeated record value capacity exceeded.",
                    NativeDecimalUnsupportedReason.RepresentationCapacity);
            }
        }
        if (plan.nestedIntegerGroups)
        {
            var leaves = Math.Max(0, nodes.Length - plan.Children.Length);
            foreach (var child in nodes.Take(plan.Children.Length))
            {
                cancellationToken.ThrowIfCancellationRequested();
                leaves += child.Elements().Take(ScalarSequenceOccurrenceLimit + 1).Count();
            }
            Require(leaves <= ScalarSequenceOccurrenceLimit, "Nested integer group capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
        }
        if (plan.sharedSequenceBudget) plan.CheckSharedSequenceBudget(nodes, cancellationToken);
        if (plan.SharedChapterReferences() is { } chapterReferences)
        {
            var chapterCount = 0;
            foreach (var part in element.Elements(chapterReferences.Part.ExpandedName))
            {
                cancellationToken.ThrowIfCancellationRequested();
                foreach (var chapter in part.Elements(chapterReferences.Chapter.ExpandedName))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Require(++chapterCount <= ScalarSequenceOccurrenceLimit, "Shared chapter capacity exceeded.",
                        NativeDecimalUnsupportedReason.RepresentationCapacity);
                }
            }
        }
        if (plan.pairedChildFields)
        {
            var fieldCount = 0;
            foreach (var row in nodes)
            {
                if (row.Name != plan.Children[0].ExpandedName) continue;
                foreach (var field in row.Elements())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Require(++fieldCount <= ScalarSequenceOccurrenceLimit, "Repeated child field capacity exceeded.",
                        NativeDecimalUnsupportedReason.RepresentationCapacity);
                }
            }
        }
        if (plan.boundedInnerSeries)
        {
            Require(nodes.Length <= plan.extendedComplexCapacity,
                "Repeated inner owner capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            var leafCount = 0;
            foreach (var leaf in nodes.SelectMany(owner => owner.Elements()).SelectMany(container => container.Elements()))
            {
                cancellationToken.ThrowIfCancellationRequested();
                Require(!leaf.HasElements && leaf.Attributes().All(attribute => attribute.IsNamespaceDeclaration),
                    "Repeated inner sequence admits only text leaves without application attributes.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                Require(++leafCount <= ScalarSequenceOccurrenceLimit,
                    "Repeated inner sequence value capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
            }
        }
        if (plan.boundedStringTable)
            Require(nodes.Length <= 2 * ScalarSequenceOccurrenceLimit &&
                nodes.Count(node => node.Name == plan.Children[0].ExpandedName) <= ScalarSequenceOccurrenceLimit &&
                nodes.Sum(node => node.Name == plan.Children[0].ExpandedName ? node.Elements().Count() : 1)
                    <= ScalarSequenceOccurrenceLimit,
                "Repeated string table capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        if ((plan.temporalReferenceOwner || plan.chapterReferenceOwner) &&
            plan.AttributeUses[0] is { IsInheritable: true } inheritedUse &&
            element.Attribute(inheritedUse.ExpandedName) is { } presentAttribute)
            inheritedAttributes = (inheritedAttributes ?? ImmutableDictionary<XName, string>.Empty)
                .SetItem(inheritedUse.ExpandedName, presentAttribute.Value);
        var selector = plan.inheritedScalarAlternative;
        var inheritedType = selector is not null && (string?)element.Attribute(selector.Attribute) == selector.Value
            ? selector.Type
            : null;
        var complexSelector = plan.inheritedComplexAlternative;
        var selectedContainer = complexSelector is not null &&
            Collapse((string?)element.Attribute(complexSelector.Attribute) ?? "") is "true" or "1"
            ? complexSelector.Plan
            : null;
        var integerSelectors = plan.inheritedIntegerAlternatives;
        var selectedAtomicType = integerSelectors is not null && inheritedInteger is { } integer
            ? integer <= 10 ? integerSelectors.String : integerSelectors.Integer
            : null;
        var typedUniqueValues = plan.typedSelfUnique ? new HashSet<(bool?, BigInteger, int)>() : null;
        var interleave = plan.Interleave;
        Require((interleave is null && plan.StrictSuffix is null && plan.siblingWildcard is null &&
            !plan.integerDateSeries && !plan.repeatedAnySequence) || nodes.Length <= ScalarSequenceOccurrenceLimit,
            "Open content child capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        for (var position = 0; position < plan.Children.Length; position++)
        {
            var child = plan.Children[position];
            if (plan.extendedComplexCapacity is not null && plan.Children.Length == 1)
                Check(nodes.Length <= child.MaxOccurs, "Maximum occurrence exceeded.");
            var count = 0;
            while (index < nodes.Length)
            {
                var nextName = nodes[index].Name;
                var actual = child.MatchParticleName(nextName);
                if (interleave?.AllowsName(nextName, false) == true &&
                    (actual is null || count == child.MaxOccurs))
                {
                    // The repeating skip base has only optional singletons after the first particle.
                    // Give any still reachable declaration priority over the combined wildcard.
                    if (interleave is { IsSkip: true, Mode: "not" } && count >= child.MinOccurs &&
                        HasFollowingParticle(plan.Children, position, nextName)) break;
                    // A reachable date takes precedence over skip. Once dates start, earlier names can only be skipped.
                    if (plan.integerDateSeries && child == plan.Children[0] && count >= child.MinOccurs &&
                        nextName == plan.Children[1].ExpandedName) break;
                    AssessOpenContentChild(nodes[index++], interleave, states, patternBudget, cancellationToken);
                    continue;
                }

                if ((plan.localLaxTail is not null || plan.namedStrictWildcard is not null || plan.nestedIntegerGroups || plan.integerDateSeries) && count == child.MaxOccurs) break;
                if (actual is null) break;
                if (namedCycleRoot || plan.extendedComplexCapacity is not null)
                    Check(count < child.MaxOccurs, "Maximum occurrence exceeded.");
                cancellationToken.ThrowIfCancellationRequested();
                Require(plan.extendedComplexCapacity is { } capacity
                    ? count < capacity
                    : child.MaxOccurs <= ScalarSequenceOccurrenceLimit || count < ExtendedSequenceCapacity(plan.Root.Type),
                    "Repeated sequence capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
                var childPath = ownerPath.Add(index);
                var node = nodes[index++];
                if (integerSelectors is not null)
                {
                    Require(!node.HasElements && node.Attributes().All(IsAdmittedInstanceAttribute) &&
                        node.Attribute(Xsi + "type") is null && node.Attribute(Xsi + "nil") is null,
                        "Integer alternatives require an original text-only leaf without instance overrides.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                }
                if (typedUniqueValues is not null)
                {
                    states.Add(AssessTypedSelfUniqueValue(node, actual, patternBudget, typedUniqueValues));
                }
                else if (selectedAtomicType is not null)
                {
                    states.Add(AssessElementScalar(node, actual, patternBudget, selectedAtomicType));
                }
                else if (plan.namedCycleBackEdge)
                {
                    AssessContainer(node, actual, this, states, attributes, childPath,
                        cancellationToken, patternBudget, allowDeclarationAbsent: false);
                }
                else if (child.Container is { temporalContent.IsEmpty: false } ||
                    child.Container is not null && !ReferenceEquals(actual, child) && actual.Type.IsComplex)
                {
                    AssessContainer(node, actual, roots[actual.ExpandedName], states, attributes, childPath,
                        cancellationToken, patternBudget, allowDeclarationAbsent: false);
                }
                else if (actual != child && actual.Type.IsAnyType)
                {
                    // A substitution selects the registered global declaration itself.
                    AssessContainer(node, actual, roots[actual.ExpandedName], states, attributes, childPath,
                        cancellationToken, patternBudget, allowDeclarationAbsent: false);
                }
                else if (actual.Container is { } nested)
                {
                    Require(interleave is null || !node.HasElements || nested.Root.Type.EmptyContent || nested.StrictSuffix is not null,
                        "Interleaved anyType particles must be leaves.",
                        NativeDecimalUnsupportedReason.DeclarationShape);
                    Require(complexSelector is null || node.Attribute(Xsi + "type") is null,
                        "Instance type overrides on inherited alternatives are outside the profile.",
                        NativeDecimalUnsupportedReason.ValueType);
                    if (plan.extendedComplexCapacity is not null && nested.Children is [var terminal] && terminal.Type.IsAnyType)
                    {
                        var leaf = node.Element(terminal.ExpandedName);
                        Require(leaf is null || !leaf.HasElements && leaf.Attributes().All(IsAdmittedInstanceAttribute),
                            "Repeated anyType particles require text-only leaves.", NativeDecimalUnsupportedReason.DeclarationShape);
                    }
                    Require(numericRecords is null || node.Attribute(Xsi + "type") is null,
                        "Numeric record instance overrides are excluded.", NativeDecimalUnsupportedReason.ValueType);
                    NativeDecimalSchema? conditionalPlan;
                    if (plan.numericItemSelection)
                    {
                        Require(node.Attribute(Xsi + "type") is null, "Numeric item type overrides are excluded.",
                            NativeDecimalUnsupportedReason.ValueType);
                        var branches = actual.LocalTypeAlternatives;
                        conditionalPlan = branches[node.Attribute(branches[0].Value) is null ? 1 : 0].Plan;
                    }
                    else conditionalPlan = plan.presenceAlternatives ? SelectPresenceAlternative(node, actual)
                        : actual.LocalTypeAlternatives.IsEmpty
                        ? plan.numericRecords?.Select(node) ?? plan.numericConstructorTable?.Select(node) ?? nested.SelectStringBranch(node) ?? selectedContainer : SelectLexicalAlternative(node, actual, plan.lexicalSelector ?? plan.mixedLaxSelector);
                    if (plan.inlineMixedDefault) conditionalPlan ??= nested;
                    if (plan.simpleContentErrorDefault)
                        Check(conditionalPlan is not null, "The simple-content alternative selects xs:error.");
                    if (conditionalPlan is null && nested.AttributeExtension is { } extension &&
                        node.Attribute(Xsi + "type") is { } request &&
                        ReadInstanceTypeName(node, request) == extension.Root.ExpandedName)
                    {
                        Require(maxStringCharacters is not null && ReferenceEquals(actual.Type, nested.Root.Type),
                            "Extension requires the declared attributed leaf.", NativeDecimalUnsupportedReason.ValueType);
                        Check((actual.CanonicalDeclaration.Block & NativeElementBlock.Extension) == 0,
                            "The declaration blocks instance type substitution by extension.");
                        conditionalPlan = extension;
                    }
                    AssessContainer(node, actual, conditionalPlan ?? nested, states, attributes, childPath,
                        cancellationToken, patternBudget, allowDeclarationAbsent: false,
                        conditionalType: conditionalPlan?.Root.Type,
                        inheritedAttributes: inheritedAttributes);
                    if (plan.localKeys is not null && plan.localKeys.TryGetValue(child.ExpandedName, out var key))
                        AssessLocalKey(node, key, cancellationToken);
                }
                else
                {
                    InstanceAttributes(node);
                    Check(!node.HasElements, "Scalar leaf contains nested elements.");
                    Require(node.Nodes().All(n => n is XText or XComment or XProcessingInstruction), "Scalar comments or processing instructions are unsupported.");
                    Require(selector is null || node.Attribute(Xsi + "type") is null,
                        "Instance type overrides on inherited alternatives are outside the profile.",
                        NativeDecimalUnsupportedReason.ValueType);
                    var selectedType = plan.localStringUnique
                        ? SelectUniqueString(node, actual, StringType!) : inheritedType;
                    if (plan.temporalReferenceOwner && roots.TryGetValue(actual.ExpandedName, out var temporalLeaf) &&
                        ReferenceEquals(actual.CanonicalDeclaration, temporalLeaf.Root) && !temporalLeaf.temporalAlternatives.IsEmpty)
                    {
                        Require(node.Attribute(Xsi + "type") is null, "Temporal alternative instance type override is outside the profile.",
                            NativeDecimalUnsupportedReason.ValueType);
                        selectedType = temporalLeaf.temporalAlternatives.FirstOrDefault(branch =>
                            inheritedAttributes?.GetValueOrDefault(branch.Attribute) == branch.Value)?.Type
                            ?? temporalLeaf.DefaultGlobalAtomicAlternative;
                    }
                    states.Add(AssessElementScalar(node, actual, patternBudget, selectedType,
                        applyReferencedStringDefault: true));
                }
                Check(++count <= child.MaxOccurs, "Maximum occurrence exceeded.");
                if (!child.LocalTypeAlternatives.IsEmpty && count == child.MaxOccurs) break;
            }
            Check(count >= child.MinOccurs, "Required child is missing or out of order.");
        }
        if (plan.namedStrictWildcard is { } baseWildcard)
        {
            var remaining = nodes.Length - index;
            Check(remaining >= baseWildcard.Minimum && remaining <= 1, "Named wildcard occurrence is outside its interval.");
            if (remaining == 1)
            {
                var node = nodes[index];
                Check(baseWildcard.Constraint.AllowsName(node.Name, false), "Element name is excluded by the wildcard.");
                if (!roots.TryGetValue(node.Name, out var global))
                {
                    RequireProjectedForeignDeclaration(node.Name);
                    Check(false, "Strict wildcard requires a global declaration.");
                }
                Require(global!.Root.Type.IsAnyType || AdmitsTypedStrictLocalGlobal(plan, baseWildcard.Constraint, global),
                    "Named wildcard requires an implicit anyType declaration or an admitted typed local match.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                var selectedGlobal = SelectLexicalAlternative(node, global.Root);
                AssessContainer(node, global.Root, selectedGlobal ?? global, states, attributes, ownerPath.Add(index++),
                    cancellationToken, patternBudget, allowDeclarationAbsent: false, conditionalType: selectedGlobal?.Root.Type);
            }
        }
        while (index < nodes.Length && interleave?.AllowsName(nodes[index].Name, false) == true)
            AssessOpenContentChild(nodes[index++], interleave, states, patternBudget, cancellationToken);
        if (plan.localLaxTail is { } localTail)
        {
            Check(nodes.Length - index == 1, "Expected exactly one local wildcard child.");
            AssessLocalLaxTail(nodes[index++], plan, localTail, states, patternBudget, cancellationToken);
        }
        if (plan.siblingWildcard is { } tail)
        {
            Check(index < nodes.Length && nodes.Length - index <= tail.Maximum,
                "Sibling wildcard occurrence is outside its interval.");
            while (index < nodes.Length)
                AssessOpenContentChild(nodes[index++], tail.Constraint, states, patternBudget, cancellationToken);
        }
        if (plan.StrictSuffix is not null)
            AssessStrictSuffix(nodes, ref index, plan, states, patternBudget, cancellationToken);
        var recursivePlan = plan.recursiveAssertionChild ??
            (plan.optionalGlobalSelfReference || plan.singletonGlobalSelfReference || plan.recursiveLaxRecord ||
                plan.repeatedGlobalSelfReference || plan.recursiveEmptinessAssertion ? plan : null);
        if (recursivePlan is not null)
        {
            Check(!(plan.singletonGlobalSelfReference || plan.recursiveLaxRecord) || nodes.Length - index <= 1,
                "Recursive singleton occurrence exceeded.");
            while (index < nodes.Length && nodes[index].Name == recursivePlan.Root.ExpandedName)
            {
                var childPath = ownerPath.Add(index);
                AssessContainer(nodes[index++], recursivePlan.Root, recursivePlan, states, attributes, childPath,
                    cancellationToken, patternBudget, allowDeclarationAbsent: false);
            }
        }
        Check(index == nodes.Length, "Unexpected child or sequence order.");
        if (plan.orderAmounts is { } rules) CheckOrderAmounts(rules, states, attributes);
        if (plan.localStringUnique) CheckUniqueStrings(states, containerIndex + 1);
        if (plan.recursiveIdGroup) ProjectRecursiveOwner(element, containerIndex, states, attributes);
        if (plan.durationReferences)
            CheckDurationReferences(states, nodes.Length);
        plan.AssessAttributeRowKey(attributes, cancellationToken);
        plan.AssessRootStringIdentity(nodes, cancellationToken);
        plan.AssessRootStringTuple(nodes, cancellationToken);
        // Every direct child has now matched the single bound reference.
        if (plan.assertEvenInnerCount)
            Check(nodes.Length % 2 == 0, "The count of repeated inner children must be even.");
        if (plan.orderedSuffixes)
        {
            // The root and each item contribute exactly one required attribute in document order.
            Check(attributes.Count == nodes.Length + 1 && attributes[0].IntegerValue == nodes.Length,
                "Declared child count differs from the sequence length.");
            // The string facets guarantee val followed by 1-17 digits. XPath number() compares doubles.
            var previous = double.NegativeInfinity;
            for (var i = 1; i < attributes.Count; i++)
            {
                var value = attributes[i].StringValue!;
                Check(double.TryParse(value.AsSpan(3), NumberStyles.None, CultureInfo.InvariantCulture, out var current) &&
                    previous < current, "Attribute suffixes must be strictly increasing.");
                previous = current;
            }
        }
        if (plan.assertAscendingIntegers)
        {
            // Each child contributes exactly one scalar state in document order.
            for (var i = containerIndex + 2; i < states.Count; i++)
                Check(states[i - 1].IntegerValue < states[i].IntegerValue,
                    "Integer children must be strictly increasing.");
        }
        if (plan.assertEvenIntegerChild)
            Check(states[^1].IntegerValue is { IsEven: true }, "Integer parity assertion evaluated false.");
        if (!plan.conditionalEqualities.IsEmpty) plan.CheckConditionalFields(element, containerIndex + 1, states);
        plan.AssessStructuralAssertions(element, cancellationToken);
    }
}
