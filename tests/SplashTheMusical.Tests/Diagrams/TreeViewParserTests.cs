using AwesomeAssertions;
using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c>'s <c>parse("treeView", ...)</c> and of <c>boxDrawingPreprocessor.ts</c>, the
/// parser of mermaid 12.3.0. The <c>stm-treeview-*</c> cases of the corpus hold the edges to the oracle.
/// </summary>
public class TreeViewParserTests
{
	[Test]
	[Arguments("treeView-beta")]
	[Arguments("treeView-beta\n")]
	[Arguments("treeView-beta\n\"Root\"\n")]
	[Arguments("treeView-beta\nindex.js :::highlight icon(javascript) ## entry point\n")]
	[Arguments("treeView-beta\na\n   \nb\n")]
	[Arguments("treeView-beta\n\"a\"  \n\"b\"\n")]
	[Arguments("treeView-beta\n\"a\" \"b\"\n")]
	[Arguments("treeView-beta\na :::1b\nx##y\nicons/ icon(a-b:c_d)\n")]
	[Arguments("treeView-beta\ntreeView-beta x\n")]
	[Arguments("treeView-beta\n%% a comment\n  a %% not a comment\n")]
	[Arguments("treeView-beta\r\n├── src/\r\n│   └── a\r\n")]
	[Arguments("treeView-beta\ntitle t\naccTitle: at\naccDescr {\n  d\n}\na\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Verify(Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("treeView-beta  \nsrc/\n")]
	[Arguments("treeView-beta %% hi\na\n")]
	[Arguments("treeView-beta\na\n  ")]
	[Arguments("treeView-beta\na\n   \n  b\n")]
	[Arguments("treeView-beta\n\"a\"  \n  \"b\"\n")]
	[Arguments("treeView-beta\n\"a\" %% c\n  b\n")]
	[Arguments("treeView-beta\na\ntitle x\n")]
	[Arguments("treeView-beta\ntreeView-beta\n")]
	[Arguments("treeView-beta\na icon(x y)\n")]
	[Arguments("treeView-beta\nc icon(\n")]
	[Arguments("treeView-beta\n\"unclosed\n")]
	[Arguments("treeView-beta\n:::x\n")]
	[Arguments("treeView-beta\n├── a\n├── \n")]
	[Arguments("treeView-beta\n├── a\n  b\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	public void BuildsTheTreeFromTheIndentation()
	{
		var document = Parse("treeView-beta\n    src/\n        index.js\n        lib/\n            a.ts\n      b.ts\n    package.json\nREADME.md\n");

		Lines(document).Should().Equal("src/", "src/index.js", "src/lib/", "src/lib/a.ts", "src/b.ts", "package.json", "README.md");
	}

	[Test]
	public void ComparesIndentationsByLengthWithATabAsOne()
	{
		Lines(Parse("treeView-beta\na\n\tb\n  c\n")).Should().Equal("a", "a/b", "a/b/c");
	}

	[Test]
	public void TakesTheSpaceAtALinesEndAsTheNextRowsIndentation()
	{
		Lines(Parse("treeView-beta\na\n   \nb\n")).Should().Equal("a", "a/b");
		Lines(Parse("treeView-beta\n\"a\" \"b\"\n")).Should().Equal("a", "a/b");
		Lines(Parse("treeView-beta\na  \n  b\n")).Should().Equal("a", "a/b");
	}

	[Test]
	public void ReadsTheBoxDrawnRowsAsIndentedOnes()
	{
		var document = Parse("treeView-beta\n  title  The tree\nroot/\n├── Section ─ A.txt\n│   └── deep\n│\n└──\ttabbed ## note\nTop ─ level\n");

		Lines(document).Should().Equal("root/", "root/Section ─ A.txt", "root/Section ─ A.txt/deep", "root/tabbed", "Top ─ level");
		Verify(() => document.DiagramTitle == "The tree");
		Verify(() => document.Nodes[0].Children[1].Description == "note");
	}

	[Test]
	public void ReadsTheLevelWidthFromTheFirstIndentedBranch()
	{
		Lines(Parse("treeView-beta\n├━ a\n  ┣━ b\n    ┗━ c\n\t├ d\n")).Should().Equal("a", "a/b", "a/b/c", "a/b/d");
		Lines(Parse("treeView-beta\n┣━━ a\n┃   ┗━━ b\n")).Should().Equal("a", "a/b");
	}

	[Test]
	public void ReadsNamesAsTheValueConverterAndPopulateDo()
	{
		var document = Parse("treeView-beta\n\"my file.js\"\n'my folder/'\nBut  _  _ton💓.tsx  \n\"\"\n/\n\"a\nb\"\ne#quot;f\n");
		var nodes = document.Nodes;

		nodes.Select(n => (n.Name, n.NodeType)).Should().Equal(
			("my file.js", TreeViewNodeType.File),
			("my folder", TreeViewNodeType.Directory),
			("But  _  _ton💓.tsx", TreeViewNodeType.File),
			("", TreeViewNodeType.File),
			("", TreeViewNodeType.Directory),
			("a\nb", TreeViewNodeType.File),
			("e#quot;f", TreeViewNodeType.File));
	}

	[Test]
	public void KeepsTheLastOfEachAnnotation()
	{
		var node = Parse("treeView-beta\na :::x :::\ty icon(p) icon(q:r) ## first ## second  \n").Nodes[0];

		Verify(() => node.Name == "a");
		Verify(() => node.CssClass == "y");
		Verify(() => node.Icon == "q:r");
		Verify(() => node.Description == "first ## second");
	}

	[Test]
	public void ReadsAnEmptyIconAsNoneAndDropsAnEmptyDescription()
	{
		var nodes = Parse("treeView-beta\na ##   \nb icon()\nc icon(none) ## x #amp; y\n").Nodes;

		Verify(() => nodes[0].Description == null);
		Verify(() => nodes[1].Icon == "none");
		Verify(() => nodes[2].Icon == "none");
		Verify(() => nodes[2].Description == "x #amp; y");
	}

	[Test]
	public void ReadsAQuotedNameFollowedByASlashAsTwoRows()
	{
		Lines(Parse("treeView-beta\n    \"my project\"/\n        \"src\"\n")).Should().Equal("my project", "/", "/src");
	}

	[Test]
	public void ReadsTheTitleThatANameStartsWith()
	{
		var document = Parse("treeView-beta\ntitles.md\n");

		Verify(() => document.DiagramTitle == "");
		Lines(document).Should().Equal("s.md");
	}

	[Test]
	public void KeepsTheLastTitleAndTheAccessibilityStatements()
	{
		var document = Parse("treeView-beta\ntitle a\n  title  b  c\n  accTitle: a  title\n  accDescr {\n    one\n\n    two\n  }\nx\n");

		Verify(() => document.DiagramTitle == "b c");
		Verify(() => document.AccessibilityTitle == "a title");
		Verify(() => document.AccessibilityDescription == "one\ntwo");
	}

	[Test]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("treeView-beta\na icon(x y)\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Parsing failed: Lexer error on line 2, column 3: unexpected character: ->i<- at offset: 16, skipped 1 characters.");
	}

	[Test]
	public void AParseErrorNamesTheToken()
	{
		Mermaid.Default.TryParse("treeView-beta\na\ntitle x\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Parsing failed:  Parse error on line 3, column 1: Expecting end of file but found `title x`.");
	}

	[Test]
	public void ABoxDrawingErrorNamesTheSourceLine()
	{
		Mermaid.Default.TryParse("treeView-beta\n├── a\n├── \n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Line 3: Empty node — expected a filename or directory name after the box-drawing prefix");
	}

	[Test]
	public void AParseErrorAfterBoxDrawnRowsNamesTheSourceLine()
	{
		Mermaid.Default.TryParse("treeView-beta\n│\n├── a\n├── b icon(\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message.StartsWith("Parsing failed: Lexer error on line 4,", StringComparison.Ordinal), diagnostics[0].Message);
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
