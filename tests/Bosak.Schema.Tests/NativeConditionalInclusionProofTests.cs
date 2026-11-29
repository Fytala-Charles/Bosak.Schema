// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Checks conditional-inclusion authority, budgets, cancellation and lifetime.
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
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
using Bosak.Schema.Tests.NodeData;
using Bosak.XPath.Core.Schema;
using Xunit;
namespace Bosak.Schema.Tests.ConditionalInclusion;
/// <summary>Proves retained original facts and lifetime under bounded conditional preprocessing.</summary>
public sealed class NativeConditionalInclusionProofTests
{
    private const string Schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' xmlns:vc='http://www.w3.org/2007/XMLSchema-versioning'><xs:element name='a' type='xs:decimal' vc:minVersion='1.1'/><xs:future vc:minVersion='5'/></xs:schema>";
    private static NativeSchemaSessionOptions Options=>new(256,256,1024,65536,2,256,16,256,1024);
    private static NativeSchemaAssessmentContext Context=>new(DateTimeOffset.UnixEpoch,0);
    /// <summary>Retained source declarations and actual types govern original atomic facts.</summary>
    [Fact]public void Authority()
    {
        using var f=new Fixture(Schema,"<a>1.5</a>");Assert.Equal(SchemaAssessmentStatus.Valid,f.Assessment.Status);
        var fact=f.Input.FactsFor((NativeSessionNode)f.Element([]))!;
        Assert.Same(fact.Declaration,f.Provider.ResolveElementDeclaration(new("","a"),default).Value);
        Assert.Equal("decimal",fact.NativeType.Name);var atom=Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fact.Type,atom.TypeEvidence.DeclaredType);Assert.Same(fact.Type,atom.TypeEvidence.ActualType);Assert.Same(f.Assessment.Origin,atom.TypeEvidence.OriginalAssessment);
        Assert.Equal("1.5",f.Read(fact.Node).DecimalValue.ToInvariantString(256));
    }
    /// <summary>Invalid instances publish no facts after schema filtering.</summary><param name="xml">Original invalid instance.</param>
    [Theory][InlineData("<a>bad</a>")][InlineData("<missing>1.5</missing>")]
    public void NoFacts(string xml){using var f=new Fixture(Schema,xml);Assert.Equal(SchemaAssessmentStatus.Invalid,f.Assessment.Status);Assert.Empty(f.Assessment.Facts);Assert.False(f.Input.IsAssessed);}
    /// <summary>Original source limits apply before excluded content is discarded.</summary>
    [Fact]public void PreFilterBudget()
    {
        var nodes=Schema.Replace("<xs:future vc:minVersion='5'/>","<xs:future vc:minVersion='5'>"+string.Concat(Enumerable.Repeat("<future/>",260))+"</xs:future>");
        Assert.Equal(NativeSchemaOutcome.Unsupported,NativeSchemaSession.Create(nodes,Options).Outcome);
        var text=Schema.Replace("<xs:future vc:minVersion='5'/>","<xs:future vc:minVersion='5'>"+new string('x',33000)+"</xs:future>");
        Assert.Equal(NativeSchemaOutcome.Unsupported,NativeSchemaSession.Create(text,Options).Outcome);
    }
    /// <summary>Cancellation and legacy decimal-only refusal remain explicit.</summary>
    [Fact]public void CancellationAndLegacy()
    {
        using var cancel=new CancellationTokenSource();cancel.Cancel();Assert.ThrowsAny<OperationCanceledException>(()=>NativeSchemaSession.Create(Schema,Options,cancel.Token));
        Assert.Equal(NativeDecimalOutcome.Unsupported,NativeDecimalSession.Create(Schema,new(256,256,2,256,16,256,1024)).Outcome);
        var legacy=NativeDecimalSchema.AssembleIncludes("https://ci.test/root.xsd",new Dictionary<string,string>{{"https://ci.test/root.xsd",Schema}},default);Assert.Equal(NativeOutcome.Valid,legacy.Outcome);Assert.Contains("future",legacy.Value!);Assert.Contains("minVersion",legacy.Value!);
    }
    /// <summary>Export, cancellation, recovery, detached reads and expired facts retain ownership.</summary>
    [Fact]public void Lifetime()
    {
        using var owner=NativeSchemaSession.Create(Schema,Options).Value!;Assert.Equal(NativeSchemaOutcome.Invalid,owner.Assess("<a>bad</a>",Context).Outcome);
        var document=owner.Assess("<a><!--kept-->1.5</a>",Context).Value!;var detached=document.ReadRootScalar();Assert.Contains("<!--kept-->",document.ExportXml());
        using var cancel=new CancellationTokenSource();cancel.Cancel();Assert.ThrowsAny<OperationCanceledException>(()=>document.ExportXml(cancel.Token));document.Dispose();Assert.Throws<ObjectDisposedException>(()=>document.ReadRootScalar());Assert.Equal("1.5",detached.DecimalValue.ToInvariantString(256));
        using var f=new Fixture(Schema,"<a>1.5</a>");using var other=new Fixture(Schema,"<a>1.5</a>");var fact=f.Input.FactsFor((NativeSessionNode)f.Element([]))!;var foreign=other.Input.FactsFor((NativeSessionNode)other.Element([]))!;
        Assert.Throws<ArgumentException>(()=>f.Provider.IsSameComponent(fact.Declaration!,foreign.Declaration!,default));f.Input.Dispose();Assert.Throws<ObjectDisposedException>(()=>fact.ReadTypedValue(default));
    }
    /// <summary>Closed catalog ownership outlives mutable caller dictionaries.</summary><param name="data">Facade selector.</param>
    [Theory][InlineData(false)][InlineData(true)]public void CatalogOwnership(bool data)
    {
        const string root="https://ci.test/root.xsd";var catalog=new Dictionary<string,string>{{root,Schema}};
        if(data){using var owner=NativeSchemaNodeDataSession.Create(root,catalog,Options).Value!;catalog.Clear();using var doc=owner.Assess("<a>1.5</a>",Context).Value!;Assert.Equal("1.5",doc.ReadElement([]).DecimalValue.ToInvariantString(256));}
        else{using var owner=NativeSchemaSession.Create(root,catalog,Options).Value!;catalog.Clear();using var doc=owner.Assess("<a>1.5</a>",Context).Value!;Assert.Equal("1.5",doc.ReadRootScalar().DecimalValue.ToInvariantString(256));}
    }
}
