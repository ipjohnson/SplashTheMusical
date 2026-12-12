using SplashTheMusical.Common;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's tracks on every recorded flat ELK call: <see cref="OrthogonalRoutingGenerator"/> must put each
/// edge's vertical segments in ELK's routing slots, and a split segment's horizontal part at ELK's place, with ELK's
/// boxes.
/// </summary>
/// <remarks>
/// The call is laid out by the driver of <see cref="ElkLayered"/> up to <see cref="LayerSweepCrossingMinimizer"/>, which
/// gives ELK's layers, long-edge dummies and port sides and leaves the graph's random source as ELK's P3 does, and the
/// rest of ELK's state before P5 is held from the recording. Self loops leave the graph, as
/// <see cref="SelfLoopPreProcessor"/> takes them out. A recorded route holds the anchor of each
/// long-edge dummy, which <c>LongEdgeJoiner</c> adds because mermaid sets <c>unnecessaryBendpoints</c>, and these are
/// dropped before its bends are compared. Each port's place across the layers is its recorded end, or the bend beside
/// it, and each dummy's ports lie where its edge's recorded route crosses the dummy's layer. A layer's span along the
/// graph comes from its real nodes' recorded boxes, or, for a layer without one, from the dummies' anchors and the
/// centre labels between its neighbours. Each layer holds its nodes, and each node its ports, in the order of their
/// places, which <c>BKNodePlacer</c> keeps, except on a crammed side, which <see cref="LabelAndNodeSizeProcessor"/>
/// places backwards. The router runs from the first layer to the last on one random source, as
/// <c>OrthogonalEdgeRouter</c> does. The x of each layer gap's first routing slot is <c>OrthogonalEdgeRouter</c>'s,
/// which the next row ports, so it is solved from the recording, and every vertical segment of the gap must then lie at
/// ELK's x in every bit. Each bend must lie at ELK's y in every bit, a split segment's horizontal part included.
/// The router draws from the graph's random source as P3 leaves it. ELK's <c>SelfLoopRouter</c>, which may draw from it
/// before P5 on a graph with self loops, is not ported. A call whose tracks follow another random state would be listed
/// under the issue of the crossing minimiser, and none is.
/// </remarks>
public sealed class RrkTrackTests
{
	private const int MaxReported = 20;

	/// <summary>The cases whose tracks the router does not give, and their issue.</summary>
	private const string ExactFile = "Fixtures/rrk-exact.txt";

	/// <summary>The issue under which <see cref="ExactFile"/> lists the calls whose tracks follow the random state P3 leaves.</summary>
	private const string TrackIssue = "#721";

	[Test]
	public void EveryEdgeOfEveryFlatCallRunsInElksTrack()
	{
		var problems = new List<string>();
		var differing = new HashSet<string>(StringComparer.Ordinal);
		var drawing = new HashSet<string>(StringComparer.Ordinal);
		var stats = new Stats();
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (call.Input.Root.Children.Any(n => n.Children.Count > 0))
				continue;
			var graph = call.Fill();
			if (!graph.IsLayered(0) || call.Input.Edges.Count == 0)
				continue;
			stats.Calls++;
			var found = new List<string>();
			var routed = false;
			call.Drive(LayoutProcessor.LayerSweepCrossingMinimizer, (_, top) =>
			{
				routed = true;
				if (Score(call, top, stats, found))
					drawing.Add(name);
			});
			if (!routed)
				found.Add("no run of ELK Layered");
			if (found.Count > 0)
			{
				stats.Failed++;
				differing.Add(name);
				problems.Add($"{name} layout {record.Number}: {string.Join("; ", found.Take(3))}");
			}
		}

		var listed = ListedCases(TrackIssue);
		var unlisted = problems.Where(p => !listed.Contains(p[..p.IndexOf(' ', StringComparison.Ordinal)])).ToList();
		unlisted.AddRange(listed.Except(differing).Order(StringComparer.Ordinal).Select(c => $"{c} is listed in {ExactFile} under {TrackIssue} and runs in ELK's tracks: remove it"));
		unlisted.AddRange(listed.Except(drawing).Order(StringComparer.Ordinal).Select(c => $"{c} is listed in {ExactFile} under {TrackIssue} and draws nothing from the random source"));
		stats.Calls.Should().BeGreaterThan(0);
		stats.Tracks.Should().BeGreaterThan(0);
		stats.Splits.Should().BeGreaterThan(0);
		unlisted.Should().BeEmpty($"{string.Join('\n', unlisted.Take(MaxReported))}\n{stats.Failed} of {stats.Calls} flat calls differ; {stats}");
		(stats.Failed * 100).Should().BeLessThanOrEqualTo(stats.Calls, $"{stats.Failed} of {stats.Calls} flat calls differ");
	}

	/// <summary>The cases of <see cref="ExactFile"/> under the issue line that ends with <paramref name="issue"/>.</summary>
	private static HashSet<string> ListedCases(string issue)
	{
		var cases = new HashSet<string>(StringComparer.Ordinal);
		var under = false;
		foreach (var line in File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", ExactFile)))
		{
			if (line.Length == 0 || line[0] == '#')
				continue;
			if (line.Contains(' ', StringComparison.Ordinal))
				under = line.StartsWith("bug " + issue + " ", StringComparison.Ordinal);
			else if (under)
				cases.Add(line);
		}

		return cases;
	}

	private sealed class Stats
	{
		public int Calls;
		public int Failed;
		public int Gaps;
		public int Tracks;
		public int Splits;
		public int Random;
		public int Crammed;

		public override string ToString() =>
			$"{Gaps} layer gaps with a track, {Tracks} vertical segments, {Splits} split segments, {Random} calls that drew a segment from several, {Crammed} nodes with a crammed side";
	}

	/// <summary>
	/// Holds the call at ELK's state before P5, routes every layer gap and compares the tracks with the recording.
	/// Returns whether the cycle detector drew from two segments or more.
	/// </summary>
	private static bool Score(RrkCall call, int top, Stats stats, List<string> problems)
	{
		var model = call.Scratch.Model;
		var lists = model.Lists;
		var direction = call.Scratch.Model.GraphDirection(top);
		var horizontal = direction is Layout.Rrk.Direction.Right or Layout.Rrk.Direction.Left;
		var mirrored = direction is Layout.Rrk.Direction.Left or Layout.Rrk.Direction.Up;
		var sign = mirrored ? -1.0 : 1.0;
		var padding = top * 4;
		var offAcross = ElkGraphLayoutTransferrer.OffsetY(model, top) + 0.0;
		var offAlong = model.GraphOffsetX[top] + model.GraphPadding[padding + (mirrored ? RrkModel.Right : RrkModel.Left)] + 0.0;
		var rootBox = call.Recorded.Nodes[call.Input.Root.Id];
		var alongSize = horizontal ? rootBox.Width : rootBox.Height;
		model.GraphWidth[top] = Solve(
			w => { model.GraphWidth[top] = w; return model.ActualWidth(top); },
			alongSize,
			alongSize - model.GraphPadding[padding + RrkModel.Left] - model.GraphPadding[padding + RrkModel.Right],
			false);
		var mirror = model.GraphWidth[top] - model.GraphOffsetX[top] - model.GraphOffsetX[top];
		double AlongOut(double x) => (mirrored ? mirror - x : x) + offAlong;
		double Across(LayeredPoint p) => horizontal ? p.Y : p.X;
		double Along(LayeredPoint p) => horizontal ? p.X : p.Y;

		for (var edge = 0; edge < model.EdgeCount; edge++)
		{
			if (model.Source(edge) >= 0 && model.IsSelfLoop(edge))
			{
				model.SetSource(edge, -1);
				model.SetTarget(edge, -1);
			}
		}

		var layers = model.Layers(top);
		var layerCount = lists.Count(layers);
		var layerIndex = new Dictionary<int, int>();
		for (var l = 0; l < layerCount; l++)
			layerIndex[lists.Get(layers, l)] = l;

		// The along span of each layer's real nodes, in the internal direction.
		var low = new double[layerCount];
		var high = new double[layerCount];
		Array.Fill(low, double.NaN);
		Array.Fill(high, double.NaN);
		for (var node = 0; node < model.NodeCount; node++)
		{
			var origin = model.NodeOrigin(node);
			if (origin < 0 || model.Layer(node) < 0)
				continue;
			var box = call.Recorded.Nodes[call.Nodes[origin].Id];
			var (start, end) = horizontal ? (box.X, box.X + box.Width) : (box.Y, box.Y + box.Height);
			var (a, b) = mirrored ? (-end, -start) : (start, end);
			var l = layerIndex[model.Layer(node)];
			low[l] = double.IsNaN(low[l]) ? a : Math.Min(low[l], a);
			high[l] = double.IsNaN(high[l]) ? b : Math.Max(high[l], b);
		}

		// Each original edge's pieces in the internal direction, and its recorded route turned the same way, without
		// the anchors of the long-edge dummies that LongEdgeJoiner adds for unnecessaryBendpoints, which lie on a
		// horizontal run between its neighbours.
		var pieces = new Dictionary<int, List<int>>();
		for (var edge = 0; edge < model.EdgeCount; edge++)
		{
			if (model.Source(edge) < 0 || model.EdgeOrigin(edge) < 0)
				continue;
			var origin = model.EdgeOrigin(edge);
			if (!pieces.TryGetValue(origin, out var list))
				pieces[origin] = list = [];
			list.Add(edge);
		}

		var key = new Dictionary<int, double>();
		var routes = new Dictionary<int, List<LayeredPoint>>();
		var verticalsOf = new Dictionary<int, List<double>>();
		var inLayers = new List<(double From, double To)>();
		var gaps = new List<double>();
		foreach (var (origin, list) in pieces)
		{
			list.Sort((x, y) => LayerOf(x).CompareTo(LayerOf(y)));
			var input = call.Input.Edges[origin];
			if (!call.Recorded.Edges.TryGetValue(input.Id, out var route) || route.Points.Count < 2)
			{
				problems.Add($"{input.Id} has no recorded route");
				return false;
			}

			var all = model.IsReversed(list[0]) ? Enumerable.Reverse(route.Points).ToList() : [.. route.Points];
			var points = new List<LayeredPoint> { all[0] };
			for (var i = 1; i < all.Count - 1; i++)
			{
				if (SameRun(all[i - 1], all[i]) && SameRun(all[i + 1], all[i]))
					inLayers.Add((sign * Along(all[i]), sign * Along(all[i])));
				else
					points.Add(all[i]);
			}

			points.Add(all[^1]);
			routes[origin] = points;
			if (points.Count % 2 != 0)
			{
				problems.Add($"{input.Id} has a route of {points.Count} points without its dummies' anchors");
				return false;
			}

			var verticals = new List<double>();
			for (var i = 1; i + 1 < points.Count - 1; i += 2)
				verticals.Add(sign * Along(points[i]));
			verticalsOf[origin] = verticals;
			gaps.AddRange(verticals);
			if (route.Labels.Count == input.Labels.Length)
			{
				for (var i = 0; i < input.Labels.Length; i++)
				{
					if (input.Labels[i].Placement != LabelPlacement.Center)
						continue;
					var box = route.Labels[i];
					var (from, to) = horizontal ? (box.X, box.X + box.Width) : (box.Y, box.Y + box.Height);
					inLayers.Add(mirrored ? (-to, -from) : (from, to));
				}
			}
		}

		FillLayersWithoutRealNodes();

		// Run r of a route lies at the y of its point 2r, after r vertical segments, and the last run ends at the target.
		foreach (var (origin, list) in pieces)
		{
			var points = routes[origin];
			var verticals = verticalsOf[origin];
			SetPort(model.Source(list[0]), Across(points[points.Count > 2 ? 1 : 0]));
			SetPort(model.Target(list[^1]), Across(points[points.Count > 2 ? ^2 : ^1]));
			for (var p = 0; p + 1 < list.Count; p++)
			{
				var dummy = model.PortNode(model.Target(list[p]));
				var l = layerIndex[model.Layer(dummy)];
				var (from, to) = Span(l);
				var before = verticals.Count(v => v < from);
				if (verticals.Any(v => v >= from && v <= to))
				{
					problems.Add($"{call.Input.Edges[origin].Id} turns where it crosses layer {l}");
					return false;
				}

				// A dummy right before a turn has the y of the turn's first bend, which can differ from the run's start
				// in the last bit, and any other the y where its run starts.
				var nextLayer = l + 1 < layerCount ? Span(l + 1).From : double.PositiveInfinity;
				var y = before < verticals.Count && verticals[before] < nextLayer
					? Across(points[2 * before + 1])
					: Across(points[Math.Min(2 * before, points.Count - 1)]);
				SetPort(model.Target(list[p]), y);
				SetPort(model.Source(list[p + 1]), y);
			}
		}

		// Each layer and each node's ports in the order of their places across the layers.
		for (var l = 0; l < layerCount; l++)
		{
			var nodes = model.LayerNodes(lists.Get(layers, l));
			var ordered = Items(model, nodes).Select((n, i) => (Node: n, Index: i, Key: NodeKey(n))).OrderBy(n => n.Key).ThenBy(n => n.Index).Select(n => n.Node).ToList();
			lists.Clear(nodes);
			foreach (var node in ordered)
			{
				lists.Add(nodes, node);
				model.NodeY[node] = 0;
				var ports = Items(model, model.Ports(node)).ToList();
				var sorted = ports.Where(p => model.Side(p) is not (PortSide.East or PortSide.West))
					.Concat(ports.Where(p => model.Side(p) == PortSide.East).OrderBy(p => model.PortY[p]))
					.Concat(ports.Where(p => model.Side(p) == PortSide.West).OrderByDescending(p => model.PortY[p]))
					.ToList();
				lists.Clear(model.Ports(node));
				foreach (var port in sorted)
					lists.Add(model.Ports(node), port);
			}
		}

		// LabelAndNodeSizeProcessor places a crammed side's ports backwards, so a side it steps backwards on runs
		// against their places in ELK's list.
		var held = Enumerable.Range(0, model.PortCount).Select(p => (model.PortY[p], model.PortAnchorY[p], model.PortX[p], model.PortAnchorX[p])).ToList();
		new LabelAndNodeSizeProcessor().Process(model, top);
		for (var node = 0; node < model.NodeCount; node++)
		{
			if (model.NodeOrigin(node) < 0 || model.Layer(node) < 0)
				continue;
			var ports = Items(model, model.Ports(node)).ToList();
			var east = ports.Where(p => model.Side(p) == PortSide.East).ToList();
			var west = ports.Where(p => model.Side(p) == PortSide.West).ToList();
			var turnEast = east.Count > 1 && model.PortY[east[0]] > model.PortY[east[^1]];
			var turnWest = west.Count > 1 && model.PortY[west[0]] < model.PortY[west[^1]];
			if (!turnEast && !turnWest)
				continue;
			stats.Crammed++;
			var sorted = ports.Where(p => model.Side(p) is not (PortSide.East or PortSide.West))
				.Concat(turnEast ? Enumerable.Reverse(east) : east)
				.Concat(turnWest ? Enumerable.Reverse(west) : west)
				.ToList();
			lists.Clear(model.Ports(node));
			foreach (var port in sorted)
				lists.Add(model.Ports(node), port);
		}

		for (var port = 0; port < model.PortCount; port++)
			(model.PortY[port], model.PortAnchorY[port], model.PortX[port], model.PortAnchorX[port]) = held[port];
		for (var node = 0; node < model.NodeCount; node++)
			model.NodeY[node] = 0;

		var generator = new OrthogonalRoutingGenerator(call.Scratch);
		var spacing = model.Spacing(top, SpacingOption.EdgeEdgeBetweenLayers);
		generator.Configure(spacing);
		var random = model.GraphRandom(top);
		for (var l = -1; l < layerCount; l++)
		{
			var left = l < 0 ? -1 : lists.Get(layers, l);
			var right = l + 1 < layerCount ? lists.Get(layers, l + 1) : -1;
			generator.RouteEdges(model, left, right, random, 0.0);
		}

		var drew = generator.CycleDetector.Choices > 0;
		stats.Random += drew ? 1 : 0;

		// Every vertical segment of a gap at the gap's first slot's x plus its slot, and the split parts at ELK's y.
		var tracks = new List<(int Gap, int Slot, double Recorded, string Edge)>();
		foreach (var (origin, list) in pieces)
		{
			var id = call.Input.Edges[origin].Id;
			var points = routes[origin];
			var own = new List<(int Gap, double X, double Y)>();
			foreach (var piece in list)
			{
				var bends = model.BendPoints(piece);
				for (var b = 0; b < lists.Count(bends); b++)
				{
					var point = lists.Get(bends, b);
					own.Add((LayerOf(piece), model.PointX[point], model.PointY[point]));
				}

				if (lists.Count(bends) == 4)
					stats.Splits++;
			}

			if (own.Count != points.Count - 2)
			{
				problems.Add($"{id} has {own.Count} bends, not {points.Count - 2}");
				continue;
			}

			for (var b = 0; b < own.Count; b++)
			{
				var recorded = points[b + 1];
				if (own[b].Y + offAcross != Across(recorded))
					problems.Add($"{id} bends at {own[b].Y + offAcross} across, not {Across(recorded)}");
				if (b % 2 == 0)
					tracks.Add((own[b].Gap, (int)Math.Round(own[b].X / spacing), Along(recorded), id));
			}
		}

		foreach (var gap in tracks.GroupBy(t => t.Gap))
		{
			stats.Gaps++;
			var first = gap.First();
			var solved = Solve(s => AlongOut(s + first.Slot * spacing), first.Recorded, mirrored ? mirror - (first.Recorded - offAlong) - first.Slot * spacing : first.Recorded - offAlong - first.Slot * spacing, mirrored);
			var fits = false;
			for (var step = 0; step < 33 && !fits && !double.IsNaN(solved); step++)
			{
				var startPos = Nudge(solved, step);
				fits = gap.All(t => AlongOut(startPos + t.Slot * spacing) == t.Recorded);
			}

			stats.Tracks += gap.Count();
			if (!fits)
			{
				var slots = string.Join(", ", gap.Select(t => $"{t.Edge} in slot {t.Slot} at {t.Recorded}"));
				problems.Add($"the gap after layer {gap.Key} has no first slot that gives {slots}");
			}
		}

		return drew;

		// ELK's export can give an end and the bend beside it on one run ends a unit in the last place apart.
		bool SameRun(LayeredPoint p, LayeredPoint q) => Math.Abs(Across(p) - Across(q)) <= 1e-9 * Math.Max(1.0, Math.Abs(Across(q)));

		int LayerOf(int piece) => layerIndex[model.Layer(model.PortNode(model.Source(piece)))];

		void SetPort(int port, double across)
		{
			model.PortAnchorY[port] = 0;
			model.PortY[port] = RrkCall.Solve(y => 0.0 + 0.0 + y + 0.0 + offAcross, across, across - offAcross);
			key[port] = model.PortY[port];
		}

		// A layer's along span, or for a layer without a real node the space between its neighbours that have one.
		(double From, double To) Span(int l)
		{
			if (!double.IsNaN(low[l]))
				return (low[l], high[l]);
			var from = double.NegativeInfinity;
			for (var i = l - 1; i >= 0 && double.IsNegativeInfinity(from); i--)
				from = double.IsNaN(high[i]) ? from : high[i];
			var to = double.PositiveInfinity;
			for (var i = l + 1; i < layerCount && double.IsPositiveInfinity(to); i++)
				to = double.IsNaN(low[i]) ? to : low[i];
			return (from, to);
		}

		// The span of each run of layers without a real node, from the dummies' anchors and the centre labels between
		// its neighbours, where they fall into as many groups between the vertical segments as the run has layers.
		void FillLayersWithoutRealNodes()
		{
			var l = 0;
			while (l < layerCount)
			{
				if (!double.IsNaN(low[l]))
				{
					l++;
					continue;
				}

				var first = l;
				while (l < layerCount && double.IsNaN(low[l]))
					l++;
				var from = first > 0 ? high[first - 1] : double.NegativeInfinity;
				var to = l < layerCount ? low[l] : double.PositiveInfinity;
				var groups = new List<(double From, double To)>();
				foreach (var item in inLayers.Where(i => i.From > from && i.To < to).OrderBy(i => i.From))
				{
					if (groups.Count > 0 && !gaps.Any(g => g > groups[^1].To && g < item.From))
						groups[^1] = (groups[^1].From, Math.Max(groups[^1].To, item.To));
					else
						groups.Add(item);
				}

				if (groups.Count != l - first)
					continue;
				for (var i = 0; i < groups.Count; i++)
					(low[first + i], high[first + i]) = groups[i];
			}
		}

		double NodeKey(int node)
		{
			var origin = model.NodeOrigin(node);
			if (origin >= 0)
			{
				var box = call.Recorded.Nodes[call.Nodes[origin].Id];
				return horizontal ? box.Y : box.X;
			}

			foreach (var port in Items(model, model.Ports(node)))
			{
				if (key.TryGetValue(port, out var y))
					return y + offAcross;
			}

			return double.NaN;
		}
	}

	/// <summary>
	/// The double near <paramref name="guess"/> for which <paramref name="f"/>, rising or falling, gives
	/// <paramref name="target"/>, found a step of one unit in the last place at a time, or NaN when there is none.
	/// </summary>
	private static double Solve(Func<double, double> f, double target, double guess, bool decreasing)
	{
		var x = guess;
		for (var step = 0; step < 64; step++)
		{
			var y = f(x);
			if (y == target)
				return x;
			x = (y < target) != decreasing ? Math.BitIncrement(x) : Math.BitDecrement(x);
		}

		return double.NaN;
	}

	/// <summary>The value <paramref name="step"/> places from <paramref name="value"/> in the order 0, 1, -1, 2, -2 and so on, in units in the last place.</summary>
	private static double Nudge(double value, int step)
	{
		var x = value;
		var count = (step + 1) / 2;
		for (var i = 0; i < count; i++)
			x = step % 2 == 1 ? Math.BitIncrement(x) : Math.BitDecrement(x);
		return x;
	}

	private static IEnumerable<int> Items(RrkModel model, int list)
	{
		for (var i = 0; i < model.Lists.Count(list); i++)
			yield return model.Lists.Get(list, i);
	}
}
