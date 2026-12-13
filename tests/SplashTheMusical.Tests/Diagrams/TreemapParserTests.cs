using SplashTheMusical.Diagrams.Treemap;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>@mermaid-js/parser</c>'s <c>parse("treemap", ...)</c>, the parser of mermaid 12.3.0.</summary>
public class TreemapParserTests
{
	[VerifyTest]
	[Row("treemap")]
	[Row("treemap-beta\n\"A\"\n")]
	[Row("treemap\n\"A\"\n  \"B\": 1,234.5:::xy\n  classDef xy fill:red;\n")]
	[Row("treemap\n\"A\"   \n\"B\": 1_0\n")]
	[Row("treemap\n\"A\" \"B\": 1\n")]
	[Row("treemap \"A\": 1 \"B\": 2\n")]
	[Row("treemap\n\"A\": .\n")]
	[Row("treemap\n\"A\": 1.2.3\n")]
	[Row("treemap\n'A b' , 3\n")]
	[Row("treemap\n\"A\nB\": 1\n")]
	[Row("treemap\n\"\" : 1\n")]
	[Row("treemap title  Hello  world \n\"A\"\n")]
	[Row("treemap\n  title X\n\"A\"\n")]
	[Row("treemap\nclassDef ab\n\"X\"\n")]
	[Row("treemap\nclassDef ab;\n")]
	[Row("treemap\r\n\"A\"\r\n  \"B\": 2\r\n")]
	[Row("treemap\n  %% a comment\n\"A\"\n  \"B\": 2%% a comment\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("treemapx\n\"A\"\n")]
	[Row("treemap\n\"A\"  \n  \"B\": 2\n")]
	[Row("treemap\n\"A\"\n  \"B\": 2\n  ")]
	[Row("treemap\n\"A\": 1 %% a comment\n")]
	[Row("treemap-beta\n\"A\":::titleX\n")]
	[Row("treemap\n\"A\":::\n")]
	[Row("treemap\n\"A\" : 20 :::cls\n")]
	[Row("treemap\n\"a\\\"b\"\n")]
	[Row("treemap\n\"A\":1e5\n")]
	[Row("treemap\n\"A\": -1\n")]
	[Row("treemap\n\"A\": ,\n")]
	[Row("treemap\n\"A\": _5\n")]
	[Row("treemap\nA\n")]
	[Row("treemap\nclass myNode myClass\n")]
	[Row("treemap\nclassDef x fill:red\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void BuildsTheTreeFromTheIndentation()
	{
		var document = Parse("treemap-beta\n\"A\"\n  \"B\": 1\n  \"C\"\n    \"D\": 2\n  \"E\": 3\n\"F\"\n");

		document.Beta.Should().BeTrue();
		Lines(document).Should().Equal(["A", "A/B 1", "A/C", "A/C/D 2", "A/E 3", "F"]);
	}

	[VerifyTest]
	public void GivesANodeBelowALeafToTheLeafsSection()
	{
		Lines(Parse("treemap\n\"A\"\n  \"B\": 1\n    \"C\": 2\n")).Should().Equal(["A", "A/B 1", "A/C 2"]);
	}

	[VerifyTest]
	public void ComparesIndentationsByLength()
	{
		Lines(Parse("treemap\n  \"A\"\n      \"B\"\n    \"C\": 1\n\t\"D\": 2\n")).Should().Equal(["A", "A/B", "A/C 1", "D 2"]);
	}

	[VerifyTest]
	public void TakesTheSpaceAtALinesEndAsTheNextRowsIndentation()
	{
		Lines(Parse("treemap\n\"A\"   \n\"B\": 1\n")).Should().Equal(["A", "A/B 1"]);
		Lines(Parse("treemap\n\"A\" \"B\": 1\n")).Should().Equal(["A", "A/B 1"]);
	}

	[VerifyTest]
	[Row("1,234.5", 1234.5)]
	[Row("1_0", 1)]
	[Row("1.2.3", 1.2)]
	[Row("00012.50", 12.5)]
	[Row(".5", 0.5)]
	[Row("5.", 5)]
	[Row("1.2,3", 1.23)]
	public void ReadsAValueAsParseFloatDoes(string text, double value)
	{
		Parse($"treemap\n\"A\": {text}\n").Nodes[0].Value.Should().Be(value);
	}

	[VerifyTest]
	public void ReadsAValueWithoutDigitsAsNaN()
	{
		double.IsNaN(Parse("treemap\n\"A\": .\n").Nodes[0].Value!.Value).Should().BeTrue();
	}

	[VerifyTest]
	public void ReadsNamesAndClassesAsWritten()
	{
		var document = Parse("treemap\n'say \"hi\"':::big\n  \"a #35; &amp;\": 1:::_x\n");

		document.Nodes[0].Name.Should().Be("say \"hi\"");
		document.Nodes[0].ClassName.Should().Be("big");
		document.Nodes[0].Value.Should().NotHaveValue();
		document.Nodes[0].Children[0].Name.Should().Be("a #35; &amp;");
		document.Nodes[0].Children[0].ClassName.Should().Be("_x");
	}

	[VerifyTest]
	public void ReadsClassDefsAsTheValueConverterDoes()
	{
		var document = Parse("treemap\n\"A\"\nclassDef ab fill:#f00,stroke:blue  ;\n  classDef ab color:red\nclassDef cd;\nclassDef ef\n\"X\": 1\n");

		document.ClassDefs.Select(c => (c.Name, c.Styles)).Should().Equal([("ab", "fill:#f00,stroke:blue  "), ("ab", "color:red"), ("cd", ""), ("ef", "\"X\": 1")]);
		Lines(document).Should().Equal(["A"]);
	}

	[VerifyTest]
	public void KeepsTheLastTitleAndTheAccessibilityStatements()
	{
		var document = Parse("treemap title a\n\"A\"\n  title  b  c\n  accTitle: a  title\n  accDescr {\n    one\n\n    two\n  }\n");

		document.DiagramTitle.Should().Be("b c");
		document.AccessibilityTitle.Should().Be("a title");
		document.AccessibilityDescription.Should().Be("one\ntwo");
		document.Beta.Should().BeFalse();
	}

	[VerifyTest]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("treemap\n\"A\":-1", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed: Lexer error on line 2, column 5: unexpected character: ->-<- at offset: 12, skipped 1 characters.");
	}

	[VerifyTest]
	public void AParseErrorNamesTheToken()
	{
		Mermaid.Default.TryParse("treemap\n\"A\":::1\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed:  Parse error on line 2, column 7: Expecting token of type 'ID2' but found `1`.");
	}

	private static TreemapDocument Parse(string source) => (TreemapDocument)Mermaid.Default.Parse(source);

	/// <summary>Each node as its path of names, with the value of a leaf.</summary>
	private static List<string> Lines(TreemapDocument document)
	{
		var lines = new List<string>();
		Walk(document.Nodes, "");
		return lines;

		void Walk(List<TreemapNode> nodes, string trail)
		{
			foreach (var node in nodes)
			{
				var path = trail + node.Name;
				lines.Add(node.Value is { } value ? $"{path} {value.ToString(System.Globalization.CultureInfo.InvariantCulture)}" : path);
				Walk(node.Children, path + "/");
			}
		}
	}
}
