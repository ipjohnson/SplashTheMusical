namespace LayoutResearch;

enum SiblingOrder
{
	/// <summary>The order the author first wrote the children in.</summary>
	Declared,

	/// <summary>By id, which is arbitrary with respect to the author.</summary>
	ById,

	/// <summary>The largest subtree in the middle and smaller ones alternating outward.</summary>
	HeavyMiddle,

	/// <summary>Declared order, except that an only child with children of its own moves to the middle of its siblings.</summary>
	ContinuingMiddle,
}

enum ParentPlace
{
	/// <summary>Midway between its first and last child.</summary>
	Centred,

	/// <summary>In line with its first child.</summary>
	OverFirst,

	/// <summary>In line with the child that has the most nodes below it.</summary>
	OverHeaviest,

	/// <summary>In line with the one child that has children of its own, when exactly one has. Centred otherwise.</summary>
	Spine,
}

/// <summary>
/// One variant of the tree path. Each rule is a switch, so the scorer and the sheet compare a rule on against off.
/// The owner's picks so far: ports of their own over a shared trunk, and a parent in line with its one continuing
/// child, with that child in the middle of its siblings.
/// </summary>
sealed record Options(string Name, SiblingOrder Order, ParentPlace Parent, bool SharedTrunk)
{
	public double NodeGap { get; init; } = 40;

	public double RankGap { get; init; } = 50;

	public double Pitch { get; init; } = 10;
}

readonly record struct Point(double X, double Y);

/// <summary>An edge's trace from its source to its target. <see cref="Owner"/> is the node whose port the trace shares with its siblings.</summary>
sealed record Route(int Edge, int Owner, List<Point> Points);

sealed record LabelBox(int Edge, double X, double Y, double Width, double Height);

/// <summary>The frame of a group, by its top left corner.</summary>
sealed record Frame(string Label, double X, double Y, double Width, double Height);

sealed class Drawing
{
	/// <summary>The centre of each node.</summary>
	public required double[] X;

	public required double[] Y;

	public required List<Route> Routes;

	public required List<LabelBox> Labels;

	public List<Frame> Frames = [];

	public double Width;

	public double Height;
}

/// <summary>
/// The tree path. Places a rooted forest as tidy trees and routes its edges as orthogonal traces. A tree has no
/// crossing by construction and needs no search, and 56% of real flowcharts are forests. The placement follows Reingold and
/// Tilford, "Tidier drawings of trees", 1981, in its contour form: each subtree keeps the leftmost and rightmost extent
/// of every level, and siblings are pushed apart until no level overlaps. Node sizes vary, so a contour holds extents
/// and not positions. The routing and the switches are our own.
/// </summary>
static class TreeLayout
{
	public static Drawing Layout(Diagram d, Forest f, Options o)
	{
		var n = d.Nodes.Count;
		var horizontal = d.Horizontal;

		// Flow coordinates: c runs across the flow and t along it. Breadth and depth are a node's extents on them.
		var breadth = new double[n];
		var depth = new double[n];
		var labelBreadth = new double[n];
		var labelDepth = new double[n];
		var effective = new double[n];
		for (var i = 0; i < n; i++)
		{
			breadth[i] = horizontal ? d.Nodes[i].Height : d.Nodes[i].Width;
			depth[i] = horizontal ? d.Nodes[i].Width : d.Nodes[i].Height;
			if (f.ParentEdge[i] >= 0 && d.Edges[f.ParentEdge[i]].Label.Length > 0)
			{
				var e = d.Edges[f.ParentEdge[i]];
				labelBreadth[i] = horizontal ? e.LabelHeight : e.LabelWidth;
				labelDepth[i] = horizontal ? e.LabelWidth : e.LabelHeight;
			}

			effective[i] = Math.Max(breadth[i], labelBreadth[i]);
		}

		var size = new int[n];
		var level = new int[n];
		var kids = new List<int>[n];
		var rel = new double[n];
		var c = new double[n];
		var t = new double[n];
		var port = new double[n];
		var track = new int[n];
		var points = new List<Point>?[n];
		var labelAt = new Point?[n];

		void Measure(int v, int lvl)
		{
			level[v] = lvl;
			size[v] = 1;
			foreach (var k in f.Children[v])
			{
				Measure(k, lvl + 1);
				size[v] += size[k];
			}

			kids[v] = Ordered(d, f.Children[v], size, o.Order);
		}

		List<(double Min, double Max)> Place(int v)
		{
			var own = (-effective[v] / 2, effective[v] / 2);
			var ks = kids[v];
			if (ks.Count == 0)
			{
				return [own];
			}

			var offsets = new double[ks.Count];
			List<(double Min, double Max)> merged = [];
			for (var i = 0; i < ks.Count; i++)
			{
				var contour = Place(ks[i]);
				var shift = 0.0;
				if (i > 0)
				{
					shift = double.NegativeInfinity;
					for (var l = 0; l < Math.Min(merged.Count, contour.Count); l++)
					{
						shift = Math.Max(shift, merged[l].Max - contour[l].Min + o.NodeGap);
					}
				}

				offsets[i] = shift;
				for (var l = 0; l < contour.Count; l++)
				{
					var extent = (Min: contour[l].Min + shift, Max: contour[l].Max + shift);
					if (l < merged.Count)
					{
						merged[l] = (Math.Min(merged[l].Min, extent.Min), Math.Max(merged[l].Max, extent.Max));
					}
					else
					{
						merged.Add(extent);
					}
				}
			}

			var heaviest = 0;
			for (var i = 1; i < ks.Count; i++)
			{
				if (size[ks[i]] > size[ks[heaviest]])
				{
					heaviest = i;
				}
			}

			var continuing = -1;
			var continuingCount = 0;
			for (var i = 0; i < ks.Count; i++)
			{
				if (size[ks[i]] > 1)
				{
					continuing = i;
					continuingCount++;
				}
			}

			// With a port of its own, the child sits under its port and not under the parent's centre.
			var centre = (offsets[0] + offsets[^1]) / 2;
			var p = o.Parent switch
			{
				ParentPlace.Centred => centre,
				ParentPlace.OverFirst => offsets[0],
				ParentPlace.Spine => continuingCount == 1 ? offsets[continuing] - (continuing - (ks.Count - 1) / 2.0) * Spread(o, breadth[v], ks.Count) : centre,
				_ => offsets[heaviest],
			};
			for (var i = 0; i < ks.Count; i++)
			{
				rel[ks[i]] = offsets[i] - p;
			}

			var result = new List<(double Min, double Max)>(merged.Count + 1) { own };
			foreach (var m in merged)
			{
				result.Add((m.Min - p, m.Max - p));
			}

			return result;
		}

		var roots = new List<int>(f.Roots);
		roots.Sort((a, b) => FirstDeclared(d, f, a).CompareTo(FirstDeclared(d, f, b)) is var cmp and not 0 ? cmp : a.CompareTo(b));

		var offset = 0.0;
		var total = 0.0;
		foreach (var root in roots)
		{
			Measure(root, 0);
			var contour = Place(root);
			var members = new List<int>();
			void Walk(int v, double at)
			{
				c[v] = at;
				members.Add(v);
				foreach (var k in kids[v])
				{
					Walk(k, at + rel[k]);
				}
			}

			Walk(root, 0);
			var min = double.PositiveInfinity;
			var max = double.NegativeInfinity;
			foreach (var extent in contour)
			{
				min = Math.Min(min, extent.Min);
				max = Math.Max(max, extent.Max);
			}

			// Ports and tracks.
			var levels = contour.Count;
			var levelDepth = new double[levels];
			var tracks = new int[levels];
			var labelZone = new double[levels];
			foreach (var v in members)
			{
				levelDepth[level[v]] = Math.Max(levelDepth[level[v]], depth[v]);
				if (labelDepth[v] > 0)
				{
					labelZone[level[v] - 1] = Math.Max(labelZone[level[v] - 1], labelDepth[v] + 8);
				}
			}

			foreach (var v in members)
			{
				var ks = kids[v];
				var m = ks.Count;
				if (m == 0)
				{
					continue;
				}

				var spread = Spread(o, breadth[v], m);
				var left = 0;
				var right = 0;
				for (var i = 0; i < m; i++)
				{
					port[ks[i]] = c[v] + (i - (m - 1) / 2.0) * spread;
					track[ks[i]] = -1;
				}

				for (var i = 0; i < m; i++)
				{
					if (c[ks[i]] < port[ks[i]] - 0.5)
					{
						track[ks[i]] = o.SharedTrunk ? 0 : left;
						left++;
					}
				}

				for (var i = m - 1; i >= 0; i--)
				{
					if (c[ks[i]] > port[ks[i]] + 0.5)
					{
						track[ks[i]] = o.SharedTrunk ? 0 : right;
						right++;
					}
				}

				var needed = o.SharedTrunk ? Math.Min(1, left + right) : Math.Max(left, right);
				tracks[level[v]] = Math.Max(tracks[level[v]], needed);
			}

			var levelStart = new double[levels];
			for (var l = 1; l < levels; l++)
			{
				levelStart[l] = levelStart[l - 1] + levelDepth[l - 1] + o.RankGap + Math.Max(tracks[l - 1] - 1, 0) * o.Pitch + labelZone[l - 1];
			}

			var componentDepth = levelStart[levels - 1] + levelDepth[levels - 1];
			foreach (var v in members)
			{
				c[v] += offset - min;
				t[v] = levelStart[level[v]] + levelDepth[level[v]] / 2;
			}

			foreach (var v in members)
			{
				var p = f.Parent[v];
				if (p < 0)
				{
					continue;
				}

				port[v] += offset - min;
				var from = t[p] + depth[p] / 2;
				var to = t[v] - depth[v] / 2;
				if (track[v] < 0)
				{
					points[v] = [new Point(port[v], from), new Point(port[v], to)];
				}
				else
				{
					var at = levelStart[level[p]] + levelDepth[level[p]] + o.RankGap / 2 + track[v] * o.Pitch;
					points[v] = [new Point(port[v], from), new Point(port[v], at), new Point(c[v], at), new Point(c[v], to)];
				}

				if (labelDepth[v] > 0)
				{
					labelAt[v] = new Point(c[v], levelStart[level[v]] - 10 - labelDepth[v] / 2);
				}
			}

			if (f.Inward[root])
			{
				foreach (var v in members)
				{
					t[v] = componentDepth - t[v];
					if (points[v] is { } list)
					{
						for (var i = 0; i < list.Count; i++)
						{
							list[i] = new Point(list[i].X, componentDepth - list[i].Y);
						}

						list.Reverse();
					}

					if (labelAt[v] is { } at)
					{
						labelAt[v] = new Point(at.X, componentDepth - at.Y);
					}
				}
			}

			offset += max - min + o.NodeGap * 1.5;
			total = Math.Max(total, componentDepth);
		}

		var across = Math.Max(0, offset - o.NodeGap * 1.5);
		Point Page(Point p)
		{
			var along = d.Reversed ? total - p.Y : p.Y;
			return horizontal ? new Point(along, p.X) : new Point(p.X, along);
		}

		var drawing = new Drawing
		{
			X = new double[n],
			Y = new double[n],
			Routes = [],
			Labels = [],
			Width = horizontal ? total : across,
			Height = horizontal ? across : total,
		};
		for (var v = 0; v < n; v++)
		{
			var at = Page(new Point(c[v], t[v]));
			drawing.X[v] = at.X;
			drawing.Y[v] = at.Y;
			if (points[v] is { } list)
			{
				var route = new List<Point>(list.Count);
				foreach (var p in list)
				{
					route.Add(Page(p));
				}

				drawing.Routes.Add(new Route(f.ParentEdge[v], f.Parent[v], route));
			}

			if (labelAt[v] is { } label)
			{
				var e = d.Edges[f.ParentEdge[v]];
				var centre = Page(label);
				drawing.Labels.Add(new LabelBox(f.ParentEdge[v], centre.X, centre.Y, e.LabelWidth, e.LabelHeight));
			}
		}

		return drawing;
	}

	/// <summary>The distance between two neighbouring ports on a parent's side, or 0 when its children share one port.</summary>
	private static double Spread(Options o, double breadth, int children) =>
		o.SharedTrunk || children == 1 ? 0 : Math.Min(20, Math.Max(0, (breadth - 20) / (children - 1)));

	private static int FirstDeclared(Diagram d, Forest f, int root)
	{
		var best = int.MaxValue;
		var stack = new Stack<int>();
		stack.Push(root);
		while (stack.Count > 0)
		{
			var v = stack.Pop();
			if (d.Nodes[v].Declared >= 0)
			{
				best = Math.Min(best, d.Nodes[v].Declared);
			}

			foreach (var k in f.Children[v])
			{
				stack.Push(k);
			}
		}

		return best;
	}

	private static List<int> Ordered(Diagram d, List<int> children, int[] size, SiblingOrder order)
	{
		var list = new List<int>(children);
		int ByDeclared(int a, int b)
		{
			var x = d.Nodes[a].Declared < 0 ? int.MaxValue : d.Nodes[a].Declared;
			var y = d.Nodes[b].Declared < 0 ? int.MaxValue : d.Nodes[b].Declared;
			return x != y ? x.CompareTo(y) : a.CompareTo(b);
		}

		switch (order)
		{
			case SiblingOrder.Declared:
				list.Sort(ByDeclared);
				return list;
			case SiblingOrder.ById:
				list.Sort((a, b) => string.CompareOrdinal(d.Nodes[a].Id, d.Nodes[b].Id) is var cmp and not 0 ? cmp : a.CompareTo(b));
				return list;
			case SiblingOrder.ContinuingMiddle:
				list.Sort(ByDeclared);
				var only = -1;
				foreach (var k in list)
				{
					if (size[k] > 1)
					{
						only = only == -1 ? k : -2;
					}
				}

				if (only >= 0)
				{
					list.Remove(only);
					list.Insert(list.Count / 2, only);
				}

				return list;
			default:
				list.Sort((a, b) => size[a] != size[b] ? size[b].CompareTo(size[a]) : ByDeclared(a, b));
				var result = new LinkedList<int>();
				for (var i = 0; i < list.Count; i++)
				{
					if (i % 2 == 0)
					{
						result.AddLast(list[i]);
					}
					else
					{
						result.AddFirst(list[i]);
					}
				}

				return [.. result];
		}
	}
}
