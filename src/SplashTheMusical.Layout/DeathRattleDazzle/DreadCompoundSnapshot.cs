namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// A layout kept while another is tried: the boxes, the routes and labels, and the places of the levels and their
/// ports. It is <c>snapshot</c> and <c>restore</c> of <c>compound-state.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT.
/// </summary>
internal sealed class DreadCompoundSnapshot
{
	private readonly double[] _x;
	private readonly double[] _y;
	private readonly double[] _width;
	private readonly double[] _height;
	private readonly DreadRoute[] _routes;
	private readonly double[] _labelX;
	private readonly double[] _labelY;
	private readonly double[] _levelX;
	private readonly double[] _levelY;
	private readonly double[] _portX;
	private readonly double[] _portY;
	private readonly double _totalWidth;
	private readonly double _totalHeight;

	public DreadCompoundSnapshot(DreadCompoundState c)
	{
		var g = c.Graph;
		_x = Copy(c.Arena, g.X, g.ItemCount);
		_y = Copy(c.Arena, g.Y, g.ItemCount);
		_width = Copy(c.Arena, g.Width, g.ItemCount);
		_height = Copy(c.Arena, g.Height, g.ItemCount);
		_routes = new DreadRoute[g.EdgeCount];
		for (var e = 0; e < g.EdgeCount; e++)
		{
			_routes[e] = c.Arena.Route();
			_routes[e].Set(g.Route[e]);
		}

		_labelX = Copy(c.Arena, g.LabelX, g.EdgeCount);
		_labelY = Copy(c.Arena, g.LabelY, g.EdgeCount);
		_levelX = c.Arena.Doubles(c.LevelCount);
		_levelY = c.Arena.Doubles(c.LevelCount);
		for (var q = 0; q < c.LevelCount; q++)
		{
			_levelX[q] = c.Order[q].X;
			_levelY[q] = c.Order[q].Y;
		}

		_portX = Copy(c.Arena, c.PortX, c.PortCount);
		_portY = Copy(c.Arena, c.PortY, c.PortCount);
		_totalWidth = g.TotalWidth;
		_totalHeight = g.TotalHeight;
	}

	public void Restore(DreadCompoundState c)
	{
		var g = c.Graph;
		Array.Copy(_x, g.X, g.ItemCount);
		Array.Copy(_y, g.Y, g.ItemCount);
		Array.Copy(_width, g.Width, g.ItemCount);
		Array.Copy(_height, g.Height, g.ItemCount);
		for (var e = 0; e < g.EdgeCount; e++)
		{
			g.Route[e].Set(_routes[e]);
		}

		Array.Copy(_labelX, g.LabelX, g.EdgeCount);
		Array.Copy(_labelY, g.LabelY, g.EdgeCount);
		for (var q = 0; q < c.LevelCount; q++)
		{
			c.Order[q].X = _levelX[q];
			c.Order[q].Y = _levelY[q];
		}

		Array.Copy(_portX, c.PortX, c.PortCount);
		Array.Copy(_portY, c.PortY, c.PortCount);
		g.TotalWidth = _totalWidth;
		g.TotalHeight = _totalHeight;
	}

	private static double[] Copy(DreadArena arena, double[] from, int count)
	{
		var to = arena.Doubles(count);
		Array.Copy(from, to, count);
		return to;
	}
}
