namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S6 of <c>docs/layered-layout/design.md</c>: the orthogonal route of every edge between layers once
/// <see cref="Placement"/> has placed the vertices. A route leaves its port along the layout direction, runs through
/// the across position of each of its dummies, and between two layers either runs straight on, when its two ends there
/// line up, or jogs across on a track of the gap between them. The tracks follow Sander (2003): jogs whose runs across
/// the layout direction overlap take different tracks, in the order that crosses fewer of the other's ends.
/// </summary>
internal static class Routing
{
	private const double Epsilon = 0.01;

	/// <summary>A link of <see cref="Placement.Vertices.Links"/> whose two ends do not line up, from its upper end to its lower one across the layout direction.</summary>
	internal readonly record struct Jog(int Link, double Start, double End);

	/// <summary>
	/// The tracks of the jogs of one gap.
	/// </summary>
	/// <param name="Count">How many tracks the gap needs.</param>
	/// <param name="Track">The track of each jog, counted from the earlier layer.</param>
	/// <param name="Split">
	/// For a jog split round another, the track of its second piece, and -1 for any other. A split jog runs across to the
	/// middle of its two ends on its first track, along to the second, and across to its end there.
	/// </param>
	internal sealed record TrackPlan(int Count, int[] Track, int[] Split);

	/// <summary>
	/// Sets <see cref="LayeredGraphEdge.Route"/> of every edge that has a link in <paramref name="geometry"/>, in the
	/// root's coordinates, from the edge's source to its target. Points on a straight run are left out, as
	/// <c>layered.unnecessaryBendpoints</c> asks.
	/// </summary>
	public static void Run(LayeredGraph graph, Placement.Geometry geometry)
	{
		var vertices = geometry.Vertices;
		var spacing = geometry.Spacing;
		var bends = new List<(double Across, double Along)>?[vertices.Links.Count];
		for (var i = 0; i + 1 < geometry.Layers.Count; i++)
		{
			var jogs = Jogs(geometry.Layers[i], vertices, geometry.Centre);
			var plan = Tracks(jogs, spacing.EdgeEdge);
			var (start, end) = geometry.Gaps[i];
			var first = start + ((end - start - ((plan.Count - 1) * spacing.EdgeEdge)) / 2);
			for (var j = 0; j < jogs.Count; j++)
			{
				var jog = jogs[j];
				var track = first + (plan.Track[j] * spacing.EdgeEdge);
				if (plan.Split[j] < 0)
				{
					bends[jog.Link] = [(jog.Start, track), (jog.End, track)];
					continue;
				}

				var middle = (jog.Start + jog.End) / 2;
				var second = first + (plan.Split[j] * spacing.EdgeEdge);
				bends[jog.Link] = [(jog.Start, track), (middle, track), (middle, second), (jog.End, second)];
			}
		}

		var routes = new List<LayeredPoint>?[graph.Edges.Count];
		for (var l = 0; l < vertices.Links.Count; l++)
		{
			var link = vertices.Links[l];
			var points = routes[link.Edge] ??= [];
			var (upper, lower) = (link.Upper, link.Lower);
			Add(points, geometry.Point(geometry.Centre[upper] + link.UpperOffset, geometry.Along[upper] + vertices.Along[upper]));
			foreach (var (across, along) in bends[l] ?? [])
			{
				Add(points, geometry.Point(across, along));
			}

			Add(points, geometry.Point(geometry.Centre[lower] + link.LowerOffset, geometry.Along[lower]));
		}

		var root = graph.Nodes[LayeredGraph.Root].Id;
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			if (routes[e] is not { } points)
			{
				continue;
			}

			if (graph.Edges[e].Reversed)
			{
				points.Reverse();
			}

			graph.Edges[e].Route = new LayeredRoute(root, points, []);
		}
	}

	/// <summary>The links from <paramref name="layer"/> to the next layer whose ends do not line up, in the layer's order.</summary>
	/// <param name="centre">The centre of each vertex across the layout direction.</param>
	public static List<Jog> Jogs(List<int> layer, Placement.Vertices vertices, double[] centre)
	{
		var jogs = new List<Jog>();
		foreach (var v in layer)
		{
			foreach (var link in vertices.Down[v] ?? [])
			{
				var l = vertices.Links[link];
				var (start, end) = (centre[l.Upper] + l.UpperOffset, centre[l.Lower] + l.LowerOffset);
				if (Math.Abs(start - end) > Epsilon)
				{
					jogs.Add(new Jog(link, start, end));
				}
			}
		}

		return jogs;
	}

	/// <summary>
	/// The tracks of the jogs of one gap, after Sander (2003): two jogs whose runs across the layout direction overlap
	/// take different tracks, in the order that crosses the fewest of the other's ends, and a track holds the jogs of one
	/// layer of the longest path through that order. Runs that would lie along each other count before crossings. When
	/// both orders lay runs along each other, the later jog is split round the earlier one and takes the tracks before
	/// and after it, as <c>e1</c> of layout 3 of the probe file <c>order-tie.txt</c> and <c>L_E_F_0</c> of
	/// <c>flowchart/parser-flow-node-data-007</c> are.
	/// </summary>
	public static TrackPlan Tracks(IReadOnlyList<Jog> jogs, double edgeEdge)
	{
		static bool Inside(double value, Jog jog) =>
			value > Math.Min(jog.Start, jog.End) + Epsilon && value < Math.Max(jog.Start, jog.End) - Epsilon;

		// above[i] holds the pieces whose tracks come before piece i's. A piece past the jogs is the second piece of a
		// split jog, owner[i] of it.
		var above = new List<List<int>>();
		var owner = new List<int>();
		for (var i = 0; i < jogs.Count; i++)
		{
			above.Add([]);
			owner.Add(i);
		}

		for (var i = 0; i < jogs.Count; i++)
		{
			for (var j = i + 1; j < jogs.Count; j++)
			{
				var (a, b) = (jogs[i], jogs[j]);
				var overlap = Math.Min(Math.Max(a.Start, a.End), Math.Max(b.Start, b.End)) - Math.Max(Math.Min(a.Start, a.End), Math.Min(b.Start, b.End));
				// With i first, i's run to its end and j's run from its start share the stretch between the tracks: they
				// cross the other's jog when inside it, and lie along each other when closer than half the edge spacing.
				var iAlong = Math.Abs(a.End - b.Start) < edgeEdge / 2;
				var jAlong = Math.Abs(b.End - a.Start) < edgeEdge / 2;

				// Jogs whose runs do not overlap share a track, unless one's run to its end and the other's run from its
				// start would lie along each other, as n00's jogs to n22 and n33 in the shape-themes flowcharts do. Two
				// jogs that leave one node apart share it, as a's in flowchart/docs-flowchart-083 do.
				if (overlap <= Epsilon && !iAlong && !jAlong)
				{
					continue;
				}

				var iFirst = (iAlong ? jogs.Count : 0) + (Inside(a.End, b) ? 1 : 0) + (Inside(b.Start, a) ? 1 : 0);
				var jFirst = (jAlong ? jogs.Count : 0) + (Inside(b.End, a) ? 1 : 0) + (Inside(a.Start, b) ? 1 : 0);
				if (iAlong && jAlong)
				{
					above[i].Add(j);
					above.Add([i]);
					owner.Add(j);
				}
				else if (jFirst <= iFirst)
				{
					above[i].Add(j);
				}
				else
				{
					above[j].Add(i);
				}
			}
		}

		var depth = new int[above.Count];
		var state = new int[above.Count];

		int Depth(int i)
		{
			if (state[i] == 2)
			{
				return depth[i];
			}

			state[i] = 1;
			var best = 0;
			foreach (var j in above[i])
			{
				if (state[j] != 1)
				{
					best = Math.Max(best, Depth(j));
				}
			}

			state[i] = 2;
			depth[i] = best + 1;
			return depth[i];
		}

		var count = 0;
		var track = new int[jogs.Count];
		var split = new int[jogs.Count];
		Array.Fill(split, -1);
		for (var i = 0; i < above.Count; i++)
		{
			var d = Depth(i);
			count = Math.Max(count, d);
			if (i < jogs.Count)
			{
				track[i] = d - 1;
			}
			else
			{
				split[owner[i]] = d - 1;
			}
		}

		return new TrackPlan(count, track, split);
	}

	/// <summary>Adds <paramref name="point"/> to the route, leaving out a repeated point and a point on a straight run.</summary>
	private static void Add(List<LayeredPoint> points, LayeredPoint point)
	{
		if (points.Count > 0 && Math.Abs(points[^1].X - point.X) <= Epsilon && Math.Abs(points[^1].Y - point.Y) <= Epsilon)
		{
			return;
		}

		if (points.Count >= 2)
		{
			var (a, b) = (points[^2], points[^1]);
			var straight = (Math.Abs(a.X - b.X) <= Epsilon && Math.Abs(b.X - point.X) <= Epsilon)
				|| (Math.Abs(a.Y - b.Y) <= Epsilon && Math.Abs(b.Y - point.Y) <= Epsilon);
			if (straight)
			{
				points[^1] = point;
				return;
			}
		}

		points.Add(point);
	}
}
