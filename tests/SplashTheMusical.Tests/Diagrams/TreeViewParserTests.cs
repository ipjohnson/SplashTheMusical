using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c>'s <c>parse("treeView", ...)</c> and of <c>boxDrawingPreprocessor.ts</c>, the
/// parser of mermaid 12.3.0. The <c>stm-treeview-*</c> cases of the corpus hold the edges to the oracle.
/// </summary>
public class TreeViewParserTests
{
	[VerifyTest]
	[Row("treeView-beta")]
	[Row("treeView-beta\n")]
	[Row("treeView-beta\n\"Root\"\n")]
	[Row("treeView-beta\nindex.js :::highlight icon(javascript) ## entry point\n")]
	[Row("treeView-beta\na\n   \nb\n")]
	[Row("treeView-beta\n\"a\"  \n\"b\"\n")]
	[Row("treeView-beta\n\"a\" \"b\"\n")]
	[Row("treeView-beta\na :::1b\nx##y\nicons/ icon(a-b:c_d)\n")]
	[Row("treeView-beta\ntreeView-beta x\n")]
	[Row("treeView-beta\n%% a comment\n  a %% not a comment\n")]
	[Row("treeView-beta\r\n├── src/\r\n│   └── a\r\n")]
	[Row("treeView-beta\ntitle t\naccTitle: at\naccDescr {\n  d\n}\na\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("treeView-beta  \nsrc/\n")]
	[Row("treeView-beta %% hi\na\n")]
	[Row("treeView-beta\na\n  ")]
	[Row("treeView-beta\na\n   \n  b\n")]
	[Row("treeView-beta\n\"a\"  \n  \"b\"\n")]
	[Row("treeView-beta\n\"a\" %% c\n  b\n")]
	[Row("treeView-beta\na\ntitle x\n")]
	[Row("treeView-beta\ntreeView-beta\n")]
	[Row("treeView-beta\na icon(x y)\n")]
	[Row("treeView-beta\nc icon(\n")]
	[Row("treeView-beta\n\"unclosed\n")]
	[Row("treeView-beta\n:::x\n")]
	[Row("treeView-beta\n├── a\n├── \n")]
	[Row("treeView-beta\n├── a\n  b\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void BuildsTheTreeFromTheIndentation()
	{
		var document = Parse("treeView-beta\n    src/\n        index.js\n        lib/\n            a.ts\n      b.ts\n    package.json\nREADME.md\n");

		Lines(document).Should().Equal(["src/", "src/index.js", "src/lib/", "src/lib/a.ts", "src/b.ts", "package.json", "README.md"]);
	}

	[VerifyTest]
	public void ComparesIndentationsByLengthWithATabAsOne()
	{
		Lines(Parse("treeView-beta\na\n\tb\n  c\n")).Should().Equal(["a", "a/b", "a/b/c"]);
	}

	[VerifyTest]
	public void TakesTheSpaceAtALinesEndAsTheNextRowsIndentation()
	{
		Lines(Parse("treeView-beta\na\n   \nb\n")).Should().Equal(["a", "a/b"]);
		Lines(Parse("treeView-beta\n\"a\" \"b\"\n")).Should().Equal(["a", "a/b"]);
		Lines(Parse("treeView-beta\na  \n  b\n")).Should().Equal(["a", "a/b"]);
	}

	[VerifyTest]
	public void ReadsTheBoxDrawnRowsAsIndentedOnes()
	{
		var document = Parse("treeView-beta\n  title  The tree\nroot/\n├── Section ─ A.txt\n│   └── deep\n│\n└──\ttabbed ## note\nTop ─ level\n");

		Lines(document).Should().Equal(["root/", "root/Section ─ A.txt", "root/Section ─ A.txt/deep", "root/tabbed", "Top ─ level"]);
		document.DiagramTitle.Should().Be("The tree");
		document.Nodes[0].Children[1].Description.Should().Be("note");
	}

	[VerifyTest]
	public void ReadsTheLevelWidthFromTheFirstIndentedBranch()
	{
		Lines(Parse("treeView-beta\n├━ a\n  ┣━ b\n    ┗━ c\n\t├ d\n")).Should().Equal(["a", "a/b", "a/b/c", "a/b/d"]);
		Lines(Parse("treeView-beta\n┣━━ a\n┃   ┗━━ b\n")).Should().Equal(["a", "a/b"]);
	}

	[VerifyTest]
	public void ReadsNamesAsTheValueConverterAndPopulateDo()
	{
		var document = Parse("treeView-beta\n\"my file.js\"\n'my folder/'\nBut  _  _ton💓.tsx  \n\"\"\n/\n\"a\nb\"\ne#quot;f\n");
		var nodes = document.Nodes;

		nodes.Select(n => (n.Name, n.NodeType)).Should().Equal(
			[("my file.js", TreeViewNodeType.File),
			("my folder", TreeViewNodeType.Directory),
			("But  _  _ton💓.tsx", TreeViewNodeType.File),
			("", TreeViewNodeType.File),
			("", TreeViewNodeType.Directory),
			("a\nb", TreeViewNodeType.File),
			("e#quot;f", TreeViewNodeType.File)]);
	}

	[VerifyTest]
	public void KeepsTheLastOfEachAnnotation()
	{
		var node = Parse("treeView-beta\na :::x :::\ty icon(p) icon(q:r) ## first ## second  \n").Nodes[0];

		node.Name.Should().Be("a");
		node.CssClass.Should().Be("y");
		node.Icon.Should().Be("q:r");
		node.Description.Should().Be("first ## second");
	}

	[VerifyTest]
	public void ReadsAnEmptyIconAsNoneAndDropsAnEmptyDescription()
	{
		var nodes = Parse("treeView-beta\na ##   \nb icon()\nc icon(none) ## x #amp; y\n").Nodes;

		nodes[0].Description.Should().BeNull();
		nodes[1].Icon.Should().Be("none");
		nodes[2].Icon.Should().Be("none");
		nodes[2].Description.Should().Be("x #amp; y");
	}

	[VerifyTest]
	public void ReadsAQuotedNameFollowedByASlashAsTwoRows()
	{
		Lines(Parse("treeView-beta\n    \"my project\"/\n        \"src\"\n")).Should().Equal(["my project", "/", "/src"]);
	}

	[VerifyTest]
	public void ReadsTheTitleThatANameStartsWith()
	{
		var document = Parse("treeView-beta\ntitles.md\n");

		document.DiagramTitle.Should().Be("");
		Lines(document).Should().Equal(["s.md"]);
	}

	[VerifyTest]
	public void KeepsTheLastTitleAndTheAccessibilityStatements()
	{
		var document = Parse("treeView-beta\ntitle a\n  title  b  c\n  accTitle: a  title\n  accDescr {\n    one\n\n    two\n  }\nx\n");

		document.DiagramTitle.Should().Be("b c");
		document.AccessibilityTitle.Should().Be("a title");
		document.AccessibilityDescription.Should().Be("one\ntwo");
	}

	[VerifyTest]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("treeView-beta\na icon(x y)\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed: Lexer error on line 2, column 3: unexpected character: ->i<- at offset: 16, skipped 1 characters.");
	}

	[VerifyTest]
	public void AParseErrorNamesTheToken()
	{
		Mermaid.Default.TryParse("treeView-beta\na\ntitle x\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed:  Parse error on line 3, column 1: Expecting end of file but found `title x`.");
	}

	[VerifyTest]
	public void ABoxDrawingErrorNamesTheSourceLine()
	{
		Mermaid.Default.TryParse("treeView-beta\n├── a\n├── \n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Line 3: Empty node — expected a filename or directory name after the box-drawing prefix");
	}

	[VerifyTest]
	public void AParseErrorAfterBoxDrawnRowsNamesTheSourceLine()
	{
		Mermaid.Default.TryParse("treeView-beta\n│\n├── a\n├── b icon(\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().StartWith("Parsing failed: Lexer error on line 4,", diagnostics[0].Message);
	}

	private static TreeViewDocument Parse(string source) => (TreeViewDocument)Mermaid.Default.Parse(source);

	/// <summary>Each node as its path of names, with <c>/</c> after a directory's.</summary>
	private static List<string> Lines(TreeViewDocument document)
	{
		var lines = new List<string>();
		Walk(document.Nodes, "");
		return lines;

		void Walk(List<TreeViewNode> nodes, string trail)
		{
			foreach (var node in nodes)
			{
				var path = trail + node.Name + (node.NodeType == TreeViewNodeType.Directory ? "/" : "");
				lines.Add(path);
				Walk(node.Children, node.NodeType == TreeViewNodeType.Directory ? path : path + "/");
			}
		}
	}
}
