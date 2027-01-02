using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>A column of a table: where its cells start, how wide their lines are at most, and its name or <c>null</c>.</summary>
internal sealed class FigureTableColumn(double x, double width, List<FigureRun>? name = null)
{
	public double X { get; } = x;

	public double Width { get; } = width;

	public List<FigureRun>? Name { get; } = name;
}

/// <summary>
/// Places the rows of a figure's table. The table of tracks stands in their columns, which <see cref="FigureTrackPlacer"/>
/// gives. The table of a path has columns of its own of one width, which are as wide as the picture over them lets them be.
/// </summary>
internal sealed class FigureTablePlacer(FigureTable table, FigureTexts texts, Checkpoint checkpoint)
{
	/// <summary>The gap between the picture and the table.</summary>
	public const double Gap = 28;

	/// <summary>The widths of the headings of the rows: the least, the one a heading of several words is broken at, and the most.</summary>
	public const double LeastHeadingWidth = 88;
	public const double UsualHeadingWidth = 152;
	public const double MostHeadingWidth = 200;

	private const double Grid = 4;
	private const double CellPaddingY = 7;

	/// <summary>The gap between two columns of a path's table, and between the headings and the first one.</summary>
	private const double ColumnGap = 24;
	private const double LeastCellWidth = 64;

	/// <summary>The widest that a cell gets for a long word.</summary>
	private const double MostWordWidth = 304;

	/// <summary>The widest that a cell gets under a wide picture, where a longer line is hard to read.</summary>
	private const double MostCellWidth = 400;

	/// <summary>
	/// Places the heading and the rows, and returns the bottom of the last one. A rule stands over each row.
	/// </summary>
	/// <param name="y">The top of the heading and of the columns' names.</param>
	/// <param name="headingWidth">The room for the heading of the table.</param>
	/// <param name="rowHeadingWidth">The room for the headings of the rows.</param>
	public double Place(List<FigureLabel> labels, List<double> rules, double left, double y, double headingWidth, double rowHeadingWidth, List<FigureTableColumn> columns)
	{
		ArgumentNullException.ThrowIfNull(labels);
		ArgumentNullException.ThrowIfNull(rules);
		ArgumentNullException.ThrowIfNull(columns);
		double Add(FigureTextKind kind, List<FigureRun> runs, double x, double width)
		{
			var lines = texts.Wrap(kind, runs, width);
			if (lines.Lines.Count > 0)
			{
				labels.Add(new FigureLabel(lines, x, y));
			}

			return y + lines.Height;
		}

		var bottom = Add(FigureTextKind.Heading, FigureTexts.Runs(table.Heading), left, headingWidth);
		foreach (var column in columns)
		{
			if (column.Name is { } name)
			{
				bottom = Math.Max(bottom, Add(FigureTextKind.Stage, name, column.X, column.Width));
			}
		}

		foreach (var row in table.Rows)
		{
			checkpoint.Check();
			y = FigureCards.Up(bottom + CellPaddingY, Grid);
			rules.Add(y);
			y += CellPaddingY;
			bottom = Add(FigureTextKind.Stage, FigureTexts.Runs(row.Heading), left, rowHeadingWidth);
			for (var i = 0; i < columns.Count; i++)
			{
				bottom = Math.Max(bottom, Add(FigureTextKind.Cell, FigureTexts.Runs(row.Cells[i]), columns[i].X, columns[i].Width));
			}
		}

		return bottom + CellPaddingY;
	}

	/// <summary>The least width of a table with columns of its own: one where no word breaks that fits the widest cell.</summary>
	public double LeastWidth() => WidthOf(RowHeadingWidth(), LeastCell());

	/// <summary>Places the table under the picture of a path, in columns of one width, and makes the picture higher by it.</summary>
	/// <param name="places">The picture, which is as wide as <see cref="LeastWidth"/> at least.</param>
	public void PlaceUnder(FigurePlaces places)
	{
		ArgumentNullException.ThrowIfNull(places);
		if (table.Rows.Count == 0)
		{
			return;
		}

		var (count, heading, least) = (table.Rows[0].Cells.Count, RowHeadingWidth(), LeastCell());
		var room = Math.Floor((((places.Width - heading) / count) - ColumnGap) / Grid) * Grid;
		var cell = Math.Clamp(room, least, Math.Max(least, MostCellWidth));
		var columns = new List<FigureTableColumn>();
		for (var i = 0; i < count; i++)
		{
			columns.Add(new FigureTableColumn(heading + ColumnGap + (i * (cell + ColumnGap)), cell));
		}

		// The rules end with the picture, but for a table whose columns are at their widest.
		var width = room > cell ? WidthOf(heading, cell) : places.Width;
		var rules = new List<double>();
		places.Height = Place(places.Labels, rules, 0, places.Height + Gap, width, heading, columns);
		foreach (var y in rules)
		{
			places.Rules.Add(new FigureStroke([new(0, y), new(width, y)], hasArrowAtStart: false, hasArrowAtEnd: false));
		}
	}

	private double WidthOf(double heading, double cell) => table.Rows.Count == 0 ? 0 : heading + (table.Rows[0].Cells.Count * (ColumnGap + cell));

	private double RowHeadingWidth()
	{
		var width = LeastHeadingWidth;
		foreach (var row in table.Rows)
		{
			width = Math.Max(width, WidthFor(FigureTextKind.Stage, row.Heading, UsualHeadingWidth));
		}

		return FigureCards.Up(Math.Min(width, MostHeadingWidth), Grid);
	}

	/// <summary>The least width of a cell: less for each column more, and no more than the longest text needs in one line.</summary>
	private double LeastCell()
	{
		var width = LeastCellWidth;
		foreach (var row in table.Rows)
		{
			var usual = row.Cells.Count switch { <= 2 => 216, 3 => 184, 4 => 160, 5 => 136, _ => 120 };
			foreach (var cell in row.Cells)
			{
				width = Math.Max(width, WidthFor(FigureTextKind.Cell, cell, usual));
			}
		}

		return FigureCards.Up(Math.Min(width, MostWordWidth), Grid);
	}

	/// <summary>The width of a text that is broken at a usual width, or of its longest word when that is wider.</summary>
	private double WidthFor(FigureTextKind kind, string text, double usual)
	{
		var runs = FigureTexts.Runs(text);
		return Math.Ceiling(Math.Max(texts.Wrap(kind, runs, usual).Width, texts.WidestWord(kind, runs)));
	}
}
