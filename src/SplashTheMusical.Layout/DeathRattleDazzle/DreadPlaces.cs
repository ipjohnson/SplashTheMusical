namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The place stage: gives every item its place across the flow. It makes four placements, each lining an item up with
/// its median neighbour above or below, from the left or from the right, and packing the lines of items as close as
/// their rooms allow. An item's place is the mean of the two middle ones of its four. With
/// <see cref="DreadOptions.Pack"/> the parts of a level that no edge joins are each placed alone and then set against
/// each other's outlines, <see cref="Pack"/>.
/// </summary>
/// <remarks>
/// It follows <c>position</c> and <c>halfRoom</c> of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT, which is
/// the method of Brandes and Köpf, "Fast and simple horizontal coordinate assignment", Graph Drawing 2001, LNCS 2265.
/// The offset of an item from the root of its line, so that edges in line meet where they end on their nodes, is pele's.
/// It reads the neighbour lists in the order <see cref="DreadItems.SortNeighbours"/> leaves them. Placing the parts
/// alone and packing them is our own. Setting one part against the outline of another, rank by rank, is how Reingold
/// and Tilford, "Tidier drawings of trees", IEEE Transactions on Software Engineering 7(2), 1981, set subtrees.
/// </remarks>
internal sealed class DreadPlaces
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
	// What a part may add to the width of a level and still count as adding nothing.
	private const double Free = 1;

	private int[] _part = [];
	private int[] _link = [];
	private int[] _partStamp = [];
	private int[] _partSeen = [];
	private int _stamp;
	private int _packed;
	private int _largest;
	private double[] _partLo = [];
	private double[] _partHi = [];
	private double[] _partShift = [];
	private double[] _packShift = [];
	private byte[] _packSide = [];
	private int[] _partTop = [];
	private int[] _partBottom = [];
	private int[] _partAt = [];
	private double[] _outLeft = [];
	private double[] _outRight = [];
	private double[] _profLeft = [];
	private double[] _profRight = [];
	private int[] _spare = [];
	private readonly double[] _widths = new double[4];
	private readonly double[] _mins = new double[4];
	private readonly double[] _maxs = new double[4];

	/// <summary>The room an item takes across the flow from its place towards one side, with its share of the gap beside it.</summary>
	public static double HalfRoom(DreadGraph g, DreadOptions options, int item, int side)
	{
		var sep = g.Kind[item] == DreadKind.Node ? options.NodeSep : options.EdgeSep;
		return (side < 0 ? g.Left[item] : g.Right[item]) + (sep / 2);
	}

	/// <summary>The place of each of the graph's items, in a buffer this object keeps until its next run.</summary>
	public double[] Run(DreadGraph g, DreadOptions options)
	{
		var n = g.N;
		var segments = g.Segments;
		var maxRank = g.MaxRank;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var pos = g.Pos;
		_gapLeft = DreadScratch.Doubles(_gapLeft, n);
		_gapRight = DreadScratch.Doubles(_gapRight, n);
		_conflict = DreadScratch.Bytes(_conflict, segments);
		_root = DreadScratch.Ints(_root, n);
		_align = DreadScratch.Ints(_align, n);
		_shift = DreadScratch.Doubles(_shift, n);
		_edgeFrom = DreadScratch.Ints(_edgeFrom, n);
		_edgeTo = DreadScratch.Ints(_edgeTo, n);
		_edgeWidth = DreadScratch.Doubles(_edgeWidth, n);
		_inDegree = DreadScratch.Ints(_inDegree, n);
		_outStart = DreadScratch.Ints(_outStart, n + 1);
		_outEdges = DreadScratch.Ints(_outEdges, n);
		_fill = DreadScratch.Ints(_fill, n);
		_topo = DreadScratch.Ints(_topo, n);
		_x = DreadScratch.Doubles(_x, n);
		_first = DreadScratch.Doubles(_first, n);
		_second = DreadScratch.Doubles(_second, n);
		_third = DreadScratch.Doubles(_third, n);
		_fourth = DreadScratch.Doubles(_fourth, n);
		_places = DreadScratch.Doubles(_places, n);
		for (var i = 0; i < n; i++)
		{
			_gapLeft[i] = HalfRoom(g, options, i, -1);
			_gapRight[i] = HalfRoom(g, options, i, 1);
		}

		Conflicts(g);
		_packed = 1;
		var parts = options.Pack && !options.KeepOrder && !g.HasGroups ? Parts(g) : 1;
		for (var variant = 0; variant < 4; variant++)
		{
			var result = variant == 0 ? _first : variant == 1 ? _second : variant == 2 ? _third : _fourth;
			Place(g, variant < 2, (variant & 1) == 1, result, parts);
		}

		if (parts > 1)
		{
			return Packed(g, parts);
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

		Balance(n);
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

	// Numbers the parts of the level that no segment joins in _part, in the order the order stage left them: by rank,
	// and from the left in a rank. Gives how many there are, or 1 for a level with a port, whose places along the
	// border the level above has a say in.
	private int Parts(DreadGraph g)
	{
		var n = g.N;
		_part = DreadScratch.Ints(_part, n);
		_link = DreadScratch.Ints(_link, n);
		for (var i = 0; i < n; i++)
		{
			if (g.Kind[i] == DreadKind.StartPort || g.Kind[i] == DreadKind.EndPort)
			{
				return 1;
			}

			_link[i] = i;
		}

		for (var e = 0; e < g.Segments; e++)
		{
			var a = Find(g.From[e]);
			var b = Find(g.To[e]);
			if (a < b)
			{
				_link[b] = a;
			}
			else if (b < a)
			{
				_link[a] = b;
			}
		}

		for (var i = 0; i < n; i++)
		{
			_part[i] = -1;
		}

		var count = 0;
		for (var at = 0; at < n; at++)
		{
			var first = Find(g.Order[at]);
			if (_part[first] < 0)
			{
				_part[first] = count++;
			}
		}

		for (var i = 0; i < n; i++)
		{
			_part[i] = _part[Find(i)];
		}

		_partStamp = DreadScratch.Ints(_partStamp, count);
		_partSeen = DreadScratch.Ints(_partSeen, count);
		Array.Clear(_partStamp, 0, count);
		_stamp = 0;
		return count;
	}

	private int Find(int i)
	{
		while (_link[i] != i)
		{
			_link[i] = _link[_link[i]];
			i = _link[i];
		}

		return i;
	}

	// The places of a level of several parts. Each part's four layouts are brought into line with its narrowest, as
	// Run does for a whole level, and the parts are then packed.
	private double[] Packed(DreadGraph g, int parts)
	{
		var n = g.N;
		_partLo = DreadScratch.Doubles(_partLo, 4 * parts);
		_partHi = DreadScratch.Doubles(_partHi, 4 * parts);
		_partShift = DreadScratch.Doubles(_partShift, 4 * parts);
		for (var k = 0; k < 4 * parts; k++)
		{
			_partLo[k] = double.PositiveInfinity;
			_partHi[k] = double.NegativeInfinity;
		}

		for (var k = 0; k < 4; k++)
		{
			var placed = k == 0 ? _first : k == 1 ? _second : k == 2 ? _third : _fourth;
			for (var i = 0; i < n; i++)
			{
				var at = (4 * _part[i]) + k;
				_partLo[at] = Math.Min(_partLo[at], placed[i] - g.Left[i]);
				_partHi[at] = Math.Max(_partHi[at], placed[i] + g.Right[i]);
			}
		}

		for (var part = 0; part < parts; part++)
		{
			var narrowest = 0;
			for (var k = 1; k < 4; k++)
			{
				if (_partHi[(4 * part) + k] - _partLo[(4 * part) + k] < _partHi[(4 * part) + narrowest] - _partLo[(4 * part) + narrowest])
				{
					narrowest = k;
				}
			}

			for (var k = 0; k < 4; k++)
			{
				_partShift[(4 * part) + k] = (k & 1) == 0
					? _partLo[(4 * part) + narrowest] - _partLo[(4 * part) + k]
					: _partHi[(4 * part) + narrowest] - _partHi[(4 * part) + k];
			}
		}

		for (var k = 0; k < 4; k++)
		{
			var placed = k == 0 ? _first : k == 1 ? _second : k == 2 ? _third : _fourth;
			for (var i = 0; i < n; i++)
			{
				placed[i] += _partShift[(4 * _part[i]) + k];
			}

			if (OneSided != k + 1)
			{
				Array.Copy(placed, _places, n);
				_widths[k] = Pack(g, _places, parts, false);
			}
		}

		if (OneSided > 0)
		{
			var placed = OneSided == 1 ? _first : OneSided == 2 ? _second : OneSided == 3 ? _third : _fourth;
			Array.Copy(placed, _places, n);
			_widths[OneSided - 1] = Pack(g, _places, parts, true);
			return _places;
		}

		Balance(n);
		BalancedWidth = Pack(g, _places, parts, true);
		return _places;
	}

	/// <summary>
	/// Sets the parts of a level against each other and gives the width they take. The part that takes the most room
	/// stays where it is. Each other part is moved across the flow until it meets what is placed, where the ranks they
	/// share allow, so a part of few ranks may stand in a hollow of a larger one. A part keeps the side of the largest
	/// that the order stage gave it, unless it widens the level there and adds nothing to it on the other side. The
	/// parts of each side then stand in the order they had from left to right. With <paramref name="apply"/> the
	/// places move and each rank's order follows them.
	/// </summary>
	private double Pack(DreadGraph g, double[] xs, int parts, bool apply)
	{
		Outline(g, xs, parts);
		var largest = 0;
		var most = -1.0;
		for (var part = 0; part < parts; part++)
		{
			var room = (PartRight(part) - PartLeft(part)) * (_partBottom[part] - _partTop[part] + 1);
			if (room > most)
			{
				most = room;
				largest = part;
			}
		}

		// The first round finds the side of each part: after the largest come the parts to its right, nearest first,
		// and then those to its left, nearest first.
		var ranks = g.MaxRank + 1;
		_packSide = DreadScratch.Bytes(_packSide, parts);
		ClearOutline(ranks);
		var left = PartLeft(largest);
		var right = PartRight(largest);
		Take(largest, 0);
		for (var step = 1; step < parts; step++)
		{
			var part = step < parts - largest ? largest + step : parts - 1 - step;
			var toRight = Meet(part, false, left);
			var toLeft = Meet(part, true, left);
			var widthRight = Math.Max(right, PartRight(part) + toRight) - Math.Min(left, PartLeft(part) + toRight);
			var widthLeft = Math.Max(right, PartRight(part) + toLeft) - Math.Min(left, PartLeft(part) + toLeft);
			var width = right - left;
			var onLeft = part > largest
				? widthRight > width + Free && widthLeft <= width + Free
				: !(widthLeft > width + Free && widthRight <= width + Free);
			var shift = onLeft ? toLeft : toRight;
			_packSide[part] = onLeft ? (byte)1 : (byte)0;
			left = Math.Min(left, PartLeft(part) + shift);
			right = Math.Max(right, PartRight(part) + shift);
			Take(part, shift);
		}

		var taken = Set(g, parts, largest);
		if (apply)
		{
			_packed = parts;
			_largest = largest;
			Move(g, xs);
		}

		return taken;
	}

	/// <summary>
	/// Sets the parts against each other again, each on the side the last <see cref="Run"/> gave it, after
	/// <see cref="Centre"/> moved items of <paramref name="xs"/>. It does nothing for a level that was not packed.
	/// </summary>
	public void Repack(DreadGraph g, double[] xs)
	{
		if (_packed <= 1)
		{
			return;
		}

		Outline(g, xs, _packed);
		Set(g, _packed, _largest);
		Move(g, xs);
	}

	// The outline of each part at `xs`: its first and last rank, and for each rank between them how far its items and
	// their share of the gaps beside them reach to the left and to the right.
	private void Outline(DreadGraph g, double[] xs, int parts)
	{
		var n = g.N;
		var ranks = g.MaxRank + 1;
		_partTop = DreadScratch.Ints(_partTop, parts);
		_partBottom = DreadScratch.Ints(_partBottom, parts);
		_partAt = DreadScratch.Ints(_partAt, parts + 1);
		_packShift = DreadScratch.Doubles(_packShift, parts);
		_profLeft = DreadScratch.Doubles(_profLeft, ranks);
		_profRight = DreadScratch.Doubles(_profRight, ranks);
		for (var part = 0; part < parts; part++)
		{
			_partTop[part] = ranks;
			_partBottom[part] = -1;
		}

		for (var i = 0; i < n; i++)
		{
			_partTop[_part[i]] = Math.Min(_partTop[_part[i]], g.Rank[i]);
			_partBottom[_part[i]] = Math.Max(_partBottom[_part[i]], g.Rank[i]);
		}

		// A part has an item in every rank from its first to its last, so its outline has a row for each.
		_partAt[0] = 0;
		for (var part = 0; part < parts; part++)
		{
			_partAt[part + 1] = _partAt[part] + _partBottom[part] - _partTop[part] + 1;
		}

		var rows = _partAt[parts];
		_outLeft = DreadScratch.Doubles(_outLeft, rows);
		_outRight = DreadScratch.Doubles(_outRight, rows);
		for (var row = 0; row < rows; row++)
		{
			_outLeft[row] = double.PositiveInfinity;
			_outRight[row] = double.NegativeInfinity;
		}

		for (var i = 0; i < n; i++)
		{
			var row = _partAt[_part[i]] + g.Rank[i] - _partTop[_part[i]];
			_outLeft[row] = Math.Min(_outLeft[row], xs[i] - _gapLeft[i]);
			_outRight[row] = Math.Max(_outRight[row], xs[i] + _gapRight[i]);
		}
	}

	// Sets each part on its side of the largest, in the parts' order from left to right: on the right the first is
	// nearest the largest, and on the left the last. Gives the width they take, and how far each moves in _packShift.
	private double Set(DreadGraph g, int parts, int largest)
	{
		ClearOutline(g.MaxRank + 1);
		var left = PartLeft(largest);
		var right = PartRight(largest);
		Take(largest, 0);
		_packShift[largest] = 0;
		for (var step = 0; step < 2 * parts; step++)
		{
			var onLeft = step >= parts;
			var part = onLeft ? (2 * parts) - 1 - step : step;
			if (part == largest || (_packSide[part] == 1) != onLeft)
			{
				continue;
			}

			var shift = Meet(part, onLeft, left);
			_packShift[part] = shift;
			left = Math.Min(left, PartLeft(part) + shift);
			right = Math.Max(right, PartRight(part) + shift);
			Take(part, shift);
		}

		return right - left;
	}

	// Moves each item as far as its part moved, and puts each rank in the order of the places.
	private void Move(DreadGraph g, double[] xs)
	{
		var n = g.N;
		for (var i = 0; i < n; i++)
		{
			xs[i] += _packShift[_part[i]];
		}

		_spare = DreadScratch.Ints(_spare, n);
		for (var r = 0; r <= g.MaxRank; r++)
		{
			DreadSort.StableByKey(g.Order, g.LayerStart[r], g.LayerStart[r + 1], xs, _spare);
		}

		DreadItems.SetPositions(g);
	}

	private double PartLeft(int part)
	{
		var least = double.PositiveInfinity;
		for (var row = _partAt[part]; row < _partAt[part + 1]; row++)
		{
			least = Math.Min(least, _outLeft[row]);
		}

		return least;
	}

	private double PartRight(int part)
	{
		var most = double.NegativeInfinity;
		for (var row = _partAt[part]; row < _partAt[part + 1]; row++)
		{
			most = Math.Max(most, _outRight[row]);
		}

		return most;
	}

	private void ClearOutline(int ranks)
	{
		for (var r = 0; r < ranks; r++)
		{
			_profLeft[r] = double.PositiveInfinity;
			_profRight[r] = double.NegativeInfinity;
		}
	}

	// How far a part moves to meet what is placed, from its left when `onLeft` and from its right otherwise. A part
	// that shares no rank with what is placed starts where the level starts, at `levelLeft`.
	private double Meet(int part, bool onLeft, double levelLeft)
	{
		var shift = onLeft ? double.PositiveInfinity : double.NegativeInfinity;
		var shares = false;
		for (var r = _partTop[part]; r <= _partBottom[part]; r++)
		{
			if (_profRight[r] == double.NegativeInfinity)
			{
				continue;
			}

			shares = true;
			var row = _partAt[part] + r - _partTop[part];
			shift = onLeft ? Math.Min(shift, _profLeft[r] - _outRight[row]) : Math.Max(shift, _profRight[r] - _outLeft[row]);
		}

		return shares ? shift : levelLeft - PartLeft(part);
	}

	// Adds a part, moved by `shift`, to the outline of what is placed.
	private void Take(int part, double shift)
	{
		for (var r = _partTop[part]; r <= _partBottom[part]; r++)
		{
			var row = _partAt[part] + r - _partTop[part];
			_profLeft[r] = Math.Min(_profLeft[r], _outLeft[row] + shift);
			_profRight[r] = Math.Max(_profRight[r], _outRight[row] + shift);
		}
	}

	// The mean of the two middle ones of each item's four places.
	private void Balance(int n)
	{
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
	public bool Centre(DreadGraph g, double[] xs)
	{
		var moved = false;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var widest = 0;
		for (var r = 0; r <= g.MaxRank; r++)
		{
			widest = Math.Max(widest, layerStart[r + 1] - layerStart[r]);
		}

		_lo = DreadScratch.Doubles(_lo, widest);
		_hi = DreadScratch.Doubles(_hi, widest);
		for (var r = g.MaxRank - 1; r >= 0; r--)
		{
			var s = layerStart[r];
			var end = layerStart[r + 1];
			var any = false;
			for (var i = s; i < end; i++)
			{
				var v = order[i];
				_lo[i - s] = xs[v];
				if (g.Kind[v] != DreadKind.Node || g.SuccStart[v + 1] == g.SuccStart[v])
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

					own = g.Kind[child] == DreadKind.Node && g.Rank[child] == g.Rank[v] + g.Step && g.PredStart[child + 1] - g.PredStart[child] == 1;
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
	private void Conflicts(DreadGraph g)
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

	private static bool Passing(int kind) => kind == DreadKind.Bend || kind == DreadKind.Label;

	private void Place(DreadGraph g, bool up, bool right, double[] result, int parts)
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
			_stamp++;
			for (var i = right ? end - 1 : s; right ? i >= s : i < end; i += right ? -1 : 1)
			{
				var v = order[i];
				var from = start[v];
				var d = start[v + 1] - from;
				if (d == 0)
				{
					continue;
				}

				// Each part counts for itself how far its lines have reached, since no line of one crosses another's.
				if (parts > 1)
				{
					prevIdx = _partStamp[_part[v]] == _stamp ? _partSeen[_part[v]] : -1;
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

				if (parts > 1)
				{
					_partStamp[_part[v]] = _stamp;
					_partSeen[_part[v]] = prevIdx;
				}
			}
		}

		var blockEdges = 0;
		for (var r = 0; r <= maxRank; r++)
		{
			var s = layerStart[r];
			var end = layerStart[r + 1];
			_stamp++;
			for (var i = parts > 1 ? s : s + 1; i < end; i++)
			{
				// A part keeps its items apart from each other and takes no account of another part's.
				var before = i > s ? order[i - 1] : -1;
				if (parts > 1)
				{
					var part = _part[order[i]];
					before = _partStamp[part] == _stamp ? _partSeen[part] : -1;
					_partStamp[part] = _stamp;
					_partSeen[part] = order[i];
					if (before < 0)
					{
						continue;
					}
				}

				var a = right ? order[i] : before;
				var b = right ? before : order[i];
				var sep = _gapRight[before] + _gapLeft[order[i]];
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
		+ _mins.Length + _maxs.Length + _part.Length + _link.Length + _partStamp.Length + _partSeen.Length
		+ _partLo.Length + _partHi.Length + _partShift.Length + _packShift.Length + _packSide.Length + _partTop.Length + _partBottom.Length
		+ _partAt.Length + _outLeft.Length + _outRight.Length + _profLeft.Length + _profRight.Length + _spare.Length;
}
