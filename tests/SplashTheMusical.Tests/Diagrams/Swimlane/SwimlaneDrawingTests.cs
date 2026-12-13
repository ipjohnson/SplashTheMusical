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

	[VerifyTest]
	public void LanesAreDrawnWithTheirTitleBandsAndNoWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TopToBottom, new RenderOptions { Diagnostics = diagnostics }));

		diagnostics.Should().BeEmpty();
		svg.Should().Contain("class=\"cluster swimlane\"");
		svg.Should().Contain("class=\"swimlane-title\"");
		svg.Should().Contain("class=\"swimlane-body\"");
		svg.Should().Contain("data-id=\"__swimlane_default__\"");
	}

	[VerifyTest]
	public void ALaneHoldsItsNodesAndTheLanesShareOneHeight()
	{
		var layout = Layout(TopToBottom);
		var clusters = layout.Root.Clusters.ToDictionary(c => c.Id);
		var nodes = layout.Root.Nodes.ToDictionary(n => n.Id);

		clusters.Keys.Order().ToList().Should().Equal(new[] { "Ops", "Sales", SwimlaneDrawing.DefaultLaneId }.Order());
		clusters.Values.All(c => c.Shape == "swimlane").Should().BeTrue();
		clusters.Values.Select(c => c.Height).Distinct().Count().Should().Be(1);
		foreach (var (lane, node) in new[] { ("Sales", "A"), ("Sales", "B"), ("Ops", "C"), (SwimlaneDrawing.DefaultLaneId, "D") })
		{
			var c = clusters[lane];
			var n = nodes[node];
			n.X.Should().BeGreaterThan(c.X, $"{node} in {lane}");
			n.X.Should().BeLessThan(c.X + c.Width, $"{node} in {lane}");
			n.Y.Should().BeGreaterThan(c.Y, $"{node} in {lane}");
			n.Y.Should().BeLessThan(c.Y + c.Height, $"{node} in {lane}");
		}

		var title = clusters["Sales"].LaneTitle!.Value;
		var body = clusters["Sales"].LaneBody!.Value;
		title.Y.Should().Be(clusters["Sales"].Y);
		body.Y.Should().Be(title.Y + title.Height);
		clusters["Sales"].LabelTurned.Should().BeFalse();
	}

	[VerifyTest]
	[Row("swimlane-beta LR\nsubgraph lane1[A]\na\nend\nsubgraph lane2[B]\na\nend", "lane1")]
	[Row("swimlane-beta LR\nsubgraph lane1[A]\nsubgraph inner\na\nend\nend\nsubgraph lane2[B]\na\nend", "inner,lane1")]
	[Row("swimlane-beta LR\nsubgraph lane1[A]\na\nend\nsubgraph lane2[B]\na\nb\nend", "lane1,lane2")]
	[Row("swimlane-beta LR\nsubgraph lane1[A]\na\nend\nsubgraph lane2[B]\na\nend\na --> lane2", "lane1,lane2")]
	[Row("swimlane-beta LR\nsubgraph lane2[B]\nend\nsubgraph lane1[A]\na\nend", "lane1,lane2")]
	public void ALaneLeftEmptyByANodeAnotherLaneKeepsIsNotDrawn(string source, string clusters)
	{
		var layout = Layout(source);

		string.Join(",", layout.Root.Clusters.Select(c => c.Id).Order(StringComparer.Ordinal)).Should().Be(clusters);
		layout.Root.Nodes.Select(n => n.Id).Should().Contain("a");
	}

	[VerifyTest]
	public void TheDefaultLaneHasNoBox()
	{
		var boxes = Layout(TopToBottom).Boxes();

		boxes.Any(b => b.Name == SwimlaneDrawing.DefaultLaneId).Should().BeFalse();
		boxes.Count(b => b.Kind == "group").Should().Be(2);
		boxes.Any(b => b.Kind == "edge-label" && b.Name == "B --> C").Should().BeTrue();
	}

	[VerifyTest]
	public void ALeftToRightLaneTurnsItsTitle()
	{
		var layout = Layout("swimlane-beta LR\n  subgraph Dep1\n    A --> B\n  end\n");
		var lane = layout.Root.Clusters.Single();

		lane.LabelTurned.Should().BeTrue();
		lane.LaneTitle!.Value.Height.Should().Be(lane.Height);
		lane.LaneBody!.Value.X.Should().Be(lane.LaneTitle!.Value.X + lane.LaneTitle!.Value.Width);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("swimlane-beta LR\n  subgraph Dep1\n    A --> B\n  end\n"));
		svg.Should().Contain("rotate(-90)");
	}

	[VerifyTest]
	public void EveryEdgeIsDrawnOrthogonally()
	{
		foreach (var edge in Layout(TopToBottom).Root.Edges)
		{
			edge.PathData.Length.Should().BeGreaterThan(0, edge.Id);
		}
	}

	[VerifyTest]
	public void BothOutputsDrawASwimlane()
	{
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TopToBottom, new RenderOptions { Output = SvgOutput.Attributes }));

		attributes.Should().NotContain("<style");
		attributes.Should().Contain("swimlane-title");
	}

	[VerifyTest]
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

		SwimlaneRouter.RouteEdgesOrthogonal(graph, "TB");

		VerifyEquivalent(graph.Edges.Select(e => e.Id).ToList(), new List<string> { "ab", "ac", "loop" });
		var ab = NotNull(graph.Edges[0].Points);
		var ac = NotNull(graph.Edges[1].Points);
		ab[0].Should().Be(new SwimlanePoint(0, 10));
		ab[^1].Should().Be(new SwimlanePoint(0, 90));
		ab.Select(p => p.X).Distinct().Should().HaveCount(1);
		ac[0].Should().Be(new SwimlanePoint(20, 0));
		ac[^1].Should().Be(new SwimlanePoint(200, 90));
		ac.Zip(ac.Skip(1)).All(p => p.First.X == p.Second.X || p.First.Y == p.Second.Y).Should().BeTrue();
		graph.Edges[2].Points.Should().BeNull();
	}

	[VerifyTest]
	public void EndpointClipMovesAnEndInsideItsNodeOntoTheFace()
	{
		var graph = new SwimlaneGraph();
		graph.Nodes.Add(new SwimlaneNode { Id = "A", Width = 40, Height = 20, X = 0, Y = 0 });
		graph.Nodes.Add(new SwimlaneNode { Id = "B", Width = 40, Height = 20, X = 100, Y = 200 });
		graph.Edges.Add(new SwimlaneEdge { Id = "ab", Start = "A", End = "B", Points = [new(5, 0), new(5, 150), new(100, 150), new(100, 200)] });

		SwimlaneEndpointClip.ClipEdgeEndpointsToNodeBoundaries(graph.Edges, new SwimlaneNodeMap(graph.Nodes));

		var points = NotNull(graph.Edges[0].Points);
		points[0].Should().Be(new SwimlanePoint(5, 10));
		points[^1].Should().Be(new SwimlanePoint(100, 190));
	}

	[VerifyTest]
	public void TheRouterSpreadsEdgesThatShareAFace()
	{
		var graph = new SwimlaneGraph();
		graph.Nodes.Add(new SwimlaneNode { Id = "A", Width = 100, Height = 20, X = 0, Y = 200 });
		graph.Nodes.Add(new SwimlaneNode { Id = "B", Width = 40, Height = 20, X = -10, Y = 0 });
		graph.Nodes.Add(new SwimlaneNode { Id = "C", Width = 40, Height = 20, X = 10, Y = 0 });
		graph.Edges.Add(new SwimlaneEdge { Id = "ba", Start = "B", End = "A" });
		graph.Edges.Add(new SwimlaneEdge { Id = "ca", Start = "C", End = "A" });

		SwimlaneRouter.RouteEdgesOrthogonal(graph, "TB");

		NotNull(graph.Edges[0].Points)[^1].Should().Be(new SwimlanePoint(-10, 190));
		NotNull(graph.Edges[1].Points)[^1].Should().Be(new SwimlanePoint(10, 190));
	}
}
