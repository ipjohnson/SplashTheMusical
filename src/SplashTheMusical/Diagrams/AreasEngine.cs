namespace SplashTheMusical.Diagrams;

/// <summary>
/// Spike for the collapse prototype: what an <see cref="AreasEngine"/> keeps of each level between two layouts of one
/// source, so a level whose items change size pushes its other items instead of being laid out again.
/// </summary>
internal sealed class AreasState
{
	public Dictionary<string, AreaLevel> Levels { get; } = new(StringComparer.Ordinal);
}

/// <summary>One level: the members of one group, or the top of the diagram, as dread placed them and as pushed since.</summary>
internal sealed class AreaLevel
{
	public Dictionary<string, AreaItem> Items { get; } = new(StringComparer.Ordinal);

	/// <summary>Dread's route between two items, by their ids, in the coordinates of the items' base places.</summary>
	public Dictionary<(string, string), List<LayoutPoint>> Routes { get; } = [];

	/// <summary>Dread's place of each label of an edge between two items, by the edge's id and the label's index.</summary>
	public Dictionary<(string, int), LayoutPoint> Labels { get; } = [];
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
internal sealed class AreasEngine(AreasState state, Func<Dictionary<string, int>, DreadVariant> variant, double spacing) : ILayoutEngine
{
	private const string Top = "";
	private const double Eps = 0.5;

	public string Name => GraphLayoutChoice.Dread;

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		var run = new Run(graph, state, variant, spacing);
		run.Lay(Top);
		var (width, height) = run.Extent(Top);
		run.Place(Top, 0, 0);
		run.Route();
		graph.Width = width;
		graph.Height = height;
	}

	private sealed class Run(LayoutGraph graph, AreasState state, Func<Dictionary<string, int>, DreadVariant> variant, double spacing)
	{
		private readonly Dictionary<string, List<string>> _members = Members(graph);
		private readonly Dictionary<string, int> _nodeIndex = Index(graph);
		private readonly Dictionary<string, int> _groupIndex = GroupIndex(graph);
		private readonly Dictionary<string, (double X, double Y)> _origin = new(StringComparer.Ordinal);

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
			}

			if (state.Levels.TryGetValue(level, out var kept) && SameItems(kept, sizes))
			{
				Push(kept, sizes);
				return;
			}

			state.Levels[level] = Fresh(level, sizes);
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
			foreach (var edge in graph.Edges)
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
					between = Elbow(boxA, boxB);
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
