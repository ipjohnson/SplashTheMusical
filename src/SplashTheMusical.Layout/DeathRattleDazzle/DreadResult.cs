namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// A drawing DeathRattleDazzle makes of a <see cref="DreadInput"/>: where each node, group frame and label is, each
/// edge's route, and the size of the whole, as flat arrays with nodes, edges and groups as indexes.
/// </summary>
/// <remarks>
/// <para>
/// It holds what the research code's <c>Drawing</c> of ipjohnson/SplashTheMusical#824 holds, and what the core's
/// <c>LayoutGraph</c> takes back from an engine. A node's size is the size it is drawn at, because the layered path
/// widens a node to hold a port for each edge. A group's frame is by its top left corner, as the research code's
/// <c>Frame</c> is. A route runs from border to border, and its owner is the node whose port it shares with its
/// siblings, which the gate uses: two traces of one owner may share a line at that port.
/// </para>
/// <para>
/// A <see cref="DreadScratch"/> keeps one instance and fills it again for each layout, so the arrays may be longer
/// than the counts, and only the counts' part means anything. Each edge's points are one run of <see cref="Points"/>,
/// which grows as points are added.
/// </para>
/// <para>The model is our own. No paper is behind it.</para>
/// </remarks>
internal sealed class DreadResult
{
	/// <summary>The edge whose route the last point added belongs to, or -1.</summary>
	private int _lastRoute = -1;

	public int NodeCount { get; private set; }

	public int EdgeCount { get; private set; }

	public int GroupCount { get; private set; }

	/// <summary>The points of every route.</summary>
	public int PointCount { get; private set; }

	/// <summary>The width of the drawing, from 0.</summary>
	public double Width { get; set; }

	/// <summary>The height of the drawing, from 0.</summary>
	public double Height { get; set; }

	/// <summary>The centre of each node.</summary>
	public double[] NodeX { get; private set; } = [];

	public double[] NodeY { get; private set; } = [];

	/// <summary>The width of each node as drawn, which may be more than its width in the input.</summary>
	public double[] NodeWidth { get; private set; } = [];

	public double[] NodeHeight { get; private set; } = [];

	/// <summary>Whether each group has a frame. A group without one is drawn as nothing.</summary>
	public bool[] GroupFramed { get; private set; } = [];

	/// <summary>The left of each group's frame.</summary>
	public double[] GroupLeft { get; private set; } = [];

	/// <summary>The top of each group's frame.</summary>
	public double[] GroupTop { get; private set; } = [];

	public double[] GroupWidth { get; private set; } = [];

	public double[] GroupHeight { get; private set; } = [];

	/// <summary>The first point of each edge's route in <see cref="Points"/>.</summary>
	public int[] RouteStart { get; private set; } = [];

	/// <summary>The points of each edge's route. An edge of no points has no route.</summary>
	public int[] RouteLength { get; private set; } = [];

	/// <summary>The node whose port each edge's route shares with its siblings, or -1. On the tree path it is the tree parent, which an inward tree's route enters.</summary>
	public int[] RouteOwner { get; private set; } = [];

	/// <summary>The points of every route, as x and y in turn, each route from its source's border to its target's.</summary>
	public double[] Points { get; private set; } = [];

	/// <summary>Whether the engine placed each label, at <c>e * DreadInput.LabelSlots + slot</c>.</summary>
	public bool[] LabelPlaced { get; private set; } = [];

	/// <summary>The centre of each label.</summary>
	public double[] LabelX { get; private set; } = [];

	public double[] LabelY { get; private set; } = [];

	/// <summary>The doubles, ints and bools the arrays hold room for.</summary>
	public long Size =>
		(long)NodeX.Length + NodeY.Length + NodeWidth.Length + NodeHeight.Length
		+ GroupFramed.Length + GroupLeft.Length + GroupTop.Length + GroupWidth.Length + GroupHeight.Length
		+ RouteStart.Length + RouteLength.Length + RouteOwner.Length + Points.Length
		+ LabelPlaced.Length + LabelX.Length + LabelY.Length;

	/// <summary>
	/// Makes the result an empty drawing of the counts: every coordinate and size 0, no group framed, no route, no
	/// label placed and each route's owner -1. It keeps the arrays when they have room.
	/// </summary>
	public void Reset(int nodes, int edges, int groups)
	{
		if (nodes < 0 || edges < 0 || groups < 0)
		{
			throw new ArgumentException("A count of a DeathRattleDazzle drawing is negative.");
		}

		NodeCount = nodes;
		EdgeCount = edges;
		GroupCount = groups;
		PointCount = 0;
		Width = 0;
		Height = 0;
		_lastRoute = -1;

		if (NodeX.Length < nodes)
		{
			NodeX = new double[nodes];
			NodeY = new double[nodes];
			NodeWidth = new double[nodes];
			NodeHeight = new double[nodes];
		}
		else
		{
			Array.Clear(NodeX, 0, nodes);
			Array.Clear(NodeY, 0, nodes);
			Array.Clear(NodeWidth, 0, nodes);
			Array.Clear(NodeHeight, 0, nodes);
		}

		if (GroupLeft.Length < groups)
		{
			GroupFramed = new bool[groups];
			GroupLeft = new double[groups];
			GroupTop = new double[groups];
			GroupWidth = new double[groups];
			GroupHeight = new double[groups];
		}
		else
		{
			Array.Clear(GroupFramed, 0, groups);
			Array.Clear(GroupLeft, 0, groups);
			Array.Clear(GroupTop, 0, groups);
			Array.Clear(GroupWidth, 0, groups);
			Array.Clear(GroupHeight, 0, groups);
		}

		if (RouteStart.Length < edges)
		{
			RouteStart = new int[edges];
			RouteLength = new int[edges];
			RouteOwner = new int[edges];
		}
		else
		{
			Array.Clear(RouteStart, 0, edges);
			Array.Clear(RouteLength, 0, edges);
		}

		Array.Fill(RouteOwner, -1, 0, edges);

		var labels = edges * DreadInput.LabelSlots;
		if (LabelX.Length < labels)
		{
			LabelPlaced = new bool[labels];
			LabelX = new double[labels];
			LabelY = new double[labels];
		}
		else
		{
			Array.Clear(LabelPlaced, 0, labels);
			Array.Clear(LabelX, 0, labels);
			Array.Clear(LabelY, 0, labels);
		}
	}

	/// <summary>
	/// Adds a point to the end of <paramref name="edge"/>'s route. An edge's points are added in one run, so a point of
	/// an edge whose run another edge's point has ended throws <see cref="InvalidOperationException"/>.
	/// </summary>
	public void AddPoint(int edge, double x, double y)
	{
		if (edge < 0 || edge >= EdgeCount)
		{
			throw new ArgumentException($"Edge {edge} is not an edge of the drawing.");
		}

		if (edge != _lastRoute)
		{
			if (RouteLength[edge] > 0)
			{
				throw new InvalidOperationException($"The route of edge {edge} was ended by another edge's point.");
			}

			RouteStart[edge] = PointCount;
			_lastRoute = edge;
		}

		if (2 * PointCount + 2 > Points.Length)
		{
			var more = new double[Math.Max(16, 2 * Points.Length)];
			Array.Copy(Points, more, 2 * PointCount);
			Points = more;
		}

		Points[2 * PointCount] = x;
		Points[2 * PointCount + 1] = y;
		PointCount++;
		RouteLength[edge]++;
	}

	/// <summary>
	/// Writes the first <paramref name="count"/> points of <paramref name="points"/>, as x and y in turn, over the route
	/// of <paramref name="edge"/>. The route keeps its place in <see cref="Points"/>, so a route of more points than it
	/// has throws <see cref="ArgumentException"/>.
	/// </summary>
	public void ReplaceRoute(int edge, double[] points, int count)
	{
		if (edge < 0 || edge >= EdgeCount)
		{
			throw new ArgumentException($"Edge {edge} is not an edge of the drawing.");
		}

		if (count < 0 || count > RouteLength[edge])
		{
			throw new ArgumentException($"A route of {count} points does not fit in place of edge {edge}'s {RouteLength[edge]}.");
		}

		Array.Copy(points, 0, Points, 2 * RouteStart[edge], 2 * count);
		RouteLength[edge] = count;
	}

	/// <summary>The x of point <paramref name="i"/> of <paramref name="edge"/>'s route.</summary>
	public double PointX(int edge, int i) => Points[2 * (RouteStart[edge] + i)];

	/// <summary>The y of point <paramref name="i"/> of <paramref name="edge"/>'s route.</summary>
	public double PointY(int edge, int i) => Points[2 * (RouteStart[edge] + i) + 1];
}
