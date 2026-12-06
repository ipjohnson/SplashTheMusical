using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Wardley;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The Wardley layout and renderer: the projection onto the canvas, links from edge to edge, trends, pipelines, the
/// sourcing marks, the annotations box, stages, the grid, the size, and both SVG outputs. The expected values are
/// mermaid.js 12.3.0's SVG of the corpus cases named.
/// </summary>
public class WardleyRenderTests
{
	private const string TeaShop =
		"wardley-beta\ntitle Tea Shop Value Chain\nanchor Business [0.95, 0.63]\ncomponent Cup of Tea [0.79, 0.61]\n"
		+ "component Kettle [0.43, 0.35]\ncomponent Power [0.10, 0.70]\nBusiness -> Cup of Tea\nKettle -> Power\nevolve Kettle 0.62\n";

	private const string Sourcing =
		"wardley-beta\nsize [1100, 800]\nevolution Genesis@0.25 -> Custom@0.5 -> Product@0.75 -> Commodity@1.0\n"
		+ "component \"Auth Service\" [0.60, 0.55] (outsource)\ncomponent \"Database\" [0.50, 0.45] (buy) (inertia)\n"
		+ "component \"Cloud Platform\" [0.30, 0.95] (market)\n"
		+ "annotations [0.10, 0.20]\nannotation 1,[0.78, 0.82] \"User touchpoints\"\nannotation 2,[0.70, 0.60] \"Integration layer\"\n"
		+ "annotation 3,[0.50, 0.40] \"Data persistence\"\n";

	[Test]
	public void ComponentsSitAtTheirPercentagesAndLinksRunFromEdgeToEdge()
	{
		// corpus/wardley/docs-wardley-001.
		var layout = Layout(TeaShop);
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 900, 600));
		Verify(() => layout.Width == 900 && layout.Height is null);
		var cup = Node(layout, "Cup of Tea");
		var circle = cup.Children.OfType<WardleyCircle>().Single();
		Verify(() => (circle.Cx, circle.Cy, circle.R) == (538.44, 153.83999999999997, 6));
		var label = cup.Children.OfType<WardleyText>().Single();
		Verify(() => (label.X, label.Y, label.Anchor, label.Baseline) == (546.44, 145.83999999999997, "start", "auto"));

		var link = Group(layout, "wardley-links").Children.OfType<WardleyLine>().First();
		Verify(() => (link.X1, link.Y1, link.X2, link.Y2) == (553.3466711455914, 79.08415664300439, 539.6133288544087, 147.95584335699562));

		var trend = Group(layout, "wardley-trends").Children.OfType<WardleyLine>().Single();
		Verify(() => (trend.X1, trend.Y1, trend.X2, trend.Y2) == (329.4, 335.28, 538.48, 335.28));
		Verify(() => trend.MarkerEnd == WardleyMarker.Trend && trend.DashArray == "4 4");
	}

	[Test]
	public void AnAnchorIsABoldCentredLabelWithoutACircle()
	{
		var anchor = Node(Layout(TeaShop), "Business");
		var label = anchor.Children.OfType<WardleyText>().Single();
		Verify(() => anchor.Children.Count == 1);
		Verify(() => (label.X, label.Y) == (554.52, 70.20000000000005));
		Verify(() => (label.FontWeight, label.Anchor, label.Baseline, label.Fill) == ("bold", "middle", "middle", "#000"));
	}

	[Test]
	public void APipelineMovesItsParentToTheTopOfItsBox()
	{
		// corpus/wardley/stm-wardley-pipelines.
		var layout = Layout("wardley-beta\ncomponent A [0.50, 0.50] label [-0, 5]\nanchor A [0.90, 0.40]\npipeline A {\n  component B [0.30] label [4, -6]\n  component \"C D\" [0.60]\n}\n"
			+ "pipeline A_B {\n  component E [0.80]\n}\npipeline A {\n  component F [0.20]\n}\nevolve A_B 0.70\nevolve A_B 0.75\nC D -> E\nF +<> \"A_B_E\"\n");
		var boxes = Group(layout, "wardley-pipelines").Children.OfType<WardleyRect>().Select(r => (r.X, r.Y, r.Width, r.Height));
		Verify(() => boxes.SequenceEqual([((double?)193.8, (double?)288, 30.0, 24.0), (676.2, 288, 30, 24)]));
		var square = Node(layout, "A").Children.OfType<WardleyRect>().Single();
		Verify(() => (square.X, square.Y, square.Width) == (204, 281.59999999999997, 9.600000000000001));
		var links = Group(layout, "wardley-links").Children.OfType<WardleyLine>().Select(l => (l.X1, l.Y1, l.X2, l.Y2)).ToList();
		Verify(() => links.SequenceEqual([(536.4, 300.0, 685.2, 300.0), (214.8, 300, 685.2, 300)]));
	}

	[Test]
	public void SourcingDrawsItsOverlayAndTheMarketItsTriangleOfDots()
	{
		// corpus/wardley/docs-wardley-019.
		var layout = Layout(Sourcing);
		var auth = Node(layout, "Auth Service");
		Verify(() => auth.Children[0] is WardleyCircle { Class: "wardley-outsource-overlay", R: 12, Fill: "#666" });
		Verify(() => auth.Children.OfType<WardleyText>().Single().X == 600.2 + 18);

		var database = Node(layout, "Database");
		var inertia = database.Children.OfType<WardleyLine>().Single();
		Verify(() => (inertia.Class, inertia.X1, inertia.Y1, inertia.Y2, inertia.StrokeWidth) == ("wardley-inertia", 536.8, 394.0, 406.0, 6.0));

		var market = Node(layout, "Cloud Platform");
		Verify(() => market.Children.OfType<WardleyCircle>().Select(c => c.Class).SequenceEqual(["wardley-market-overlay", "wardley-market-dot", "wardley-market-dot", "wardley-market-dot"]));
		var line = market.Children.OfType<WardleyLine>().First();
		Verify(() => (line.X1, line.Y1, line.X2, line.Y2) == (1001.8, 533.5999999999999, 995.564617092752, 544.4));
	}

	[Test]
	public void StagesWithBoundariesSitBetweenThem()
	{
		// corpus/wardley/docs-wardley-019.
		var stages = Group(Layout(Sourcing), "wardley-stages").Children;
		Verify(() => stages.OfType<WardleyText>().Select(t => (t.X, t.Text)).SequenceEqual([(173.5, "Genesis"), (424.5, "Custom"), (675.5, "Product"), (926.5, "Commodity")]));
		Verify(() => stages.OfType<WardleyLine>().Select(l => l.X1).SequenceEqual([299.0, 550, 801]));
		var defaults = Group(Layout(TeaShop), "wardley-stages").Children.OfType<WardleyText>().Select(t => (t.X, t.Text));
		Verify(() => defaults.SequenceEqual([(148.5, "Genesis"), (349.5, "Custom Built"), (550.5, "Product"), (751.5, "Commodity")]));
	}

	[Test]
	public void TheAnnotationsBoxListsTheAnnotationsInsideTheChart()
	{
		// corpus/wardley/docs-wardley-019: mermaid.js's box is 248.8, 677.686 and 219.664 by 74.314 on its page.
		var box = Group(Layout(Sourcing), "wardley-annotations").Children.OfType<WardleyGroup>().Single(g => g.Class == "wardley-annotations-box");
		var rect = box.Children.OfType<WardleyRect>().Single();
		Verify(() => rect.X == 248.8 && rect.Y == 678 && rect.Height == 74);
		Verify(() => Math.Abs(rect.Width - 219.664) < 0.2);
		var lines = box.Children.OfType<WardleyText>().Select(t => (t.Y, t.Text));
		Verify(() => lines.SequenceEqual([(704.0, "1. User touchpoints"), (720, "2. Integration layer"), (736, "3. Data persistence")]));
	}

	[Test]
	public void ANoteAndTheForcesDrawTheirTextAndArrows()
	{
		var layout = Layout("wardley-beta\nnote \"Standardising power\" [0.30, 0.49]\naccelerator \"Cloud\" [0.20, 0.15]\ndeaccelerator \"Habit\" [0.65, 0.15]\n");
		var note = Group(layout, "wardley-notes").Children.OfType<WardleyText>().Single();
		Verify(() => (note.X, note.Y, note.Text, note.FontSize) == (441.96, 400.8, "Standardising power", 11.0));
		var accelerator = Group(layout, "wardley-accelerators").Children.OfType<WardleyArrowPath>().Single();
		Verify(() => accelerator.Points.SequenceEqual([(168.6, 436.2), (208.6, 436.2), (208.6, 428.2), (228.6, 451.2), (208.6, 474.2), (208.6, 466.2), (168.6, 466.2)]));
		var deaccelerator = Group(layout, "wardley-deaccelerators").Children.OfType<WardleyArrowPath>().Single();
		Verify(() => deaccelerator.Points[0] == (228.6, 209.39999999999998) && deaccelerator.Points[3] == (168.6, 224.39999999999998));
		var name = Group(layout, "wardley-deaccelerators").Children.OfType<WardleyText>().Single();
		Verify(() => (name.X, name.Y, name.Text) == (198.6, 254.39999999999998, "Habit"));
	}

	[Test]
	public void ShowGridOfTheSiteConfigDrawsThreeLinesEachWay()
	{
		var grid = Group(Layout("wardley-beta\n", Site(("showGrid", MermaidValue.True))), "wardley-grid").Children.OfType<WardleyLine>().ToList();
		Verify(() => grid.Count == 6 && grid.All(l => l.DashArray == "2 6" && l.Stroke == "lightgrey"));
		Verify(() => (grid[0].X1, grid[1].Y1) == (249, 426));
	}

	[Test]
	public void SizeAndTheSiteConfigSetTheCanvas()
	{
		var sized = Layout(Sourcing);
		Verify(() => sized.ViewBox == new SvgViewBox(0, 0, 1100, 800) && sized.Width == 1100);
		var site = Site(("useMaxWidth", MermaidValue.False), ("width", MermaidValue.FromNumber(500)), ("height", MermaidValue.FromNumber(400)));
		var fixedSize = Layout("wardley-beta\n", site);
		Verify(() => fixedSize.Width == 500 && fixedSize.Height == 400);
		Verify(() => Layout("wardley-beta\nsize [700, 300]\n", site).Width == 700);
	}

	[Test]
	public void TheDocumentsWardleyBetaConfigChangesNothing()
	{
		// mermaid.js 12.3.0 draws a 900 by 600 map without a grid for both, though its facts list the preamble's keys.
		var frontMatter = Layout("---\nconfig:\n  wardley-beta:\n    width: 500\n    showGrid: true\n---\nwardley-beta\n");
		Verify(() => frontMatter.Width == 900 && frontMatter.Map.Children.OfType<WardleyGroup>().All(g => g.Class != "wardley-grid"));
		var directive = Layout("%%{init: {\"wardley-beta\": {\"width\": 500}}}%%\nwardley-beta\n");
		Verify(() => directive.Width == 900);
	}

	[Test]
	public void TextsShowTheirEntityCodesDecoded()
	{
		// corpus/wardley/stm-wardley-name-forms draws A "B" "C".
		var layout = Layout("wardley-beta\ncomponent \"A \\\"B\\\" #quot;C#quot;\" [0.60, 0.70]\n");
		Verify(() => layout.Map.Children.OfType<WardleyGroup>().Single(g => g.Class == "wardley-nodes").Children.OfType<WardleyGroup>().Single().Children.OfType<WardleyText>().Single().Text == "A \"B\" \"C\"");
	}

	[Test]
	public void ALinkWhoseEndsShareAPlaceLeavesOutItsCoordinates()
	{
		// corpus/wardley/stm-wardley-self-link: mermaid.js writes NaN, which Chromium reads as 0.
		const string Source = "wardley-beta\ncomponent A [0.50, 0.50]\nA +'x'> A\n";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source));
		Verify(() => svg.Contains("<line class=\"wardley-link\" stroke=\"#333333\" stroke-width=\"1\" marker-end=\"url(#link-arrow-end-mermaid)\"/>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<text class=\"wardley-link-label\" fill=\"#131300\" font-size=\"10\" text-anchor=\"middle\" dominant-baseline=\"middle\">x</text>", StringComparison.Ordinal));
		var attributes = Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes });
		Verify(() => !attributes.Contains("NaN", StringComparison.Ordinal), $"{attributes}");
	}

	[Test]
	public void TheSvgHasMermaidsGroupsMarkersAndThemeColours()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TeaShop));
		Verify(() => svg.Contains("<marker id=\"arrow-mermaid\" viewBox=\"0 0 10 10\" refX=\"9\" refY=\"5\" markerWidth=\"6\" markerHeight=\"6\" orient=\"auto-start-reverse\"><path d=\"M 0 0 L 10 5 L 0 10 z\" fill=\"#dc3545\" stroke=\"none\"/></marker>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<g class=\"wardley-map\"><rect class=\"wardley-background\" width=\"900\" height=\"600\" fill=\"white\"/><text class=\"wardley-title\" x=\"450\" y=\"24\" fill=\"#131300\" font-size=\"12.600000000000001\" font-weight=\"bold\" text-anchor=\"middle\" dominant-baseline=\"middle\">Tea Shop Value Chain</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text class=\"wardley-axis-label wardley-axis-label-y\" x=\"16\" y=\"300\" fill=\"#131300\" font-size=\"12\" font-weight=\"bold\" text-anchor=\"middle\" transform=\"rotate(-90 16 300)\">Visibility</text>", StringComparison.Ordinal));

		var dark = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\n" + TeaShop);
		Verify(() => dark.Contains("fill=\"#ff6b6b\"", StringComparison.Ordinal), $"{dark}");
	}

	[Test]
	public void TheAttributeOutputDrawsTheMarkersAtTheLineEnds()
	{
		var svg = Mermaid.Default.RenderSvg(TeaShop, new RenderOptions { Output = SvgOutput.Attributes });
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal) && !svg.Contains("<marker", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<path d=\"M 0 0 L 10 5 L 0 10 z\" fill=\"#dc3545\" stroke=\"none\"/>", StringComparison.Ordinal));
		Verify(() => !svg.Contains("dominant-baseline", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("calm")]
	[Arguments("paper-dark")]
	[Arguments("scheme-zinc-light")]
	[Arguments("scheme-one-dark")]
	public void StmsLooksDrawTheMap(string look)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TeaShop, new RenderOptions { Look = look }));
		Verify(() => svg.Contains("class=\"wardley-node wardley-node--component\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg != Mermaid.Default.RenderSvg(TeaShop));
	}

	private static WardleyGroup Group(WardleyLayout layout, string cls) => layout.Map.Children.OfType<WardleyGroup>().Single(g => g.Class == cls);

	private static WardleyGroup Node(WardleyLayout layout, string id) => Group(layout, "wardley-nodes").Children.OfType<WardleyGroup>().Single(g => g.NodeId == id);

	/// <summary>A site config whose <c>wardley-beta</c> holds <paramref name="entries"/>.</summary>
	private static MermaidValue Site(params (string Key, MermaidValue Value)[] entries)
	{
		var wardley = new OrderedDictionary<string, MermaidValue>();
		foreach (var (key, value) in entries)
		{
			wardley[key] = value;
		}

		return MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["wardley-beta"] = MermaidValue.FromEntries(wardley) });
	}

	private static WardleyLayout Layout(string source, MermaidValue? site = null)
	{
		var document = (WardleyDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(site, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new WardleyModule().Layout(document, context);
	}
}
