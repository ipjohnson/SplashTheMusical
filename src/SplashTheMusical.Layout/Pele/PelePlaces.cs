namespace SplashTheMusical.Layout.Pele;

/// <summary>
/// The place stage: gives every item its place across the flow. It makes four placements, each lining an item up with
/// its median neighbour above or below, from the left or from the right, and packing the lines of items as close as
/// their rooms allow. An item's place is the mean of the two middle ones of its four.
/// </summary>
/// <remarks>
/// It follows <c>position</c> and <c>halfRoom</c> of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT, which is
/// the method of Brandes and Köpf, "Fast and simple horizontal coordinate assignment", Graph Drawing 2001, LNCS 2265.
/// The offset of an item from the root of its line, so that edges in line meet where they end on their nodes, is pele's.
/// It reads the neighbour lists in the order <see cref="PeleItems.SortNeighbours"/> leaves them.
/// </remarks>
internal sealed class PelePlaces
{
	/// <summary>
	/// 0 for the place the four layouts agree on, the mean of the two middle ones. 1 to 4 take one layout alone: each
	/// node in line with a neighbour above, from the left or from the right, or with one below.
	/// </summary>
	public int OneSided { get; set; }

	/// <summary>The width of the last <see cref="Run"/>'s layout <paramref name="side"/>, from 1 to 4, taken alone.</summary>
	public double OneSidedWidth(int side) => _widths[side - 1];

	/// <summary>The width of the place the four layouts of the last <see cref="Run"/> agreed on.</summary>
	public double BalancedWidth { get; private set; }

	private double[] _gapLeft = [];
	private double[] _gapRight = [];
	private byte[] _conflict = [];
	private int[] _root = [];
	private int[] _align = [];
	private double[] _shift = [];
	private int[] _edgeFrom = [];
	private int[] _edgeTo = [];
	private double[] _edgeWidth = [];
	private int[] _inDegree = [];
	private int[] _outStart = [];
	private int[] _outEdges = [];
	private int[] _fill = [];
	private int[] _topo = [];
	private double[] _x = [];
	private double[] _first = [];
	private double[] _second = [];
	private double[] _third = [];
	private double[] _fourth = [];
	private double[] _places = [];
	private double[] _lo = [];
	private double[] _hi = [];
	private readonly double[] _widths = new double[4];
	private readonly double[] _mins = new double[4];
	private readonly double[] _maxs = new double[4];

	/// <summary>The room an item takes across the flow from its place towards one side, with its share of the gap beside it.</summary>
	public static double HalfRoom(PeleGraph g, PeleOptions options, int item, int side)
	{
		var sep = g.Kind[item] == PeleKind.Node ? options.NodeSep : options.EdgeSep;
		return (side < 0 ? g.Left[item] : g.Right[item]) + (sep / 2);
	}

	/// <summary>The place of each of the graph's items, in a buffer this object keeps until its next run.</summary>
	public double[] Run(PeleGraph g, PeleOptions options)
	{
		var n = g.N;
		var segments = g.Segments;
		var maxRank = g.MaxRank;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var pos = g.Pos;
		_gapLeft = PeleScratch.Doubles(_gapLeft, n);
		_gapRight = PeleScratch.Doubles(_gapRight, n);
		_conflict = PeleScratch.Bytes(_conflict, segments);
		_root = PeleScratch.Ints(_root, n);
		_align = PeleScratch.Ints(_align, n);
		_shift = PeleScratch.Doubles(_shift, n);
		_edgeFrom = PeleScratch.Ints(_edgeFrom, n);
		_edgeTo = PeleScratch.Ints(_edgeTo, n);
		_edgeWidth = PeleScratch.Doubles(_edgeWidth, n);
		_inDegree = PeleScratch.Ints(_inDegree, n);
		_outStart = PeleScratch.Ints(_outStart, n + 1);
		_outEdges = PeleScratch.Ints(_outEdges, n);
		_fill = PeleScratch.Ints(_fill, n);
		_topo = PeleScratch.Ints(_topo, n);
		_x = PeleScratch.Doubles(_x, n);
		_first = PeleScratch.Doubles(_first, n);
		_second = PeleScratch.Doubles(_second, n);
		_third = PeleScratch.Doubles(_third, n);
		_fourth = PeleScratch.Doubles(_fourth, n);
		_places = PeleScratch.Doubles(_places, n);
		for (var i = 0; i < n; i++)
		{
			_gapLeft[i] = HalfRoom(g, options, i, -1);
			_gapRight[i] = HalfRoom(g, options, i, 1);
		}

		Conflicts(g);
		for (var variant = 0; variant < 4; variant++)
		{
			var result = variant == 0 ? _first : variant == 1 ? _second : variant == 2 ? _third : _fourth;
			Place(g, variant < 2, (variant & 1) == 1, result);
		}

		var narrowest = 0;
		var bestWidth = double.PositiveInfinity;
		for (var k = 0; k < 4; k++)
		{
			var placed = k == 0 ? _first : k == 1 ? _second : k == 2 ? _third : _fourth;
			var lo = double.PositiveInfinity;
			var hi = double.NegativeInfinity;
			for (var i = 0; i < n; i++)
			{
				if (placed[i] - g.Left[i] < lo)
				{
					lo = placed[i] - g.Left[i];
				}

				if (placed[i] + g.Right[i] > hi)
				{
					hi = placed[i] + g.Right[i];
				}
			}

			_mins[k] = lo;
			_maxs[k] = hi;
			if (hi - lo < bestWidth)
			{
				bestWidth = hi - lo;
				narrowest = k;
			}
		}

		for (var k = 0; k < 4; k++)
		{
			var delta = (k & 1) == 0 ? _mins[narrowest] - _mins[k] : _maxs[narrowest] - _maxs[k];
			if (delta != 0)
			{
				var placed = k == 0 ? _first : k == 1 ? _second : k == 2 ? _third : _fourth;
				for (var i = 0; i < n; i++)
				{
					placed[i] += delta;
				}
			}
		}

		for (var k = 0; k < 4; k++)
		{
			_widths[k] = _maxs[k] - _mins[k];
		}

		if (OneSided > 0)
		{
			var placed = OneSided == 1 ? _first : OneSided == 2 ? _second : OneSided == 3 ? _third : _fourth;
			Array.Copy(placed, _places, n);
			return _places;
		}

		for (var i = 0; i < n; i++)
		{
			var a = _first[i];
			var b = _second[i];
			var c = _third[i];
			var d = _fourth[i];
			double t;
			if (a > b)
			{
				t = a;
				a = b;
				b = t;
			}

			if (c > d)
			{
				t = c;
				c = d;
				d = t;
			}

			if (a > c)
			{
				c = a;
			}

			if (b > d)
			{
				b = d;
			}

			if (b > c)
			{
				t = b;
				b = c;
				c = t;
			}

			_places[i] = (b + c) / 2;
		}

		var left = double.PositiveInfinity;
		var right = double.NegativeInfinity;
		for (var i = 0; i < n; i++)
		{
			left = Math.Min(left, _places[i] - g.Left[i]);
			right = Math.Max(right, _places[i] + g.Right[i]);
		}

		BalancedWidth = n > 0 ? right - left : 0;
		return _places;
	}

	/// <summary>
	/// Moves a parent to the middle of its children, deepest rank first. A parent is a node whose every edge down leads
	/// to a node of the next rank of nodes that no other edge reaches, so a tree, and a fan inside a larger graph, are
	/// centred and nothing else moves on its own account. A node with an edge that passes a rank of nodes, as a turned
	/// edge does, is no parent. An only child keeps its parent in line with it. A rank where a parent moves is placed
	/// again in its order and no closer than <see cref="Run"/> keeps it: each item goes as far towards its place as it
	/// can pushed from the left, and from the right, and takes the middle of the two. True when an item moved.
	/// </summary>
	/// <remarks>
	/// This is our own, from the owner's pick of 2026-12-23, "symmetry over compact", and from the drawings of
	/// <c>class/ms-dotnet-arcade-1</c>, where the place stage alone stands a parent over its middle child. A parent
	/// over the middle of its children is the rule of Reingold and Tilford, "Tidier drawings of trees", IEEE
	/// Transactions on Software Engineering 7(2), 1981. It runs on the places and the gaps of the last <see cref="Run"/>.
	/// </remarks>
	public bool Centre(PeleGraph g, double[] xs)
	{
		var moved = false;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var widest = 0;
		for (var r = 0; r <= g.MaxRank; r++)
		{
			widest = Math.Max(widest, layerStart[r + 1] - layerStart[r]);
		}

		_lo = PeleScratch.Doubles(_lo, widest);
		_hi = PeleScratch.Doubles(_hi, widest);
		for (var r = g.MaxRank - 1; r >= 0; r--)
		{
			var s = layerStart[r];
			var end = layerStart[r + 1];
			var any = false;
			for (var i = s; i < end; i++)
			{
				var v = order[i];
				_lo[i - s] = xs[v];
				if (g.Kind[v] != PeleKind.Node || g.SuccStart[v + 1] == g.SuccStart[v])
				{
					continue;
				}

				var first = double.PositiveInfinity;
				var last = double.NegativeInfinity;
				var own = true;
				for (var k = g.SuccStart[v]; k < g.SuccStart[v + 1] && own; k++)
				{
					// The node the edge ends on, past its bend or label in the rank between two ranks of nodes.
					var child = g.To[g.SuccEdges[k]];
					while (Passing(g.Kind[child]))
					{
						child = g.To[g.SuccEdges[g.SuccStart[child]]];
					}

					own = g.Kind[child] == PeleKind.Node && g.Rank[child] == g.Rank[v] + g.Step && g.PredStart[child + 1] - g.PredStart[child] == 1;
					first = Math.Min(first, xs[child]);
					last = Math.Max(last, xs[child]);
				}

				if (!own)
				{
					continue;
				}

				_lo[i - s] = (first + last) / 2;
				if (Math.Abs(_lo[i - s] - xs[v]) > 0.5)
				{
					any = true;
				}
			}

			if (!any)
			{
				continue;
			}

			moved = true;
			Array.Copy(_lo, _hi, end - s);
			for (var i = s + 1; i < end; i++)
			{
				_lo[i - s] = Math.Max(_lo[i - s], _lo[i - s - 1] + _gapRight[order[i - 1]] + _gapLeft[order[i]]);
			}

			for (var i = end - 1; i > s; i--)
			{
				_hi[i - s - 1] = Math.Min(_hi[i - s - 1], _hi[i - s] - _gapRight[order[i - 1]] - _gapLeft[order[i]]);
			}

			for (var i = s; i < end; i++)
			{
				xs[order[i]] = (_lo[i - s] + _hi[i - s]) / 2;
			}
		}

		return moved;
	}

	// A segment between two nodes may not cross a segment between two bends. Those that would are marked.
	private void Conflicts(PeleGraph g)
	{
		var layerStart = g.LayerStart;
		var order = g.Order;
		var pos = g.Pos;
		Array.Clear(_conflict, 0, g.Segments);
		for (var r = 1; r <= g.MaxRank; r++)
		{
			var prevLen = layerStart[r] - layerStart[r - 1];
			var s = layerStart[r];
			var end = layerStart[r + 1];
			var k0 = 0;
			var scan = s;
			for (var i = s; i < end; i++)
			{
				var v = order[i];
				var inner = -1;
				if (Passing(g.Kind[v]))
				{
					var u = g.From[g.PredEdges[g.PredStart[v]]];
					if (Passing(g.Kind[u]))
					{
						inner = u;
					}
				}

				var k1 = inner >= 0 ? pos[inner] : prevLen;
				if (inner >= 0 || i == end - 1)
				{
					for (var j = scan; j <= i; j++)
					{
						var w = order[j];
						var passing = Passing(g.Kind[w]);
						for (var k = g.PredStart[w]; k < g.PredStart[w + 1]; k++)
						{
							var e = g.PredEdges[k];
							var up = pos[g.From[e]];
							if ((up < k0 || k1 < up) && !(passing && Passing(g.Kind[g.From[e]])))
							{
								_conflict[e] = 1;
							}
						}
					}

					scan = i + 1;
					k0 = k1;
				}
			}
		}
	}

	private static bool Passing(int kind) => kind == PeleKind.Bend || kind == PeleKind.Label;

	private void Place(PeleGraph g, bool up, bool right, double[] result)
	{
		var n = g.N;
		var maxRank = g.MaxRank;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var pos = g.Pos;
		var start = up ? g.PredStart : g.SuccStart;
		var list = up ? g.PredEdges : g.SuccEdges;
		var other = up ? g.From : g.To;
		var ownDx = up ? g.ToOffset : g.FromOffset;
		var otherDx = up ? g.FromOffset : g.ToOffset;
		var root = _root;
		var align = _align;
		var shift = _shift;
		var x = _x;
		_outStart[0] = 0;
		for (var i = 0; i < n; i++)
		{
			root[i] = i;
			align[i] = i;
			shift[i] = 0;
			_inDegree[i] = 0;
			_outStart[i + 1] = 0;
			x[i] = 0;
		}

		for (var step = 0; step <= maxRank; step++)
		{
			var r = up ? step : maxRank - step;
			var s = layerStart[r];
			var end = layerStart[r + 1];
			var adjacent = up ? r - 1 : r + 1;
			var adjacentLast = adjacent >= 0 && adjacent <= maxRank ? layerStart[adjacent + 1] - layerStart[adjacent] - 1 : 0;
			var prevIdx = -1;
			for (var i = right ? end - 1 : s; right ? i >= s : i < end; i += right ? -1 : 1)
			{
				var v = order[i];
				var from = start[v];
				var d = start[v + 1] - from;
				if (d == 0)
				{
					continue;
				}

				var lo = from + ((d - 1) >> 1);
				var hi = from + (d >> 1);
				for (var pass = 0; pass < 2; pass++)
				{
					if (pass == 1 && lo == hi)
					{
						break;
					}

					var e = list[(pass == 0) != right ? lo : hi];
					var w = other[e];
					var idx = right ? adjacentLast - pos[w] : pos[w];
					if (align[v] == v && prevIdx < idx && _conflict[e] == 0)
					{
						align[w] = v;
						root[v] = root[w];
						align[v] = root[v];
						shift[v] = shift[w] + otherDx[e] - ownDx[e];
						prevIdx = idx;
					}
				}
			}
		}

		var blockEdges = 0;
		for (var r = 0; r <= maxRank; r++)
		{
			var s = layerStart[r];
			var end = layerStart[r + 1];
			for (var i = s + 1; i < end; i++)
			{
				var a = right ? order[i] : order[i - 1];
				var b = right ? order[i - 1] : order[i];
				var sep = _gapRight[order[i - 1]] + _gapLeft[order[i]];
				_edgeFrom[blockEdges] = root[a];
				_edgeTo[blockEdges] = root[b];
				_edgeWidth[blockEdges] = right ? sep - shift[a] + shift[b] : sep + shift[a] - shift[b];
				_inDegree[root[b]]++;
				_outStart[root[a] + 1]++;
				blockEdges++;
			}
		}

		for (var i = 0; i < n; i++)
		{
			_outStart[i + 1] += _outStart[i];
		}

		for (var i = 0; i < n; i++)
		{
			_fill[i] = _outStart[i];
		}

		for (var e = 0; e < blockEdges; e++)
		{
			_outEdges[_fill[_edgeFrom[e]]++] = e;
		}

		var count = 0;
		for (var i = 0; i < n; i++)
		{
			if (root[i] == i && _inDegree[i] == 0)
			{
				_topo[count++] = i;
			}
		}

		for (var q = 0; q < count; q++)
		{
			var v = _topo[q];
			for (var k = _outStart[v]; k < _outStart[v + 1]; k++)
			{
				var e = _outEdges[k];
				var w = _edgeTo[e];
				if (x[v] + _edgeWidth[e] > x[w])
				{
					x[w] = x[v] + _edgeWidth[e];
				}

				if (--_inDegree[w] == 0)
				{
					_topo[count++] = w;
				}
			}
		}

		for (var q = count - 1; q >= 0; q--)
		{
			var v = _topo[q];
			var min = double.PositiveInfinity;
			for (var k = _outStart[v]; k < _outStart[v + 1]; k++)
			{
				var e = _outEdges[k];
				var cand = x[_edgeTo[e]] - _edgeWidth[e];
				if (cand < min)
				{
					min = cand;
				}
			}

			if (!double.IsPositiveInfinity(min) && min > x[v])
			{
				x[v] = min;
			}
		}

		for (var i = 0; i < n; i++)
		{
			result[i] = (right ? -x[root[i]] : x[root[i]]) + shift[i];
		}
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_gapLeft.Length + _gapRight.Length + _conflict.Length + _root.Length + _align.Length + _shift.Length
		+ _edgeFrom.Length + _edgeTo.Length + _edgeWidth.Length + _inDegree.Length + _outStart.Length
		+ _outEdges.Length + _fill.Length + _topo.Length + _x.Length + _first.Length + _second.Length
		+ _third.Length + _fourth.Length + _places.Length + _lo.Length + _hi.Length + _widths.Length
		+ _mins.Length + _maxs.Length;
}
