// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 20 December 2026
// PURPOSE              : Check imported integer attribute identity and wildcard assessment.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 20-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.PublicConsumer.Tests;

/// <summary>Checks imported global integer attributes through both public sessions.</summary>
public sealed class ImportedIntegerAttributeTests
{
    private static readonly NativeSchemaSessionOptions Options = new(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    private static readonly NativeSchemaAssessmentContext Context = new(DateTimeOffset.UnixEpoch, 0);
    private const string Root = "https://example.test/main.xsd";
    private const string First = "https://example.test/a.xsd";
    private const string Second = "https://example.test/b.xsd";
    private const string Attribute = "<attribute name='a' type='integer'/>";

    private static Dictionary<string, string> Catalog(string mode, string ns = "bar") => new()
    {
        [Root] = $"""
            <schema xmlns="http://www.w3.org/2001/XMLSchema" xmlns:t="http://www.w3.org/2001/XMLSchema" targetNamespace="foo">
              <import namespace="{ns}" schemaLocation="a.xsd"/>
              <import namespace="zot" schemaLocation="b.xsd"/>
              {Attribute}
              <element name="root"><complexType><anyAttribute processContents="{mode}"/></complexType></element>
            </schema>
            """,
        [First] = $"<schema xmlns='http://www.w3.org/2001/XMLSchema' targetNamespace='{ns}'>{Attribute}</schema>",
        [Second] = "<s:schema xmlns:s='http://www.w3.org/2001/XMLSchema' targetNamespace='zot'><s:attribute name='a' type='s:integer'/></s:schema>"
    };

    /// <summary>Preserves three same-local-name declarations and validates known values.</summary>
    /// <param name="mode">Wildcard processing mode.</param>
    /// <param name="ns">First library namespace.</param>
    [Theory]
    [InlineData("strict", "bar")]
    [InlineData("lax", "bar")]
    [InlineData("strict", "urn:bar")]
    public void Resolve(string mode, string ns)
    {
        var files = Catalog(mode, ns);
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        string Xml(string attrs) => $"<f:root xmlns:f='foo' xmlns:b='{ns}' xmlns:z='zot' {attrs}/>";
        var xml = Xml("z:a='3' f:a='1' b:a='-2'");
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(-2, (int)a.ReadAttribute(1).Value.IntegerValue);
        Assert.Equal(1, (int)b.ReadAttribute([], "foo", "a").IntegerValue);
        Assert.Equal(-2, (int)b.ReadAttribute([], ns, "a").IntegerValue);
        Assert.Equal(3, (int)b.ReadAttribute([], "zot", "a").IntegerValue);
        foreach (var bad in new[] { "f:a='x'", "b:a='2.5'", "z:a='bad'" })
        {
            Assert.Equal(NativeSchemaOutcome.Invalid, scalar.Assess(Xml(bad), Context).Outcome);
            Assert.Equal(NativeSchemaOutcome.Invalid, node.Assess(Xml(bad), Context).Outcome);
        }
        var unknown = Xml("b:other='x'");
        var expected = mode == "strict" ? NativeSchemaOutcome.Invalid : NativeSchemaOutcome.Valid;
        var left = scalar.Assess(unknown, Context);
        var right = node.Assess(unknown, Context);
        using var leftValue = left.Value;
        using var rightValue = right.Value;
        Assert.Equal(expected, left.Outcome);
        Assert.Equal(expected, right.Outcome);
    }

    /// <summary>Skips lexical validation for a known attribute in a single library.</summary>
    [Fact]
    public void Skip()
    {
        var files = Catalog("skip");
        files.Remove(Second);
        files[Root] = files[Root].Replace("""<import namespace="zot" schemaLocation="b.xsd"/>""", "");
        using var scalar = NativeSchemaSession.Create(Root, files, Options).Value;
        using var node = NativeSchemaNodeDataSession.Create(Root, files, Options).Value;
        Assert.NotNull(scalar);
        Assert.NotNull(node);
        const string xml = "<root xmlns='foo' xmlns:b='bar' b:a='bad'/>";
        using var a = scalar.Assess(xml, Context).Value;
        using var b = node.Assess(xml, Context).Value;
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal("bad", b.ReadAttribute([], "bar", "a").StringValue);
    }

    /// <summary>Rejects missing, duplicate, mismatched and out-of-profile library declarations.</summary>
    /// <param name="change">Catalog mutation.</param>
    /// <param name="expected">Expected compilation outcome.</param>
    [Theory]
    [InlineData("indirect", NativeSchemaOutcome.Unsupported)]
    [InlineData("capacity", NativeSchemaOutcome.Unsupported)]
    [InlineData("missing", NativeSchemaOutcome.Unsupported)]
    [InlineData("duplicate", NativeSchemaOutcome.Invalid)]
    [InlineData("mismatch", NativeSchemaOutcome.Invalid)]
    [InlineData("string", NativeSchemaOutcome.Unsupported)]
    [InlineData("t:integer", NativeSchemaOutcome.Unsupported)]
    public void Reject(string change, NativeSchemaOutcome expected)
    {
        var files = Catalog("lax");
        if (change == "missing") files.Remove(First);
        else if (change == "indirect")
        {
            files[Root] = files[Root].Replace("""<import namespace="bar" schemaLocation="a.xsd"/>""", "");
            files[Second] = files[Second].Replace("<s:attribute name='a' type='s:integer'/>",
                "<s:import namespace='bar' schemaLocation='a.xsd'/>");
        }
        else if (change == "capacity")
        {
            files[First] = files[First].Replace(Attribute, string.Concat(Enumerable.Range(1, 15)
                .Select(i => $"<attribute name='a{i}' type='integer'/>")));
        }
        else files[First] = change switch
        {
            "duplicate" => files[First].Replace(Attribute, Attribute + Attribute),
            "mismatch" => files[First].Replace("bar", "Bar"),
            _ => files[First].Replace("integer", change)
        };
        Assert.Equal(expected, NativeSchemaSession.Create(Root, files, Options).Outcome);
        Assert.Equal(expected, NativeSchemaNodeDataSession.Create(Root, files, Options).Outcome);
    }
}
