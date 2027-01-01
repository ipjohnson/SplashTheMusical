namespace SplashTheMusical.Levels;

/// <summary>
/// The frame a level is drawn in. <see cref="LevelRenderer"/> draws every level in its full size, and
/// <see cref="LevelOutlineRenderer"/> no taller than its rows. A level with more rows than <see cref="Rows"/> pages.
/// </summary>
internal readonly struct LevelFrame(double width, double height, int rows)
{
	public double Width { get; } = width;

	public double Height { get; } = height;

	public int Rows { get; } = rows;

	public static LevelFrame Default { get; } = new(640, 360, 8);

	/// <summary>The default frame of an outline, whose height is the most it is drawn.</summary>
	public static LevelFrame Outline { get; } = new(640, 436, 12);
}

/// <summary>
/// One page of a level's rows: the rows from <see cref="First"/> on, <see cref="Count"/> of them, of
/// <see cref="Total"/>.
/// </summary>
internal readonly struct LevelPage(int index, int pages, int first, int count, int total)
{
	public int Index { get; } = index;

	public int Pages { get; } = pages;

	public int First { get; } = first;

	public int Count { get; } = count;

	public int Total { get; } = total;

	public bool HasPrevious => Index > 0;

	public bool HasNext => Index < Pages - 1;

	/// <summary>The pager's text, such as <c>1–8 of 16</c>, or <c>0 of 0</c> for a level with no rows.</summary>
	public string Label => Total == 0 ? "0 of 0" : $"{First + 1}–{First + Count} of {Total}";

	/// <summary>
	/// The page at <paramref name="index"/> of <paramref name="total"/> rows split into pages of
	/// <paramref name="rowsPerPage"/>. An index past either end gives the first or the last page, and a level with no rows
	/// has one empty page.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="rowsPerPage"/> is less than 1, or <paramref name="total"/> is negative.</exception>
	public static LevelPage Of(int total, int rowsPerPage, int index)
	{
		ArgumentOutOfRangeException.ThrowIfLessThan(rowsPerPage, 1);
		ArgumentOutOfRangeException.ThrowIfNegative(total);
		var pages = total == 0 ? 1 : (total - 1) / rowsPerPage + 1;
		var page = index < 0 ? 0 : index >= pages ? pages - 1 : index;
		var first = page * rowsPerPage;
		var count = Math.Min(rowsPerPage, total - first);
		return new LevelPage(page, pages, first, count, total);
	}

	/// <summary>The page that holds the row at <paramref name="row"/>, as a drill back up shows the row it came from.</summary>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="row"/> is outside the rows.</exception>
	public static LevelPage Holding(int total, int rowsPerPage, int row)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(row);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, total);
		ArgumentOutOfRangeException.ThrowIfLessThan(rowsPerPage, 1);
		return Of(total, rowsPerPage, row / rowsPerPage);
	}
}
