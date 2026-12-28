namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>What one layout wrote into a <see cref="DreadLevel"/>, kept while the level is laid out another way.</summary>
internal sealed class DreadLevelResult
{
	private readonly double[] _nodeX;
	private readonly double[] _nodeY;
	private readonly int[] _nodeRank;
	private readonly bool[] _turned;
	private readonly double[] _tailOffset;
	private readonly double[] _headOffset;
	private readonly double[] _labelX;
	private readonly double[] _labelY;
	private readonly int[] _pointStart;
	private readonly double[] _points;
	private readonly double _width;
	private readonly double _height;

	public DreadLevelResult(DreadLevel level, DreadArena arena)
	{
		var n = level.NodeCount;
		var m = level.EdgeCount;
		_nodeX = arena.Doubles(n);
		_nodeY = arena.Doubles(n);
		_nodeRank = arena.Ints(n);
		Array.Copy(level.NodeX, _nodeX, n);
		Array.Copy(level.NodeY, _nodeY, n);
		Array.Copy(level.NodeRank, _nodeRank, n);
		_turned = arena.Bools(m);
		_tailOffset = arena.Doubles(m);
		_headOffset = arena.Doubles(m);
		_labelX = arena.Doubles(m);
		_labelY = arena.Doubles(m);
		_pointStart = arena.Ints(m + 1);
		Array.Copy(level.EdgeTurned, _turned, m);
		Array.Copy(level.EdgeTailOffset, _tailOffset, m);
		Array.Copy(level.EdgeHeadOffset, _headOffset, m);
		Array.Copy(level.EdgeLabelX, _labelX, m);
		Array.Copy(level.EdgeLabelY, _labelY, m);
		Array.Copy(level.EdgePointStart, _pointStart, m + 1);
		_points = arena.Doubles(_pointStart[m]);
		Array.Copy(level.Points, _points, _points.Length);
		_width = level.Width;
		_height = level.Height;
		Straight = DreadLayout.Straight(level);
	}

	/// <summary>The edges of the kept layout that run straight from end to end.</summary>
	public int Straight { get; }

	/// <summary>The room the kept layout takes.</summary>
	public double Area => _width * _height;

	public void Restore(DreadLevel level)
	{
		var n = level.NodeCount;
		var m = level.EdgeCount;
		Array.Copy(_nodeX, level.NodeX, n);
		Array.Copy(_nodeY, level.NodeY, n);
		Array.Copy(_nodeRank, level.NodeRank, n);
		Array.Copy(_turned, level.EdgeTurned, m);
		Array.Copy(_tailOffset, level.EdgeTailOffset, m);
		Array.Copy(_headOffset, level.EdgeHeadOffset, m);
		Array.Copy(_labelX, level.EdgeLabelX, m);
		Array.Copy(_labelY, level.EdgeLabelY, m);
		Array.Copy(_pointStart, level.EdgePointStart, m + 1);
		if (level.Points.Length < _points.Length)
		{
			level.Points = new double[_points.Length];
		}

		Array.Copy(_points, level.Points, _points.Length);
		level.Width = _width;
		level.Height = _height;
	}
}
