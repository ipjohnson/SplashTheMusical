namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Finds the way of each edge of a nesting over the places of <see cref="FigureNestPlacer"/>: the cheapest one of level and
/// upright parts on a grid whose lines run beside the blocks.
/// </summary>
/// <remarks>
/// <para>
/// A way keeps <see cref="Clear"/> from each card, each text and each other line that it runs along. It crosses the
/// border of a frame that holds one of the edge's two blocks, and stays out of a frame that holds neither. It may cross the
/// seam, where the frames of both halves have no border, between two frames that each hold one of the blocks.
/// </para>
/// <para>
/// A way that is found is in the way of the next one, which may cross it and not run along it.
/// </para>
/// </remarks>
internal sealed class FigureNestGrid
{
	/// <summary>The least gap between a line and what it runs along.</summary>
	public const double Clear = 8;

	/// <summary>The least gap between the end of a line and another line.</summary>
	private const double EndClear = 12;

	/// <summary>The straight part that a line starts with, and the one it ends with, which has an arrow.</summary>
	private const double StartStem = 8;
	private const double EndStem = 16;

	/// <summary>The least gap between the corner of a block and the end of a line.</summary>
	private const double Corner = 12;

	/// <summary>The gap between two ends at one side of a block.</summary>
	private const double PortGap = 12;

	/// <summary>The gap between two places at one side of a block for lines that keep room for their texts.</summary>
	private const double WidePortGap = 48;

	/// <summary>The further places over and under a block where a line may run when one keeps the others away.</summary>
	private const int ApartLanes = 12;
	private const double Slack = 0.01;

	// What a way costs beside its length: a bend, a crossing of another line, and how far an end is from the middle of its side.
	private const double BendCost = 30;
	private const double CrossingCost = 60;
	private const double OffMiddleCost = 0.25;

	/// <summary>The steps from a point of the grid, by direction: right, down, left and up.</summary>
	private static readonly int[] StepX = [1, 0, -1, 0];
	private static readonly int[] StepY = [0, 1, 0, -1];

	private readonly Checkpoint _checkpoint;
	private readonly List<FigureNestFrame> _frames;
	private readonly double? _seam;

	// The boxes that no line enters.
	private readonly List<FigureBox> _solids;
	private readonly double[] _xs;
	private readonly double[] _ys;

	// For the part of the grid from each point to the next one at its right, or under it: whether a line may run there, and
	// how many lines it crosses.
	private readonly bool[] _noLevel;
	private readonly bool[] _noUpright;
	private readonly int[] _levelCrossings;
	private readonly int[] _uprightCrossings;

	/// <summary>The innermost frame around each point, or -1.</summary>
	private readonly int[] _regions;

	/// <summary>The frames that hold each frame directly.</summary>
	private readonly List<int>[] _parents;

	// The parts of the lines so far, and their ends.
	private readonly List<FigureBox> _lines = [];
	private readonly List<FigurePoint> _ends = [];

	// The cheapest way to each point in each direction, which holds for the search that _searched names.
	private readonly double[] _costs;
	private readonly int[] _from;
	private readonly int[] _seen;
	private int _search;

	/// <param name="solids">The cards, and the words of the frames and over them.</param>
	/// <param name="ends">The boxes that edges start or end at, each with the number of its edges.</param>
	/// <param name="gap">The gap between two blocks, which decides how many lines may run there.</param>
	/// <param name="hasApart">Whether a line keeps the others away for its text, which then run further from the blocks.</param>
	public FigureNestGrid(FigureNestPlaces nest, Dictionary<FigureBlock, List<FigureBlock>> holders, List<FigureBox> solids, List<(FigureBox Box, int Edges)> ends, double gap, bool hasApart, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(nest);
		ArgumentNullException.ThrowIfNull(holders);
		ArgumentNullException.ThrowIfNull(ends);
		_checkpoint = checkpoint;
		_frames = nest.Frames;
		_seam = nest.Seam;
		_solids = solids;
		var (xs, ys) = (new List<double>(), new List<double>());
		var lanes = Math.Max(2, (int)Math.Floor(gap / Clear) - 1);
		foreach (var card in nest.Cards)
		{
			AddAround(card.Box, lanes, xs, ys);
		}

		foreach (var shared in nest.Shared)
		{
			AddAround(shared.Box, lanes, xs, ys);
		}

		foreach (var frame in nest.Frames)
		{
			AddAround(frame.Box, lanes, xs, ys);
			for (var i = 1; i <= lanes; i++)
			{
				xs.Add(frame.Box.X + (i * Clear));
				xs.Add(frame.Box.Right - (i * Clear));
				ys.Add(frame.Box.Bottom - (i * Clear));
			}
		}

		for (var i = lanes + 1; hasApart && i <= lanes + ApartLanes; i++)
		{
			foreach (var (box, _) in ends)
			{
				ys.Add(box.Y - (i * Clear));
				ys.Add(box.Bottom + (i * Clear));
			}
		}

		foreach (var (box, edges) in ends)
		{
			for (var offset = WidePortGap; edges > 1 && offset < box.Width / 2; offset += WidePortGap)
			{
				xs.Add(box.MiddleX + offset);
				xs.Add(box.MiddleX - offset);
			}

			for (var i = 0; i < edges; i++)
			{
				var offset = (i + 1) / 2 * (i % 2 == 0 ? PortGap : -PortGap);
				if (Math.Abs(offset) > Math.Max(box.Width, box.Height) / 2)
				{
					break;
				}

				xs.Add(box.MiddleX + offset);
				ys.Add(box.MiddleY + offset);
			}
		}

		(_xs, _ys) = (Sorted(xs), Sorted(ys));
		var size = _xs.Length * _ys.Length;
		(_noLevel, _noUpright) = (new bool[size], new bool[size]);
		(_levelCrossings, _uprightCrossings) = (new int[size], new int[size]);
		(_costs, _from, _seen) = (new double[size * 4], new int[size * 4], new int[size * 4]);
		_regions = new int[size];
		Array.Fill(_regions, -1);
		foreach (var solid in solids)
		{
			Close(solid.X - Clear, solid.Right + Clear, solid.Y - Clear, solid.Bottom + Clear, level: true, upright: true);
		}

		var places = new Dictionary<FigureBlock, int>();
		for (var i = 0; i < _frames.Count; i++)
		{
			_checkpoint.Check();
			places.Add(_frames[i].Block, i);
			AddFrame(i);
		}

		_parents = new List<int>[_frames.Count];
		for (var i = 0; i < _frames.Count; i++)
		{
			_parents[i] = [];
			foreach (var holder in holders.GetValueOrDefault(_frames[i].Block) ?? [])
			{
				_parents[i].Add(places[holder]);
			}
		}
	}

	private static void AddAround(FigureBox box, int lanes, List<double> xs, List<double> ys)
	{
		for (var i = 1; i <= lanes; i++)
		{
			xs.Add(box.X - (i * Clear));
			xs.Add(box.Right + (i * Clear));
			ys.Add(box.Y - (i * Clear));
			ys.Add(box.Bottom + (i * Clear));
		}
	}

	/// <summary>The values in their order, each once.</summary>
	private static double[] Sorted(List<double> values)
	{
		values.Sort(static (a, b) => a.CompareTo(b));
		var sorted = new List<double>();
		foreach (var value in values)
		{
			if (sorted.Count == 0 || sorted[^1] != value)
			{
				sorted.Add(value);
			}
		}

		return [.. sorted];
	}

	/// <summary>Writes down which points are in a frame, and keeps lines from running along its border.</summary>
	private void AddFrame(int index)
	{
		var (box, opening) = (_frames[index].Box, _frames[index].Opening);
		for (var j = After(_ys, box.Y - Slack); j < _ys.Length && _ys[j] < box.Bottom; j++)
		{
			for (var i = After(_xs, box.X - Slack); i < _xs.Length && _xs[i] < box.Right; i++)
			{
				_regions[(j * _xs.Length) + i] = index;
			}
		}

		// A line that turns on the seam is beside the end of the border there too.
		foreach (var y in new[] { box.Y, box.Bottom })
		{
			Close(box.X - Clear, box.Right + Clear, y - Clear, y + Clear, level: true, upright: false);
		}

		if (opening != FigureNestOpening.Left)
		{
			Close(box.X - Clear, box.X + Clear, box.Y - Clear, box.Bottom + Clear, level: false, upright: true);
		}

		if (opening != FigureNestOpening.Right)
		{
			Close(box.Right - Clear, box.Right + Clear, box.Y - Clear, box.Bottom + Clear, level: false, upright: true);
		}
	}

	/// <summary>The place of the first value that is greater.</summary>
	private static int After(double[] values, double value)
	{
		var (low, high) = (0, values.Length);
		while (low < high)
		{
			var middle = (low + high) / 2;
			if (values[middle] > value)
			{
				high = middle;
			}
			else
			{
				low = middle + 1;
			}
		}

		return low;
	}

	/// <summary>Keeps later lines out of a box. A line may run along its sides.</summary>
	private void Close(double left, double right, double top, double bottom, bool level, bool upright)
	{
		var width = _xs.Length;
		if (level)
		{
			for (var j = After(_ys, top + Slack); j < _ys.Length && _ys[j] < bottom - Slack; j++)
			{
				for (var i = Math.Max(0, After(_xs, left + Slack) - 1); i < width - 1 && _xs[i] < right - Slack; i++)
				{
					_noLevel[(j * width) + i] = true;
				}
			}
		}

		if (upright)
		{
			for (var j = Math.Max(0, After(_ys, top + Slack) - 1); j < _ys.Length - 1 && _ys[j] < bottom - Slack; j++)
			{
				for (var i = After(_xs, left + Slack); i < width && _xs[i] < right - Slack; i++)
				{
					_noUpright[(j * width) + i] = true;
				}
			}
		}
	}

	/// <summary>The cheapest way from a block to another one, or <c>null</c> when there is none. Later ways keep clear of it.</summary>
	/// <param name="holds">How many of the two blocks each frame holds, at any depth.</param>
	/// <param name="onlyUpright">Whether the way leaves both blocks at the top or the bottom, where the gaps have room for a text.</param>
	/// <param name="apart">How far later lines stay from the upright parts of this one and from its level ones, so that its text has room there.</param>
	public List<FigurePoint>? Find(End from, End to, int[] holds, bool onlyUpright, (double Upright, double Level) apart)
	{
		ArgumentNullException.ThrowIfNull(from);
		ArgumentNullException.ThrowIfNull(to);
		ArgumentNullException.ThrowIfNull(holds);
		_search++;
		var heap = new Heap();
		var (starts, targets) = (Ports(from, StartStem, holds, onlyUpright), Ports(to, EndStem, holds, onlyUpright));
		var byPoint = new Dictionary<int, List<Port>>();
		foreach (var target in targets)
		{
			if (!byPoint.TryGetValue(target.At, out var ports))
			{
				ports = [];
				byPoint.Add(target.At, ports);
			}

			ports.Add(target);
		}

		var startOf = new Dictionary<int, Port>();
		foreach (var start in starts)
		{
			var node = (start.At * 4) + start.Direction;
			if (Reach(node, -1, start.Cost))
			{
				startOf[node] = start;
				heap.Add(start.Cost + Rest(start.At, to.Box), node);
			}
		}

		var (best, last, end) = (double.PositiveInfinity, -1, (Port?)null);
		while (heap.Count > 0)
		{
			_checkpoint.Check();
			var (estimate, node) = heap.Take();
			if (estimate >= best)
			{
				break;
			}

			var (at, direction, cost) = (node / 4, node % 4, _costs[node]);
			if (estimate > cost + Rest(at, to.Box) + Slack)
			{
				continue;
			}

			foreach (var target in byPoint.GetValueOrDefault(at) ?? [])
			{
				// The port's direction leads away from its block.
				var into = (target.Direction + 2) % 4;
				var total = cost + target.Cost + (into == direction ? 0 : BendCost);
				if ((into + 2) % 4 != direction && total < best)
				{
					(best, last, end) = (total, node, target);
				}
			}

			for (var next = 0; next < 4; next++)
			{
				if ((next + 2) % 4 != direction && Step(at, next, holds, out var to2, out var price))
				{
					var (other, sum) = ((to2 * 4) + next, cost + price + (next == direction ? 0 : BendCost));
					if (Reach(other, node, sum))
					{
						heap.Add(sum + Rest(to2, to.Box), other);
					}
				}
			}
		}

		if (end is null)
		{
			return null;
		}

		var points = new List<FigurePoint> { end.Point };
		var first = last;
		for (var node = last; node >= 0; node = _from[node])
		{
			points.Add(PointAt(node / 4));
			first = node;
		}

		points.Add(startOf[first].Point);
		points.Reverse();
		var way = Corners(points);
		Add(way, Math.Max(apart.Upright, Clear), Math.Max(apart.Level, Clear));
		return way;
	}

	/// <summary>Keeps the cost of a point when it is the least so far.</summary>
	private bool Reach(int node, int from, double cost)
	{
		if (_seen[node] == _search && _costs[node] <= cost)
		{
			return false;
		}

		(_seen[node], _costs[node], _from[node]) = (_search, cost, from);
		return true;
	}

	private FigurePoint PointAt(int at) => new(_xs[at % _xs.Length], _ys[at / _xs.Length]);

	/// <summary>The least length from a point to a box.</summary>
	private double Rest(int at, FigureBox box)
	{
		var point = PointAt(at);
		return Math.Max(0, Math.Max(box.X - point.X, point.X - box.Right)) + Math.Max(0, Math.Max(box.Y - point.Y, point.Y - box.Bottom));
	}

	/// <summary>Whether a line may go from a point to the next one, and what that costs.</summary>
	private bool Step(int at, int direction, int[] holds, out int to, out double cost)
	{
		var width = _xs.Length;
		var (i, j) = ((at % width) + StepX[direction], (at / width) + StepY[direction]);
		(to, cost) = (at, 0);
		if (i < 0 || j < 0 || i >= width || j >= _ys.Length)
		{
			return false;
		}

		to = (j * width) + i;
		var part = Math.Min(at, to);
		var isLevel = direction % 2 == 0;
		if (isLevel ? _noLevel[part] : _noUpright[part])
		{
			return false;
		}

		var (low, high) = (_regions[part], _regions[Math.Max(at, to)]);
		if (isLevel)
		{
			var crossesSeam = _seam is { } seam && _xs[part % width] < seam && _xs[(part % width) + 1] >= seam;
			if (!MayCross(low, high, holds, crossesSeam))
			{
				return false;
			}

			cost = _xs[(part % width) + 1] - _xs[part % width] + (_levelCrossings[part] * CrossingCost);
			return true;
		}

		// A line on the seam itself lies in both halves.
		if (!MayCross(low, high, holds, crossesSeam: false)
			|| (_xs[i] == _seam && i > 0 && !MayCross(_regions[part - 1], _regions[part - 1 + width], holds, crossesSeam: false)))
		{
			return false;
		}

		cost = _ys[(part / width) + 1] - _ys[part / width] + (_uprightCrossings[part] * CrossingCost);
		return true;
	}

	/// <summary>Whether a line may go from one frame to another, where -1 is what is around them all.</summary>
	private bool MayCross(int from, int to, int[] holds, bool crossesSeam)
	{
		if ((from >= 0 && holds[from] == 0) || (to >= 0 && holds[to] == 0))
		{
			return false;
		}

		return from == to || crossesSeam || IsInto(from, to, holds) || IsInto(to, from, holds);
	}

	/// <summary>Whether a frame stands in another one, or in none for -1, and holds one of the two blocks.</summary>
	private bool IsInto(int outer, int inner, int[] holds) =>
		inner >= 0 && holds[inner] == 1 && (outer < 0 ? _parents[inner].Count == 0 : _parents[inner].Contains(outer));

	/// <summary>The places where a line may leave a block, each at the point of the grid that its first part leads to.</summary>
	private List<Port> Ports(End end, double stem, int[] holds, bool onlyUpright)
	{
		var (box, margin) = (end.Box, Math.Max(Corner, end.Radius));
		var ports = new List<Port>();
		for (var direction = 0; direction < 4; direction++)
		{
			var isLevel = direction % 2 == 0;
			if ((isLevel && onlyUpright) || (direction == 0 && end.Opening == FigureNestOpening.Right) || (direction == 2 && end.Opening == FigureNestOpening.Left))
			{
				continue;
			}

			var side = direction switch { 0 => box.Right, 1 => box.Bottom, 2 => box.X, _ => box.Y };
			var lane = IndexOf(isLevel ? _xs : _ys, side + (stem * (isLevel ? StepX[direction] : StepY[direction])));
			if (lane < 0)
			{
				continue;
			}

			var along = isLevel ? _ys : _xs;
			var (first, last, middle) = isLevel ? (box.Y + margin, box.Bottom - margin, box.MiddleY) : (box.X + margin, box.Right - margin, box.MiddleX);

			// A pill has one place at its round sides.
			(first, last) = first > last ? (middle, middle) : (first, last);
			for (var i = After(along, first - Slack); i < along.Length && along[i] <= last + Slack; i++)
			{
				var (at, point) = isLevel
					? ((i * _xs.Length) + lane, new FigurePoint(side, along[i]))
					: ((lane * _xs.Length) + i, new FigurePoint(along[i], side));
				var region = _regions[at];
				if ((region < 0 || holds[region] > 0) && IsFree(point, PointAt(at), box))
				{
					ports.Add(new Port(at, direction, point, stem + (Math.Abs(along[i] - middle) * OffMiddleCost)));
				}
			}
		}

		return ports;
	}

	private static int IndexOf(double[] values, double value)
	{
		var at = After(values, value - Slack);
		return at < values.Length && values[at] <= value + Slack ? at : -1;
	}

	/// <summary>Whether the first part of a line, from its block to the grid, keeps clear of everything else.</summary>
	private bool IsFree(FigurePoint from, FigurePoint to, FigureBox own)
	{
		var part = BoxOf(from, to);
		foreach (var solid in _solids)
		{
			if (!IsSame(solid, own) && IsNear(part, solid, Clear))
			{
				return false;
			}
		}

		foreach (var line in _lines)
		{
			if (IsNear(part, line, Clear))
			{
				return false;
			}
		}

		foreach (var end in _ends)
		{
			if (IsNear(part, new FigureBox(end.X, end.Y, 0, 0), EndClear))
			{
				return false;
			}
		}

		return true;
	}

	private static bool IsSame(FigureBox a, FigureBox b) => a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;

	private static bool IsNear(FigureBox a, FigureBox b, double gap) =>
		a.X < b.Right + gap - Slack && b.X < a.Right + gap - Slack && a.Y < b.Bottom + gap - Slack && b.Y < a.Bottom + gap - Slack;

	public static FigureBox BoxOf(FigurePoint from, FigurePoint to) =>
		new(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y), Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y));

	/// <summary>The ends of a line and the points where it turns.</summary>
	private static List<FigurePoint> Corners(List<FigurePoint> points)
	{
		var corners = new List<FigurePoint> { points[0] };
		for (var i = 1; i < points.Count - 1; i++)
		{
			var (before, point, after) = (corners[^1], points[i], points[i + 1]);
			if (!(before.X == point.X && point.X == after.X) && !(before.Y == point.Y && point.Y == after.Y))
			{
				corners.Add(point);
			}
		}

		corners.Add(points[^1]);
		return corners;
	}

	/// <summary>Keeps later lines from running along a line, and from crossing it near its ends and its corners.</summary>
	private void Add(List<FigurePoint> way, double upright, double level)
	{
		for (var i = 1; i < way.Count; i++)
		{
			var box = BoxOf(way[i - 1], way[i]);
			_lines.Add(box);
			var isLevel = box.Height == 0;
			var (across, along) = isLevel ? (Clear, level) : (upright, Clear);
			Close(box.X - across, box.Right + across, box.Y - along, box.Bottom + along, isLevel, !isLevel);
			var width = _xs.Length;
			if (isLevel)
			{
				var j = After(_ys, box.Y + Slack) - 1;
				for (var x = After(_xs, box.X - Slack); j >= 0 && x < width && _xs[x] <= box.Right + Slack; x++)
				{
					_uprightCrossings[(j * width) + x]++;
				}
			}
			else
			{
				var x = After(_xs, box.X + Slack) - 1;
				for (var j = After(_ys, box.Y - Slack); x >= 0 && j < _ys.Length && _ys[j] <= box.Bottom + Slack; j++)
				{
					_levelCrossings[(j * width) + x]++;
				}
			}
		}

		for (var i = 0; i < way.Count; i++)
		{
			var gap = i == 0 || i == way.Count - 1 ? EndClear : Clear;
			Close(way[i].X - gap, way[i].X + gap, way[i].Y - gap, way[i].Y + gap, level: true, upright: true);
		}

		_ends.Add(way[0]);
		_ends.Add(way[^1]);
	}

	/// <summary>A block that an edge starts or ends at.</summary>
	public sealed class End(FigureBox box, double radius, FigureNestOpening opening)
	{
		public FigureBox Box { get; } = box;

		public double Radius { get; } = radius;

		/// <summary>The side at which the block is a frame without a border, where no line ends.</summary>
		public FigureNestOpening Opening { get; } = opening;
	}

	/// <summary>A place where a line may leave a block.</summary>
	/// <param name="at">The point of the grid that the first part leads to.</param>
	private sealed class Port(int at, int direction, FigurePoint point, double cost)
	{
		public int At { get; } = at;

		/// <summary>The direction away from the block.</summary>
		public int Direction { get; } = direction;

		public FigurePoint Point { get; } = point;

		public double Cost { get; } = cost;
	}

	/// <summary>The points that wait for a search, the one with the least cost first. Of equal costs, the one with the least number is first.</summary>
	private sealed class Heap
	{
		private readonly List<(double Cost, int Node)> _items = [];

		public int Count => _items.Count;

		public void Add(double cost, int node)
		{
			_items.Add((cost, node));
			for (var at = _items.Count - 1; at > 0 && IsBefore(_items[at], _items[(at - 1) / 2]); at = (at - 1) / 2)
			{
				Swap(at, (at - 1) / 2);
			}
		}

		public (double Cost, int Node) Take()
		{
			var first = _items[0];
			_items[0] = _items[^1];
			_items.RemoveAt(_items.Count - 1);
			for (var at = 0; ;)
			{
				var (least, left) = (at, (2 * at) + 1);
				for (var child = left; child <= left + 1 && child < _items.Count; child++)
				{
					least = IsBefore(_items[child], _items[least]) ? child : least;
				}

				if (least == at)
				{
					return first;
				}

				Swap(at, least);
				at = least;
			}
		}

		private static bool IsBefore((double Cost, int Node) a, (double Cost, int Node) b) => a.Cost < b.Cost || (a.Cost == b.Cost && a.Node < b.Node);

		private void Swap(int a, int b) => (_items[a], _items[b]) = (_items[b], _items[a]);
	}
}
