namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The sorts of the stages. Each is stable or sorts whole numbers, so it gives the one order JavaScript's sort gives
/// for the same items, whatever steps either takes.
/// </summary>
internal static class DreadSort
{
	/// <summary>
	/// Sorts <paramref name="items"/> from <paramref name="from"/> to <paramref name="to"/> by the key of each item,
	/// lowest first, and keeps the order of items with equal keys.
	/// </summary>
	public static void StableByKey(int[] items, int from, int to, double[] key, int[] spare)
	{
		var count = to - from;
		if (count < 2)
		{
			return;
		}

		for (var i = from + 1; i < to; i++)
		{
			var item = items[i];
			var k = key[item];
			var j = i - 1;
			if (!(key[items[j]] > k))
			{
				continue;
			}

			if (count > 32)
			{
				Merge(items, from, to, key, spare);
				return;
			}

			while (j >= from && key[items[j]] > k)
			{
				items[j + 1] = items[j];
				j--;
			}

			items[j + 1] = item;
		}
	}

	/// <summary>Sorts the whole numbers of <paramref name="items"/> from <paramref name="from"/> to <paramref name="to"/>, lowest first.</summary>
	public static void Ints(int[] items, int from, int to)
	{
		var count = to - from;
		var gap = 1;
		while (gap < count / 3)
		{
			gap = (3 * gap) + 1;
		}

		for (; gap >= 1; gap /= 3)
		{
			for (var i = from + gap; i < to; i++)
			{
				var item = items[i];
				var j = i - gap;
				while (j >= from && items[j] > item)
				{
					items[j + gap] = items[j];
					j -= gap;
				}

				items[j + gap] = item;
			}
		}
	}

	/// <summary>Sorts the numbers of <paramref name="items"/> from <paramref name="from"/> to <paramref name="to"/>, lowest first.</summary>
	public static void Doubles(double[] items, int from, int to)
	{
		var count = to - from;
		var gap = 1;
		while (gap < count / 3)
		{
			gap = (3 * gap) + 1;
		}

		for (; gap >= 1; gap /= 3)
		{
			for (var i = from + gap; i < to; i++)
			{
				var item = items[i];
				var j = i - gap;
				while (j >= from && items[j] > item)
				{
					items[j + gap] = items[j];
					j -= gap;
				}

				items[j + gap] = item;
			}
		}
	}

	private static void Merge(int[] items, int from, int to, double[] key, int[] spare)
	{
		var count = to - from;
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
					spare[k++] = key[items[from + j]] < key[items[from + i]] ? items[from + j++] : items[from + i++];
				}

				while (i < mid)
				{
					spare[k++] = items[from + i++];
				}

				while (j < end)
				{
					spare[k++] = items[from + j++];
				}
			}

			Array.Copy(spare, 0, items, from, count);
		}
	}
}
