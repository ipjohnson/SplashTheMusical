namespace SplashTheMusical.Layout.Pele;

/// <summary>
/// The arrays, routes and levels one layout of a diagram makes, kept so the next layout can take them again. A
/// layout asks for them in one order, so each is handed out by its place in that order: the layout of a diagram that
/// was laid out last makes nothing new, and a layout of another diagram makes what differs in size. What is handed
/// out is as a new one is: an array of zeros, a route of no points, a level as its constructor leaves it.
/// </summary>
/// <remarks>
/// Nothing it hands out may be read after the next <see cref="Reset"/>, so what a layout gives its caller is copied
/// out of it. This is our own, as <c>DreadScratch</c> keeps the buffers of today's engine.
/// </remarks>
internal sealed class PeleArena
{
	private static readonly double[] NoDoubles = [];
	private static readonly int[] NoInts = [];
	private static readonly bool[] NoBools = [];

	private double[][] _doubles = new double[32][];
	private int[][] _ints = new int[32][];
	private bool[][] _bools = new bool[16][];
	private PeleRoute[] _routes = new PeleRoute[16];
	private PeleLevel[] _levels = new PeleLevel[4];
	private int _doubleAt;
	private int _intAt;
	private int _boolAt;
	private int _routeAt;
	private int _levelAt;
	private int _doubleCount;
	private int _intCount;
	private int _boolCount;
	private int _routeCount;
	private int _levelCount;

	/// <summary>Starts a layout: what the last one was handed may be handed out again.</summary>
	public void Reset()
	{
		_doubleAt = 0;
		_intAt = 0;
		_boolAt = 0;
		_routeAt = 0;
		_levelAt = 0;
	}

	public double[] Doubles(int count)
	{
		if (count == 0)
		{
			return NoDoubles;
		}

		if (_doubleAt < _doubleCount && _doubles[_doubleAt].Length == count)
		{
			var kept = _doubles[_doubleAt++];
			Array.Clear(kept, 0, count);
			return kept;
		}

		if (_doubleAt == _doubles.Length)
		{
			var grown = new double[_doubles.Length * 2][];
			Array.Copy(_doubles, grown, _doubles.Length);
			_doubles = grown;
		}

		var made = new double[count];
		_doubles[_doubleAt++] = made;
		_doubleCount = Math.Max(_doubleCount, _doubleAt);
		return made;
	}

	public int[] Ints(int count)
	{
		if (count == 0)
		{
			return NoInts;
		}

		if (_intAt < _intCount && _ints[_intAt].Length == count)
		{
			var kept = _ints[_intAt++];
			Array.Clear(kept, 0, count);
			return kept;
		}

		if (_intAt == _ints.Length)
		{
			var grown = new int[_ints.Length * 2][];
			Array.Copy(_ints, grown, _ints.Length);
			_ints = grown;
		}

		var made = new int[count];
		_ints[_intAt++] = made;
		_intCount = Math.Max(_intCount, _intAt);
		return made;
	}

	public bool[] Bools(int count)
	{
		if (count == 0)
		{
			return NoBools;
		}

		if (_boolAt < _boolCount && _bools[_boolAt].Length == count)
		{
			var kept = _bools[_boolAt++];
			Array.Clear(kept, 0, count);
			return kept;
		}

		if (_boolAt == _bools.Length)
		{
			var grown = new bool[_bools.Length * 2][];
			Array.Copy(_bools, grown, _bools.Length);
			_bools = grown;
		}

		var made = new bool[count];
		_bools[_boolAt++] = made;
		_boolCount = Math.Max(_boolCount, _boolAt);
		return made;
	}

	/// <summary>A route of no points, which keeps the room an earlier layout gave it.</summary>
	public PeleRoute Route()
	{
		if (_routeAt < _routeCount)
		{
			var kept = _routes[_routeAt++];
			kept.Clear();
			return kept;
		}

		if (_routeAt == _routes.Length)
		{
			var grown = new PeleRoute[_routes.Length * 2];
			Array.Copy(_routes, grown, _routes.Length);
			_routes = grown;
		}

		var made = new PeleRoute();
		_routes[_routeAt++] = made;
		_routeCount = _routeAt;
		return made;
	}

	/// <summary>A level of <paramref name="nodes"/> nodes and <paramref name="edges"/> edges, as its constructor leaves it.</summary>
	public PeleLevel Level(int nodes, int edges)
	{
		if (_levelAt < _levelCount && _levels[_levelAt].NodeCount == nodes && _levels[_levelAt].EdgeCount == edges)
		{
			var kept = _levels[_levelAt++];
			kept.Reset();
			return kept;
		}

		if (_levelAt == _levels.Length)
		{
			var grown = new PeleLevel[_levels.Length * 2];
			Array.Copy(_levels, grown, _levels.Length);
			_levels = grown;
		}

		var made = new PeleLevel(nodes, edges);
		_levels[_levelAt++] = made;
		_levelCount = Math.Max(_levelCount, _levelAt);
		return made;
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size
	{
		get
		{
			long size = 0;
			for (var i = 0; i < _doubleCount; i++)
			{
				size += _doubles[i].Length;
			}

			for (var i = 0; i < _intCount; i++)
			{
				size += _ints[i].Length;
			}

			for (var i = 0; i < _boolCount; i++)
			{
				size += _bools[i].Length;
			}

			for (var i = 0; i < _routeCount; i++)
			{
				size += _routes[i].Values.Length;
			}

			for (var i = 0; i < _levelCount; i++)
			{
				size += _levels[i].Size;
			}

			return size;
		}
	}
}
