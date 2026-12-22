using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class SourceClassifierTests
{
	/// <summary>A flowchart with shapes, arrows, edge text, a pipe label, a class, an edge id, a shape block and each statement with a reader of its own.</summary>
	internal const string Flowchart = """
		flowchart LR
		  A[Start] --> B{Is it?}
		  B -->|Yes| C(("Done"))
		  B -. maybe .-> D>Flag]:::warn
		  C e1@==> E@{ shape: rect, label: "End", w: 60 }
		  %% a comment
		  subgraph one [Group]
		    direction TB
		    D & E --- F
		  end
		  classDef warn fill:#f96,stroke-width:2px
		  style F color:red
		  linkStyle 0 stroke:#333
		  click A href "https://example.com" _blank
		""";

	/// <summary>A mockup with flow collections, a style block, selectors, attributes, runs of text and a component.</summary>
	internal const string Mockup = """
		mockup
		canvas: { width: 480 }
		states: [Empty, List]
		style: |
		  .card { padding: 8px; color: var(--muted) }
		  button.primary > span:first-child { gap: 1.5rem !important }
		body:
		  - div#main.card: Draft the plan   # a note
		  - input: { placeholder: Search }
		  - p:
		      - Hello
		      - strong: "bold: yes"
		components:
		  PlanCard:
		    props:
		      title:
		    body:
		      - .card: $title
		""";

	/// <summary>A flowchart after front matter with an animation: block, a directive and a comment.</summary>
	internal const string FrontMatter = """
		---
		title: Request flow
		config:
		  theme: dark
		animation:
		  autoplay: true
		  steps:
		    - label: The client asks
		      show: [A, e1]  # first
		---
		%%{init: {"flowchart": {"curve": "basis"}}}%%
		%% before the type
		flowchart LR
		  A --> B
		""";

	/// <summary>A type without a table of its own.</summary>
	internal const string Fallback = """
		pie title Pets
		  "Dogs" : 386
		  %% the rest
		  "Cats" : 85.5
		""";

	/// <summary>Each span as its start, its length, its kind's name and its text, with a line break written <c>\n</c>.</summary>
	internal static List<string> Spans(string source)
	{
		var lines = new List<string>();
		foreach (var span in SourceClassifier.Classify(source))
		{
			lines.Add($"{span.Start} {span.Length} {SourceClassifier.KindName(span.Kind)} {source.Substring(span.Start, span.Length).Replace("\n", "\\n")}");
		}

		return lines;
	}

	[VerifyTest]
	public void AFlowchartGivesItsStatementsShapesArrowsAndLabels()
	{
		LineAssert.Equal(Spans(Flowchart),
		[
			"0 9 diagram-type flowchart",
			"10 2 keyword LR",
			"15 1 id A",
			"16 1 punctuation [",
			"17 5 text Start",
			"22 1 punctuation ]",
			"24 3 operator -->",
			"28 1 id B",
			"29 1 punctuation {",
			"30 6 text Is it?",
			"36 1 punctuation }",
			"40 1 id B",
			"42 3 operator -->",
			"45 1 punctuation |",
			"46 3 text Yes",
			"49 1 punctuation |",
			"51 1 id C",
			"52 2 punctuation ((",
			"54 6 string \"Done\"",
			"60 2 punctuation ))",
			"65 1 id B",
			"67 2 operator -.",
			"70 5 text maybe",
			"76 3 operator .->",
			"80 1 id D",
			"81 1 punctuation >",
			"82 4 text Flag",
			"86 1 punctuation ]",
			"87 3 operator :::",
			"90 4 class-name warn",
			"97 1 id C",
			"99 2 id e1",
			"101 1 operator @",
			"102 3 operator ==>",
			"106 1 id E",
			"107 2 operator @{",
			"110 5 property shape",
			"115 1 punctuation :",
			"117 4 text rect",
			"121 1 punctuation ,",
			"123 5 property label",
			"128 1 punctuation :",
			"130 5 string \"End\"",
			"135 1 punctuation ,",
			"137 1 property w",
			"138 1 punctuation :",
			"140 2 number 60",
			"143 1 punctuation }",
			"147 12 comment %% a comment",
			"162 8 keyword subgraph",
			"171 3 id one",
			"175 1 punctuation [",
			"176 5 text Group",
			"181 1 punctuation ]",
			"187 9 keyword direction",
			"197 2 keyword TB",
			"204 1 id D",
			"206 1 operator &",
			"208 1 id E",
			"210 3 operator ---",
			"214 1 id F",
			"218 3 keyword end",
			"224 8 keyword classDef",
			"233 4 class-name warn",
			"238 4 property fill",
			"242 1 punctuation :",
			"243 4 text #f96",
			"247 1 punctuation ,",
			"248 12 property stroke-width",
			"260 1 punctuation :",
			"261 3 number 2px",
			"267 5 keyword style",
			"273 1 id F",
			"275 5 property color",
			"280 1 punctuation :",
			"281 3 text red",
			"287 9 keyword linkStyle",
			"297 1 number 0",
			"299 6 property stroke",
			"305 1 punctuation :",
			"306 4 text #333",
			"313 5 keyword click",
			"319 1 id A",
			"321 4 keyword href",
			"326 21 string \"https://example.com\"",
			"348 6 keyword _blank",
		]);
	}

	[VerifyTest]
	public void AMockupGivesItsKeysSelectorsValuesAndCss()
	{
		LineAssert.Equal(Spans(Mockup),
		[
			"0 6 diagram-type mockup",
			"7 6 keyword canvas",
			"13 1 punctuation :",
			"15 1 punctuation {",
			"17 5 property width",
			"22 1 punctuation :",
			"24 3 number 480",
			"28 1 punctuation }",
			"30 6 keyword states",
			"36 1 punctuation :",
			"38 1 punctuation [",
			"39 5 text Empty",
			"44 1 punctuation ,",
			"46 4 text List",
			"50 1 punctuation ]",
			"52 5 keyword style",
			"57 1 punctuation :",
			"59 1 punctuation |",
			"63 5 class-name .card",
			"69 1 punctuation {",
			"71 7 property padding",
			"78 1 punctuation :",
			"80 3 number 8px",
			"83 1 punctuation ;",
			"85 5 property color",
			"90 1 punctuation :",
			"92 3 text var",
			"95 1 punctuation (",
			"96 7 text --muted",
			"103 1 punctuation )",
			"105 1 punctuation }",
			"109 6 keyword button",
			"115 8 class-name .primary",
			"124 1 operator >",
			"126 4 keyword span",
			"130 12 keyword :first-child",
			"143 1 punctuation {",
			"145 3 property gap",
			"148 1 punctuation :",
			"150 6 number 1.5rem",
			"157 10 keyword !important",
			"168 1 punctuation }",
			"170 4 keyword body",
			"174 1 punctuation :",
			"178 1 punctuation -",
			"180 3 keyword div",
			"183 5 id #main",
			"188 5 class-name .card",
			"193 1 punctuation :",
			"195 14 text Draft the plan",
			"212 8 comment # a note",
			"223 1 punctuation -",
			"225 5 keyword input",
			"230 1 punctuation :",
			"232 1 punctuation {",
			"234 11 property placeholder",
			"245 1 punctuation :",
			"247 6 text Search",
			"254 1 punctuation }",
			"258 1 punctuation -",
			"260 1 keyword p",
			"261 1 punctuation :",
			"269 1 punctuation -",
			"271 5 text Hello",
			"283 1 punctuation -",
			"285 6 keyword strong",
			"291 1 punctuation :",
			"293 11 string \"bold: yes\"",
			"305 10 keyword components",
			"315 1 punctuation :",
			"319 8 keyword PlanCard",
			"327 1 punctuation :",
			"333 5 property props",
			"338 1 punctuation :",
			"346 5 property title",
			"351 1 punctuation :",
			"357 4 property body",
			"361 1 punctuation :",
			"369 1 punctuation -",
			"371 5 class-name .card",
			"376 1 punctuation :",
			"378 6 text $title",
		]);
	}

	[VerifyTest]
	public void FrontMatterADirectiveAndACommentComeBeforeTheTypeLine()
	{
		LineAssert.Equal(Spans(FrontMatter),
		[
			"0 3 punctuation ---",
			"4 5 front-matter-key title",
			"9 1 punctuation :",
			"11 12 front-matter-value Request flow",
			"24 6 front-matter-key config",
			"30 1 punctuation :",
			"34 5 front-matter-key theme",
			"39 1 punctuation :",
			"41 4 front-matter-value dark",
			"46 9 front-matter-key animation",
			"55 1 punctuation :",
			"59 8 front-matter-key autoplay",
			"67 1 punctuation :",
			"69 4 front-matter-value true",
			"76 5 front-matter-key steps",
			"81 1 punctuation :",
			"87 1 punctuation -",
			"89 5 front-matter-key label",
			"94 1 punctuation :",
			"96 15 front-matter-value The client asks",
			"118 4 front-matter-key show",
			"122 1 punctuation :",
			"124 1 punctuation [",
			"125 1 front-matter-value A",
			"126 1 punctuation ,",
			"128 2 front-matter-value e1",
			"130 1 punctuation ]",
			"133 7 comment # first",
			"141 3 punctuation ---",
			"145 45 directive %%{init: {\"flowchart\": {\"curve\": \"basis\"}}}%%",
			"191 18 comment %% before the type",
			"210 9 diagram-type flowchart",
			"220 2 keyword LR",
			"225 1 id A",
			"227 3 operator -->",
			"231 1 id B",
		]);
	}

	[VerifyTest]
	public void ATypeWithoutATableGivesItsStringsNumbersAndComments()
	{
		LineAssert.Equal(Spans(Fallback),
		[
			"0 3 diagram-type pie",
			"17 6 string \"Dogs\"",
			"26 3 number 386",
			"32 11 comment %% the rest",
			"46 6 string \"Cats\"",
			"55 4 number 85.5",
		]);
	}

	[VerifyTest]
	[Row("-->", "operator -->")]
	[Row("---", "operator ---")]
	[Row("----->", "operator ----->")]
	[Row("==>", "operator ==>")]
	[Row("===", "operator ===")]
	[Row("-.->", "operator -.->")]
	[Row("-.-", "operator -.-")]
	[Row("-..->", "operator -..->")]
	[Row("~~~", "operator ~~~")]
	[Row("--o", "operator --o")]
	[Row("--x", "operator --x")]
	[Row("<-->", "operator <-->")]
	[Row("o--o", "operator o--o")]
	[Row("x--x", "operator x--x")]
	[Row("<==>", "operator <==>")]
	[Row("-- text -->", "operator --|text text|operator -->")]
	[Row("== two words ==>", "operator ==|text two words|operator ==>")]
	[Row("-. text .->", "operator -.|text text|operator .->")]
	[Row("-- \"quoted\" -->", "operator --|string \"quoted\"|operator -->")]
	[Row("-->|a label|", "operator -->|punctuation ||text a label|punctuation |")]
	[Row("e1@-->", "id e1|operator @|operator -->")]
	public void EachArrowIsOneOperator(string arrow, string expected)
	{
		var spans = Spans($"flowchart LR\nA {arrow} B");

		var middle = new List<string>();
		for (var i = 3; i < spans.Count - 1; i++)
		{
			middle.Add(spans[i][(spans[i].IndexOf(' ', spans[i].IndexOf(' ') + 1) + 1)..]);
		}

		string.Join('|', middle).Should().Be(expected);
		spans[^1].Should().EndWith(" id B");
	}

	[VerifyTest]
	[Row("[", "]")]
	[Row("(", ")")]
	[Row("((", "))")]
	[Row("(((", ")))")]
	[Row("([", "])")]
	[Row("[[", "]]")]
	[Row("[(", ")]")]
	[Row("[/", "/]")]
	[Row("[\\", "\\]")]
	[Row("[/", "\\]")]
	[Row("[\\", "/]")]
	[Row("{", "}")]
	[Row("{{", "}}")]
	[Row("(-", "-)")]
	[Row(">", "]")]
	public void AShapesBracketsArePunctuationAndItsLabelText(string opener, string closer)
	{
		var source = $"flowchart LR\nA{opener}A label{closer}";

		LineAssert.Equal(Spans(source),
		[
			"0 9 diagram-type flowchart",
			"10 2 keyword LR",
			"13 1 id A",
			$"14 {opener.Length} punctuation {opener}",
			$"{14 + opener.Length} 7 text A label",
			$"{21 + opener.Length} {closer.Length} punctuation {closer}",
		]);
	}

	[VerifyTest]
	public void AnEmptySourceGivesNoSpans()
	{
		SourceClassifier.Classify("").Should().BeEmpty();
		SourceClassifier.Classify(" \n\t\n").Should().BeEmpty();
	}

	[VerifyTest]
	public void FrontMatterWithoutAClosingLineRunsToTheEnd()
	{
		LineAssert.Equal(Spans("---\ntitle: Draft\nflowchart LR"),
		[
			"0 3 punctuation ---",
			"4 5 front-matter-key title",
			"9 1 punctuation :",
			"11 5 front-matter-value Draft",
			"17 12 front-matter-value flowchart LR",
		]);
	}

	[VerifyTest]
	public void AStringOrADirectiveWithoutItsCloseEndsWithItsLine()
	{
		LineAssert.Equal(Spans("%%{init: {\nflowchart LR\nA[\"open] --> B"),
		[
			"0 10 directive %%{init: {",
			"11 9 diagram-type flowchart",
			"21 2 keyword LR",
			"24 1 id A",
			"25 1 punctuation [",
			"26 12 string \"open] --> B",
		]);
	}

	[VerifyTest]
	public void LineBreaksOfCarriageReturnsGiveTheSameKinds()
	{
		var unix = SourceClassifier.Classify(Mockup);
		var windows = SourceClassifier.Classify(Mockup.Replace("\n", "\r\n"));

		var kinds = new List<SourceKind>();
		foreach (var span in unix)
		{
			kinds.Add(span.Kind);
		}

		var windowsKinds = new List<SourceKind>();
		foreach (var span in windows)
		{
			windowsKinds.Add(span.Kind);
		}

		VerifyEquivalent(windowsKinds, kinds);
	}

	[VerifyTest]
	public void EveryKeyOfAMockupsBodyIsAKeyword()
	{
		var problems = new List<string>();
		foreach (var (key, _, _) in MockupParser.BodyKeyTable)
		{
			var spans = SourceClassifier.Classify($"mockup\n{key}: x");
			if (spans.Count < 2 || spans[1].Kind != SourceKind.Keyword || spans[1].Length != key.Length)
			{
				problems.Add($"The body key {key} is not a keyword.");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EachKindHasANameOfItsOwn()
	{
		var names = new HashSet<string>();
		foreach (var kind in Enum.GetValues<SourceKind>())
		{
			names.Add(SourceClassifier.KindName(kind));
		}

		names.Should().HaveCount(Enum.GetValues<SourceKind>().Length);
	}

	[VerifyTest]
	public void TheSpansOfEveryCorpusCaseAreInOrderAndApart()
	{
		var problems = new List<string>();
		foreach (var path in Directory.EnumerateFiles(Repository.Resolve("corpus"), "*", SearchOption.AllDirectories))
		{
			if (!path.EndsWith(".mmd", StringComparison.Ordinal) && !path.EndsWith(".mockup", StringComparison.Ordinal))
			{
				continue;
			}

			var source = File.ReadAllText(path);
			var end = 0;
			foreach (var span in SourceClassifier.Classify(source))
			{
				if (span.Start < end || span.Length <= 0 || span.Start + span.Length > source.Length)
				{
					problems.Add($"{Path.GetRelativePath(Repository.Root(), path)}: the span at {span.Start} of length {span.Length} starts before {end}, is empty or ends after {source.Length}.");
					break;
				}

				end = span.Start + span.Length;
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}
}
