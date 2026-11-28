// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 28 November 2026
// PURPOSE              : Checks excluded suffix instance types preserve refusal ordering and publish no facts.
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
namespace Bosak.Schema.Tests.StrictSuffix;
/// <summary>Checks excluded instance types cannot create false suffix invalidity or facts.</summary>
public sealed class NativeSuffixInstanceTypeRefusalProofTests
{
    /// <summary>Namespace validity precedes refusal; declaration absence does not precede it.</summary>
    /// <param name="name">Suffix expanded-name local part.</param>
    /// <param name="allowed">Whether the namespace predicate allows the suffix.</param>
    [Theory][InlineData("g",true)][InlineData("unknown",true)][InlineData("unknown",false)]
    public void Refusal(string name,bool allowed)
    {
        var schema="<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' ><xs:element name='a'><xs:complexType><xs:openContent mode='suffix'><xs:any namespace='##any' processContents='strict'/></xs:openContent><xs:sequence><xs:element name='v' type='xs:string'/></xs:sequence></xs:complexType></xs:element><xs:element name='g' type='xs:decimal'/></xs:schema>";
        if(!allowed)schema=schema.Replace("namespace='##any'","namespace='urn:allowed'");
        var xml="<a xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xs='http://www.w3.org/2001/XMLSchema'><v>text</v><"+name+" xsi:type='xs:decimal'>1.5</"+name+"></a>";
        using var fixture=new Fixture(schema,xml,atoms:16);
        Assert.Equal(allowed?SchemaAssessmentStatus.Unsupported:SchemaAssessmentStatus.Invalid,fixture.Assessment.Status);
        Assert.Empty(fixture.Assessment.Facts);
        Assert.False(fixture.Input.IsAssessed);
    }
}
