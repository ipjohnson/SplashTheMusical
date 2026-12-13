using SplashTheMusical.Diagrams.Pie;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("pie", ...)</c>, the parser of mermaid 12.3.0.</summary>
public class PieParserTests
{
	[VerifyTest]
	[Row("pie")]
	[Row("pie \"a\": 1\n")]
	[Row("pie\n\"a\": -0\n")]
	[Row("pie\n'a': 1\n")]
	[Row("pie\n\"a\" : 1 %% a comment\n")]
	[Row("pie\n\"\": 1\n")]
	[Row("pie\n\"a\": 1")]
	[Row("pie\r\n  \"a\" :\t1\r\n")]
	[Row("pie\n\"a\":1\ntitle x\n\"b\":2\n")]
	[Row("pie\n%%{init: {\"theme\": \"dark\"}}%%\n\"a\": 1\n")]
	[Row("pie\n---\n---\n---\n\"a\": 1\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("pie\n\"a\": 1 \"b\": 2\n")]
	[Row("pie\nshowData\n")]
	[Row("pie showData showData\n")]
	[Row("pie\n\"a\": 1.\n")]
	[Row("pie\n\"a\": 12.\n")]
	[Row("pie\n\"a\": 1.5.3\n")]
	[Row("pie\n\"a\": 1.25.\n")]
	[Row("pie\n\"a\": 007\n")]
	[Row("pie\n\"a\": .5\n")]
	[Row("pie\n\"a\": 1e5\n")]
	[Row("pie\na: 1\n")]
	[Row("pie\"a\":1\n")]
	[Row("pie\n\"a\\\nb\": 1\n")]
	[Row("pie\n\"a\": 1\n\"b\"\n")]
	[Row("pie\n\"a\" 1\n")]
	[Row("pie\n  accDescr {\n  x\n  }\"a\":1\n")]
	[Row("pies")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void ReadsShowDataTheTitleAndTheSections()
	{
		var document = Parse("pie showData title  x   y  %% c\n\"a\": 1\n  \"b\\nc\\q\\\"d\" : 0.5\n\"a\": 2\n");

		document.ShowData.Should().BeTrue();
		document.DiagramTitle.Should().Be("x y");
		document.Sections.Select(s => (s.Label, s.Value)).Should().Equal([("a", 1), ("b\ncq\"d", 0.5), ("a", 2)]);
	}

	[VerifyTest]
	public void KeepsTheLastTitleAndAnEmptyOne()
	{
		Parse("pie title a\n title b\n").DiagramTitle.Should().Be("b");
		Parse("pie title a\ntitle\n").DiagramTitle.Should().Be("");
		Parse("pie\n").DiagramTitle.Should().BeNull();
	}

	[VerifyTest]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("pie\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\n\"a\": 1\n");

		document.AccessibilityTitle.Should().Be("a title");
		document.AccessibilityDescription.Should().Be("one\ntwo lines");
	}

	[VerifyTest]
	public void KeepsALiteralLineBreakInALabelAndReadsTheSourcesEntityCodes()
	{
		var document = Parse("pie\n\"a\r\nb #35; &amp;\": 1\n");

		document.Sections[0].Label.Should().Be("a\nb #35; &amp;");
	}

	[VerifyTest]
	public void ReadsLongNumbersAsJavaScriptDoes()
	{
		var huge = "1" + new string('0', 400);
		var document = Parse($"pie\n\"a\": {huge}\n\"b\": 0.1000000000000000055511151231257827\n");

		double.IsPositiveInfinity(document.Sections[0].Value).Should().BeTrue();
		document.Sections[1].Value.Should().Be(0.1);
	}

	[VerifyTest]
	public void RefusesANegativeValueAsPieDbDoes()
	{
		Mermaid.Default.TryParse("pie\n\"dogs\" : -60.67\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("\"dogs\" has invalid value: -60.67. Negative values are not allowed in pie charts. All slice values must be >= 0.");
	}

	[VerifyTest]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("pie\n\"a\": 1.25.\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().StartWith("Parsing failed: Lexer error on line 2, column 9: unexpected character: ->5<- at offset: 12, skipped 2 characters.");
	}

	[VerifyTest]
	public void AParseErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("pie\nshowData\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed:  Parse error on line 2, column 1: Expecting token of type 'EOF' but found `showData`.");
	}

	private static PieDocument Parse(string source) => (PieDocument)Mermaid.Default.Parse(source);
}
