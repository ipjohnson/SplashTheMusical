namespace SplashTheMusical.Diagrams.Journey;

/// <summary>Decides where a long journey breaks into rows.</summary>
internal static class JourneyRows
{
	/// <summary>What a row costs by itself, so a journey has no more rows than it needs.</summary>
	private const double RowCost = 6;

	/// <summary>What a break inside a section costs. Three empty columns at the end of a row cost more.</summary>
	private const double SplitCost = 8;

	/// <summary>
	/// The start of each row and the end of the last. Rows have about the same length, and a break stands between two
	/// sections where that leaves few columns empty.
	/// </summary>
	/// <param name="sections">The number of the section of each column.</param>
	/// <param name="most">The most columns of a row.</param>
	public static List<int> Breaks(List<int> sections, int most, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(sections);
		var count = sections.Count;
		if (count <= most)
		{
			return [0, count];
		}

		// The least cost of the columns before each one, and where the last row of that starts.
		var costs = new double[count + 1];
		var starts = new int[count + 1];
		for (var end = 1; end <= count; end++)
		{
			checkpoint.Check();
			costs[end] = double.PositiveInfinity;
			var split = end < count && sections[end] == sections[end - 1] ? SplitCost : 0;
			for (var start = Math.Max(0, end - most); start < end; start++)
			{
				var empty = most - (end - start);
				var cost = costs[start] + RowCost + (empty * empty) + split;
				// Of two equal ways, the one whose last row is the shorter.
				if (cost <= costs[end])
				{
					costs[end] = cost;
					starts[end] = start;
				}
			}
		}

		var breaks = new List<int> { count };
		for (var at = count; at > 0; at = starts[at])
		{
			breaks.Add(starts[at]);
		}

		breaks.Reverse();
		return breaks;
	}
}
