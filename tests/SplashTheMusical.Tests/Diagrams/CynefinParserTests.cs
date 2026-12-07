using AwesomeAssertions;
using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("cynefin", ...)</c>, the parser of mermaid 12.3.0.</summary>
public class CynefinParserTests
{
	[Test]
	[Arguments("cynefin-beta")]
	[Arguments("cynefin-beta:")]
	[Arguments("cynefin-beta:complex \"a\"")]
	[Arguments("cynefin-beta complex \"a\" \"b\" clear \"c\"")]
	[Arguments("cynefin-beta\ncomplex --> clear")]
	[Arguments("cynefin-beta\ncomplex-->clear:\"x\"\nclear")]
	[Arguments("cynefin-beta\ncomplex \"a\"\ncomplex \"b\"\nclear \"c\"")]
	[Arguments("cynefin-beta\ncomplex --> complex : \"\"")]
	[Arguments("cynefin-beta\ncomplex\n\n\n\"a\"\n\n\"b\"")]
	[Arguments("cynefin-beta title x\ncomplex")]
	[Arguments("cynefin-beta\ncomplex title x")]
	[Arguments("cynefin-beta\ncomplex \"a\" title x\nclear")]
	[Arguments("cynefin-beta\naccTitle: x \"a\"")]
	[Arguments("cynefin-beta\nclear 'it''s'")]
	[Arguments("cynefin-beta\nconfusion \"x\"")]
	[Arguments("cynefin-beta %% c\nclear")]
	[Arguments("cynefin-beta\nclear --> chaotic : \"x\ny\"\nclear \"a\nb\"")]
	[Arguments("\n\ncynefin-beta\r\n  complex\r\n    \"a\"\r\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	[Arguments("cynefin-beta\ncomplexity \"a\"")]
	[Arguments("cynefin-beta\nComplex")]
	[Arguments("cynefin-beta\n\"a\"")]
	[Arguments("cynefin-beta\n:")]
	[Arguments("cynefin-beta cynefin-beta")]
	[Arguments("cynefin-beta\ncomplex -->\nclear")]
	[Arguments("cynefin-beta\ncomplex --> clear :")]
	[Arguments("cynefin-beta\ncomplex --> clear : \"x\" clear")]
	[Arguments("cynefin-beta\nclear --> chaotic : \"x\" \"y\"")]
	[Arguments("cynefin-beta\nclear-->chaotic\"x\"")]
	[Arguments("cynefin-beta\ncomplex --> clear\n--> chaotic")]
	[Arguments("cynefin-beta\nclear 'a\\\\'b'")]
	[Arguments("cynefin-beta\naccDescr {x} \"a\"")]
	[Arguments("cynefin-beta\nclear \"a\\\nb\"")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[Test]
	public void ReadsTheBlocksAndTransitionsAsWritten()
	{
		var document = Parse("cynefin-beta\n  title  x   y  %% c\n  complex\n    \"a\" 'b\\nc\\q\\\"d'\n  clear\n  complex \"e\"\n  complex --> clear : \"f\"\n  clear --> clear\n  chaotic --> confusion : \"\"\n");

		document.DiagramTitle.Should().Be("x y");
		document.Domains.Select(d => (d.Domain, string.Join('|', d.Items))).Should().Equal(
			(CynefinDomain.Complex, "a|b\ncq\"d"),
			(CynefinDomain.Clear, ""),
			(CynefinDomain.Complex, "e"));
		document.Transitions.Select(t => (t.From, t.To, t.Label)).Should().Equal(
			(CynefinDomain.Complex, CynefinDomain.Clear, "f"),
			(CynefinDomain.Clear, CynefinDomain.Clear, null),
			(CynefinDomain.Chaotic, CynefinDomain.Confusion, ""));
	}

	[Test]
	public void KeepsTheLastTitleAndAnEmptyOne()
	{
		Parse("cynefin-beta title a\n title b\n").DiagramTitle.Should().Be("b");
		Parse("cynefin-beta title a\ntitle\n").DiagramTitle.Should().Be("");
		Parse("cynefin-beta\n").DiagramTitle.Should().BeNull();
	}

	[Test]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("cynefin-beta\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\nclear \"a\"\n");

		document.AccessibilityTitle.Should().Be("a title");
		document.AccessibilityDescription.Should().Be("one\ntwo lines");
	}

	[Test]
	public void KeepsTheSourcesEntityCodes()
	{
		var document = Parse("cynefin-beta\nclear \"b #35; &amp;\"\n");

		document.Domains[0].Items[0].Should().Be("b #35; &amp;");
	}

	[Test]
	public void ReportsTheErrorAsMermaidParseErrorDoes()
	{
		Mermaid.Default.TryParse("cynefin-beta\n\"a\"", out _, out var diagnostics).Should().BeFalse();
		diagnostics.Single().Message.Should().Be("Parsing failed:  Parse error on line 2, column 1: Expecting end of file but found `\"a\"`.");
	}

	private static CynefinDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue($"{string.Join('\n', diagnostics.Select(d => d.Message))}");
		return (CynefinDocument)document!;
	}
}
