// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Proves original strict suffix declaration, type, value and lifetime authority under the bounded profile.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 28-11-2026     | Creation                                                                                 |
//                      | Charles Korthout | 0.2   | 02-12-2026     | Prove named interleave owner and wildcard child type identity                            |
//                      | Charles Korthout | 0.3   | 06-12-2026     | Prove that a required skip preserves absent declaration identity.                        |
//                      | Charles Korthout | 0.4   | 06-12-2026     | Prove separate declared and governing types on the global node.                          |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Bosak.Schema.Tests.NodeData;
using Bosak.XPath.Core.Schema;
using Bosak.XPath.Core.Xdm;
using Xunit;
namespace Bosak.Schema.Tests.StrictSuffix;
/// <summary>Verifies original-source bounded strict suffix provenance and lifetime.</summary>
public sealed class NativeStrictSuffixProofTests
{
    private const string X="http://www.w3.org/2001/XMLSchema";
    private static string S(string type="decimal")=>"<xs:schema xmlns:xs='"+X+"'><xs:element name='a'><xs:complexType><xs:openContent mode='suffix'><xs:any processContents='strict'/></xs:openContent><xs:sequence><xs:element name='v' type='xs:string'/></xs:sequence></xs:complexType></xs:element><xs:element name='g' type='xs:"+type+"'/></xs:schema>";
    private static NativeSchemaSessionOptions Options=>new(256,256,1024,65536,2,256,16,256,1024);
    private static NativeSchemaAssessmentContext Context=>new(DateTimeOffset.UnixEpoch,0);
    /// <summary>Wildcard children use the actual original global declaration and type.</summary>
    /// <param name="type">Original global type.</param><param name="text">Instance text.</param>
    [Theory][InlineData("decimal","1.5")][InlineData("string","text")][InlineData("date","2000-01-02Z")]
    public void Authority(string type,string text)
    {using var f=new Fixture(S(type),"<a><v>prefix</v><g>"+text+"</g></a>",atoms:16);Assert.Equal(SchemaAssessmentStatus.Valid,f.Assessment.Status);var root=f.Input.FactsFor((NativeSessionNode)f.Element([]))!;Assert.True(root.NativeType.IsComplex);var fact=f.Input.FactsFor((NativeSessionNode)f.Element([1]))!;Assert.Same(fact.Declaration,f.Provider.ResolveElementDeclaration(new("","g"),default).Value);Assert.Equal(type,fact.NativeType.Name);var atom=Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);Assert.Same(fact.Type,atom.TypeEvidence.DeclaredType);Assert.Same(fact.Type,atom.TypeEvidence.ActualType);Assert.Same(f.Assessment.Origin,atom.TypeEvidence.OriginalAssessment);Assert.Equal("prefix",f.Read(f.Element([0])).StringValue);}
    /// <summary>Particle priority preserves distinct local/global declarations with the same name.</summary>
    [Fact]public void SameName()
    {var s=S().Replace("name='g'","name='v'");using var f=new Fixture(s,"<a><v>local text</v><v>1.5</v></a>",atoms:16);Assert.Equal(SchemaAssessmentStatus.Valid,f.Assessment.Status);var local=f.Input.FactsFor((NativeSessionNode)f.Element([0]))!;var global=f.Input.FactsFor((NativeSessionNode)f.Element([1]))!;Assert.NotSame(local.Declaration,global.Declaration);Assert.NotSame(local.NativeDeclaration,global.NativeDeclaration);Assert.True(local.NativeType.IsString);Assert.False(global.NativeType.IsString);Assert.Same(global.Declaration,f.Provider.ResolveElementDeclaration(new("","v"),default).Value);Assert.Equal("local text",f.Read(local.Node).StringValue);Assert.Equal("1.5",f.Read(global.Node).DecimalValue.ToInvariantString(256));}
    /// <summary>Complete invalidity and capacity refusal publish no original typed facts.</summary>
    /// <param name="inner">Original child sequence.</param><param name="unsupported">Capacity selector.</param>
    [Theory][InlineData("<v>x</v><unknown>1</unknown>",false)][InlineData("<v>x</v><g>bad</g>",false)][InlineData("<g>1</g><v>x</v>",false)]
    public void NoFacts(string inner,bool unsupported)
    {using var f=new Fixture(S(),"<a>"+inner+"</a>",atoms:16);Assert.Equal(unsupported?SchemaAssessmentStatus.Unsupported:SchemaAssessmentStatus.Invalid,f.Assessment.Status);Assert.Empty(f.Assessment.Facts);Assert.False(f.Input.IsAssessed);}
    /// <summary>Runtime suffix capacity remains at16 total atomic children.</summary>
    [Fact]public void Capacity()
    {using var owner=NativeSchemaSession.Create(S(),Options).Value!;var good="<a><v>x</v>"+string.Concat(Enumerable.Repeat("<g>1</g>",15))+"</a>";var result=owner.Assess(good,Context);Assert.Equal(NativeSchemaOutcome.Valid,result.Outcome);using var doc=result.Value!;Assert.Equal(NativeSchemaOutcome.Unsupported,owner.Assess(good.Replace("</a>","<g>1</g></a>"),Context).Outcome);}
    /// <summary>Failure recovery, XML, cancellation, detached values and document expiry remain original.</summary>
    [Fact]public void Lifetime()
    {using var owner=NativeSchemaSession.Create(S(),Options).Value!;Assert.Equal(NativeSchemaOutcome.Invalid,owner.Assess("<a><v>x</v><g>bad</g></a>",Context).Outcome);var doc=owner.Assess("<a><!--x--><v>x</v><?p x?><g>1.5</g></a>",Context).Value!;var detached=doc.ReadScalar(1);Assert.Contains("<!--x-->",doc.ExportXml());using var cancel=new CancellationTokenSource();cancel.Cancel();Assert.Throws<OperationCanceledException>(()=>doc.ExportXml(cancel.Token));doc.Dispose();Assert.Throws<ObjectDisposedException>(()=>doc.ReadScalar(1));Assert.Equal("1.5",detached.DecimalValue.ToInvariantString(256));using var recovered=owner.Assess("<a><v>x</v></a>",Context).Value!;using var f=new Fixture(S(),"<a><v>x</v><g>1</g></a>",atoms:16);using var other=new Fixture(S(),"<a><v>x</v><g>1</g></a>",atoms:16);var fact=f.Input.FactsFor((NativeSessionNode)f.Element([1]))!;var foreign=other.Input.FactsFor((NativeSessionNode)other.Element([1]))!;Assert.Throws<ArgumentException>(()=>f.Provider.IsSameComponent(fact.Declaration!,foreign.Declaration!,default));f.Input.Dispose();Assert.Throws<ObjectDisposedException>(()=>fact.ReadTypedValue(default));}
    /// <summary>Named interleave preserves the canonical owner and the undeclared child's actual type.</summary>
    /// <param name="local">Whether the named type is used by a local particle.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void NamedInterleaveAuthority(bool local)
    {
        const string prefix = "<xs:schema xmlns:xs='" + X + "' targetNamespace='urn:proof' xmlns:t='urn:proof'>" +
            "<xs:complexType name='c'><xs:openContent><xs:any processContents='lax'/></xs:openContent></xs:complexType>";
        var root = local
            ? "<xs:element name='r'><xs:complexType><xs:sequence><xs:element name='p' type='t:c'/></xs:sequence></xs:complexType></xs:element>"
            : "<xs:element name='r' type='t:c'/>";
        var xml = local ? "<t:r xmlns:t='urn:proof'><p><leaf>1</leaf></p></t:r>" : "<t:r xmlns:t='urn:proof'><leaf>1</leaf></t:r>";
        using var f = new Fixture(prefix + root + "</xs:schema>", xml);
        Assert.Equal(SchemaAssessmentStatus.Valid, f.Assessment.Status);
        var owner = f.Input.FactsFor((NativeSessionNode)f.Element(local ? [0] : []))!;
        Assert.Same(f.Provider.ResolveType(new("urn:proof", "c"), default).Value, owner.Type);
        var child = f.Input.FactsFor((NativeSessionNode)f.Element(local ? [0, 0] : [0]))!;
        Assert.Null(child.Declaration);
        var item = Assert.Single(child.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(f.Provider.ResolveType(new(X, "untypedAtomic"), default).Value, item.TypeEvidence.ActualType);
        Assert.Equal("1", item.Value.StringValue);
    }

    /// <summary>Target namespaces preserve original global declaration and atomic type authority.</summary>
    [Fact]public void TargetNamespace()
    {var schema=S().Replace("<xs:schema ","<xs:schema targetNamespace='urn:s' xmlns:t='urn:s' ");using var f=new Fixture(schema,"<t:a xmlns:t='urn:s'><v>prefix</v><t:g>1.5</t:g></t:a>",atoms:16);Assert.Equal(SchemaAssessmentStatus.Valid,f.Assessment.Status);var fact=f.Input.FactsFor((NativeSessionNode)f.Element([1]))!;Assert.Equal("urn:s",fact.NativeDeclaration.NamespaceUri);Assert.Same(fact.Declaration,f.Provider.ResolveElementDeclaration(new("urn:s","g"),default).Value);Assert.Equal("1.5",f.Read(fact.Node).DecimalValue.ToInvariantString(256));}


    /// <summary>Checks that a local skip particle never binds the same-name global declaration.</summary>
    [Fact]
    public void RequiredLocalSkipPreservesUntypedNode()
    {
        const string schema = """
            <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
              <xs:element name="root" type="record"/>
              <xs:complexType name="record">
                <xs:sequence>
                  <xs:element name="a" type="xs:date"/>
                  <xs:any namespace="##local" processContents="skip"/>
                </xs:sequence>
              </xs:complexType>
              <xs:element name="a"><xs:alternative type="xs:integer"/></xs:element>
            </xs:schema>
            """;
        var compiled = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Valid, compiled.Outcome);
        var assessed = compiled.Value!.Assess("<root><a>2010-10-16</a><a>literal</a></root>");
        Assert.Equal(NativeOutcome.Valid, assessed.Outcome);
        var states = assessed.Value!.Elements;
        Assert.Equal(3, states.Length);
        Assert.Equal("date", states[1].GoverningType.Name);
        Assert.NotNull(states[1].Declaration);
        Assert.Null(states[2].Declaration);
        Assert.Equal("a", states[2].OriginalName!.LocalName);
        Assert.Equal("untypedAtomic", states[2].ActualAtomicType!.Name);
        Assert.Equal("literal", states[2].StringValue);
        Assert.Null(states[2].IntegerValue);

        var global = compiled.Value.Assess("<a>42</a>");
        Assert.Equal(NativeOutcome.Valid, global.Outcome);
        var globalState = Assert.Single(global.Value!.Elements);
        Assert.True(globalState.Declaration!.Type.IsAnyType);
        Assert.Equal("integer", globalState.GoverningType.Name);
        Assert.Equal(new System.Numerics.BigInteger(42), globalState.IntegerValue);
    }
}
