// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 November 2026
// PURPOSE              : Binds native schema assessment to original authority-owned Core facts.
// SPECIAL NOTES        : Internal Core 1.81.2 adapter; finite profile only, no public native factory.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 15-11-2026     | Implement internal native decimal Core adapter                                                 |
//                      | Charles Korthout | 0.2   | 15-11-2026     | Reject uninitialized lookup names with explicit argument diagnostics                        |
//                      | Charles Korthout | 0.3   | 19-11-2026     | Carry bounded Unsupported reasons without changing refusal outcomes                       |
//                      | Charles Korthout | 0.4   | 19-11-2026     | Adopt bounded expanded names and optional native assertions                              |
//                      | Charles Korthout | 0.5   | 19-11-2026     | Adopt bounded named complex types and shared expanded component identity                  |
//                      | Charles Korthout | 0.6   | 19-11-2026     | Adopt named decimal restrictions and original named scalar type identity                  |
//                      | Charles Korthout | 0.7   | 19-11-2026     | Share explicit mixed scalar profile with preserved decimal compatibility                  |
//                      | Charles Korthout | 0.8   | 19-11-2026     | Add bounded opt-in Boolean values while preserving decimal and string contracts             |
//                      | Charles Korthout | 0.9   | 19-11-2026     | Add bounded exact integer leaves with original typed provenance                           |
//                      | Charles Korthout | 1.0   | 19-11-2026     | Publish complete original attribute facts with separate element and attribute collections |
//                      | Charles Korthout | 1.1   | 20-11-2026     | Retain complex root governing identity with its distinct decimal atomic content type     |
//                      | Charles Korthout | 1.2   | 20-11-2026     | Register nested declaration components and project terminal scalar facts separately      |
//                      | Charles Korthout | 1.3   | 20-11-2026     | Publish exact original owner-aware attributes with separate root and descendant projections |
//                      | Charles Korthout | 1.4   | 20-11-2026     | Register actual decimal content types for nested original complex terminal facts         |
//                      | Charles Korthout | 1.5   | 20-11-2026     | Adopt opt-in original-node data binding; preserve scalar default          |
//                      | Charles Korthout | 1.6   | 21-11-2026     | Adopt bounded instance selection with original declaration and governing type identity |
//                      | Charles Korthout | 1.8   | 21-11-2026     | Adopt bounded complex restriction with original and atomic component identities |
//                      | Charles Korthout | 1.9   | 21-11-2026     | Probe empty complex typing in isolated copies only |
//                      | Charles Korthout | 1.10   | 22-11-2026     | Adopt qualified bounded structural and empty-content semantics |
//                      | Charles Korthout | 1.11   | 24-11-2026     | Probe revised bounded date transport in isolated source copy |
//                      | Charles Korthout | 1.12   | 24-11-2026     | Adopt qualified bounded native date transport |
//                      | Charles Korthout | 1.13   | 25-11-2026     | Preserve canonical global attribute handles across uses, lookup and original facts |
//                      | Charles Korthout | 1.14   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 1.15   | 25-11-2026     | Preserve mixed sequence content and actual untypedAtomic provenance |
//                      | Charles Korthout | 1.16   | 25-11-2026     | Admit bounded exact native calendar values and original typed transport |
//                      | Charles Korthout | 1.17   | 25-11-2026     | Prove owned calendar derivation and bind an exact guarded comparison fingerprint |
//                      | Charles Korthout | 0.10   | 25-11-2026     | Add bounded binary and namespace-sensitive QName transport |
//                      | Charles Korthout | 0.11   | 25-11-2026     | Transport ordered compound items with original member provenance |
//                      | Charles Korthout | 1.18   | 26-11-2026     | Preserve native URI and IEEE floating-point datatype values |
//                      | Charles Korthout | 1.19   | 26-11-2026     | Preserve bounded exact native duration values and provenance |
//                      | Charles Korthout | 1.20   | 26-11-2026     | Add bounded native Gregorian fragments with original typed provenance |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
//                      | Charles Korthout | 0.21  | 26-11-2026     | Preserve absent lax declarations and original node identity.                              |

//                      | Charles Korthout | 1.22  | 04-12-2026     | Register anonymous conditional governing types before assessment                          |
//                      | Charles Korthout | 1.23  | 04-12-2026     | Register original particles from the global alternative plan                             |
//                      | Charles Korthout | 1.24  | 06-12-2026     | Project NOTATION QName payloads with the correct primitive tag.                          |
//                      | Charles Korthout | 1.25  | 07-12-2026     | Publish original named string facts without requiring a root declaration.                |
//                      | Charles Korthout | 1.26  | 07-12-2026     | Expose schema-supplied root text to bounded facade export.                               |
//                      | Charles Korthout | 1.27  | 07-12-2026     | Use retained schema lexical text during detached export. |
//                      | Charles Korthout | 1.28  | 07-12-2026     | Carry schema-supplied optional local fixed attributes on empty validation roots.         |
//                      | Charles Korthout | 1.29  | 08-12-2026     | Carry schema-supplied local union defaults on admitted simple-content children.          |
//                      | Charles Korthout | 1.30  | 08-12-2026     | Preserve implicit anySimpleType and compare supplied fixed attribute text.               |
//                      | Charles Korthout | 1.31  | 13-12-2026     | Register original components from the selected inline chapter types.                    |
//                      | Charles Korthout | 1.32  | 15-12-2026     | Register original child declarations of local alternative types before assessment.       |
//                      | Charles Korthout | 1.33  | 15-12-2026     | Use the supplied episode timezone for native date assertions.                            |
//                      | Charles Korthout | 1.34  | 15-12-2026     | Align projected element text with its actual untypedAtomic type evidence.                |
//                      | Charles Korthout | 1.35  | 15-12-2026     | Register restricted child declarations and attributes before issuing typed facts.        |
//                      | Charles Korthout | 1.36  | 15-12-2026     | Pass the fixed episode instant alongside the implicit timezone.                          |
//                      | Charles Korthout | 1.37  | 15-12-2026     | Register temporal alternative types and their simple content.                           |
//                      | Charles Korthout | 1.38  | 16-12-2026     | Register extension attributes with their original declarations.                         |
//                      | Charles Korthout | 1.39  | 20-12-2026     | Register the restricted message particle for typed readback.                            |
//                      | Charles Korthout | 1.40  | 20-12-2026     | Register string alternative particles and attributes.                                   |
//                      | Charles Korthout | 1.41  | 22-12-2026     | Skip error branches when registering assessable type plans.                              |
//                      | Charles Korthout | 1.42  | 22-12-2026     | Register a local inline default distinct from the declared element type.                 |
using System.Collections.Immutable;
using Bosak.XPath.Api.Schema;
using Bosak.XPath.Core.Schema;
using Bosak.XPath.Core.Xdm;

namespace Bosak.Schema;

/// <summary>Binds native schema assessment to original authority-owned Core facts.</summary>
internal sealed class NativeSchemaProvider : ISchemaAssessor, ISchemaAuthority
{
    private readonly NativeDecimalSchema schema;
    private readonly bool originalNodeData;
    private readonly string? expectedNodeFingerprint;
    private readonly string? calendarComparisonFingerprint;
    private readonly Dictionary<object, Component> components = new(ReferenceEqualityComparer.Instance);
    internal Component RootDeclaration => components[schema.Root];
    internal Component DecimalType { get; }

    internal NativeSchemaProvider(NativeDecimalSchema schema, bool originalNodeData = false, string? expectedNodeFingerprint = null, string? calendarComparisonFingerprint = null)
    {
        this.schema = schema;
        this.originalNodeData = originalNodeData;
        this.expectedNodeFingerprint = expectedNodeFingerprint;
        this.calendarComparisonFingerprint = calendarComparisonFingerprint;
        if (calendarComparisonFingerprint is not null && originalNodeData) throw new ArgumentException("Calendar comparison and original-node modes are distinct.", nameof(calendarComparisonFingerprint));
        foreach (var declaration in schema.GlobalAttributeDeclarations) { Add(declaration); Add(declaration.Type); }
        foreach (var plan in schema.Roots)
        {
            Add(plan.Root); Add(plan.Root.Type);
            if (plan.Root.Type.ContentType is { } contentType) Add(contentType);
            RegisterChildren(plan);
        }
        foreach (var type in schema.NamedTypes) Add(type);
        DecimalType = Add(schema.DecimalType);
        if (schema.StringType is { } stringType) Add(stringType);
        if (schema.BooleanType is { } booleanType) Add(booleanType);
        if (schema.IntegerType is { } integerType) Add(integerType);
        if (schema.UntypedAtomicType is { } untypedAtomicType) Add(untypedAtomicType);
    }

    private void RegisterChildren(NativeDecimalSchema plan)
    {
        if (plan.AttributeExtension is { } extension) RegisterChildren(extension);
        if (plan.PositiveRecordPlan is { } positive) RegisterChildren(positive);
        if (plan.ZeroRecordPlan is { } zero) RegisterChildren(zero);
        foreach (var branch in plan.TemporalContentPlans)
        {
            Add(branch.Root.Type);
            if (branch.Root.Type.ContentType is { } content) Add(content);
            RegisterChildren(branch);
        }
        foreach (var branch in plan.ChapterAlternativePlans)
        {
            Add(branch.Root.Type);
            RegisterChildren(branch);
        }
        if (plan.InheritedComplexAlternativeType is { } alternativeType) Add(alternativeType);
        if (plan.GlobalBooleanAlternativePlan is { } alternativePlan) RegisterChildren(alternativePlan);
        if (plan.RequiredMessagePlan is { } message) RegisterChildren(message);
        foreach (var branch in plan.StringBranches) RegisterChildren(branch.Plan);
        foreach (var declaration in plan.Children.Concat(plan.AttributeUses))
        {
            var canonical = declaration.CanonicalDeclaration;
            var known = components.ContainsKey(canonical);
            components[declaration] = Add(canonical); Add(declaration.Type);
            if (declaration.Type.ContentType is { } contentType) Add(contentType);
            if (known) continue;
            if (declaration.Container is { } child)
            {
                if (!declaration.LocalTypeAlternatives.IsEmpty) Add(child.Root.Type);
                RegisterChildren(child);
            }
            foreach (var alternative in declaration.LocalTypeAlternatives)
            {
                if (alternative.Plan is null) continue;
                Add(alternative.Plan.Root.Type);
                RegisterChildren(alternative.Plan);
            }
        }
    }

    // Typed lookup of an existing owned native component; never registers or fabricates authority.
    internal Component TypeComponent(NativeType type) => components[type];

    private Component Add(object value)
    {
        if (components.TryGetValue(value, out var existing)) return existing;
        var component = new Component(this);
        components.Add(value, component);
        if (value is NativeType type)
        {
            if (type.ListItemType is { } item) Add(item);
            if (type.IsUnion) foreach (var member in type.UnionMembers) Add(member);
            if (type.ContentType is { } content) Add(content);
            if (type.DerivationBase is { } parent) Add(parent);
        }
        return component;
    }

    public ISchemaAuthority Authority => this;
    public SchemaLanguageVersion SchemaLanguage => SchemaLanguageVersion.Xsd11;
    public string AssessmentProfile => "schema-native-decimal-session-v1";

    public SchemaResult<ISchemaAssessmentAdvisor> Bind(IQuerySemanticEnvironment environment, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(environment);
        // Retain scalar default; original data mode requires the captured default-operation fingerprint.
        if (environment.GetType().Assembly != typeof(SchemaQuerySession).Assembly ||
            environment.HostLanguage != QueryHostLanguage.XPath || environment.HostVersion != "3.1" ||
            environment.XdmSpecificationRevision.AbsoluteUri != "https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/" ||
            environment.BehaviorProfile != (calendarComparisonFingerprint is not null ? "bosak-typed-calendar-comparison-v1" : originalNodeData ? "bosak-original-node-data-v1" : "bosak-typed-identity-v1") ||
            environment.DescriptorFormatVersion != (calendarComparisonFingerprint is not null ? "bosak-typed-calendar-comparison-descriptor-v1" : originalNodeData ? "bosak-original-node-data-descriptor-v1" : "bosak-public-typed-identity-descriptor-v1") ||
            string.IsNullOrEmpty(environment.StaticContextFingerprint) ||
            environment.StaticContext.Namespaces.Count != 0 ||
            originalNodeData && (expectedNodeFingerprint is null || environment.StaticContextFingerprint != expectedNodeFingerprint) ||
            calendarComparisonFingerprint is not null && calendarComparisonFingerprint != environment.StaticContextFingerprint)
            return NativeCoreResult<ISchemaAssessmentAdvisor>.Unsupported("BSK-NATIVE-ENVIRONMENT");
        return NativeCoreResult<ISchemaAssessmentAdvisor>.Supported(new Advisor(this, environment));
    }

    public bool Owns(ISchemaComponentHandle handle) => handle is Component component && ReferenceEquals(component.Provider, this) && components.ContainsValue(component);
    public SchemaResult<ISchemaComponentHandle> ResolveType(SchemaExpandedName name, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ValidateName(name);
        if (name.NamespaceUri == "http://www.w3.org/2001/XMLSchema" && name.LocalName == "decimal")
            return NativeCoreResult<ISchemaComponentHandle>.Supported(DecimalType);
        if (name.NamespaceUri == "http://www.w3.org/2001/XMLSchema" && name.LocalName == "string" && schema.StringType is { } stringType)
            return NativeCoreResult<ISchemaComponentHandle>.Supported(components[stringType]);
        if (name.NamespaceUri == "http://www.w3.org/2001/XMLSchema" && name.LocalName == "boolean" && schema.BooleanType is { } booleanType)
            return NativeCoreResult<ISchemaComponentHandle>.Supported(components[booleanType]);
        if (name.NamespaceUri == "http://www.w3.org/2001/XMLSchema" && name.LocalName == "integer" && schema.IntegerType is { } integerType)
            return NativeCoreResult<ISchemaComponentHandle>.Supported(components[integerType]);
        if (name.NamespaceUri == "http://www.w3.org/2001/XMLSchema" && name.LocalName == "untypedAtomic" && schema.UntypedAtomicType is { } untypedAtomicType)
            return NativeCoreResult<ISchemaComponentHandle>.Supported(components[untypedAtomicType]);
        var type = schema.NamedTypes.FirstOrDefault(t => t.Name == name.LocalName && t.NamespaceUri == name.NamespaceUri);
        return type is not null ? NativeCoreResult<ISchemaComponentHandle>.Supported(components[type])
            : NativeCoreResult<ISchemaComponentHandle>.Unsupported("BSK-NATIVE-TYPE");
    }
    public SchemaResult<ISchemaComponentHandle> ResolveElementDeclaration(SchemaExpandedName name, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ValidateName(name);
        var root = schema.Roots.FirstOrDefault(p => p.Root.NamespaceUri == name.NamespaceUri && p.Root.Name == name.LocalName);
        return root is not null ? NativeCoreResult<ISchemaComponentHandle>.Supported(components[root.Root])
            : NativeCoreResult<ISchemaComponentHandle>.NotFound();
    }
    public SchemaResult<ISchemaComponentHandle> ResolveAttributeDeclaration(SchemaExpandedName name, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ValidateName(name);
        if (schema.GlobalAttributeDeclarations.IsEmpty) return NativeCoreResult<ISchemaComponentHandle>.Unsupported("BSK-NATIVE-ATTRIBUTES");
        var declaration = schema.GlobalAttributeDeclarations.FirstOrDefault(d => d.NamespaceUri == name.NamespaceUri && d.Name == name.LocalName);
        return declaration is not null ? NativeCoreResult<ISchemaComponentHandle>.Supported(components[declaration])
            : NativeCoreResult<ISchemaComponentHandle>.NotFound();
    }
    public SchemaResult<bool> IsSameComponent(ISchemaComponentHandle left, ISchemaComponentHandle right, CancellationToken cancellationToken)
    {
        Validate(left, cancellationToken);
        Validate(right, cancellationToken);
        return NativeCoreResult<bool>.Supported(ReferenceEquals(left, right));
    }
    public SchemaResult<bool> IsDerivedFrom(ISchemaComponentHandle derived, ISchemaComponentHandle baseType, CancellationToken cancellationToken)
    {
        Validate(derived, cancellationToken); Validate(baseType, cancellationToken);
        var selected = components.FirstOrDefault(pair => ReferenceEquals(pair.Value, derived)).Key as NativeType;
        var required = components.FirstOrDefault(pair => ReferenceEquals(pair.Value, baseType)).Key as NativeType;
        if (selected?.CalendarKind is null || required?.CalendarKind is null)
            return NativeCoreResult<bool>.Unsupported("BSK-NATIVE-DERIVATION");
        var visited = new HashSet<NativeType>(ReferenceEqualityComparer.Instance);
        for (NativeType? current = selected; current is not null && visited.Add(current); current = current.DerivationBase)
            if (ReferenceEquals(current, required)) return NativeCoreResult<bool>.Supported(true);
        return NativeCoreResult<bool>.Supported(false);
    }
    public SchemaResult<bool> IsAffiliatedWith(ISchemaComponentHandle member, ISchemaComponentHandle head, CancellationToken cancellationToken)
    {
        Validate(member, cancellationToken); Validate(head, cancellationToken);
        return NativeCoreResult<bool>.Unsupported("BSK-NATIVE-AFFILIATION");
    }
    public SchemaResult<ImmutableArray<ISchemaComponentHandle>> GetComponentClosure(ISchemaComponentHandle component, CancellationToken cancellationToken)
    {
        Validate(component, cancellationToken);
        return NativeCoreResult<ImmutableArray<ISchemaComponentHandle>>.Unsupported("BSK-NATIVE-CLOSURE");
    }
    private void Validate(ISchemaComponentHandle component, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Owns(component)) throw new ArgumentException("Foreign or unissued component.", nameof(component));
    }
    private static void ValidateName(SchemaExpandedName name)
    {
        if (name.NamespaceUri is null || string.IsNullOrEmpty(name.LocalName))
            throw new ArgumentException("Lookup names require a namespace string and nonempty local name.", nameof(name));
    }

    internal sealed class Component(NativeSchemaProvider provider) : ISchemaComponentHandle
    {
        internal NativeSchemaProvider Provider => provider;
        public ISchemaAuthority Authority => provider;
    }

    internal sealed class Advisor(NativeSchemaProvider provider, IQuerySemanticEnvironment environment) : ISchemaAssessmentAdvisor
    {
        public ISchemaAssessor Assessor => provider;
        public IQuerySemanticEnvironment QueryEnvironment => environment;
        public void ThrowIfUnavailable(CancellationToken cancellationToken) => cancellationToken.ThrowIfCancellationRequested();
        public bool OwnsAssessment(ISchemaAssessmentOrigin origin) =>
            origin is Origin issued && ReferenceEquals(issued.Advisor, this) && issued.Input.IsIssued(issued);
        public bool OwnsNodeFacts(ISchemaNodeFacts facts) => facts is Facts issued && OwnsAssessment(issued.Origin) && issued.Input.OwnsFacts(issued);
        public bool OwnsNode(IXdmNode node, ISchemaNodeFacts facts, ISchemaAssessmentInput input, ISchemaAssessmentOrigin origin) =>
            facts is Facts issued && OwnsNodeFacts(facts) && OwnsAssessment(origin) && ReferenceEquals(issued.Origin, origin) &&
            ReferenceEquals(issued.Node, node) && ReferenceEquals(issued.Input, input);
        public bool OwnsTypedValue(ISchemaTypedValue value, ISchemaAssessmentInput input, ISchemaAssessmentOrigin? originalAssessment) =>
            value is IssuedValue issued && OwnsAssessment(issued.Origin) &&
            ReferenceEquals(issued.Input, input) && ReferenceEquals(issued.Origin, originalAssessment);

        public ISchemaAssessmentResult Assess(SchemaAssessmentRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(request);
            if (request.Limits is { } limits && (limits.MaxDiagnostics <= 0 || limits.MaxDiagnosticCharacters <= 0))
                throw new ArgumentException("Diagnostic limits must be positive.", nameof(request));
            // Check concrete host issuance before any foreign input getters.
            if (request.Input is not NativeSchemaInput input)
                return Assessment.Failure(SchemaAssessmentStatus.Unsupported, "BSK-NATIVE-INPUT", "Foreign capture is unsupported.", request.Limits);
            using var lease = input.Enter(cancellationToken);
            if (request.Episode is null) throw new ArgumentException("An assessment episode is required.", nameof(request));
            var date = request.Episode.CurrentDateTime;
            var timezone = request.Episode.ImplicitTimezoneOffsetMinutes;
            if (timezone is < -840 or > 840) throw new ArgumentException("Invalid implicit timezone.", nameof(request));
            if (request.RequestedType is not null) provider.Validate(request.RequestedType, cancellationToken);
            if (request.GoverningDeclaration is not null) provider.Validate(request.GoverningDeclaration, cancellationToken);
            if (request.Mode != SchemaAssessmentMode.Strict || request.RequestedType is not null ||
                request.GoverningDeclaration is not null && !provider.schema.Roots.Any(p => ReferenceEquals(request.GoverningDeclaration, provider.components[p.Root])))
                return Assessment.Failure(SchemaAssessmentStatus.Unsupported, "BSK-NATIVE-MODE", "Only strict root assessment is supported.", request.Limits);
            if (input.IsAssessed)
                return Assessment.Failure(SchemaAssessmentStatus.Unsupported, "BSK-NATIVE-REASSESSMENT", "Original assessment cannot be replaced.", request.Limits);
            var result = provider.schema.Assess(input.Xml, cancellationToken, timezone, date);
            if (result.Outcome != NativeOutcome.Valid)
                return Assessment.Failure(result.Outcome == NativeOutcome.Invalid ? SchemaAssessmentStatus.Invalid : SchemaAssessmentStatus.Unsupported,
                    "BSK-NATIVE-" + result.Outcome.ToString().ToUpperInvariant(), result.Diagnostic!, request.Limits, result.UnsupportedReason);
            if (request.GoverningDeclaration is not null &&
                !ReferenceEquals(request.GoverningDeclaration, provider.components[result.Value!.Elements[0].Declaration!]))
                return Assessment.Failure(SchemaAssessmentStatus.Unsupported, "BSK-NATIVE-MODE", "Governing declaration does not match root.", request.Limits);
            var origin = new Origin(this, input, date, timezone);
            var states = result.Value!.Elements;
            var facts = states.Select((state, index) => new Facts(input, input.ElementNodes[index], origin,
                provider.TypeComponent(state.GoverningType), state.Declaration is { } declaration ? provider.components[declaration] : null, state,
                provider.TypeComponent(state.GoverningType.MixedContent ? provider.schema.UntypedAtomicType! : state.GoverningType.ContentType ?? state.GoverningType))).ToImmutableArray();
            cancellationToken.ThrowIfCancellationRequested();
            var attributeFacts = result.Value.Attributes.Select(state => new Facts(input, state.SchemaSpecifiedLexicalForm is { } lexical && state.IsSchemaSpecified
                    ? input.CreateSchemaSpecifiedAttribute(state.ExpandedName, lexical)
                    : input.ElementAttributeNode(state.OwnerElementIndex, state.OwnerElementPath, states[state.OwnerElementIndex].ExpandedName, state.ExpandedName), origin,
                provider.TypeComponent(state.GoverningType), state.Declaration is { } declaration ? provider.components[declaration] : null, state,
                provider.TypeComponent(state.GoverningType.MixedContent ? provider.schema.UntypedAtomicType! : state.GoverningType.ContentType ?? state.GoverningType))).ToImmutableArray();
            cancellationToken.ThrowIfCancellationRequested();
            if (!input.Publish(origin, facts.AddRange(attributeFacts)))
                return Assessment.Failure(SchemaAssessmentStatus.Unsupported, "BSK-NATIVE-REASSESSMENT", "Original assessment cannot be replaced.", request.Limits);
            return new Assessment(input, origin, facts, attributeFacts);
        }

        public SchemaResult<ISchemaTypedValue> ConstructSimpleValue(XdmValue input, ISchemaComponentHandle targetType,
            ISchemaAssessmentEpisode episode, CancellationToken cancellationToken)
        {
            provider.Validate(targetType, cancellationToken);
            return NativeCoreResult<ISchemaTypedValue>.Unsupported("BSK-NATIVE-CONSTRUCTION");
        }
    }

    internal sealed class Origin(Advisor advisor, NativeSchemaInput input, DateTimeOffset date, int timezone) : ISchemaAssessmentOrigin
    {
        internal Advisor Advisor => advisor;
        internal NativeSchemaInput Input => input;
        internal DateTimeOffset Date { get; } = date;
        internal int Timezone { get; } = timezone;
        public ISchemaSourceBinding Source => input.Source;
    }

    internal sealed class Facts : ISchemaNodeFacts
    {
        private readonly ISchemaComponentHandle type;
        private readonly ISchemaComponentHandle? declaration;
        private readonly Origin origin;
        private readonly NativeElementState state;
        private readonly IssuedValue? value;
        internal Facts(NativeSchemaInput input, NativeSessionNode node, Origin origin, Component type, Component? declaration, NativeElementState state, Component? actualType = null)
        {
            Input = input; Node = node; this.origin = origin; this.type = type; this.declaration = declaration; this.state = state;
            if (state.ActualAtomicType is { } selected) actualType = type.Provider.TypeComponent(selected);
            if (state.IsNilled || state.GoverningType.EmptyContent) value = new IssuedValue(input, origin, type, [], (state.GoverningType.ContentType ?? state.GoverningType).ListItemType is not null);
            else if (state.IsListValue) value = new IssuedValue(input, origin, type,
                state.Items.Select(item => (PlainAtomic(item), type.Provider.TypeComponent(item.ActualAtomicType ?? item.GoverningType))).ToImmutableArray(), true);
            else if (state.GregorianValue is { } gregorian) value = new IssuedValue(input, origin, type, gregorian.ToXdm(), actualType);
            else if (state.DurationValue is { } duration) value = new IssuedValue(input, origin, type, duration.ToXdm(), actualType);
            else if (state.FloatingValue is { } floating) value = new IssuedValue(input, origin, type, floating.ToXdm(), actualType);
            else if (state.UriValue is { } uri) value = new IssuedValue(input, origin, type, XdmValue.FromString(uri, "anyURI"), actualType);
            else if (state.TypedValue is { } scalar) value = new IssuedValue(input, origin, type, XdmValue.FromDecimal(scalar), actualType);
            else if (state.StringValue is { } text) value = new IssuedValue(input, origin, type, state.GoverningType.MixedContent ||
                state.ActualAtomicType is { Name: "untypedAtomic", NamespaceUri: "http://www.w3.org/2001/XMLSchema" } ||
                state.Declaration is null && (state.GoverningType.IsAnyType || state.ActualAtomicType is not null)
                ? XdmValue.FromString(text, "untypedAtomic") : XdmValue.FromString(text), actualType);
            else if (state.BooleanValue is { } logical) value = new IssuedValue(input, origin, type, XdmValue.FromBoolean(logical), actualType);
            else if (state.InterchangeValue is { } interchange) value = new IssuedValue(input, origin, type,
                interchange.HasExpandedName ? XdmValue.FromQName(interchange.Name, NativeDecimalSchema.InterchangeName(interchange.Kind)) : XdmValue.FromString(interchange.Canonical, NativeDecimalSchema.InterchangeName(interchange.Kind)), actualType);
            else if (state.CalendarValue is { } calendar) value = new IssuedValue(input, origin, type, XdmValue.FromExactCalendar(calendar), actualType);
            else if (state.DateValue is { } date) value = new IssuedValue(input, origin, type, XdmValue.FromDate(date, date.HasTimezone), actualType);
            else if (state.IntegerValue is { } integer) value = new IssuedValue(input, origin, type, XdmValue.FromInteger(integer), actualType);
        }


        internal bool IsListValue { get { Input.Check(); return value?.IsList ?? false; } }
        internal NativeSchemaInput Input { get; }
        internal NativeSessionNode Node { get; }
        internal string? NormalizedStringValue { get { Input.Check(); return state.NormalizedStringValue; } }
        internal string? SchemaSpecifiedText { get { Input.Check(); return state.IsSchemaSpecified ? state.SchemaSpecifiedLexicalForm ?? state.StringValue : null; } }
        internal int OwnerElementIndex { get { Input.Check(); return state.OwnerElementIndex; } }
        internal ImmutableArray<int> OwnerElementPath { get { Input.Check(); return state.OwnerElementPath; } }
        internal NativeDeclaration NativeDeclaration { get { Input.Check(); return state.Declaration?.CanonicalDeclaration ?? throw new NotSupportedException("No governing declaration."); } }
        internal NativeType NativeType { get { Input.Check(); return state.GoverningType; } }
        public ISchemaComponentHandle Type { get { Input.Check(); return type; } }
        internal NativeDeclaration? GoverningDeclaration { get { Input.Check(); return state.Declaration?.CanonicalDeclaration; } }
        internal System.Xml.Linq.XName ExpandedName { get { Input.Check(); return state.ExpandedName; } }
        public ISchemaComponentHandle? Declaration { get { Input.Check(); return declaration; } }
        public ISchemaAssessmentOrigin Origin => origin;
        public bool HasNoTypedValue { get { Input.Check(); return state.GoverningType.HasNoTypedValue; } }
        public bool IsNilled { get { Input.Check(); return state.IsNilled; } }
        public SchemaResult<ISchemaTypedValue> ReadTypedValue(CancellationToken cancellationToken)
        {
            Input.Check(cancellationToken);
            return value is null ? NativeCoreResult<ISchemaTypedValue>.Unsupported("FOTY0012")
                : NativeCoreResult<ISchemaTypedValue>.Supported(value);
        }
    }

    private static XdmValue PlainAtomic(NativeElementState state)
    {
        if (state.GregorianValue is { } gregorian) return gregorian.ToXdm();
        if (state.DurationValue is { } duration) return duration.ToXdm();
        if (state.FloatingValue is { } floating) return floating.ToXdm();
        if (state.UriValue is { } uri) return XdmValue.FromString(uri, "anyURI");
        if (state.TypedValue is { } number) return XdmValue.FromDecimal(number);
        if (state.IntegerValue is { } integer) return XdmValue.FromInteger(integer);
        if (state.StringValue is { } text) return XdmValue.FromString(text);
        if (state.BooleanValue is { } logical) return XdmValue.FromBoolean(logical);
        if (state.CalendarValue is { } calendar) return XdmValue.FromExactCalendar(calendar);
        if (state.DateValue is { } date) return XdmValue.FromDate(date,date.HasTimezone);
        if (state.InterchangeValue is { } interchange) return interchange.HasExpandedName ?
            XdmValue.FromQName(interchange.Name, NativeDecimalSchema.InterchangeName(interchange.Kind)) : XdmValue.FromString(interchange.Canonical,NativeDecimalSchema.InterchangeName(interchange.Kind));
        throw new InvalidOperationException("An admitted list item must be atomic.");
    }

    private sealed class IssuedValue : ISchemaTypedValue
    {
        private readonly NativeSchemaInput input;
        private readonly Origin origin;
        private readonly Component type;
        private readonly ImmutableArray<(XdmValue Value, Component ActualType)> items;
        private readonly bool list;
        internal IssuedValue(NativeSchemaInput input, Origin origin, Component type, XdmValue scalar, Component? actualType = null, bool empty = false)
            : this(input, origin, type, empty ? [] : [(scalar, actualType ?? type)], false) { }
        internal IssuedValue(NativeSchemaInput input, Origin origin, Component type, ImmutableArray<(XdmValue Value, Component ActualType)> items, bool list)
        { this.input=input;this.origin=origin;this.type=type;this.items=items;this.list=list; }
        internal NativeSchemaInput Input => input;
        internal Origin Origin => origin;
        public ISchemaComponentHandle GoverningType { get { input.Check(); return type; } }
        public bool IsList { get { input.Check(); return list; } }
        public IEnumerable<SchemaAtomicItem> AtomicItems { get { input.Check(); return Enumerate(); } }
        private IEnumerable<SchemaAtomicItem> Enumerate()
        {
            input.Check();
            foreach(var item in items) { input.Check();yield return Cell(item); }
        }
        private SchemaAtomicItem Cell((XdmValue Value,Component ActualType) item) => new(item.Value,new Provenance(input,origin,type,item.ActualType));
        public bool TryGetSingleAtomic(out SchemaAtomicItem item)
        {
            input.Check();
            if(list || items.Length!=1) { item=default;return false; }
            item=Cell(items[0]);return true;
        }
    }

    private sealed class Provenance(NativeSchemaInput input, Origin origin, Component type, Component actualType) : ISchemaAtomicProvenance
    {
        public ISchemaComponentHandle DeclaredType { get { input.Check(); return type; } }
        public ISchemaComponentHandle ActualType { get { input.Check(); return actualType; } }
        public ISchemaAssessmentOrigin OriginalAssessment { get { input.Check(); return origin; } }
    }

    internal sealed class Assessment : ISchemaAssessmentResult, ISchemaAssessmentEvidence
    {
        private readonly NativeSchemaInput? input;
        private readonly Origin? origin;
        internal Assessment(NativeSchemaInput input, Origin origin, ImmutableArray<Facts> facts, ImmutableArray<Facts> attributeFacts = default)
        {
            this.input = input; this.origin = origin; ElementFacts = facts;
            var allAttributes = attributeFacts.IsDefault ? [] : attributeFacts;
            AttributeFacts = allAttributes.Where(f => f.OwnerElementPath.IsEmpty).ToImmutableArray();
            DescendantAttributeFacts = allAttributes.Where(f => !f.OwnerElementPath.IsEmpty).ToImmutableArray();
            ScalarFacts = facts.Skip(1).Where(f => !f.HasNoTypedValue && !f.NativeType.EmptyContent).ToImmutableArray();
            Facts = facts.AddRange(allAttributes); Status = SchemaAssessmentStatus.Valid;
        }
        private Assessment(SchemaAssessmentStatus status, ImmutableArray<SchemaAssessmentDiagnostic> diagnostics, bool truncated,
            NativeDecimalUnsupportedReason reason)
        {
            Status = status; Diagnostics = diagnostics; DiagnosticsTruncated = truncated; UnsupportedReason = reason;
        }
        internal NativeDecimalUnsupportedReason UnsupportedReason { get; }
        internal ImmutableArray<Facts> Facts { get; } = [];
        internal ImmutableArray<Facts> ElementFacts { get; } = [];
        internal ImmutableArray<Facts> ScalarFacts { get; } = [];
        internal ImmutableArray<Facts> AttributeFacts { get; } = [];
        internal ImmutableArray<Facts> DescendantAttributeFacts { get; } = [];
        public SchemaAssessmentStatus Status { get; }
        public ISchemaAssessmentEvidence? Evidence => origin is null ? null : this;
        public IXdmNode? ValidatedRoot { get { input?.Check(); return input?.Root; } }
        public ImmutableArray<SchemaAssessmentDiagnostic> Diagnostics { get; } = [];
        public bool DiagnosticsTruncated { get; }
        public ISchemaAssessmentOrigin Origin => origin ?? throw new InvalidOperationException("No original evidence.");
        public bool IsComplete => Status == SchemaAssessmentStatus.Valid;
        internal static Assessment Failure(SchemaAssessmentStatus status, string code, string message, SchemaAssessmentLimits? limits,
            NativeDecimalUnsupportedReason reason = NativeDecimalUnsupportedReason.Unspecified)
        {
            var budget = 256L;
            if (limits is not null)
            {
                if (limits.MaxDiagnostics <= 0 || limits.MaxDiagnosticCharacters <= 0) throw new ArgumentException("Diagnostic limits must be positive.", nameof(limits));
                budget = Math.Min(budget, limits.MaxDiagnosticCharacters);
            }
            if (budget < code.Length) return new Assessment(status, [], true, reason);
            var length = (int)Math.Min(message.Length, budget - code.Length);
            return new Assessment(status, [new SchemaAssessmentDiagnostic(code, message[..length], null)], length < message.Length, reason);
        }
    }
}

internal sealed class NativeCoreResult<T> : SchemaResult<T>
{
    private readonly T value;
    private NativeCoreResult(SchemaResultKind kind, T value, string? code) { Kind = kind; this.value = value; DiagnosticCode = code; }
    public override SchemaResultKind Kind { get; }
    public override T Value => Kind == SchemaResultKind.Supported ? value : throw new InvalidOperationException("Only Supported has a value.");
    public override string? DiagnosticCode { get; }
    internal static NativeCoreResult<T> Supported(T value) => new(SchemaResultKind.Supported, value, null);
    internal static NativeCoreResult<T> Unsupported(string code) => new(SchemaResultKind.Unsupported, default!, code);
    internal static NativeCoreResult<T> NotFound() => new(SchemaResultKind.NotFound, default!, null);
}
