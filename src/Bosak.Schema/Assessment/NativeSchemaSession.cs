// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 19 November 2026
// PURPOSE              : Owns bounded scalar schema sessions with root attributes and decimal simple content.
// SPECIAL NOTES        : Bounded opt-in scalar profile; existing decimal facade remains unchanged.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 19-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 19-11-2026     | Add bounded opt-in Boolean values while preserving decimal and string contracts             |
//                      | Charles Korthout | 0.3   | 19-11-2026     | Document bounded exact integer leaf support                                                |
//                      | Charles Korthout | 0.4   | 19-11-2026     | Document the adopted opt-in local root attribute profile                                  |
//                      | Charles Korthout | 0.5   | 20-11-2026     | Document opt-in decimal simple-content root assessment                                   |
//                      | Charles Korthout | 0.6   | 20-11-2026     | Document bounded nested element-only sequences with existing scalar reads                |
//                      | Charles Korthout | 0.7   | 20-11-2026     | Document nested container attributes and preserved root/scalar access semantics          |
//                      | Charles Korthout | 0.8   | 20-11-2026     | Document decimal simple content on root and nested scalar-bearing complex elements       |
//                      | Charles Korthout | 0.9   | 25-11-2026     | Add explicit closed-catalog include compilation overload |
//                      | Charles Korthout | 0.10   | 25-11-2026     | Compile closed foreign named simple-type libraries with actual namespace metadata |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.11  | 29-11-2026     | Carry original chameleon source coordinates.                                             |
//                      | Charles Korthout | 0.12  | 29-11-2026     | Prototype per-source catalog default-group context.                                      |
//                      | Charles Korthout | 0.13  | 29-11-2026     | Prototype bounded foreign default group imports.                                         |
//                      | Charles Korthout | 0.14  | 29-11-2026     | Prototype bounded imported empty complex types.                                          |
//                      | Charles Korthout | 0.15  | 29-11-2026     | Qualify local alternatives on an uncomposed catalog root.                                |
//                      | Charles Korthout | 0.16  | 29-11-2026     | Support local alternatives across one bounded catalog include.                           |
// ===========================================================================================================================================================

namespace Bosak.Schema;

/// <summary>Owns finite scalar documents with nested sequences, attributes and root or nested decimal simple content.</summary>
/// <remarks>String input only. Operations on one session must be sequential; overlapping operations throw
/// <see cref="NotSupportedException"/>. Disposal waits for admitted synchronous work. No callbacks, raw
/// provider authority, general query syntax or cross-universe handoff are exposed.</remarks>
public sealed class NativeSchemaSession : IDisposable
{
    private readonly NativeDecimalSessionCore core;
    private NativeSchemaSession(NativeDecimalSessionCore core) => this.core = core;

    /// <summary>Compiles bounded includes and foreign named simple types from a closed schema-text catalog.</summary>
    /// <param name="rootDocumentUri">Absolute fragment-free identifier of the root catalog document.</param>
    /// <param name="schemaDocuments">Closed schema texts keyed by absolute identifiers; no external resolution occurs.</param>
    /// <param name="options">Required immutable numerical and admission limits.</param>
    /// <param name="cancellationToken">Cancellation checked during catalog copying, assembly and compilation.</param>
    /// <returns>An owned session only for Valid; other outcomes publish no session.</returns>
    /// <exception cref="ArgumentNullException">An argument or catalog text is null.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public static NativeSchemaResult<NativeSchemaSession> Create(string rootDocumentUri,
        IReadOnlyDictionary<string,string> schemaDocuments, NativeSchemaSessionOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rootDocumentUri);
        ArgumentNullException.ThrowIfNull(schemaDocuments);
        ArgumentNullException.ThrowIfNull(options);
        var assembled = NativeDecimalSchema.AssembleCatalog(rootDocumentUri, schemaDocuments, cancellationToken);
        if (assembled.Outcome != NativeOutcome.Valid)
            return NativeSchemaResult<NativeSchemaSession>.Refused(assembled.Outcome, "SCHEMA", assembled.UnsupportedReason);
        var result = NativeDecimalSessionCore.CreateMixed(assembled.Value!.Text, options, cancellationToken, assembled.Value.SimpleTypeNamespaces, assembled.Value.ChameleonOrigins, assembled.Value.DefaultContexts, assembled.Value.ForeignGroups, assembled.Value.ForeignEmptyTypes, assembled.Value.SupportsLocalAlternatives);
        return result.Outcome == NativeOutcome.Valid
            ? NativeSchemaResult<NativeSchemaSession>.Success(new(result.Value!))
            : NativeSchemaResult<NativeSchemaSession>.Refused(result.Outcome, "SCHEMA", result.UnsupportedReason);
    }

    /// <summary>Compiles the finite scalar schema and opens an owned scalar session.</summary>
    /// <param name="schema">Complete XML schema text; the finite profile limits it to 32 KiB UTF-8.</param>
    /// <param name="options">Required immutable numerical and admission limits, with no implicit defaults.</param>
    /// <param name="cancellationToken">Cancellation checked before and during compilation.</param>
    /// <returns>An owned session only for Valid; otherwise one bounded stage diagnostic.</returns>
    /// <exception cref="ArgumentNullException">Schema or options is null.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public static NativeSchemaResult<NativeSchemaSession> Create(string schema, NativeSchemaSessionOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(schema);
        cancellationToken.ThrowIfCancellationRequested();
        var result = NativeDecimalSessionCore.CreateMixed(schema, options, cancellationToken);
        return result.Outcome == NativeOutcome.Valid
            ? NativeSchemaResult<NativeSchemaSession>.Success(new(result.Value!))
            : NativeSchemaResult<NativeSchemaSession>.Refused(result.Outcome, "SCHEMA", result.UnsupportedReason);
    }

    /// <summary>Completely assesses owned instance text before admitting a document.</summary>
    /// <param name="instance">Complete instance text, limited to 64 KiB UTF-8 by the finite profile.</param>
    /// <param name="context">Required explicit assessment date and timezone.</param>
    /// <param name="cancellationToken">Cancellation checked before and during assessment.</param>
    /// <returns>An owned document only for Valid; Invalid or Unsupported publishes no document.</returns>
    /// <exception cref="ArgumentNullException">Instance or context is null.</exception>
    /// <exception cref="ObjectDisposedException">The session is closed.</exception>
    /// <exception cref="NotSupportedException">Another operation is admitted on this session.</exception>
    /// <exception cref="InvalidOperationException">Admission capacity is exhausted or cleanup fails.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public NativeSchemaResult<NativeSchemaDocument> Assess(string instance, NativeSchemaAssessmentContext context,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(instance);
        var result = core.Assess(instance, context.CurrentDateTime, context.ImplicitTimezoneOffsetMinutes, cancellationToken);
        return result.Outcome == NativeOutcome.Valid
            ? NativeSchemaResult<NativeSchemaDocument>.Success(new(result.Value!))
            : NativeSchemaResult<NativeSchemaDocument>.Refused(result.Outcome, "INSTANCE", result.UnsupportedReason);
    }

    /// <summary>Revokes this session and all documents, then attempts every owned cleanup action once.</summary>
    /// <remarks>Waits for admitted synchronous work. Repeated disposal is harmless. If cleanup fails,
    /// access stays revoked; disposal does not retry or certify successful physical cleanup.</remarks>
    /// <exception cref="InvalidOperationException">One or more cleanup actions failed after all were attempted.</exception>
    public void Dispose() => core.Dispose();
}
