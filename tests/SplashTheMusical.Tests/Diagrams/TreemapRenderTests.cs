using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The treemap layout and renderer: d3's rectangles with mermaid's padding, the colour scales, the label fitting, the
/// <c>treemap</c> config, the viewBox and the SVG in both outputs.
/// </summary>
public class TreemapRenderTests
{
	private const string Products = """
		treemap-beta
		"Products"
		    "Electronics"
		        "Phones": 50
		        "Computers": 30
		        "Accessories": 20
		    "Clothing"
		        "Men's": 40
		        "Women's": 40
		""";

	[Test]
	public void SectionsAndLeavesAreAtD3sRectangles()
	{
		// corpus/treemap/docs-treemap-002: the oracle's boxes and canvas.
		var layout = Layout(Products);
		Verify(() => layout.Sections.Select(s => s.Box).SequenceEqual(new TreemapBox[] { new(0, 0, 1000, 400), new(10, 35, 980, 355), new(20, 70, 529, 310), new(559, 70, 421, 310) }));
		Verify(() => layout.Leaves.Select(l => l.Node!.Name).SequenceEqual(new[] { "Phones", "Computers", "Accessories", "Men's", "Women's" }));
		Verify(() => layout.Leaves[0].Box == new TreemapBox(30, 105, 249, 265));
		Verify(() => layout.Leaves[4].Box == new TreemapBox(569, 243, 401, 127));
		Verify(() => layout.ViewBox == new SvgViewBox(2, 27, 996, 371));
		Verify(() => layout.Height == null);
	}

	[Test]
	public void TheColourScalesTakeTheNamesInDrawOrder()
	{
		var layout = Layout(Products);
		var variables = Mermaid.Default.ResolveStyles("treemap").Config.ThemeVariables!;
		string Theme(string name) => variables[name]!.String;

		// colorScale: the root, then the sections; the leaves take their parent's. The label scale starts at the first
		// section below the root.
		Verify(() => layout.Sections[0].Fill == "transparent");
		Verify(() => layout.Sections[1].Fill == Theme("cScale0"));
		Verify(() => layout.Sections[2].Fill == Theme("cScale1"));
		Verify(() => layout.Sections[2].Stroke == Theme("cScalePeer1"));
		Verify(() => layout.Sections[1].Label!.Fill == Theme("cScaleLabel0"));
		Verify(() => layout.Leaves[0].Fill == Theme("cScale1"));
		Verify(() => layout.Leaves[0].Label!.Fill == Theme("cScaleLabel3"));
	}

	[Test]
	public void ALeafGroupCarriesItsClassWithMermaidsX()
	{
		var layout = Layout("treemap\n\"A\"\n  \"B\": 1:::hot\n  \"C\": 2\nclassDef hot fill:red,color:blue\n");
		Verify(() => layout.Leaves[0].GroupClass == "treemapNode treemapLeafGroup leaf0x");
		Verify(() => layout.Leaves[1].GroupClass == "treemapNode treemapLeafGroup leaf1 hotx");
		Verify(() => layout.Leaves[1].RectClass is not null);
		Verify(() => layout.Classes.Single().Id == "hot");
	}

	[Test]
	public void ALongSectionLabelIsCutWithAnEllipsis()
	{
		var layout = Layout("treemap\n\"A section name far too long for the narrow section it heads\"\n  \"x\": 1\n\"B\"\n  \"y\": 40\n");
		var label = layout.Sections.Single(s => s.Node?.Name.StartsWith('A') == true).Label!.Text;
		Verify(() => label.EndsWith("...", StringComparison.Ordinal));
		Verify(() => "A section name far too long for the narrow section it heads".StartsWith(label[..^3], StringComparison.Ordinal));
	}

	[Test]
	public void ALeafLabelShrinksToFitAndHidesWhenItCannot()
	{
		var layout = Layout("treemap\n\"S\"\n  \"Wide\": 1000\n  \"A long label in a thin leaf\": 1\n");
		Verify(() => layout.Leaves[0].Label!.FontSize == 38);
		Verify(() => layout.Leaves[1].Label is null);
		Verify(() => layout.Leaves[1].Value is null);
	}

	[Test]
	public void TheTreemapConfigSizesAndFormats()
	{
		var layout = Layout("---\nconfig:\n  treemap:\n    nodeWidth: 50\n    nodeHeight: 30\n    diagramPadding: 0\n    useMaxWidth: false\n    valueFormat: '$0,0'\n    showValues: true\n---\ntreemap\n\"A\": 1234\n");
		// The root is a section, so the leaf sits inside its padding of 35 above and 10 on the other sides.
		Verify(() => layout.Leaves.Single().Box == new TreemapBox(10, 35, 480, 255));
		Verify(() => layout.ViewBox == new SvgViewBox(10, 35, 480, 255));
		Verify(() => layout.Height == 255);
		Verify(() => layout.Leaves.Single().Value!.Text == "$1,234");
	}

	[Test]
	public void WithoutValuesNoValueTextIsDrawn()
	{
		var layout = Layout("---\nconfig:\n  treemap:\n    showValues: false\n---\ntreemap\n\"S\"\n  \"A\": 1\n");
		Verify(() => layout.Sections[1].Value is null);
		Verify(() => layout.Leaves[0].Value is null);
	}

	[Test]
	public void ATitleMovesTheTreemapDown()
	{
		var layout = Layout("treemap\ntitle My Treemap Diagram\n\"A\": 1\n");
		Verify(() => layout.TitleHeight == 30);
		Verify(() => layout.Title == "My Treemap Diagram");
		Verify(() => layout.TitleBox!.Value.Y < 15);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("treemap\ntitle My Treemap Diagram\n\"A\": 1\n"));
		Verify(() => svg.Contains("class=\"treemapTitle\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("transform=\"translate(0, 30)\"", StringComparison.Ordinal));
	}

	[Test]
	public void AnEmptyTreemapDrawsTheRootAsALeaf()
	{
		var layout = Layout("treemap\ntitle T\n");
		Verify(() => layout.Sections.Count == 0);
		Verify(() => layout.Leaves.Single().Box == new TreemapBox(0, 0, 1000, 400));
	}

	[Test]
	public void BothOutputsWriteEveryCaseShape()
	{
		const string source = """
			treemap
			title Budget
			"Section 1"
			    "Leaf 1.1": 12
			    "Section 1.2":::class1
			      "Leaf 1.2.1": 12
			"Section 2"
			    "Leaf 2.1": 20:::class1
			    "Leaf 2.2": 25
			classDef class1 fill:red,color:blue,stroke:#FFD600;
			""";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		Verify(() => svg.Contains("leaf1 class1x", StringComparison.Ordinal));
		Verify(() => svg.Contains("<clipPath id=\"clip-mermaid-0\">", StringComparison.Ordinal));
		Verify(() => svg.Contains("clip-path=\"url(#clip-section-mermaid-1)\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .class1&gt;*{fill:red!important;", StringComparison.Ordinal));
		Verify(() => svg.Contains("{fill:red!important;stroke:rgb(255, 214, 0)!important;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("{font-size:38px;fill:black;fill:blue!important;}", StringComparison.Ordinal));
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !attributes.Contains("<style", StringComparison.Ordinal));
		Verify(() => attributes.Contains("Leaf 2.2", StringComparison.Ordinal));
	}

	private static TreemapLayout Layout(string source)
	{
		var document = (TreemapDocument)Mermaid.Default.Parse(source);
		var styles = Mermaid.Default.ResolveStyles(document);
		var context = new DiagramRenderContext(styles, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
		return new TreemapModule().Layout(document, context);
	}
}
