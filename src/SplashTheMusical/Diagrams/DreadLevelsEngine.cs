using SplashTheMusical.Config;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The layout <c>dread.levels</c>: DeathRattleDazzle run on each level of a diagram's groups alone, so a group is laid
/// out the same way whatever stands around it, and a group that opens or collapses leaves the order of every level as
/// it was.
/// </summary>
/// <remarks>
/// <para>
/// A level is the direct members of one group, or of the top of the diagram: its nodes, and one box for each group it
/// holds. <see cref="DreadLayout.Run"/> lays out each level as a graph with no group, the levels inside a level first,
/// since a group's box has the size of its own level's layout with the group's padding and title.
/// </para>
/// <para>
/// The edges between two items of a level, where one of them is a group or a node that stands for a collapsed group,
/// are one line of that level. Inside each group such an edge leaves or enters, the level has a stub: a node of no
/// depth pinned to the level's first or last rank, with <see cref="DreadHolds.NodePin"/>, where the edges of that
/// connection cross the group's frame. A leg runs between the stub and each item of the level the edges go on to. An
/// edge's route is its legs and its line, joined through the stubs. The legs that meet one stub come together at the
/// stub, a pitch apart, and go on as one line.
/// </para>
/// <para>
/// A level is laid out twice. The first layout gives every group one size and no edge a label, so it is the same
/// whichever groups are open or collapsed. It gives the place across its rank that each item keeps, which the second
/// layout holds it to with <see cref="DreadHolds.NodePlace"/>, and for each group it gives the side and the order in
/// which the level's lines meet the group's box, which the level inside holds its stubs to. The second layout has the
/// sizes and the labels, and each line meets a group's box where the stub inside it stands, through
/// <see cref="DreadHolds.EdgeSourcePort"/> and <see cref="DreadHolds.EdgeTargetPort"/>, so the two parts of a route
/// meet on the frame.
/// </para>
/// <para>
/// The order of a level's items, stubs and lines given to DeathRattleDazzle is the order the diagram declared them in,
/// by <see cref="LayoutNode.Declared"/> and <see cref="LayoutEdge.Declared"/>. A group takes the place of the first
/// node it holds, and a node that stands for a collapsed group has that place too, so the order does not change when
/// the group collapses.
/// </para>
/// <para>
/// A group's own direction is honoured when no edge crosses its frame. A label of an edge that shares every part of
/// its route with another edge sits along the line with the others, and no room is kept for it. An edge between a node
/// and a group that holds it is drawn straight between their centres. All of this is our own.
/// </para>
/// </remarks>
internal sealed class DreadLevelsEngine : ILayoutEngine
{
	private const double Eps = 0.01;

	/// <summary>The size every group has in a level's first layout.</summary>
	private const double FixedWidth = 120;

	private const double FixedHeight = 60;

	/// <summary>The room a group's box keeps clear around its frame in the level that holds it, unless the config's <c>dread.levels.margin</c> gives it.</summary>
	private const double DefaultMargin = 16;

	/// <summary>The room between a frame's border and the stubs on that side, beyond the group's padding, unless the config's <c>dread.levels.strip</c> gives it.</summary>
	private const double DefaultStrip = 12;

	/// <summary>The cost, in crossings, of one place between an item and the place its level's first layout gave it.</summary>
	private const double HeldWeight = 1000;

	private DreadLevelsEngine()
	{
	}

	public static DreadLevelsEngine Instance { get; } = new();

	public string Name => GraphLayoutChoice.DreadLevels;

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => LayoutWith(graph, null, null, cancellationToken);

	/// <summary>
	/// Lays out <paramref name="graph"/> with the settings of the config's <paramref name="dread"/> block, or with none
	/// of them without it. <paramref name="closedGroups"/> holds the index of each node that stands for a collapsed
	/// group, which is laid out as a group is, or null for none.
	/// </summary>
	public void LayoutWith(LayoutGraph graph, DreadConfig? dread, IReadOnlyList<int>? closedGroups, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(graph);
		cancellationToken.ThrowIfCancellationRequested();
		var check = cancellationToken.CanBeCanceled ? new DreadCheck(cancellationToken.ThrowIfCancellationRequested) : null;
		var closed = new bool[graph.Nodes.Count];
		if (closedGroups is not null)
		{
			foreach (var v in closedGroups)
			{
				closed[v] = true;
			}
		}

		var run = new Run(graph, check, dread, closed);
		run.Plan();
		run.Lay(-1);
		run.Place(-1, 0, 0);
		run.Routes();
		graph.Width = run.Top.Width;
		graph.Height = run.Top.Height;
	}

	/// <summary>A stub on a group's frame: where the edges of one connection leave or enter the group.</summary>
	private sealed class Stub
	{
		/// <summary>The key of the line the stub's edges share in the level where their two ends meet.</summary>
		public required string Key { get; init; }

		/// <summary>Whether the edges leave the group.</summary>
		public required bool Out { get; init; }

		/// <summary>The item at the other end of the stub's connection, in the level where the two ends meet.</summary>
		public required int Far { get; init; }

		/// <summary><see cref="DreadHolds.PinFirst"/> or <see cref="DreadHolds.PinLast"/>.</summary>
		public int Pin { get; set; }

		/// <summary>The legs that meet the stub.</summary>
		public int Legs { get; set; }

		/// <summary>Where the stub's line meets the group's box across the flow in the level above, which orders the stubs of a side.</summary>
		public double Across { get; set; }

		public double X { get; set; }

		public double Y { get; set; }
	}

	/// <summary>A line of a level's graph: one edge between two nodes, or the edges of one connection.</summary>
	private sealed class Line
	{
		public required string Key { get; init; }

		/// <summary>The item or stub the edges leave, as a code of the level.</summary>
		public required int A { get; init; }

		public required int B { get; init; }

		public List<int> Edges { get; } = [];

		/// <summary>Whether the line is one edge between two nodes that stand for no group, which keeps all of the edge's own.</summary>
		public bool Own { get; init; }

		/// <summary>The least declared place of the line's edges.</summary>
		public int Declared { get; set; } = int.MaxValue;

		/// <summary>The edge whose centre label the line carries, or -1.</summary>
		public int Label { get; set; } = -1;

		/// <summary>Whether DeathRattleDazzle was given the line from <see cref="B"/> to <see cref="A"/>.</summary>
		public bool Flipped { get; set; }

		/// <summary>The route in the level's coordinates, from <see cref="A"/> to <see cref="B"/>.</summary>
		public List<LayoutPoint> Points { get; } = [];

		public List<LayoutPoint> Labels { get; } = [];
	}

	private sealed class Level
	{
		public required int Group { get; init; }

		/// <summary>The members in declared order: a node by its index, a group by the node count and its index.</summary>
		public List<int> Items { get; } = [];

		public List<Stub> Stubs { get; } = [];

		public List<Line> Lines { get; } = [];

		public Dictionary<string, int> LineOf { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, int> StubOf { get; } = new(StringComparer.Ordinal);

		/// <summary>The centre and size of each item in the level's coordinates.</summary>
		public Dictionary<int, (double X, double Y, double Width, double Height)> Boxes { get; } = [];

		/// <summary>The place across its rank, from 0 to 1, of each item and stub in the level's first layout.</summary>
		public Dictionary<int, double> Kept { get; } = [];

		public LayoutDirection Direction { get; set; }

		public double Width { get; set; }

		public double Height { get; set; }

		public double FrameWidth { get; set; }

		public double FrameHeight { get; set; }

		public double InsetX { get; set; }

		public double InsetY { get; set; }

		public double OriginX { get; set; }

		public double OriginY { get; set; }
	}

	/// <summary>One part of an edge's way: a line of a level, the stub it enters the level by and the stub it leaves by.</summary>
	private readonly record struct Hop(Level Level, Line Line, Stub? Enter, Stub? Exit);

	private sealed class Run(LayoutGraph graph, DreadCheck? check, DreadConfig? dread, bool[] closed)
	{
		private readonly int _n = graph.Nodes.Count;
		private readonly Dictionary<int, Level> _levels = [];
		private readonly List<Hop>?[] _ways = new List<Hop>?[graph.Edges.Count];
		private readonly DreadScratch _scratch = new();
		private readonly DreadOptions _options = new();
		private int _undeclared;

		private double Margin { get; } = Room(dread?.Levels.Margin, DefaultMargin);

		private double Strip { get; } = Room(dread?.Levels.Strip, DefaultStrip);

		/// <summary><paramref name="value"/> when it is a size, or <paramref name="otherwise"/>.</summary>
		private static double Room(double? value, double otherwise) => value is { } room && room >= 0 && double.IsFinite(room) ? room : otherwise;

		public Level Top => _levels[-1];

		private int StubBase => _n + graph.Groups.Count;

		/// <summary>The level that holds item <paramref name="item"/>.</summary>
		private int LevelOf(int item) => item < _n ? graph.Nodes[item].Group : graph.Groups[item - _n].Group;

		/// <summary>
		/// Where the diagram declared item <paramref name="item"/>: a node's own place, or its index after every declared
		/// node, and for a group the least place of what it holds.
		/// </summary>
		private int Declared(int item)
		{
			if (item < _n)
			{
				return graph.Nodes[item].Declared >= 0 ? graph.Nodes[item].Declared : _undeclared + item;
			}

			var least = int.MaxValue;
			var group = graph.Groups[item - _n];
			foreach (var v in group.Nodes)
			{
				least = Math.Min(least, Declared(v));
			}

			foreach (var g in group.Groups)
			{
				least = Math.Min(least, Declared(_n + g));
			}

			return least;
		}

		/// <summary>The key that orders the ends of a level's lines: an item by where it was declared, and a stub after every item by the item its connection leads to.</summary>
		private long Order(Level level, int code)
		{
			if (code < StubBase)
			{
				return Declared(code);
			}

			var stub = level.Stubs[code - StubBase];
			return (stub.Out ? 2L : 1L) * int.MaxValue + Declared(stub.Far);
		}

		/// <summary>Whether item <paramref name="item"/> is a group, or a node that stands for a collapsed one.</summary>
		private bool IsGroup(int item) => item >= _n || closed[item];

		/// <summary>Makes the levels, and gives each edge its way: the lines of the levels it passes.</summary>
		public void Plan()
		{
			foreach (var node in graph.Nodes)
			{
				_undeclared = Math.Max(_undeclared, node.Declared + 1);
			}

			var undeclaredEdge = 0;
			foreach (var edge in graph.Edges)
			{
				undeclaredEdge = Math.Max(undeclaredEdge, edge.Declared + 1);
			}

			for (var g = -1; g < graph.Groups.Count; g++)
			{
				var level = new Level { Group = g };
				_levels[g] = level;
			}

			var items = new List<(int Declared, int Item)>();
			for (var v = 0; v < _n; v++)
			{
				items.Add((Declared(v), v));
			}

			for (var g = 0; g < graph.Groups.Count; g++)
			{
				items.Add((Declared(_n + g), _n + g));
			}

			items.Sort((a, b) => a.Declared != b.Declared ? a.Declared.CompareTo(b.Declared) : b.Item.CompareTo(a.Item));
			foreach (var (_, item) in items)
			{
				_levels[LevelOf(item)].Items.Add(item);
			}

			for (var e = 0; e < graph.Edges.Count; e++)
			{
				check?.Tick();
				var edge = graph.Edges[e];
				var a = edge.Source >= 0 ? edge.Source : _n + edge.SourceGroup;
				var b = edge.Target >= 0 ? edge.Target : _n + edge.TargetGroup;
				var up = Chain(a);
				var down = Chain(b);
				var (i, j) = Meet(up, down);
				if (i < 0)
				{
					continue;
				}

				var declared = edge.Declared >= 0 ? edge.Declared : undeclaredEdge + e;
				var way = new List<Hop>();
				var own = i == 0 && j == 0 && !IsGroup(up[0]) && !IsGroup(down[0]);
				var key = own ? $"e{e}" : $"{up[i]}>{down[j]}";
				for (var t = 0; t < i; t++)
				{
					var level = _levels[LevelOf(up[t])];
					var stub = StubIn(level, key, true, down[j]);
					way.Add(new Hop(level, LineIn(level, $"{up[t]}>{key}", up[t], StubBase + level.StubOf[StubKey(key, true)], e, declared, false), null, stub));
				}

				var common = _levels[LevelOf(up[i])];
				way.Add(new Hop(common, LineIn(common, key, up[i], down[j], e, declared, own), null, null));
				for (var t = j - 1; t >= 0; t--)
				{
					var level = _levels[LevelOf(down[t])];
					var stub = StubIn(level, key, false, up[i]);
					way.Add(new Hop(level, LineIn(level, $"{key}>{down[t]}", StubBase + level.StubOf[StubKey(key, false)], down[t], e, declared, false), stub, null));
				}

				_ways[e] = way;
			}

			// A line that carries one edge carries its centre label: the innermost leg at the source first, then the
			// innermost at the target, then the line between.
			for (var e = 0; e < graph.Edges.Count; e++)
			{
				var way = _ways[e];
				if (way is null || way.Count < 2 || Centre(graph.Edges[e]) is null)
				{
					continue;
				}

				var middle = Middle(way);
				var order = new List<int>();
				for (var t = 0; t < middle; t++)
				{
					order.Add(t);
				}

				for (var t = way.Count - 1; t > middle; t--)
				{
					order.Add(t);
				}

				order.Add(middle);
				foreach (var t in order)
				{
					var line = way[t].Line;
					if (line.Edges.Count == 1 && line.Label < 0)
					{
						line.Label = e;
						break;
					}
				}
			}

			foreach (var level in _levels.Values)
			{
				foreach (var line in level.Lines)
				{
					if (line.A >= StubBase)
					{
						level.Stubs[line.A - StubBase].Legs++;
					}

					if (line.B >= StubBase)
					{
						level.Stubs[line.B - StubBase].Legs++;
					}
				}
			}
		}

		/// <summary>The hop of <paramref name="way"/> in the level where the edge's two ends meet.</summary>
		private static int Middle(List<Hop> way)
		{
			var middle = 0;
			while (way[middle].Exit is not null)
			{
				middle++;
			}

			return middle;
		}

		private static string StubKey(string key, bool leaving) => leaving ? $"o{key}" : $"i{key}";

		private static Stub StubIn(Level level, string key, bool leaving, int far)
		{
			var name = StubKey(key, leaving);
			if (!level.StubOf.TryGetValue(name, out var index))
			{
				index = level.Stubs.Count;
				level.StubOf[name] = index;
				level.Stubs.Add(new Stub { Key = key, Out = leaving, Far = far, Pin = leaving ? DreadHolds.PinLast : DreadHolds.PinFirst });
			}

			return level.Stubs[index];
		}

		private static Line LineIn(Level level, string key, int a, int b, int edge, int declared, bool own)
		{
			if (!level.LineOf.TryGetValue(key, out var index))
			{
				index = level.Lines.Count;
				level.LineOf[key] = index;
				level.Lines.Add(new Line { Key = key, A = a, B = b, Own = own });
			}

			var line = level.Lines[index];
			line.Edges.Add(edge);
			line.Declared = Math.Min(line.Declared, declared);
			return line;
		}

		/// <summary>Item <paramref name="item"/> and each group that holds it, the innermost first.</summary>
		private List<int> Chain(int item)
		{
			var chain = new List<int> { item };
			for (var g = LevelOf(item); g >= 0; g = graph.Groups[g].Group)
			{
				chain.Add(_n + g);
			}

			return chain;
		}

		/// <summary>The first items of the two chains that share a level and differ, or -1 when one end holds the other.</summary>
		private (int I, int J) Meet(List<int> up, List<int> down)
		{
			for (var i = 0; i < up.Count; i++)
			{
				for (var j = 0; j < down.Count; j++)
				{
					if (up[i] == down[j])
					{
						return i == 0 && j == 0 && up[0] < _n ? (0, 0) : (-1, -1);
					}

					if (LevelOf(up[i]) == LevelOf(down[j]))
					{
						return (i, j);
					}
				}
			}

			return (-1, -1);
		}

		private static LayoutLabel? Centre(LayoutEdge edge)
		{
			foreach (var label in edge.Labels)
			{
				if (label.Placement == LayoutLabelPlacement.Center && label.Width > 0)
				{
					return label;
				}
			}

			return null;
		}

		private static bool Horizontal(LayoutDirection direction) => direction is LayoutDirection.LeftToRight or LayoutDirection.RightToLeft;

		private static bool Backward(LayoutDirection direction) => direction is LayoutDirection.RightToLeft or LayoutDirection.BottomToTop;

		/// <summary>Lays out level <paramref name="g"/> and every level inside it, the levels inside first.</summary>
		public void Lay(int g)
		{
			var level = _levels[g];
			level.Direction = g >= 0 && level.Stubs.Count == 0 && graph.Groups[g].Direction is { } own ? own : graph.Direction;

			// The first layout is the same whichever groups are open. It gives the order the level keeps, and for each
			// group the side and the place its lines meet it at, which pin and order the stubs of the level inside.
			Dread(level, true);
			foreach (var line in level.Lines)
			{
				Side(level, line, line.A, true);
				Side(level, line, line.B, false);
			}

			foreach (var item in level.Items)
			{
				if (item >= _n)
				{
					Lay(item - _n);
				}
			}

			Dread(level, false);
			var pad = g >= 0 ? graph.Groups[g].Padding : 0;
			var title = g >= 0 ? graph.Groups[g].LabelHeight : 0;

			// A side with stubs keeps a strip clear between the frame's border and where its lines come together.
			var first = false;
			var last = false;
			foreach (var stub in level.Stubs)
			{
				first = first || stub.Pin == DreadHolds.PinFirst;
				last = last || stub.Pin == DreadHolds.PinLast;
			}

			var before = (Backward(level.Direction) ? last : first) ? Strip : 0;
			var after = (Backward(level.Direction) ? first : last) ? Strip : 0;
			var horizontal = Horizontal(level.Direction);
			level.InsetX = pad + (horizontal ? before : 0);
			level.InsetY = pad + title + (horizontal ? 0 : before);
			level.FrameWidth = Math.Max(level.Width + (2 * pad) + (horizontal ? before + after : 0), g >= 0 ? graph.Groups[g].LabelWidth + (2 * pad) : 0);
			level.FrameHeight = level.Height + (2 * pad) + title + (horizontal ? 0 : before + after);
		}

		/// <summary>The key of the connection <paramref name="line"/> belongs to, which names the stubs it continues as.</summary>
		private static string Connection(Level level, Line line, int stubBase) =>
			line.A >= stubBase ? level.Stubs[line.A - stubBase].Key : line.B >= stubBase ? level.Stubs[line.B - stubBase].Key : line.Key;

		/// <summary>Pins and places the stub that <paramref name="line"/> continues as inside the group at its end <paramref name="item"/>.</summary>
		private void Side(Level level, Line line, int item, bool atA)
		{
			if (item < _n || item >= StubBase || line.Points.Count == 0)
			{
				return;
			}

			var inner = _levels[item - _n];
			if (!inner.StubOf.TryGetValue(StubKey(Connection(level, line, StubBase), atA), out var index))
			{
				return;
			}

			var box = level.Boxes[item];
			var point = atA ? line.Points[0] : line.Points[^1];
			var along = Horizontal(level.Direction) ? point.X - box.X : point.Y - box.Y;
			if (Backward(level.Direction))
			{
				along = -along;
			}

			inner.Stubs[index].Pin = along < 0 ? DreadHolds.PinFirst : DreadHolds.PinLast;
			inner.Stubs[index].Across = Horizontal(level.Direction) ? point.Y : point.X;
		}

		/// <summary>Where stub <paramref name="stub"/> of <paramref name="inner"/> lies across the flow, from the centre of the group's frame.</summary>
		private static double Across(Level outer, Level inner, Stub stub) => Horizontal(outer.Direction)
			? inner.InsetY + stub.Y - (inner.FrameHeight / 2)
			: inner.InsetX + stub.X - (inner.FrameWidth / 2);

		/// <summary>
		/// Lays out one level with DeathRattleDazzle: its items as nodes, its stubs pinned, and its lines as edges.
		/// <paramref name="first"/> is the layout at one size for every group and with no label.
		/// </summary>
		private void Dread(Level level, bool first)
		{
			var horizontal = Horizontal(level.Direction);
			var at = new Dictionary<int, int>();
			var sub = new LayoutGraph { Direction = level.Direction, NodeSpacing = graph.NodeSpacing, RankSpacing = graph.RankSpacing };
			var groups = false;
			foreach (var item in level.Items)
			{
				at[item] = sub.Nodes.Count;
				groups = groups || IsGroup(item);
				if (item < _n)
				{
					var node = graph.Nodes[item];
					sub.Nodes.Add(first && closed[item]
						? new LayoutNode { Id = node.Id, Width = FixedWidth, Height = FixedHeight, Declared = sub.Nodes.Count }
						: new LayoutNode { Id = node.Id, Width = node.Width, Height = node.Height, Outline = node.Outline, Declared = sub.Nodes.Count });
				}
				else
				{
					var inner = _levels[item - _n];
					sub.Nodes.Add(new LayoutNode
					{
						Id = graph.Groups[item - _n].Id,
						Width = first ? FixedWidth : inner.FrameWidth + (2 * Margin),
						Height = first ? FixedHeight : inner.FrameHeight + (2 * Margin),
						Declared = sub.Nodes.Count,
					});
				}
			}

			// The stubs of a side are in the order their lines meet the group's box in the level above.
			var stubs = new List<(int Pin, double Across, long Order, int Stub)>();
			for (var s = 0; s < level.Stubs.Count; s++)
			{
				stubs.Add((level.Stubs[s].Pin, level.Stubs[s].Across, Order(level, StubBase + s), s));
			}

			stubs.Sort((a, b) => a.Pin != b.Pin ? a.Pin.CompareTo(b.Pin)
				: a.Across != b.Across ? a.Across.CompareTo(b.Across)
				: a.Order != b.Order ? a.Order.CompareTo(b.Order)
				: a.Stub.CompareTo(b.Stub));
			var sides = new int[DreadHolds.PinLast + 1];
			foreach (var stub in stubs)
			{
				sides[stub.Pin]++;
			}

			var placed = new int[DreadHolds.PinLast + 1];
			var places = new Dictionary<int, double>();
			foreach (var (pin, _, _, s) in stubs)
			{
				at[StubBase + s] = sub.Nodes.Count;
				places[sub.Nodes.Count] = sides[pin] <= 1 ? 0.5 : placed[pin] / (double)(sides[pin] - 1);
				placed[pin]++;
				var across = (Math.Max(level.Stubs[s].Legs, 1) - 1) * DreadPitch;
				sub.Nodes.Add(new LayoutNode { Id = $"stub{s}", Width = horizontal ? 0 : across, Height = horizontal ? across : 0, Declared = sub.Nodes.Count });
			}

			// The lines go to DeathRattleDazzle in the order the diagram declared their edges in.
			var lines = new List<(int Declared, int Line)>();
			for (var l = 0; l < level.Lines.Count; l++)
			{
				lines.Add((level.Lines[l].Declared, l));
			}

			lines.Sort((a, b) => a.Declared != b.Declared ? a.Declared.CompareTo(b.Declared) : a.Line.CompareTo(b.Line));
			var edgeAt = new int[level.Lines.Count];
			foreach (var (_, index) in lines)
			{
				var line = level.Lines[index];
				edgeAt[index] = sub.Edges.Count;

				// A leg runs from a stub of the first rank, or to one of the last, whichever way its edges run.
				line.Flipped = (line.B >= StubBase && level.Stubs[line.B - StubBase].Pin == DreadHolds.PinFirst)
					|| (line.A >= StubBase && level.Stubs[line.A - StubBase].Pin == DreadHolds.PinLast);
				var one = graph.Edges[line.Edges[0]];
				var invisible = true;
				foreach (var e in line.Edges)
				{
					invisible = invisible && graph.Edges[e].Invisible;
				}

				var edge = new LayoutEdge
				{
					Id = line.Key,
					Source = at[line.Flipped ? line.B : line.A],
					Target = at[line.Flipped ? line.A : line.B],
					MinLength = line.Own ? one.MinLength : 1,
					Invisible = invisible,
					Line = one.Line,
					SourceMarker = line.Own ? one.SourceMarker : 0,
					TargetMarker = line.Own || (line.B < _n && !line.Flipped) ? one.TargetMarker : 0,
					Declared = sub.Edges.Count,
				};
				if (!first && line.Own)
				{
					foreach (var label in one.Labels)
					{
						edge.Labels.Add(new LayoutLabel { Placement = label.Placement, Width = label.Width, Height = label.Height });
					}
				}
				else if (!first && line.Label >= 0 && Centre(graph.Edges[line.Label]) is { } centre)
				{
					edge.Labels.Add(new LayoutLabel { Placement = LayoutLabelPlacement.Center, Width = centre.Width, Height = centre.Height });
				}

				sub.Edges.Add(edge);
			}

			var input = DreadLayoutEngine.Input(sub, out var slots);
			input.Compaction = DreadLayoutEngine.Compaction(dread);

			// A level with a group or a stub takes the layered path, whatever is open, so its holds are made even when
			// they hold nothing. A level of nodes alone may be a tree, and is drawn as one.
			var holds = groups || level.Stubs.Count > 0 ? new DreadHolds() : null;
			if (holds is not null && level.Stubs.Count > 0)
			{
				var pins = new int[sub.Nodes.Count];
				for (var s = 0; s < level.Stubs.Count; s++)
				{
					pins[at[StubBase + s]] = level.Stubs[s].Pin;
				}

				holds.NodePin = pins;
			}

			if (holds is not null && (first ? places.Count > 0 : level.Kept.Count > 0))
			{
				// The first layout holds each side's stubs to their order and orders the rest around them. The second
				// holds every item to the place the first gave it.
				var held = new double[sub.Nodes.Count];
				Array.Fill(held, DreadHolds.Free);
				if (first)
				{
					foreach (var (index, place) in places)
					{
						held[index] = place;
					}
				}
				else
				{
					foreach (var (code, index) in at)
					{
						held[index] = level.Kept[code];
					}
				}

				holds.NodePlace = held;
				holds.PlaceWeight = HeldWeight;
			}

			if (!first && holds is not null)
			{
				var given = new bool[sub.Nodes.Count];
				var sources = new double[sub.Edges.Count];
				var targets = new double[sub.Edges.Count];
				Array.Fill(sources, DreadHolds.Free);
				Array.Fill(targets, DreadHolds.Free);
				for (var l = 0; l < level.Lines.Count; l++)
				{
					var line = level.Lines[l];
					var key = Connection(level, line, StubBase);
					if (line.A >= _n && line.A < StubBase)
					{
						var from = _levels[line.A - _n];
						if (from.StubOf.TryGetValue(StubKey(key, true), out var leaves))
						{
							given[at[line.A]] = true;
							var ports = line.Flipped ? targets : sources;
							ports[edgeAt[l]] = Across(level, from, from.Stubs[leaves]);
						}
					}

					if (line.B >= _n && line.B < StubBase)
					{
						var to = _levels[line.B - _n];
						if (to.StubOf.TryGetValue(StubKey(key, false), out var enters))
						{
							given[at[line.B]] = true;
							var ports = line.Flipped ? sources : targets;
							ports[edgeAt[l]] = Across(level, to, to.Stubs[enters]);
						}
					}
				}

				holds.NodePortsGiven = given;
				holds.EdgeSourcePort = sources;
				holds.EdgeTargetPort = targets;
			}

			var result = DreadLayout.Run(input, _scratch, _options, check, holds);
			if (first)
			{
				// The tree path has no ranks, and a level it draws has no group and no stub, so nothing of it changes.
				level.Kept.Clear();
				if (holds is not null)
				{
					foreach (var (code, index) in at)
					{
						var rank = _scratch.NodeRank[index];
						var count = _scratch.RankStart[rank + 1] - _scratch.RankStart[rank];
						level.Kept[code] = count <= 1 ? 0.5 : _scratch.ItemPlace[_scratch.NodeItem[index]] / (double)(count - 1);
					}
				}
			}

			DreadLayoutEngine.Write(sub, result, slots);
			level.Boxes.Clear();
			foreach (var item in level.Items)
			{
				var node = sub.Nodes[at[item]];
				level.Boxes[item] = (node.X, node.Y, node.Width, node.Height);
			}

			for (var s = 0; s < level.Stubs.Count; s++)
			{
				level.Stubs[s].X = sub.Nodes[at[StubBase + s]].X;
				level.Stubs[s].Y = sub.Nodes[at[StubBase + s]].Y;
			}

			for (var l = 0; l < level.Lines.Count; l++)
			{
				var line = level.Lines[l];
				line.Points.Clear();
				line.Points.AddRange(sub.Edges[edgeAt[l]].Points);
				if (line.Flipped)
				{
					line.Points.Reverse();
				}

				line.Labels.Clear();
				foreach (var label in sub.Edges[edgeAt[l]].Labels)
				{
					line.Labels.Add(new LayoutPoint(label.X, label.Y));
				}
			}

			level.Width = sub.Width;
			level.Height = sub.Height;
		}

		/// <summary>The room between two legs that meet one stub, which is DeathRattleDazzle's pitch.</summary>
		private const double DreadPitch = 12;

		/// <summary>Places level <paramref name="g"/> with the corner of its contents at the point given, and the levels inside it.</summary>
		public void Place(int g, double x, double y)
		{
			var level = _levels[g];
			level.OriginX = x;
			level.OriginY = y;
			foreach (var item in level.Items)
			{
				var box = level.Boxes[item];
				if (item < _n)
				{
					graph.Nodes[item].X = x + box.X;
					graph.Nodes[item].Y = y + box.Y;
					continue;
				}

				var group = graph.Groups[item - _n];
				var inner = _levels[item - _n];
				group.X = x + box.X;
				group.Y = y + box.Y;
				group.Width = box.Width - (2 * Margin);
				group.Height = box.Height - (2 * Margin);
				Place(item - _n, group.X - (group.Width / 2) + inner.InsetX, group.Y - (group.Height / 2) + inner.InsetY);
			}
		}

		/// <summary>Where stub <paramref name="stub"/> of <paramref name="level"/> is, and the point of the group's box it runs to, through the frame's border.</summary>
		private (LayoutPoint Stub, LayoutPoint Border) Ends(Level level, Stub stub)
		{
			var group = graph.Groups[level.Group];
			var at = new LayoutPoint(level.OriginX + stub.X, level.OriginY + stub.Y);
			var first = (stub.Pin == DreadHolds.PinFirst) != Backward(level.Direction);
			return Horizontal(level.Direction)
				? (at, new LayoutPoint(first ? group.X - (group.Width / 2) - Margin : group.X + (group.Width / 2) + Margin, at.Y))
				: (at, new LayoutPoint(at.X, first ? group.Y - (group.Height / 2) - Margin : group.Y + (group.Height / 2) + Margin));
		}

		/// <summary>Writes each edge's route: the lines of its way, joined through the stubs and the frames.</summary>
		public void Routes()
		{
			for (var e = 0; e < graph.Edges.Count; e++)
			{
				check?.Tick();
				var edge = graph.Edges[e];
				edge.Points.Clear();
				var way = _ways[e];
				if (way is null)
				{
					var (ax, ay) = End(edge.Source, edge.SourceGroup);
					var (bx, by) = End(edge.Target, edge.TargetGroup);
					edge.Points.Add(new LayoutPoint(ax, ay));
					edge.Points.Add(new LayoutPoint(bx, by));
					Label(edge, Along(edge.Points, 0.5));
					continue;
				}

				var points = new List<LayoutPoint>();
				var carried = false;
				var label = new LayoutPoint(0, 0);
				foreach (var hop in way)
				{
					var level = hop.Level;
					if (hop.Enter is { } enter)
					{
						var (stub, border) = Ends(level, enter);
						points.Add(border);
						points.Add(stub);
					}

					foreach (var p in hop.Line.Points)
					{
						points.Add(new LayoutPoint(level.OriginX + p.X, level.OriginY + p.Y));
					}

					if (hop.Line.Label == e && hop.Line.Labels.Count > 0)
					{
						carried = true;
						label = new LayoutPoint(level.OriginX + hop.Line.Labels[0].X, level.OriginY + hop.Line.Labels[0].Y);
					}

					if (hop.Exit is { } exit)
					{
						var (stub, border) = Ends(level, exit);
						points.Add(stub);
						points.Add(border);
					}
				}

				edge.Points.AddRange(Tidy(points));
				if (way.Count == 1 && way[0].Line.Own)
				{
					var level = way[0].Level;
					for (var l = 0; l < edge.Labels.Count && l < way[0].Line.Labels.Count; l++)
					{
						edge.Labels[l].X = level.OriginX + way[0].Line.Labels[l].X;
						edge.Labels[l].Y = level.OriginY + way[0].Line.Labels[l].Y;
					}
				}
				else if (carried)
				{
					Label(edge, label);
				}
				else
				{
					// The edges of one line share it, so their labels stand along it in the order of the edges.
					var shared = way[Middle(way)].Line.Edges;
					Label(edge, Along(edge.Points, (shared.IndexOf(e) + 1.0) / (shared.Count + 1)));
				}
			}
		}

		private (double X, double Y) End(int node, int group) => node >= 0
			? (graph.Nodes[node].X, graph.Nodes[node].Y)
			: (graph.Groups[group].X, graph.Groups[group].Y);

		private static void Label(LayoutEdge edge, LayoutPoint at)
		{
			foreach (var label in edge.Labels)
			{
				label.X = at.X;
				label.Y = at.Y;
			}
		}

		/// <summary>The point the share <paramref name="share"/> of the way along <paramref name="points"/>.</summary>
		private static LayoutPoint Along(List<LayoutPoint> points, double share)
		{
			var length = 0.0;
			for (var i = 0; i + 1 < points.Count; i++)
			{
				length += Math.Abs(points[i + 1].X - points[i].X) + Math.Abs(points[i + 1].Y - points[i].Y);
			}

			var left = length * share;
			for (var i = 0; i + 1 < points.Count; i++)
			{
				var step = Math.Abs(points[i + 1].X - points[i].X) + Math.Abs(points[i + 1].Y - points[i].Y);
				if (step >= left && step > 0)
				{
					var t = left / step;
					return new LayoutPoint(points[i].X + ((points[i + 1].X - points[i].X) * t), points[i].Y + ((points[i + 1].Y - points[i].Y) * t));
				}

				left -= step;
			}

			return points.Count > 0 ? points[0] : new LayoutPoint(0, 0);
		}

		/// <summary>Drops repeated points and points in the middle of a straight run, and puts a corner where two points differ both ways.</summary>
		private static List<LayoutPoint> Tidy(List<LayoutPoint> points)
		{
			var square = new List<LayoutPoint>();
			foreach (var p in points)
			{
				if (square.Count > 0)
				{
					var last = square[^1];
					if (Math.Abs(last.X - p.X) < Eps && Math.Abs(last.Y - p.Y) < Eps)
					{
						continue;
					}

					if (Math.Abs(last.X - p.X) > Eps && Math.Abs(last.Y - p.Y) > Eps)
					{
						var before = square.Count > 1 ? square[^2] : last;
						square.Add(Math.Abs(before.Y - last.Y) < Eps ? new LayoutPoint(p.X, last.Y) : new LayoutPoint(last.X, p.Y));
					}
				}

				square.Add(p);
			}

			var result = new List<LayoutPoint>();
			for (var i = 0; i < square.Count; i++)
			{
				if (i > 0 && i + 1 < square.Count)
				{
					var a = result[^1];
					var b = square[i];
					var c = square[i + 1];
					var straightX = Math.Abs(a.X - b.X) < Eps && Math.Abs(b.X - c.X) < Eps && (b.Y - a.Y) * (c.Y - b.Y) > 0;
					var straightY = Math.Abs(a.Y - b.Y) < Eps && Math.Abs(b.Y - c.Y) < Eps && (b.X - a.X) * (c.X - b.X) > 0;
					if (straightX || straightY)
					{
						continue;
					}
				}

				result.Add(square[i]);
			}

			return result;
		}
	}
}
