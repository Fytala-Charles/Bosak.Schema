// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Distinguishes omitted attribute types from malformed supplied type names.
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
//                      | Charles Korthout | 0.2   | 19-12-2026     | Check local implicit type identity and retain required attribute refusal.                |
//                      | Charles Korthout | 0.3   | 21-12-2026     | Admit the optional global reference and check the required reference refusal.            |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Xunit;

namespace Bosak.Schema.Tests;

/// <summary>Checks implicit attribute evidence and diagnostic routing.</summary>
public sealed class OmittedAttributeTypeDiagnosticTests
{
    private const string Omitted = "Attribute without an explicit or inline type is outside this profile.";

    private static string Schema(string local, string global = "") => $"""
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="Label">
            <xs:simpleContent>
              <xs:extension base="xs:string">{local}</xs:extension>
            </xs:simpleContent>
          </xs:complexType>
          <xs:element name="root" type="Label"/>
          {global}
        </xs:schema>
        """;

    /// <summary>Verifies omitted, malformed and unresolved types and the public refusal category.</summary>
    /// <param name="local">The attribute declaration or reference on the complex type.</param>
    /// <param name="global">An optional global attribute declaration.</param>
    /// <param name="expected">Expected internal diagnostic.</param>
    [Theory]
    [InlineData("<xs:attribute name='code' use='required'/>", "", Omitted)]
    [InlineData("<xs:attribute ref='code' use='required'/>", "<xs:attribute name='code'/>", Omitted)]
    [InlineData("<xs:attribute name='code' type=''/>", "", "Malformed type QName.")]
    [InlineData("<xs:attribute ref='code'/>", "<xs:attribute name='code' type='bad::name'/>", "Malformed type QName.")]
    [InlineData("<xs:attribute name='code' type='p:t'/>", "", "Undefined type prefix.")]
    [InlineData("<xs:attribute name='code' type='xs:anySimpleType'/>", "", "The local type must resolve to an admitted scalar type.")]
    public void RefusalPreservesPublicCategory(string local, string global, string expected)
    {
        var schema = Schema(local, global);
        var result = NativeDecimalSchema.Compile(schema, new(256, 256), maxStringCharacters: 1024);
        Assert.Equal(NativeOutcome.Unsupported, result.Outcome);
        Assert.Equal(NativeDecimalUnsupportedReason.ValueType, result.UnsupportedReason);
        Assert.Equal(expected, result.Diagnostic);

        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
        var scalar = NativeSchemaSession.Create(schema, options);
        var node = NativeSchemaNodeDataSession.Create(schema, options);
        Assert.Equal(NativeSchemaOutcome.Unsupported, scalar.Outcome);
        Assert.Equal(NativeSchemaOutcome.Unsupported, node.Outcome);
        foreach (var diagnostic in new[] { Assert.Single(scalar.Diagnostics), Assert.Single(node.Diagnostics) })
        {
            Assert.Equal("BSK-NATIVE-SCHEMA-UNSUPPORTED", diagnostic.Code);
            Assert.Equal(NativeSchemaUnsupportedReason.ValueType, diagnostic.UnsupportedReason);
        }
    }

    /// <summary>Preserves declaration identity, assessment origin and untyped atomic text.</summary>
    [Fact]
    public void LocalImplicitTypeEvidence()
    {
        var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 1, 256, 16, 256, 1024);
        using var core = NativeDecimalSessionCore.CreateMixed(Schema("<xs:attribute name='code'/>"), options).Value!;
        using var doc = core.Assess("<root code='  a  b  '>v</root>", DateTimeOffset.UnixEpoch, 0).Value!;
        var fact = Assert.Single(doc.Assessment.AttributeFacts);
        Assert.NotNull(fact.Declaration);
        Assert.Same(fact.NativeDeclaration, fact.NativeDeclaration.CanonicalDeclaration);
        Assert.Same(fact.NativeDeclaration.Type, fact.NativeType);
        Assert.Equal("anySimpleType", fact.NativeType.Name);
        Assert.Equal("http://www.w3.org/2001/XMLSchema", fact.NativeType.NamespaceUri);
        var atom = Assert.Single(fact.ReadTypedValue(default).Value.AtomicItems);
        Assert.Same(fact.Type, atom.TypeEvidence.DeclaredType);
        Assert.Same(fact.Origin, atom.TypeEvidence.OriginalAssessment);
        Assert.Equal("untypedAtomic", atom.Value.SchemaTypeName);
        Assert.Equal("  a  b  ", atom.Value.StringValue);
    }

    /// <summary>Preserves admitted explicit, referenced and inline simple types.</summary>
    /// <param name="local">Local attribute declaration or reference.</param>
    /// <param name="global">Optional global declaration.</param>
    [Theory]
    [InlineData("<xs:attribute ref='code'/>", "<xs:attribute name='code'/>")]
    [InlineData("<xs:attribute name='code' type='xs:string'/>", "")]
    [InlineData("<xs:attribute ref='code'/>", "<xs:attribute name='code' type='xs:string'/>")]
    [InlineData("<xs:attribute name='code'><xs:simpleType><xs:restriction base='xs:string'><xs:length value='1'/></xs:restriction></xs:simpleType></xs:attribute>", "")]
    public void AdmittedTypesStillCompile(string local, string global)
    {
        var result = NativeDecimalSchema.Compile(Schema(local, global), new(256, 256), maxStringCharacters: 1024);
        Assert.True(result.Outcome == NativeOutcome.Valid, result.Diagnostic);
    }
}
