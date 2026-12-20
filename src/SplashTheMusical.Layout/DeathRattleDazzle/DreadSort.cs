namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Sorts blocks by a key as the research code's <c>List&lt;int&gt;.Sort</c> with a comparison does, so blocks whose keys
/// are equal end in .NET's order.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 sorts the blocks of a rank with <c>List&lt;int&gt;.Sort</c>, by
/// their keys alone in the barycentre sweeps, and by key and then block where the order search starts. .NET's sort is
/// not stable, so where two keys are equal only .NET's own steps give the research code's order. This is a port of the
/// introsort of <c>ArraySortHelper&lt;T&gt;</c> for a comparison, from dotnet/runtime under the MIT license, as
/// THIRD-PARTY-NOTICES.md lists: insertion sort below 17 elements, a median of three pivot, and heap sort past a depth
/// of twice the logarithm. It sorts a pair of arrays, a block and its key, and compares the keys with
/// <c>CompareTo</c>, as the research code's comparison does.
/// </para>
/// <para>
/// Introsort is Musser, "Introspective sorting and selection algorithms", Software: Practice and Experience 27(8), 1997:
/// median of three quicksort that turns to heap sort past a depth of twice the logarithm, with insertion sort for small
/// runs. .NET sorts each small run as it reaches it, where Musser leaves them to one pass at the end.
/// </para>
/// </remarks>
internal static class DreadSort
{
	private const int IntrosortSizeThreshold = 16;

	/// <summary>
	/// Sorts the first <paramref name="count"/> of <paramref name="blocks"/> and <paramref name="keys"/> together by key,
	/// and by block where two keys are equal when <paramref name="byBlock"/> is set.
	/// </summary>
	public static void Sort(int[] blocks, double[] keys, int count, bool byBlock)
	{
		if (count > 1)
		{
			IntroSort(blocks, keys, 0, count, 2 * (Log2(count) + 1), byBlock);
		}
	}

	private static int Log2(int value)
	{
		var log = 0;
		while (value > 1)
		{
			value >>= 1;
			log++;
		}

		return log;
	}

	private static int Compare(double keyA, int blockA, double keyB, int blockB, bool byBlock)
	{
		var c = keyA.CompareTo(keyB);
		return c != 0 || !byBlock ? c : blockA.CompareTo(blockB);
	}

	private static void IntroSort(int[] blocks, double[] keys, int lo, int size, int depthLimit, bool byBlock)
	{
		var partitionSize = size;
		while (partitionSize > 1)
		{
			if (partitionSize <= IntrosortSizeThreshold)
			{
				if (partitionSize == 2)
				{
					SwapIfGreater(blocks, keys, lo, lo + 1, byBlock);
					return;
				}

				if (partitionSize == 3)
				{
					SwapIfGreater(blocks, keys, lo, lo + 1, byBlock);
					SwapIfGreater(blocks, keys, lo, lo + 2, byBlock);
					SwapIfGreater(blocks, keys, lo + 1, lo + 2, byBlock);
					return;
				}

				InsertionSort(blocks, keys, lo, partitionSize, byBlock);
				return;
			}

			if (depthLimit == 0)
			{
				HeapSort(blocks, keys, lo, partitionSize, byBlock);
				return;
			}

			depthLimit--;
			var p = PickPivotAndPartition(blocks, keys, lo, partitionSize, byBlock);
			IntroSort(blocks, keys, lo + p + 1, partitionSize - (p + 1), depthLimit, byBlock);
			partitionSize = p;
		}
	}

	private static int PickPivotAndPartition(int[] blocks, double[] keys, int lo, int size, bool byBlock)
	{
		var hi = size - 1;
		var middle = hi >> 1;
		SwapIfGreater(blocks, keys, lo, lo + middle, byBlock);
		SwapIfGreater(blocks, keys, lo, lo + hi, byBlock);
		SwapIfGreater(blocks, keys, lo + middle, lo + hi, byBlock);
		var pivotKey = keys[lo + middle];
		var pivotBlock = blocks[lo + middle];
		Swap(blocks, keys, lo + middle, lo + hi - 1);
		var left = 0;
		var right = hi - 1;
		while (left < right)
		{
			while (true)
			{
				left++;
				if (Compare(keys[lo + left], blocks[lo + left], pivotKey, pivotBlock, byBlock) >= 0)
				{
					break;
				}
			}

			while (true)
			{
				right--;
				if (Compare(pivotKey, pivotBlock, keys[lo + right], blocks[lo + right], byBlock) >= 0)
				{
					break;
				}
			}

			if (left >= right)
			{
				break;
			}

			Swap(blocks, keys, lo + left, lo + right);
		}

		if (left != hi - 1)
		{
			Swap(blocks, keys, lo + left, lo + hi - 1);
		}

		return left;
	}

	private static void HeapSort(int[] blocks, double[] keys, int lo, int n, bool byBlock)
	{
		for (var i = n >> 1; i >= 1; i--)
		{
			DownHeap(blocks, keys, lo, i, n, byBlock);
		}

		for (var i = n; i > 1; i--)
		{
			Swap(blocks, keys, lo, lo + i - 1);
			DownHeap(blocks, keys, lo, 1, i - 1, byBlock);
		}
	}

	private static void DownHeap(int[] blocks, double[] keys, int lo, int i, int n, bool byBlock)
	{
		var key = keys[lo + i - 1];
		var block = blocks[lo + i - 1];
		while (i <= n >> 1)
		{
			var child = 2 * i;
			if (child < n && Compare(keys[lo + child - 1], blocks[lo + child - 1], keys[lo + child], blocks[lo + child], byBlock) < 0)
			{
				child++;
			}

			if (Compare(key, block, keys[lo + child - 1], blocks[lo + child - 1], byBlock) >= 0)
			{
				break;
			}

			keys[lo + i - 1] = keys[lo + child - 1];
			blocks[lo + i - 1] = blocks[lo + child - 1];
			i = child;
		}

		keys[lo + i - 1] = key;
		blocks[lo + i - 1] = block;
	}

	private static void InsertionSort(int[] blocks, double[] keys, int lo, int size, bool byBlock)
	{
		for (var i = 0; i < size - 1; i++)
		{
			var key = keys[lo + i + 1];
			var block = blocks[lo + i + 1];
			var j = i;
			while (j >= 0 && Compare(key, block, keys[lo + j], blocks[lo + j], byBlock) < 0)
			{
				keys[lo + j + 1] = keys[lo + j];
				blocks[lo + j + 1] = blocks[lo + j];
				j--;
			}

			keys[lo + j + 1] = key;
			blocks[lo + j + 1] = block;
		}
	}

	private static void SwapIfGreater(int[] blocks, double[] keys, int i, int j, bool byBlock)
	{
		if (Compare(keys[i], blocks[i], keys[j], blocks[j], byBlock) > 0)
		{
			Swap(blocks, keys, i, j);
		}
	}

	private static void Swap(int[] blocks, double[] keys, int i, int j)
	{
		var key = keys[i];
		keys[i] = keys[j];
		keys[j] = key;
		var block = blocks[i];
		blocks[i] = blocks[j];
		blocks[j] = block;
	}
}
