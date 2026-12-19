namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// The grid layout of CSS Grid Layout 1 for the shape the mockup's subset takes: columns of lengths, percentages and
/// <c>fr</c>, items placed in order row by row, each spanning one or more columns, and rows as tall as their tallest item.
/// </summary>
/// <remarks>
/// <para>
/// A fixed track takes its width, and a percentage is of the grid's content width. An <c>fr</c> track is
/// <c>minmax(auto, Nfr)</c>: its base size is the largest minimum contribution of the items of one column in it, and
/// an item that spans several columns, one of them flexible, adds what it lacks to the flexible ones in proportion to
/// their factors, as section 12.5 step 4 has it. Such an item's automatic minimum width is 0, as section 6.6 has it, so
/// only a width or a <c>min-width</c> of its own makes it add. The flexible tracks then share what is left, as section
/// 12.7 finds the size of an <c>fr</c>.
/// </para>
/// <para>
/// The rows are implicit <c>auto</c> rows. A grid that is given a height shares what its rows leave between them, as
/// <c>align-content: normal</c> stretches auto tracks. An item fills its cell unless it has a width, an auto margin or
/// an <c>align-self</c> other than <c>stretch</c>. A percentage height of an item counts as <c>auto</c>.
/// </para>
/// </remarks>
internal static class PwtGrid
{
	/// <summary>Places the items of <paramref name="grid"/>, whose border box is <paramref name="width"/> wide and, with <paramref name="definite"/>, <paramref name="height"/> tall.</summary>
	public static void Place(PwtBox grid, double width, double height, bool definite, IPwtContent content)
	{
		var innerWidth = Math.Max(0, width - grid.FrameWidth);
		var items = Items(grid);
		var count = items.Length;
		var n = Tracks(grid);
		var start = new int[count];
		var span = new int[count];
		var rowOf = new int[count];
		var rows = Arrange(grid, items, n, start, span, rowOf);
		var sizes = Columns(grid, items, start, span, n, innerWidth, content);

		var x = new double[n + 1];
		for (var t = 0; t < n; t++)
		{
			x[t + 1] = x[t] + sizes[t] + grid.ColumnGap;
		}

		var widths = new double[count];
		var heights = new double[count];
		var rowHeight = new double[rows];
		for (var i = 0; i < count; i++)
		{
			var item = items[i];
			var area = Area(x, start[i], span[i], grid.ColumnGap);
			widths[i] = ItemWidth(item, area, content);
			if (item.HeightUnit == PwtUnit.Px)
			{
				heights[i] = item.HeightValue;
			}
			else
			{
				PwtFlex.Place(item, widths[i], 0, false, content);
				heights[i] = item.BoxHeight;
			}

			heights[i] = ClampHeight(item, heights[i]);
			rowHeight[rowOf[i]] = Math.Max(rowHeight[rowOf[i]], heights[i] + item.MarginTop + item.MarginBottom);
		}

		var total = rows > 1 ? grid.RowGap * (rows - 1) : 0;
		for (var r = 0; r < rows; r++)
		{
			total += rowHeight[r];
		}

		if (definite)
		{
			var extra = height - grid.FrameHeight - total;
			for (var r = 0; r < rows && extra > 0; r++)
			{
				rowHeight[r] += extra / rows;
			}

			grid.BoxHeight = height;
		}
		else
		{
			grid.BoxHeight = total + grid.FrameHeight;
		}

		var y = new double[rows + 1];
		for (var r = 0; r < rows; r++)
		{
			y[r + 1] = y[r] + rowHeight[r] + grid.RowGap;
		}

		var left = grid.BorderLeft + grid.PaddingLeft;
		var top = grid.BorderTop + grid.PaddingTop;
		for (var i = 0; i < count; i++)
		{
			var item = items[i];
			var line = rowHeight[rowOf[i]];
			var autoY = item.MarginTopAuto || item.MarginBottomAuto;
			var align = item.AlignSelf == PwtAlign.Auto ? grid.AlignItems : item.AlignSelf;
			if (item.HeightUnit != PwtUnit.Px && align == PwtAlign.Stretch && !autoY)
			{
				heights[i] = ClampHeight(item, line - item.MarginTop - item.MarginBottom);
			}

			var spareX = Area(x, start[i], span[i], grid.ColumnGap) - widths[i] - item.MarginLeft - item.MarginRight;
			var spareY = line - heights[i] - item.MarginTop - item.MarginBottom;
			var offsetX = Offset(spareX, item.MarginLeftAuto, item.MarginRightAuto, PwtAlign.Start);
			var offsetY = Offset(spareY, item.MarginTopAuto, item.MarginBottomAuto, align);
			item.X = left + x[start[i]] + item.MarginLeft + offsetX;
			item.Y = top + y[rowOf[i]] + item.MarginTop + offsetY;
			PwtFlex.Place(item, widths[i], heights[i], true, content);
		}
	}

	/// <summary>The width of <paramref name="grid"/>'s border box at its min-content or max-content size.</summary>
	public static double Intrinsic(PwtBox grid, IPwtContent content, bool max)
	{
		var items = Items(grid);
		var count = items.Length;
		var n = Tracks(grid);
		var start = new int[count];
		var span = new int[count];
		var rowOf = new int[count];
		Arrange(grid, items, n, start, span, rowOf);
		var sizes = Bases(grid, items, start, span, n, 0, false, content);
		if (max)
		{
			// Section 12.7 under a max-content constraint: the fr is large enough for each flexible track's base and
			// for each item's max-content contribution over the tracks it spans.
			var fraction = 0.0;
			for (var t = 0; t < n; t++)
			{
				if (IsFlexible(grid, t))
				{
					var factor = Factor(grid, t);
					fraction = Math.Max(fraction, factor > 1 ? sizes[t] / factor : sizes[t]);
				}
			}

			for (var i = 0; i < count; i++)
			{
				var fixedWidth = grid.ColumnGap * (span[i] - 1);
				var factors = 0.0;
				for (var t = start[i]; t < start[i] + span[i]; t++)
				{
					if (IsFlexible(grid, t))
					{
						factors += Factor(grid, t);
					}
					else
					{
						fixedWidth += sizes[t];
					}
				}

				if (factors > 0)
				{
					fraction = Math.Max(fraction, (MaxContribution(items[i], content) - fixedWidth) / Math.Max(1, factors));
				}
			}

			for (var t = 0; t < n; t++)
			{
				if (IsFlexible(grid, t))
				{
					sizes[t] = Math.Max(sizes[t], fraction * Factor(grid, t));
				}
			}
		}

		var width = grid.ColumnGap * (n - 1);
		for (var t = 0; t < n; t++)
		{
			width += sizes[t];
		}

		return width + grid.FrameWidth;
	}

	/// <summary>The count of columns. A grid without tracks has one, which takes its width as <c>1fr</c> does.</summary>
	private static int Tracks(PwtBox grid) => Math.Max(1, grid.GridColumnUnits.Length);

	private static bool IsFlexible(PwtBox grid, int track) => grid.GridColumnUnits.Length == 0 || grid.GridColumnUnits[track] == PwtUnit.Fr;

	private static double Factor(PwtBox grid, int track) => grid.GridColumnUnits.Length == 0 ? 1 : grid.GridColumnValues[track];

	private static PwtBox[] Items(PwtBox grid)
	{
		var count = 0;
		for (var i = 0; i < grid.Children.Length; i++)
		{
			if (grid.Children[i].InFlow)
			{
				count++;
			}
		}

		var items = new PwtBox[count];
		count = 0;
		for (var i = 0; i < grid.Children.Length; i++)
		{
			if (grid.Children[i].InFlow)
			{
				items[count++] = grid.Children[i];
			}
		}

		return items;
	}

	/// <summary>
	/// Section 8.5 for items in order: each starts where the one before ends, or at the next row when the rest of its
	/// row is too narrow for its span. Gives the count of rows.
	/// </summary>
	private static int Arrange(PwtBox grid, PwtBox[] items, int n, int[] start, int[] span, int[] rowOf)
	{
		var column = 0;
		var row = 0;
		for (var i = 0; i < items.Length; i++)
		{
			var wanted = items[i].GridColumnSpan;
			var s = wanted <= 0 || wanted > n ? n : wanted;
			if (column + s > n)
			{
				row++;
				column = 0;
			}

			start[i] = column;
			span[i] = s;
			rowOf[i] = row;
			column += s;
		}

		return items.Length == 0 ? 0 : row + 1;
	}

	/// <summary>The widths of the columns in a content box <paramref name="available"/> wide.</summary>
	private static double[] Columns(PwtBox grid, PwtBox[] items, int[] start, int[] span, int n, double available, IPwtContent content)
	{
		var sizes = Bases(grid, items, start, span, n, available, true, content);
		var used = grid.ColumnGap * (n - 1);
		for (var t = 0; t < n; t++)
		{
			used += sizes[t];
		}

		if (used >= available)
		{
			return sizes;
		}

		// Section 12.7.1: a flexible track whose base is over its share is sized as if it were fixed, and the others share again.
		var inflexible = new bool[n];
		var fraction = 0.0;
		var changed = true;
		while (changed)
		{
			var space = available - (grid.ColumnGap * (n - 1));
			var factors = 0.0;
			for (var t = 0; t < n; t++)
			{
				if (IsFlexible(grid, t) && !inflexible[t])
				{
					factors += Factor(grid, t);
				}
				else
				{
					space -= sizes[t];
				}
			}

			fraction = factors > 0 ? space / Math.Max(1, factors) : 0;
			changed = false;
			for (var t = 0; t < n; t++)
			{
				if (IsFlexible(grid, t) && !inflexible[t] && sizes[t] > fraction * Factor(grid, t))
				{
					inflexible[t] = true;
					changed = true;
				}
			}
		}

		for (var t = 0; t < n; t++)
		{
			if (IsFlexible(grid, t) && !inflexible[t])
			{
				sizes[t] = Math.Max(sizes[t], fraction * Factor(grid, t));
			}
		}

		return sizes;
	}

	/// <summary>
	/// The base size of each column: a fixed track's width, and a flexible track's minimum from its items. A percentage
	/// is of <paramref name="available"/> when <paramref name="definite"/>, and 0 otherwise.
	/// </summary>
	private static double[] Bases(PwtBox grid, PwtBox[] items, int[] start, int[] span, int n, double available, bool definite, IPwtContent content)
	{
		var sizes = new double[n];
		for (var t = 0; t < grid.GridColumnUnits.Length; t++)
		{
			var unit = grid.GridColumnUnits[t];
			if (unit == PwtUnit.Px)
			{
				sizes[t] = grid.GridColumnValues[t];
			}
			else if (unit == PwtUnit.Percent && definite)
			{
				sizes[t] = grid.GridColumnValues[t] * available / 100;
			}
		}

		for (var i = 0; i < items.Length; i++)
		{
			if (span[i] == 1 && IsFlexible(grid, start[i]))
			{
				sizes[start[i]] = Math.Max(sizes[start[i]], MinContribution(items[i], false, content));
			}
		}

		for (var length = 2; length <= n; length++)
		{
			for (var i = 0; i < items.Length; i++)
			{
				if (span[i] != length)
				{
					continue;
				}

				var lacking = MinContribution(items[i], true, content) - (grid.ColumnGap * (length - 1));
				var factors = 0.0;
				var flexible = 0;
				for (var t = start[i]; t < start[i] + length; t++)
				{
					lacking -= sizes[t];
					if (IsFlexible(grid, t))
					{
						factors += Factor(grid, t);
						flexible++;
					}
				}

				for (var t = start[i]; t < start[i] + length && lacking > 0 && flexible > 0; t++)
				{
					if (IsFlexible(grid, t))
					{
						sizes[t] += factors > 0 ? lacking * Factor(grid, t) / factors : lacking / flexible;
					}
				}
			}
		}

		return sizes;
	}

	/// <summary>
	/// An item's minimum contribution, section 6.6 and 11.5: its width when it has one in pixels, else its
	/// <c>min-width</c>, else its content's min-content width, which is 0 for an item that clips or that spans a
	/// flexible track among others. The margins are added.
	/// </summary>
	private static double MinContribution(PwtBox item, bool spansFlexible, IPwtContent content)
	{
		double size;
		if (item.WidthUnit == PwtUnit.Px)
		{
			size = item.WidthValue;
		}
		else if (item.MinWidthUnit == PwtUnit.Px)
		{
			size = item.MinWidthValue;
		}
		else if (item.Clips || spansFlexible)
		{
			size = 0;
		}
		else
		{
			size = PwtIntrinsic.MinWidth(item, content);
		}

		return ClampWidth(item, size, 0) + item.MarginLeft + item.MarginRight;
	}

	private static double MaxContribution(PwtBox item, IPwtContent content)
	{
		var size = item.WidthUnit == PwtUnit.Px ? item.WidthValue : PwtIntrinsic.MaxWidth(item, content);
		return ClampWidth(item, size, 0) + item.MarginLeft + item.MarginRight;
	}

	/// <summary>The width of an item in a grid area <paramref name="area"/> wide: its own, or the area's less its margins, or with an auto margin its content's.</summary>
	private static double ItemWidth(PwtBox item, double area, IPwtContent content)
	{
		var available = Math.Max(0, area - item.MarginLeft - item.MarginRight);
		double width;
		if (item.WidthUnit == PwtUnit.Px)
		{
			width = item.WidthValue;
		}
		else if (item.WidthUnit == PwtUnit.Percent)
		{
			width = item.WidthValue * area / 100;
		}
		else if (item.MarginLeftAuto || item.MarginRightAuto)
		{
			width = Math.Min(PwtIntrinsic.MaxWidth(item, content), Math.Max(PwtIntrinsic.MinWidth(item, content), available));
		}
		else
		{
			width = available;
		}

		return ClampWidth(item, width, area);
	}

	private static double Area(double[] x, int start, int span, double gap) => x[start + span] - x[start] - gap;

	/// <summary>Where an item stands in the space it leaves: its auto margins share the space, or else its alignment places it.</summary>
	private static double Offset(double spare, bool startAuto, bool endAuto, PwtAlign align)
	{
		if (startAuto || endAuto)
		{
			if (spare <= 0)
			{
				return 0;
			}

			return startAuto && endAuto ? spare / 2 : startAuto ? spare : 0;
		}

		return align == PwtAlign.Center ? spare / 2 : align == PwtAlign.End ? spare : 0;
	}

	private static double ClampWidth(PwtBox item, double width, double area)
	{
		if (item.MaxWidthUnit == PwtUnit.Px || (item.MaxWidthUnit == PwtUnit.Percent && area > 0))
		{
			width = Math.Min(width, item.MaxWidthUnit == PwtUnit.Px ? item.MaxWidthValue : item.MaxWidthValue * area / 100);
		}

		if (item.MinWidthUnit == PwtUnit.Px || (item.MinWidthUnit == PwtUnit.Percent && area > 0))
		{
			width = Math.Max(width, item.MinWidthUnit == PwtUnit.Px ? item.MinWidthValue : item.MinWidthValue * area / 100);
		}

		return Math.Max(width, item.FrameWidth);
	}

	private static double ClampHeight(PwtBox item, double height)
	{
		if (item.MaxHeightUnit == PwtUnit.Px)
		{
			height = Math.Min(height, item.MaxHeightValue);
		}

		if (item.MinHeightUnit == PwtUnit.Px)
		{
			height = Math.Max(height, item.MinHeightValue);
		}

		return Math.Max(height, item.FrameHeight);
	}
}
