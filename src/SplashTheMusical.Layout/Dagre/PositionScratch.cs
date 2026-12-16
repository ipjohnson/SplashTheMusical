namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// The arrays <see cref="BrandesKopf"/> fills for each of its four alignments and its block graph, which the next
/// layout fills again. They hold handles and numbers, and nothing of the diagram.
/// </summary>
internal sealed class PositionScratch
{
	private readonly double[][] _xss = [[], [], [], []];
	private int[] _root = [];
	private int[] _align = [];
	private int[] _pos = [];
	private double[] _balanced = [];

	/// <summary>The edges of type 1 and type 2 conflicts, each with its lower handle first.</summary>
	public HashSet<(int, int)> Conflicts { get; } = [];

	/// <summary>One node's neighbours, sorted by their position.</summary>
	public List<int> Neighbors { get; } = [];

	public BrandesKopf.BlockGraph Blocks { get; } = new();

	/// <summary>The slots of the arrays, which grow with the largest graph the instance served.</summary>
	public long Size
	{
		get
		{
			long size = _root.Length + _align.Length + _pos.Length + _balanced.Length + Blocks.Size;
			foreach (var xs in _xss)
			{
				size += xs.Length;
			}

			return size;
		}
	}

	/// <summary><c>verticalAlignment</c>'s root, align and pos, room for <paramref name="size"/> handles, each 0.</summary>
	public (int[] Root, int[] Align, int[] Pos) Alignment(int size)
	{
		if (_root.Length < size)
		{
			var length = Math.Max(size, _root.Length * 2);
			_root = new int[length];
			_align = new int[length];
			_pos = new int[length];
		}
		else
		{
			Array.Clear(_root, 0, size);
			Array.Clear(_align, 0, size);
			Array.Clear(_pos, 0, size);
		}

		return (_root, _align, _pos);
	}

	/// <summary>The x of each handle in one of the four alignments, room for <paramref name="size"/>, each NaN.</summary>
	public double[] Xs(int alignment, int size)
	{
		var xs = NaNs(_xss[alignment], size);
		_xss[alignment] = xs;
		return xs;
	}

	/// <summary>The balanced x of each handle, room for <paramref name="size"/>, each NaN.</summary>
	public double[] Balanced(int size)
	{
		_balanced = NaNs(_balanced, size);
		return _balanced;
	}

	// The array, or a larger one when it holds fewer than size, with its first size elements NaN.
	private static double[] NaNs(double[] array, int size)
	{
		if (array.Length < size)
		{
			array = new double[Math.Max(size, array.Length * 2)];
		}

		Array.Fill(array, double.NaN, 0, size);
		return array;
	}
}
