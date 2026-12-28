using InauguralSwim;

namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Counts the crossings of the routes of a diagram as they will be drawn: each route is cut into straight pieces,
/// with a curve or a rounded corner as a few pieces, and the pieces are compared band by band down the drawing. Two
/// routes that part or meet at a node they share do not count as crossing there.
/// </summary>
/// <remarks>
/// It follows <c>crossings.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT, which is <c>crossingsOf</c> of pele's
/// <c>compound.ts</c>.
/// </remarks>
internal sealed class DreadCrossings
{
	/// <summary>Points nearer than this to one line are taken to be in line.</summary>
	public const double InLine = 0.5;

	public const int Curved = 0;

	public const int Stepped = 1;

	public const int Linear = 2;

	private const int CurvePieces = 3;
	private const int CornerPieces = 2;
	private const int StepPieces = 3;

	// The share of a corner's legs its handles reach along, as the renderer draws it.
	private const double Handle = 0.62;

	private double[] _ax = [];
	private double[] _ay = [];
	private double[] _bx = [];
	private double[] _by = [];
	private double[] _low = [];
	private double[] _high = [];
	private int[] _owner = [];
	private byte[] _ends = [];
	private int _count;
	private double _top;
	private double _bottom;
	private double _fromX;
	private double _fromY;
	private double _toX;
	private double _toY;
	private int _edge;
	private double _atX;
	private double _atY;
	private int[] _first = [];
	private int[] _bandStart = [];
	private int[] _inBand = [];
	private int[] _fill = [];
	private int[] _spare = [];
	private double[] _runs = [];

	/// <summary>The style the options draw edges in.</summary>
	public static int StyleOf(DreadOptions options) => options.Tracks ? Stepped : options.Straight ? Linear : Curved;

	/// <summary>The crossings of the routes of <paramref name="g"/> drawn in <paramref name="style"/>.</summary>
	public int Count(DreadCompound g, int style, double fan)
	{
		var size = 0;
		for (var e = 0; e < g.EdgeCount; e++)
		{
			if (g.Source[e] != g.Target[e] && g.Route[e].Count > 3)
			{
				size += ((g.Route[e].Count / 3) - 1) * StepPieces;
			}
		}

		_ax = DreadScratch.Doubles(_ax, size);
		_ay = DreadScratch.Doubles(_ay, size);
		_bx = DreadScratch.Doubles(_bx, size);
		_by = DreadScratch.Doubles(_by, size);
		_low = DreadScratch.Doubles(_low, size);
		_high = DreadScratch.Doubles(_high, size);
		_owner = DreadScratch.Ints(_owner, size);
		_ends = DreadScratch.Bytes(_ends, size);
		_count = 0;
		_top = double.PositiveInfinity;
		_bottom = double.NegativeInfinity;
		_fromX = double.NaN;
		_fromY = double.NaN;
		_toX = double.NaN;
		_toY = double.NaN;
		for (var e = 0; e < g.EdgeCount; e++)
		{
			if (g.Source[e] == g.Target[e])
			{
				continue;
			}

			var route = g.Route[e];
			if (route.Count < 3)
			{
				continue;
			}

			_edge = e;
			_atX = route.Values[0];
			_atY = route.Values[1];
			for (var k = 3; k < route.Count; k += 3)
			{
				CutLeg(route.Values, route.Count, k, style);
			}
		}

		var bands = Bands();
		EndRuns(g);
		var total = 0;
		for (var band = 0; band < bands; band++)
		{
			total += CountBand(g, band, fan);
		}

		return total;
	}

	private static bool Aligned(double[] r, int k) => Math.Abs(r[k] - r[k - 3]) < 0.01 || Math.Abs(r[k + 1] - r[k - 2]) < 0.01;

	private static double LegLength(double[] r, int k) => Math.Abs(r[k] - r[k - 3]) + Math.Abs(r[k + 1] - r[k - 2]);

	private static bool Turns(double[] r, int length, int k, int style) =>
		style == Curved
		&& k > 0
		&& k < length - 3
		&& Aligned(r, k)
		&& Aligned(r, k + 3)
		&& LegLength(r, k) >= 0.01
		&& LegLength(r, k + 3) >= 0.01
		&& (Math.Abs(r[k] - r[k - 3]) < 0.01) != (Math.Abs(r[k + 3] - r[k]) < 0.01);

	private static bool InOneLine(double[] r, int a, int b, int c) =>
		(Math.Abs(r[a] - r[b]) < InLine && Math.Abs(r[a] - r[c]) < InLine)
		|| (Math.Abs(r[a + 1] - r[b + 1]) < InLine && Math.Abs(r[a + 1] - r[c + 1]) < InLine);

	private void AddSeg(int part, double x0, double y0, double x1, double y1)
	{
		var p = _count - 1;
		var on = x0 == _toX && y0 == _toY && ((y1 == y0 && _fromY == y0) || (x1 == x0 && _fromX == x0));
		var startX = x0;
		var startY = y0;
		if (on && p >= 0 && _owner[p] == _edge && _ends[p] == part && ((x0 - _fromX) * (x1 - x0)) + ((y0 - _fromY) * (y1 - y0)) > 0)
		{
			_count--;
			startX = _fromX;
			startY = _fromY;
		}

		var c = _count;
		_fromX = startX;
		_fromY = startY;
		_toX = x1;
		_toY = y1;
		_ends[c] = (byte)part;
		_ax[c] = Math.Min(startX, x1);
		_bx[c] = Math.Max(startX, x1);
		_ay[c] = startX <= x1 ? startY : y1;
		_by[c] = startX <= x1 ? y1 : startY;
		_low[c] = Math.Min(startY, y1);
		_high[c] = Math.Max(startY, y1);
		if (_low[c] < _top)
		{
			_top = _low[c];
		}

		if (_high[c] > _bottom)
		{
			_bottom = _high[c];
		}

		_owner[c] = _edge;
		_count = c + 1;
	}

	// A rounded corner at point `k`: the part of the leg before it, then the curve, which ends where the route goes
	// on from.
	private void CornerPiecesAt(double[] r, int length, int k, int part, int style)
	{
		var x0 = _atX;
		var y0 = _atY;
		var x1 = r[k];
		var y1 = r[k + 1];

		// Corners next to each other share a leg, so each gets half.
		var before = Turns(r, length, k - 3, style) ? LegLength(r, k) / 2 : LegLength(r, k);
		var after = Turns(r, length, k + 3, style) ? LegLength(r, k + 3) / 2 : LegLength(r, k + 3);
		var ux = (x1 - r[k - 3]) / LegLength(r, k);
		var uy = (y1 - r[k - 2]) / LegLength(r, k);
		var vx = (r[k + 3] - x1) / LegLength(r, k + 3);
		var vy = (r[k + 4] - y1) / LegLength(r, k + 3);
		var sx = x1 - (ux * before);
		var sy = y1 - (uy * before);
		AddSeg(part, x0, y0, sx, sy);
		var c1x = x1 - (ux * before * (1 - Handle));
		var c1y = y1 - (uy * before * (1 - Handle));
		var c2x = x1 + (vx * after * (1 - Handle));
		var c2y = y1 + (vy * after * (1 - Handle));
		var endX = x1 + (vx * after);
		var endY = y1 + (vy * after);
		var turn = part | (k + 3 == length - 3 ? 2 : 0);
		var px = sx;
		var py = sy;
		for (var i = 1; i <= CornerPieces; i++)
		{
			var t = (double)i / CornerPieces;
			var u = 1 - t;
			var x = (u * u * u * sx) + (3 * u * u * t * c1x) + (3 * u * t * t * c2x) + (t * t * t * endX);
			var y = (u * u * u * sy) + (3 * u * u * t * c1y) + (3 * u * t * t * c2y) + (t * t * t * endY);
			AddSeg(turn, px, py, x, y);
			px = x;
			py = y;
		}

		_atX = endX;
		_atY = endY;
	}

	// Cuts the leg that ends at point `k` of route `r`, from where the route is.
	private void CutLeg(double[] r, int length, int k, int style)
	{
		var part = (k == 3 ? 1 : 0) | (k == length - 3 ? 2 : 0);
		var x0 = _atX;
		var y0 = _atY;
		var x1 = r[k];
		var y1 = r[k + 1];
		var plain = Aligned(r, k) || style == Linear;
		if (plain && Turns(r, length, k, style))
		{
			CornerPiecesAt(r, length, k, part, style);
			return;
		}

		_atX = x1;
		_atY = y1;
		if (plain)
		{
			AddSeg(part, x0, y0, x1, y1);
			return;
		}

		var down = r[k + 2] == 0;
		if (style == Stepped)
		{
			var mx = down ? x0 : (x0 + x1) / 2;
			var my = down ? (y0 + y1) / 2 : y0;
			AddSeg(part, x0, y0, mx, my);
			AddSeg(part, mx, my, down ? x1 : mx, down ? my : y1);
			AddSeg(part, down ? x1 : mx, down ? my : y1, x1, y1);
			return;
		}

		// An S from the last point to this one, as straight pieces.
		var c = down ? DreadRoutes.Ease(x1 - x0, y1 - y0) : DreadRoutes.Ease(y1 - y0, x1 - x0);
		var px = x0;
		var py = y0;
		for (var i = 1; i <= CurvePieces; i++)
		{
			var t = (double)i / CurvePieces;
			var u = 1 - t;
			var across = t * t * (3 - (2 * t));
			var along = (3 * c * t * u * u) + (3 * (1 - c) * t * t * u) + (t * t * t);
			var x = x0 + ((x1 - x0) * (down ? across : along));
			var y = y0 + ((y1 - y0) * (down ? along : across));
			AddSeg(part, px, py, x, y);
			px = x;
			py = y;
		}
	}

	private int BandOf(double y, int bands, double scale) => Math.Min(bands - 1, (int)Math.Floor((y - _top) * scale));

	// Sorts the pieces into bands down the drawing, so each pair is counted only in the first band both are in.
	private int Bands()
	{
		var count = _count;
		var bands = _bottom > _top ? (int)Math.Floor(Math.Sqrt(count) + 0.5) : 1;
		var scale = _bottom > _top ? bands / (_bottom - _top) : 0;
		_first = DreadScratch.Ints(_first, count);
		_bandStart = DreadScratch.Ints(_bandStart, bands + 1);
		_fill = DreadScratch.Ints(_fill, bands);
		Array.Clear(_bandStart, 0, bands + 1);
		for (var p = 0; p < count; p++)
		{
			_first[p] = BandOf(_low[p], bands, scale);
			var last = BandOf(_high[p], bands, scale);
			for (var b = _first[p]; b <= last; b++)
			{
				_bandStart[b + 1]++;
			}
		}

		for (var b = 0; b < bands; b++)
		{
			_bandStart[b + 1] += _bandStart[b];
		}

		Array.Copy(_bandStart, _fill, bands);
		_inBand = DreadScratch.Ints(_inBand, _bandStart[bands]);
		_spare = DreadScratch.Ints(_spare, _bandStart[bands]);
		for (var p = 0; p < count; p++)
		{
			var last = BandOf(_high[p], bands, scale);
			for (var b = _first[p]; b <= last; b++)
			{
				_inBand[_fill[b]++] = p;
			}
		}

		return bands;
	}

	// The first and the last straight run of each route, as eight numbers an edge: edges that join one run into a
	// node they share do not count as crossing on it.
	private void EndRuns(DreadCompound g)
	{
		_runs = DreadScratch.Doubles(_runs, g.EdgeCount * 8);
		Array.Clear(_runs, 0, g.EdgeCount * 8);
		for (var e = 0; e < g.EdgeCount; e++)
		{
			var r = g.Route[e].Values;
			var length = g.Route[e].Count;
			if (length < 6)
			{
				continue;
			}

			var k = 3;
			while (k + 3 < length && InOneLine(r, 0, k, k + 3))
			{
				k += 3;
			}

			var last = length - 3;
			var j = last - 3;
			while (j >= 3 && InOneLine(r, last, j, j - 3))
			{
				j -= 3;
			}

			var o = e * 8;
			_runs[o] = r[0];
			_runs[o + 1] = r[1];
			_runs[o + 2] = r[k];
			_runs[o + 3] = r[k + 1];
			_runs[o + 4] = r[j];
			_runs[o + 5] = r[j + 1];
			_runs[o + 6] = r[last];
			_runs[o + 7] = r[last + 1];
		}
	}

	private bool OnRun(int edge, int end, double x, double y)
	{
		var o = (edge * 8) + (end == 1 ? 0 : 4);
		var x0 = _runs[o];
		var y0 = _runs[o + 1];
		var dx = _runs[o + 2] - x0;
		var dy = _runs[o + 3] - y0;
		var length = (dx * dx) + (dy * dy);
		var t = length > 0 ? Math.Max(0, Math.Min(1, (((x - x0) * dx) + ((y - y0) * dy)) / length)) : 0;
		return JsMath.Hypot(x - x0 - (t * dx), y - y0 - (t * dy)) < InLine;
	}

	// Where along piece `p` it crosses piece `q`, from 0 to 1, or NaN where it does not.
	private double CrossAt(int p, int q)
	{
		var dx = _bx[p] - _ax[p];
		var dy = _by[p] - _ay[p];
		var d1 = (dx * (_ay[q] - _ay[p])) - (dy * (_ax[q] - _ax[p]));
		var d2 = (dx * (_by[q] - _ay[p])) - (dy * (_bx[q] - _ax[p]));

		// A point on the line counts as on one side, so a crossing at the end of a piece is counted once.
		if ((d1 > 0) == (d2 > 0))
		{
			return double.NaN;
		}

		var ex = _bx[q] - _ax[q];
		var ey = _by[q] - _ay[q];
		var d3 = (ex * (_ay[p] - _ay[q])) - (ey * (_ax[p] - _ax[q]));
		var d4 = (ex * (_by[p] - _ay[q])) - (ey * (_bx[p] - _ax[q]));
		if ((d3 > 0) == (d4 > 0))
		{
			return double.NaN;
		}

		return d3 / (d3 - d4);
	}

	private bool Fanned(DreadCompound g, double fan, int p, int q, int v, int pe, int qe, double x, double y) =>
		((_ends[p] & pe) != 0 && (_ends[q] & qe) != 0)
		|| (Math.Abs(x - g.X[v]) < (g.Width[v] / 2) + fan && Math.Abs(y - g.Y[v]) < (g.Height[v] / 2) + fan)
		|| (OnRun(_owner[p], pe, x, y) && OnRun(_owner[q], qe, x, y));

	// Whether the crossing at (`x`, `y`) of pieces `p` and `q` is where their edges part or meet at a node they share.
	private bool FannedAt(DreadCompound g, double fan, int p, int q, double x, double y)
	{
		var ep = _owner[p];
		var eq = _owner[q];
		if (g.Source[ep] == g.Source[eq] && Fanned(g, fan, p, q, g.Source[ep], 1, 1, x, y))
		{
			return true;
		}

		if (g.Source[ep] == g.Target[eq] && Fanned(g, fan, p, q, g.Source[ep], 1, 2, x, y))
		{
			return true;
		}

		if (g.Target[ep] == g.Source[eq] && Fanned(g, fan, p, q, g.Target[ep], 2, 1, x, y))
		{
			return true;
		}

		return g.Target[ep] == g.Target[eq] && Fanned(g, fan, p, q, g.Target[ep], 2, 2, x, y);
	}

	private int CountBand(DreadCompound g, int band, double fan)
	{
		var from = _bandStart[band];
		var to = _bandStart[band + 1];

		// By left end. The pieces of a band are in order of their number, which breaks a tie.
		DreadSort.StableByKey(_inBand, from, to, _ax, _spare);
		var total = 0;
		for (var i = from; i < to; i++)
		{
			var p = _inBand[i];
			var here = _first[p] == band;
			for (var t = i + 1; t < to; t++)
			{
				var q = _inBand[t];
				if (_ax[q] > _bx[p])
				{
					break;
				}

				if (_high[q] < _low[p] || _low[q] > _high[p] || _owner[p] == _owner[q] || (!here && _first[q] != band))
				{
					continue;
				}

				var at = CrossAt(p, q);
				if (double.IsNaN(at))
				{
					continue;
				}

				var x = _ax[p] + (at * (_bx[p] - _ax[p]));
				var y = _ay[p] + (at * (_by[p] - _ay[p]));
				if (!FannedAt(g, fan, p, q, x, y))
				{
					total++;
				}
			}
		}

		return total;
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_ax.Length + _ay.Length + _bx.Length + _by.Length + _low.Length + _high.Length + _owner.Length + _ends.Length
		+ _first.Length + _bandStart.Length + _inBand.Length + _fill.Length + _spare.Length + _runs.Length;
}
