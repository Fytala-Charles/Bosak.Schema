// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 November 2026
// PURPOSE              : Reads detached scalar data from original assessed element and attribute nodes.
// SPECIAL NOTES        : Internal Core 1.81.2 adapter; finite profile only, no public native factory.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 25-11-2026     | Preserve simple nillability and actual typed-empty values |
//                      | Charles Korthout | 0.3   | 25-11-2026     | Add gated immutable item reads and refuse implicit list flattening |
//                      | Charles Korthout | 0.4   | 26-12-2026     | Support explicit four-step paths while retaining the default three-step limit.           |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Collections.Immutable;

namespace Bosak.Schema;

/// <summary>Reads detached scalar data from original assessed element and attribute nodes.</summary>
/// <remarks>Owned by its creating session. Paths count element children only; an empty path selects the root.
/// Operations must be sequential. Returned values and XML carry no transferable schema authority.</remarks>
public sealed class NativeSchemaNodeDataDocument : IDisposable
{
    private readonly NativeNodeDataCore.Document document;
    private NativeSchemaNodeDataDocument(NativeNodeDataCore.Document document) => this.document = document;
    internal static NativeSchemaNodeDataDocument Own(NativeNodeDataCore.Document document) => new(document);

    /// <summary>Reads the actual nilled flag of an assessed original element.</summary>
    /// <param name="elementPath">Zero-based element-child indexes, up to three by default or four with AllowFourStepPaths. Empty selects the root.</param>
    /// <param name="cancellationToken">Cancellation checked before and during the read.</param>
    /// <returns>True exactly when the original assessed element is nilled.</returns>
    /// <exception cref="ArgumentException">The path is default.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The path is outside admitted depth or original children.</exception>
    /// <exception cref="ObjectDisposedException">The document or its session is closed.</exception>
    /// <exception cref="NotSupportedException">Another operation is admitted or original facts are unavailable.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public bool IsNilled(ImmutableArray<int> elementPath, CancellationToken cancellationToken = default) => document.IsNilled(elementPath, cancellationToken);

    /// <summary>Atomizes one original element and returns its detached scalar typed value.</summary>
    /// <param name="elementPath">Zero-based element-child indexes, up to three by default or four with AllowFourStepPaths. Empty selects the root.</param>
    /// <param name="cancellationToken">Cancellation checked before and during the read.</param>
    /// <returns>One detached atomic value or Empty; lists require explicit item reads.</returns>
    /// <exception cref="ArgumentException">The path is default.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The path is too deep, negative or absent.</exception>
    /// <exception cref="ObjectDisposedException">This document or its session is closed.</exception>
    /// <exception cref="NotSupportedException">Overlap, query capacity, cache capacity or no typed value (FOTY0012).</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public NativeScalarValue ReadElement(ImmutableArray<int> elementPath, CancellationToken cancellationToken = default) =>
        document.ReadElement(elementPath, cancellationToken);

    /// <summary>Atomizes a present original attribute selected by owner path and expanded name.</summary>
    /// <param name="ownerElementPath">Zero-based element-child indexes, up to three by default or four with AllowFourStepPaths. Empty selects the root.</param>
    /// <param name="namespaceUri">Exact namespace URI; empty selects no namespace.</param>
    /// <param name="localName">Exact XML NCName.</param>
    /// <param name="cancellationToken">Cancellation checked before and during the read.</param>
    /// <returns>One detached atomic value or Empty; lists require explicit item reads.</returns>
    /// <exception cref="ArgumentNullException">Namespace URI or local name is null.</exception>
    /// <exception cref="ArgumentException">Default path, invalid NCName or missing attribute.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The owner path is too deep, negative or absent.</exception>
    /// <exception cref="ObjectDisposedException">This document or its session is closed.</exception>
    /// <exception cref="NotSupportedException">Overlap, query/cache capacity or an unassessed attribute.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public NativeScalarValue ReadAttribute(ImmutableArray<int> ownerElementPath, string namespaceUri, string localName,
        CancellationToken cancellationToken = default) => document.ReadAttribute(ownerElementPath, namespaceUri, localName, cancellationToken);

    /// <summary>Reads immutable ordered typed items through original assessed node facts.</summary>
    /// <param name="elementPath">Zero-based element-child indexes, up to three by default or four with AllowFourStepPaths. Empty selects the root.</param>
    /// <param name="cancellationToken">Cancellation checked before and during materialization.</param>
    /// <returns>Detached immutable typed items, empty for nil or an empty list.</returns>
    /// <exception cref="ArgumentException">A path or attribute name is invalid or absent.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The path is outside the original admitted tree.</exception>
    /// <exception cref="ObjectDisposedException">The owner is closed.</exception>
    /// <exception cref="NotSupportedException">No typed value, overlap or explicit query limits prevent the read.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public ImmutableArray<NativeScalarValue> ReadElementItems(ImmutableArray<int> elementPath, CancellationToken cancellationToken = default) => document.ReadElementItems(elementPath, cancellationToken);

    /// <summary>Reads immutable ordered typed items through original assessed node facts.</summary>
    /// <param name="ownerElementPath">Zero-based element-child indexes, up to three by default or four with AllowFourStepPaths. Empty selects the root.</param>
    /// <param name="namespaceUri">Exact attribute namespace URI.</param>
    /// <param name="localName">Exact attribute local NCName.</param>
    /// <param name="cancellationToken">Cancellation checked before and during materialization.</param>
    /// <returns>Detached immutable typed items, empty for nil or an empty list.</returns>
    /// <exception cref="ArgumentException">A path or attribute name is invalid or absent.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The path is outside the original admitted tree.</exception>
    /// <exception cref="ObjectDisposedException">The owner is closed.</exception>
    /// <exception cref="NotSupportedException">No typed value, overlap or explicit query limits prevent the read.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public ImmutableArray<NativeScalarValue> ReadAttributeItems(ImmutableArray<int> ownerElementPath, string namespaceUri, string localName, CancellationToken cancellationToken = default) => document.ReadAttributeItems(ownerElementPath, namespaceUri, localName, cancellationToken);

    /// <summary>Exports bounded parsed lexical XML without PSVI or transferable authority.</summary>
    /// <param name="cancellationToken">Cancellation checked before and during serialization.</param>
    /// <returns>Detached XML, without a byte-preservation or canonicalization guarantee.</returns>
    /// <exception cref="ObjectDisposedException">This document or its session is closed.</exception>
    /// <exception cref="NotSupportedException">Another operation is admitted or export capacity is exceeded.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is requested.</exception>
    public string ExportXml(CancellationToken cancellationToken = default) => document.ExportXml(cancellationToken);

    /// <summary>Revokes this document, waits for admitted work and attempts each owned cleanup once.</summary>
    /// <remarks>Repeated disposal is harmless; the parent session remains usable.</remarks>
    /// <exception cref="InvalidOperationException">Cleanup failed after all actions were attempted.</exception>
    public void Dispose() => document.Dispose();
}
