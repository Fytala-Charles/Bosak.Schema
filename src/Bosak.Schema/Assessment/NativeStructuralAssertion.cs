// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 November 2026
// PURPOSE              : Compiles bounded structural namespace assertions against actual instance expanded names.
// SPECIAL NOTES        : Internal bounded integer assertion engine; no public authority issuance or full XSD claim.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-11-2026     | Creation of isolated structural assertion prototype |
//                      | Charles Korthout | 0.2   | 22-11-2026     | Adopt qualified bounded structural and empty-content semantics |
//                      | Charles Korthout | 0.3   | 12-12-2026     | Assess a bounded integer cast and division comparison on an original attribute.         |
//                      | Charles Korthout | 0.4   | 12-12-2026     | Cast the assertion owner's string value under the bounded date grammar.                  |
//                      | Charles Korthout | 0.5   | 12-12-2026     | Assess the bounded descendant count and preceding order within each owner.               |
//                      | Charles Korthout | 0.6   | 12-12-2026     | Evaluate inherited attribute presence and the finite derived sequence forms.              |
//                      | Charles Korthout | 0.7   | 14-12-2026     | Count the bound descendant name within the finite assertion owner.                      |
//                      | Charles Korthout | 0.8   | 14-12-2026     | Share bounded descendant-count recognition with named extensions.                       |
//                      | Charles Korthout | 0.9   | 14-12-2026     | Allow an explicitly bound equality threshold for recursive assertion owners.            |
//                      | Charles Korthout | 0.10  | 14-12-2026     | Compare an implicit required attribute to an integer using double conversion.            |
//                      | Charles Korthout | 0.11  | 15-12-2026     | Bind literal flag values and zero or positive child counts in derived assertions.        |
//                      | Charles Korthout | 0.12  | 16-12-2026     | Initialize specialized regular expressions on first use.                                |
//                      | Charles Korthout | 0.13  | 20-12-2026     | Bind the even child count to one repeated unqualified reference.                        |
//                      | Charles Korthout | 0.14  | 21-12-2026     | Bind equalities to the two defaulted identity attributes on an empty root.               |
//                      | Charles Korthout | 0.15  | 21-12-2026     | Bind prefixed QName equality literals in the assertion namespace context.                |
//                      | Charles Korthout | 0.16  | 21-12-2026     | Distinguish relative attribute counts from absolute path errors.                         |
//                      | Charles Korthout | 0.17  | 25-12-2026     | Bind a bounded conditional completeness test for two optional address contents.          |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================


using System.Collections.Immutable;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Bosak.Schema;
internal sealed class NativeStructuralAssertion
{
    private const string Functions="http://www.w3.org/2005/xpath-functions";
    internal sealed record Context(XElement Element);
    internal string Expression { get; }
    internal ImmutableDictionary<string,string> Namespaces { get; }
    internal string DefaultNamespace { get; }
    internal string BaseUri { get; }
    private readonly Func<Context,bool> predicate;
    private NativeStructuralAssertion(string expression, ImmutableDictionary<string,string> namespaces,string defaultNamespace,string baseUri,Func<Context,bool> predicate)
    {Expression=expression;Namespaces=namespaces;DefaultNamespace=defaultNamespace;BaseUri=baseUri;this.predicate=predicate;}
    internal bool Evaluate(Context context)=>predicate(context);
    private static void Need(bool condition,bool capacity=false)=>NativeDecimalSchema.Require(condition,
        capacity?"Structural assertion capacity exceeded.":"Structural assertion grammar is outside the profile.",
        capacity?NativeDecimalUnsupportedReason.RepresentationCapacity:NativeDecimalUnsupportedReason.AssertionGrammar);
    internal static NativeStructuralAssertion? TryAddressPair(XElement assertion, string first, string second,
        string street, string city, string country)
    {
        if (assertion.Attribute("test")?.Value is not { Length: <= 1024 } source) return null;
        var required = $"{street} and {city} and {country}";
        var left = $"{first}[{required}]";
        var right = $"{second}[{required}]";
        var expected = $"if ({first}/* and not({second}/*)) then ({left}) " +
            $"else if ({second}/* and not({first}/*)) then ({right}) " +
            $"else if ({second}/* and {first}/*) then ({left} and {right}) else true()";
        var normalized = string.Join(" ", source.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries));
        if (normalized != expected) return null;

        var namespaces = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
        namespaces["xml"] = XNamespace.Xml.NamespaceName;
        foreach (var scope in assertion.AncestorsAndSelf().Reverse())
            foreach (var attribute in scope.Attributes().Where(a => a.IsNamespaceDeclaration))
                namespaces[attribute.Name.LocalName == "xmlns" ? "" : attribute.Name.LocalName] = attribute.Value;

        // Both containers are required singletons. Each populated one must contain all three children.
        bool Complete(XElement? address) => address is not null && (!address.HasElements ||
            address.Element(street) is not null && address.Element(city) is not null && address.Element(country) is not null);
        return new(source, namespaces.ToImmutable(), "", assertion.BaseUri,
            context => Complete(context.Element.Element(first)) && Complete(context.Element.Element(second)));
    }

    internal static bool MatchesDescendantCount(string expression, XName leaf, int expectedCount = 1)
    {
        var form = expression.Trim();
        return form == $"count(//{leaf.LocalName}) eq {expectedCount}" || form == $"count(.//{leaf.LocalName}) eq {expectedCount}";
    }

    private sealed record Token(string Text,bool Literal=false);
    internal static NativeStructuralAssertion Compile(string expression,ImmutableDictionary<string,string> namespaces,string defaultNamespace,string baseUri, XName? descendantLeaf = null, int expectedCount = 1, XName? countedAttribute = null)
    {
        Need(expression.Length<=512,true);
        if (countedAttribute is not null)
        {
            var form = expression.Trim(' ', '\t', '\r', '\n');
            for (var threshold = 0; threshold <= 1; threshold++)
            {
                var path = $"//@{countedAttribute.LocalName}";
                // XPDY0050 on an element root makes the assertion fail, even for eq 0.
                if (form == $"count({path}) eq {threshold}")
                    return new(expression, namespaces, defaultNamespace, baseUri, static _ => false);
                if (form == $"count(.{path}) eq {threshold}")
                {
                    var required = threshold;
                    return new(expression, namespaces, defaultNamespace, baseUri,
                        context => context.Element.DescendantsAndSelf().Attributes(countedAttribute)
                            .Take(required + 1).Count() == required);
                }
            }
        }
        if (descendantLeaf is not null && descendantLeaf.NamespaceName == defaultNamespace &&
            MatchesDescendantCount(expression, descendantLeaf, expectedCount))
            return new(expression, namespaces, defaultNamespace, baseUri,
                context => context.Element.Descendants(descendantLeaf).Take(expectedCount + 1).Count() == expectedCount);
        var tokens=new List<Token>();
        for(var i=0;i<expression.Length;)
        {
            char c=expression[i];if(c is ' ' or '\t' or '\r' or '\n'){i++;continue;}int start=i++;
            if(c is '\'' or '"')
            {
                var text=new System.Text.StringBuilder();bool closed=false;
                while(i<expression.Length){char next=expression[i++];if(next!=c){text.Append(next);continue;}if(i<expression.Length&&expression[i]==c){text.Append(c);i++;continue;}closed=true;break;}
                Need(closed);tokens.Add(new(text.ToString(),true));
            }
            else if(char.IsAsciiLetter(c)||c=='_')
            {while(i<expression.Length&&(char.IsAsciiLetterOrDigit(expression[i])||expression[i] is '_' or '-' or ':' or '.'))i++;tokens.Add(new(expression[start..i]));}
            else
            {Need(c is '(' or ')' or '.' or '=' or '!');if(c=='!'){Need(i<expression.Length&&expression[i]=='=');i++;}tokens.Add(new(expression[start..i]));}
            Need(tokens.Count<=128,true);
        }
        var parser=new Parser(tokens,namespaces);var predicate=parser.Or();Need(parser.End);return new(expression,namespaces,defaultNamespace,baseUri,predicate);
    }
    private sealed class Parser(List<Token> tokens,ImmutableDictionary<string,string> namespaces)
    {
        private int index,depth;
        internal bool End=>index==tokens.Count;
        private bool Take(string s){if(index<tokens.Count&&!tokens[index].Literal&&tokens[index].Text==s){index++;return true;}return false;}
        internal Func<Context,bool> Or(){var left=And();while(Take("or")){var a=left;var b=And();left=c=>a(c)||b(c);}return left;}
        private Func<Context,bool> And(){var left=Term();while(Take("and")){var a=left;var b=Term();left=c=>a(c)&&b(c);}return left;}
        private Func<Context,bool> Term()
        {
            if(Take("(")){Need(++depth<=16,true);var inner=Or();Need(Take(")"));depth--;return inner;}
            Need(index<tokens.Count&&!tokens[index].Literal);var function=tokens[index++].Text;var parts=function.Split(':');
            Need(parts.Length is 1 or 2);Need(parts[^1]=="namespace-uri");
            if(parts.Length==2)Need(namespaces.TryGetValue(parts[0],out var ns)&&ns==Functions);
            Need(Take("("));if(!Take(")")){Need(Take("."));Need(Take(")"));}
            bool unequal=false;if(Take("=")||Take("eq")){}else if(Take("!=")||Take("ne"))unequal=true;else Need(false);
            Need(index<tokens.Count&&tokens[index].Literal);var expected=tokens[index++].Text;
            return c=>unequal?!StringComparer.Ordinal.Equals(c.Element.Name.NamespaceName,expected):StringComparer.Ordinal.Equals(c.Element.Name.NamespaceName,expected);
        }
    }
}
internal sealed partial class NativeDecimalSchema
{
    private sealed record NumericAttributeAssertion(XName Attribute, int Threshold, int? Numerator = null);
    private XName? QNameAttributeEquality { get; init; }

    private static readonly Lazy<Regex> QNameEqualityPattern = new(static () => new Regex(
        """\A[ \t\r\n]*@(?<attribute>[A-Za-z_][A-Za-z0-9_.-]*)[ \t\r\n]+eq[ \t\r\n]+(?<prefix>[A-Za-z_][A-Za-z0-9_.-]*):QName\([ \t\r\n]*'(?<value>[A-Za-z_][A-Za-z0-9_.-]*:[A-Za-z_][A-Za-z0-9_.-]*)'[ \t\r\n]*\)[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private static XName CompileQNameEquality(XElement complex, XElement assertion, NativeDeclaration use)
    {
        Require(complex.Parent is { } child && child.Name == Xs + "element" && !ReadNillable(child) &&
            child.Parent is { } sequence && sequence.Name == Xs + "sequence" && Elements(sequence).Count == 1 &&
            sequence.Parent is { } outer && outer.Name == Xs + "complexType" && Elements(outer).Count == 1 &&
            !ReadMixedContent(outer) && !ReadMixedContent(complex) &&
            outer.Parent is { } owner && owner.Name == Xs + "element" && Elements(owner).Count == 1 &&
            owner.Parent is { } schema && schema.Name == Xs + "schema" && Elements(schema).Count == 1 &&
            schema.Attribute("defaultAttributes") is null &&
            Occurs(child, "minOccurs", 1) == 1 &&
            ((string?)child.Attribute("maxOccurs") == "unbounded" ||
             Occurs(child, "maxOccurs", 1) is >= 1 and <= ScalarSequenceOccurrenceLimit) &&
            use.MinOccurs == 1 && use.NamespaceUri.Length == 0 && ReferenceEquals(use, use.CanonicalDeclaration) &&
            use.Type.NamespaceUri == Xs.NamespaceName && use.Type.Name == "QName" && use.ValueConstraint is null,
            "QName equality requires one required local QName on a sequence child.",
            NativeDecimalUnsupportedReason.AssertionGrammar);
        Attributes(assertion, "test");
        var expression = (string?)assertion.Attribute("test") ?? "";
        Require(expression.Length <= 512, "QName assertion capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var match = QNameEqualityPattern.Value.Match(expression);
        Require(Elements(assertion).Count == 0 && match.Success && match.Groups["attribute"].Value == use.Name &&
            assertion.GetNamespaceOfPrefix(match.Groups["prefix"].Value) == Xs &&
            !match.Groups["value"].Value.StartsWith("xmlns:", StringComparison.Ordinal),
            "Expected an attribute equality with a QName constructor.", NativeDecimalUnsupportedReason.AssertionGrammar);
        return ResolveTypeQName(assertion, match.Groups["value"].Value);
    }

    private static readonly Lazy<Regex> IdentityEqualityPattern = new(static () => new Regex(
        """\A[ \t\r\n]*//@(?<name>[A-Za-z_][A-Za-z0-9_.-]*)[ \t\r\n]*=[ \t\r\n]*'(?<value>[A-Za-z_][A-Za-z0-9_.-]*)'[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private static ImmutableDictionary<XName, string> CompileIdentityEqualities(
        XElement complex, XElement[] assertions, ImmutableArray<NativeDeclaration> uses)
    {
        var globals = Elements(complex.Parent!);
        var owner = globals.FirstOrDefault(e => e.Name == Xs + "element");
        Require(globals.Count == 2 && owner is not null && owner.Attribute("type") is not null &&
            ResolveTypeName(owner) == XName.Get(Name(complex)) && !ReadNillable(owner) &&
            Elements(owner).Count == 0 && !ReadMixedContent(complex) &&
            uses.Length == 2 && uses.All(use => use.MinOccurs == 0 &&
                use.ValueConstraint is { IsFixed: false } && ReferenceEquals(use, use.CanonicalDeclaration)),
            "Identity assertions require one empty root with two defaulted attributes.",
            NativeDecimalUnsupportedReason.AssertionGrammar);

        var result = ImmutableDictionary.CreateBuilder<XName, string>();
        foreach (var assertion in assertions)
        {
            Attributes(assertion, "test");
            var expression = (string?)assertion.Attribute("test") ?? "";
            Require(expression.Length <= 512, "Identity assertion capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            var match = IdentityEqualityPattern.Value.Match(expression);
            Require(Elements(assertion).Count == 0 && match.Success,
                "Expected a descendant attribute equality.", NativeDecimalUnsupportedReason.AssertionGrammar);
            var name = XName.Get(match.Groups["name"].Value);
            Require(uses.Any(use => use.ExpandedName == name) && !result.ContainsKey(name),
                "Each identity attribute requires its own equality.", NativeDecimalUnsupportedReason.AssertionGrammar);
            result.Add(name, match.Groups["value"].Value);
        }
        return result.ToImmutable();
    }

    private static readonly Lazy<Regex> AttributeComparisonPattern = new(static () => new Regex(
        """\A[ \t\r\n]*@(?<attribute>[A-Za-z_][A-Za-z0-9_.-]*)[ \t\r\n]*>[ \t\r\n]*(?<threshold>[0-9]{1,6})[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));
    private static readonly Lazy<Regex> AttributeDivisionPattern = new(static () => new Regex(
        """\A[ \t\r\n]*(?<numerator>[0-9]{1,6})[ \t\r\n]+div[ \t\r\n]+(?<prefix>[A-Za-z_][A-Za-z0-9_.-]*):integer[ \t\r\n]*\([ \t\r\n]*@(?<attribute>[A-Za-z_][A-Za-z0-9_.-]*)[ \t\r\n]*\)[ \t\r\n]*>[ \t\r\n]*(?<threshold>[0-9]{1,6})[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));
    private NumericAttributeAssertion? numericAttributeAssertion;
    private sealed record InnerAssertions(XName Container, XName Leaf, bool Count, bool Preceding);
    private InnerAssertions? boundedInnerAssertions { get; init; }
    private enum FiniteAssertionKind { AttributePresent, EmptySequence, ConditionalCount }
    private sealed record FiniteSequenceAssertion(FiniteAssertionKind Kind, XName Attribute, XName Particle,
        string? Conditional = null, string? Alternate = null, bool RequireChild = false);

    private const string FlagLiteral = """(?:'(?:[^']|'')*'|"(?:[^"]|"")*")""";
    private static readonly Lazy<Regex> ConditionalCountPattern = new(static () => new Regex(
        @"\A[ \t\r\n]*\([ \t\r\n]*@(?<first>" + AssertionLocalName + @")[ \t\r\n]*=[ \t\r\n]*(?<conditional>" + FlagLiteral +
        @")[ \t\r\n]+and[ \t\r\n]+count[ \t\r\n]*\([ \t\r\n]*\./(?<child>" + AssertionLocalName + @")[ \t\r\n]*\)[ \t\r\n]+(?<op>eq|gt)[ \t\r\n]+0[ \t\r\n]*\)" +
        @"[ \t\r\n]+or[ \t\r\n]+\([ \t\r\n]*@(?<second>" + AssertionLocalName + @")[ \t\r\n]*=[ \t\r\n]*(?<alternate>" + FlagLiteral + @")[ \t\r\n]*\)[ \t\r\n]*\z",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private ImmutableArray<FiniteSequenceAssertion> finiteSequenceAssertions = [];

    private static FiniteSequenceAssertion CompileFiniteSequenceAssertion(XElement assertion, NativeDeclaration attribute,
        NativeDeclaration particle, string targetNamespace, string defaultNamespace, bool isBase)
    {
        Attributes(assertion, "test", "xpathDefaultNamespace");
        var expression = (string?)assertion.Attribute("test") ?? "";
        Require(expression.Length <= 512, "Finite sequence assertion capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        Require(Elements(assertion).Count == 0 &&
            AssertionNamespace(assertion, targetNamespace, defaultNamespace).Length == 0,
            "Finite sequence assertion requires an empty default namespace and no children.",
            NativeDecimalUnsupportedReason.AssertionGrammar);
        if (!isBase && ConditionalCountPattern.Value.Match(expression) is { Success: true } match)
        {
            Require(match.Groups["first"].Value == attribute.Name && match.Groups["second"].Value == attribute.Name &&
                match.Groups["child"].Value == particle.Name,
                "Conditional assertion must reference the declared attribute and particle.", NativeDecimalUnsupportedReason.AssertionGrammar);
            static string Literal(string text) => text[1..^1].Replace(new string(text[0], 2), text[0].ToString(), StringComparison.Ordinal);
            return new FiniteSequenceAssertion(FiniteAssertionKind.ConditionalCount, attribute.ExpandedName, particle.ExpandedName,
                Literal(match.Groups["conditional"].Value), Literal(match.Groups["alternate"].Value), match.Groups["op"].Value == "gt");
        }
        expression = Collapse(expression);
        var attributeRef = $"@{attribute.Name}";
        var empty = $"count(./{particle.Name}) eq 0";
        var kind = (isBase, expression) switch
        {
            (true, _) when expression == attributeRef => FiniteAssertionKind.AttributePresent,
            (false, _) when expression == empty => FiniteAssertionKind.EmptySequence,
            _ => throw new NativeProfileException(NativeOutcome.Unsupported,
                "Finite sequence assertion is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar)
        };
        return new FiniteSequenceAssertion(kind, attribute.ExpandedName, particle.ExpandedName);
    }

    private bool assertEvenInnerCount { get; init; }

    private static bool HasEvenInnerCount(XElement sequence, XElement assertion, string defaultNamespace)
    {
        if (sequence.Name != Xs + "sequence" || Elements(sequence) is not [var reference] ||
            reference.Name != Xs + "element" || reference.Attribute("ref") is null ||
            (Collapse((string?)sequence.Attribute("maxOccurs") ?? "") != "unbounded" &&
             !IsUnboundedGlobalReference(reference)) ||
            assertion.Attribute("test") is not { Value.Length: <= 512 } test)
            return false;

        var child = ResolveTypeName(reference, "ref");
        var expression = Collapse(test.Value);
        if (child.NamespaceName.Length != 0 ||
            (expression != $"count({child.LocalName}) mod 2 = 0" &&
             expression != $"count({child.LocalName}) mod 2 eq 0"))
            return false;

        Require(Elements(assertion).Count == 0 &&
            AssertionNamespace(assertion, "", defaultNamespace).Length == 0 &&
            assertion.Attributes().All(a => a.IsNamespaceDeclaration || a.Name == "test" ||
                a.Name == "xpathDefaultNamespace" || a.Name == XName.Get("message", "http://saxon.sf.net/")),
            "Child count requires a local name and a supported assertion.", NativeDecimalUnsupportedReason.AssertionGrammar);
        return true;
    }

    private static InnerAssertions CompileBoundedInnerAssertions(XElement[] assertions, NativeDeclaration container,
        string targetNamespace, string defaultNamespace, CancellationToken token)
    {
        Require(assertions.Length <= 2, "Bounded inner assertion capacity exceeded.",
            NativeDecimalUnsupportedReason.RepresentationCapacity);
        var leaf = container.Container!.Children.Single();
        var countForm = $"count(.//{leaf.Name}) le 4";
        var precedingForm = $"not({container.Name}[preceding::{container.Name}[not({leaf.Name})]])";
        var count = false;
        var preceding = false;
        foreach (var assertion in assertions)
        {
            token.ThrowIfCancellationRequested();
            Attributes(assertion, "test", "xpathDefaultNamespace");
            var expression = (string?)assertion.Attribute("test") ?? "";
            Require(expression.Length <= 512, "Bounded inner assertion capacity exceeded.",
                NativeDecimalUnsupportedReason.RepresentationCapacity);
            Require(Elements(assertion).Count == 0 &&
                AssertionNamespace(assertion, targetNamespace, defaultNamespace).Length == 0,
                "Bounded inner assertions require an empty default namespace and no children.",
                NativeDecimalUnsupportedReason.AssertionGrammar);
            expression = Collapse(expression);
            if (expression == countForm && !count)
                count = true;
            else if (expression == precedingForm && !preceding)
                preceding = true;
            else
                Require(false, "Inner assertion is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        }
        return new InnerAssertions(container.ExpandedName, leaf.ExpandedName, count, preceding);
    }

    private static void AssessBoundedInnerAssertions(XElement element, InnerAssertions assertions, CancellationToken token)
    {
        var count = 0;
        var sawEmpty = false;
        var precedingValid = true;
        foreach (var container in element.Elements(assertions.Container))
        {
            token.ThrowIfCancellationRequested();
            var leaves = 0;
            foreach (var leaf in container.Elements(assertions.Leaf))
            {
                token.ThrowIfCancellationRequested();
                Require(!leaf.HasElements && leaf.Attributes().All(attribute => attribute.IsNamespaceDeclaration),
                    "Bounded inner assertions require text leaves without application attributes.",
                    NativeDecimalUnsupportedReason.DeclarationShape);
                leaves++;
            }
            count += leaves;
            precedingValid &= !sawEmpty;
            sawEmpty |= leaves == 0;
        }
        Check(!assertions.Count || count <= 4, "Inner descendant count assertion evaluated false.");
        Check(!assertions.Preceding || precedingValid, "Inner preceding assertion evaluated false.");
    }

    private bool rootDateCastability { get; init; }
    private static readonly Lazy<Regex> RootDateCastabilityPattern = new(static () => new Regex(
        """\A[ \t\r\n]*\.[ \t\r\n]+castable[ \t\r\n]+as[ \t\r\n]+(?<prefix>[A-Za-z_][A-Za-z0-9_.-]*):date[ \t\r\n]*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking));

    private static void CompileRootDateCastability(XElement assertion)
    {
        Attributes(assertion, "test");
        var expression = (string?)assertion.Attribute("test") ?? "";
        Require(expression.Length <= 512, "Date assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var match = RootDateCastabilityPattern.Value.Match(expression);
        Require(Elements(assertion).Count == 0 && match.Success &&
            assertion.GetNamespaceOfPrefix(match.Groups["prefix"].Value) == Xs,
            "Root date castability assertion is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
    }

    private static NumericAttributeAssertion CompileNumericAttributeAssertion(XElement assertion, NativeDeclaration requiredUse)
    {
        Attributes(assertion, "test");
        var expression = (string?)assertion.Attribute("test") ?? "";
        Require(expression.Length <= 512, "Attribute assertion capacity exceeded.", NativeDecimalUnsupportedReason.RepresentationCapacity);
        var comparison = AttributeComparisonPattern.Value.Match(expression);
        if (comparison.Success)
        {
            Require(Elements(assertion).Count == 0 && comparison.Groups["attribute"].Value == requiredUse.Name,
                "Comparison requires the required attribute.", NativeDecimalUnsupportedReason.AssertionGrammar);
            return new NumericAttributeAssertion(requiredUse.ExpandedName,
                int.Parse(comparison.Groups["threshold"].Value, NumberStyles.None, CultureInfo.InvariantCulture));
        }
        var match = AttributeDivisionPattern.Value.Match(expression);
        Require(Elements(assertion).Count == 0 && match.Success &&
            assertion.GetNamespaceOfPrefix(match.Groups["prefix"].Value) == Xs &&
            match.Groups["attribute"].Value == requiredUse.Name,
            "Attribute division assertion is outside the profile.", NativeDecimalUnsupportedReason.AssertionGrammar);
        var numerator = int.Parse(match.Groups["numerator"].Value, NumberStyles.None, CultureInfo.InvariantCulture);
        var threshold = int.Parse(match.Groups["threshold"].Value, NumberStyles.None, CultureInfo.InvariantCulture);
        Require(numerator > 0 && threshold > 0, "Attribute division requires positive literals.",
            NativeDecimalUnsupportedReason.AssertionGrammar);
        return new NumericAttributeAssertion(requiredUse.ExpandedName, threshold, numerator);
    }

    private ImmutableArray<NativeStructuralAssertion> structuralAssertions=[];
    internal ImmutableArray<NativeStructuralAssertion> StructuralAssertions=>structuralAssertions;
    private static bool IsStructuralAssertion(XElement element)
    {
        var text=(string?)element.Attribute("test");if(text is null)return false;
        if(text.Length>512)return text.Contains("namespace-uri",StringComparison.Ordinal);
        var unquoted=System.Text.RegularExpressions.Regex.Replace(text,"'(?:''|[^'])*'|\"(?:\"\"|[^\"])*\"", " ",System.Text.RegularExpressions.RegexOptions.CultureInvariant,TimeSpan.FromSeconds(1));
        return System.Text.RegularExpressions.Regex.IsMatch(unquoted,@"(?:^|[^\w.:-])(?:[A-Za-z_][\w.-]*:)?namespace-uri\s*\(",System.Text.RegularExpressions.RegexOptions.CultureInvariant,TimeSpan.FromSeconds(1));
    }
    private static ImmutableArray<NativeStructuralAssertion> CompileStructuralAssertions(IEnumerable<XElement> elements,string targetNamespace,string defaultNamespace,CancellationToken token, XName? descendantLeaf = null, int expectedCount = 1, XName? countedAttribute = null)
    {
        var result=ImmutableArray.CreateBuilder<NativeStructuralAssertion>();
        foreach(var element in elements)
        {
            token.ThrowIfCancellationRequested();Require(element.Name==Xs+"assert","Expected structural assertion.",NativeDecimalUnsupportedReason.AssertionGrammar);
            Attributes(element,"test","xpathDefaultNamespace");Require(Elements(element).Count==0,"Assertion children excluded.",NativeDecimalUnsupportedReason.AssertionGrammar);
            var text=(string?)element.Attribute("test");Require(text is not null,"Assertion expression required.",NativeDecimalUnsupportedReason.AssertionGrammar);
            var ns=ImmutableDictionary.CreateBuilder<string,string>(StringComparer.Ordinal);ns["xml"]=XNamespace.Xml.NamespaceName;
            foreach(var scope in element.AncestorsAndSelf().Reverse())foreach(var a in scope.Attributes().Where(a=>a.IsNamespaceDeclaration))ns[a.Name.LocalName=="xmlns"?"":a.Name.LocalName]=a.Value;
            result.Add(NativeStructuralAssertion.Compile(text!,ns.ToImmutable(),AssertionNamespace(element,targetNamespace,defaultNamespace),element.BaseUri,descendantLeaf,expectedCount,countedAttribute));
            Require(result.Count<=8,"Structural assertion capacity exceeded.",NativeDecimalUnsupportedReason.RepresentationCapacity);
        }
        return result.ToImmutable();
    }
    private void AssessStructuralAssertions(XElement element,CancellationToken token)
    {
        var context=new NativeStructuralAssertion.Context(element);
        foreach(var assertion in structuralAssertions){token.ThrowIfCancellationRequested();Check(assertion.Evaluate(context),"Structural assertion evaluated false.");}
        if (boundedInnerAssertions is { } inner)
            AssessBoundedInnerAssertions(element, inner, token);
        foreach (var assertion in finiteSequenceAssertions)
        {
            token.ThrowIfCancellationRequested();
            var attribute = element.Attribute(assertion.Attribute);
            var passed = assertion.Kind switch
            {
                FiniteAssertionKind.AttributePresent => attribute is not null,
                FiniteAssertionKind.EmptySequence => element.Element(assertion.Particle) is null,
                FiniteAssertionKind.ConditionalCount => attribute is not null &&
                    (attribute.Value == assertion.Alternate || attribute.Value == assertion.Conditional &&
                        (element.Element(assertion.Particle) is not null) == assertion.RequireChild),
                _ => false
            };
            Check(passed, "Finite sequence assertion evaluated false.");
        }
        if (rootDateCastability)
        {
            token.ThrowIfCancellationRequested();
            _ = NativeDateParser.Parse(element.Value);
        }
        if (numericAttributeAssertion is { } numeric)
        {
            token.ThrowIfCancellationRequested();
            var value = element.Attribute(numeric.Attribute);
            Check(value is not null, "Assertion attribute is missing.");
            if (numeric.Numerator is not int numerator)
            {
                // General comparison atomizes the implicit attribute and converts it to xs:double.
                var number = NativeFloatingValue.Parse(value!.Value, NativeFloatingKind.Double, 256);
                Check(number.Number > numeric.Threshold, "Attribute comparison evaluated false.");
                return;
            }
            var divisor = NativeIntegerFacets.ParseValue(value!.Value, limits, NativeOutcome.Invalid);
            Check(!divisor.IsZero, "Attribute division assertion divides by zero.");
            Check(divisor.Sign > 0 && numerator > divisor * numeric.Threshold,
                "Attribute division assertion evaluated false.");
        }
    }
}
