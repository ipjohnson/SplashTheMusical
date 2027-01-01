using System.Text.RegularExpressions;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Block;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// <see cref="LookOptions.OpaqueEdgeLabels"/> and <see cref="LookOptions.SeparateEdgeLabels"/>, which
/// <see cref="TestLook"/> turns on, on the diagrams of <see cref="LookCases"/>.
/// </summary>
public class LookOptionsTests
{
	private static readonly LookOptions Separate = new() { SeparateEdgeLabels = true };

	private static readonly Mermaid Opaque = new(new MermaidOptions { Look = "opaque" }, looks: [new OptionsLook("opaque", new LookOptions { OpaqueEdgeLabels = true })]);

	private static readonly Mermaid OpaqueAttributes = new(
		new MermaidOptions { Look = "opaque", Output = SvgOutput.Attributes },
		looks: [new OptionsLook("opaque", new LookOptions { OpaqueEdgeLabels = true })]);

	private const string SvgLabels = "%%{init: {\"htmlLabels\": false, \"flowchart\": {\"htmlLabels\": false}}}%%\n";

	/// <summary>
	/// The diagram types whose layout calls <see cref="FlowchartLabelSeparation.Apply"/>: the flowchart and swimlane
	/// through <c>FlowchartModule</c>, the six graph types through <c>GraphDrawing</c>, and the block diagram. A mindmap
	/// reaches it only with a <c>layout</c> set, which its case does not set.
	/// </summary>
	private static readonly HashSet<string> SeparatedTypes =
	[
		FlowchartModule.FlowchartV2, FlowchartModule.Swimlane, "stateDiagram", "classDiagram", "er", "requirement", "agentflow", "usecase", "block",
	];

	/// <summary>The cases of the types <see cref="LookOptions.SeparateEdgeLabels"/> reaches.</summary>
	public static IEnumerable<(string, string)> Cases() =>
		LookCases.All.Where(c => SeparatedTypes.Contains(Mockup.Default.Parse(c.Source).DiagramType));

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void SeparatedLabelsOverlapNoLabelAndNoNode(string name, string source)
	{
		var (labels, nodes) = Collect(Root(source, Separate));

		var problems = new List<string>();
		for (var i = 0; i < labels.Count; i++)
		{
			for (var j = i + 1; j < labels.Count; j++)
			{
				if (FlowchartLabelSeparation.Overlap(labels[i].Box, labels[j].Box))
				{
					problems.Add($"{labels[i].Name} overlaps {labels[j].Name}");
				}
			}

			problems.AddRange(nodes.Where(node => FlowchartLabelSeparation.Overlap(labels[i].Box, node.Box)).Select(node => $"{labels[i].Name} overlaps node {node.Name}"));
		}

		labels.Count.Should().BeGreaterThan(0, name);
		problems.Should().BeEmpty($"{name}:\n{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void AMovedLabelTouchesOrSitsBesideItsOwnEdge(string name, string source)
	{
		var (before, _) = Collect(Root(source, LookOptions.Default));
		var (after, _) = Collect(Root(source, Separate));

		var far = before.Zip(after)
			.Where(pair => pair.First.Box.Fields() != pair.Second.Box.Fields() && Distance(pair.Second.Box, pair.Second.Path) > FlowchartLabelSeparation.Beside + 0.01)
			.Select(pair => $"{pair.Second.Name} is {Distance(pair.Second.Box, pair.Second.Path)} from its edge");

		before.Should().HaveCount(after.Count);
		far.Should().BeEmpty($"{name}:\n{string.Join('\n', far)}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheViewBoxHoldsEveryLabel(string name, string source)
	{
		var layout = Layout(source, Separate);
		var view = layout.ViewBox!.Value;
		var (labels, _) = Collect(Root(layout));

		var outside = labels.Where(label => label.Box.MinX < view.X || label.Box.MinY < view.Y || label.Box.MaxX > view.X + view.Width || label.Box.MaxY > view.Y + view.Height)
			.Select(label => label.Name);

		outside.Should().BeEmpty($"{name}: {string.Join(", ", outside)}");
	}

	[VerifyTest]
	public void TheMermaidJsLookKeepsMermaidsPlacesWhereTheLabelsOverlap()
	{
		var (labels, _) = Collect(Root(LookCases.Dagre + LookCases.Issue269, LookOptions.Default));
		var loop = labels.Single(label => label.Name == "Running --> Running");
		var post = labels.First(label => label.Name == "Running --> Disposing");

		FlowchartLabelSeparation.Overlap(loop.Box, post.Box).Should().BeTrue();
	}

	[VerifyTest]
	public void SeparatingMovesOnlyTheLabelsThatOverlap()
	{
		var (before, _) = Collect(Root(LookCases.Dagre + LookCases.Issue269, LookOptions.Default));
		var (after, _) = Collect(Root(LookCases.Dagre + LookCases.Issue269, Separate));

		var moved = before.Zip(after).Where(pair => pair.First.Box.Fields() != pair.Second.Box.Fields()).Select(pair => pair.First.Name).ToList();

		// The loop's label and the POST label overlap. Moving the POST label can push the other Running --> Disposing label.
		moved.Count.Should().BeGreaterThan(0, $"moved: {string.Join(", ", moved)}");
		moved.All(name => name.StartsWith("Running -->", StringComparison.Ordinal)).Should().BeTrue($"moved: {string.Join(", ", moved)}");
	}

	[VerifyTest]
	public void WhereNoPlaceByItsEdgeIsFreeALabelMovesAcrossIt()
	{
		// The two labels of the crossing edges sit in the 60 px between the columns, which neither fits beside the other.
		const string Crossing = "block-beta\n  columns 3\n  A space B\n  space space space\n  C space D\n  A -- \"down to D\" --> D\n  C -- \"across to B\" --> B\n";
		var layout = Layout(Crossing, Separate);
		var (labels, nodes) = Collect(Root(layout));
		var view = layout.ViewBox!.Value;

		labels.Should().HaveCount(2);
		FlowchartLabelSeparation.Overlap(labels[0].Box, labels[1].Box).Should().BeFalse();
		labels.Any(label => nodes.Any(node => FlowchartLabelSeparation.Overlap(label.Box, node.Box))).Should().BeFalse();
		labels.All(label => label.Box.MinY >= view.Y && label.Box.MaxY <= view.Y + view.Height).Should().BeTrue();
	}

	[VerifyTest]
	public void TheSameDiagramGivesTheSameSvg()
	{
		var mermaid = new Mermaid(new MermaidOptions { Look = TestLook.LookName }, [Mockup.Module], looks: [TestLook.Instance]);

		foreach (var (_, source) in LookCases.All)
		{
			mermaid.RenderSvg(source).Should().Be(new Mermaid(new MermaidOptions { Look = TestLook.LookName }, [Mockup.Module], looks: [TestLook.Instance]).RenderSvg(source));
		}
	}

	[VerifyTest]
	[Row("flowchart LR\n  A -->|hello label| B\n", "#cccccc")]
	[Row("stateDiagram-v2\n  A --> B : hello label\n", "#cccccc")]
	[Row("classDiagram\n  A \"1\" --> \"*\" B : hello label\n", "#ffffff")]
	[Row("erDiagram\n  A ||--o{ B : \"hello label\"\n", "#ffffff")]
	[Row("block-beta\n  A space B\n  A -- \"hello label\" --> B\n", "#ededed")]
	[Row("requirementDiagram\n  requirement r {\n    id: 1\n  }\n  element e {\n    type: sim\n  }\n  e - satisfies -> r\n", "#ffffff")]
	[Row(SvgLabels + "flowchart LR\n  A -->|hello label| B\n", "#cccccc")]
	[Row(SvgLabels + "stateDiagram-v2\n  A --> B : hello label\n", "#ffffff")]
	[Row(SvgLabels + "block-beta\n  A space B\n  A -- \"hello label\" --> B\n", "#ededed")]
	public void EveryEdgeLabelIsDrawnOnAnOpaqueBox(string source, string fill)
	{
		foreach (var svg in new[] { SvgDocuments.Checked(Opaque.RenderSvg(source)), OpaqueAttributes.RenderSvg(source) })
		{
			var labels = Labels(svg);

			labels.Count.Should().BeGreaterThan(0, svg);
			// A block diagram lays itself out and keeps the look's box. The others are laid out by STM's own engine,
			// whose tag is opaque too: it is filled with the theme's background.
			var box = source.Contains("block-beta", StringComparison.Ordinal) ? "labelBkg" : "labelTag";
			foreach (var label in labels)
			{
				Count(label, "<path class=\"" + box + "\" d=\"M").Should().Be(1, label);
				label.Should().Contain("fill=\"" + (box == "labelBkg" ? fill : "#ffffff") + "\"", label);
				label.IndexOf(box, StringComparison.Ordinal).Should().BeLessThan(label.IndexOf("<text", StringComparison.Ordinal), label);
				label.Should().NotContain("<rect", label);
				label.Should().NotContain("opacity", label);
			}
		}
	}

	[VerifyTest]
	public void ATerminalLabelIsDrawnOnAnOpaqueBox()
	{
		var svg = SvgDocuments.Checked(Opaque.RenderSvg(LookCases.Class));
		var terminals = Regex.Split(svg, "<g class=\"edgeTerminals\"").Skip(1).Select(part => part[..part.IndexOf("</text>", StringComparison.Ordinal)]).ToList();

		terminals.Should().HaveCount(2);
		terminals.All(terminal => terminal.Contains("<path class=\"labelBkg\"", StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', terminals)}");
	}

	[VerifyTest]
	public void AC4RelationsTextIsDrawnOnAnOpaqueBoxAfterEveryLine()
	{
		foreach (var svg in new[] { SvgDocuments.Checked(Opaque.RenderSvg(LookCases.C4)), OpaqueAttributes.RenderSvg(LookCases.C4) })
		{
			var relations = svg[svg.LastIndexOf("</defs>", StringComparison.Ordinal)..].Replace("<text></text>", "", StringComparison.Ordinal);
			var texts = Regex.Split(relations, "<text").Skip(1).ToList();
			var boxes = Regex.Count(relations, C4Box);

			// Four lines: the three relations' labels and one technology.
			texts.Should().HaveCount(4, $"{texts.Count} texts and {boxes} boxes in {relations}");
			boxes.Should().Be(4, $"{texts.Count} texts and {boxes} boxes in {relations}");
			relations.LastIndexOf("stroke-width=\"1\"", StringComparison.Ordinal).Should().BeLessThan(relations.IndexOf("<text", StringComparison.Ordinal), relations);
		}

		Regex.Count(Mermaid.Default.RenderSvg(LookCases.C4), C4Box).Should().Be(0);
	}

	// A box behind a line of C4 text, in the theme's edgeLabelBackground over its background.
	private const string C4Box = "<path d=\"M[^\"]*Z\" fill=\"#ededed\"/><text";

	[VerifyTest]
	public void ABlockDiagramDrawsItsLabelsAfterEveryEdge()
	{
		var svg = SvgDocuments.Checked(Opaque.RenderSvg(LookCases.Block));
		var mermaidJs = Mermaid.Default.RenderSvg(LookCases.Block);

		svg.LastIndexOf("<path d=\"M", StringComparison.Ordinal).Should().BeLessThan(svg.IndexOf("class=\"edgeLabel\"", StringComparison.Ordinal));
		mermaidJs.LastIndexOf("<path d=\"M", StringComparison.Ordinal).Should().BeGreaterThan(mermaidJs.IndexOf("class=\"edgeLabel\"", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void WithTheOptionsOffTheOutputIsTheMermaidJsLooks()
	{
		var mermaid = new Mermaid(new MermaidOptions { Look = "off" }, [Mockup.Module], looks: [new OptionsLook("off", new LookOptions())]);

		foreach (var (_, source) in LookCases.All)
		{
			mermaid.RenderSvg(source).Should().Be(Mockup.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" }));
		}
	}

	private static FlowchartDrawing Root(string source, LookOptions look) => Root(Layout(source, look));

	private static DiagramLayout Layout(string source, LookOptions look)
	{
		var document = Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited) { Look = look };
		var module = Mermaid.CoreModules.First(module => module.DiagramType == document.DiagramType);
		return module.LayoutDocument(document, context);
	}

	private static FlowchartDrawing Root(DiagramLayout layout) =>
		layout switch
		{
			FlowchartLayout flowchart => flowchart.Root,
			StateLayout state => state.Root,
			ClassLayout diagram => diagram.Root,
			ErLayout er => er.Root,
			RequirementLayout requirement => requirement.Root,
			AgentflowLayout agentflow => agentflow.Root,
			UsecaseLayout usecase => usecase.Root,
			BlockLayout block => block.Root,
			var other => throw new InvalidOperationException(other.GetType().Name),
		};

	private sealed record Placed(string Name, ShapeBounds Box, List<ShapePoint> Path);

	// Every edge label and terminal label with its edge's path, and every node box, in the root's space.
	private static (List<Placed> Labels, List<Placed> Nodes) Collect(FlowchartDrawing root)
	{
		var labels = new List<Placed>();
		var nodes = new List<Placed>();
		void Walk(FlowchartDrawing drawing, double dx, double dy)
		{
			foreach (var edge in drawing.Edges)
			{
				var path = FlowchartLabelSeparation.PathPoints(edge.PathData).Select(p => new ShapePoint(p.X + dx, p.Y + dy)).ToList();
				var name = edge.Start + " --> " + edge.End;
				if (edge.Label is { HasText: true } label)
				{
					labels.Add(new Placed(name, Box(edge.LabelX + dx, edge.LabelY + dy, label.Width, label.Height), path));
				}

				foreach (var terminal in edge.Terminals.Where(t => t.Label.HasText))
				{
					labels.Add(new Placed(name + " terminal", Box(terminal.X + dx, terminal.Y + dy, terminal.Label.Width, terminal.Label.Height), path));
				}
			}

			foreach (var node in drawing.Nodes)
			{
				if (node.Subgraph is { } subgraph)
				{
					Walk(subgraph, dx + node.X, dy + node.Y);
				}
				else if (!node.IsDummy && node.Geometry is { Bounds.IsEmpty: false } geometry)
				{
					nodes.Add(new Placed(node.Id, geometry.Bounds.Offset(new ShapePoint(node.X + dx, node.Y + dy)), []));
				}
			}
		}

		Walk(root, 0, 0);
		return (labels, nodes);
	}

	private static ShapeBounds Box(double x, double y, double width, double height) => new(x - (width / 2), y - (height / 2), x + (width / 2), y + (height / 2));

	// The distance from the box to the nearest point of the path, 0 when the path enters it.
	private static double Distance(ShapeBounds box, List<ShapePoint> path)
	{
		var nearest = double.PositiveInfinity;
		for (var i = 1; i < path.Count; i++)
		{
			var (a, b) = (path[i - 1], path[i]);
			for (var t = 0.0; t <= 1; t += 1.0 / 256)
			{
				var (x, y) = (a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t));
				var dx = Math.Max(Math.Max(box.MinX - x, 0), x - box.MaxX);
				var dy = Math.Max(Math.Max(box.MinY - y, 0), y - box.MaxY);
				nearest = Math.Min(nearest, Math.Sqrt((dx * dx) + (dy * dy)));
			}
		}

		return nearest;
	}

	// Each g.edgeLabel up to the end of its text.
	private static List<string> Labels(string svg) =>
		[.. Regex.Split(svg, "<g class=\"edgeLabel(?=[\" ])").Skip(1).Select(part => part[..part.IndexOf("</text>", StringComparison.Ordinal)])];

	private static int Count(string text, string part) => Regex.Count(text, Regex.Escape(part));

	private sealed class OptionsLook(string name, LookOptions options) : IDiagramLook
	{
		public string Name => name;

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options => options;
	}
}
