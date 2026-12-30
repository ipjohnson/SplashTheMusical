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

	[VerifyTest]
	public void SectionsAndLeavesAreAtD3sRectangles()
	{
		// corpus/treemap/docs-treemap-002: the oracle's boxes and canvas.
		var layout = Layout(Products);
		layout.Sections.Select(s => Rect(s.Box)).Should().Equal([(0, 0, 1000, 400), (10, 35, 980, 355), (20, 70, 529, 310), (559, 70, 421, 310)]);
		layout.Leaves.Select(l => l.Node!.Name).Should().Equal(new[] { "Phones", "Computers", "Accessories", "Men's", "Women's" });
		Rect(layout.Leaves[0].Box).Should().Be((30, 105, 249, 265));
		Rect(layout.Leaves[4].Box).Should().Be((569, 243, 401, 127));
		layout.ViewBox.Should().Be(new SvgViewBox(2, 27, 996, 371));
		layout.Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void TheColourScalesTakeTheNamesInDrawOrder()
	{
		var layout = Layout(Products);
		var variables = Mermaid.Default.ResolveStyles("treemap").Config.ThemeVariables!;
		string Theme(string name) => variables[name]!.String;

		// colorScale: the root, then the sections; the leaves take their parent's. The label scale starts at the first
		// section below the root.
		layout.Sections[0].Fill.Should().Be("transparent");
		layout.Sections[1].Fill.Should().Be(Theme("cScale0"));
		layout.Sections[2].Fill.Should().Be(Theme("cScale1"));
		layout.Sections[2].Stroke.Should().Be(Theme("cScalePeer1"));
		layout.Sections[1].Label!.Fill.Should().Be(Theme("cScaleLabel0"));
		layout.Leaves[0].Fill.Should().Be(Theme("cScale1"));
		layout.Leaves[0].Label!.Fill.Should().Be(Theme("cScaleLabel3"));
	}

	[VerifyTest]
	public void ALeafGroupCarriesItsClassWithMermaidsX()
	{
		var layout = Layout("treemap\n\"A\"\n  \"B\": 1:::hot\n  \"C\": 2\nclassDef hot fill:red,color:blue\n");
		layout.Leaves[0].GroupClass.Should().Be("treemapNode treemapLeafGroup leaf0x");
		layout.Leaves[1].GroupClass.Should().Be("treemapNode treemapLeafGroup leaf1 hotx");
		NotNull(layout.Leaves[1].RectClass);
		layout.Classes.Single().Id.Should().Be("hot");
	}

	[VerifyTest]
	public void ALongSectionLabelIsCutWithAnEllipsis()
	{
		var layout = Layout("treemap\n\"A section name far too long for the narrow section it heads\"\n  \"x\": 1\n\"B\"\n  \"y\": 40\n");
		var label = layout.Sections.Single(s => s.Node?.Name.StartsWith('A') == true).Label!.Text;
		label.Should().EndWith("...");
		"A section name far too long for the narrow section it heads".Should().StartWith(label[..^3]);
	}

	[VerifyTest]
	public void ALeafLabelShrinksToFitAndHidesWhenItCannot()
	{
		var layout = Layout("treemap\n\"S\"\n  \"Wide\": 1000\n  \"A long label in a thin leaf\": 1\n");
		layout.Leaves[0].Label!.FontSize.Should().Be(38);
		layout.Leaves[1].Label.Should().BeNull();
		layout.Leaves[1].Value.Should().BeNull();
	}

	[VerifyTest]
	public void TheTreemapConfigSizesAndFormats()
	{
		var layout = Layout("---\nconfig:\n  treemap:\n    nodeWidth: 50\n    nodeHeight: 30\n    diagramPadding: 0\n    useMaxWidth: false\n    valueFormat: '$0,0'\n    showValues: true\n---\ntreemap\n\"A\": 1234\n");
		// The root is a section, so the leaf sits inside its padding of 35 above and 10 on the other sides.
		Rect(layout.Leaves.Single().Box).Should().Be((10, 35, 480, 255));
		layout.ViewBox.Should().Be(new SvgViewBox(10, 35, 480, 255));
		layout.Height.Should().Be(255);
		layout.Leaves.Single().Value!.Text.Should().Be("$1,234");
	}

	[VerifyTest]
	public void WithoutValuesNoValueTextIsDrawn()
	{
		var layout = Layout("---\nconfig:\n  treemap:\n    showValues: false\n---\ntreemap\n\"S\"\n  \"A\": 1\n");
		layout.Sections[1].Value.Should().BeNull();
		layout.Leaves[0].Value.Should().BeNull();
	}

	[VerifyTest]
	public void ATitleMovesTheTreemapDown()
	{
		var layout = Layout("treemap\ntitle My Treemap Diagram\n\"A\": 1\n");
		layout.TitleHeight.Should().Be(30);
		layout.Title.Should().Be("My Treemap Diagram");
		layout.TitleBox!.Value.Y.Should().BeLessThan(15);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("treemap\ntitle My Treemap Diagram\n\"A\": 1\n"));
		svg.Should().Contain("class=\"treemapTitle\"");
		svg.Should().Contain("transform=\"translate(0, 30)\"");
	}

	[VerifyTest]
	public void AnEmptyTreemapDrawsTheRootAsALeaf()
	{
		var layout = Layout("treemap\ntitle T\n");
		layout.Sections.Should().BeEmpty();
		Rect(layout.Leaves.Single().Box).Should().Be((0, 0, 1000, 400));
	}

	[VerifyTest]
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
		svg.Should().Contain("leaf1 class1x");
		svg.Should().Contain("<clipPath id=\"clip-mermaid-0\">");
		svg.Should().Contain("clip-path=\"url(#clip-section-mermaid-1)\"");
		svg.Should().Contain("#mermaid .class1&gt;*{fill:red!important;");
		svg.Should().Contain("{fill:red!important;stroke:rgb(255, 214, 0)!important;}");
		svg.Should().Contain("{font-size:38px;fill:black;fill:blue!important;}");
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));
		attributes.Should().NotContain("<style");
		attributes.Should().Contain("Leaf 2.2");
	}

	private static (double X, double Y, double Width, double Height) Rect(TreemapBox box) => (box.X, box.Y, box.Width, box.Height);

	private static TreemapLayout Layout(string source)
	{
		var document = (TreemapDocument)Mermaid.Default.Parse(source);
		var styles = Mermaid.Default.ResolveStyles(document);
		var context = new DiagramRenderContext(styles, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
		return new TreemapModule().Layout(document, context);
	}
}
