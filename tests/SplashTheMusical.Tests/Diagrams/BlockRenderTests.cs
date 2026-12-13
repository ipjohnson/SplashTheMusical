using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Block;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The block layout and renderer: the grid <see cref="BlockLayoutStep"/> ports from <c>layout.ts</c>, the
/// <c>composite</c> and <c>block_arrow</c> shapes of <see cref="BlockShapes"/>, the edges and their labels, and the SVG.
/// The expected boxes are the oracle's, from the <c>.boxes.txt</c> file of the corpus case each test names.
/// </summary>
public class BlockRenderTests
{
	[VerifyTest]
	public void NestedBlocksArrowsAndSpacesAreWhereMermaidJsPutsThem()
	{
		// corpus/block/docs-block-001: the composite ID spans the root's one column and shares its width among A, B
		// and C, the space takes a row, and B's wide label sets every block's width.
		var boxes = Boxes("""
			block
			columns 1
			  db(("DB"))
			  blockArrowId6<["&nbsp;&nbsp;&nbsp;"]>(down)
			  block:ID
			    A
			    B["A wide one in the middle"]
			    C
			  end
			  space
			  D
			  ID --> D
			  C --> D
			  style B fill:#969,stroke:#333,stroke-width:4px
			""", out var viewBox);
		Near(boxes, "node A", 8, -20, 205.453, 40);
		Near(boxes, "node B", 221.453, -20, 205.453, 40);
		Near(boxes, "node C", 434.906, -20, 205.453, 40);
		Near(boxes, "node D", 0, 100, 648.359, 56);
		Near(boxes, "node ID", 0, -28, 648.359, 56);
		Near(boxes, "node blockArrowId6", 293.508, -80, 61.344, 36);
		Near(boxes, "node db", 303.821, -148.358, 40.716, 40.716);
		Near(boxes, "edge C --> D", 374.303, 20, 129.978, 77.943);
		Near(boxes, "edge ID --> D", 324.18, 28, 0, 68);
		Math.Abs(viewBox.X + 5).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Y + 153.358).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Width - 658.359).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Height - 314.358).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void AnNbspWithoutSemicolonIsASpaceInABlockArrow()
	{
		// corpus/block/fuzz-cc46f141d54b7b78: the browser decodes &nbsp without its semicolon.
		var boxes = Boxes("""
			block
			  blockArrow<["&nbsp"]>(up)
			""", out var viewBox);
		Near(boxes, "node blockArrow", 0, -20, 52.453, 36);
		Math.Abs(viewBox.Width - 62.453).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void ASpanIsItsColumnsWideWithThePaddingBetweenThem()
	{
		// corpus/block/docs-block-004.
		var boxes = Boxes("""
			block
			  columns 3
			  a["A label"] b:2 c:2 d
			""", out _);
		Near(boxes, "node a", 0, -44, 80.047, 40);
		Near(boxes, "node b", 88.047, -44, 168.094, 40);
		Near(boxes, "node c", 0, 4, 168.094, 40);
		Near(boxes, "node d", 176.094, 4, 80.047, 40);
	}

	[VerifyTest]
	public void SpacesTakeTheirColumnsAndAnEdgeLabelSitsHalfWay()
	{
		// corpus/block/docs-block-022.
		var boxes = Boxes("""
			block
			  A space:2 B
			  A-- "X" -->B
			""", out var viewBox);
		Near(boxes, "node A", 0, -20, 42.672, 40);
		Near(boxes, "node B", 152.016, -20, 42.672, 40);
		Near(boxes, "edge A --> B", 42.672, 0, 105.344, 0);
		Near(boxes, "edge-label A --> B", 92.008, -12, 10.672, 24);
		Math.Abs(viewBox.Width - 204.688).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Height - 50).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void AClassDefNamedBlockPadsTheSpanOfEveryLabel()
	{
		// corpus/block/gh-asimov-specs-asimov-specs-1: .block span reaches every label in the group g.block. The empty
		// pieces of a node label's padded span before and after its p take a line each, and an edge label's inline p
		// takes the span's left and right padding.
		var boxes = Boxes("""
			block-beta
			  classDef block height:48px,padding:8px;
			  columns 5
			  space:2 Options space:2
			  space:5
			  Input space Program space Output
			  Options --> Program
			  Input-- "input" -->Program
			  Program-- "output" -->Output
			  Options[/"Options"\]
			  Program["Reasoner"]
			  Input[/"Graph"/]
			  Output[/"Graph"/]
			""", out var viewBox);
		Near(boxes, "node Input", 0, 52, 143.141, 88);
		Near(boxes, "node Options", 298.281, -140, 151.141, 88);
		Near(boxes, "node Program", 302.281, 52, 143.141, 88);
		Near(boxes, "node Output", 604.563, 52, 143.141, 88);
		Near(boxes, "edge-label Input --> Program", 197.359, 84, 50.703, 24);
		Near(boxes, "edge-label Program --> Output", 494.75, 84, 60.484, 24);
		Math.Abs(viewBox.Width - 757.703).Should().BeLessThanOrEqualTo(0.01);
		Math.Abs(viewBox.Height - 290).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void APaddedClassOfABlockAddsLinesToItsLabelAndLeavesTheEdgeLabels()
	{
		var boxes = Boxes("""
			block
			  classDef padded padding:4px
			  A B
			  A-- "x" -->B
			  class A padded
			""", out _);
		var plain = Boxes("""
			block
			  A B
			  A-- "x" -->B
			""", out _);
		boxes["node A"].Height.Should().Be(plain["node A"].Height + 48);
		boxes["edge-label A --> B"].Width.Should().Be(plain["edge-label A --> B"].Width);
	}

	[VerifyTest]
	public void ASpanPastTheEndOfARowFillsOnlyTheRestOfIt()
	{
		// c starts in the last column of the first row, so it takes that column only and d starts the second row.
		var nodes = Layout("""
			block
			  columns 3
			  a b c:2 d
			""").Root.Nodes.ToDictionary(node => node.Id);
		nodes["c"].Y.Should().Be(nodes["a"].Y);
		nodes["d"].Y.Should().BeGreaterThan(nodes["a"].Y);
		nodes["d"].X.Should().Be(nodes["a"].X);
	}

	[VerifyTest]
	public void ABlockWithoutColumnsPutsItsChildrenInOneRow()
	{
		var nodes = Layout("""
			block
			  block
			    a
			    b
			    c
			  end
			""").Root.Nodes;
		var children = nodes.Where(node => node.Id is "a" or "b" or "c").ToList();
		children.Should().HaveCount(3);
		children.All(node => node.Y == children[0].Y).Should().BeTrue();
		children[0].X.Should().BeLessThan(children[1].X);
		children[1].X.Should().BeLessThan(children[2].X);
	}

	[VerifyTest]
	public void ColumnsZeroFailsAsMermaidJsDoes()
	{
		var thrown = Throws<MermaidParseException>(() => Layout("""
			block
			  columns 0
			  a b
			"""));
		thrown.Diagnostics[0].Message.Should().Be("Columns must be an integer !== 0.");
	}

	[VerifyTest]
	public void ArrowDirectionsPickTheOutline()
	{
		static string Key(params string[] directions) =>
			string.Join(' ', BlockShapes.ArrowPoints(directions, 10, 20, 8, null).Select(point => $"{point.X},{point.Y}"));

		// x is right and left, y is up and down, and the order the directions come in does not matter.
		Key("x").Should().Be(Key("left", "right"));
		Key("y").Should().Be(Key("down", "up"));
		Key("x", "y").Should().Be(Key("right", "left", "up", "down"));
		BlockShapes.ArrowPoints(["right", "left", "up", "down"], 10, 20, 8, null).Should().HaveCount(16);

		// The lexer leaves the space of "( right)" in the direction, which getArrowPoints does not know.
		Key(" right").Should().Be("0,0");
		Key().Should().Be("0,0");

		// The natural width is the label and two arrowheads of half the height, which is the label and the padding.
		var down = BlockShapes.ArrowPoints(["down"], 10, 20, 8, null);
		down.Max(point => point.X).Should().Be(10 + 36 + 8);
		down.Min(point => point.Y).Should().Be(-36 + 4);
	}

	[VerifyTest]
	public void ASpanningBlockArrowTakesTheWidthOfItsColumns()
	{
		var nodes = Layout("""
			block
			  columns 3
			  a["A wide label here"] b c
			  arrow<["x"]>(right):3
			""").Root.Nodes.ToDictionary(node => node.Id);
		// A right arrow's outline starts half its height in from the left of the width it is given.
		var polygon = nodes["arrow"].Geometry!.Elements.Single();
		var row = nodes["c"].X + (nodes["c"].Geometry!.Width / 2) - (nodes["a"].X - (nodes["a"].Geometry!.Width / 2));
		var right = polygon.Points!.Max(point => point.X);
		polygon.Kind.Should().Be(ShapeElementKind.Polygon);
		Math.Abs(right - row).Should().BeLessThanOrEqualTo(0.01, $"the arrow ends at {right} and the row is {row} wide");
		Math.Abs(polygon.Translate!.Value.X + (row / 2)).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void ACompositeIsDrawnAtTheSizeTheGridGivesIt()
	{
		var layout = Layout("""
			block
			  block:group
			    a b
			  end
			""");
		var group = layout.Root.Nodes.Single(node => node.Id == "group");
		var rect = group.Geometry!.Elements.Single();
		rect.Class.Should().Be("basic cluster composite label-container");
		group.Classes.Should().Be("node default flowchart-label default flowchart-label");
		var a = layout.Root.Nodes.Single(node => node.Id == "a");
		Math.Abs(rect.Width - ((2 * (a.Geometry!.Width + 8)) + 8)).Should().BeLessThanOrEqualTo(0.01);
	}

	[VerifyTest]
	public void TheHeightGetsTheMagicFactorWithoutUseMaxWidth()
	{
		// docs-block-022 is 194.688 by 40, so the factor is round(0.125 * 4.87), 1.
		var layout = Layout("""
			---
			config:
			  block:
			    useMaxWidth: false
			---
			block
			  A space:2 B
			  A-- "X" -->B
			""");
		Math.Abs(layout.Height.GetValueOrDefault() - 51).Should().BeLessThanOrEqualTo(0.01);
		Layout("block\n  A\n").Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void AColourThemeStampsTheCompositesSlot()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			---
			config:
			  theme: redux-color
			---
			block
			  block:one
			    a
			  end
			  block:two
			    b
			  end
			"""));
		svg.Should().Contain("data-id=\"one\" data-look=\"classic\" data-color-id=\"color-0\"");
		svg.Should().Contain("data-id=\"two\" data-look=\"classic\" data-color-id=\"color-1\"");
		svg.Should().NotContain("data-id=\"a\" data-look=\"classic\" data-color-id");
		svg.Should().Contain("[data-look=\"classic\"][data-color-id=\"color-0\"].node rect.composite{");
	}

	[VerifyTest]
	public void TheSvgDrawsTheEdgesOverTheBlocksAndPassesTheSanitizer()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			block
			  columns 2
			  a(("A")) b{"B"}
			  c[("C")] d>"D"]
			  a -- "to b" --> b
			  c -.- d
			  classDef hot fill:#f96
			  class c hot
			  style d stroke:#f00
			"""));

		foreach (var part in new[]
		{
			"aria-roledescription=\"block\"",
			"<g class=\"block\">",
			"id=\"mermaid_block-pointEnd\"",
			"id=\"mermaid-mermaid-1-a-b\"",
			"marker-end=\"url(#mermaid_block-pointEnd)\"",
			" edge-thickness-normal edge-pattern-solid flowchart-link LS-a1 LE-b1",
			" edge-thickness-normal edge-pattern-dotted flowchart-link LS-a1 LE-b1",
			"class=\"node hot flowchart-label stm-style-",
			".node .cluster{",
			".hot&gt;*{",
		})
		{
			svg.Should().Contain(part, $"the SVG has no {part}");
		}

		svg.Should().Contain(">to b<");
		var lastNode = svg.IndexOf("id=\"mermaid-d\"", StringComparison.Ordinal);
		var firstEdge = svg.IndexOf("data-edge=\"true\"", StringComparison.Ordinal);
		lastNode.Should().BeGreaterThan(0, $"the first edge is at {firstEdge} and the last block at {lastNode}");
		firstEdge.Should().BeGreaterThan(lastNode, $"the first edge is at {firstEdge} and the last block at {lastNode}");
	}

	private static Dictionary<string, FlowchartBox> Boxes(string source, out SvgViewBox viewBox)
	{
		var layout = Layout(source);
		viewBox = layout.ViewBox!.Value;
		return FlowchartLayout.BoxesOf(layout.Root).ToDictionary(box => box.Kind + " " + box.Name);
	}

	private static void Near(Dictionary<string, FlowchartBox> boxes, string name, double x, double y, double width, double height)
	{
		boxes.TryGetValue(name, out var box).Should().BeTrue($"no box {name} in {string.Join(", ", boxes.Keys)}");
		Math.Abs(box.X - x).Should().BeLessThanOrEqualTo(0.01, $"{name} at {box.X}, {box.Y}");
		Math.Abs(box.Y - y).Should().BeLessThanOrEqualTo(0.01, $"{name} at {box.X}, {box.Y}");
		Math.Abs(box.Width - width).Should().BeLessThanOrEqualTo(0.01, $"{name} is {box.Width} by {box.Height}");
		Math.Abs(box.Height - height).Should().BeLessThanOrEqualTo(0.01, $"{name} is {box.Width} by {box.Height}");
	}

	private static BlockLayout Layout(string source)
	{
		var document = (BlockDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new BlockModule().Layout(document, context);
	}
}
