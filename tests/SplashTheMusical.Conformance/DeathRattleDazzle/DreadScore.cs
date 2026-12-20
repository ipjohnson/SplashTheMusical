using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Conformance.DeathRattleDazzle;

/// <summary>
/// The scores of the research code's <c>Scorer.cs</c>, from ipjohnson/SplashTheMusical#824, of one finished drawing of a
/// <see cref="DreadInput"/>. Each is reported apart and never summed, because they pull against each other. The gate is
/// <see cref="Tests.Layout.DeathRattleDazzle.DreadGate"/>, which the caller measures beside it.
/// </summary>
/// <remarks>
/// <para>
/// It reads only geometry, so it scores the drawing STM draws, which <see cref="DreadCorpusTests.Drawn"/> gives, and the
/// engine's own <see cref="DreadResult"/> alike. A node is its box, an invisible edge is not drawn and is not scored, and
/// the tolerance is the research code's 0.01.
/// </para>
/// <para>
/// Where this differs from the research code. A bend is a point where a trace turns, so a point on a straight run is no
/// bend. The research code counts every inner point, which was the same thing on its traces. Crossings and bends are
/// counted per pair, as the research code counts them, and as drawn, where the crossings at one point are one crossing
/// and the bends at one point are one bend. The research code measures sibling order on trees, and here the siblings of
/// a node are the nodes its edges lead to on any graph, in their declared order, which is their index. The end of an edge
/// on a group is the centre of the group's frame.
/// </para>
/// </remarks>
internal sealed class DreadScore
{
	private const double Eps = 0.01;

	/// <summary>Visible edges with a route of two points or more.</summary>
	public int Edges { get; private set; }

	/// <summary>Pairs of segments of two edges that cross at a point inside both.</summary>
	public int Crossings { get; private set; }

	/// <summary>The points where segments of two edges cross, each counted once however many cross there.</summary>
	public int CrossingsDrawn { get; private set; }

	/// <summary>The points where a trace turns, over every trace.</summary>
	public int Bends { get; private set; }

	/// <summary>The points where a trace turns, each counted once however many traces turn there.</summary>
	public int BendsDrawn { get; private set; }

	/// <summary>Edges whose target's centre is not further along the diagram's direction than their source's.</summary>
	public int AgainstFlow { get; private set; }

	/// <summary>The length of every trace, summed.</summary>
	public double Length { get; private set; }

	/// <summary>The length of line drawn: on each horizontal and vertical line, a stretch several traces share counts once.</summary>
	public double Ink { get; private set; }

	public double Width { get; private set; }

	public double Height { get; private set; }

	public double Area => Width * Height;

	/// <summary>The nodes' own area, the sum of their boxes.</summary>
	public double NodeArea { get; private set; }

	/// <summary>Edges whose trace does not turn.</summary>
	public int StraightEdges { get; private set; }

	/// <summary>Visible edges with a placed label.</summary>
	public int LabelledEdges { get; private set; }

	/// <summary>Of <see cref="LabelledEdges"/>, those with a label that touches a node, another edge's trace or another label.</summary>
	public int LabelsTouching { get; private set; }

	public int SiblingPairs { get; private set; }

	public int SiblingPairsInDeclaredOrder { get; private set; }

	private readonly record struct Segment(double Ax, double Ay, double Bx, double By, int Edge)
	{
		public bool Horizontal => Math.Abs(Ay - By) < Eps;

		public bool Vertical => Math.Abs(Ax - Bx) < Eps;

		public double MinX => Math.Min(Ax, Bx);

		public double MaxX => Math.Max(Ax, Bx);

		public double MinY => Math.Min(Ay, By);

		public double MaxY => Math.Max(Ay, By);
	}

	public static DreadScore Measure(DreadInput input, DreadResult result)
	{
		var score = new DreadScore { Width = result.Width, Height = result.Height };
		var n = input.NodeCount;
		for (var v = 0; v < n; v++)
		{
			score.NodeArea += result.NodeWidth[v] * result.NodeHeight[v];
		}

		var horizontal = input.Direction is DreadDirection.LeftToRight or DreadDirection.RightToLeft;
		var reversed = input.Direction is DreadDirection.BottomToTop or DreadDirection.RightToLeft;
		var segments = new List<Segment>();
		var bendsAt = new HashSet<(long, long)>();
		for (var e = 0; e < input.EdgeCount; e++)
		{
			if (!Drawn(input, result, e))
			{
				continue;
			}

			score.Edges++;
			var turns = 0;
			var count = result.RouteLength[e];
			var (lastX, lastY) = (result.PointX(e, 0), result.PointY(e, 0));
			var (dirX, dirY) = (0.0, 0.0);
			for (var i = 1; i < count; i++)
			{
				var (x, y) = (result.PointX(e, i), result.PointY(e, i));
				var (dx, dy) = (x - lastX, y - lastY);
				if (Math.Abs(dx) + Math.Abs(dy) < Eps)
				{
					continue;
				}

				segments.Add(new Segment(lastX, lastY, x, y, e));
				score.Length += Math.Abs(dx) + Math.Abs(dy);
				var length = Math.Sqrt((dx * dx) + (dy * dy));
				(dx, dy) = (dx / length, dy / length);
				if ((dirX != 0 || dirY != 0) && (Math.Abs((dirX * dy) - (dirY * dx)) > 1e-6 || (dirX * dx) + (dirY * dy) < 0))
				{
					turns++;
					bendsAt.Add(Key(lastX, lastY));
				}

				(dirX, dirY, lastX, lastY) = (dx, dy, x, y);
			}

			score.Bends += turns;
			if (turns == 0)
			{
				score.StraightEdges++;
			}

			var (sx, sy) = End(input, result, input.EdgeSource[e], input.EdgeSourceGroup[e]);
			var (tx, ty) = End(input, result, input.EdgeTarget[e], input.EdgeTargetGroup[e]);
			var along = horizontal ? tx - sx : ty - sy;
			if ((reversed ? -along : along) <= Eps)
			{
				score.AgainstFlow++;
			}
		}

		score.BendsDrawn = bendsAt.Count;
		var crossingsAt = new HashSet<(long, long)>();
		for (var i = 0; i < segments.Count; i++)
		{
			for (var j = i + 1; j < segments.Count; j++)
			{
				var a = segments[i];
				var b = segments[j];
				if (a.Edge != b.Edge && Overlap(a, b) <= Eps && Crossing(a, b) is { } at)
				{
					score.Crossings++;
					crossingsAt.Add(Key(at.X, at.Y));
				}
			}
		}

		score.CrossingsDrawn = crossingsAt.Count;
		score.Ink = Union(segments);
		MeasureLabels(input, result, segments, score);
		MeasureSiblings(input, result, horizontal, score);
		return score;
	}

	/// <summary>
	/// How far the other nodes move when the last-declared leaf is taken out and the rest laid out again, as the research
	/// code measures it: the share of nodes that move more than half a pixel against the first-declared node, and their
	/// mean move. A leaf is a node with one edge, to another node. Null when the graph has under three nodes or no leaf.
	/// </summary>
	/// <param name="graph">The laid-out graph.</param>
	/// <param name="layout">Lays out a graph in place, as the drawing being scored was laid out.</param>
	public static (double Share, double Mean)? Stability(LayoutGraph graph, Action<LayoutGraph> layout)
	{
		var n = graph.Nodes.Count;
		if (n < 3)
		{
			return null;
		}

		var degree = new int[n];
		var neighbourIsNode = new bool[n];
		foreach (var edge in graph.Edges)
		{
			if (edge.Source >= 0 && edge.Source == edge.Target)
			{
				degree[edge.Source] += 2;
				continue;
			}

			if (edge.Source >= 0)
			{
				degree[edge.Source]++;
				neighbourIsNode[edge.Source] = edge.Target >= 0;
			}

			if (edge.Target >= 0)
			{
				degree[edge.Target]++;
				neighbourIsNode[edge.Target] = edge.Source >= 0;
			}
		}

		var leaf = -1;
		for (var v = n - 1; v >= 0 && leaf < 0; v--)
		{
			if (degree[v] == 1 && neighbourIsNode[v])
			{
				leaf = v;
			}
		}

		if (leaf < 0)
		{
			return null;
		}

		var smaller = Without(graph, leaf, out var map);
		layout(smaller);
		var anchor = leaf == 0 ? 1 : 0;
		var moved = 0;
		var sum = 0.0;
		var count = 0;
		for (var v = 0; v < n; v++)
		{
			if (v == leaf || v == anchor)
			{
				continue;
			}

			var dx = (smaller.Nodes[map[v]].X - smaller.Nodes[map[anchor]].X) - (graph.Nodes[v].X - graph.Nodes[anchor].X);
			var dy = (smaller.Nodes[map[v]].Y - smaller.Nodes[map[anchor]].Y) - (graph.Nodes[v].Y - graph.Nodes[anchor].Y);
			var distance = Math.Sqrt((dx * dx) + (dy * dy));
			count++;
			sum += distance;
			if (distance > 0.5)
			{
				moved++;
			}
		}

		return count == 0 ? null : ((double)moved / count, sum / count);
	}

	/// <summary>A copy of the inputs of <paramref name="graph"/> without node <paramref name="leaf"/> and its edges, and each old node's new index.</summary>
	internal static LayoutGraph Without(LayoutGraph graph, int leaf, out int[] map)
	{
		map = new int[graph.Nodes.Count];
		var copy = new LayoutGraph { Direction = graph.Direction, NodeSpacing = graph.NodeSpacing, RankSpacing = graph.RankSpacing };
		for (var v = 0; v < graph.Nodes.Count; v++)
		{
			map[v] = v == leaf ? -1 : copy.Nodes.Count;
			if (v != leaf)
			{
				var node = graph.Nodes[v];
				copy.Nodes.Add(new LayoutNode { Id = node.Id, Width = node.Width, Height = node.Height, Group = node.Group, Outline = node.Outline });
			}
		}

		foreach (var group in graph.Groups)
		{
			var nodes = new List<int>();
			foreach (var v in group.Nodes)
			{
				if (v != leaf)
				{
					nodes.Add(map[v]);
				}
			}

			copy.Groups.Add(new LayoutGroup
			{
				Id = group.Id,
				Group = group.Group,
				Nodes = nodes,
				Groups = [.. group.Groups],
				LabelWidth = group.LabelWidth,
				LabelHeight = group.LabelHeight,
				Padding = group.Padding,
				Direction = group.Direction,
			});
		}

		foreach (var edge in graph.Edges)
		{
			if (edge.Source == leaf || edge.Target == leaf)
			{
				continue;
			}

			var labels = new List<LayoutLabel>();
			foreach (var label in edge.Labels)
			{
				labels.Add(new LayoutLabel { Placement = label.Placement, Width = label.Width, Height = label.Height });
			}

			copy.Edges.Add(new LayoutEdge
			{
				Id = edge.Id,
				Source = edge.Source >= 0 ? map[edge.Source] : -1,
				Target = edge.Target >= 0 ? map[edge.Target] : -1,
				SourceGroup = edge.SourceGroup,
				TargetGroup = edge.TargetGroup,
				MinLength = edge.MinLength,
				Invisible = edge.Invisible,
				Line = edge.Line,
				SourceMarker = edge.SourceMarker,
				TargetMarker = edge.TargetMarker,
				Labels = labels,
			});
		}

		foreach (var pair in graph.SameRank)
		{
			if (pair.First != leaf && pair.Second != leaf)
			{
				copy.SameRank.Add(new LayoutNodePair(map[pair.First], map[pair.Second]));
			}
		}

		return copy;
	}

	private static void MeasureLabels(DreadInput input, DreadResult result, List<Segment> segments, DreadScore score)
	{
		var labels = input.EdgeCount * DreadInput.LabelSlots;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			if (!Drawn(input, result, e))
			{
				continue;
			}

			var placed = false;
			var touches = false;
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = (e * DreadInput.LabelSlots) + slot;
				if (!Judged(input, result, label))
				{
					continue;
				}

				placed = true;
				var (x, y, width, height) = (result.LabelX[label], result.LabelY[label], input.LabelWidth[label], input.LabelHeight[label]);
				for (var v = 0; v < input.NodeCount && !touches; v++)
				{
					touches = Overlap(x, y, width, height, result.NodeX[v], result.NodeY[v], result.NodeWidth[v], result.NodeHeight[v]);
				}

				for (var other = 0; other < labels && !touches; other++)
				{
					touches = other != label && Judged(input, result, other)
						&& Overlap(x, y, width, height, result.LabelX[other], result.LabelY[other], input.LabelWidth[other], input.LabelHeight[other]);
				}

				foreach (var segment in segments)
				{
					if (touches)
					{
						break;
					}

					touches = segment.Edge != e && Hits(segment, x, y, width, height);
				}
			}

			if (placed)
			{
				score.LabelledEdges++;
				if (touches)
				{
					score.LabelsTouching++;
				}
			}
		}
	}

	private static void MeasureSiblings(DreadInput input, DreadResult result, bool horizontal, DreadScore score)
	{
		var children = new List<int>();
		for (var v = 0; v < input.NodeCount; v++)
		{
			children.Clear();
			for (var e = 0; e < input.EdgeCount; e++)
			{
				var target = input.EdgeTarget[e];
				if (input.EdgeSource[e] == v && !input.EdgeInvisible[e] && target >= 0 && target != v && !children.Contains(target))
				{
					children.Add(target);
				}
			}

			for (var i = 0; i < children.Count; i++)
			{
				for (var j = i + 1; j < children.Count; j++)
				{
					var first = Math.Min(children[i], children[j]);
					var second = Math.Max(children[i], children[j]);
					score.SiblingPairs++;
					if (horizontal ? result.NodeY[first] < result.NodeY[second] : result.NodeX[first] < result.NodeX[second])
					{
						score.SiblingPairsInDeclaredOrder++;
					}
				}
			}
		}
	}

	private static bool Drawn(DreadInput input, DreadResult result, int e) => !input.EdgeInvisible[e] && result.RouteLength[e] >= 2;

	private static bool Judged(DreadInput input, DreadResult result, int label) =>
		input.LabelShown[label] && result.LabelPlaced[label] && !input.EdgeInvisible[label / DreadInput.LabelSlots];

	private static (double X, double Y) End(DreadInput input, DreadResult result, int node, int group) =>
		node >= 0 ? (result.NodeX[node], result.NodeY[node])
		: group >= 0 ? (result.GroupLeft[group] + (result.GroupWidth[group] / 2), result.GroupTop[group] + (result.GroupHeight[group] / 2))
		: (0, 0);

	private static (long, long) Key(double x, double y) => ((long)Math.Round(x * 100), (long)Math.Round(y * 100));

	/// <summary>The length of line drawn: the union of the segments on each horizontal and each vertical line.</summary>
	private static double Union(List<Segment> segments)
	{
		var lines = new Dictionary<(bool Horizontal, long At), List<(double From, double To)>>();
		foreach (var s in segments)
		{
			if (!s.Horizontal && !s.Vertical)
			{
				continue;
			}

			var key = s.Horizontal ? (true, (long)Math.Round(s.Ay * 100)) : (false, (long)Math.Round(s.Ax * 100));
			if (!lines.TryGetValue(key, out var list))
			{
				lines[key] = list = [];
			}

			list.Add(s.Horizontal ? (s.MinX, s.MaxX) : (s.MinY, s.MaxY));
		}

		var total = 0.0;
		foreach (var list in lines.Values)
		{
			list.Sort();
			var (from, to) = list[0];
			for (var i = 1; i < list.Count; i++)
			{
				if (list[i].From > to)
				{
					total += to - from;
					(from, to) = list[i];
				}
				else
				{
					to = Math.Max(to, list[i].To);
				}
			}

			total += to - from;
		}

		foreach (var s in segments)
		{
			if (!s.Horizontal && !s.Vertical)
			{
				total += Math.Sqrt(((s.Bx - s.Ax) * (s.Bx - s.Ax)) + ((s.By - s.Ay) * (s.By - s.Ay)));
			}
		}

		return total;
	}

	private static bool Overlap(double x, double y, double width, double height, double ox, double oy, double oWidth, double oHeight) =>
		Math.Abs(x - ox) < ((width + oWidth) / 2) - Eps && Math.Abs(y - oy) < ((height + oHeight) / 2) - Eps;

	/// <summary>Whether the segment passes through the inside of the box.</summary>
	private static bool Hits(Segment s, double x, double y, double width, double height) =>
		s.MaxX > x - (width / 2) + Eps && s.MinX < x + (width / 2) - Eps && s.MaxY > y - (height / 2) + Eps && s.MinY < y + (height / 2) - Eps;

	/// <summary>The length two segments share when they lie on one line.</summary>
	private static double Overlap(Segment a, Segment b)
	{
		if (a.Horizontal && b.Horizontal && Math.Abs(a.Ay - b.Ay) < Eps)
		{
			return Math.Min(a.MaxX, b.MaxX) - Math.Max(a.MinX, b.MinX);
		}

		if (a.Vertical && b.Vertical && Math.Abs(a.Ax - b.Ax) < Eps)
		{
			return Math.Min(a.MaxY, b.MaxY) - Math.Max(a.MinY, b.MinY);
		}

		return 0;
	}

	/// <summary>The point where a horizontal and a vertical segment cross inside both, or null.</summary>
	private static (double X, double Y)? Crossing(Segment a, Segment b)
	{
		if (a.Horizontal && b.Vertical)
		{
			return b.Ax > a.MinX + Eps && b.Ax < a.MaxX - Eps && a.Ay > b.MinY + Eps && a.Ay < b.MaxY - Eps ? (b.Ax, a.Ay) : null;
		}

		return a.Vertical && b.Horizontal ? Crossing(b, a) : null;
	}
}
