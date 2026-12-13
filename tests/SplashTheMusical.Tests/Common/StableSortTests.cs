using CsCheck;
using SplashTheMusical.Common;

namespace SplashTheMusical.Tests.Common;

/// <summary>
/// Holds StableSort to GWT's merge sort, which elkjs runs: Fixtures/StableSort/comparisons.txt, which
/// <c>mise run stable-sort-fixture</c> writes from the pinned elkjs, gives the comparisons GWT asks and the order it
/// leaves on each list.
/// </summary>
public sealed class StableSortTests
{
	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "StableSort", "comparisons.txt"));

	[VerifyTest]
	public void AsksTheComparisonsOfGwtsMergeSortInOrder()
	{
		var problems = new List<string>();
		var lists = 0;
		foreach (var line in Lines.Where(line => !line.StartsWith('#')))
		{
			var fields = line.Split('\t');
			var keys = Numbers(fields[1]);
			var asked = new List<string>();
			var compare = Comparer(fields[0], keys);
			var ids = Enumerable.Range(0, keys.Length).ToArray();

			StableSort.Sort(ids, new int[ids.Length], (left, right) =>
			{
				asked.Add($"{left},{right}");
				return compare(left, right);
			});

			if (string.Join(' ', asked) != fields[2])
				problems.Add($"{fields[0]} {fields[1]}: asked {string.Join(' ', asked)}, GWT asks {fields[2]}");
			if (string.Join(' ', ids) != fields[3])
				problems.Add($"{fields[0]} {fields[1]}: sorted {string.Join(' ', ids)}, GWT sorts {fields[3]}");
			lists++;
		}

		lists.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void SortsStablyAsLinqDoes() =>
		Gen.Int[0, 12].Array[0, 300].Sample(keys =>
		{
			var ids = Enumerable.Range(0, keys.Length).ToArray();
			var expected = ids.OrderBy(id => keys[id]).ToArray();

			StableSort.Sort(ids, new int[ids.Length + 3], (left, right) => keys[left] - keys[right]);

			ids.Should().Equal(expected);
		});

	[VerifyTest]
	public void SortsASliceAndLeavesTheRestOfTheArray()
	{
		int[] items = [9, 40, 8, 31, 7, 22, 6, 13, 5, 4, 30, 21, 12, 3, 2, 1];

		StableSort.Sort(items.AsSpan(1, 13), new int[13], (left, right) => left % 10 - right % 10);

		items.Should().Equal([9, 40, 30, 31, 21, 22, 12, 13, 3, 4, 5, 6, 7, 8, 2, 1]);
	}

	[VerifyTest]
	public void RefusesATempShorterThanTheItems() =>
		Throws<ArgumentException>(() => StableSort.Sort(new int[8], new int[7], (left, right) => left - right));

	private static int[] Numbers(string field) => field.Length == 0 ? [] : [.. field.Split(' ').Select(int.Parse)];

	/// <summary>The comparers the fixture names: "keys" subtracts the keys, and "cycle" orders them modulo 3 as a cycle.</summary>
	private static IntComparison Comparer(string name, int[] keys) => name switch
	{
		"keys" => (left, right) => keys[left] - keys[right],
		"cycle" => (left, right) => Cycle(keys[left] % 3, keys[right] % 3),
		_ => throw new InvalidDataException($"The fixture names the comparer {name}."),
	};

	private static int Cycle(int left, int right) => left == right ? 0 : (left + 1) % 3 == right ? -1 : 1;
}
