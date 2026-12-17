namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// The rows and cells of a table that take part in its layout, and the columns each cell spans. The cells of every row
/// are in one array, in order, and <see cref="FirstCell"/> gives where each row's cells start.
/// </summary>
internal sealed class PwtTableGrid
{
	public PwtTableGrid(int rows, int cells)
	{
		Rows = new PwtBox[rows];
		FirstCell = new int[rows + 1];
		Cells = new PwtBox[cells];
		RowOf = new int[cells];
		Start = new int[cells];
		Span = new int[cells];
	}

	public PwtBox[] Rows { get; }

	/// <summary>The index in <see cref="Cells"/> of each row's first cell, and after the last row the count of cells.</summary>
	public int[] FirstCell { get; }

	public PwtBox[] Cells { get; }

	public int[] RowOf { get; }

	/// <summary>The first column of each cell.</summary>
	public int[] Start { get; }

	/// <summary>How many columns each cell spans, at least 1.</summary>
	public int[] Span { get; }

	/// <summary>The count of columns, which the row that spans the most gives.</summary>
	public int Columns { get; set; }

	/// <summary>The grid of <paramref name="table"/>: its shown children that are not absolute, and theirs.</summary>
	public static PwtTableGrid Of(PwtBox table)
	{
		var rows = 0;
		var cells = 0;
		for (var i = 0; i < table.Children.Length; i++)
		{
			var row = table.Children[i];
			if (!row.InFlow)
			{
				continue;
			}

			rows++;
			for (var j = 0; j < row.Children.Length; j++)
			{
				if (row.Children[j].InFlow)
				{
					cells++;
				}
			}
		}

		var grid = new PwtTableGrid(rows, cells);
		var r = 0;
		var c = 0;
		for (var i = 0; i < table.Children.Length; i++)
		{
			var row = table.Children[i];
			if (!row.InFlow)
			{
				continue;
			}

			grid.Rows[r] = row;
			grid.FirstCell[r] = c;
			var column = 0;
			for (var j = 0; j < row.Children.Length; j++)
			{
				var cell = row.Children[j];
				if (!cell.InFlow)
				{
					continue;
				}

				var span = Math.Max(1, cell.ColumnSpan);
				grid.Cells[c] = cell;
				grid.RowOf[c] = r;
				grid.Start[c] = column;
				grid.Span[c] = span;
				column += span;
				c++;
			}

			grid.Columns = Math.Max(grid.Columns, column);
			r++;
		}

		grid.FirstCell[rows] = cells;
		return grid;
	}
}
