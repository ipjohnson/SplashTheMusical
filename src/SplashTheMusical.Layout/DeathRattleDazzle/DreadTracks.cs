using InauguralSwim;

namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The track stage. An edge is cut where it passes a rank that holds something, and each piece crosses one gap. Every
/// piece that does not run straight gets a track across its gap. Two pieces of one gap share a track only where they
/// cannot be mistaken for each other: where they do not overlap, or where they leave from or arrive at one point, as
/// the branches of a tree do. Which of two goes above the other is whichever makes them cross less. Pieces that share
/// an end, as <see cref="DreadLevel.EdgeTailShared"/> and <see cref="DreadLevel.EdgeHeadShared"/> mark them, are one
/// line there, so neither goes above the other and they take one track.
/// </summary>
/// <remarks>
/// It follows <c>assignTracks</c> of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT, which is pele's with a
/// rule for edges with ports. A track for each wire of a channel that no overlapping wire shares is the channel
/// assignment of Hashimoto and Stevens, "Wire routing by optimizing channel assignment within large apertures", 8th
/// Design Automation Workshop, 1971. With curves, the tracks are levels for the curves to turn onto, and only the
/// pieces that would run along or too near another get one.
/// </remarks>
internal sealed class DreadTracks
{
	/// <summary>Past this many pieces in one gap, tracks are given out in a plain order.</summary>
	private const int MostWeighed = 400;

	private const int Samples = 16;

	private const double CrossedSlope = 0.5;

	private readonly double[] _lineA = new double[(2 * Samples) + 2];
	private readonly double[] _lineB = new double[(2 * Samples) + 2];
	private double[] _lo = [];
	private double[] _hi = [];
	private int[] _rankHead = [];
	private int[] _rankNext = [];
	private int[] _all = [];
	private int[] _far = [];
	private int[] _members = [];
	private int[] _sorted = [];
	private int[] _group = [];
	private int[] _byLo = [];
	private double[] _loKey = [];
	private int[] _spare = [];
	private int[] _pairs = [];
	private int[] _allPairs = [];
	private int _pairCount;
	private int[] _clashStart = [];
	private int[] _clashes = [];
	private int[] _aboveStart = [];
	private int[] _above = [];
	private int[] _afterStart = [];
	private int[] _after = [];
	private int[] _fill = [];
	private int[] _waiting = [];
	private byte[] _placed = [];
	private int[] _sequence = [];
	private int[] _taken = [];
	private int[] _trackHead = [];
	private int[] _trackNext = [];
	private int[] _first = [];
	private int[] _last = [];
	private byte[] _level = [];
	private byte[] _beside = [];
	private double _half;
	private bool _curved;

	/// <summary>The number of pieces.</summary>
	public int Count { get; private set; }

	/// <summary>Where each piece starts across the flow.</summary>
	public double[] From { get; private set; } = [];

	public double[] To { get; private set; } = [];

	/// <summary>The rank each piece leaves.</summary>
	public int[] Rank { get; private set; } = [];

	/// <summary>The bend or label each piece arrives at, or -1 for the edge's last piece.</summary>
	public int[] Lower { get; private set; } = [];

	/// <summary>The track of each piece in its gap, or -1 for a piece that runs straight or as one plain curve.</summary>
	public int[] Track { get; private set; } = [];

	/// <summary>The number of tracks the pieces a piece has to do with take between them.</summary>
	public int[] Levels { get; private set; } = [];

	/// <summary>1 for a piece that runs far across for the height of its gap.</summary>
	public byte[] Wide { get; private set; } = [];

	/// <summary>1 for a piece of an edge that runs to a port.</summary>
	public byte[] Port { get; private set; } = [];

	/// <summary><see cref="SharedFrom"/> for a piece that starts at an end its edge shares, <see cref="SharedTo"/> for one that arrives at one.</summary>
	public byte[] Shared { get; private set; } = [];

	public const byte SharedFrom = 1;

	public const byte SharedTo = 2;

	public void Clear() => Count = 0;

	public void Add(double from, double to, int rank, int lower, bool port, byte shared)
	{
		if (Count == From.Length)
		{
			var size = Math.Max(16, Count * 2);
			From = GrownDoubles(From, size);
			To = GrownDoubles(To, size);
			Rank = GrownInts(Rank, size);
			Lower = GrownInts(Lower, size);
			Port = GrownBytes(Port, size);
			Shared = GrownBytes(Shared, size);
		}

		From[Count] = from;
		To[Count] = to;
		Rank[Count] = rank;
		Lower[Count] = lower;
		Port[Count] = port ? (byte)1 : (byte)0;
		Shared[Count] = shared;
		Count++;
	}

	/// <summary>Marks the pieces that run more than <paramref name="times"/> as far across as the room of their gap is high.</summary>
	public void MarkWide(double[] room, double times)
	{
		Wide = DreadScratch.Bytes(Wide, Count);
		for (var k = 0; k < Count; k++)
		{
			Wide[k] = Math.Abs(From[k] - To[k]) > times * room[Rank[k]] ? (byte)1 : (byte)0;
		}
	}

	/// <summary>
	/// Gives the pieces their tracks and counts the tracks of each gap in <paramref name="trackCount"/>.
	/// <paramref name="room"/> is the height of the gap under each rank, and <paramref name="tall"/> receives the height
	/// that a gap whose curves mostly cross each other should have instead of levels.
	/// </summary>
	public void Assign(int[] trackCount, bool curved, double[] room, double[] tall, DreadMetrics metrics, int maxRank)
	{
		var total = Count;
		_curved = curved;
		_half = metrics.TrackPitch / 2;
		Track = DreadScratch.Ints(Track, total);
		Levels = DreadScratch.Ints(Levels, total);
		_lo = DreadScratch.Doubles(_lo, total);
		_hi = DreadScratch.Doubles(_hi, total);
		_rankHead = DreadScratch.Ints(_rankHead, maxRank + 1);
		_rankNext = DreadScratch.Ints(_rankNext, total);
		_all = DreadScratch.Ints(_all, total);
		_far = DreadScratch.Ints(_far, total);
		_members = DreadScratch.Ints(_members, total);
		_sorted = DreadScratch.Ints(_sorted, total);
		_group = DreadScratch.Ints(_group, total);
		_byLo = DreadScratch.Ints(_byLo, total);
		_loKey = DreadScratch.Doubles(_loKey, total);
		_spare = DreadScratch.Ints(_spare, total);
		_waiting = DreadScratch.Ints(_waiting, total);
		_placed = DreadScratch.Bytes(_placed, total);
		_sequence = DreadScratch.Ints(_sequence, total);
		_taken = DreadScratch.Ints(_taken, total + 1);
		_trackHead = DreadScratch.Ints(_trackHead, total + 1);
		_trackNext = DreadScratch.Ints(_trackNext, total);
		_first = DreadScratch.Ints(_first, total);
		_last = DreadScratch.Ints(_last, total);
		_level = DreadScratch.Bytes(_level, total);
		_beside = DreadScratch.Bytes(_beside, total);
		_clashStart = DreadScratch.Ints(_clashStart, total + 1);
		_aboveStart = DreadScratch.Ints(_aboveStart, total + 1);
		_afterStart = DreadScratch.Ints(_afterStart, total + 1);
		_fill = DreadScratch.Ints(_fill, total + 1);
		for (var r = 0; r <= maxRank; r++)
		{
			_rankHead[r] = -1;
		}

		// The pieces of each gap, in the order they were made.
		var any = false;
		for (var k = total - 1; k >= 0; k--)
		{
			Track[k] = -1;
			Levels[k] = 0;

			// A piece of an edge with a port runs straight only when it is exactly straight, so its route stays square.
			if (Math.Abs(From[k] - To[k]) < (Port[k] == 1 ? 1e-9 : DreadLines.InLine))
			{
				continue;
			}

			_rankNext[k] = _rankHead[Rank[k]];
			_rankHead[Rank[k]] = k;
			any = true;
		}

		if (!any)
		{
			return;
		}

		for (var k = 0; k < total; k++)
		{
			_lo[k] = Math.Min(From[k], To[k]);
			_hi[k] = Math.Max(From[k], To[k]);
		}

		for (var r = 0; r <= maxRank; r++)
		{
			if (_rankHead[r] < 0)
			{
				continue;
			}

			var count = 0;
			for (var k = _rankHead[r]; k >= 0; k = _rankNext[k])
			{
				_all[count++] = k;
			}

			if (!curved)
			{
				trackCount[r] = Lay(_all, count);
				continue;
			}

			if (count > MostWeighed)
			{
				continue;
			}

			Curved(r, count, trackCount, room, tall, metrics);
		}
	}

	// The pieces that turn onto levels: first those that run far across and have another such piece to be told apart
	// from, then any two that would pass too near each other as plain curves.
	private void Curved(int r, int count, int[] trackCount, double[] room, double[] tall, DreadMetrics metrics)
	{
		var all = _all;
		var farCount = 0;
		for (var i = 0; i < count; i++)
		{
			_level[all[i]] = 0;
			_beside[all[i]] = 0;
			if (Wide[all[i]] == 1)
			{
				_far[farCount++] = all[i];
			}
		}

		Lay(_far, farCount);
		var levels = 0;
		for (var i = 0; i < farCount; i++)
		{
			if (Levels[_far[i]] > 1)
			{
				_level[_far[i]] = 1;
				levels++;
			}
		}

		NearPairs(all, count);
		_allPairs = DreadScratch.Ints(_allPairs, _pairCount);
		Array.Copy(_pairs, _allPairs, _pairCount);
		var pairCount = _pairCount;
		for (var p = 0; p < pairCount; p += 2)
		{
			var a = all[_allPairs[p]];
			var b = all[_allPairs[p + 1]];
			if ((_level[a] == 1 && _level[b] == 1) || !Clash(a, b) || (From[a] < To[a]) != (From[b] < To[b]))
			{
				continue;
			}

			if (Near(a, b, room[r], Wide[a] == 1 || Wide[b] == 1 ? metrics.LevelClear : metrics.LevelTouch, metrics))
			{
				levels += _level[a] == 0 ? 1 : 0;
				_level[a] = 1;
				levels += _level[b] == 0 ? 1 : 0;
				_level[b] = 1;
			}
		}

		for (var i = 0; i < farCount; i++)
		{
			Track[_far[i]] = -1;
			Levels[_far[i]] = 0;
		}

		if (levels == 0)
		{
			return;
		}

		var crossing = 0;
		var alongside = 0;
		for (var p = 0; p < pairCount; p += 2)
		{
			var a = all[_allPairs[p]];
			var b = all[_allPairs[p + 1]];
			if (_level[a] == 1 && _level[b] == 1)
			{
				if (!Overlap(a, b))
				{
					continue;
				}

				if ((From[a] < To[a]) != (From[b] < To[b]))
				{
					crossing++;
				}
				else if (!Mates(a, b))
				{
					alongside++;
				}
			}
			else if ((_level[a] == 1 || _level[b] == 1) && Meet(a, b))
			{
				_beside[a] = 1;
				_beside[b] = 1;
			}
		}

		if (crossing > alongside)
		{
			for (var i = 0; i < count; i++)
			{
				var k = all[i];
				if ((_hi[k] - _lo[k]) * CrossedSlope > tall[r])
				{
					tall[r] = (_hi[k] - _lo[k]) * CrossedSlope;
				}
			}

			return;
		}

		// With them go the short pieces that could cross one of them, so each has its place among the levels.
		var memberCount = 0;
		for (var i = 0; i < count; i++)
		{
			var k = all[i];
			if (_level[k] == 1 || (Wide[k] != 1 && _beside[k] == 1))
			{
				_members[memberCount++] = k;
			}
		}

		Lay(_members, memberCount);
		var most = 0;
		for (var i = 0; i < memberCount; i++)
		{
			if (Levels[_members[i]] > most)
			{
				most = Levels[_members[i]];
			}
		}

		trackCount[r] = most;
	}

	// Whether x, an end of piece o, lies within piece k.
	private int Within(double x, int k, int o)
	{
		var d = Port[k] == 1 || Port[o] == 1 ? _half : DreadLines.InLine;
		return x >= _lo[k] - d && x <= _hi[k] + d ? 1 : 0;
	}

	private bool Mates(int a, int b) => Math.Abs(From[a] - From[b]) < DreadLines.InLine || Math.Abs(To[a] - To[b]) < DreadLines.InLine;

	// Whether a and b are one line where they start or where they arrive.
	private bool OneLine(int a, int b) =>
		((Shared[a] & Shared[b] & SharedFrom) != 0 && Math.Abs(From[a] - From[b]) < DreadLines.InLine)
		|| ((Shared[a] & Shared[b] & SharedTo) != 0 && Math.Abs(To[a] - To[b]) < DreadLines.InLine);

	private bool Overlap(int a, int b)
	{
		var d = Port[a] == 1 || Port[b] == 1 ? _half : -DreadLines.InLine;
		return _lo[a] < _hi[b] + d && _lo[b] < _hi[a] + d;
	}

	// Whether a and b need tracks of their own.
	private bool Clash(int a, int b) => Overlap(a, b) && !Mates(a, b);

	// Whether one of a and b could cross the other, depending on which is above.
	private bool Meet(int a, int b) => Overlap(a, b) || Within(To[a], b, a) + Within(From[b], a, b) + Within(To[b], a, b) + Within(From[a], b, a) > 0;

	// How often a and b cross with a on the higher track.
	private int Crossings(int a, int b) => Within(To[a], b, a) + Within(From[b], a, b);

	// The pairs of places in the list whose pieces could meet or clash, smaller place first, in _pairs.
	private void NearPairs(int[] list, int count)
	{
		for (var i = 0; i < count; i++)
		{
			_byLo[i] = i;
			_loKey[i] = _lo[list[i]];
		}

		DreadSort.StableByKey(_byLo, 0, count, _loKey, _spare);
		_pairCount = 0;
		for (var x = 0; x < count; x++)
		{
			var i = _byLo[x];
			var reach = _hi[list[i]] + Math.Max(4 * DreadLines.InLine, _half);
			for (var y = x + 1; y < count && _lo[list[_byLo[y]]] <= reach; y++)
			{
				var j = _byLo[y];
				if (_pairCount + 2 > _pairs.Length)
				{
					_pairs = GrownInts(_pairs, Math.Max(64, _pairs.Length * 2));
				}

				_pairs[_pairCount++] = Math.Min(i, j);
				_pairs[_pairCount++] = Math.Max(i, j);
			}
		}
	}

	// Whether piece a comes before piece b in the plain order: the pieces that reach furthest first, so those of one fan nest.
	private bool Before(int a, int b)
	{
		var byReach = _hi[b] - _lo[b] - (_hi[a] - _lo[a]);
		if (byReach != 0)
		{
			return byReach < 0;
		}

		var byLo = _lo[a] - _lo[b];
		if (byLo != 0)
		{
			return byLo < 0;
		}

		return a < b;
	}

	private void SortPlain(int[] list, int count)
	{
		for (var width = 1; width < count; width *= 2)
		{
			for (var s = 0; s < count; s += 2 * width)
			{
				var mid = Math.Min(count, s + width);
				var end = Math.Min(count, s + (2 * width));
				var i = s;
				var j = mid;
				var k = s;
				while (i < mid && j < end)
				{
					_sorted[k++] = Before(list[j], list[i]) ? list[j++] : list[i++];
				}

				while (i < mid)
				{
					_sorted[k++] = list[i++];
				}

				while (j < end)
				{
					_sorted[k++] = list[j++];
				}
			}

			Array.Copy(_sorted, list, count);
		}
	}

	private int Find(int i)
	{
		while (_group[i] != i)
		{
			_group[i] = _group[_group[i]];
			i = _group[i];
		}

		return i;
	}

	// Gives the pieces of one gap their tracks, and each the number of tracks that the pieces it has to do with take
	// between them. Gives the number of tracks.
	private int Lay(int[] list, int count)
	{
		SortPlain(list, count);
		var weighed = count <= MostWeighed;
		for (var i = 0; i < count; i++)
		{
			_group[i] = i;
			_sequence[i] = i;
			_clashStart[i + 1] = 0;
			_aboveStart[i + 1] = 0;
			_afterStart[i + 1] = 0;
		}

		_clashStart[0] = 0;
		_aboveStart[0] = 0;
		_afterStart[0] = 0;
		if (weighed)
		{
			NearPairs(list, count);
			Weigh(list, count);
		}
		else
		{
			_pairCount = 0;
			for (var t = 0; t <= count; t++)
			{
				_trackHead[t] = -1;
			}
		}

		var rows = 0;
		for (var s = 0; s < count; s++)
		{
			var at = _sequence[s];
			var k = list[at];
			var t = 0;
			for (var p = _aboveStart[at]; p < _aboveStart[at + 1]; p++)
			{
				if (Track[list[_above[p]]] >= t)
				{
					t = Track[list[_above[p]]] + 1;
				}
			}

			if (weighed)
			{
				for (var p = _clashStart[at]; p < _clashStart[at + 1]; p++)
				{
					var other = Track[list[_clashes[p]]];
					if (other >= 0)
					{
						_taken[other] = s + 1;
					}
				}

				while (_taken[t] == s + 1)
				{
					t++;
				}
			}
			else
			{
				while (ClashOnTrack(k, t))
				{
					t++;
				}

				_trackNext[k] = _trackHead[t];
				_trackHead[t] = k;
			}

			Track[k] = t;
			if (t >= rows)
			{
				rows = t + 1;
			}
		}

		for (var i = 0; i < count; i++)
		{
			_first[i] = rows;
			_last[i] = -1;
		}

		for (var i = 0; i < count; i++)
		{
			var root = Find(i);
			_first[root] = Math.Min(_first[root], Track[list[i]]);
			_last[root] = Math.Max(_last[root], Track[list[i]]);
		}

		for (var i = 0; i < count; i++)
		{
			var root = Find(i);
			Levels[list[i]] = _last[root] - _first[root] + 1;
			if (_curved)
			{
				Track[list[i]] -= _first[root];
			}
		}

		return rows;
	}

	private bool ClashOnTrack(int k, int t)
	{
		for (var other = _trackHead[t]; other >= 0; other = _trackNext[other])
		{
			if (Clash(k, other))
			{
				return true;
			}
		}

		return false;
	}

	// The clashes of each piece, and which pieces should be above which. The order follows as many of those as it
	// can: a piece is placed once all that should be above it are, and when none is free, the one with the fewest waiting.
	private void Weigh(int[] list, int count)
	{
		var pairs = _pairs;
		var pairCount = _pairCount;
		_clashes = DreadScratch.Ints(_clashes, pairCount);
		_above = DreadScratch.Ints(_above, pairCount / 2);
		_after = DreadScratch.Ints(_after, pairCount / 2);
		for (var i = 0; i < count; i++)
		{
			_waiting[i] = 0;
			_placed[i] = 0;
			_taken[i] = 0;
		}

		_taken[count] = 0;
		for (var pass = 0; pass < 2; pass++)
		{
			if (pass == 1)
			{
				for (var i = 0; i < count; i++)
				{
					_clashStart[i + 1] += _clashStart[i];
					_aboveStart[i + 1] += _aboveStart[i];
					_afterStart[i + 1] += _afterStart[i];
				}
			}

			for (var p = 0; p < pairCount; p += 2)
			{
				var i = pairs[p];
				var j = pairs[p + 1];
				if (Clash(list[i], list[j]))
				{
					if (pass == 0)
					{
						_clashStart[i + 1]++;
						_clashStart[j + 1]++;
					}
				}
			}

			if (pass == 0)
			{
				for (var p = 0; p < pairCount; p += 2)
				{
					var i = pairs[p];
					var j = pairs[p + 1];
					var a = list[i];
					var b = list[j];
					if (!Meet(a, b))
					{
						continue;
					}

					_group[Find(i)] = Find(j);
					var ab = Crossings(a, b);
					var ba = Crossings(b, a);
					if (ab == ba || OneLine(a, b))
					{
						continue;
					}

					var first = ab < ba ? i : j;
					var second = ab < ba ? j : i;
					_aboveStart[second + 1]++;
					_afterStart[first + 1]++;
					_waiting[second]++;
				}
			}
		}

		Array.Copy(_clashStart, _fill, count);
		for (var p = 0; p < pairCount; p += 2)
		{
			var i = pairs[p];
			var j = pairs[p + 1];
			if (Clash(list[i], list[j]))
			{
				_clashes[_fill[i]++] = j;
				_clashes[_fill[j]++] = i;
			}
		}

		Array.Copy(_aboveStart, _fill, count);
		Array.Copy(_afterStart, _first, count);
		for (var p = 0; p < pairCount; p += 2)
		{
			var i = pairs[p];
			var j = pairs[p + 1];
			var a = list[i];
			var b = list[j];
			if (!Meet(a, b))
			{
				continue;
			}

			var ab = Crossings(a, b);
			var ba = Crossings(b, a);
			if (ab == ba || OneLine(a, b))
			{
				continue;
			}

			var first = ab < ba ? i : j;
			var second = ab < ba ? j : i;
			_above[_fill[second]++] = first;
			_after[_first[first]++] = second;
		}

		for (var done = 0; done < count; done++)
		{
			var pick = -1;
			for (var i = 0; i < count; i++)
			{
				if (_placed[i] == 1)
				{
					continue;
				}

				if (pick < 0 || _waiting[i] < _waiting[pick])
				{
					pick = i;
				}

				if (_waiting[i] == 0)
				{
					break;
				}
			}

			_placed[pick] = 1;
			_sequence[done] = pick;
			for (var p = _afterStart[pick]; p < _afterStart[pick + 1]; p++)
			{
				_waiting[_after[p]]--;
			}
		}
	}

	private void Sample(int k, double h, double[] line)
	{
		var c = DreadRoutes.Ease(To[k] - From[k], h);
		for (var i = 0; i <= Samples; i++)
		{
			var t = (double)i / Samples;
			var u = 1 - t;
			line[2 * i] = From[k] + ((To[k] - From[k]) * t * t * (3 - (2 * t)));
			line[(2 * i) + 1] = h * ((3 * c * t * u * u) + (3 * (1 - c) * t * t * u) + (t * t * t));
		}
	}

	private static bool Reaches(double[] points, double[] line, double limit)
	{
		// The cheap check allows for rounding before the distance is taken.
		var bound = limit * limit * (1 + 1e-9);
		for (var i = 0; i <= Samples; i++)
		{
			var px = points[2 * i];
			var py = points[(2 * i) + 1];
			for (var j = 0; j < Samples; j++)
			{
				var dx = line[(2 * j) + 2] - line[2 * j];
				var dy = line[(2 * j) + 3] - line[(2 * j) + 1];
				var length = (dx * dx) + (dy * dy);
				var t = Math.Max(0, Math.Min(1, (((px - line[2 * j]) * dx) + ((py - line[(2 * j) + 1]) * dy)) / (length != 0 ? length : 1)));
				var ex = px - line[2 * j] - (t * dx);
				var ey = py - line[(2 * j) + 1] - (t * dy);
				if ((ex * ex) + (ey * ey) < bound && JsMath.Hypot(ex, ey) < limit)
				{
					return true;
				}
			}
		}

		return false;
	}

	private bool Near(int a, int b, double height, double limit, DreadMetrics metrics)
	{
		var h = Math.Max(height / 2, height - (2 * metrics.LevelLead));
		Sample(a, h, _lineA);
		Sample(b, h, _lineB);
		return Reaches(_lineA, _lineB, limit) || Reaches(_lineB, _lineA, limit);
	}

	private static double[] GrownDoubles(double[] buffer, int size)
	{
		var grown = new double[size];
		Array.Copy(buffer, grown, buffer.Length);
		return grown;
	}

	private static int[] GrownInts(int[] buffer, int size)
	{
		var grown = new int[size];
		Array.Copy(buffer, grown, buffer.Length);
		return grown;
	}

	private static byte[] GrownBytes(byte[] buffer, int size)
	{
		var grown = new byte[size];
		Array.Copy(buffer, grown, buffer.Length);
		return grown;
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_lineA.Length + _lineB.Length + _lo.Length + _hi.Length + _rankHead.Length + _rankNext.Length
		+ _all.Length + _far.Length + _members.Length + _sorted.Length + _group.Length + _byLo.Length
		+ _loKey.Length + _spare.Length + _pairs.Length + _allPairs.Length + _clashStart.Length
		+ _clashes.Length + _aboveStart.Length + _above.Length + _afterStart.Length + _after.Length
		+ _fill.Length + _waiting.Length + _placed.Length + _sequence.Length + _taken.Length
		+ _trackHead.Length + _trackNext.Length + _first.Length + _last.Length + _level.Length
		+ _beside.Length + From.Length + To.Length + Rank.Length + Lower.Length + Track.Length + Levels.Length
		+ Wide.Length + Port.Length + Shared.Length;
}
