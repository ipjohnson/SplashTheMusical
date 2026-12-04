using AwesomeAssertions;
using SplashTheMusical.Diagrams.Pie;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("pie", ...)</c>, the parser of mermaid 12.3.0.</summary>
public class PieParserTests
{
	[Test]
	[Arguments("pie")]
	[Arguments("pie \"a\": 1\n")]
	[Arguments("pie\n\"a\": -0\n")]
	[Arguments("pie\n'a': 1\n")]
	[Arguments("pie\n\"a\" : 1 %% a comment\n")]
	[Arguments("pie\n\"\": 1\n")]
	[Arguments("pie\n\"a\": 1")]
	[Arguments("pie\r\n  \"a\" :\t1\r\n")]
	[Arguments("pie\n\"a\":1\ntitle x\n\"b\":2\n")]
	[Arguments("pie\n%%{init: {\"theme\": \"dark\"}}%%\n\"a\": 1\n")]
	[Arguments("pie\n---\n---\n---\n\"a\": 1\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Verify(Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("pie\n\"a\": 1 \"b\": 2\n")]
	[Arguments("pie\nshowData\n")]
	[Arguments("pie showData showData\n")]
	[Arguments("pie\n\"a\": 1.\n")]
	[Arguments("pie\n\"a\": 12.\n")]
	[Arguments("pie\n\"a\": 1.5.3\n")]
	[Arguments("pie\n\"a\": 1.25.\n")]
	[Arguments("pie\n\"a\": 007\n")]
	[Arguments("pie\n\"a\": .5\n")]
	[Arguments("pie\n\"a\": 1e5\n")]
	[Arguments("pie\na: 1\n")]
	[Arguments("pie\"a\":1\n")]
	[Arguments("pie\n\"a\\\nb\": 1\n")]
	[Arguments("pie\n\"a\": 1\n\"b\"\n")]
	[Arguments("pie\n\"a\" 1\n")]
	[Arguments("pie\n  accDescr {\n  x\n  }\"a\":1\n")]
	[Arguments("pies")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	public void ReadsShowDataTheTitleAndTheSections()
	{
		var document = Parse("pie showData title  x   y  %% c\n\"a\": 1\n  \"b\\nc\\q\\\"d\" : 0.5\n\"a\": 2\n");

		Verify(() => document.ShowData);
		Verify(() => document.DiagramTitle == "x y");
		document.Sections.Select(s => (s.Label, s.Value)).Should().Equal(("a", 1), ("b\ncq\"d", 0.5), ("a", 2));
	}

	[Test]
	public void KeepsTheLastTitleAndAnEmptyOne()
	{
		Verify(() => Parse("pie title a\n title b\n").DiagramTitle == "b");
		Verify(() => Parse("pie title a\ntitle\n").DiagramTitle == "");
		Verify(() => Parse("pie\n").DiagramTitle == null);
	}

	[Test]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("pie\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\n\"a\": 1\n");

		Verify(() => document.AccessibilityTitle == "a title");
		Verify(() => document.AccessibilityDescription == "one\ntwo lines");
	}

	[Test]
	public void KeepsALiteralLineBreakInALabelAndReadsTheSourcesEntityCodes()
	{
		var document = Parse("pie\n\"a\r\nb #35; &amp;\": 1\n");

		Verify(() => document.Sections[0].Label == "a\nb #35; &amp;");
	}

	[Test]
	public void ReadsLongNumbersAsJavaScriptDoes()
	{
		var huge = "1" + new string('0', 400);
		var document = Parse($"pie\n\"a\": {huge}\n\"b\": 0.1000000000000000055511151231257827\n");

		Verify(() => double.IsPositiveInfinity(document.Sections[0].Value));
		Verify(() => document.Sections[1].Value == 0.1);
	}

	[Test]
	public void RefusesANegativeValueAsPieDbDoes()
	{
		Mermaid.Default.TryParse("pie\n\"dogs\" : -60.67\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "\"dogs\" has invalid value: -60.67. Negative values are not allowed in pie charts. All slice values must be >= 0.");
	}

	[Test]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("pie\n\"a\": 1.25.\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message.StartsWith("Parsing failed: Lexer error on line 2, column 9: unexpected character: ->5<- at offset: 12, skipped 2 characters.", StringComparison.Ordinal));
	}

	[Test]
	public void AParseErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("pie\nshowData\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Parsing failed:  Parse error on line 2, column 1: Expecting token of type 'EOF' but found `showData`.");
	}

	private static PieDocument Parse(string source) => (PieDocument)Mermaid.Default.Parse(source);
}
