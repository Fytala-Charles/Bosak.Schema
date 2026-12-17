// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 15 November 2026
// PURPOSE              : Owns immutable XML capture and revocable host leases for native schema sessions.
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
//                      | Charles Korthout | 0.2   | 19-11-2026     | Carry bounded Unsupported reasons without changing refusal outcomes                       |
//                      | Charles Korthout | 0.3   | 19-11-2026     | Share explicit mixed scalar profile with preserved decimal compatibility                  |
//                      | Charles Korthout | 0.4   | 19-11-2026     | Keep actual root attribute wrappers in the original guarded capture                      |
//                      | Charles Korthout | 0.5   | 20-11-2026     | Resolve original attributes by checked captured owner index, path and expanded names     |
//                      | Charles Korthout | 0.6   | 07-12-2026     | Export schema-supplied text without changing the captured node tree.                     |
//                      | Charles Korthout | 0.7   | 07-12-2026     | Write schema-supplied text at the captured element position in detached export.          |
//                      | Charles Korthout | 0.8   | 07-12-2026     | Carry schema-supplied optional local fixed attributes on empty validation roots.         |
//                      | Charles Korthout | 0.9   | 08-12-2026     | Carry schema-supplied local union defaults on admitted simple-content children.          |
//                      | Charles Korthout | 0.10  | 17-12-2026     | Scan immutable facts without capturing predicates in ownership checks.                   |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Collections.Immutable;
using System.Xml.Linq;
using System.Xml;
using Bosak.XPath.Core.Schema;
using Bosak.XPath.Core.Xdm;
using Bosak.XPath.Providers.Xml;

namespace Bosak.Schema;

/// <summary>Owns immutable XML capture and revocable host leases for native schema sessions.</summary>
internal sealed class NativeSchemaInput : ISchemaAssessmentInput, IQueryOperationLifetime, IDisposable
{
    private readonly object gate = new();
    private readonly Dictionary<XObject, NativeSessionNode> nodes = new(ReferenceEqualityComparer.Instance);
    private readonly ISchemaSourceBinding source = new SourceBinding();
    private readonly ISchemaSnapshotBinding snapshot = new SnapshotBinding();
    private readonly string xml;
    private readonly XDocument document;
    private readonly NativeSessionNode root;
    private Publication? publication;
    private bool closed;
    private int leases;
    private TaskCompletionSource drained = Completed();

    private NativeSchemaInput(string xml, XDocument document)
    {
        this.xml = xml;
        this.document = document;
        root = Wrap(new XDocumentNode(document.Root!));
        ElementNodes = document.Root!.DescendantsAndSelf().Select(element => Wrap(new XDocumentNode(element))).ToImmutableArray();
    }

    internal static NativeResult<NativeSchemaInput> Capture(string xml, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(xml);
        cancellationToken.ThrowIfCancellationRequested();
        try { return NativeResult<NativeSchemaInput>.Valid(new NativeSchemaInput(xml, NativeDecimalSchema.Parse(xml, 65536, cancellationToken))); }
        catch (NativeProfileException ex) { return NativeResult<NativeSchemaInput>.Failure(ex.Outcome, ex.Message, ex.UnsupportedReason); }
    }

    internal void WriteRootTo(XmlWriter writer, CancellationToken cancellationToken)
    {
        Check(cancellationToken);
        var exportRoot = document.Root!;
        if (Volatile.Read(ref publication) is { } current &&
            current.Facts.Any(fact => fact.SchemaSpecifiedText is not null))
        {
            var suppliedText = current.Facts.Where(fact => fact.Node.NodeKind != XdmNodeKind.Attribute && fact.SchemaSpecifiedText is not null)
                .ToDictionary(fact => fact.Node, fact => fact.SchemaSpecifiedText!);
            exportRoot = new XElement(exportRoot);
            var suppliedAttributes = current.Facts
                .Where(fact => fact.Node.NodeKind == XdmNodeKind.Attribute && fact.SchemaSpecifiedText is not null)
                .ToLookup(fact => fact.OwnerElementIndex);
            var index = 0;
            foreach (var (element, original) in exportRoot.DescendantsAndSelf().Zip(ElementNodes))
            {
                cancellationToken.ThrowIfCancellationRequested();
                foreach (var fact in suppliedAttributes[index++])
                    element.Add(new XAttribute(fact.ExpandedName, fact.SchemaSpecifiedText!));
                if (suppliedText.TryGetValue(original, out var text))
                    element.Add(new XText(text));
            }
        }

        exportRoot.WriteTo(writer);
        cancellationToken.ThrowIfCancellationRequested();
    }

    internal string Xml { get { Check(); return xml; } }
    internal ImmutableArray<NativeSessionNode> ElementNodes { get; }
    internal bool IsAssessed => Volatile.Read(ref publication) is not null;
    internal int ActiveLeases { get { lock (gate) return leases; } }
    internal bool ResourcesReleased { get { lock (gate) return closed && leases == 0; } }
    public IXdmNode Root { get { Check(); return root; } }
    public ISchemaSourceBinding Source { get { Check(); return source; } }
    public ISchemaSnapshotBinding Snapshot { get { Check(); return snapshot; } }
    public bool OwnsNode(IXdmNode node)
    {
        lock (gate)
        {
            if (closed || node is not NativeSessionNode issued || !ReferenceEquals(issued.Input, this)) return false;
            if (nodes.ContainsValue(issued)) return true;
            if (publication is not { } current) return false;
            foreach (var fact in current.Facts)
                if (ReferenceEquals(fact.Node, issued)) return true;
            return false;
        }
    }
    public void ThrowIfUnavailable(CancellationToken cancellationToken) => Check(cancellationToken);
    internal void Check(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(Volatile.Read(ref closed), this);
    }

    internal NativeSessionNode Wrap(XDocumentNode raw)
    {
        Check();
        lock (gate)
        {
            var member = raw.UnderlyingObject switch
            {
                XDocument candidate => ReferenceEquals(candidate, document),
                XNode candidate => ReferenceEquals(candidate.Document, document),
                XAttribute candidate => ReferenceEquals(candidate.Parent?.Document, document),
                _ => false
            };
            if (!member) throw new NotSupportedException("Node is outside the captured tree.");
            if (nodes.TryGetValue(raw.UnderlyingObject, out var existing)) return existing;
            var node = new NativeSessionNode(this, raw);
            nodes.Add(raw.UnderlyingObject, node);
            return node;
        }
    }

    internal NativeSessionNode CreateSchemaSpecifiedAttribute(XName name, string lexical)
    {
        Check();
        return new NativeSessionNode(this, new XDocumentNode(new XAttribute(name, lexical)));
    }

    internal NativeSessionNode? FindSchemaSpecifiedAttribute(ImmutableArray<int> ownerPath, XName name)
    {
        Check();
        return Volatile.Read(ref publication)?.Facts.FirstOrDefault(fact =>
            fact.Node.NodeKind == XdmNodeKind.Attribute && fact.OwnerElementPath.AsSpan().SequenceEqual(ownerPath.AsSpan()) &&
            fact.ExpandedName == name && fact.SchemaSpecifiedText is not null)?.Node;
    }

    internal NativeSessionNode RootAttributeNode(XName name)
    {
        Check();
        return ElementAttributeNode(0, [], document.Root!.Name, name);
    }

    internal NativeSessionNode ElementAttributeNode(int ownerIndex, ImmutableArray<int> ownerPath, XName ownerName, XName attributeName)
    {
        Check();
        if (ownerIndex < 0 || ownerIndex >= ElementNodes.Length || ownerPath.IsDefault)
            throw new InvalidOperationException("Assessed attribute owner is outside the capture.");
        var owner = document.Root!;
        foreach (var segment in ownerPath)
        {
            if (segment < 0) throw new InvalidOperationException("Invalid assessed owner path.");
            owner = owner.Elements().ElementAtOrDefault(segment) ?? throw new InvalidOperationException("Assessed owner path is absent.");
        }
        if (owner.Name != ownerName || !ReferenceEquals(Wrap(new XDocumentNode(owner)), ElementNodes[ownerIndex]))
            throw new InvalidOperationException("Assessed owner does not match the original captured node.");
        var attribute = owner.Attribute(attributeName) ?? throw new InvalidOperationException("Assessed attribute is absent from the original owner.");
        return Wrap(new XDocumentNode(attribute));
    }

    internal bool Publish(NativeSchemaProvider.Origin origin, ImmutableArray<NativeSchemaProvider.Facts> facts)
    {
        lock (gate)
        {
            Check();
            if (publication is not null) return false;
            publication = new Publication(origin, facts);
            return true;
        }
    }
    internal bool IsIssued(NativeSchemaProvider.Origin origin) =>
        !Volatile.Read(ref closed) && ReferenceEquals(Volatile.Read(ref publication)?.Origin, origin);
    internal bool OwnsFacts(NativeSchemaProvider.Facts facts)
    {
        if (Volatile.Read(ref closed) || Volatile.Read(ref publication) is not { } current) return false;
        foreach (var issued in current.Facts)
            if (ReferenceEquals(issued, facts)) return true;
        return false;
    }
    internal NativeSchemaProvider.Facts? FactsFor(NativeSessionNode node)
    {
        Check();
        var current = Volatile.Read(ref publication);
        return current?.Facts.FirstOrDefault(facts => ReferenceEquals(facts.Node, node));
    }

    public IQueryOperationLease Enter(CancellationToken cancellationToken)
    {
        lock (gate)
        {
            Check(cancellationToken);
            if (leases++ == 0) drained = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            return new Lease(this);
        }
    }
    private void Leave()
    {
        lock (gate)
        {
            if (--leases == 0) drained.TrySetResult();
        }
    }
    internal Task DrainAsync(CancellationToken cancellationToken = default)
    {
        lock (gate) return drained.Task.WaitAsync(cancellationToken);
    }
    public void Dispose()
    {
        lock (gate) closed = true;
    }
    private static TaskCompletionSource Completed()
    {
        var result = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        result.SetResult();
        return result;
    }

    private sealed class Lease(NativeSchemaInput input) : IQueryOperationLease
    {
        private int disposed;
        public void ThrowIfUnavailable(CancellationToken cancellationToken)
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref disposed) != 0, this);
            input.Check(cancellationToken);
        }
        public void Dispose()
        {
            if (Interlocked.Exchange(ref disposed, 1) == 0) input.Leave();
        }
    }
    private sealed class SourceBinding : ISchemaSourceBinding;
    private sealed class SnapshotBinding : ISchemaSnapshotBinding;
    private sealed record Publication(NativeSchemaProvider.Origin Origin, ImmutableArray<NativeSchemaProvider.Facts> Facts);
}
