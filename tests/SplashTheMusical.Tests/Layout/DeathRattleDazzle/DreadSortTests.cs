using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadSort"/> leaves blocks of equal keys in the order <c>List&lt;int&gt;.Sort</c> with a comparison leaves
/// them, which is the order the research code's sweeps and start order get.
/// </summary>
public class DreadSortTests
{
	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void ItGivesTheOrderOfListSortOnKeysWithTies(bool byBlock)
	{
		var random = new Random(824);
		var problems = new List<string>();
		for (var trial = 0; trial < 3000; trial++)
		{
			var count = random.Next(0, 200);
			var distinct = 1 + random.Next(0, Math.Max(count, 1));
			var keys = new double[count];
			for (var i = 0; i < count; i++)
			{
				keys[i] = random.Next(0, distinct) * 0.5;
			}

			var problem = Compare(keys, byBlock);
			if (problem is not null)
			{
				problems.Add($"trial {trial}: {problem}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row(100)]
	[Row(257)]
	[Row(1000)]
	public void ItGivesTheOrderOfListSortOnAQuicksortAdversary(int count)
	{
		var values = Adversary(count);
		var keys = new double[count];
		var paired = new double[count];
		for (var i = 0; i < count; i++)
		{
			keys[i] = values[i];
			paired[i] = values[i] / 2;
		}

		Compare(keys, false).Should().BeNull();
		Compare(paired, false).Should().BeNull();
		Compare(paired, true).Should().BeNull();
	}

	/// <summary>Sorts blocks 0 to n - 1 by <paramref name="keys"/> both ways, and names the first place they differ, or gives null.</summary>
	private static string? Compare(double[] keys, bool byBlock)
	{
		var count = keys.Length;
		var expected = Enumerable.Range(0, count).ToList();
		expected.Sort((a, b) =>
		{
			var c = keys[a].CompareTo(keys[b]);
			return c != 0 || !byBlock ? c : a.CompareTo(b);
		});
		var blocks = Enumerable.Range(0, count).ToArray();
		var sortKeys = (double[])keys.Clone();

		DreadSort.Sort(blocks, sortKeys, count, byBlock);

		for (var i = 0; i < count; i++)
		{
			if (blocks[i] != expected[i] || sortKeys[i] != keys[blocks[i]])
			{
				return $"{count} blocks differ at {i}: {blocks[i]} and {expected[i]}";
			}
		}

		return null;
	}

	/// <summary>
	/// Values that make <c>List&lt;int&gt;.Sort</c> partition as badly as it can, so it falls back to heap sort: McIlroy,
	/// "A killer adversary for quicksort", 1999, which fixes each value only when a comparison needs it.
	/// </summary>
	private static int[] Adversary(int count)
	{
		var values = new int[count];
		Array.Fill(values, count);
		var gas = count;
		var solid = 0;
		var candidate = 0;
		var order = Enumerable.Range(0, count).ToList();
		order.Sort((x, y) =>
		{
			if (values[x] == gas && values[y] == gas)
			{
				values[x == candidate ? x : y] = solid++;
			}

			if (values[x] == gas)
			{
				candidate = x;
			}
			else if (values[y] == gas)
			{
				candidate = y;
			}

			return values[x].CompareTo(values[y]);
		});
		return values;
	}
}
