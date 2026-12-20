namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// The table layout of CSS 2.1 section 17.5, as Chromium's LayoutNG does it, with no space between cells: the widths of
/// the columns, the heights of the rows and the place of each row and cell.
/// </summary>
/// <remarks>
/// <para>
/// A fixed table takes its columns from the cells of its first row: a width in pixels, a percentage of the table's
/// content width, or else a share of what those leave. An automatic table measures each column for its narrowest and
/// widest cell over every row, and shares its content width between those bounds as
/// <see cref="Distribute"/> says. A cell that spans columns is shared to them the same way, from the shortest span up.
/// </para>
/// <para>
/// A row is as tall as its tallest cell, its own height, or a cell's height in pixels, whichever is most, and a table
/// that is given more height shares it between its rows. A cell is as tall as its row, and its vertical-align moves
/// what it holds down. Of a row the engine reads only its height, and of a cell its width, its least and greatest
/// width, its height and its span. A cell's percentage width counts only when it spans one column.
/// </para>
/// </remarks>
internal static class PwtTable
{
	private const int PercentColumn = 0;

	private const int ConstrainedColumn = 1;

	private const int AutoColumn = 2;

	/// <summary>
	/// Places the caption, rows and cells of <paramref name="table"/>, whose border box is at least
	/// <paramref name="width"/> wide and, with <paramref name="definite"/>, at least <paramref name="height"/> tall. A
	/// table is never narrower than its columns' least widths or its caption's, or shorter than its caption and rows.
	/// </summary>
	public static void Place(PwtBox table, double width, double height, bool definite, IPwtContent content)
	{
		var grid = PwtTableGrid.Of(table);
		var n = grid.Columns;
		var caption = table.Head();
		var given = Math.Max(0, width - table.FrameWidth);
		if (caption is not null)
		{
			given = Math.Max(given, PwtIntrinsic.MinWidth(caption, content) + caption.MarginLeft + caption.MarginRight - table.FrameWidth);
		}

		double[] sizes;
		if (IsFixed(table))
		{
			sizes = FixedColumns(grid, given);
		}
		else
		{
			var columns = AutoColumns(grid, content);
			var least = 0.0;
			for (var i = 0; i < n; i++)
			{
				least += columns.Min[i];
			}

			var inner = Math.Max(given, least);
			sizes = Distribute(inner, columns, 0, n, inner, true);
		}

		var x = new double[n + 1];
		for (var i = 0; i < n; i++)
		{
			x[i + 1] = x[i] + sizes[i];
		}

		var innerWidth = Math.Max(given, x[n]);
		table.BoxWidth = innerWidth + table.FrameWidth;
		table.TopSpace = 0;
		if (caption is not null)
		{
			PwtFlex.PlaceHead(caption, Math.Max(0, table.BoxWidth - caption.MarginLeft - caption.MarginRight), content);
			caption.X = caption.MarginLeft;
			caption.Y = caption.MarginTop;
			table.TopSpace = caption.MarginTop + caption.BoxHeight + caption.MarginBottom;
		}

		var rows = grid.Rows.Length;
		var cells = grid.Cells.Length;
		var rowHeight = new double[rows];
		var contentHeight = new double[cells];
		for (var r = 0; r < rows; r++)
		{
			var row = grid.Rows[r];
			rowHeight[r] = row.HeightUnit == PwtUnit.Px ? row.HeightValue : 0;
		}

		for (var c = 0; c < cells; c++)
		{
			var cell = grid.Cells[c];
			PwtFlex.Place(cell, x[grid.Start[c] + grid.Span[c]] - x[grid.Start[c]], 0, false, content);
			contentHeight[c] = cell.BoxHeight;
			var cellHeight = cell.HeightUnit == PwtUnit.Px ? Math.Max(cell.BoxHeight, cell.HeightValue) : cell.BoxHeight;
			rowHeight[grid.RowOf[c]] = Math.Max(rowHeight[grid.RowOf[c]], cellHeight);
		}

		var total = 0.0;
		for (var r = 0; r < rows; r++)
		{
			total += rowHeight[r];
		}

		var extra = definite ? height - table.FrameHeight - total : 0;
		if (extra > 0 && rows > 0)
		{
			// Chromium gives the extra height to the rows in proportion to their heights, or alike when they have none.
			for (var r = 0; r < rows; r++)
			{
				rowHeight[r] += total > 0 ? extra * rowHeight[r] / total : extra / rows;
			}

			total += extra;
		}

		table.BoxHeight = total + table.FrameHeight;

		var y = table.ContentTop;
		var rowTop = new double[rows];
		for (var r = 0; r < rows; r++)
		{
			var row = grid.Rows[r];
			row.X = table.BorderLeft + table.PaddingLeft;
			row.Y = y;
			rowTop[r] = y;
			row.BoxWidth = innerWidth;
			row.BoxHeight = rowHeight[r];
			for (var c = grid.FirstCell[r]; c < grid.FirstCell[r + 1]; c++)
			{
				var cell = grid.Cells[c];
				cell.X = x[grid.Start[c]];
				cell.Y = 0;
				cell.BoxWidth = x[grid.Start[c] + grid.Span[c]] - x[grid.Start[c]];
				var spare = rowHeight[r] - contentHeight[c];
				var offset = cell.VerticalAlign == PwtVerticalAlign.Middle ? spare / 2 : cell.VerticalAlign == PwtVerticalAlign.Bottom ? spare : 0;
				for (var i = 0; i < cell.Children.Length; i++)
				{
					if (cell.Children[i].InFlow)
					{
						cell.Children[i].Y += offset;
					}
				}

				// The cell keeps the place of a definite height, so a later call at its width lays it out afresh rather than shift it twice.
				cell.BoxHeight = rowHeight[r];
				cell.PlacedDefinite = true;
			}

			y += rowHeight[r];
		}

		PlaceRowGroups(table, grid, rowTop, innerWidth);
	}

	/// <summary>
	/// Gives each row group the place of its rows, from the top of its first to the bottom of its last, and moves its
	/// rows into it. A group with no row is as tall as nothing, where the next row starts.
	/// </summary>
	private static void PlaceRowGroups(PwtBox table, PwtTableGrid grid, double[] rowTop, double innerWidth)
	{
		var r = 0;
		var y = table.ContentTop;
		for (var i = 0; i < table.Children.Length; i++)
		{
			var child = table.Children[i];
			if (!child.InFlow)
			{
				continue;
			}

			if (!child.RowGroup)
			{
				y = rowTop[r] + grid.Rows[r].BoxHeight;
				r++;
				continue;
			}

			child.X = table.BorderLeft + table.PaddingLeft;
			child.Y = r < grid.Rows.Length ? rowTop[r] : y;
			child.BoxWidth = innerWidth;
			var bottom = child.Y;
			for (var j = 0; j < child.Children.Length; j++)
			{
				var row = child.Children[j];
				if (!row.InFlow)
				{
					continue;
				}

				bottom = rowTop[r] + row.BoxHeight;
				row.X = 0;
				row.Y = rowTop[r] - child.Y;
				r++;
			}

			child.BoxHeight = bottom - child.Y;
			y = bottom;
		}
	}

	/// <summary>The min-content or max-content width of a table's border box: the sum of its columns' least or greatest widths.</summary>
	public static double Intrinsic(PwtBox table, IPwtContent content, bool max)
	{
		var grid = PwtTableGrid.Of(table);
		var n = grid.Columns;
		if (IsFixed(table))
		{
			var fixedSizes = FixedColumns(grid, 0);
			var sum = 0.0;
			for (var i = 0; i < n; i++)
			{
				sum += fixedSizes[i];
			}

			return sum + table.FrameWidth;
		}

		var columns = AutoColumns(grid, content);
		var least = 0.0;
		var most = 0.0;
		var percentTotal = 0.0;
		var otherMost = 0.0;
		var estimate = 0.0;
		for (var i = 0; i < n; i++)
		{
			least += columns.Min[i];
			most += columns.Max[i];
			if (columns.Percent[i] > 0)
			{
				percentTotal += columns.Percent[i];
				estimate = Math.Max(estimate, columns.Max[i] * 100 / columns.Percent[i]);
			}
			else
			{
				otherMost += columns.Max[i];
			}
		}

		// A column of a percentage is its percentage of the table, so the table is wide enough for each to hold its widest.
		if (percentTotal > 0 && percentTotal < 100)
		{
			estimate = Math.Max(estimate, otherMost * 100 / (100 - percentTotal));
		}

		most = Math.Max(Math.Max(most, estimate), least);
		return (max ? most : least) + table.FrameWidth;
	}

	/// <summary>Whether the table follows <c>table-layout: fixed</c>, which Chromium does only for a table with a width.</summary>
	private static bool IsFixed(PwtBox table) => table.FixedLayout && table.WidthUnit != PwtUnit.Auto;

	/// <summary>
	/// The columns of a fixed table <paramref name="inner"/> wide inside its frame, from the cells of its first row. The
	/// columns without a width share what the others leave alike. Without such a column, what is left goes to the
	/// columns of a width in pixels, or else of a percentage, in proportion to their widths.
	/// </summary>
	private static double[] FixedColumns(PwtTableGrid grid, double inner)
	{
		var n = grid.Columns;
		var sizes = new double[n];
		var kind = new int[n];
		for (var i = 0; i < n; i++)
		{
			kind[i] = AutoColumn;
		}

		if (grid.Rows.Length > 0)
		{
			for (var c = grid.FirstCell[0]; c < grid.FirstCell[1]; c++)
			{
				var cell = grid.Cells[c];
				var span = grid.Span[c];
				if (cell.WidthUnit == PwtUnit.Auto)
				{
					continue;
				}

				var each = cell.WidthUnit == PwtUnit.Px ? cell.WidthValue / span : cell.WidthValue * inner / 100 / span;
				for (var i = grid.Start[c]; i < grid.Start[c] + span; i++)
				{
					sizes[i] = Math.Max(0, each);
					kind[i] = cell.WidthUnit == PwtUnit.Px ? ConstrainedColumn : PercentColumn;
				}
			}
		}

		var used = 0.0;
		var autos = 0;
		var constrained = 0.0;
		var percents = 0.0;
		for (var i = 0; i < n; i++)
		{
			if (kind[i] == AutoColumn)
			{
				autos++;
			}
			else if (kind[i] == ConstrainedColumn)
			{
				constrained += sizes[i];
			}
			else
			{
				percents += sizes[i];
			}

			used += sizes[i];
		}

		var remaining = inner - used;
		if (autos > 0)
		{
			for (var i = 0; i < n; i++)
			{
				if (kind[i] == AutoColumn)
				{
					sizes[i] = Math.Max(0, remaining) / autos;
				}
			}
		}
		else if (remaining > 0)
		{
			var share = constrained > 0 ? ConstrainedColumn : PercentColumn;
			var whole = constrained > 0 ? constrained : percents;
			for (var i = 0; i < n; i++)
			{
				if (whole > 0 && kind[i] == share)
				{
					sizes[i] += remaining * sizes[i] / whole;
				}
				else if (whole == 0)
				{
					sizes[i] = remaining / n;
				}
			}
		}

		return sizes;
	}

	/// <summary>
	/// The least and greatest width of each column of an automatic table. A column takes the most of its cells of one
	/// column, and a column with a cell of a width in pixels is constrained, so its greatest width is the most of those
	/// widths alone. The spanning cells then widen their columns, from the shortest span up.
	/// </summary>
	private static PwtTableColumns AutoColumns(PwtTableGrid grid, IPwtContent content)
	{
		var n = grid.Columns;
		var columns = new PwtTableColumns(n);
		var seen = new bool[n];
		var spanning = 0;
		for (var c = 0; c < grid.Cells.Length; c++)
		{
			if (grid.Span[c] > 1)
			{
				spanning++;
				continue;
			}

			var cell = grid.Cells[c];
			var i = grid.Start[c];
			var least = CellLeast(cell, content);
			var most = CellMost(cell, content, least);
			var constrained = cell.WidthUnit == PwtUnit.Px;
			if (!seen[i])
			{
				columns.Min[i] = least;
				columns.Max[i] = most;
				columns.Constrained[i] = constrained;
				seen[i] = true;
			}
			else
			{
				columns.Min[i] = Math.Max(columns.Min[i], least);
				if (columns.Constrained[i])
				{
					if (constrained)
					{
						columns.Max[i] = Math.Max(columns.Max[i], most);
					}
				}
				else if (constrained)
				{
					columns.Max[i] = most;
					columns.Constrained[i] = true;
				}
				else
				{
					columns.Max[i] = Math.Max(columns.Max[i], most);
				}
			}

			if (cell.WidthUnit == PwtUnit.Percent)
			{
				columns.Percent[i] = Math.Max(columns.Percent[i], cell.WidthValue);
			}

			columns.Max[i] = Math.Max(columns.Max[i], columns.Min[i]);
		}

		// Percentages past 100 are cut, from the first column on.
		var percentTotal = 0.0;
		for (var i = 0; i < n; i++)
		{
			if (columns.Percent[i] > 0)
			{
				columns.Percent[i] = Math.Max(0, Math.Min(columns.Percent[i], 100 - percentTotal));
				percentTotal += columns.Percent[i];
			}
		}

		if (spanning == 0)
		{
			return columns;
		}

		// The spanning cells by their spans, shortest first, and in the grid's order among the same span.
		var order = new int[spanning];
		var count = 0;
		for (var c = 0; c < grid.Cells.Length; c++)
		{
			if (grid.Span[c] <= 1)
			{
				continue;
			}

			var at = count;
			while (at > 0 && grid.Span[order[at - 1]] > grid.Span[c])
			{
				order[at] = order[at - 1];
				at--;
			}

			order[at] = c;
			count++;
		}

		for (var k = 0; k < spanning; k++)
		{
			var c = order[k];
			var cell = grid.Cells[c];
			var start = grid.Start[c];
			var end = start + grid.Span[c];
			var least = CellLeast(cell, content);
			var most = CellMost(cell, content, least);
			var mins = Distribute(least, columns, start, end, 0, false);
			for (var i = start; i < end; i++)
			{
				columns.Min[i] = Math.Max(columns.Min[i], mins[i - start]);
			}

			var maxes = Distribute(most, columns, start, end, 0, false);
			for (var i = start; i < end; i++)
			{
				columns.Max[i] = Math.Max(Math.Max(columns.Max[i], maxes[i - start]), columns.Min[i]);
			}
		}

		return columns;
	}

	/// <summary>
	/// Shares <paramref name="target"/> between the columns from <paramref name="start"/> to <paramref name="end"/>, as
	/// Chromium does in four steps. Each column starts at its least width. Up to the first bound the percentage columns
	/// grow toward their percentage of <paramref name="percentBase"/>, then the constrained columns toward their widest,
	/// then the others toward theirs, each in proportion to how far it has to go. What is past every column's widest
	/// goes to the automatic columns in proportion to their widest, or else to the constrained ones, or else to the
	/// percentage ones in proportion to their percentages. Without <paramref name="percents"/> no column counts as one
	/// of a percentage.
	/// </summary>
	private static double[] Distribute(double target, PwtTableColumns columns, int start, int end, double percentBase, bool percents)
	{
		var n = end - start;
		var sizes = new double[n];
		var share = new double[n];
		var kind = new int[n];
		var minGuess = 0.0;
		var percentGuess = 0.0;
		var specifiedGuess = 0.0;
		var maxGuess = 0.0;
		for (var i = 0; i < n; i++)
		{
			var column = start + i;
			var min = columns.Min[column];
			var max = columns.Max[column];
			minGuess += min;
			if (percents && columns.Percent[column] > 0)
			{
				kind[i] = PercentColumn;
				share[i] = Math.Max(min, columns.Percent[column] * percentBase / 100);
				percentGuess += share[i];
				specifiedGuess += share[i];
				maxGuess += share[i];
			}
			else
			{
				kind[i] = columns.Constrained[column] ? ConstrainedColumn : AutoColumn;
				percentGuess += min;
				specifiedGuess += kind[i] == ConstrainedColumn ? max : min;
				maxGuess += max;
			}
		}

		if (target <= minGuess)
		{
			for (var i = 0; i < n; i++)
			{
				sizes[i] = columns.Min[start + i];
			}
		}
		else if (target <= percentGuess)
		{
			var ratio = (target - minGuess) / (percentGuess - minGuess);
			for (var i = 0; i < n; i++)
			{
				var min = columns.Min[start + i];
				sizes[i] = kind[i] == PercentColumn ? min + ((share[i] - min) * ratio) : min;
			}
		}
		else if (target <= specifiedGuess)
		{
			var ratio = (target - percentGuess) / (specifiedGuess - percentGuess);
			for (var i = 0; i < n; i++)
			{
				var min = columns.Min[start + i];
				var max = columns.Max[start + i];
				sizes[i] = kind[i] == PercentColumn ? share[i] : kind[i] == ConstrainedColumn ? min + ((max - min) * ratio) : min;
			}
		}
		else if (target <= maxGuess)
		{
			var ratio = (target - specifiedGuess) / (maxGuess - specifiedGuess);
			for (var i = 0; i < n; i++)
			{
				var min = columns.Min[start + i];
				var max = columns.Max[start + i];
				sizes[i] = kind[i] == PercentColumn ? share[i] : kind[i] == ConstrainedColumn ? max : min + ((max - min) * ratio);
			}
		}
		else
		{
			var autos = 0;
			var autoMost = 0.0;
			var constrainedCount = 0;
			var constrainedMost = 0.0;
			var percentTotal = 0.0;
			for (var i = 0; i < n; i++)
			{
				var max = columns.Max[start + i];
				sizes[i] = kind[i] == PercentColumn ? share[i] : max;
				if (kind[i] == AutoColumn)
				{
					autos++;
					autoMost += max;
				}
				else if (kind[i] == ConstrainedColumn)
				{
					constrainedCount++;
					constrainedMost += max;
				}
				else
				{
					percentTotal += columns.Percent[start + i];
				}
			}

			var excess = target - maxGuess;
			for (var i = 0; i < n; i++)
			{
				var max = columns.Max[start + i];
				var part = 0.0;
				if (autos > 0)
				{
					if (kind[i] == AutoColumn)
					{
						part = autoMost > 0 ? max / autoMost : 1.0 / autos;
					}
				}
				else if (constrainedCount > 0)
				{
					if (kind[i] == ConstrainedColumn)
					{
						part = constrainedMost > 0 ? max / constrainedMost : 1.0 / constrainedCount;
					}
				}
				else if (percentTotal > 0)
				{
					part = columns.Percent[start + i] / percentTotal;
				}

				sizes[i] += excess * part;
			}
		}

		return sizes;
	}

	/// <summary>The narrowest a cell's column may be: its content's min-content width, or its <c>min-width</c> in pixels if more.</summary>
	private static double CellLeast(PwtBox cell, IPwtContent content)
	{
		var least = PwtIntrinsic.MinWidth(cell, content);
		return cell.MinWidthUnit == PwtUnit.Px ? Math.Max(least, cell.MinWidthValue) : least;
	}

	/// <summary>The widest a cell asks its column to be: its width in pixels or else its content's max-content width, within its <c>max-width</c> and no less than <paramref name="least"/>.</summary>
	private static double CellMost(PwtBox cell, IPwtContent content, double least)
	{
		var most = cell.WidthUnit == PwtUnit.Px ? cell.WidthValue : PwtIntrinsic.MaxWidth(cell, content);
		if (cell.MaxWidthUnit == PwtUnit.Px)
		{
			most = Math.Min(most, cell.MaxWidthValue);
		}

		return Math.Max(least, most);
	}
}
