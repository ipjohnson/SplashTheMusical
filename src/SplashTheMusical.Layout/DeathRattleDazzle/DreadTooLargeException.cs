namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The exception of a graph whose layered path would make more items than <see cref="DreadOptions.MostItems"/>. The
/// engine throws it once the ranks are known and before it allocates anything for the items, so a graph that is too
/// large costs its host the time of the ranking and no more.
/// </summary>
/// <remarks>
/// An item is a node, a dummy of an edge in a rank it passes, or a border of a group in a rank it spans, and a group's
/// table of borders holds a slot for each rank, so the engine counts that table too. The design is our own. No paper is
/// behind it.
/// </remarks>
internal sealed class DreadTooLargeException : Exception
{
	public DreadTooLargeException(string what, long count, long bound)
		: base("The layout would make " + Digits(count) + " " + what + ", over the bound of " + Digits(bound) + ".")
	{
		What = what;
		Count = count;
		Bound = bound;
	}

	/// <summary>What was counted: items, groups, or slots of the groups' borders.</summary>
	public string What { get; }

	/// <summary>How many the layout would make.</summary>
	public long Count { get; }

	/// <summary>The most it may make, <see cref="DreadOptions.MostItems"/>.</summary>
	public long Bound { get; }

	/// <summary>The decimal digits of <paramref name="value"/>, which is not negative, because no target writes a long's text as .NET does.</summary>
	private static string Digits(long value)
	{
		var text = "";
		var rest = value;
		do
		{
			text = (char)('0' + (int)(rest % 10)) + text;
			rest /= 10;
		}
		while (rest > 0);

		return text;
	}
}
