namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// The handles of one graph's nodes in a graph made from it, by the first graph's handle, or -1. <see cref="Start"/>
/// empties it without clearing its arrays, so that a <see cref="DagreScratch"/> can keep it from one graph to the next.
/// </summary>
internal sealed class HandleMap
{
	private int[] _values = [];
	private int[] _generations = [];
	private int _generation;

	/// <summary>The size of the arrays, which a <see cref="DagreScratch"/> limits.</summary>
	public int Capacity => _values.Length;

	/// <summary>Empties the map, with room for the handles below <paramref name="count"/>.</summary>
	public HandleMap Start(int count)
	{
		if (_values.Length < count)
		{
			var size = Math.Max(count, _values.Length * 2);
			_values = new int[size];
			_generations = new int[size];
			_generation = 0;
		}

		if (_generation == int.MaxValue)
		{
			Array.Clear(_generations);
			_generation = 0;
		}

		_generation++;
		return this;
	}

	public int this[int v]
	{
		get => _generations[v] == _generation ? _values[v] : -1;
		set
		{
			_values[v] = value;
			_generations[v] = _generation;
		}
	}
}
