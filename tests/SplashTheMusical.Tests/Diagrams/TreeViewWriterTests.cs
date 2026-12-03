using AwesomeAssertions;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class TreeViewWriterTests
{
	[Test]
	public void WritesOneRowPerNodeIndentedByLevel()
	{
		var document = new TreeViewBuilder()
			.Title("Project")
			.Directory("src")
				.File("index.ts", description: "entry point")
				.File("App.tsx", icon: "logos:react", cssClass: "highlight")
				.Directory("lib", icon: "none")
				.Up()
			.Up()
			.File("package.json")
			.Build();
		document.AccessibilityTitle = "a title";
		document.AccessibilityDescription = "one\ntwo";

		Mermaid.Default.Write(document).Should().Be("""
			treeView-beta
			title Project
			accTitle: a title
			accDescr {
			one
			two
			}
			src/
			    index.ts ## entry point
			    App.tsx :::highlight icon(logos:react)
			    lib/ icon(none)
			package.json

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("my file.ts", "my file.ts")]
	[Arguments("title.md", "\"title.md\"")]
	[Arguments("accTitle: x", "\"accTitle: x\"")]
	[Arguments("treeView-beta", "\"treeView-beta\"")]
	[Arguments("%%x", "\"%%x\"")]
	[Arguments("a :::b", "\"a :::b\"")]
	[Arguments("a icon(b", "\"a icon(b\"")]
	[Arguments("a ##", "\"a ##\"")]
	[Arguments("a ", "\"a \"")]
	[Arguments(" a", "\" a\"")]
	[Arguments("icon(x)", "\"icon(x)\"")]
	[Arguments("", "\"\"")]
	[Arguments("two\nlines", "\"two\nlines\"")]
	[Arguments("say \"hi\"", "say \"hi\"")]
	[Arguments("\"hi\" there", "'\"hi\" there'")]
	[Arguments("'quoted'", "\"'quoted'\"")]
	[Arguments("it's \"x\"", "it's \"x\"")]
	[Arguments("a :::1b", "a :::1b")]
	[Arguments("e#quot;f <br> &amp;", "e#quot;f <br> &amp;")]
	public void WritesANameBareOnlyWhereItReadsBack(string name, string row)
	{
		var document = new TreeViewDocument { Nodes = [new TreeViewNode(name)] };

		var text = Mermaid.Default.Write(document);

		text.Should().Be("treeView-beta\n" + row + "\n");
		RoundTrips(document);
	}

	[Test]
	public void WritesADirectorysSlashInsideItsQuotes()
	{
		var document = new TreeViewDocument { Nodes = [new TreeViewNode("my dir ", TreeViewNodeType.Directory), new TreeViewNode("", TreeViewNodeType.Directory)] };

		Mermaid.Default.Write(document).Should().Be("treeView-beta\nmy dir /\n/\n");
		RoundTrips(document);
	}

	[Test]
	public void WritesBoxDrawnRowsWhenANameHasABoxDrawingCharacter()
	{
		var document = new TreeViewBuilder()
			.Directory("root")
				.Directory("Section ─ A")
					.File("deep", description: "a note")
				.Up()
			.Up()
			.File("Top │ level")
			.Build();

		Mermaid.Default.Write(document).Should().Be("""
			treeView-beta
			"root/"
			├── "Section ─ A/"
			    ├── "deep" ## a note
			"Top │ level"

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
		RoundTrips(document);
	}

	[Test]
	public void WritesAnEmptyTitleAsTheKeyword()
	{
		var document = new TreeViewDocument { DiagramTitle = "" };

		Mermaid.Default.Write(document).Should().Be("treeView-beta\ntitle\n");
		RoundTrips(document);
	}

	[Test]
	public void RefusesAFileWhoseNameEndsWithASlash() =>
		Refuses(new TreeViewNode("a/"));

	[Test]
	public void RefusesANameWithBothQuotesThatIsNotBare() =>
		Refuses(new TreeViewNode(" 'a\""));

	[Test]
	[Arguments("")]
	[Arguments("1x")]
	[Arguments("a b")]
	public void RefusesAClassThatIsNotOneName(string cssClass) =>
		Refuses(new TreeViewNode("a") { CssClass = cssClass });

	[Test]
	[Arguments("")]
	[Arguments("a b")]
	[Arguments("a:b:c")]
	[Arguments("a:")]
	public void RefusesAnIconThatIconDoesNotHold(string icon) =>
		Refuses(new TreeViewNode("a") { Icon = icon });

	[Test]
	[Arguments("")]
	[Arguments(" a")]
	[Arguments("a\nb")]
	public void RefusesADescriptionThatDoesNotReadBack(string description) =>
		Refuses(new TreeViewNode("a") { Description = description });

	[Test]
	public void RefusesTextThatMermaidRewritesBeforeTheLexer()
	{
		Refuses(new TreeViewNode("a %%{init: {}}%% b"));
		Refuses(new TreeViewNode("<b class=\"x\">"));
		Refuses(new TreeViewNode("ﬂ°quot¶ß"));
	}

	[Test]
	public void RefusesABoxDrawingBranchInANameAtTheTop() =>
		Refuses(new TreeViewNode("a ├ b"));

	private static void Refuses(TreeViewNode node)
	{
		var document = new TreeViewDocument { Nodes = [node] };
		Action write = () => Mermaid.Default.Write(document);
		write.Should().Throw<ArgumentException>();
	}

	private static void RoundTrips(TreeViewDocument document)
	{
		var read = (TreeViewDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document));
		DocumentDump.Lines(read).Should().Equal(DocumentDump.Lines(document));
	}
}
