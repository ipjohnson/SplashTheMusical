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

	[Test]
	public void RowsAndLinesAreWhereMermaidJsDrawsThem()
	{
		// corpus/treeView/docs-treeView-001: the oracle's SVG. The rows of package.json, with descenders, are taller.
		var layout = Layout(Basic);
		var rows = layout.Parts.OfType<TreeViewRow>().ToList();
		Verify(() => rows.Select(r => r.Name).SequenceEqual(new[] { "/", "src", "index.ts", "utils.ts", "package.json", "README.md" }));
		Verify(() => rows.Select(r => r.CenterY).SequenceEqual(new[] { 13.5078125, 40.5234375, 67.5390625, 94.5546875, 121.72265625, 148.890625 }));
		Verify(() => rows.Select(r => r.LabelX).SequenceEqual(new double[] { 5, 20, 35, 35, 20, 20 }));
		Verify(() => rows[1].Classes == "treeView-node-label treeView-node-dir");
		Verify(() => rows[4].Classes == "treeView-node-label");
		Verify(() => layout.ViewBox == new SvgViewBox(-0.5, 0, 120.125, 162.3984375));
		Verify(() => layout.Height == null);

		var lines = layout.Parts.OfType<TreeViewLine>().ToList();
		Verify(() => lines[0] == new TreeViewLine(-10, 13.5078125, 0, 13.5078125));
		Verify(() => lines.Contains(new TreeViewLine(20, 54.03125, 20, 95.0546875)));
		Verify(() => lines[^1] == new TreeViewLine(5, 27.015625, 5, 149.390625));
		Verify(() => layout.Parts[^1] is TreeViewLine && layout.Parts[^2] is TreeViewLine);
	}

	[Test]
	public void DescriptionsShareAColumnAndHighlightsWidenTheTree()
	{
		// corpus/treeView/mermaider-treeview-highlighted: each highlight reaches 8 past the widest row, which it widens.
		var layout = Layout(Highlighted);
		var rows = layout.Parts.OfType<TreeViewRow>().ToList();
		var main = rows.Single(r => r.Name == "main.ts");
		var built = rows.Single(r => r.Name == "main.js");
		Verify(() => main.Description == "entry point");
		Verify(() => main.DescriptionX == 145.296875);
		Verify(() => main.Highlight == new TreeViewBox(45, 82.3515625, 196.5859375, 25.015625));
		Verify(() => built.Highlight == new TreeViewBox(45, 163.703125, 206.5859375, 25.3203125));
		Verify(() => main.Classes == "treeView-node-label highlight");
		Verify(() => layout.ViewBox == new SvgViewBox(-0.5, 0, 253.5859375, 217.34375));
	}

	[Test]
	[Arguments("src", 400, 17.015625, 21.328125)]
	[Arguments("p", 400, 17.3203125, 8.90625)]
	[Arguments("j", 400, 17.3203125, 3.953125)]
	[Arguments("f", 400, 17.015625, 4.46875)]
	[Arguments("packages", 700, 17.390625, 72.9375)]
	public void ALabelBoxIsItsLineUnitedWithItsGlyphs(string text, int weight, double height, double width)
	{
		// Chromium's getBBox of the text in Liberation Sans 16px with dominant-baseline middle.
		var box = TreeViewLayoutStep.Box(TextMeasurer.Default, text, new FontSpec("Liberation Sans", 16, weight), 0, 0);
		Verify(() => box.Height == height);
		Verify(() => box.Width == width);
	}

	[Test]
	public void AMeasurerWithoutOutlinesGivesTheLineBox()
	{
		var box = TreeViewLayoutStep.Box(new WidthOnly(), "p", new FontSpec("Liberation Sans", 16), 0, 0);
		Verify(() => box.Height == 17.015625);
		Verify(() => box.Width == 10);
	}

	[Test]
	public void AnEmptyLabelHasNoBox()
	{
		var box = TreeViewLayoutStep.Box(TextMeasurer.Default, "", new FontSpec("Liberation Sans", 16), 3, 4);
		Verify(() => box == new TreeViewBox(3, 4, 0, 0));
	}

	[Test]
	public void IconsComeFromTheAnnotationThenTheConfig()
	{
		var config = new TreeViewDiagramConfig
		{
			ShowIcons = true,
			DefaultIconPack = "material",
			FilenameIcons = new Dictionary<string, string> { ["README.md"] = "fa:bell", ["empty.txt"] = "" },
			ExtensionIcons = new Dictionary<string, string> { [".ts"] = "typescript", ["py"] = "none", [".md"] = "markdown" },
		};
		Verify(() => TreeViewIcons.For("none", "a.ts", TreeViewNodeType.File, config) == null);
		Verify(() => TreeViewIcons.For("folder", "a.ts", TreeViewNodeType.File, config) == "mermaid-treeview:folder");
		Verify(() => TreeViewIcons.For("react", "a.ts", TreeViewNodeType.File, config) == "material:react");
		Verify(() => TreeViewIcons.For("logos:react", "a.ts", TreeViewNodeType.File, config) == "logos:react");
		Verify(() => TreeViewIcons.For(null, "README.md", TreeViewNodeType.File, config) == "fa:bell");
		Verify(() => TreeViewIcons.For(null, "notes.md", TreeViewNodeType.File, config) == "material:markdown");
		Verify(() => TreeViewIcons.For(null, "App.TS", TreeViewNodeType.File, config) == "material:typescript");
		Verify(() => TreeViewIcons.For(null, "main.py", TreeViewNodeType.File, config) == null);
		Verify(() => TreeViewIcons.For(null, "empty.txt", TreeViewNodeType.File, config) == "mermaid-treeview:file");
		Verify(() => TreeViewIcons.For(null, ".gitignore", TreeViewNodeType.File, config) == "mermaid-treeview:file");
		Verify(() => TreeViewIcons.For(null, "src.ts", TreeViewNodeType.Directory, config) == "mermaid-treeview:folder");
		Verify(() => TreeViewIcons.For(null, "a.ts", TreeViewNodeType.File, new TreeViewDiagramConfig()) == null);
		Verify(() => TreeViewIcons.For("react", "a.ts", TreeViewNodeType.File, new TreeViewDiagramConfig()) == "mermaid-treeview:react");
	}

	[Test]
	public void AnIconNoPackHasIsTheUnknownIconWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("treeView-beta\n  a.ts icon(logos:react)\n  b.ts icon(file)\n", new RenderOptions { Diagnostics = diagnostics }));
		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message.Contains("'logos:react'", StringComparison.Ordinal));
		Verify(() => svg.Contains("<g class=\"treeView-node-icon\" transform=\"translate(20, 32.015625)\"><svg width=\"14\" height=\"14\" viewBox=\"0 0 80 80\">", StringComparison.Ordinal));
		Verify(() => svg.Contains("viewBox=\"0 0 24 24\"><path fill=\"currentColor\" fill-rule=\"evenodd\"", StringComparison.Ordinal));

		var hosted = new Mermaid(icons: IconRegistry.Default.With(new IconPack("logos", [new("react", new MermaidIcon("<circle cx=\"8\" cy=\"8\" r=\"4\"/>"))])));
		var noted = new List<MermaidDiagnostic>();
		var drawn = SvgDocuments.Checked(hosted.RenderSvg("treeView-beta\n  a.ts icon(logos:react)\n", new RenderOptions { Diagnostics = noted }));
		Verify(() => noted.Count == 0);
		Verify(() => drawn.Contains("<circle cx=\"8\" cy=\"8\" r=\"4\"", StringComparison.Ordinal));
	}

	[Test]
	public void EntityCodesAreDrawnAsTheirCharacters()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("treeView-beta\n  e#quot;f ## x #amp; y\n"));
		Verify(() => svg.Contains(">e\"f</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains(">x &amp; y</text>", StringComparison.Ordinal));
	}

	[Test]
	public void BothOutputsDrawTheTree()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Highlighted));
		Verify(() => svg.Contains("<g class=\"tree-view\">", StringComparison.Ordinal));
		Verify(() => svg.Contains(".treeView-highlight-bg{fill:rgba(255, 193, 7, 0.15);stroke:#ffc107;stroke-width:1;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"treeView-node-description\" x=\"145.296875\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("width=\"253.5859375\" viewBox=\"-0.5 0 253.5859375 217.34375\"", StringComparison.Ordinal));

		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Highlighted, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !attributes.Contains("<style", StringComparison.Ordinal));
		Verify(() => !attributes.Contains("font-style", StringComparison.Ordinal));
		Verify(() => attributes.Contains("font-weight=\"bold\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputDrawsTheIconsWithoutClipRule()
	{
		const string Source = "---\nconfig:\n  treeView:\n    showIcons: true\n---\ntreeView-beta\n  src/\n    index.ts\n";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source));
		Verify(() => svg.Contains("clip-rule=\"evenodd\"", StringComparison.Ordinal));
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !attributes.Contains("clip-rule", StringComparison.Ordinal));
		Verify(() => attributes.Contains("fill-rule=\"evenodd\"", StringComparison.Ordinal));
		Verify(() => attributes.Contains("fill=\"#546e7a\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheConfigAndThemeVariablesReachTheLayoutAndTheRules()
	{
		// corpus/treeView/docs-treeView-013.
		const string Source = "---\nconfig:\n  treeView:\n    rowIndent: 80\n    lineThickness: 3\n    useMaxWidth: false\n  themeVariables:\n    treeView:\n      labelFontSize: '20px'\n      labelColor: '#FF0000'\n---\ntreeView-beta\n  \"packages\"\n";
		var layout = Layout(Source);
		Verify(() => layout.LineThickness == 3);
		Verify(() => layout.ViewBox!.Value.X == -1.5);
		Verify(() => layout.Parts.OfType<TreeViewRow>().ElementAt(1).LabelX == 90);
		Verify(() => layout.Height == layout.ViewBox!.Value.Height);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source));
		Verify(() => svg.Contains(".treeView-node-label{font-size:20px;fill:#FF0000;}", StringComparison.Ordinal));
	}

	[Test]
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
		Verify(() => layout.Parts.OfType<TreeViewRow>().Count() == 20_001);
		Verify(() => layout.Parts.OfType<TreeViewLine>().Count() == 40_001);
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
