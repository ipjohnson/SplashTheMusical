using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("cynefin", ...)</c>, the parser of mermaid 12.3.0.</summary>
public class CynefinParserTests
{
	[VerifyTest]
	[Row("cynefin-beta")]
	[Row("cynefin-beta:")]
	[Row("cynefin-beta:complex \"a\"")]
	[Row("cynefin-beta complex \"a\" \"b\" clear \"c\"")]
	[Row("cynefin-beta\ncomplex --> clear")]
	[Row("cynefin-beta\ncomplex-->clear:\"x\"\nclear")]
	[Row("cynefin-beta\ncomplex \"a\"\ncomplex \"b\"\nclear \"c\"")]
	[Row("cynefin-beta\ncomplex --> complex : \"\"")]
	[Row("cynefin-beta\ncomplex\n\n\n\"a\"\n\n\"b\"")]
	[Row("cynefin-beta title x\ncomplex")]
	[Row("cynefin-beta\ncomplex title x")]
	[Row("cynefin-beta\ncomplex \"a\" title x\nclear")]
	[Row("cynefin-beta\naccTitle: x \"a\"")]
	[Row("cynefin-beta\nclear 'it''s'")]
	[Row("cynefin-beta\nconfusion \"x\"")]
	[Row("cynefin-beta %% c\nclear")]
	[Row("cynefin-beta\nclear --> chaotic : \"x\ny\"\nclear \"a\nb\"")]
	[Row("\n\ncynefin-beta\r\n  complex\r\n    \"a\"\r\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("cynefin-beta\ncomplexity \"a\"")]
	[Row("cynefin-beta\nComplex")]
	[Row("cynefin-beta\n\"a\"")]
	[Row("cynefin-beta\n:")]
	[Row("cynefin-beta cynefin-beta")]
	[Row("cynefin-beta\ncomplex -->\nclear")]
	[Row("cynefin-beta\ncomplex --> clear :")]
	[Row("cynefin-beta\ncomplex --> clear : \"x\" clear")]
	[Row("cynefin-beta\nclear --> chaotic : \"x\" \"y\"")]
	[Row("cynefin-beta\nclear-->chaotic\"x\"")]
	[Row("cynefin-beta\ncomplex --> clear\n--> chaotic")]
	[Row("cynefin-beta\nclear 'a\\\\'b'")]
	[Row("cynefin-beta\naccDescr {x} \"a\"")]
	[Row("cynefin-beta\nclear \"a\\\nb\"")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void ReadsTheBlocksAndTransitionsAsWritten()
	{
		var document = Parse("cynefin-beta\n  title  x   y  %% c\n  complex\n    \"a\" 'b\\nc\\q\\\"d'\n  clear\n  complex \"e\"\n  complex --> clear : \"f\"\n  clear --> clear\n  chaotic --> confusion : \"\"\n");

		document.DiagramTitle.Should().Be("x y");
		document.Domains.Select(d => (d.Domain, string.Join('|', d.Items))).Should().Equal(
			[(CynefinDomain.Complex, "a|b\ncq\"d"),
			(CynefinDomain.Clear, ""),
			(CynefinDomain.Complex, "e")]);
		document.Transitions.Select(t => (t.From, t.To, t.Label)).Should().Equal(
			[(CynefinDomain.Complex, CynefinDomain.Clear, "f"),
			(CynefinDomain.Clear, CynefinDomain.Clear, null),
			(CynefinDomain.Chaotic, CynefinDomain.Confusion, "")]);
	}

	[VerifyTest]
	public void KeepsTheLastTitleAndAnEmptyOne()
	{
		Parse("cynefin-beta title a\n title b\n").DiagramTitle.Should().Be("b");
		Parse("cynefin-beta title a\ntitle\n").DiagramTitle.Should().Be("");
		Parse("cynefin-beta\n").DiagramTitle.Should().BeNull();
	}

	[VerifyTest]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("cynefin-beta\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\nclear \"a\"\n");

		document.AccessibilityTitle.Should().Be("a title");
		document.AccessibilityDescription.Should().Be("one\ntwo lines");
	}

	[VerifyTest]
	public void KeepsTheSourcesEntityCodes()
	{
		var document = Parse("cynefin-beta\nclear \"b #35; &amp;\"\n");

		document.Domains[0].Items[0].Should().Be("b #35; &amp;");
	}

	[VerifyTest]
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
