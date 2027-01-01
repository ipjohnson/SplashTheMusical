namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// The places of the participants' lifelines. Each gap between two of them is as wide as the cards and the texts in it
/// need. What stands over several gaps widens them evenly, and only by what they lack.
/// </summary>
internal sealed class SequenceColumns
{
	private readonly double[] _gaps;
	private readonly double[] _places;
	private readonly List<(int First, int Last, double Width)> _spans = [];

	public SequenceColumns(int count)
	{
		_gaps = new double[Math.Max(0, count - 1)];
		_places = new double[count];
	}

	public int Count => _places.Length;

	/// <summary>The place of a lifeline, from the first one's, once <see cref="Solve"/> has run.</summary>
	public double this[int column] => _places[column];

	/// <summary>Keeps <paramref name="last"/> at least <paramref name="width"/> right of <paramref name="first"/>.</summary>
	public void Keep(int first, int last, double width)
	{
		if (last - first == 1)
		{
			_gaps[first] = Math.Max(_gaps[first], width);
		}
		else if (last > first)
		{
			_spans.Add((first, last, width));
		}
	}

	/// <summary>Widens the gaps for what stands over several, the narrowest spans first, and places the lifelines.</summary>
	public void Solve(Checkpoint checkpoint)
	{
		// The sort of a list is not stable, so spans of one length keep their order by their index.
		var order = new List<(int Length, int Index)>(_spans.Count);
		for (var i = 0; i < _spans.Count; i++)
		{
			order.Add((_spans[i].Last - _spans[i].First, i));
		}

		order.Sort(static (a, b) => a.Length != b.Length ? a.Length.CompareTo(b.Length) : a.Index.CompareTo(b.Index));
		foreach (var (_, index) in order)
		{
			checkpoint.Check();
			var (first, last, width) = _spans[index];
			Widen(first, last, width);
		}

		_spans.Clear();
		Place();
	}

	/// <summary>Widens the gaps from <paramref name="first"/> to <paramref name="last"/> evenly to <paramref name="width"/>, and places the lifelines again.</summary>
	public void Stretch(int first, int last, double width)
	{
		Widen(first, last, width);
		Place();
	}

	private void Widen(int first, int last, double width)
	{
		var have = 0.0;
		for (var i = first; i < last; i++)
		{
			have += _gaps[i];
		}

		if (have >= width)
		{
			return;
		}

		var more = (width - have) / (last - first);
		for (var i = first; i < last; i++)
		{
			_gaps[i] += more;
		}
	}

	private void Place()
	{
		for (var i = 1; i < _places.Length; i++)
		{
			_places[i] = _places[i - 1] + _gaps[i - 1];
		}
	}
}
