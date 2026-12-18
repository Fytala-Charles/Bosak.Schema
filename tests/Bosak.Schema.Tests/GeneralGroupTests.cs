// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Qualifies optional local attributes in groups independently of mixed inheritance.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 17-12-2026     | Compare unused declarations against empty and simple owners.                             |
//                      | Charles Korthout | 0.3   | 17-12-2026     | Preserve the simple owner refusal observed without any group.                            |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks group uses, original facts and both public sessions.</summary>
public sealed class GeneralGroupTests
{
    private const string Group = "<xs:attributeGroup name='G'><xs:attribute name='a'/></xs:attributeGroup>";
    private const string Use = "<xs:attributeGroup ref='G'/>";
    private const string Second = "<xs:attributeGroup name='H'><xs:attribute name='b'/></xs:attributeGroup>";
    private const string RefH = "<xs:attributeGroup ref='H'/>";
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 1, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);

    private static string Schema(string groups = Group, string uses = Use, string settings = "") =>
        $"<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' {settings}>{groups}" +
        $"<xs:element name='root'><xs:complexType>{uses}</xs:complexType></xs:element></xs:schema>";

    private static void Check(string schema, string xml, NativeSchemaOutcome expected, params string[] names)
    {
        using var scalar = NativeSchemaSession.Create(schema, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(schema, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        var sr = scalar.Assess(xml, Context);
        var nr = node.Assess(xml, Context);
        using var a = sr.Value;
        using var b = nr.Value;
        Assert.Equal(expected, sr.Outcome);
        Assert.Equal(expected, nr.Outcome);
        if (expected != NativeSchemaOutcome.Valid)
        {
            Assert.Null(a);
            Assert.Null(b);
            return;
        }
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(names.Length, a.AttributeCount);
        using var core = NativeDecimalSessionCore.CreateMixed(schema, Options).Value!;
        using var doc = core.Assess(xml, DateTimeOffset.UnixEpoch, 0).Value!;
        var facts = doc.Assessment.AttributeFacts;
        Assert.Equal(names.Length, facts.Length);
        var original = System.Xml.Linq.XElement.Parse(xml);
        for (int i = 0; i < names.Length; i++)
        {
            var name = names[i];
            var text = original.Attribute(name)!.Value;
            var attr = a.ReadAttribute(i);
            Assert.Equal(name, attr.LocalName);
            Assert.Empty(attr.NamespaceUri);
            Assert.Equal(text, attr.Value.StringValue);
            Assert.Equal(text, b.ReadAttribute([], "", name).StringValue);
            var f = facts.Single(item => item.ExpandedName == name);
            Assert.NotNull(f.Declaration);
            Assert.Same(f.NativeDeclaration, f.NativeDeclaration.CanonicalDeclaration);
            Assert.Same(f.NativeDeclaration.Type, f.NativeType);
            Assert.Equal("anySimpleType", f.NativeType.Name);
            Assert.Equal("http://www.w3.org/2001/XMLSchema", f.NativeType.NamespaceUri);
            var atom = f.ReadTypedValue(default).Value.AtomicItems.Single();
            Assert.Same(f.Type, atom.TypeEvidence.DeclaredType);
            Assert.Same(f.Origin, atom.TypeEvidence.OriginalAssessment);
            Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
            Assert.Equal(text, atom.Value.StringValue);
        }
    }

    /// <summary>Check absent attributes, use order and reuse of the same declaration.</summary>
    [Fact]
    public void Reuse()
    {
        Check(Schema(), "<root/>", NativeSchemaOutcome.Valid);
        Check(Schema(uses: Use + Use), "<root a='  kept  '/>", NativeSchemaOutcome.Valid, "a");
        Check(Schema(Group + Second, Use + RefH), "<root b='' a='one'/>", NativeSchemaOutcome.Valid, "a", "b");
        Check(Schema(Group + Second, Use + RefH), "<root b='two'/>", NativeSchemaOutcome.Valid, "b");
    }

    /// <summary>Ensure unused definitions never place attributes on unrelated owners.</summary>
    [Fact]
    public void Unused()
    {
        Check(Schema(uses: ""), "<root/>", NativeSchemaOutcome.Valid);
        foreach (var groups in new[] { "", Group.Replace("name='a'", "name='a' type='xs:string'"), Group })
        {
            Check(Schema(groups, ""), "<root a='x'/>", NativeSchemaOutcome.Unsupported);
            var simple = Schema(groups, "").Replace("<xs:complexType></xs:complexType>", "")
                .Replace("name='root'", "name='root' type='xs:string'");
            Check(simple, "<root a='x'/>", NativeSchemaOutcome.Unsupported);
        }
    }

    /// <summary>Exercise forward and reverse references and a diamond with a common leaf.</summary>
    [Fact]
    public void Chain()
    {
        const string wrapper = "<xs:attributeGroup name='H'>" + Use + "</xs:attributeGroup>";
        foreach (var groups in new[] { Group + wrapper, wrapper + Group })
        {
            Check(Schema(groups, RefH), "<root a='   x '/>", NativeSchemaOutcome.Valid, "a");
            Check(Schema(groups, RefH + Use), "<root a='v'/>", NativeSchemaOutcome.Valid, "a");
            Check(Schema(groups, RefH), "<root extra='z'/>", NativeSchemaOutcome.Invalid);
        }
    }

    /// <summary>Resolve the group by expanded name and keep the member unqualified.</summary>
    [Fact]
    public void Namespace()
    {
        var schema = Schema(Group, "<xs:attributeGroup ref='q:G'/>", "targetNamespace='urn:q' xmlns:q='urn:q'");
        Check(schema, "<r:root xmlns:r='urn:q' a='x'/>", NativeSchemaOutcome.Valid, "a");
        Check(schema, "<r:root xmlns:r='urn:q' r:a='x'/>", NativeSchemaOutcome.Invalid);
    }

    /// <summary>Preserve the UTF-16 text budget on grouped attributes.</summary>
    [Fact]
    public void TextLimit()
    {
        Check(Schema(), $"<root a='{new string('x', 1024)}'/>", NativeSchemaOutcome.Valid, "a");
        Check(Schema(), $"<root a='{new string('x', 1025)}'/>", NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Check the effective member ceiling across independent groups.</summary>
    [Fact]
    public void Capacity()
    {
        var names = Enumerable.Range(0, 16).Select(i => "n" + i).ToArray();
        var group = "<xs:attributeGroup name='G'>" +
            string.Concat(names.Select(n => $"<xs:attribute name='{n}'/>")) + "</xs:attributeGroup>";
        Check(Schema(group), "<root " + string.Join(" ", names.Reverse().Select(n => $"{n}='{n}'")) + "/>",
            NativeSchemaOutcome.Valid, names);
        Refuse(Schema(group + Second, Use + RefH), NativeSchemaOutcome.Unsupported);
        Refuse(Schema(group.Replace("</xs:attributeGroup>", "<xs:attribute name='last'/></xs:attributeGroup>")),
            NativeSchemaOutcome.Unsupported);
    }

    private static void Refuse(string schema, NativeSchemaOutcome outcome)
    {
        var s = NativeSchemaSession.Create(schema, Options);
        var n = NativeSchemaNodeDataSession.Create(schema, Options);
        using var a = s.Value;
        using var b = n.Value;
        Assert.Equal(outcome, s.Outcome);
        Assert.Equal(outcome, n.Outcome);
        Assert.Null(a);
        Assert.Null(b);
    }

    /// <summary>Distinct declarations conflict and circular groups remain unsupported.</summary>
    [Fact]
    public void Conflicts()
    {
        Refuse(Schema(Group + Second.Replace("'b'", "'a'"), Use + RefH), NativeSchemaOutcome.Invalid);
        Refuse(Schema("<xs:attributeGroup name='G'>" + RefH + "</xs:attributeGroup>" +
            "<xs:attributeGroup name='H'>" + Use + "</xs:attributeGroup>"), NativeSchemaOutcome.Unsupported);
    }

    /// <summary>Verify session recovery after cancellation, invalid input and document disposal.</summary>
    [Fact]
    public void Lifetime()
    {
        using var s = NativeSchemaSession.Create(Schema(), Options).Value!;
        using var n = NativeSchemaNodeDataSession.Create(Schema(), Options).Value!;
        const string xml = "<root a='original'/>";
        var cancelled = new CancellationToken(true);
        Assert.ThrowsAny<OperationCanceledException>(() => s.Assess(xml, Context, cancelled));
        Assert.ThrowsAny<OperationCanceledException>(() => n.Assess(xml, Context, cancelled));
        Assert.Equal(NativeSchemaOutcome.Invalid, s.Assess("<root other='x'/>", Context).Outcome);
        Assert.Equal(NativeSchemaOutcome.Invalid, n.Assess("<root other='x'/>", Context).Outcome);
        var scalar = s.Assess(xml, Context).Value!;
        var node = n.Assess(xml, Context).Value!;
        var first = scalar.ReadAttribute(0);
        var second = node.ReadAttribute([], "", "a");
        Assert.Throws<InvalidOperationException>(() => s.Assess(xml, Context));
        Assert.Throws<InvalidOperationException>(() => n.Assess(xml, Context));
        scalar.Dispose();
        node.Dispose();
        Assert.Throws<ObjectDisposedException>(() => scalar.ReadAttribute(0));
        Assert.Throws<ObjectDisposedException>(() => node.ReadAttribute([], "", "a"));
        Assert.Equal("original", first.Value.StringValue);
        Assert.Equal("original", second.StringValue);
        using var next = s.Assess("<root/>", Context).Value;
        using var again = n.Assess("<root/>", Context).Value;
        Assert.NotNull(next);
        Assert.NotNull(again);
    }
}
