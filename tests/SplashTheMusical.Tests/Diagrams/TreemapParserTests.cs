using AwesomeAssertions;
using SplashTheMusical.Diagrams.Treemap;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The cases of <c>@mermaid-js/parser</c>'s <c>parse("treemap", ...)</c>, the parser of mermaid 12.3.0.</summary>
public class TreemapParserTests
{
	[Test]
	[Arguments("treemap")]
	[Arguments("treemap-beta\n\"A\"\n")]
	[Arguments("treemap\n\"A\"\n  \"B\": 1,234.5:::xy\n  classDef xy fill:red;\n")]
	[Arguments("treemap\n\"A\"   \n\"B\": 1_0\n")]
	[Arguments("treemap\n\"A\" \"B\": 1\n")]
	[Arguments("treemap \"A\": 1 \"B\": 2\n")]
	[Arguments("treemap\n\"A\": .\n")]
	[Arguments("treemap\n\"A\": 1.2.3\n")]
	[Arguments("treemap\n'A b' , 3\n")]
	[Arguments("treemap\n\"A\nB\": 1\n")]
	[Arguments("treemap\n\"\" : 1\n")]
	[Arguments("treemap title  Hello  world \n\"A\"\n")]
	[Arguments("treemap\n  title X\n\"A\"\n")]
	[Arguments("treemap\nclassDef ab\n\"X\"\n")]
	[Arguments("treemap\nclassDef ab;\n")]
	[Arguments("treemap\r\n\"A\"\r\n  \"B\": 2\r\n")]
	[Arguments("treemap\n  %% a comment\n\"A\"\n  \"B\": 2%% a comment\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Verify(Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("treemapx\n\"A\"\n")]
	[Arguments("treemap\n\"A\"  \n  \"B\": 2\n")]
	[Arguments("treemap\n\"A\"\n  \"B\": 2\n  ")]
	[Arguments("treemap\n\"A\": 1 %% a comment\n")]
	[Arguments("treemap-beta\n\"A\":::titleX\n")]
	[Arguments("treemap\n\"A\":::\n")]
	[Arguments("treemap\n\"A\" : 20 :::cls\n")]
	[Arguments("treemap\n\"a\\\"b\"\n")]
	[Arguments("treemap\n\"A\":1e5\n")]
	[Arguments("treemap\n\"A\": -1\n")]
	[Arguments("treemap\n\"A\": ,\n")]
	[Arguments("treemap\n\"A\": _5\n")]
	[Arguments("treemap\nA\n")]
	[Arguments("treemap\nclass myNode myClass\n")]
	[Arguments("treemap\nclassDef x fill:red\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	public void BuildsTheTreeFromTheIndentation()
	{
		var document = Parse("treemap-beta\n\"A\"\n  \"B\": 1\n  \"C\"\n    \"D\": 2\n  \"E\": 3\n\"F\"\n");

		Verify(() => document.Beta);
		Lines(document).Should().Equal("A", "A/B 1", "A/C", "A/C/D 2", "A/E 3", "F");
	}

	[Test]
	public void GivesANodeBelowALeafToTheLeafsSection()
	{
		Lines(Parse("treemap\n\"A\"\n  \"B\": 1\n    \"C\": 2\n")).Should().Equal("A", "A/B 1", "A/C 2");
	}

	[Test]
	public void ComparesIndentationsByLength()
	{
		Lines(Parse("treemap\n  \"A\"\n      \"B\"\n    \"C\": 1\n\t\"D\": 2\n")).Should().Equal("A", "A/B", "A/C 1", "D 2");
	}

	[Test]
	public void TakesTheSpaceAtALinesEndAsTheNextRowsIndentation()
	{
		Lines(Parse("treemap\n\"A\"   \n\"B\": 1\n")).Should().Equal("A", "A/B 1");
		Lines(Parse("treemap\n\"A\" \"B\": 1\n")).Should().Equal("A", "A/B 1");
	}

	[Test]
	[Arguments("1,234.5", 1234.5)]
	[Arguments("1_0", 1)]
	[Arguments("1.2.3", 1.2)]
	[Arguments("00012.50", 12.5)]
	[Arguments(".5", 0.5)]
	[Arguments("5.", 5)]
	[Arguments("1.2,3", 1.23)]
	public void ReadsAValueAsParseFloatDoes(string text, double value)
	{
		Verify(() => Parse($"treemap\n\"A\": {text}\n").Nodes[0].Value == value);
	}

	[Test]
	public void ReadsAValueWithoutDigitsAsNaN()
	{
		Verify(() => double.IsNaN(Parse("treemap\n\"A\": .\n").Nodes[0].Value!.Value));
	}

	[Test]
	public void ReadsNamesAndClassesAsWritten()
	{
		var document = Parse("treemap\n'say \"hi\"':::big\n  \"a #35; &amp;\": 1:::_x\n");

		Verify(() => document.Nodes[0].Name == "say \"hi\"");
		Verify(() => document.Nodes[0].ClassName == "big");
		Verify(() => document.Nodes[0].Value == null);
		Verify(() => document.Nodes[0].Children[0].Name == "a #35; &amp;");
		Verify(() => document.Nodes[0].Children[0].ClassName == "_x");
	}

	[Test]
	public void ReadsClassDefsAsTheValueConverterDoes()
	{
		var document = Parse("treemap\n\"A\"\nclassDef ab fill:#f00,stroke:blue  ;\n  classDef ab color:red\nclassDef cd;\nclassDef ef\n\"X\": 1\n");

		document.ClassDefs.Select(c => (c.Name, c.Styles)).Should().Equal(("ab", "fill:#f00,stroke:blue  "), ("ab", "color:red"), ("cd", ""), ("ef", "\"X\": 1"));
		Lines(document).Should().Equal("A");
	}

	[Test]
	public void KeepsTheLastTitleAndTheAccessibilityStatements()
	{
		var document = Parse("treemap title a\n\"A\"\n  title  b  c\n  accTitle: a  title\n  accDescr {\n    one\n\n    two\n  }\n");

		Verify(() => document.DiagramTitle == "b c");
		Verify(() => document.AccessibilityTitle == "a title");
		Verify(() => document.AccessibilityDescription == "one\ntwo");
		Verify(() => !document.Beta);
	}

	[Test]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("treemap\n\"A\":-1", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Parsing failed: Lexer error on line 2, column 5: unexpected character: ->-<- at offset: 12, skipped 1 characters.");
	}

	[Test]
	public void AParseErrorNamesTheToken()
	{
		Mermaid.Default.TryParse("treemap\n\"A\":::1\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Parsing failed:  Parse error on line 2, column 7: Expecting token of type 'ID2' but found `1`.");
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
