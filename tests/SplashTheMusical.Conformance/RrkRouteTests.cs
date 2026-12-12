using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's routes on every recorded flat ELK call: <see cref="OrthogonalEdgeRouter"/>, with the processors
/// after it, must give every point of every route exactly, with ELK's boxes.
/// </summary>
/// <remarks>
/// <see cref="RrkHeldRoutes"/> holds ELK's state before P5 across the layers, with each label dummy in the layer
/// <c>LabelDummySwitcher</c> moves it to. Along the layers the state is the new engine's:
/// <see cref="LabelAndNodeSizeProcessor"/>, <see cref="InnermostNodeMarginCalculator"/> and
/// <see cref="LayerSizeAndGraphHeightCalculator"/> size the nodes, their margins and the layers, and the test widens the
/// margins for end labels as <c>EndLabelPreprocessor</c> does between the two calculators. Then
/// <see cref="OrthogonalEdgeRouter"/> places the layers and routes the edges, <see cref="LongEdgeJoiner"/> joins the
/// long edges with the anchors of their dummies, the edges are joined at their label dummies without a bend as
/// <c>LabelDummyRemover</c> joins them for orthogonal routing, <see cref="ReversedEdgeRestorer"/> turns the reversed
/// edges back, <see cref="GraphTransformer"/> turns the graph back to its direction, and the export must give every
/// recorded point and every node's place along the layers. Self loops are left out, as <c>SelfLoopRouter</c> routes
/// them. The router draws from the graph's random source as P3 leaves it, as <see cref="RrkTrackTests"/> does, so a call
/// whose tracks follow another random state would be listed under the same issue.
/// </remarks>
public sealed class RrkRouteTests
{
	private const int MaxReported = 20;

	/// <summary>The cases whose routes the new engine does not give, and their issues.</summary>
	private const string ExactFile = "Fixtures/rrk-exact.txt";

	/// <summary>The issue of the calls whose routes follow the random state <c>LayerSweepCrossingMinimizer</c> leaves.</summary>
	private const string RandomIssue = "#721";

	/// <summary>The issue of the calls where <c>EndLabelPreprocessor</c> moves end labels apart, which this test does not hold.</summary>
	private const string EndLabelIssue = "#723";

	/// <summary>The issue of the calls where <c>SelfLoopRouter</c> widens a node's margins, which this test does not hold.</summary>
	private const string SelfLoopIssue = "#724";

	[Test]
	public void EveryPointOfEveryRouteOfEveryFlatCallIsElks()
	{
		var problems = new List<string>();
		var differing = new HashSet<string>(StringComparer.Ordinal);
		var drawing = new HashSet<string>(StringComparer.Ordinal);
		var stats = new Stats();
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!IsFlatWithEdges(call))
				continue;
			stats.Calls++;
			var (found, drew) = Route(call, call.Recorded, stats);
			if (drew)
				drawing.Add(name);
			if (found.Count == 0)
				continue;
			stats.Failed++;
			differing.Add(name);
			problems.Add($"{name} layout {record.Number}: {string.Join("; ", found.Take(3))}");
		}

		var listed = ListedCases(RandomIssue, EndLabelIssue, SelfLoopIssue);
		var unlisted = problems.Where(p => !listed.ContainsKey(p[..p.IndexOf(' ', StringComparison.Ordinal)])).ToList();
		unlisted.AddRange(listed.Keys.Except(differing).Order(StringComparer.Ordinal).Select(c => $"{c} is listed in {ExactFile} under {listed[c]} and has ELK's routes: remove it"));
		unlisted.AddRange(listed.Where(l => l.Value == RandomIssue).Select(l => l.Key).Except(drawing).Order(StringComparer.Ordinal).Select(c => $"{c} is listed in {ExactFile} under {RandomIssue} and draws nothing from the random source"));
		stats.Calls.Should().BeGreaterThan(0);
		stats.Anchors.Should().BeGreaterThan(0);
		unlisted.Should().BeEmpty($"{string.Join('\n', unlisted.Take(MaxReported))}\n{stats.Failed} of {stats.Calls} flat calls differ; {stats}");
		(stats.Failed * 100).Should().BeLessThanOrEqualTo(stats.Calls, $"{stats.Failed} of {stats.Calls} flat calls differ");
	}

	/// <summary>
	/// The flat cases of the bend lines of <c>elk-layers-and-bends.txt</c> under #436 get ELK's routes from the new
	/// engine, but for those whose routes follow the random state of <see cref="RandomIssue"/>. The lines hold the
	/// current engine, so they stay until the new engine draws.
	/// </summary>
	[Test]
	public void TheFlatBendLinesOfIssue436GetElksRoutes()
	{
		var bends = ListedBendCases("#436");
		var random = ListedCases(RandomIssue);
		var problems = new List<string>();
		var checkedCases = new HashSet<string>(StringComparer.Ordinal);
		var stats = new Stats();
		foreach (var (name, record) in RrkCall.Records())
		{
			if (!bends.Contains(name) || random.ContainsKey(name))
				continue;
			var call = new RrkCall(record);
			if (!IsFlatWithEdges(call))
				continue;
			checkedCases.Add(name);
			var (found, _) = Route(call, call.Recorded, stats);
			if (found.Count > 0)
				problems.Add($"{name} layout {record.Number}: {string.Join("; ", found.Take(3))}");
		}

		checkedCases.Count.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}\nof the flat cases {string.Join(", ", checkedCases.Order(StringComparer.Ordinal))}");
	}

	[Test]
	public void APointOffElksIsReported()
	{
		var (name, record) = RrkCall.Records().First(r => r.Name == "state/docs-stateDiagram-001");
		var call = new RrkCall(record);
		var (id, route) = call.Recorded.Edges.First(e => e.Value.Points.Count > 2);
		var points = route.Points.ToList();
		points[1] = new LayeredPoint(points[1].X + 1, points[1].Y);
		var edges = call.Recorded.Edges.ToDictionary(e => e.Key, e => e.Key == id ? route with { Points = points } : e.Value);
		var (found, _) = Route(call, call.Recorded with { Edges = edges }, new Stats());
		var own = route.Points[1];
		found.Should().Contain($"{id} point 1 of {points.Count} is ({own.X}, {own.Y}), not ({points[1].X}, {points[1].Y})", name);
	}

	private static bool IsFlatWithEdges(RrkCall call) =>
		!call.Input.Root.Children.Any(n => n.Children.Count > 0) && call.Fill().IsLayered(0) && call.Input.Edges.Count > 0;

	/// <summary>
	/// Drives the call to <see cref="LayerSweepCrossingMinimizer"/>, routes it and compares it with <paramref name="expected"/>.
	/// Returns the differences and whether the cycle detector drew from two segments or more.
	/// </summary>
	private static (List<string> Problems, bool Drew) Route(RrkCall call, LayeredLayout expected, Stats stats)
	{
		var found = new List<string>();
		var routed = false;
		var drew = false;
		call.Drive(LayoutProcessor.LayerSweepCrossingMinimizer, (_, top) =>
		{
			routed = true;
			drew = Score(call, top, expected, stats, found);
		});
		if (!routed)
			found.Add("no run of ELK Layered");
		return (found, drew);
	}

	/// <summary>The cases of <see cref="ExactFile"/> under the issue lines that end with one of <paramref name="issues"/>, with their issue.</summary>
	private static Dictionary<string, string> ListedCases(params string[] issues)
	{
		var cases = new Dictionary<string, string>(StringComparer.Ordinal);
		string? under = null;
		foreach (var line in File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", ExactFile)))
		{
			if (line.Length == 0 || line[0] == '#')
				continue;
			if (line.Contains(' ', StringComparison.Ordinal))
				under = issues.FirstOrDefault(i => line.StartsWith("bug " + i + " ", StringComparison.Ordinal));
			else if (under is not null)
				cases[line] = under;
		}

		return cases;
	}

	/// <summary>The cases of the <c>bends</c> lines of <c>elk-layers-and-bends.txt</c> under the issue.</summary>
	private static HashSet<string> ListedBendCases(string issue)
	{
		var path = Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-layers-and-bends.txt");
		var cases = new HashSet<string>(StringComparer.Ordinal);
		var under = false;
		foreach (var line in File.ReadLines(path))
		{
			if (line.Length == 0 || line[0] == '#')
				continue;
			var fields = line.Split('\t');
			if (fields.Length == 1)
				under = line.EndsWith(issue, StringComparison.Ordinal);
			else if (under && fields[0] == "bends")
				cases.Add(fields[1]);
		}

		return cases;
	}

	private sealed class Stats
	{
		public int Calls;
		public int Failed;
		public int Routes;
		public int Points;
		public int Anchors;
		public int Nodes;
		public int Switched;

		public override string ToString() =>
			$"{Routes} routes, {Points} points, {Anchors} anchors of long-edge dummies, {Nodes} node places along the layers, {Switched} label dummies moved to their recorded layer";
	}

	/// <summary>
	/// Holds the call at ELK's state before P5, routes it, runs the processors after P5 and compares the export with
	/// <paramref name="expected"/>. Returns whether the cycle detector drew from two segments or more.
	/// </summary>
	private static bool Score(RrkCall call, int top, LayeredLayout expected, Stats stats, List<string> problems)
	{
		var held = RrkHeldRoutes.Hold(call, top, problems);
		if (held is null)
			return false;
		stats.Switched += held.Switched;
		var scratch = call.Scratch;
		var model = held.Model;
		var lists = model.Lists;

		new InnermostNodeMarginCalculator().Process(model, top);
		if (!WidenMarginsForEndLabels(held, problems))
			return false;
		var (offsetY, height) = (model.GraphOffsetY[top], model.GraphHeight[top]);
		LayerSizeAndGraphHeightCalculator.Process(model, top);
		(model.GraphOffsetY[top], model.GraphHeight[top]) = (offsetY, height);

		var router = new OrthogonalEdgeRouter(scratch);
		router.Process(model, top, model.GraphRandom(top));
		var drew = router.RoutingGenerator.CycleDetector.Choices > 0;
		LongEdgeJoiner.Process(model, top);
		JoinAtLabelDummies(model, top);
		new ReversedEdgeRestorer().Process(model, top);
		new GraphTransformer().Process(model, top, GraphTransformerMode.ToInternalLtr);

		var layers = model.Layers(top);
		var layerless = model.LayerlessNodes(top);
		for (var l = 0; l < lists.Count(layers); l++)
		{
			var nodes = model.LayerNodes(lists.Get(layers, l));
			for (var n = 0; n < lists.Count(nodes); n++)
				lists.Add(layerless, lists.Get(nodes, n));
			lists.Clear(nodes);
		}

		for (var n = 0; n < lists.Count(layerless); n++)
			model.SetLayer(lists.Get(layerless, n), -1);
		lists.Clear(layers);
		scratch.Transferrer.ApplyLayout(model, scratch.Graph, top);
		var layout = call.Export();

		foreach (var node in call.Nodes.Skip(1))
		{
			var (recorded, own) = (expected.Nodes[node.Id], layout.Nodes[node.Id]);
			stats.Nodes++;
			var (ownAlong, along) = held.Horizontal ? (own.X, recorded.X) : (own.Y, recorded.Y);
			if (ownAlong != along)
				problems.Add($"node {node.Id} lies at {ownAlong} along the layers, not {along}");
		}

		foreach (var edge in call.Input.Edges)
		{
			if (edge.Source == edge.Target || !expected.Edges.TryGetValue(edge.Id, out var route) || route.Points.Count < 2)
				continue;
			stats.Routes++;
			var points = layout.Edges[edge.Id].Points;
			if (points.Count != route.Points.Count)
			{
				problems.Add($"{edge.Id} has {points.Count} points, not {route.Points.Count}");
				continue;
			}

			for (var i = 0; i < points.Count; i++)
			{
				stats.Points++;
				if (i > 0 && i < points.Count - 1 && SameRun(held, route.Points[i - 1], route.Points[i]) && SameRun(held, route.Points[i + 1], route.Points[i]))
					stats.Anchors++;
				if (points[i].X != route.Points[i].X || points[i].Y != route.Points[i].Y)
				{
					problems.Add($"{edge.Id} point {i} of {points.Count} is ({points[i].X}, {points[i].Y}), not ({route.Points[i].X}, {route.Points[i].Y})");
					break;
				}
			}
		}

		return drew;
	}

	private static bool SameRun(RrkHeldRoutes held, LayeredPoint p, LayeredPoint q) =>
		Math.Abs(held.Across(p) - held.Across(q)) <= 1e-9 * Math.Max(1.0, Math.Abs(held.Across(q)));

	/// <summary>
	/// Widens each node's margins along the layers for its end labels, as <c>EndLabelPreprocessor</c> does: the labels
	/// of each east or west port go in one cell beside the node's margin, stacked across the layers, or side by side
	/// when the layout is vertical, and the margin takes in each cell. Returns false with a problem for an end label at
	/// a north or south port, which mermaid's ports do not have.
	/// </summary>
	private static bool WidenMarginsForEndLabels(RrkHeldRoutes held, List<string> problems)
	{
		var model = held.Model;
		var lists = model.Lists;
		var edgeLabelSpacing = model.Spacing(held.Top, SpacingOption.EdgeLabel);
		var labelLabelSpacing = model.Spacing(held.Top, SpacingOption.LabelLabel);
		for (var l = 0; l < held.LayerCount; l++)
		{
			foreach (var node in RrkHeldRoutes.Items(model, model.LayerNodes(held.LayerAt(l))).ToList())
			{
				var width = model.NodeWidth[node];
				var left = model.NodeMargin[node * 4 + RrkModel.Left];
				var right = model.NodeMargin[node * 4 + RrkModel.Right];
				var rectX = -left;
				var rectWidth = left + width + right;
				var cells = 0;
				foreach (var port in RrkHeldRoutes.Items(model, model.Ports(node)))
				{
					var count = 0;
					var cellWidth = 0.0;
					var connected = RrkHeldRoutes.Items(model, model.Incoming(port)).Concat(RrkHeldRoutes.Items(model, model.Outgoing(port)));
					foreach (var edge in connected)
					{
						foreach (var label in RrkHeldRoutes.Items(model, model.EdgeLabels(edge)))
						{
							var placement = model.LabelPlacement(label);
							if (placement != (model.Source(edge) == port ? EdgeLabelPlacement.Tail : EdgeLabelPlacement.Head))
								continue;
							var labelWidth = model.LabelWidth[label];
							cellWidth = held.Horizontal ? Math.Max(cellWidth, labelWidth) : cellWidth + labelWidth;
							if (!held.Horizontal && count > 0)
								cellWidth += labelLabelSpacing;
							count++;
						}
					}

					if (count == 0)
						continue;
					var side = model.Side(port);
					if (side is not (PortSide.East or PortSide.West))
					{
						problems.Add($"an end label sits at a port on the {side} side");
						return false;
					}

					var cellX = side == PortSide.East ? width + right + edgeLabelSpacing : -left - edgeLabelSpacing - cellWidth;
					var x1 = Math.Min(rectX, cellX);
					var x2 = Math.Max(rectX + rectWidth, cellX + cellWidth);
					rectX = x1;
					rectWidth = x2 - x1;
					cells++;
				}

				if (cells == 0)
					continue;
				model.NodeMargin[node * 4 + RrkModel.Left] = -rectX;
				model.NodeMargin[node * 4 + RrkModel.Right] = rectWidth - -rectX - width;
			}
		}

		return true;
	}

	/// <summary>Joins the edges at each label dummy without a bend and takes the dummy out of its layer, as <c>LabelDummyRemover</c> does for orthogonal routing.</summary>
	private static void JoinAtLabelDummies(RrkModel model, int top)
	{
		var lists = model.Lists;
		var layers = model.Layers(top);
		for (var l = 0; l < lists.Count(layers); l++)
		{
			var nodes = model.LayerNodes(lists.Get(layers, l));
			var i = 0;
			while (i < lists.Count(nodes))
			{
				var node = lists.Get(nodes, i);
				if (model.TypeOf(node) != NodeType.Label)
				{
					i++;
					continue;
				}

				LongEdgeJoiner.JoinAt(model, node, false);
				lists.RemoveAt(nodes, i);
			}
		}
	}
}
