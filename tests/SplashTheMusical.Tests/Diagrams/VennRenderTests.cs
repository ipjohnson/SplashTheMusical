using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The venn layout and renderer: venn.js's areas and labels, the styles mermaid.js gives them, the text nodes' grid,
/// the pairs <c>ensurePairwiseSubsets</c> adds, and where mermaid.js's render fails.
/// </summary>
public class VennRenderTests
{
	private const string Skills = """
		venn-beta
		  title Software Engineering Skills
		  set Frontend["Frontend"]
		  set Backend["Backend"]
		  set DevOps["DevOps"]
		  union Frontend, Backend["Fullstack"]
		  union Backend, DevOps
		  union Frontend, DevOps
		  union Frontend, Backend, DevOps
		  style Frontend fill:#ff6b6b
		""";

	[VerifyTest]
	public void AreasAndLabelsAreWhereMermaidJsDrawsThem()
	{
		// corpus/venn/e2e-venn-nightly-check-13-...: mermaid.js's SVG and boxes.
		var layout = Layout(Skills);
		layout.OffsetY.Should().Be(24);
		layout.Title!.Text.Should().Be("Software Engineering Skills");
		layout.Title.X.Should().Be(400);
		layout.Title.Y.Should().Be(16);
		layout.Title.FontSize.Should().Be("16px");
		layout.Areas.Select(a => a.ClassName).Should().Equal(
			["venn-area venn-circle venn-set-0",
			"venn-area venn-circle venn-set-1",
			"venn-area venn-circle venn-set-2",
			"venn-area venn-intersection",
			"venn-area venn-intersection",
			"venn-area venn-intersection",
			"venn-area venn-intersection"]);
		layout.Areas.Select(a => string.Join('_', a.Sets)).Should().Equal(
			["Frontend", "Backend", "DevOps", "Backend_Frontend", "Backend_DevOps", "DevOps_Frontend", "Backend_DevOps_Frontend"]);
		layout.Areas.Select(a => (a.Label, a.LabelX, a.LabelY)).Should().Equal(
			[("Frontend", 276d, 307d), ("Backend", 523d, 307d), ("DevOps", 399d, 93d), ("Fullstack", 399d, 312d), ("", 466d, 198d), ("", 333d, 198d), ("", 400d, 236d)]);

		Near(Box(layout.Areas[0]), 191.169, 155.016, 255.984, 255.984);
		Near(Box(layout.Areas[3]), 352.847, 183.776, 94.305, 198.464);
		Near(Box(layout.Areas[6]), 354.482, 183.776, 91.036, 87.207);
	}

	[VerifyTest]
	public void TheStylesAreMermaidJssAndVennJss()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Skills));
		var rules = Rules(svg);

		// The style's fill, its stroke, and the label khroma darkens from it, rgb(209, 0, 0).
		rules.Should().Contain("path.stm-style-1{fill-opacity:0.1;fill:rgb(255, 107, 107);stroke:rgb(255, 107, 107);stroke-width:2.5;stroke-opacity:0.95;", $"{string.Join('\n', rules)}");
		rules.Should().Contain("text.stm-style-2{fill:hsl(0, 100%, 40.9803921569%);font-size:24px;", $"{string.Join('\n', rules)}");

		// redux-color's venn2 for the second set, and a clear intersection.
		rules.Should().Contain("path.stm-style-3{fill-opacity:0.1;fill:rgb(45, 212, 191);stroke:rgb(45, 212, 191);stroke-width:2.5;stroke-opacity:0.95;", $"{string.Join('\n', rules)}");
		rules.Should().Contain("path.stm-style-7{fill-opacity:0;fill:transparent;", $"{string.Join('\n', rules)}");
		svg.Should().Contain("<g class=\"venn-area venn-intersection\" data-venn-sets=\"Backend_Frontend\">");
		svg.Should().Contain("<g transform=\"translate(0, 24)\">");
	}

	[VerifyTest]
	public void AStyledUnionIsFilledAndAnInvalidValueKeepsTheOneBefore()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			"venn-beta\n  set A\n  set B\n  union A, B\n  style A, B fill:#ff0000, color:blue\n  style A fill:#00ff00, fill-opacity:lots, stroke-width:4\n"));
		var rules = Rules(svg);

		// venn.js's fill-opacity stays, as Chromium keeps it when mermaid.js's value does not parse.
		rules.Should().Contain("path.stm-style-0{fill-opacity:0.25;fill:rgb(0, 255, 0);stroke:rgb(0, 255, 0);stroke-width:4;stroke-opacity:0.95;", $"{string.Join('\n', rules)}");
		rules.Should().Contain("path.stm-style-4{fill-opacity:1;fill:rgb(255, 0, 0);", $"{string.Join('\n', rules)}");
		rules.Should().Contain("text.stm-style-5{fill:blue;font-size:24px;", $"{string.Join('\n', rules)}");
	}

	[VerifyTest]
	public void TextNodesFillMermaidJssGrid()
	{
		// corpus/venn/e2e-venn-pr-check-6-...: mermaid.js's foreignObject boxes.
		var layout = Layout("venn-beta\n  set A\n    text \"Item 1\"\n    text \"Item 2\"\n  set B\n    text \"Item 3\"\n  union A, B\n    text \"Shared\"\n");
		layout.HasTextNodes.Should().BeTrue();
		layout.TextAreas.Select(a => a.Nodes.Count).Should().Equal([2, 1, 1]);
		foreach (var a in layout.TextAreas)
		{
			a.FontSize.Should().Be("20px");
		}
		Near(layout.TextAreas[0].Nodes[0], 58.698, 122.240, 117.760, 235.520);
		Near(layout.TextAreas[0].Nodes[1], 189.542, 122.240, 117.760, 235.520);
		Near(layout.TextAreas[1].Nodes[0], 499.240, 122.240, 235.520, 235.520);
		Near(layout.TextAreas[2].Nodes[0], 332.225, 172.225, 135.550, 135.550);
		layout.TextAreas[2].Nodes[0].Lines.Select(l => l.Text).Should().Equal(["Shared"]);

		var middle = 172.225 + (135.550 / 2);
		Math.Abs(layout.TextAreas[2].Nodes[0].Lines[0].Baseline - (middle - 11 + 18)).Should().BeLessThan(0.001);
	}

	[VerifyTest]
	public void ATextNodeBreaksAtSpacesToItsBoxsWidth()
	{
		var layout = Layout("venn-beta\n  set A\n    text \"one two three four five six seven eight nine ten eleven twelve\"\n  set B\n");
		var node = layout.TextAreas[0].Nodes[0];
		node.Lines.Count.Should().BeGreaterThan(1);
		string.Join(' ', node.Lines.Select(l => l.Text)).Should().Be("one two three four five six seven eight nine ten eleven twelve");
		var font = new FontSpec("\"Recursive Variable\",arial,sans-serif", 20);
		foreach (var l in node.Lines)
		{
			TextMeasurer.Default.Measure(l.Text, font).Width.Should().BeLessThanOrEqualTo(node.Width);
		}
		foreach (var p in node.Lines.Zip(node.Lines.Skip(1)))
		{
			(p.Second.Baseline - p.First.Baseline).Should().Be(22);
		}
	}

	[VerifyTest]
	public void AUnionOfThreeSetsGetsItsMissingPairs()
	{
		var document = (VennDocument)Mermaid.Default.Parse("venn-beta\n  set C:8\n  set A:20\n  set B\n  union A, C\n  union C, B, A\n");
		VennLayoutStep.RenderSets(document).Select(s => (string.Join(',', s.Sets), s.Size, s.Label)).Should().Equal(
			[("C", 8d, (string?)null), ("A", 20d, null), ("B", 10d, null), ("A,C", 2.5, null), ("A,B,C", 10d / 9, null), ("A,B", 2.5, ""), ("B,C", 2d, "")]);
	}

	[VerifyTest]
	public void AColourKhromaCannotReadFailsAsMermaidJsDoes() =>
		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg("venn-beta\n  set A\n  style A fill:nocolour\n"))
			.Message.Should().Contain("Unsupported color format: \"nocolour\"");

	[VerifyTest]
	public void ASetNamedAfterAnObjectMethodWithoutALabelFailsAsMermaidJsDoes() =>
		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg("venn-beta\n  set constructor\n  set B\n"))
			.Message.Should().Contain("label.split is not a function");

	[VerifyTest]
	public void ALabelledSetNamedAfterAnObjectMethodIsDrawn()
	{
		var layout = Layout("venn-beta\n  set constructor[\"C\"]\n  set B\n");
		layout.Areas.Select(a => a.Label).Should().Equal(["C", "B"]);
	}

	[VerifyTest]
	public void ManySetsHitTheNodeLimit()
	{
		var source = "venn-beta\n" + string.Concat(Enumerable.Range(0, 30).Select(i => $"  set S{i}\n"));
		var mermaid = new Mermaid(new MermaidOptions { Limits = new ResourceLimits { MaxNodesAfterLayout = 400 } });
		Throws<MermaidResourceLimitException>(() => mermaid.RenderSvg(source));
		var withoutDeadline = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } });
		withoutDeadline.RenderSvg(source).Length.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void TheLayoutStopsWhenTheTokenIsCancelled()
	{
		var source = "venn-beta\n" + string.Concat(Enumerable.Range(0, 12).Select(i => $"  set S{i}\n"));
		var document = (VennDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, cancellationToken: cancelled.Token);
		Throws<OperationCanceledException>(() => new VennModule().Layout(document, context));
	}

	[VerifyTest]
	public void TheAttributeOutputPaintsTheRulesAsAttributes()
	{
		var svg = Mermaid.Default.RenderSvg(Skills, new RenderOptions { Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style");
		svg.Should().Contain("fill=\"#ff6b6b\"", $"{svg}");
		svg.Should().NotContain("dy=");
	}

	[VerifyTest]
	public void UseDebugLayoutDrawsTheRoomAndTheCells()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  venn:\n    useDebugLayout: true\n---\nvenn-beta\n  set A\n    text one\n    text two\n"));
		svg.Should().Contain("class=\"venn-text-debug-circle\"");
		svg.Should().Contain("stroke-dasharray=\"3 2\"", $"{svg}");
		svg.Split("class=\"venn-text-debug-cell\"").Should().HaveCount(3);
	}

	private static List<string> Rules(string svg)
	{
		var style = svg[(svg.IndexOf("<style>", StringComparison.Ordinal) + 7)..svg.IndexOf("</style>", StringComparison.Ordinal)];
		return [.. style.Split('}').Select(r => r.Replace("#mermaid ", "", StringComparison.Ordinal))];
	}

	private static ShapeBounds Box(VennAreaDrawing area) => PathBounds.Measure(SplashTheMusical.Rendering.SvgText.Format(area.Path));

	private static void Near(ShapeBounds box, double x, double y, double width, double height)
	{
		const double Tolerance = 0.01;
		Math.Abs(box.MinX - x).Should().BeLessThanOrEqualTo(Tolerance, $"at {box.MinX}, {box.MinY}");
		Math.Abs(box.MinY - y).Should().BeLessThanOrEqualTo(Tolerance, $"at {box.MinX}, {box.MinY}");
		Math.Abs(box.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"{box.Width} by {box.Height}");
		Math.Abs(box.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"{box.Width} by {box.Height}");
	}

	private static void Near(VennTextNodeDrawing node, double x, double y, double width, double height)
	{
		const double Tolerance = 0.01;
		Math.Abs(node.X - x).Should().BeLessThanOrEqualTo(Tolerance, $"at {node.X}, {node.Y}");
		Math.Abs(node.Y - y).Should().BeLessThanOrEqualTo(Tolerance, $"at {node.X}, {node.Y}");
		Math.Abs(node.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"{node.Width} by {node.Height}");
		Math.Abs(node.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"{node.Width} by {node.Height}");
	}

	private static VennLayout Layout(string source)
	{
		var document = (VennDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new VennModule().Layout(document, context);
	}
}
