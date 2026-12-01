using System.Globalization;
using System.Text;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The spikes of <c>docs/layered-layout/design.md</c>, the first entries of the stage files of <c>mise run stages</c>. Each
/// one does one stage from what <see cref="ElkStageCase"/> holds still and is scored by the stage's measure in
/// <see cref="ElkStageComparer"/>. A spike is a measurement, not engine code, and nothing in <c>src</c> uses it. Each
/// name is the row of the design's appendix that gives its shares.
/// </summary>
internal static class ElkStageSpikes
{
	private const double Epsilon = 0.01;

	public static readonly ElkStageEntry[] Entries =
	[
		new("S1", "cycles: depth first, sources first", c => ElkStageComparer.CycleBreaking(c, DepthFirstBackEdges(c, sourcesFirst: true))),
		new("S1", "cycles: depth first, model order", c => ElkStageComparer.CycleBreaking(c, DepthFirstBackEdges(c, sourcesFirst: false))),
		new("S2", "layers: network simplex, a label takes a layer", c => ElkStageComparer.Layering(c, Ranks(c, "network-simplex", labelled: true))),
		new("S2", "layers: network simplex", c => ElkStageComparer.Layering(c, Ranks(c, "network-simplex", labelled: false))),
		new("S2", "layers: longest path", c => ElkStageComparer.Layering(c, Ranks(c, "longest-path", labelled: false))),
		new("S3", "order: barycenter sweeps", c => ElkStageComparer.Ordering(c, Barycenter(c, c.Model))),
		new("S3", "order: model order", c => ElkStageComparer.Ordering(c, [.. c.Layers.Select(l => (IReadOnlyList<string>)[.. l.OrderBy(id => c.Model[id])])])),
		new("S3", "order: barycenter sweeps, edge order first", c => ElkStageComparer.Ordering(c, Barycenter(c, EdgeOrderFirst(c)))),
		new("S4", "ports: (w − 20) / (k + 1) apart", c => ElkStageComparer.Ports(c, PortEnds(c))),
		new("S5", "placement: dagre's Brandes–Köpf, ELK spacing", c => DagrePlacement(c) is { } layout ? ElkStageComparer.Placement(c, layout) : null),
		new("S6", "routing: Z routes between ELK's ends", c => ElkStageComparer.Routing(c, ZRoutes(c))),
		new("S7", "self loops: 2 bends", c => ElkStageComparer.SelfLoops(c, SelfLoops(c))),
		new("S8", "labels: centre of the middle segment", c => ElkStageComparer.Labels(c, MiddleSegmentLabels(c))),
		new("S9", "nested: children's box and padding", c => ElkStageComparer.Clusters(c, ChildrenBoxes(c))),
		new("S0", "components: model order across", c => ElkStageComparer.Components(c, c.Components ?? [])),
	];

	/// <summary>The edges a depth-first search reverses: the edges to a node on the search's stack.</summary>
	private static HashSet<string> DepthFirstBackEdges(ElkStageCase c, bool sourcesFirst)
	{
		var leaves = c.Graph.Leaves;
		var outgoing = leaves.ToDictionary(id => id, _ => new List<ElkInputEdge>(), StringComparer.Ordinal);
		var incoming = leaves.ToDictionary(id => id, _ => 0, StringComparer.Ordinal);
		foreach (var edge in c.Edges)
		{
			outgoing[edge.Source].Add(edge);
			incoming[edge.Target]++;
		}

		var state = new Dictionary<string, int>(StringComparer.Ordinal);
		var reversed = new HashSet<string>(StringComparer.Ordinal);

		void Visit(string v)
		{
			state[v] = 1;
			foreach (var edge in outgoing[v])
			{
				switch (state.GetValueOrDefault(edge.Target))
				{
					case 0:
						Visit(edge.Target);
						break;
					case 1:
						reversed.Add(edge.Id);
						break;
				}
			}

			state[v] = 2;
		}

		var roots = sourcesFirst ? leaves.Where(id => incoming[id] == 0).Concat(leaves.Where(id => incoming[id] > 0)) : leaves;
		foreach (var root in roots)
		{
			if (!state.ContainsKey(root))
			{
				Visit(root);
			}
		}

		return reversed;
	}

	/// <summary>
	/// The dagre port's ranker on the leaves, with ELK's orientation of each edge. With <paramref name="labelled"/>, an
	/// edge with a sized label has a minimum length of 2, so its label takes a layer.
	/// </summary>
	private static List<IReadOnlyList<string>> Ranks(ElkStageCase c, string ranker, bool labelled)
	{
		if (c.Layers.Count < 2)
		{
			return [];
		}

		var labelWidth = c.Edges.ToDictionary(e => e.Id, e => e.LabelWidth, StringComparer.Ordinal);
		var nodes = c.Graph.Leaves.Select(id => new DagreNodeInput(id, null, c.Elk.Boxes[id].Width, c.Elk.Boxes[id].Height)).ToList();
		var edges = c.Oriented.Select(e => new DagreEdgeInput(e.V, e.W, e.Id, MinLen: labelled && labelWidth[e.Id] > 0 ? 2 : 1)).ToList();
		var g = DagreLayout.Run(new DagreInput(new DagreOptions(RankDir: "TB", Ranker: ranker), nodes, edges));
		return [.. c.Graph.Leaves
			.GroupBy(id => Math.Round(g.Node(g.NodeHandle(id)).Y, 2))
			.OrderBy(group => group.Key)
			.Select(group => (IReadOnlyList<string>)[.. group.OrderBy(id => g.Node(g.NodeHandle(id)).X)])];
	}

	/// <summary>
	/// The probe's tie rule of <c>order-tie.txt</c>: siblings take the order of the edges that reach them, so a layer
	/// starts in the order of each node's first incoming edge, then of the nodes.
	/// </summary>
	private static Dictionary<string, int> EdgeOrderFirst(ElkStageCase c)
	{
		var firstIn = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < c.Oriented.Count; i++)
		{
			firstIn.TryAdd(c.Oriented[i].W, i);
		}

		return c.Model.ToDictionary(p => p.Key, p => ((firstIn.TryGetValue(p.Key, out var e) ? e : -1) * 100_000) + p.Value, StringComparer.Ordinal);
	}

	/// <summary>
	/// Layer sweeps with the barycenter heuristic of Sugiyama, Tagawa and Toda (1981): long edges get a dummy node in
	/// each layer they cross, each layer starts in the order of <paramref name="start"/>, and a node without neighbours
	/// in the layer before keeps its place. The order with the fewest crossings wins, the earlier one on a tie.
	/// </summary>
	private static List<IReadOnlyList<string>> Barycenter(ElkStageCase c, IReadOnlyDictionary<string, int> start)
	{
		var order = c.Layers.Select(l => l.OrderBy(id => start[id]).ToList()).ToList();
		var links = new List<(string V, string W)>();
		foreach (var (id, v, w) in c.Oriented)
		{
			var previous = v;
			for (var layer = c.LayerOf[v] + 1; layer < c.LayerOf[w]; layer++)
			{
				var dummy = "\0" + id + "\0" + layer.ToString(CultureInfo.InvariantCulture);
				order[layer].Add(dummy);
				links.Add((previous, dummy));
				previous = dummy;
			}

			links.Add((previous, w));
		}

		var up = links.GroupBy(l => l.W, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Select(l => l.V).ToList(), StringComparer.Ordinal);
		var down = links.GroupBy(l => l.V, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Select(l => l.W).ToList(), StringComparer.Ordinal);

		var best = order.Select(l => l.ToList()).ToList();
		var bestCrossings = Crossings(best, links);
		for (var sweep = 0; sweep < 8 && bestCrossings > 0; sweep++)
		{
			var downward = sweep % 2 == 0;
			var range = downward ? Enumerable.Range(1, order.Count - 1) : Enumerable.Range(0, order.Count - 1).Reverse();
			foreach (var layer in range)
			{
				var fixedLayer = order[downward ? layer - 1 : layer + 1];
				var position = fixedLayer.Select((id, i) => (id, i)).ToDictionary(p => p.id, p => (double)p.i, StringComparer.Ordinal);
				var neighbours = downward ? up : down;
				var current = order[layer];
				var keys = current.Select((id, i) =>
				{
					var adjacent = neighbours.TryGetValue(id, out var list) ? list.Where(position.ContainsKey).ToList() : [];
					return (id, Key: adjacent.Count > 0 ? adjacent.Average(n => position[n]) : i, Index: i);
				}).ToList();
				order[layer] = [.. keys.OrderBy(k => k.Key).ThenBy(k => k.Index).Select(k => k.id)];
			}

			var crossings = Crossings(order, links);
			if (crossings < bestCrossings)
			{
				bestCrossings = crossings;
				best = order.Select(l => l.ToList()).ToList();
			}
		}

		return [.. best.Select(l => (IReadOnlyList<string>)[.. l.Where(id => id[0] != '\0')])];
	}

	private static int Crossings(List<List<string>> order, List<(string V, string W)> links)
	{
		var position = new Dictionary<string, (int Layer, int Index)>(StringComparer.Ordinal);
		for (var layer = 0; layer < order.Count; layer++)
		{
			for (var i = 0; i < order[layer].Count; i++)
			{
				position[order[layer][i]] = (layer, i);
			}
		}

		var crossings = 0;
		foreach (var group in links.GroupBy(l => position[l.V].Layer))
		{
			var list = group.Select(l => (V: position[l.V].Index, W: position[l.W].Index)).ToList();
			for (var i = 0; i < list.Count; i++)
			{
				for (var j = i + 1; j < list.Count; j++)
				{
					if ((list[i].V - list[j].V) * (list[i].W - list[j].W) < 0)
					{
						crossings++;
					}
				}
			}
		}

		return crossings;
	}

	/// <summary>
	/// The rule of the probe's <c>ports.txt</c>: the k ends on the side of a node that faces a later or an earlier layer
	/// are spaced (w - 20) / (k + 1) apart around the side's centre, where w is the side's length, in the order of the
	/// other ends across the layout direction.
	/// </summary>
	private static Dictionary<string, (double Start, double End)> PortEnds(ElkStageCase c)
	{
		double Centre(LayoutBox b) => c.Horizontal ? b.Y + b.Height / 2 : b.X + b.Width / 2;
		double Length(LayoutBox b) => c.Horizontal ? b.Height : b.Width;
		var ends = new List<(string Node, bool Later, string Other, int Edge, bool Start)>();
		foreach (var (index, edge) in c.PortEdges)
		{
			var forward = c.LayerOf[edge.Source] < c.LayerOf[edge.Target];
			ends.Add((edge.Source, forward, edge.Target, index, true));
			ends.Add((edge.Target, !forward, edge.Source, index, false));
		}

		var placed = new Dictionary<(int Edge, bool Start), double>();
		foreach (var side in ends.GroupBy(e => (e.Node, e.Later)))
		{
			var box = c.Elk.Boxes[side.Key.Node];
			var sorted = side.OrderBy(e => Centre(c.Elk.Boxes[e.Other])).ThenBy(e => e.Edge).ToList();
			var gap = (Length(box) - 20) / (sorted.Count + 1);
			for (var i = 0; i < sorted.Count; i++)
			{
				placed[(sorted[i].Edge, sorted[i].Start)] = Centre(box) + ((i - ((sorted.Count - 1) / 2.0)) * gap);
			}
		}

		return c.PortEdges.ToDictionary(p => p.Edge.Id, p => (placed[(p.Index, true)], placed[(p.Index, false)]), StringComparer.Ordinal);
	}

	/// <summary>
	/// The dagre port's placement with nodesep and ranksep 40 and margins 12, the spacing read from the recordings. The
	/// dagre port cannot take given layers, so the spike runs only where it gets ELK's layers and order itself, which
	/// holds the earlier stages still by choosing the cases. Null on the other cases.
	/// </summary>
	private static CandidateLayout? DagrePlacement(ElkStageCase c)
	{
		var path = Path.Combine(c.Corpus, c.Name + ".dagre.txt");
		var options = File.Exists(path) && DagreRecords.Read(path) is [var first, ..] ? first.Input.Options : DagreOnElkInput.FlowchartDefaults;
		var dagre = DagreOnElkInput.Layout(c.Graph, options with { NodeSep = 40, RankSep = 40, MarginX = 12, MarginY = 12 });
		var held = ElkLayoutComparer.Score(c.Graph, c.Elk, dagre);
		return held.SameLayers && held.SameOrder ? dagre : null;
	}

	/// <summary>
	/// A route between ELK's two ends: straight when they line up across the layout direction, and otherwise one jog
	/// of two bends in the middle of the run between them.
	/// </summary>
	private static Dictionary<string, IReadOnlyList<(double X, double Y)>> ZRoutes(ElkStageCase c)
	{
		(double X, double Y) Point(double across, double along) => c.Horizontal ? (along, across) : (across, along);
		var routes = new Dictionary<string, IReadOnlyList<(double X, double Y)>>(StringComparer.Ordinal);
		foreach (var edge in c.Graph.Edges)
		{
			if (edge.Source == edge.Target || !c.Elk.Edges.TryGetValue(edge.Id, out var points) || points.Count < 2)
			{
				continue;
			}

			var (start, end) = (points[0], points[^1]);
			if (Math.Abs(c.Across(start) - c.Across(end)) <= Epsilon)
			{
				routes[edge.Id] = [start, end];
				continue;
			}

			var middle = Math.Abs(c.Along(start) - c.Along(end)) <= Epsilon ? c.Along(start) + 20 : (c.Along(start) + c.Along(end)) / 2;
			routes[edge.Id] = [start, Point(c.Across(start), middle), Point(c.Across(end), middle), end];
		}

		return routes;
	}

	/// <summary>
	/// A loop with two bends on the side of its node that comes before the node across the layout direction, 20 out.
	/// </summary>
	private static Dictionary<string, IReadOnlyList<(double X, double Y)>> SelfLoops(ElkStageCase c)
	{
		var routes = new Dictionary<string, IReadOnlyList<(double X, double Y)>>(StringComparer.Ordinal);
		foreach (var edge in c.Graph.Edges)
		{
			if (edge.Source != edge.Target || !c.Elk.Boxes.TryGetValue(edge.Source, out var b))
			{
				continue;
			}

			var (cx, cy) = (b.X + b.Width / 2, b.Y + b.Height / 2);
			routes[edge.Id] = c.Horizontal
				? [(cx - 5, b.Y), (cx - 5, b.Y - 20), (cx + 5, b.Y - 20), (cx + 5, b.Y)]
				: [(b.X, cy - 5), (b.X - 20, cy - 5), (b.X - 20, cy + 5), (b.X, cy + 5)];
		}

		return routes;
	}

	/// <summary>
	/// Each centre label centred on the middle of the segment of ELK's route that crosses the midpoint between its ends
	/// along the layout direction.
	/// </summary>
	private static Dictionary<string, LayoutBox> MiddleSegmentLabels(ElkStageCase c)
	{
		var labels = new Dictionary<string, LayoutBox>(StringComparer.Ordinal);
		foreach (var edge in c.Graph.Edges)
		{
			if (!c.CentreLabels.ContainsKey(edge.Id))
			{
				continue;
			}

			var points = c.Elk.Edges[edge.Id];
			var middle = (c.Along(points[0]) + c.Along(points[^1])) / 2;
			var (cx, cy) = ((points[0].X + points[^1].X) / 2, (points[0].Y + points[^1].Y) / 2);
			for (var i = 1; i < points.Count; i++)
			{
				var (a, b) = (points[i - 1], points[i]);
				if ((c.Along(a) - middle) * (c.Along(b) - middle) <= 0)
				{
					(cx, cy) = ((a.X + b.X) / 2, (a.Y + b.Y) / 2);
					break;
				}
			}

			labels[edge.Id] = new LayoutBox(cx - edge.LabelWidth / 2, cy - edge.LabelHeight / 2, edge.LabelWidth, edge.LabelHeight);
		}

		return labels;
	}

	/// <summary>Each cluster's box: the box of its children, grown by its <c>elk.padding</c> and to its <c>nodeSize.minimum</c> width.</summary>
	private static Dictionary<string, LayoutBox> ChildrenBoxes(ElkStageCase c)
	{
		var boxes = new Dictionary<string, LayoutBox>(StringComparer.Ordinal);
		var options = c.Record.Input.Options.Where(o => o.OwnerKind == "node" && !o.IsProperty).ToLookup(o => o.Owner, StringComparer.Ordinal);
		foreach (var cluster in c.Graph.Clusters)
		{
			var children = c.Graph.Children[cluster].Where(c.Elk.Boxes.ContainsKey).Select(id => c.Elk.Boxes[id]).ToList();
			if (children.Count == 0)
			{
				continue;
			}

			var (top, left, bottom, right) = (12.0, 12.0, 12.0, 12.0);
			if (options[cluster].FirstOrDefault(o => o.Key == "elk.padding") is { } padding)
			{
				foreach (var part in padding.Value.Trim('[', ']').Split(','))
				{
					var pair = part.Split('=');
					var value = double.Parse(pair[1], CultureInfo.InvariantCulture);
					switch (pair[0].Trim())
					{
						case "top": top = value; break;
						case "left": left = value; break;
						case "bottom": bottom = value; break;
						case "right": right = value; break;
					}
				}
			}

			var x0 = children.Min(b => b.X) - left;
			var y0 = children.Min(b => b.Y) - top;
			var x1 = children.Max(b => b.X + b.Width) + right;
			var y1 = children.Max(b => b.Y + b.Height) + bottom;
			if (options[cluster].FirstOrDefault(o => o.Key == "nodeSize.minimum") is { } minimum)
			{
				var width = double.Parse(minimum.Value.Trim('(', ')').Split(',')[0], CultureInfo.InvariantCulture);
				if (x1 - x0 < width)
				{
					var grow = (width - (x1 - x0)) / 2;
					(x0, x1) = (x0 - grow, x1 + grow);
				}
			}

			boxes[cluster] = new LayoutBox(x0, y0, x1 - x0, y1 - y0);
		}

		return boxes;
	}

	/// <summary>The histograms of the rules the design reads from the recordings, as a section of each file of the stage files of <c>mise run stages</c>.</summary>
	public static string Rules(IEnumerable<ElkStageCase> calls)
	{
		var layerGap = new Histogram();
		var nodeGap = new Histogram();
		var margin = new Histogram();
		var selfLoopBends = new Histogram();
		var edgeBends = new Histogram();
		foreach (var c in calls)
		{
			if (c.Graph.Clusters.Count == 0 && c.Graph.Direction == "DOWN")
			{
				for (var i = 1; i < c.Layers.Count; i++)
				{
					var bottom = c.Layers[i - 1].Max(id => c.Elk.Boxes[id].Y + c.Elk.Boxes[id].Height);
					var top = c.Layers[i].Min(id => c.Elk.Boxes[id].Y);
					layerGap.Add(Number(top - bottom));
				}

				foreach (var layer in c.Layers)
				{
					var sorted = layer.Select(id => c.Elk.Boxes[id]).OrderBy(b => b.X).ToList();
					for (var i = 1; i < sorted.Count; i++)
					{
						nodeGap.Add(Number(sorted[i].X - (sorted[i - 1].X + sorted[i - 1].Width)));
					}
				}

				if (c.Graph.Leaves.Count > 0)
				{
					margin.Add(Number(c.Graph.Leaves.Min(id => c.Elk.Boxes[id].X)) + " " + Number(c.Graph.Leaves.Min(id => c.Elk.Boxes[id].Y)));
				}
			}

			foreach (var edge in c.Graph.Edges)
			{
				if (c.Elk.Edges.TryGetValue(edge.Id, out var points) && points.Count >= 2)
				{
					(edge.Source == edge.Target ? selfLoopBends : edgeBends).Add(ElkLayoutComparer.Bends(points).ToString(CultureInfo.InvariantCulture));
				}
			}
		}

		var text = new StringBuilder();
		text.Append("## Rules read from the recordings\n\n");
		text.Append("The values the spikes' spacing and routing rules come from, counted over every recorded ELK call. Each table\n");
		text.Append("gives the eight most common values.\n");
		foreach (var (title, histogram) in new[]
		{
			("Gap between layers, flat graphs laid out down", layerGap),
			("Gap between neighbours in a layer, flat graphs laid out down", nodeGap),
			("Least x and y of a leaf, flat graphs laid out down", margin),
			("Bends of a self loop", selfLoopBends),
			("Bends of an edge that is not a self loop", edgeBends),
		})
		{
			text.Append(CultureInfo.InvariantCulture, $"\n### {title}\n\n| Value | Count |\n|---|---:|\n");
			foreach (var (value, count) in histogram.Top(8))
			{
				text.Append(CultureInfo.InvariantCulture, $"| {value} | {count} |\n");
			}

			text.Append(CultureInfo.InvariantCulture, $"| **total** | {histogram.Total} |\n");
		}

		return text.ToString();
	}

	private static string Number(double value) => Math.Round(value, 2).ToString("0.##", CultureInfo.InvariantCulture);

	private sealed class Histogram
	{
		private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);

		public void Add(string value) => _counts[value] = _counts.GetValueOrDefault(value) + 1;

		public IEnumerable<(string Value, int Count)> Top(int n) =>
			_counts.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Take(n).Select(p => (p.Key, p.Value));

		public int Total => _counts.Values.Sum();
	}
}
