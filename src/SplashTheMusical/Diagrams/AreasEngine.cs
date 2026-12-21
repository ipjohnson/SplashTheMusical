namespace SplashTheMusical.Diagrams;

/// <summary>
/// Spike for the collapse prototype: what an <see cref="AreasEngine"/> keeps of each level between two layouts of one
/// source, so a level whose items change size pushes its other items instead of being laid out again.
/// </summary>
internal sealed class AreasState
{
	public Dictionary<string, AreaLevel> Levels { get; } = new(StringComparer.Ordinal);

	/// <summary>Spike: the last layout's phases in milliseconds and the router's work, for the prototype's timing.</summary>
	public Dictionary<string, double> Timing { get; } = new(StringComparer.Ordinal);
}

/// <summary>One level: the members of one group, or the top of the diagram, as dread placed them and as pushed since.</summary>
internal sealed class AreaLevel
{
	public Dictionary<string, AreaItem> Items { get; } = new(StringComparer.Ordinal);

	/// <summary>Dread's route between two items, by their ids, in the coordinates of the items' base places.</summary>
	public Dictionary<(string, string), List<LayoutPoint>> Routes { get; } = [];

	/// <summary>Dread's route of each edge of the level by its key, in the coordinates of the items' base places.</summary>
	public Dictionary<string, List<LayoutPoint>> Keyed { get; } = new(StringComparer.Ordinal);

	/// <summary>Dread's place of each label of an edge between two items, by the edge's id and the label's index.</summary>
	public Dictionary<(string, int), LayoutPoint> Labels { get; } = [];
}

/// <summary>How an <see cref="AreasEngine"/> draws an edge between two areas.</summary>
internal enum AreaPorts
{
	/// <summary>Along the frame's border from the node to where the route between the boxes leaves it.</summary>
	Rough,

	/// <summary>One port on each frame per pair of areas, one trunk between them, and dread's leg inside each area.</summary>
	Bundled,

	/// <summary>One port and one line per pair of items one level inside the two areas, and dread's leg inside.</summary>
	PerLine,

	/// <summary>Lines into the same area or node, at the level that holds both ends, share one trunk as they near it.</summary>
	Trunks,
}

internal sealed class AreaItem
{
	public double BaseX { get; set; }

	public double BaseY { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public double Right => X + Width;

	public double Bottom => Y + Height;
}

/// <summary>
/// Spike for the collapse prototype: lays a graph out by areas. Each group's direct members, nodes and the boxes of the
/// groups it holds, are laid out alone with dread, the innermost group first, and a group is a box of that layout's size
/// one level up. A level laid out before keeps its places, and an item that changed size pushes the items to its right
/// and those below it, so opening a group grows it in place. An edge between two levels follows dread's route between
/// the two boxes that hold its ends, and runs from each end to its box's border along the border.
/// </summary>
internal sealed class AreasEngine(AreasState state, Func<Dictionary<string, int>, DreadVariant> variant, double spacing, AreaPorts ports = AreaPorts.Rough) : ILayoutEngine
{
	private const string Top = "";
	private const double Eps = 0.5;

	public string Name => GraphLayoutChoice.Dread;

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		var watch = System.Diagnostics.Stopwatch.StartNew();
		state.Timing.Clear();
		var run = new Run(graph, state, variant, spacing, ports);
		run.Prepare();
		run.Lay(Top);
		var (width, height) = run.Extent(Top);
		run.Place(Top, 0, 0);
		state.Timing["lay"] = watch.Elapsed.TotalMilliseconds;
		watch.Restart();
		if (ports == AreaPorts.Rough)
		{
			run.Route();
		}
		else
		{
			GridRouter.Popped = 0;
			run.RouteAll(ports is AreaPorts.Bundled or AreaPorts.Trunks, ports == AreaPorts.Trunks);
			state.Timing["popped"] = GridRouter.Popped;
		}

		state.Timing["route"] = watch.Elapsed.TotalMilliseconds;

		graph.Width = width;
		graph.Height = height;
	}

	private sealed class Run(LayoutGraph graph, AreasState state, Func<Dictionary<string, int>, DreadVariant> variant, double spacing, AreaPorts ports)
	{
		private readonly Dictionary<string, List<string>> _members = Members(graph);
		private readonly Dictionary<string, int> _nodeIndex = Index(graph);
		private readonly Dictionary<string, int> _groupIndex = GroupIndex(graph);
		private readonly Dictionary<string, (double X, double Y)> _origin = new(StringComparer.Ordinal);
		private readonly Dictionary<int, EdgePlan> _plans = [];
		private readonly Dictionary<string, List<(string From, string To)>> _legs = new(StringComparer.Ordinal);

		/// <summary>
		/// The way of one edge between areas: the level of the lowest group that holds both ends, the items there, the key
		/// of the line it shares with others, and the groups it leaves and enters, the innermost first.
		/// </summary>
		private sealed record EdgePlan(string Level, string A, string B, string Line, List<string> Out, List<string> In);

		private const string Stub = "\u00bb";

		/// <summary>Adds a port stub to each group an edge leaves or enters, and the leg from the edge's end to it.</summary>
		public void Prepare()
		{
			if (ports == AreaPorts.Rough)
			{
				return;
			}

			for (var e = 0; e < graph.Edges.Count; e++)
			{
				var edge = graph.Edges[e];
				if (edge.Source < 0 || edge.Target < 0 || Common(edge.Source, edge.Target) is not { } common)
				{
					continue;
				}

				var (level, a, b) = common;
				var s = graph.Nodes[edge.Source];
				var t = graph.Nodes[edge.Target];
				var outLevels = Chain(edge.Source, a);
				var inLevels = Chain(edge.Target, b);
				var a1 = outLevels.Count > 0 ? ItemAt(a, edge.Source)! : a;
				var b1 = inLevels.Count > 0 ? ItemAt(b, edge.Target)! : b;
				var line = ports == AreaPorts.Bundled ? $"{a}>{b}" : $"{a1}>{b1}";
				if (a == s.Id && b == t.Id)
				{
					line = $"edge:{edge.Id}";
				}

				_plans[e] = new EdgePlan(level, a, b, line, outLevels, inLevels);
			}
		}

		private void AddStub(string level, string stub, string from, string to)
		{
			if (!_members[level].Contains(stub))
			{
				_members[level].Add(stub);
			}

			if (!_legs.TryGetValue(level, out var legs))
			{
				_legs[level] = legs = [];
			}

			if (!legs.Contains((from, to)))
			{
				legs.Add((from, to));
			}
		}

		/// <summary>The groups that hold node <paramref name="v"/> up to and with <paramref name="item"/>, innermost first, or none when <paramref name="item"/> is the node.</summary>
		private List<string> Chain(int v, string item)
		{
			var chain = new List<string>();
			if (graph.Nodes[v].Id == item)
			{
				return chain;
			}

			for (var g = graph.Nodes[v].Group; g >= 0; g = graph.Groups[g].Group)
			{
				chain.Add(graph.Groups[g].Id);
				if (graph.Groups[g].Id == item)
				{
					break;
				}
			}

			return chain;
		}

		private static Dictionary<string, List<string>> Members(LayoutGraph graph)
		{
			var members = new Dictionary<string, List<string>>(StringComparer.Ordinal) { [Top] = [] };
			foreach (var group in graph.Groups)
			{
				members[group.Id] = [];
			}

			// Each level in the order of its first node, so dread reads the author's order.
			var first = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var v = 0; v < graph.Nodes.Count; v++)
			{
				var node = graph.Nodes[v];
				first.TryAdd(node.Id, v);
				for (var g = node.Group; g >= 0; g = graph.Groups[g].Group)
				{
					first.TryAdd(graph.Groups[g].Id, v);
				}
			}

			var items = new List<(string Id, string Level, int Order)>();
			for (var v = 0; v < graph.Nodes.Count; v++)
			{
				var node = graph.Nodes[v];
				items.Add((node.Id, node.Group >= 0 ? graph.Groups[node.Group].Id : Top, v));
			}

			foreach (var group in graph.Groups)
			{
				items.Add((group.Id, group.Group >= 0 ? graph.Groups[group.Group].Id : Top, first.GetValueOrDefault(group.Id, int.MaxValue)));
			}

			items.Sort((a, b) => a.Order.CompareTo(b.Order));
			foreach (var (id, level, _) in items)
			{
				members[level].Add(id);
			}

			return members;
		}

		private static Dictionary<string, int> Index(LayoutGraph graph)
		{
			var index = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var v = 0; v < graph.Nodes.Count; v++)
			{
				index.TryAdd(graph.Nodes[v].Id, v);
			}

			return index;
		}

		private static Dictionary<string, int> GroupIndex(LayoutGraph graph)
		{
			var index = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var g = 0; g < graph.Groups.Count; g++)
			{
				index.TryAdd(graph.Groups[g].Id, g);
			}

			return index;
		}

		private static double Pad(LayoutGroup group) => Math.Max(group.Padding, 12);

		private static double TitleRoom(LayoutGroup group) => group.LabelHeight + 8;

		/// <summary>The item at <paramref name="level"/> that holds node <paramref name="v"/>, or null.</summary>
		private string? ItemAt(string level, int v)
		{
			var node = graph.Nodes[v];
			string id = node.Id;
			for (var g = node.Group; ; g = graph.Groups[g].Group)
			{
				var parent = g >= 0 ? graph.Groups[g].Id : Top;
				if (parent == level)
				{
					return id;
				}

				if (g < 0)
				{
					return null;
				}

				id = graph.Groups[g].Id;
			}
		}

		/// <summary>Lays out <paramref name="level"/> and every level inside it, and gives each item its size.</summary>
		public void Lay(string level)
		{
			var sizes = new Dictionary<string, (double W, double H)>(StringComparer.Ordinal);
			foreach (var id in _members[level])
			{
				if (_groupIndex.TryGetValue(id, out var g) && _members[id].Count > 0)
				{
					Lay(id);
					var (w, h) = Extent(id);
					var group = graph.Groups[g];
					sizes[id] = (w + (2 * Pad(group)), h + (2 * Pad(group)) + TitleRoom(group));
				}
				else if (_nodeIndex.TryGetValue(id, out var v))
				{
					sizes[id] = (graph.Nodes[v].Width, graph.Nodes[v].Height);
				}
				else if (id.StartsWith(Stub, StringComparison.Ordinal))
				{
					sizes[id] = (4, 4);
				}
			}

			if (state.Levels.TryGetValue(level, out var kept) && SameItems(kept, sizes))
			{
				Push(kept, sizes);
				return;
			}

			// A level is first laid out with every group in it at a collapsed size, and then grown to what is open, so its
			// layout does not depend on the state it was first drawn in.
			var seed = new Dictionary<string, (double W, double H)>(sizes, StringComparer.Ordinal);
			foreach (var id in sizes.Keys)
			{
				if (_groupIndex.TryGetValue(id, out var g) && _members[id].Count > 0)
				{
					seed[id] = (Math.Max(graph.Groups[g].LabelWidth + 40, 130), 60);
				}
			}

			var fresh = Fresh(level, seed);
			Push(fresh, sizes);
			state.Levels[level] = fresh;
		}

		private static bool SameItems(AreaLevel level, Dictionary<string, (double W, double H)> sizes)
		{
			if (level.Items.Count != sizes.Count)
			{
				return false;
			}

			foreach (var id in sizes.Keys)
			{
				if (!level.Items.ContainsKey(id))
				{
					return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Grows or shrinks each item that changed size from its top-left corner, and moves the items to its right by the
		/// change in width and the items below it, across from it, by the change in height.
		/// </summary>
		private static void Push(AreaLevel level, Dictionary<string, (double W, double H)> sizes)
		{
			foreach (var (id, (w, h)) in sizes)
			{
				var item = level.Items[id];
				var dw = w - item.Width;
				var dh = h - item.Height;
				if (Math.Abs(dw) < Eps && Math.Abs(dh) < Eps)
				{
					continue;
				}

				var right = item.Right;
				var bottom = item.Bottom;
				foreach (var (otherId, other) in level.Items)
				{
					if (otherId == id)
					{
						continue;
					}

					if (other.X >= right - Eps)
					{
						other.X += dw;
					}
					else if (other.Y >= bottom - Eps && other.X < right && other.Right > item.X)
					{
						other.Y += dh;
					}
				}

				item.Width = w;
				item.Height = h;
			}
		}

		/// <summary>Lays <paramref name="level"/> out with dread, its items as nodes and the edges between them.</summary>
		private AreaLevel Fresh(string level, Dictionary<string, (double W, double H)> sizes)
		{
			var ids = _members[level];
			var at = new Dictionary<string, int>(StringComparer.Ordinal);
			var nodes = new List<LayoutNode>();
			foreach (var id in ids)
			{
				at[id] = nodes.Count;
				nodes.Add(new LayoutNode { Id = id, Width = sizes[id].W, Height = sizes[id].H });
			}

			var edges = new List<LayoutEdge>();
			var direct = new List<(LayoutEdge Edge, string Id)>();
			var keys = new List<string>();
			if (ports != AreaPorts.Rough)
			{
				Keyed(level, at, edges, direct, keys);
			}

			foreach (var edge in ports == AreaPorts.Rough ? graph.Edges : [])
			{
				if (edge.Source < 0 || edge.Target < 0 || ItemAt(level, edge.Source) is not { } a || ItemAt(level, edge.Target) is not { } b || a == b)
				{
					continue;
				}

				var isDirect = a == graph.Nodes[edge.Source].Id && b == graph.Nodes[edge.Target].Id;
				var copy = new LayoutEdge
				{
					Id = edge.Id,
					Source = at[a],
					Target = at[b],
					MinLength = edge.MinLength,
					Invisible = edge.Invisible,
					Line = edge.Line,
					SourceMarker = edge.SourceMarker,
					TargetMarker = edge.TargetMarker,
				};
				if (isDirect)
				{
					foreach (var label in edge.Labels)
					{
						copy.Labels.Add(new LayoutLabel { Placement = label.Placement, Width = label.Width, Height = label.Height });
					}

					direct.Add((copy, edge.Id));
				}

				edges.Add(copy);
				keys.Add($"pair:{a}>{b}");
			}

			var sub = new LayoutGraph
			{
				Direction = graph.Direction,
				NodeSpacing = spacing,
				RankSpacing = spacing,
				Nodes = nodes,
				Edges = edges,
			};
			var declared = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var id in ids)
			{
				declared[id] = declared.Count;
			}

			new DreadVariantEngine(variant(declared)).Layout(sub);

			// The level's own coordinates start at its leftmost and topmost item.
			var minX = double.MaxValue;
			var minY = double.MaxValue;
			foreach (var node in nodes)
			{
				minX = Math.Min(minX, node.X - (node.Width / 2));
				minY = Math.Min(minY, node.Y - (node.Height / 2));
			}

			var result = new AreaLevel();
			foreach (var node in nodes)
			{
				var x = node.X - (node.Width / 2) - minX;
				var y = node.Y - (node.Height / 2) - minY;
				result.Items[node.Id] = new AreaItem { BaseX = x, BaseY = y, X = x, Y = y, Width = node.Width, Height = node.Height };
			}

			foreach (var edge in edges)
			{
				var key = (nodes[edge.Source].Id, nodes[edge.Target].Id);
				if (!result.Routes.ContainsKey(key))
				{
					var points = new List<LayoutPoint>();
					foreach (var p in edge.Points)
					{
						points.Add(new LayoutPoint(p.X - minX, p.Y - minY));
					}

					result.Routes[key] = points;
				}
			}

			for (var i = 0; i < edges.Count; i++)
			{
				var points = new List<LayoutPoint>();
				foreach (var p in edges[i].Points)
				{
					points.Add(new LayoutPoint(p.X - minX, p.Y - minY));
				}

				result.Keyed.TryAdd(keys[i], points);
			}

			foreach (var (edge, id) in direct)
			{
				for (var i = 0; i < edge.Labels.Count; i++)
				{
					result.Labels[(id, i)] = new LayoutPoint(edge.Labels[i].X - minX, edge.Labels[i].Y - minY);
				}
			}

			return result;
		}

		/// <summary>The width and height of <paramref name="level"/>'s items.</summary>
		public (double W, double H) Extent(string level)
		{
			var items = state.Levels[level].Items;
			var (minX, minY, maxX, maxY) = Bounds(items);
			return items.Count == 0 ? (0, 0) : (maxX - minX, maxY - minY);
		}

		private static (double MinX, double MinY, double MaxX, double MaxY) Bounds(Dictionary<string, AreaItem> items)
		{
			double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
			foreach (var item in items.Values)
			{
				minX = Math.Min(minX, item.X);
				minY = Math.Min(minY, item.Y);
				maxX = Math.Max(maxX, item.Right);
				maxY = Math.Max(maxY, item.Bottom);
			}

			return (minX, minY, maxX, maxY);
		}

		/// <summary>Places <paramref name="level"/>'s items with its leftmost and topmost item at the origin given.</summary>
		public void Place(string level, double originX, double originY)
		{
			var items = state.Levels[level].Items;
			var (minX, minY, _, _) = Bounds(items);
			_origin[level] = (originX - minX, originY - minY);
			foreach (var id in _members[level])
			{
				var item = items[id];
				var left = originX + item.X - minX;
				var top = originY + item.Y - minY;
				if (_groupIndex.TryGetValue(id, out var g) && _members[id].Count > 0)
				{
					var group = graph.Groups[g];
					group.Width = item.Width;
					group.Height = item.Height;
					group.X = left + (item.Width / 2);
					group.Y = top + (item.Height / 2);
					Place(id, left + Pad(group), top + Pad(group) + TitleRoom(group));
				}
				else if (_nodeIndex.TryGetValue(id, out var v))
				{
					graph.Nodes[v].X = left + (item.Width / 2);
					graph.Nodes[v].Y = top + (item.Height / 2);
				}
			}
		}

		private (double Left, double Top, double Right, double Bottom) Box(string level, string id)
		{
			var item = state.Levels[level].Items[id];
			var (ox, oy) = _origin[level];
			return (ox + item.X, oy + item.Y, ox + item.Right, oy + item.Bottom);
		}

		/// <summary>The level of the lowest group that holds both ends of an edge, and the two items there that hold them.</summary>
		private (string Level, string A, string B)? Common(int s, int t)
		{
			var levels = new List<string>();
			for (var g = graph.Nodes[s].Group; ; g = graph.Groups[g].Group)
			{
				levels.Add(g >= 0 ? graph.Groups[g].Id : Top);
				if (g < 0)
				{
					break;
				}
			}

			foreach (var level in levels)
			{
				if (ItemAt(level, t) is { } b && ItemAt(level, s) is { } a)
				{
					return a == b ? null : (level, a, b);
				}
			}

			return null;
		}

		/// <summary>The edges of <paramref name="level"/> with ports: direct edges, one per line between areas, and the legs to the stubs.</summary>
		private void Keyed(string level, Dictionary<string, int> at, List<LayoutEdge> edges, List<(LayoutEdge Edge, string Id)> direct, List<string> keys)
		{
			var lines = new HashSet<string>(StringComparer.Ordinal);
			foreach (var (e, plan) in _plans)
			{
				if (plan.Level != level)
				{
					continue;
				}

				var edge = graph.Edges[e];
				var isDirect = plan.Line.StartsWith("edge:", StringComparison.Ordinal);
				if (!isDirect && !lines.Add(plan.Line))
				{
					continue;
				}

				var copy = new LayoutEdge
				{
					Id = isDirect ? edge.Id : plan.Line,
					Source = at[plan.A],
					Target = at[plan.B],
					MinLength = edge.MinLength,
					Invisible = edge.Invisible,
					Line = edge.Line,
					SourceMarker = edge.SourceMarker,
					TargetMarker = edge.TargetMarker,
				};
				if (isDirect)
				{
					foreach (var label in edge.Labels)
					{
						copy.Labels.Add(new LayoutLabel { Placement = label.Placement, Width = label.Width, Height = label.Height });
					}

					direct.Add((copy, edge.Id));
				}

				edges.Add(copy);
				keys.Add(plan.Line);
			}

			foreach (var (from, to) in _legs.GetValueOrDefault(level) ?? [])
			{
				edges.Add(new LayoutEdge { Id = $"leg:{from}>{to}", Source = at[from], Target = at[to] });
				keys.Add($"leg:{from}>{to}");
			}
		}

		/// <summary>The route of the level edge <paramref name="key"/> from item <paramref name="from"/> to <paramref name="to"/>, where both are now.</summary>
		private List<LayoutPoint> RouteOf(string level, string key, string from, string to)
		{
			var kept = state.Levels[level];
			var a = kept.Items[from];
			var b = kept.Items[to];
			var boxA = Box(level, from);
			var boxB = Box(level, to);
			var (ox, oy) = _origin[level];
			var dx = a.X - a.BaseX;
			var dy = a.Y - a.BaseY;
			if (Math.Abs(dx - (b.X - b.BaseX)) < Eps && Math.Abs(dy - (b.Y - b.BaseY)) < Eps && kept.Keyed.TryGetValue(key, out var route) && route.Count >= 2)
			{
				var points = new List<LayoutPoint>();
				foreach (var p in route)
				{
					points.Add(new LayoutPoint(p.X + dx + ox, p.Y + dy + oy));
				}

				points[0] = Centre(boxA);
				points[^1] = Centre(boxB);
				return Orthogonal(points);
			}

			return Avoid(level, from, to, ports == AreaPorts.PerLine ? key : "");
		}

		private (double Left, double Top, double Right, double Bottom) Frame(string group)
		{
			var g = graph.Groups[_groupIndex[group]];
			return (g.X - (g.Width / 2), g.Y - (g.Height / 2), g.X + (g.Width / 2), g.Y + (g.Height / 2));
		}

		/// <summary>The port on <paramref name="frame"/>'s side that faces <paramref name="toward"/>, level with the stub, and the way out of that side.</summary>
		private static (LayoutPoint Port, double Nx, double Ny) PortOn((double Left, double Top, double Right, double Bottom) frame, LayoutPoint stub, LayoutPoint toward)
		{
			var centre = Centre(frame);
			var dx = toward.X - centre.X;
			var dy = toward.Y - centre.Y;
			if (Math.Abs(dx) >= Math.Abs(dy) * 0.5)
			{
				var y = Math.Clamp(stub.Y, frame.Top + 4, frame.Bottom - 4);
				return dx >= 0 ? (new LayoutPoint(frame.Right, y), 1, 0) : (new LayoutPoint(frame.Left, y), -1, 0);
			}

			var x = Math.Clamp(stub.X, frame.Left + 4, frame.Right - 4);
			return dy >= 0 ? (new LayoutPoint(x, frame.Bottom), 0, 1) : (new LayoutPoint(x, frame.Top), 0, -1);
		}

		/// <summary>The points of <paramref name="route"/> after its last leading point inside <paramref name="box"/>.</summary>
		private static List<LayoutPoint> After(List<LayoutPoint> route, (double Left, double Top, double Right, double Bottom) box)
		{
			var i = 0;
			while (i < route.Count && Inside(route[i], box))
			{
				i++;
			}

			return route.GetRange(i, route.Count - i);
		}

		/// <summary>The points of <paramref name="route"/> before its first trailing point inside <paramref name="box"/>.</summary>
		private static List<LayoutPoint> Before(List<LayoutPoint> route, (double Left, double Top, double Right, double Bottom) box)
		{
			var i = route.Count;
			while (i > 0 && Inside(route[i - 1], box))
			{
				i--;
			}

			return route.GetRange(0, i);
		}

		private const double Out = 10;

		/// <summary>Routes each edge through the ports: dread's leg inside each area it leaves, the line between the areas, and dread's leg inside each area it enters.</summary>
		public void RoutePorts()
		{
			foreach (var edge in graph.Edges)
			{
				edge.Points.Clear();
			}

			foreach (var (e, plan) in _plans)
			{
				var edge = graph.Edges[e];
				var s = graph.Nodes[edge.Source];
				var t = graph.Nodes[edge.Target];
				var towardB = Centre(Box(plan.Level, plan.B));
				var towardA = Centre(Box(plan.Level, plan.A));
				var points = new List<LayoutPoint>();
				(LayoutPoint Port, double Nx, double Ny)? leaving = null;

				// Out of each area that holds the source, the innermost first.
				foreach (var g in plan.Out)
				{
					var item = ItemAt(g, edge.Source)!;
					var stub = $"{Stub}o|{plan.Line}";
					var leg = RouteOf(g, $"leg:{item}>{stub}", item, stub);
					if (leaving is { } port)
					{
						points.Add(port.Port);
						points.Add(new LayoutPoint(port.Port.X + (port.Nx * Out), port.Port.Y + (port.Ny * Out)));
						points.AddRange(After(leg, Box(g, item)));
					}
					else
					{
						points.AddRange(leg);
					}

					leaving = PortOn(Frame(g), Centre(Box(g, stub)), towardB);
				}

				// Into each area that holds the target: from each frame's port to the target, built from the innermost out.
				var tail = new List<LayoutPoint>();
				(LayoutPoint Port, double Nx, double Ny)? entering = null;
				for (var i = 0; i < plan.In.Count; i++)
				{
					var g = plan.In[i];
					var item = ItemAt(g, edge.Target)!;
					var stub = $"{Stub}i|{plan.Line}";
					var leg = RouteOf(g, $"leg:{stub}>{item}", stub, item);
					var port = PortOn(Frame(g), Centre(Box(g, stub)), towardA);
					var part = new List<LayoutPoint> { port.Port };
					if (i == 0)
					{
						part.AddRange(leg);
					}
					else
					{
						part.AddRange(Before(leg, Box(g, item)));
						var inner = entering!.Value;
						part.Add(new LayoutPoint(inner.Port.X + (inner.Nx * Out), inner.Port.Y + (inner.Ny * Out)));
						part.AddRange(tail);
					}

					tail = part;
					entering = port;
				}

				// The line between the two areas at the level that holds both.
				var key = plan.Line;
				var main = RouteOf(plan.Level, key, plan.A, plan.B);
				if (leaving is { } from)
				{
					points.Add(from.Port);
					points.Add(new LayoutPoint(from.Port.X + (from.Nx * Out), from.Port.Y + (from.Ny * Out)));
					main = After(main, Box(plan.Level, plan.A));
				}

				if (entering is { } to)
				{
					main = Before(main, Box(plan.Level, plan.B));
					points.AddRange(main);
					points.Add(new LayoutPoint(to.Port.X + (to.Nx * Out), to.Port.Y + (to.Ny * Out)));
					points.AddRange(tail);
				}
				else
				{
					points.AddRange(main);
				}

				if (points.Count == 0 || Math.Abs(points[0].X - s.X) > Eps || Math.Abs(points[0].Y - s.Y) > Eps)
				{
					points.Insert(0, new LayoutPoint(s.X, s.Y));
				}

				if (Math.Abs(points[^1].X - t.X) > Eps || Math.Abs(points[^1].Y - t.Y) > Eps)
				{
					points.Add(new LayoutPoint(t.X, t.Y));
				}

				edge.Points.AddRange(Orthogonal(points));
				var kept = state.Levels[plan.Level];
				for (var i = 0; i < edge.Labels.Count; i++)
				{
					var label = edge.Labels[i];
					var a = kept.Items[plan.A];
					var b = kept.Items[plan.B];
					var same = Math.Abs((a.X - a.BaseX) - (b.X - b.BaseX)) < Eps && Math.Abs((a.Y - a.BaseY) - (b.Y - b.BaseY)) < Eps;
					if (same && kept.Labels.TryGetValue((edge.Id, i), out var placed))
					{
						var (ox, oy) = _origin[plan.Level];
						label.X = placed.X + (a.X - a.BaseX) + ox;
						label.Y = placed.Y + (a.Y - a.BaseY) + oy;
					}
					else
					{
						(label.X, label.Y) = Middle(edge.Points);
					}
				}
			}
		}

		/// <summary>
		/// Routes every edge on one orthogonal grid over the whole drawing. Nodes other than an edge's ends are walls,
		/// crossing a frame's border costs extra, and a lane another line uses costs extra, or for a line of the same
		/// pair of areas when <paramref name="bundle"/> is set, costs less. An edge between two items of one level whose
		/// dread route still holds keeps it.
		/// </summary>
		public void RouteAll(bool bundle, bool byTarget = false)
		{
			const double Lane = 12;
			const double Wall = 6;
			const double Turn = 30;
			const double Cross = 60;
			var boxes = new List<(double Left, double Top, double Right, double Bottom)>();
			foreach (var node in graph.Nodes)
			{
				boxes.Add((node.X - (node.Width / 2), node.Y - (node.Height / 2), node.X + (node.Width / 2), node.Y + (node.Height / 2)));
			}

			var frames = new List<(double Left, double Top, double Right, double Bottom)>();
			foreach (var g in graph.Groups)
			{
				frames.Add((g.X - (g.Width / 2), g.Y - (g.Height / 2), g.X + (g.Width / 2), g.Y + (g.Height / 2)));
			}

			var xs = new SortedSet<double>();
			var ys = new SortedSet<double>();
			foreach (var b in boxes)
			{
				xs.UnionWith([b.Left - Lane, b.Right + Lane, (b.Left + b.Right) / 2]);
				ys.UnionWith([b.Top - Lane, b.Bottom + Lane, (b.Top + b.Bottom) / 2]);
			}

			foreach (var f in frames)
			{
				xs.UnionWith([f.Left - Lane, f.Left + Lane, f.Right - Lane, f.Right + Lane]);
				ys.UnionWith([f.Top - Lane, f.Top + Lane, f.Bottom - Lane, f.Bottom + Lane]);
			}

			var gridWatch = System.Diagnostics.Stopwatch.StartNew();
			var router = new GridRouter(new List<double>(xs), new List<double>(ys), boxes, frames, Wall);
			state.Timing["grid"] = router.Cells;
			state.Timing["walls"] = gridWatch.Elapsed.TotalMilliseconds;
			var bundles = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var e = 0; e < graph.Edges.Count; e++)
			{
				var edge = graph.Edges[e];
				edge.Points.Clear();
				if (!_plans.TryGetValue(e, out var plan))
				{
					continue;
				}

				var bundleKey = byTarget ? $"to:{plan.B}" : $"{plan.A}>{plan.B}";
				if (!bundles.TryGetValue(bundleKey, out var bundleId))
				{
					bundles[bundleKey] = bundleId = bundles.Count + 1;
				}

				var owner = bundle ? bundleId : 100000 + e;
				List<LayoutPoint>? route = null;
				var isDirect = plan.Line.StartsWith("edge:", StringComparison.Ordinal);
				if (isDirect)
				{
					var kept = state.Levels[plan.Level];
					var a = kept.Items[plan.A];
					var b = kept.Items[plan.B];
					if (Math.Abs((a.X - a.BaseX) - (b.X - b.BaseX)) < Eps && Math.Abs((a.Y - a.BaseY) - (b.Y - b.BaseY)) < Eps && kept.Keyed.ContainsKey(plan.Line))
					{
						route = RouteOf(plan.Level, plan.Line, plan.A, plan.B);
					}
				}

				var s = graph.Nodes[edge.Source];
				var t = graph.Nodes[edge.Target];
				if (route is null && byTarget)
				{
					// Every line into the same target meets at one point outside the side it comes from, and one line goes in.
					var into = _groupIndex.ContainsKey(plan.B) && _members[plan.B].Count > 0 ? Frame(plan.B) : boxes[_nodeIndex[plan.B]];
					var (mx, my, side) = s.X < into.Left ? (into.Left - Lane, router.NearestY(Centre(into).Y, into.Top, into.Bottom), "l")
						: s.X > into.Right ? (into.Right + Lane, router.NearestY(Centre(into).Y, into.Top, into.Bottom), "r")
						: s.Y < into.Top ? (router.NearestX(Centre(into).X, into.Left, into.Right), into.Top - Lane, "t")
						: (router.NearestX(Centre(into).X, into.Left, into.Right), into.Bottom + Lane, "b");
					var mergeKey = $"to:{plan.B}:{side}";
					if (!bundles.TryGetValue(mergeKey, out var mergeId))
					{
						bundles[mergeKey] = mergeId = bundles.Count + 1;
					}

					var toMerge = router.Route(s.X, s.Y, mx, my, edge.Source, -1, mergeId, true, Turn, Cross);
					var fromMerge = router.Route(mx, my, t.X, t.Y, -1, edge.Target, mergeId, true, Turn, Cross);
					route = [.. toMerge, .. fromMerge.GetRange(1, fromMerge.Count - 1)];
					owner = mergeId;
				}

				route ??= router.Route(s.X, s.Y, t.X, t.Y, edge.Source, edge.Target, owner, bundle, Turn, Cross);
				router.Mark(route, owner);

				var sourceBox = boxes[edge.Source];
				var targetBox = boxes[edge.Target];
				route = Settle(route, targetBox);
				route.Reverse();
				route = Settle(route, sourceBox);
				route.Reverse();
				edge.Points.AddRange(Orthogonal(route));
				var kept2 = state.Levels[plan.Level];
				for (var i = 0; i < edge.Labels.Count; i++)
				{
					var label = edge.Labels[i];
					var a = kept2.Items[plan.A];
					var b = kept2.Items[plan.B];
					var same = Math.Abs((a.X - a.BaseX) - (b.X - b.BaseX)) < Eps && Math.Abs((a.Y - a.BaseY) - (b.Y - b.BaseY)) < Eps;
					if (isDirect && same && kept2.Labels.TryGetValue((edge.Id, i), out var placed))
					{
						var (ox, oy) = _origin[plan.Level];
						label.X = placed.X + (a.X - a.BaseX) + ox;
						label.Y = placed.Y + (a.Y - a.BaseY) + oy;
					}
					else
					{
						(label.X, label.Y) = Middle(edge.Points);
					}
				}
			}
		}

		/// <summary>
		/// Ends a route on the centre line of its last box, from just outside it, so STM's line from the last point outside
		/// the box to the box's centre runs straight in.
		/// </summary>
		private static List<LayoutPoint> Settle(List<LayoutPoint> route, (double Left, double Top, double Right, double Bottom) box)
		{
			const double Gap = 10;
			var centre = Centre(box);
			var last = -1;
			for (var i = route.Count - 1; i >= 0; i--)
			{
				var p = route[i];
				if (p.X < box.Left - Eps || p.X > box.Right + Eps || p.Y < box.Top - Eps || p.Y > box.Bottom + Eps)
				{
					last = i;
					break;
				}
			}

			if (last < 0)
			{
				return route;
			}

			var outside = route[last];
			var result = route.GetRange(0, last + 1);
			if (outside.X < box.Left)
			{
				result.AddRange([new(box.Left - Gap, outside.Y), new(box.Left - Gap, centre.Y)]);
			}
			else if (outside.X > box.Right)
			{
				result.AddRange([new(box.Right + Gap, outside.Y), new(box.Right + Gap, centre.Y)]);
			}
			else if (outside.Y < box.Top)
			{
				result.AddRange([new(outside.X, box.Top - Gap), new(centre.X, box.Top - Gap)]);
			}
			else
			{
				result.AddRange([new(outside.X, box.Bottom + Gap), new(centre.X, box.Bottom + Gap)]);
			}

			result.Add(centre);
			return result;
		}

		private static int Hit(List<(double Left, double Top, double Right, double Bottom)> boxes, double wall, double x1, double y1, double x2, double y2)
		{
			for (var k = 0; k < boxes.Count; k++)
			{
				var b = boxes[k];
				if (Math.Max(x1, x2) > b.Left - wall && Math.Min(x1, x2) < b.Right + wall && Math.Max(y1, y2) > b.Top - wall && Math.Min(y1, y2) < b.Bottom + wall)
				{
					return k;
				}
			}

			return -2;
		}

		private static void Mark(List<double> gx, List<double> gy, LayoutPoint a, LayoutPoint b, Dictionary<int, string> rightUse, Dictionary<int, string> downUse, string key)
		{
			var cols = gx.Count;
			if (Math.Abs(a.Y - b.Y) < Eps)
			{
				var j = gy.IndexOf(a.Y);
				var i0 = gx.IndexOf(Math.Min(a.X, b.X));
				var i1 = gx.IndexOf(Math.Max(a.X, b.X));
				for (var i = i0; j >= 0 && i0 >= 0 && i < i1; i++)
				{
					rightUse.TryAdd((j * cols) + i, key);
				}
			}
			else
			{
				var i = gx.IndexOf(a.X);
				var j0 = gy.IndexOf(Math.Min(a.Y, b.Y));
				var j1 = gy.IndexOf(Math.Max(a.Y, b.Y));
				for (var j = j0; i >= 0 && j0 >= 0 && j < j1; j++)
				{
					downUse.TryAdd((j * cols) + i, key);
				}
			}
		}

		/// <summary>Spike: the states the grid searches took off their queues in this layout.</summary>
		public static long Popped { get; set; }

		private static List<LayoutPoint> Grid(
			List<double> gx, List<double> gy, int si, int sj, int ti, int tj, int source, int target,
			int[] rightWall, int[] downWall, int[] rightCross, int[] downCross,
			Dictionary<int, string> rightUse, Dictionary<int, string> downUse, string? bundle, double turn, double cross)
		{
			var cols = gx.Count;
			var rows = gy.Count;
			var best = new double[cols * rows * 3];
			var back = new int[cols * rows * 3];
			Array.Fill(best, double.MaxValue);
			Array.Fill(back, -1);
			var queue = new PriorityQueue<int, double>();
			var first = ((sj * cols) + si) * 3;
			best[first] = 0;
			queue.Enqueue(first, 0);
			var found = -1;
			while (queue.TryDequeue(out var current, out var cost))
			{
				if (cost > best[current])
				{
					continue;
				}

				Popped++;
				var cell = current / 3;
				var dir = current % 3;
				var i = cell % cols;
				var j = cell / cols;
				if (i == ti && j == tj)
				{
					found = current;
					break;
				}

				for (var d = 0; d < 4; d++)
				{
					var ni = i + (d == 0 ? 1 : d == 1 ? -1 : 0);
					var nj = j + (d == 2 ? 1 : d == 3 ? -1 : 0);
					if (ni < 0 || nj < 0 || ni >= cols || nj >= rows)
					{
						continue;
					}

					// The step's own slot: a step left or up is the step right or down from its other end.
					var horizontal = d < 2;
					var slot = horizontal ? (j * cols) + Math.Min(i, ni) : (Math.Min(j, nj) * cols) + i;
					var wall = horizontal ? rightWall[slot] : downWall[slot];
					if (wall != -2 && wall != source && wall != target)
					{
						continue;
					}

					var length = horizontal ? Math.Abs(gx[ni] - gx[i]) : Math.Abs(gy[nj] - gy[j]);
					var nd = horizontal ? 1 : 2;
					var step = length + (dir != 0 && dir != nd ? turn : 0) + (cross * (horizontal ? rightCross[slot] : downCross[slot]));
					if ((horizontal ? rightUse : downUse).TryGetValue(slot, out var user))
					{
						step += bundle is not null && user == bundle ? -0.7 * length : length + 40;
					}

					var next = (((nj * cols) + ni) * 3) + nd;
					if (cost + step < best[next])
					{
						best[next] = cost + step;
						back[next] = current;
						queue.Enqueue(next, cost + step);
					}
				}
			}

			if (found < 0)
			{
				return [new LayoutPoint(gx[si], gy[sj]), new LayoutPoint(gx[ti], gy[tj])];
			}

			var path = new List<LayoutPoint>();
			for (var at = found; at >= 0; at = back[at])
			{
				var c = at / 3;
				path.Add(new LayoutPoint(gx[c % cols], gy[c / cols]));
			}

			path.Reverse();
			var result = new List<LayoutPoint>();
			foreach (var p in path)
			{
				if (result.Count >= 2)
				{
					var a = result[^2];
					var b = result[^1];
					if ((Math.Abs(a.X - b.X) < Eps && Math.Abs(b.X - p.X) < Eps) || (Math.Abs(a.Y - b.Y) < Eps && Math.Abs(b.Y - p.Y) < Eps))
					{
						result[^1] = p;
						continue;
					}
				}

				result.Add(p);
			}

			return result;
		}

		public void Route()
		{
			foreach (var edge in graph.Edges)
			{
				edge.Points.Clear();
				if (edge.Source < 0 || edge.Target < 0 || Common(edge.Source, edge.Target) is not { } common)
				{
					continue;
				}

				var (level, a, b) = common;
				var kept = state.Levels[level];
				var itemA = kept.Items[a];
				var itemB = kept.Items[b];
				var (ox, oy) = _origin[level];
				var boxA = Box(level, a);
				var boxB = Box(level, b);
				var moveA = (itemA.X - itemA.BaseX, itemA.Y - itemA.BaseY);
				var moveB = (itemB.X - itemB.BaseX, itemB.Y - itemB.BaseY);
				List<LayoutPoint> between;
				var sameMove = Math.Abs(moveA.Item1 - moveB.Item1) < Eps && Math.Abs(moveA.Item2 - moveB.Item2) < Eps;
				if (sameMove && kept.Routes.TryGetValue((a, b), out var route) && route.Count >= 2)
				{
					between = [];
					foreach (var p in route)
					{
						between.Add(new LayoutPoint(p.X + moveA.Item1 + ox, p.Y + moveA.Item2 + oy));
					}

					// Dread's route runs from the centres of the boxes as dread sized them, so its ends move to the centres now.
					between[0] = Centre(boxA);
					between[^1] = Centre(boxB);
					between = Orthogonal(between);
				}
				else
				{
					between = Avoid(level, a, b);
				}

				var s = graph.Nodes[edge.Source];
				var t = graph.Nodes[edge.Target];
				var points = new List<LayoutPoint>();
				var exit = 0;
				var entry = between.Count - 1;
				if (a != s.Id)
				{
					var (index, at) = Leave(between, boxA);
					exit = index;
					points.AddRange(ToBorder(new LayoutPoint(s.X, s.Y), at, boxA));
				}
				else
				{
					points.Add(new LayoutPoint(s.X, s.Y));
				}

				var reversed = new List<LayoutPoint>(between);
				reversed.Reverse();
				LayoutPoint? enter = null;
				if (b != t.Id)
				{
					var (index, at) = Leave(reversed, boxB);
					entry = between.Count - 1 - index;
					enter = at;
				}

				for (var i = exit + 1; i < entry; i++)
				{
					points.Add(between[i]);
				}

				if (enter is { } e)
				{
					var tail = ToBorder(new LayoutPoint(t.X, t.Y), e, boxB);
					tail.Reverse();
					points.AddRange(tail);
				}
				else
				{
					points.Add(new LayoutPoint(t.X, t.Y));
				}

				edge.Points.AddRange(Orthogonal(points));
				for (var i = 0; i < edge.Labels.Count; i++)
				{
					var label = edge.Labels[i];
					if (sameMove && kept.Labels.TryGetValue((edge.Id, i), out var placed))
					{
						label.X = placed.X + moveA.Item1 + ox;
						label.Y = placed.Y + moveA.Item2 + oy;
					}
					else
					{
						(label.X, label.Y) = Middle(edge.Points);
					}
				}
			}
		}

		private static LayoutPoint Centre((double Left, double Top, double Right, double Bottom) box) =>
			new((box.Left + box.Right) / 2, (box.Top + box.Bottom) / 2);

		/// <summary>An orthogonal route between two boxes: across the gap between them, or around below when they overlap.</summary>
		/// <summary>
		/// An orthogonal route from the centre of item <paramref name="from"/> to the centre of item <paramref name="to"/>
		/// that keeps clear of the level's other items: the cheapest path on a grid of the lines beside each box, where a
		/// turn costs as much as 40 units of length.
		/// </summary>
		private readonly Dictionary<(string, string, string), List<LayoutPoint>> _avoided = [];
		private readonly HashSet<(long, long, long, long)> _used = [];

		private static (long, long, long, long) Lane(double x1, double y1, double x2, double y2)
		{
			var (a, b) = x1 < x2 || (x1 == x2 && y1 < y2) ? ((x1, y1), (x2, y2)) : ((x2, y2), (x1, y1));
			return ((long)Math.Round(a.Item1), (long)Math.Round(a.Item2), (long)Math.Round(b.Item1), (long)Math.Round(b.Item2));
		}

		private List<LayoutPoint> Avoid(string level, string from, string to, string line = "")
		{
			if (_avoided.TryGetValue((level, $"{from}|{line}", to), out var known))
			{
				return [.. known];
			}

			var routed = Search(level, from, to);
			for (var i = 0; i + 1 < routed.Count; i++)
			{
				MarkUsed(routed[i], routed[i + 1]);
			}

			_avoided[(level, $"{from}|{line}", to)] = routed;
			return [.. routed];
		}

		// Marks each grid lane a segment runs along as used, so a later line between other items keeps off it.
		private void MarkUsed(LayoutPoint a, LayoutPoint b) => _used.Add(Lane(a.X, a.Y, b.X, b.Y));

		private bool Used(double x1, double y1, double x2, double y2)
		{
			foreach (var (ax, ay, bx, by) in _used)
			{
				var (cx, cy, dx, dy) = Lane(x1, y1, x2, y2);
				var horizontal = ay == by && cy == dy && ay == cy && Math.Max(ax, cx) < Math.Min(bx, dx);
				var vertical = ax == bx && cx == dx && ax == cx && Math.Max(ay, cy) < Math.Min(by, dy);
				if (horizontal || vertical)
				{
					return true;
				}
			}

			return false;
		}

		private List<LayoutPoint> Search(string level, string from, string to)
		{
			const double Margin = 8;
			const double Lane = 16;
			const double Turn = 40;
			var start = Centre(Box(level, from));
			var goal = Centre(Box(level, to));
			var walls = new List<(double Left, double Top, double Right, double Bottom)>();
			var xs = new SortedSet<double> { start.X, goal.X };
			var ys = new SortedSet<double> { start.Y, goal.Y };
			foreach (var id in state.Levels[level].Items.Keys)
			{
				var box = Box(level, id);
				xs.Add(box.Left - Lane);
				xs.Add(box.Right + Lane);
				ys.Add(box.Top - Lane);
				ys.Add(box.Bottom + Lane);
				if (id != from && id != to)
				{
					walls.Add((box.Left - Margin, box.Top - Margin, box.Right + Margin, box.Bottom + Margin));
				}
			}

			var gx = new List<double>(xs);
			var gy = new List<double>(ys);
			bool Blocked(double x1, double y1, double x2, double y2)
			{
				foreach (var w in walls)
				{
					if (Math.Max(x1, x2) > w.Left && Math.Min(x1, x2) < w.Right && Math.Max(y1, y2) > w.Top && Math.Min(y1, y2) < w.Bottom)
					{
						return true;
					}
				}

				return false;
			}

			// States are a grid point and the direction of arrival: 0 none, 1 horizontal, 2 vertical.
			var cols = gx.Count;
			var rows = gy.Count;
			var best = new double[cols * rows * 3];
			var back = new int[cols * rows * 3];
			Array.Fill(best, double.MaxValue);
			Array.Fill(back, -1);
			var si = gx.IndexOf(start.X);
			var sj = gy.IndexOf(start.Y);
			var ti = gx.IndexOf(goal.X);
			var tj = gy.IndexOf(goal.Y);
			var queue = new PriorityQueue<int, double>();
			var first = ((sj * cols) + si) * 3;
			best[first] = 0;
			queue.Enqueue(first, 0);
			var found = -1;
			while (queue.TryDequeue(out var current, out var cost))
			{
				if (cost > best[current])
				{
					continue;
				}

				var cell = current / 3;
				var dir = current % 3;
				var i = cell % cols;
				var j = cell / cols;
				if (i == ti && j == tj)
				{
					found = current;
					break;
				}

				foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
				{
					var ni = i + di;
					var nj = j + dj;
					if (ni < 0 || nj < 0 || ni >= cols || nj >= rows || Blocked(gx[i], gy[j], gx[ni], gy[nj]))
					{
						continue;
					}

					var nd = di != 0 ? 1 : 2;
					var length = Math.Abs(gx[ni] - gx[i]) + Math.Abs(gy[nj] - gy[j]);
					var step = length + (dir != 0 && dir != nd ? Turn : 0) + (Used(gx[i], gy[j], gx[ni], gy[nj]) ? 2 * length + 60 : 0);
					var next = ((nj * cols) + ni) * 3 + nd;
					if (cost + step < best[next])
					{
						best[next] = cost + step;
						back[next] = current;
						queue.Enqueue(next, cost + step);
					}
				}
			}

			if (found < 0)
			{
				return Elbow(Box(level, from), Box(level, to));
			}

			var path = new List<LayoutPoint>();
			for (var at = found; at >= 0; at = back[at])
			{
				var cell = at / 3;
				path.Add(new LayoutPoint(gx[cell % cols], gy[cell / cols]));
			}

			path.Reverse();
			var result = new List<LayoutPoint>();
			foreach (var p in path)
			{
				if (result.Count >= 2)
				{
					var a = result[^2];
					var b = result[^1];
					if ((Math.Abs(a.X - b.X) < Eps && Math.Abs(b.X - p.X) < Eps) || (Math.Abs(a.Y - b.Y) < Eps && Math.Abs(b.Y - p.Y) < Eps))
					{
						result[^1] = p;
						continue;
					}
				}

				result.Add(p);
			}

			return result;
		}

		private static List<LayoutPoint> Elbow((double Left, double Top, double Right, double Bottom) a, (double Left, double Top, double Right, double Bottom) b)
		{
			var ca = Centre(a);
			var cb = Centre(b);
			if (b.Left > a.Right || a.Left > b.Right)
			{
				var mx = b.Left > a.Right ? (a.Right + b.Left) / 2 : (b.Right + a.Left) / 2;
				return [ca, new(mx, ca.Y), new(mx, cb.Y), cb];
			}

			var my = b.Top > a.Bottom ? (a.Bottom + b.Top) / 2 : (b.Bottom + a.Top) / 2;
			return [ca, new(ca.X, my), new(cb.X, my), cb];
		}

		/// <summary>The index of the last point inside <paramref name="box"/> and where the route then crosses its border.</summary>
		private static (int Index, LayoutPoint At) Leave(List<LayoutPoint> route, (double Left, double Top, double Right, double Bottom) box)
		{
			for (var i = 0; i + 1 < route.Count; i++)
			{
				var p = route[i];
				var q = route[i + 1];
				if (Inside(q, box))
				{
					continue;
				}

				if (Math.Abs(p.Y - q.Y) < Eps)
				{
					return (i, new LayoutPoint(q.X > p.X ? box.Right : box.Left, p.Y));
				}

				return (i, new LayoutPoint(p.X, q.Y > p.Y ? box.Bottom : box.Top));
			}

			return (route.Count - 1, route[^1]);
		}

		private static bool Inside(LayoutPoint p, (double Left, double Top, double Right, double Bottom) box) =>
			p.X > box.Left + Eps && p.X < box.Right - Eps && p.Y > box.Top + Eps && p.Y < box.Bottom - Eps;

		/// <summary>From a point inside a box to a point on its border: across to the border's side, then along it.</summary>
		private static List<LayoutPoint> ToBorder(LayoutPoint from, LayoutPoint at, (double Left, double Top, double Right, double Bottom) box)
		{
			var onSide = Math.Abs(at.X - box.Left) < Eps || Math.Abs(at.X - box.Right) < Eps;
			return onSide ? [from, new(at.X, from.Y), at] : [from, new(from.X, at.Y), at];
		}

		/// <summary>Puts a corner between two points that differ in both coordinates, and drops repeated points.</summary>
		private static List<LayoutPoint> Orthogonal(List<LayoutPoint> points)
		{
			var result = new List<LayoutPoint>();
			foreach (var p in points)
			{
				if (result.Count > 0)
				{
					var last = result[^1];
					if (Math.Abs(last.X - p.X) < Eps && Math.Abs(last.Y - p.Y) < Eps)
					{
						continue;
					}

					if (Math.Abs(last.X - p.X) >= Eps && Math.Abs(last.Y - p.Y) >= Eps)
					{
						result.Add(new LayoutPoint(p.X, last.Y));
					}
				}

				result.Add(p);
			}

			return result;
		}

		private static (double X, double Y) Middle(List<LayoutPoint> points)
		{
			if (points.Count < 2)
			{
				return points.Count == 1 ? (points[0].X, points[0].Y) : (0, 0);
			}

			var best = 0;
			var length = -1.0;
			for (var i = 0; i + 1 < points.Count; i++)
			{
				var d = Math.Abs(points[i + 1].X - points[i].X) + Math.Abs(points[i + 1].Y - points[i].Y);
				if (d > length)
				{
					length = d;
					best = i;
				}
			}

			return ((points[best].X + points[best + 1].X) / 2, (points[best].Y + points[best + 1].Y) / 2);
		}
	}
}

/// <summary>
/// Spike: an orthogonal router on a grid of lines beside every box. Steps through a node other than a line's ends are
/// walls, a step across a frame's border costs extra, and a step another line already uses costs extra, or less for a
/// line of the same bundle. It searches with A*, and keeps its buffers between lines.
/// </summary>
internal sealed class GridRouter
{
	private const double Eps = 0.5;
	private const int None = -2;
	private const int Many = -3;

	private readonly List<double> _gx;
	private readonly List<double> _gy;
	private readonly Dictionary<long, int> _xIndex = [];
	private readonly Dictionary<long, int> _yIndex = [];
	private readonly int _cols;
	private readonly int _rows;
	private readonly int[] _rightWall;
	private readonly int[] _downWall;
	private readonly int[] _rightCross;
	private readonly int[] _downCross;
	private readonly int[] _rightUse;
	private readonly int[] _downUse;
	private readonly double[] _best;
	private readonly int[] _back;
	private readonly int[] _seen;
	private readonly PriorityQueue<int, double> _queue = new();
	private int _generation;

	public GridRouter(List<double> gx, List<double> gy, List<(double Left, double Top, double Right, double Bottom)> boxes, List<(double Left, double Top, double Right, double Bottom)> frames, double wall)
	{
		_gx = gx;
		_gy = gy;
		_cols = gx.Count;
		_rows = gy.Count;
		for (var i = 0; i < _cols; i++)
		{
			_xIndex.TryAdd(Key(gx[i]), i);
		}

		for (var j = 0; j < _rows; j++)
		{
			_yIndex.TryAdd(Key(gy[j]), j);
		}

		var cells = _cols * _rows;
		_rightWall = new int[cells];
		_downWall = new int[cells];
		_rightCross = new int[cells];
		_downCross = new int[cells];
		_rightUse = new int[cells];
		_downUse = new int[cells];
		_best = new double[cells * 3];
		_back = new int[cells * 3];
		_seen = new int[cells * 3];
		Array.Fill(_rightWall, None);
		Array.Fill(_downWall, None);

		// Each box marks the steps that pass through it, found by searching the sorted lines, not by testing every step.
		for (var k = 0; k < boxes.Count; k++)
		{
			var left = boxes[k].Left - wall;
			var top = boxes[k].Top - wall;
			var right = boxes[k].Right + wall;
			var bottom = boxes[k].Bottom + wall;
			var i0 = First(gx, left);
			var i1 = Last(gx, right);
			var j0 = First(gy, top);
			var j1 = Last(gy, bottom);
			for (var j = j0; j <= j1; j++)
			{
				for (var i = Math.Max(0, i0 - 1); i <= i1 && i + 1 < _cols; i++)
				{
					if (gx[i + 1] > left && gx[i] < right)
					{
						Wall(_rightWall, (j * _cols) + i, k);
					}
				}
			}

			for (var i = i0; i <= i1; i++)
			{
				for (var j = Math.Max(0, j0 - 1); j <= j1 && j + 1 < _rows; j++)
				{
					if (gy[j + 1] > top && gy[j] < bottom)
					{
						Wall(_downWall, (j * _cols) + i, k);
					}
				}
			}
		}

		foreach (var (left, top, right, bottom) in frames)
		{
			var j0 = First(gy, top);
			var j1 = Last(gy, bottom);
			foreach (var x in (double[])[left, right])
			{
				var i = First(gx, x) - 1;
				for (var j = j0; i >= 0 && i + 1 < _cols && j <= j1; j++)
				{
					_rightCross[(j * _cols) + i]++;
				}
			}

			var i0 = First(gx, left);
			var i1 = Last(gx, right);
			foreach (var y in (double[])[top, bottom])
			{
				var j = First(gy, y) - 1;
				for (var i = i0; j >= 0 && j + 1 < _rows && i <= i1; i++)
				{
					_downCross[(j * _cols) + i]++;
				}
			}
		}
	}

	/// <summary>The states the searches took off their queues since it was last set to 0.</summary>
	public static long Popped { get; set; }

	/// <summary>Spike: the scale of the distance estimate for a bundled line. 0.3 never overestimates, and 1 searches less.</summary>
	public static double BundleEstimate { get; set; } = 1.0;

	public int Cells => _cols * _rows;

	/// <summary>The grid line across nearest <paramref name="y"/> that lies between <paramref name="low"/> and <paramref name="high"/>.</summary>
	public double NearestY(double y, double low, double high) => Nearest(_gy, y, low, high);

	/// <summary>The grid line along nearest <paramref name="x"/> that lies between <paramref name="low"/> and <paramref name="high"/>.</summary>
	public double NearestX(double x, double low, double high) => Nearest(_gx, x, low, high);

	private static double Nearest(List<double> lines, double value, double low, double high)
	{
		var best = value;
		var distance = double.MaxValue;
		foreach (var line in lines)
		{
			if (line > low && line < high && Math.Abs(line - value) < distance)
			{
				distance = Math.Abs(line - value);
				best = line;
			}
		}

		return best;
	}

	private static long Key(double value) => (long)Math.Round(value * 1000);

	private static void Wall(int[] walls, int at, int k) => walls[at] = walls[at] == None ? k : Many;

	/// <summary>The index of the first line after <paramref name="value"/>.</summary>
	private static int First(List<double> lines, double value)
	{
		int low = 0, high = lines.Count;
		while (low < high)
		{
			var mid = (low + high) / 2;
			if (lines[mid] > value)
			{
				high = mid;
			}
			else
			{
				low = mid + 1;
			}
		}

		return low;
	}

	/// <summary>The index of the last line before <paramref name="value"/>.</summary>
	private static int Last(List<double> lines, double value)
	{
		int low = -1, high = lines.Count - 1;
		while (low < high)
		{
			var mid = (low + high + 1) / 2;
			if (lines[mid] < value)
			{
				low = mid;
			}
			else
			{
				high = mid - 1;
			}
		}

		return low;
	}

	/// <summary>Spike: how far beyond the box of a line's two ends the search may go, or 0 for no limit.</summary>
	public static double Window { get; set; }

	public List<LayoutPoint> Route(double sx, double sy, double tx, double ty, int source, int target, int owner, bool bundle, double turn, double cross)
	{
		if (Window > 0)
		{
			var near = Search(sx, sy, tx, ty, source, target, owner, bundle, turn, cross, Window);
			if (near is not null)
			{
				return near;
			}
		}

		return Search(sx, sy, tx, ty, source, target, owner, bundle, turn, cross, 0) ?? [new LayoutPoint(sx, sy), new LayoutPoint(tx, ty)];
	}

	private List<LayoutPoint>? Search(double sx, double sy, double tx, double ty, int source, int target, int owner, bool bundle, double turn, double cross, double window)
	{
		var minX = window > 0 ? Math.Min(sx, tx) - window : double.MinValue;
		var maxX = window > 0 ? Math.Max(sx, tx) + window : double.MaxValue;
		var minY = window > 0 ? Math.Min(sy, ty) - window : double.MinValue;
		var maxY = window > 0 ? Math.Max(sy, ty) + window : double.MaxValue;
		if (!_xIndex.TryGetValue(Key(sx), out var si) || !_yIndex.TryGetValue(Key(sy), out var sj) || !_xIndex.TryGetValue(Key(tx), out var ti) || !_yIndex.TryGetValue(Key(ty), out var tj))
		{
			return [new LayoutPoint(sx, sy), new LayoutPoint(tx, ty)];
		}

		_generation++;
		_queue.Clear();

		// The estimate is the distance left, scaled down for a bundle, whose shared lanes cost 0.3 of their length.
		var factor = bundle ? BundleEstimate : 1.0;
		var goalX = _gx[ti];
		var goalY = _gy[tj];
		var first = ((sj * _cols) + si) * 3;
		_best[first] = 0;
		_back[first] = -1;
		_seen[first] = _generation;
		_queue.Enqueue(first, factor * (Math.Abs(_gx[si] - goalX) + Math.Abs(_gy[sj] - goalY)));
		var found = -1;
		while (_queue.TryDequeue(out var current, out var priority))
		{
			var cost = _best[current];
			var cell = current / 3;
			var dir = current % 3;
			var i = cell % _cols;
			var j = cell / _cols;
			if (priority > cost + (factor * (Math.Abs(_gx[i] - goalX) + Math.Abs(_gy[j] - goalY))) + 1e-6)
			{
				continue;
			}

			Popped++;
			if (i == ti && j == tj)
			{
				found = current;
				break;
			}

			for (var d = 0; d < 4; d++)
			{
				var ni = i + (d == 0 ? 1 : d == 1 ? -1 : 0);
				var nj = j + (d == 2 ? 1 : d == 3 ? -1 : 0);
				if (ni < 0 || nj < 0 || ni >= _cols || nj >= _rows || _gx[ni] < minX || _gx[ni] > maxX || _gy[nj] < minY || _gy[nj] > maxY)
				{
					continue;
				}

				var horizontal = d < 2;
				var slot = horizontal ? (j * _cols) + Math.Min(i, ni) : (Math.Min(j, nj) * _cols) + i;
				var wall = horizontal ? _rightWall[slot] : _downWall[slot];
				if (wall == Many || (wall >= 0 && wall != source && wall != target))
				{
					continue;
				}

				var length = horizontal ? Math.Abs(_gx[ni] - _gx[i]) : Math.Abs(_gy[nj] - _gy[j]);
				var nd = horizontal ? 1 : 2;
				var step = length + (dir != 0 && dir != nd ? turn : 0) + (cross * (horizontal ? _rightCross[slot] : _downCross[slot]));
				var user = horizontal ? _rightUse[slot] : _downUse[slot];
				if (user != 0)
				{
					step += bundle && user == owner ? -0.7 * length : length + 40;
				}

				var next = (((nj * _cols) + ni) * 3) + nd;
				var total = cost + step;
				if (_seen[next] != _generation || total < _best[next] - 1e-9)
				{
					_seen[next] = _generation;
					_best[next] = total;
					_back[next] = current;
					_queue.Enqueue(next, total + (factor * (Math.Abs(_gx[ni] - goalX) + Math.Abs(_gy[nj] - goalY))));
				}
			}
		}

		if (found < 0)
		{
			return null;
		}

		var path = new List<LayoutPoint>();
		for (var at = found; at >= 0; at = _back[at])
		{
			var c = at / 3;
			path.Add(new LayoutPoint(_gx[c % _cols], _gy[c / _cols]));
		}

		path.Reverse();
		var result = new List<LayoutPoint>();
		foreach (var p in path)
		{
			if (result.Count >= 2)
			{
				var a = result[^2];
				var b = result[^1];
				if ((Math.Abs(a.X - b.X) < Eps && Math.Abs(b.X - p.X) < Eps) || (Math.Abs(a.Y - b.Y) < Eps && Math.Abs(b.Y - p.Y) < Eps))
				{
					result[^1] = p;
					continue;
				}
			}

			result.Add(p);
		}

		return result;
	}

	/// <summary>Marks the grid steps a route runs along as used by <paramref name="owner"/>.</summary>
	public void Mark(List<LayoutPoint> route, int owner)
	{
		for (var k = 0; k + 1 < route.Count; k++)
		{
			var a = route[k];
			var b = route[k + 1];
			if (Math.Abs(a.Y - b.Y) < Eps && _yIndex.TryGetValue(Key(a.Y), out var j) && _xIndex.TryGetValue(Key(Math.Min(a.X, b.X)), out var i0) && _xIndex.TryGetValue(Key(Math.Max(a.X, b.X)), out var i1))
			{
				for (var i = i0; i < i1; i++)
				{
					var at = (j * _cols) + i;
					_rightUse[at] = _rightUse[at] == 0 ? owner : _rightUse[at];
				}
			}
			else if (Math.Abs(a.X - b.X) < Eps && _xIndex.TryGetValue(Key(a.X), out var x) && _yIndex.TryGetValue(Key(Math.Min(a.Y, b.Y)), out var j0) && _yIndex.TryGetValue(Key(Math.Max(a.Y, b.Y)), out var j1))
			{
				for (var jj = j0; jj < j1; jj++)
				{
					var at = (jj * _cols) + x;
					_downUse[at] = _downUse[at] == 0 ? owner : _downUse[at];
				}
			}
		}
	}
}
