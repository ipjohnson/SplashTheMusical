using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The tree view layout and renderer: the rows and lines of <c>drawTree</c>, the label boxes Chromium measures, the
/// descriptions' column, the highlights, the icons <c>getNodeIcon</c> picks, and the SVG in both outputs.
/// </summary>
public class TreeViewRenderTests
{
	private const string Basic = "treeView-beta\n├── src/\n│   ├── index.ts\n│   └── utils.ts\n├── package.json\n└── README.md\n";

	private const string Highlighted = """
		treeView-beta
		    project/
		        src/
		            main.ts :::highlight ## entry point
		            config.ts
		        dist/
		            main.js :::highlight ## build output
		        package.json
		""";

	[VerifyTest]
	public void RowsAndLinesAreWhereMermaidJsDrawsThem()
	{
		// corpus/treeView/docs-treeView-001: the oracle's SVG. The rows of package.json, with descenders, are taller.
		var layout = Layout(Basic);
		var rows = layout.Parts.OfType<TreeViewRow>().ToList();
		rows.Select(r => r.Name).Should().Equal(new[] { "/", "src", "index.ts", "utils.ts", "package.json", "README.md" });
		rows.Select(r => r.CenterY).Should().Equal(new[] { 13.5078125, 40.5234375, 67.5390625, 94.5546875, 121.72265625, 148.890625 });
		rows.Select(r => r.LabelX).Should().Equal(new double[] { 5, 20, 35, 35, 20, 20 });
		rows[1].Classes.Should().Be("treeView-node-label treeView-node-dir");
		rows[4].Classes.Should().Be("treeView-node-label");
		layout.ViewBox.Should().Be(new SvgViewBox(-0.5, 0, 120.125, 162.3984375));
		layout.Height.Should().NotHaveValue();

		var lines = layout.Parts.OfType<TreeViewLine>().ToList();
		lines[0].Should().Be(new TreeViewLine(-10, 13.5078125, 0, 13.5078125));
		lines.Should().Contain(new TreeViewLine(20, 54.03125, 20, 95.0546875));
		lines[^1].Should().Be(new TreeViewLine(5, 27.015625, 5, 149.390625));
		(layout.Parts[^1] is TreeViewLine).Should().BeTrue();
		(layout.Parts[^2] is TreeViewLine).Should().BeTrue();
	}

	[VerifyTest]
	public void TheLineDownToALastChildFollowsThatChildsRow()
	{
		var parts = Layout(Basic).Parts.Select(p => p switch
		{
			TreeViewRow row => row.Name,
			TreeViewLine line when line.X1 == line.X2 => "down",
			_ => "across",
		});
		parts.Should().Equal(["/", "across", "src", "across", "index.ts", "across", "utils.ts", "across", "down", "package.json", "across", "README.md", "across", "down"]);
	}

	[VerifyTest]
	public void DescriptionsShareAColumnAndHighlightsWidenTheTree()
	{
		// corpus/treeView/mermaider-treeview-highlighted: each highlight reaches 8 past the widest row, which it widens.
		var layout = Layout(Highlighted);
		var rows = layout.Parts.OfType<TreeViewRow>().ToList();
		var main = rows.Single(r => r.Name == "main.ts");
		var built = rows.Single(r => r.Name == "main.js");
		main.Description.Should().Be("entry point");
		main.DescriptionX.Should().Be(145.296875);
		main.Highlight.Should().Be(new TreeViewBox(45, 82.3515625, 196.5859375, 25.015625));
		built.Highlight.Should().Be(new TreeViewBox(45, 163.703125, 206.5859375, 25.3203125));
		main.Classes.Should().Be("treeView-node-label highlight");
		layout.ViewBox.Should().Be(new SvgViewBox(-0.5, 0, 253.5859375, 217.34375));
	}

	[VerifyTest]
	[Row("src", 400, 17.015625, 21.328125)]
	[Row("p", 400, 17.3203125, 8.90625)]
	[Row("j", 400, 17.3203125, 3.953125)]
	[Row("f", 400, 17.015625, 4.46875)]
	[Row("packages", 700, 17.390625, 72.9375)]
	public void ALabelBoxIsItsLineUnitedWithItsGlyphs(string text, int weight, double height, double width)
	{
		// Chromium's getBBox of the text in Liberation Sans 16px with dominant-baseline middle.
		var box = TreeViewLayoutStep.Box(TextMeasurer.Default, text, new FontSpec("Liberation Sans", 16, weight), 0, 0);
		box.Height.Should().Be(height);
		box.Width.Should().Be(width);
	}

	[VerifyTest]
	public void AMeasurerWithoutOutlinesGivesTheLineBox()
	{
		var box = TreeViewLayoutStep.Box(new WidthOnly(), "p", new FontSpec("Liberation Sans", 16), 0, 0);
		box.Height.Should().Be(17.015625);
		box.Width.Should().Be(10);
	}

	[VerifyTest]
	public void AnEmptyLabelHasNoBox()
	{
		var box = TreeViewLayoutStep.Box(TextMeasurer.Default, "", new FontSpec("Liberation Sans", 16), 3, 4);
		box.Should().Be(new TreeViewBox(3, 4, 0, 0));
	}

	[VerifyTest]
	public void IconsComeFromTheAnnotationThenTheConfig()
	{
		var config = new TreeViewDiagramConfig
		{
			ShowIcons = true,
			DefaultIconPack = "material",
			FilenameIcons = new Dictionary<string, string> { ["README.md"] = "fa:bell", ["empty.txt"] = "" },
			ExtensionIcons = new Dictionary<string, string> { [".ts"] = "typescript", ["py"] = "none", [".md"] = "markdown" },
		};
		TreeViewIcons.For("none", "a.ts", TreeViewNodeType.File, config).Should().BeNull();
		TreeViewIcons.For("folder", "a.ts", TreeViewNodeType.File, config).Should().Be("mermaid-treeview:folder");
		TreeViewIcons.For("react", "a.ts", TreeViewNodeType.File, config).Should().Be("material:react");
		TreeViewIcons.For("logos:react", "a.ts", TreeViewNodeType.File, config).Should().Be("logos:react");
		TreeViewIcons.For(null, "README.md", TreeViewNodeType.File, config).Should().Be("fa:bell");
		TreeViewIcons.For(null, "notes.md", TreeViewNodeType.File, config).Should().Be("material:markdown");
		TreeViewIcons.For(null, "App.TS", TreeViewNodeType.File, config).Should().Be("material:typescript");
		TreeViewIcons.For(null, "main.py", TreeViewNodeType.File, config).Should().BeNull();
		TreeViewIcons.For(null, "empty.txt", TreeViewNodeType.File, config).Should().Be("mermaid-treeview:file");
		TreeViewIcons.For(null, ".gitignore", TreeViewNodeType.File, config).Should().Be("mermaid-treeview:file");
		TreeViewIcons.For(null, "src.ts", TreeViewNodeType.Directory, config).Should().Be("mermaid-treeview:folder");
		TreeViewIcons.For(null, "a.ts", TreeViewNodeType.File, new TreeViewDiagramConfig()).Should().BeNull();
		TreeViewIcons.For("react", "a.ts", TreeViewNodeType.File, new TreeViewDiagramConfig()).Should().Be("mermaid-treeview:react");
	}

	[VerifyTest]
	public void AnIconNoPackHasIsTheUnknownIconWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("treeView-beta\n  a.ts icon(logos:react)\n  b.ts icon(file)\n", new RenderOptions { Diagnostics = diagnostics }));
		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Contain("'logos:react'");
		svg.Should().Contain("<g class=\"treeView-node-icon\" transform=\"translate(20, 32.015625)\"><svg width=\"14\" height=\"14\" viewBox=\"0 0 80 80\">");
		svg.Should().Contain("viewBox=\"0 0 24 24\"><path fill=\"currentColor\" fill-rule=\"evenodd\"");

		var hosted = new Mermaid(icons: IconRegistry.Default.With(new IconPack("logos", [new("react", new MermaidIcon("<circle cx=\"8\" cy=\"8\" r=\"4\"/>"))])));
		var noted = new List<MermaidDiagnostic>();
		var drawn = SvgDocuments.Checked(hosted.RenderSvg("treeView-beta\n  a.ts icon(logos:react)\n", new RenderOptions { Diagnostics = noted }));
		noted.Should().BeEmpty();
		drawn.Should().Contain("<circle cx=\"8\" cy=\"8\" r=\"4\"");
	}

	[VerifyTest]
	public void EntityCodesAreDrawnAsTheirCharacters()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("treeView-beta\n  e#quot;f ## x #amp; y\n"));
		svg.Should().Contain(">e\"f</text>");
		svg.Should().Contain(">x &amp; y</text>");
	}

	[VerifyTest]
	public void BothOutputsDrawTheTree()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Highlighted));
		svg.Should().Contain("<g class=\"tree-view\">");
		svg.Should().Contain(".treeView-highlight-bg{fill:rgba(255, 193, 7, 0.15);stroke:#ffc107;stroke-width:1;}");
		svg.Should().Contain("class=\"treeView-node-description\" x=\"145.296875\"");
		svg.Should().Contain("width=\"253.5859375\" viewBox=\"-0.5 0 253.5859375 217.34375\"");

		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Highlighted, new RenderOptions { Output = SvgOutput.Attributes }));
		attributes.Should().NotContain("<style");
		attributes.Should().NotContain("font-style");
		attributes.Should().Contain("font-weight=\"bold\"");
	}

	[VerifyTest]
	public void TheAttributeOutputDrawsTheIconsWithoutClipRule()
	{
		const string Source = "---\nconfig:\n  treeView:\n    showIcons: true\n---\ntreeView-beta\n  src/\n    index.ts\n";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source));
		svg.Should().Contain("clip-rule=\"evenodd\"");
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes }));
		attributes.Should().NotContain("clip-rule");
		attributes.Should().Contain("fill-rule=\"evenodd\"");
		attributes.Should().Contain("fill=\"#546e7a\"");
	}

	[VerifyTest]
	public void TheConfigAndThemeVariablesReachTheLayoutAndTheRules()
	{
		// corpus/treeView/docs-treeView-013.
		const string Source = "---\nconfig:\n  treeView:\n    rowIndent: 80\n    lineThickness: 3\n    useMaxWidth: false\n  themeVariables:\n    treeView:\n      labelFontSize: '20px'\n      labelColor: '#FF0000'\n---\ntreeView-beta\n  \"packages\"\n";
		var layout = Layout(Source);
		layout.LineThickness.Should().Be(3);
		layout.ViewBox!.Value.X.Should().Be(-1.5);
		layout.Parts.OfType<TreeViewRow>().ElementAt(1).LabelX.Should().Be(90);
		layout.Height.Should().Be(layout.ViewBox!.Value.Height);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source));
		svg.Should().Contain(".treeView-node-label{font-size:20px;fill:#FF0000;}");
	}

	[VerifyTest]
	public void ADeepTreeIsLaidOutWithoutRecursion()
	{
		var document = new TreeViewDocument();
		var nodes = document.Nodes;
		for (var i = 0; i < 20_000; i++)
		{
			var node = new TreeViewNode("d" + i, TreeViewNodeType.Directory);
			nodes.Add(node);
			nodes = node.Children;
		}

		var layout = new TreeViewModule().Layout(document, Context(document));
		layout.Parts.OfType<TreeViewRow>().Count().Should().Be(20_001);
		layout.Parts.OfType<TreeViewLine>().Count().Should().Be(40_001);
	}

	private static TreeViewLayout Layout(string source)
	{
		var document = (TreeViewDocument)Mermaid.Default.Parse(source);
		return new TreeViewModule().Layout(document, Context(document));
	}

	private static DiagramRenderContext Context(TreeViewDocument document) =>
		new(Mermaid.Default.ResolveStyles(document), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));

	/// <summary>A measurer that knows widths and no outlines: 10 per character, and Liberation Sans' line.</summary>
	private sealed class WidthOnly : ITextMeasurer
	{
		public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font) =>
			new(10 * text.Length, 14.484375, 3.390625) { XHeight = 8.453125 };
	}
}
