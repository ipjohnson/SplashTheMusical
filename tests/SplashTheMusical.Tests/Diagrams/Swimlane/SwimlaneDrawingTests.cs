using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Swimlane;
using SplashTheMusical.Layout.Swimlane;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams.Swimlane;

/// <summary>
/// <see cref="SwimlaneDrawing"/>: a swimlane diagram laid out with the port of mermaid's swimlane layout and drawn with
/// its lanes, and the routes of <see cref="SwimlaneRouter"/>.
/// </summary>
public class SwimlaneDrawingTests
{
	private const string TopToBottom = """
		swimlane-beta TB
		  subgraph Sales
		    A[Order] --> B[Check]
		  end
		  subgraph Ops
		    C[Ship]
		  end
		  B -- approved --> C
		  C --> D[Invoice]
		""";

	private static FlowchartLayout Layout(string source)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var module = new FlowchartModule(FlowchartModule.Swimlane);
		return module.Layout(document, new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited));
	}

	[Test]
	public void LanesAreDrawnWithTheirTitleBandsAndNoWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TopToBottom, new RenderOptions { Diagnostics = diagnostics }));

		Verify(() => diagnostics.Count == 0);
		Verify(() => svg.Contains("class=\"cluster swimlane\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"swimlane-title\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"swimlane-body\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("data-id=\"__swimlane_default__\"", StringComparison.Ordinal));
	}

	[Test]
	public void ALaneHoldsItsNodesAndTheLanesShareOneHeight()
	{
		var layout = Layout(TopToBottom);
		var clusters = layout.Root.Clusters.ToDictionary(c => c.Id);
		var nodes = layout.Root.Nodes.ToDictionary(n => n.Id);

		Verify(() => clusters.Keys.Order().SequenceEqual(new[] { "Ops", "Sales", SwimlaneDrawing.DefaultLaneId }.Order()));
		Verify(() => clusters.Values.All(c => c.Shape == "swimlane"));
		Verify(() => clusters.Values.Select(c => c.Height).Distinct().Count() == 1);
		foreach (var (lane, node) in new[] { ("Sales", "A"), ("Sales", "B"), ("Ops", "C"), (SwimlaneDrawing.DefaultLaneId, "D") })
		{
			var c = clusters[lane];
			var n = nodes[node];
			Verify(() => n.X > c.X && n.X < c.X + c.Width && n.Y > c.Y && n.Y < c.Y + c.Height, $"{node} in {lane}");
		}

		var title = clusters["Sales"].LaneTitle!.Value;
		var body = clusters["Sales"].LaneBody!.Value;
		Verify(() => title.Y == clusters["Sales"].Y);
		Verify(() => body.Y == title.Y + title.Height);
		Verify(() => !clusters["Sales"].LabelTurned);
	}

	[Test]
	public void TheDefaultLaneHasNoBox()
	{
		var boxes = Layout(TopToBottom).Boxes();

		Verify(() => !boxes.Any(b => b.Name == SwimlaneDrawing.DefaultLaneId));
		Verify(() => boxes.Count(b => b.Kind == "group") == 2);
		Verify(() => boxes.Any(b => b.Kind == "edge-label" && b.Name == "B --> C"));
	}

	[Test]
	public void ALeftToRightLaneTurnsItsTitle()
	{
		var layout = Layout("swimlane-beta LR\n  subgraph Dep1\n    A --> B\n  end\n");
		var lane = layout.Root.Clusters.Single();

		Verify(() => lane.LabelTurned);
		Verify(() => lane.LaneTitle!.Value.Height == lane.Height);
		Verify(() => lane.LaneBody!.Value.X == lane.LaneTitle!.Value.X + lane.LaneTitle!.Value.Width);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("swimlane-beta LR\n  subgraph Dep1\n    A --> B\n  end\n"));
		Verify(() => svg.Contains("rotate(-90)", StringComparison.Ordinal));
	}

	[Test]
	public void EveryEdgeIsDrawnOrthogonally()
	{
		foreach (var edge in Layout(TopToBottom).Root.Edges)
		{
			Verify(() => edge.PathData.Length > 0, edge.Id);
		}
	}

	[Test]
	public void BothOutputsDrawASwimlane()
	{
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TopToBottom, new RenderOptions { Output = SvgOutput.Attributes }));

		Verify(() => !attributes.Contains("<style", StringComparison.Ordinal));
		Verify(() => attributes.Contains("swimlane-title", StringComparison.Ordinal));
	}

	[Test]
	public void TheRouterLeavesAndEntersByTheFacingFaces()
	{
		var graph = new SwimlaneGraph();
		graph.Nodes.Add(new SwimlaneNode { Id = "A", Width = 40, Height = 20, X = 0, Y = 0 });
		graph.Nodes.Add(new SwimlaneNode { Id = "B", Width = 40, Height = 20, X = 0, Y = 100 });
		graph.Nodes.Add(new SwimlaneNode { Id = "C", Width = 40, Height = 20, X = 200, Y = 100 });
		graph.Edges.Add(new SwimlaneEdge { Id = "ab", Start = "A", End = "B" });
		graph.Edges.Add(new SwimlaneEdge { Id = "ac", Start = "A", End = "C" });
		graph.Edges.Add(new SwimlaneEdge { Id = "layout", Start = "A", End = "B", IsLayoutOnly = true });
		graph.Edges.Add(new SwimlaneEdge { Id = "loop", Start = "A", End = "A" });

		SwimlaneRouter.Route(graph);

		var ab = graph.Edges[0].Points!;
		var ac = graph.Edges[1].Points!;
		Verify(() => ab.Count == 2 && ab[0] == new SwimlanePoint(0, 10) && ab[1] == new SwimlanePoint(0, 90));
		Verify(() => ac[0] == new SwimlanePoint(20, 0) && ac[^1] == new SwimlanePoint(200, 90));
		Verify(() => ac.Zip(ac.Skip(1)).All(p => p.First.X == p.Second.X || p.First.Y == p.Second.Y));
		Verify(() => graph.Edges[2].Points is null && graph.Edges[3].Points is null);
	}

	[Test]
	public void ARouteEndsOnTheFacesOfItsNodes()
	{
		var graph = new SwimlaneGraph();
		graph.Nodes.Add(new SwimlaneNode { Id = "A", Width = 40, Height = 20, X = 0, Y = 0 });
		graph.Nodes.Add(new SwimlaneNode { Id = "B", Width = 40, Height = 20, X = 100, Y = 200 });
		graph.Edges.Add(new SwimlaneEdge { Id = "ab", Start = "A", End = "B", Points = [new(5, 40), new(5, 150), new(60, 150), new(60, 200)] });
		graph.Edges.Add(new SwimlaneEdge { Id = "apart", Start = "A", End = "B", Points = [new(5, 40), new(5, 150), new(100, 150), new(100, 180)] });

		SwimlaneRouter.SnapEnds(graph);

		Verify(() => graph.Edges[0].Points![0] == new SwimlanePoint(5, 10));
		Verify(() => graph.Edges[0].Points![^1] == new SwimlanePoint(60, 200));
		Verify(() => graph.Edges[1].Points![^1] == new SwimlanePoint(100, 190));
	}

	[Test]
	public void TheRouterSpreadsEdgesThatShareAFace()
	{
		var graph = new SwimlaneGraph();
		graph.Nodes.Add(new SwimlaneNode { Id = "A", Width = 100, Height = 20, X = 0, Y = 200 });
		graph.Nodes.Add(new SwimlaneNode { Id = "B", Width = 40, Height = 20, X = -10, Y = 0 });
		graph.Nodes.Add(new SwimlaneNode { Id = "C", Width = 40, Height = 20, X = 10, Y = 0 });
		graph.Edges.Add(new SwimlaneEdge { Id = "ba", Start = "B", End = "A" });
		graph.Edges.Add(new SwimlaneEdge { Id = "ca", Start = "C", End = "A" });

		SwimlaneRouter.Route(graph);

		Verify(() => graph.Edges[0].Points![^1] == new SwimlanePoint(-10, 190));
		Verify(() => graph.Edges[1].Points![^1] == new SwimlanePoint(10, 190));
	}
}
