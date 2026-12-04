namespace SplashTheMusical.Animations;

/// <summary>The name a mistyped name may have meant, as a compiler suggests one.</summary>
internal static class Suggestions
{
	/// <summary>
	/// The one candidate closest to <paramref name="name"/>, or <c>null</c> when none is close or two are equally close.
	/// Close is an edit distance that ignores case, with a swap of two neighbouring characters as one edit, of at most a
	/// third of the name's length and at least 1. A candidate that differs only in case is closest.
	/// </summary>
	public static string? Closest(string name, IEnumerable<string> candidates)
	{
		var limit = Math.Max(1, name.Length / 3);
		string? best = null;
		var bestDistance = int.MaxValue;
		var tied = false;
		foreach (var candidate in candidates)
		{
			if (candidate == name)
			{
				continue;
			}

			var distance = string.Equals(candidate, name, StringComparison.OrdinalIgnoreCase) ? 0 : Distance(name, candidate, limit);
			if (distance > limit || distance > bestDistance)
			{
				continue;
			}

			if (distance < bestDistance)
			{
				best = candidate;
				bestDistance = distance;
				tied = false;
			}
			else if (best != candidate)
			{
				tied = true;
			}
		}

		return tied ? null : best;
	}

	/// <summary>The optimal string alignment distance, or more than <paramref name="limit"/> when it is past it.</summary>
	private static int Distance(string a, string b, int limit)
	{
		if (Math.Abs(a.Length - b.Length) > limit)
		{
			return limit + 1;
		}

		var width = b.Length + 1;
		var rows = new int[3 * width];
		var previous2 = rows.AsSpan(0, width);
		var previous = rows.AsSpan(width, width);
		var current = rows.AsSpan(2 * width, width);
		for (var j = 0; j <= b.Length; j++)
		{
			previous[j] = j;
		}

		for (var i = 1; i <= a.Length; i++)
		{
			current[0] = i;
			for (var j = 1; j <= b.Length; j++)
			{
				var cost = Same(a[i - 1], b[j - 1]) ? 0 : 1;
				var value = Math.Min(Math.Min(previous[j] + 1, current[j - 1] + 1), previous[j - 1] + cost);
				if (i > 1 && j > 1 && Same(a[i - 1], b[j - 2]) && Same(a[i - 2], b[j - 1]))
				{
					value = Math.Min(value, previous2[j - 2] + 1);
				}

				current[j] = value;
			}

			var spare = previous2;
			previous2 = previous;
			previous = current;
			current = spare;
		}

		return previous[b.Length];

		static bool Same(char x, char y) => char.ToLowerInvariant(x) == char.ToLowerInvariant(y);
	}
}
