using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The output side of mermaid's ELK renderer, <see cref="FlowchartElk.Draw"/>. tests/SplashTheMusical.Conformance's
/// <c>ElkDrawingTests</c> draws every flowchart recording through it.
/// </summary>
public class FlowchartElkOutputTests
{
	private static FlowEdge Edge(string start, string end, string label = "", double x = 0, double y = 0, double width = 0, double height = 0) =>
		new() { Id = start + end, Start = start, End = end, Label = label, X = x, Y = y, Width = width, Height = height, HasPosition = true };

	[VerifyTest]
	public void AStepNearTheNodeIsStraightenedByMovingTheRunOntoThePortsRow()
	{
		List<PathPoint> route = [new(0, 0), new(0, 20), new(10, 20), new(10, 100), new(50, 100)];
		var (points, runs) = FlowchartElk.StraightenTerminalJogs(route);
		SequenceAssert.Equal(Coordinates(points), (0, 0), (0, 100), (50, 100));
		runs.Should().HaveCount(1);
		SequenceAssert.Equal(Coordinates([runs[0].OldA, runs[0].OldB, runs[0].NewA, runs[0].NewB]), (10, 20), (10, 100), (0, 20), (0, 100));
		Coordinates(FlowchartElk.ProjectLabelOntoStraightenedRun(new PathPoint(12, 60), runs)!.Value).Should().Be((0, 60));
	}

	[VerifyTest]
	public void AStepFarFromTheNodeOrARunThatReachesTheOtherEndStays()
	{
		List<PathPoint> far = [new(0, 0), new(0, 40), new(10, 40), new(10, 100), new(50, 100)];
		ReferenceEquals(FlowchartElk.StraightenTerminalJogs(far).Points, far).Should().BeTrue();
		List<PathPoint> toTheEnd = [new(0, 0), new(0, 20), new(10, 20), new(10, 100), new(10, 140)];
		ReferenceEquals(FlowchartElk.StraightenTerminalJogs(toTheEnd).Points, toTheEnd).Should().BeTrue();
	}

	[VerifyTest]
	public void StraighteningThatAddsACrossingIsLeftOut()
	{
		var stepped = Edge("A", "B");
		stepped.Points = [new(0, 0), new(0, 20), new(10, 20), new(10, 100), new(50, 100)];
		var other = Edge("C", "D");
		other.Points = [new(-10, 60), new(5, 60)];
		var changed = FlowchartElk.StraightenEdgeTerminals([stepped, other]);
		changed.Should().BeEmpty();
		stepped.Points.Should().HaveCount(5);

		other.Points = [new(-10, 60), new(-5, 60)];
		FlowchartElk.StraightenEdgeTerminals([stepped, other]).Should().HaveCount(1);
		stepped.Points.Should().HaveCount(3);
	}

	[VerifyTest]
	public void AnEndSegmentTooShortForItsMarkerOnTheBorderIsRemoved()
	{
		var bounds = new FlowchartElk.Bounds(0, 70, 40, 40);
		List<PathPoint> points = [new(0, 0), new(0, 50), new(3, 53)];
		SequenceAssert.Equal(Coordinates(FlowchartElk.EnsureEndMarkerSegmentLength(points, bounds, 4)), (0, 0), (3, 53));
		ReferenceEquals(FlowchartElk.EnsureEndMarkerSegmentLength(points, bounds, 0), points).Should().BeTrue();
		var start = new FlowchartElk.Bounds(0, -20, 40, 40);
		List<PathPoint> fromStart = [new(3, -3), new(0, 0), new(0, 50)];
		SequenceAssert.Equal(Coordinates(FlowchartElk.EnsureStartMarkerSegmentLength(fromStart, start, 4)), (3, -3), (0, 50));
	}

	[VerifyTest]
	public void TheLabelsOfOppositeEdgesArePushedApart()
	{
		var ab = Edge("A", "B", "x", 100, 50, 20, 10);
		var ba = Edge("B", "A", "y", 110, 52, 20, 10);
		FlowchartElk.SeparateOppositeEdgeLabels([ab, ba]);
		ab.X.Should().Be(93);
		ba.X.Should().Be(117);

		var high = Edge("C", "D", "x", 100, 50, 20, 10);
		var low = Edge("D", "C", "y", 110, 80, 20, 10);
		FlowchartElk.SeparateOppositeEdgeLabels([high, low]);
		high.X.Should().Be(100);
		low.X.Should().Be(110);
	}

	[VerifyTest]
	public void ATerminalLabelOnTheWrongSideIsMirroredAndFollowsItsEnd()
	{
		var edge = Edge("A", "B");
		edge.Points = [new(0, 0), new(0, 100)];
		edge.TerminalLabelSizes = [("endRight", 8, 8)];
		edge.TerminalLabelCenters = new(StringComparer.Ordinal) { ["endRight"] = new PathPoint(10, 90) };
		FlowchartElk.PutTerminalLabelsOnTheirSide([edge], []);
		Coordinates(edge.TerminalLabelCenters["endRight"]).Should().Be((-10, 90));

		FlowchartElk.FollowMovedEndpoints(edge, new PathPoint(0, 0), new PathPoint(0, 95));
		Coordinates(edge.TerminalLabelCenters["endRight"]).Should().Be((-10, 95));
	}

	[VerifyTest]
	public void ATerminalLabelAcrossAFrameSlidesAlongItsSegment()
	{
		var group = new FlowNode { Id = "G", IsGroup = true, X = 0, Y = 0, Width = 100, Height = 100 };
		var edge = Edge("A", "B");
		edge.Points = [new(20, 80), new(20, 20)];
		edge.TerminalLabelSizes = [("startLeft", 6, 6)];
		edge.TerminalLabelCenters = new(StringComparer.Ordinal) { ["startLeft"] = new PathPoint(25, 50) };
		FlowchartElk.SlideTerminalLabelsOffFrames([edge], [group]);
		var moved = edge.TerminalLabelCenters["startLeft"];
		moved.X.Should().Be(25);
		Math.Abs(moved.Y - 50).Should().BeGreaterThan(3 + 2);
	}

	[VerifyTest]
	public void GroupsArePaintedFirstShallowestFirst()
	{
		FlowNode[] nodes =
		[
			new() { Id = "a" },
			new() { Id = "inner", IsGroup = true, ParentId = "outer" },
			new() { Id = "b", ParentId = "inner" },
			new() { Id = "outer", IsGroup = true },
		];
		SequenceAssert.Equal(FlowchartElk.OrderNodesForPaint(nodes).Select(node => node.Id), "outer", "inner", "a", "b");
	}

	[VerifyTest]
	public void AFlowchartIsDrawnFromAnElkResult()
	{
		const string Source = "flowchart LR\n  A -->|go| B\n";
		var document = (FlowchartDocument)Mermaid.Default.Parse(Source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		double ax = 12, ay = 12, aw = 0, ah = 0, bx = 0;
		var layout = new FlowchartModule().LayoutFromElk(document, context, graph =>
		{
			var (a, b) = (graph.Nodes["A"], graph.Nodes["B"]);
			(aw, ah) = (a.Width!.Value, a.Height!.Value);
			bx = ax + aw + 100;
			var edge = graph.Edges[0];
			var y = ay + (ah / 2);
			var label = edge.Labels[0];
			return new ElkResult(
				new Dictionary<string, ElkResultBox>
				{
					["root"] = new(0, 0, bx + b.Width!.Value + 12, ah + 24),
					["A"] = new(ax, ay, aw, ah),
					["B"] = new(bx, ay, b.Width!.Value, b.Height!.Value),
				},
				new Dictionary<string, ElkResultRoute>
				{
					[edge.Id] = new("root", [new(ax + aw, y), new(bx, y)], [new(ax + aw + 40, y - (label.Height / 2), label.Width, label.Height)]),
				});
		});

		var y = ay + (ah / 2);
		var drawn = layout.Root.Edges.Single();
		drawn.PathData.Should().Be(string.Create(CultureInfo.InvariantCulture, $"M{ax + aw},{y}L{bx - 4},{y}"));
		drawn.LabelX.Should().Be(ax + aw + 40 + (drawn.Label!.Width / 2));
		drawn.LabelY.Should().Be(y);
		var nodeA = layout.Root.Nodes.Single(node => node.Id == "A");
		nodeA.X.Should().Be(ax + (aw / 2));
		nodeA.Y.Should().Be(y);
	}

	private static (double X, double Y) Coordinates(PathPoint point) => (point.X, point.Y);

	private static IEnumerable<(double X, double Y)> Coordinates(IEnumerable<PathPoint> points) => points.Select(Coordinates);
}
