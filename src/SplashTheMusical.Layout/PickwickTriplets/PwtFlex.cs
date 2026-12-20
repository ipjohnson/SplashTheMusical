namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// The flex layout algorithm of CSS Flexible Box Layout 1, section 9, for a box whose width is known. A box's width
/// always comes from above, from the canvas down, and its height from what it holds unless a rule gives it.
/// </summary>
/// <remarks>
/// Of <c>align-content</c> it does the default alone, which shares a wrapped container's spare cross size between its
/// lines. Auto margins take a line's free space before <c>justify-content</c>, and across a line an item with one is
/// not stretched, as sections 8.1 and 9.6 have them. It does not do baselines, <c>order</c> or a reversed direction,
/// which the mockup's subset leaves out. A column with <see cref="PwtBox.InlineLines"/> puts each run of inline items
/// in an anonymous row that wraps, as an HTML block puts inline boxes in lines.
/// </remarks>
internal static class PwtFlex
{
	/// <summary>A greatest size that holds nothing back.</summary>
	private const double Unbounded = double.MaxValue;

	/// <summary>How far past its container a line's items may add up before the next one wraps, for the sums of doubles.</summary>
	private const double WrapSlack = 0.001;

	/// <summary>
	/// Places what <paramref name="box"/> holds, in a border box <paramref name="width"/> wide. With
	/// <paramref name="definite"/> the box is <paramref name="height"/> tall, and without it the box is as tall as its
	/// content, which <see cref="PwtBox.BoxHeight"/> then gives.
	/// </summary>
	public static void Place(PwtBox box, double width, double height, bool definite, IPwtContent content)
	{
		if (box.Placed && box.PlacedWidth == width && (definite ? box.BoxHeight == height : !box.PlacedDefinite))
		{
			return;
		}

		box.Placed = true;
		box.PlacedWidth = width;
		box.PlacedDefinite = definite;
		box.BoxWidth = width;
		if (box.Table)
		{
			PwtTable.Place(box, width, height, definite, content);
			return;
		}

		if (box.Head() is { } legend)
		{
			PlaceLegend(box, legend, width, content);
		}
		else
		{
			box.TopSpace = 0;
		}

		if (box.Grid)
		{
			PwtGrid.Place(box, width, height, definite, content);
			return;
		}

		var innerWidth = Math.Max(0, width - box.FrameWidth);
		var innerHeight = definite ? Math.Max(0, height - box.FrameHeight) : 0;

		var count = 0;
		for (var i = 0; i < box.Children.Length; i++)
		{
			if (box.Children[i].InFlow)
			{
				count++;
			}
		}

		if (count == 0)
		{
			var contentHeight = box.Content >= 0 ? content.Height(box.Content, innerWidth) : 0;
			box.BoxHeight = definite ? height : contentHeight + box.FrameHeight;
			return;
		}

		var items = new PwtBox[count];
		count = 0;
		for (var i = 0; i < box.Children.Length; i++)
		{
			if (box.Children[i].InFlow)
			{
				items[count++] = box.Children[i];
			}
		}

		if (box.InlineLines && !box.Row)
		{
			items = Lines(items);
			count = items.Length;
		}

		var row = box.Row;
		var mainDefinite = row || definite;
		var crossDefinite = !row || definite;
		var innerMain = row ? innerWidth : innerHeight;
		var innerCross = row ? innerHeight : innerWidth;
		var mainGap = row ? box.ColumnGap : box.RowGap;
		var crossGap = row ? box.RowGap : box.ColumnGap;
		var wraps = box.Wrap && mainDefinite;

		var baseSize = new double[count];
		var least = new double[count];
		var greatest = new double[count];
		var target = new double[count];
		var cross = new double[count];
		var autoCross = new bool[count];
		var frozen = new bool[count];
		var lineOf = new int[count];

		for (var i = 0; i < count; i++)
		{
			var item = items[i];
			if (row)
			{
				baseSize[i] = RowBase(item, innerWidth, content);
				least[i] = RowLeast(item, innerWidth, content);
				greatest[i] = Length(item.MaxWidthUnit, item.MaxWidthValue, innerWidth, true, Unbounded);
			}
			else
			{
				autoCross[i] = item.WidthUnit == PwtUnit.Auto;
				var itemWidth = item.WidthValue;
				if (item.WidthUnit == PwtUnit.Percent)
				{
					itemWidth = item.WidthValue * innerWidth / 100;
				}
				else if (autoCross[i])
				{
					var available = Math.Max(0, innerWidth - item.MarginLeft - item.MarginRight);
					itemWidth = !wraps && Align(box, item) == PwtAlign.Stretch && !CrossAuto(item, row)
						? available
						: Math.Min(PwtIntrinsic.MaxWidth(item, content), Math.Max(PwtIntrinsic.MinWidth(item, content), available));
				}

				cross[i] = ClampWidth(item, itemWidth, innerWidth);
				baseSize[i] = ColumnBase(item, cross[i], innerHeight, definite, content);
				least[i] = ColumnLeast(item, cross[i], innerHeight, definite, content);
				greatest[i] = Length(item.MaxHeightUnit, item.MaxHeightValue, innerHeight, definite, Unbounded);
			}

			// A size is a border box's, and its content box is never below 0, so a basis of 0 is the item's padding and border.
			var frame = row ? item.FrameWidth : item.FrameHeight;
			baseSize[i] = Math.Max(baseSize[i], frame);
			least[i] = Math.Max(least[i], frame);
			target[i] = Clamp(baseSize[i], least[i], greatest[i]);
		}

		// Section 9.3: collect the items into lines.
		var lines = 1;
		if (wraps)
		{
			var used = 0.0;
			var inLine = 0;
			for (var i = 0; i < count; i++)
			{
				var outer = target[i] + MainMargins(items[i], row);
				if (inLine > 0 && used + mainGap + outer > innerMain + WrapSlack)
				{
					lines++;
					used = 0;
					inLine = 0;
				}

				used += (inLine > 0 ? mainGap : 0) + outer;
				inLine++;
				lineOf[i] = lines - 1;
			}
		}

		// Section 9.7: resolve the flexible lengths of each line.
		if (mainDefinite)
		{
			var start = 0;
			while (start < count)
			{
				var end = start;
				while (end < count && lineOf[end] == lineOf[start])
				{
					end++;
				}

				Flex(items, start, end, row, innerMain, mainGap, baseSize, least, greatest, target, frozen);
				start = end;
			}
		}

		// Section 9.4: the cross size of each item, then of each line.
		if (row)
		{
			for (var i = 0; i < count; i++)
			{
				var item = items[i];
				autoCross[i] = item.HeightUnit == PwtUnit.Auto || (item.HeightUnit == PwtUnit.Percent && !definite);
				if (autoCross[i])
				{
					Place(item, target[i], 0, false, content);
					cross[i] = item.BoxHeight;
				}
				else
				{
					cross[i] = Length(item.HeightUnit, item.HeightValue, innerHeight, definite, 0);
				}

				cross[i] = ClampHeight(item, cross[i], innerHeight, definite);
			}
		}

		var lineCross = new double[lines];
		var linesCross = 0.0;
		for (var i = 0; i < count; i++)
		{
			lineCross[lineOf[i]] = Math.Max(lineCross[lineOf[i]], cross[i] + CrossMargins(items[i], row));
		}

		if (lines == 1 && crossDefinite)
		{
			lineCross[0] = innerCross;
		}

		for (var l = 0; l < lines; l++)
		{
			linesCross += lineCross[l];
		}

		linesCross += crossGap * (lines - 1);
		if (lines > 1 && crossDefinite && innerCross > linesCross)
		{
			var share = (innerCross - linesCross) / lines;
			for (var l = 0; l < lines; l++)
			{
				lineCross[l] += share;
			}
		}

		for (var i = 0; i < count; i++)
		{
			var item = items[i];
			if (autoCross[i] && Align(box, item) == PwtAlign.Stretch && !CrossAuto(item, row))
			{
				var stretched = Math.Max(0, lineCross[lineOf[i]] - CrossMargins(item, row));
				cross[i] = row ? ClampHeight(item, stretched, innerHeight, definite) : ClampWidth(item, stretched, innerWidth);
			}
		}

		if (!definite)
		{
			if (row)
			{
				innerHeight = linesCross;
			}
			else
			{
				innerHeight = mainGap * (count - 1);
				for (var i = 0; i < count; i++)
				{
					innerHeight += target[i] + MainMargins(items[i], row);
				}

				innerMain = innerHeight;
			}

			box.BoxHeight = innerHeight + box.FrameHeight;
		}
		else
		{
			box.BoxHeight = height;
		}

		// Sections 9.5 and 9.6: place each item along its line and across it.
		var left = box.BorderLeft + box.PaddingLeft;
		var top = box.ContentTop;
		var lineStart = 0.0;
		var first = 0;
		while (first < count)
		{
			var last = first;
			var used = 0.0;
			while (last < count && lineOf[last] == lineOf[first])
			{
				used += target[last] + MainMargins(items[last], row);
				last++;
			}

			var n = last - first;
			used += mainGap * (n - 1);
			var free = innerMain - used;
			var offset = 0.0;
			var between = 0.0;
			var autos = 0;
			for (var i = first; i < last; i++)
			{
				autos += (MainStartAuto(items[i], row) ? 1 : 0) + (MainEndAuto(items[i], row) ? 1 : 0);
			}

			// Section 9.5: the auto margins take the free space, so justify-content has none.
			var perAuto = autos > 0 && free > 0 ? free / autos : 0;
			if (autos > 0)
			{
				offset = 0;
			}
			else if (box.Justify == PwtJustify.Center)
			{
				offset = free / 2;
			}
			else if (box.Justify == PwtJustify.End)
			{
				offset = free;
			}
			else if (box.Justify == PwtJustify.SpaceBetween)
			{
				between = free > 0 && n > 1 ? free / (n - 1) : 0;
			}
			else if (box.Justify == PwtJustify.SpaceAround)
			{
				between = free > 0 ? free / n : 0;
				offset = free > 0 ? between / 2 : free / 2;
			}
			else if (box.Justify == PwtJustify.SpaceEvenly)
			{
				between = free > 0 ? free / (n + 1) : 0;
				offset = free > 0 ? between : free / 2;
			}

			var line = lineCross[lineOf[first]];
			var position = offset;
			for (var i = first; i < last; i++)
			{
				var item = items[i];
				var align = Align(box, item);
				var spare = line - cross[i] - CrossMargins(item, row);
				var across = lineStart + (align == PwtAlign.Center ? spare / 2 : align == PwtAlign.End ? spare : 0);
				var crossStart = row ? item.MarginTopAuto : item.MarginLeftAuto;
				var crossEnd = row ? item.MarginBottomAuto : item.MarginRightAuto;
				if (crossStart || crossEnd)
				{
					across = lineStart + (spare <= 0 ? 0 : crossStart && crossEnd ? spare / 2 : crossStart ? spare : 0);
				}

				position += MainStartAuto(item, row) ? perAuto : 0;
				if (row)
				{
					item.X = left + position + item.MarginLeft;
					item.Y = top + across + item.MarginTop;
					Place(item, target[i], cross[i], true, content);
				}
				else
				{
					item.X = left + across + item.MarginLeft;
					item.Y = top + position + item.MarginTop;
					Place(item, cross[i], target[i], true, content);
				}

				position += target[i] + MainMargins(item, row) + mainGap + between + (MainEndAuto(item, row) ? perAuto : 0);
			}

			lineStart += line + crossGap;
			first = last;
		}

		// The items of an anonymous line were placed in it, and their place is from the box.
		for (var i = 0; i < count; i++)
		{
			if (items[i].Anonymous)
			{
				var line = items[i];
				for (var j = 0; j < line.Children.Length; j++)
				{
					line.Children[j].X += line.X;
					line.Children[j].Y += line.Y;
				}
			}
		}
	}

	/// <summary>
	/// Places the legend of <paramref name="box"/>, whose border box is <paramref name="width"/> wide, on its top border
	/// as <see cref="PwtBox.Legend"/> says, and gives the box the <see cref="PwtBox.TopSpace"/> the legend takes.
	/// </summary>
	private static void PlaceLegend(PwtBox box, PwtBox legend, double width, IPwtContent content)
	{
		var innerWidth = Math.Max(0, width - box.FrameWidth);
		var legendWidth = legend.WidthUnit == PwtUnit.Auto
			? Math.Min(PwtIntrinsic.MaxWidth(legend, content), Math.Max(PwtIntrinsic.MinWidth(legend, content), innerWidth - legend.MarginLeft - legend.MarginRight))
			: Length(legend.WidthUnit, legend.WidthValue, innerWidth, true, 0);
		PlaceHead(legend, ClampWidth(legend, legendWidth, innerWidth), content);
		var legendHeight = legend.BoxHeight;
		legend.X = box.BorderLeft + box.PaddingLeft + legend.MarginLeft;
		legend.Y = legendHeight < box.BorderTop ? (box.BorderTop - legendHeight) / 2 : 0;
		box.TopSpace = Math.Max(0, legendHeight + legend.MarginBottom - box.BorderTop);
	}

	/// <summary>
	/// Places a caption or a legend <paramref name="width"/> wide, as tall as its height in pixels or else its content,
	/// held between its least and greatest height.
	/// </summary>
	internal static void PlaceHead(PwtBox head, double width, IPwtContent content)
	{
		Place(head, width, 0, false, content);
		var height = ClampHeight(head, head.HeightUnit == PwtUnit.Px ? head.HeightValue : head.BoxHeight, 0, false);
		if (height != head.BoxHeight)
		{
			Place(head, width, height, true, content);
		}
	}

	/// <summary>
	/// The items of a column with each run of inline items in an anonymous row that wraps. The row is stretched across
	/// the column, and its items stand at its start.
	/// </summary>
	private static PwtBox[] Lines(PwtBox[] items)
	{
		var lines = new List<PwtBox>();
		var i = 0;
		while (i < items.Length)
		{
			if (!items[i].Inline)
			{
				lines.Add(items[i]);
				i++;
				continue;
			}

			var end = i;
			while (end < items.Length && items[end].Inline)
			{
				end++;
			}

			var run = new PwtBox[end - i];
			Array.Copy(items, i, run, 0, run.Length);
			lines.Add(new PwtBox { Anonymous = true, Row = true, Wrap = true, AlignItems = PwtAlign.Start, AlignSelf = PwtAlign.Stretch, Children = run });
			i = end;
		}

		return lines.ToArray();
	}

	/// <summary>Whether an item has an auto margin across its line, which keeps it from being stretched.</summary>
	private static bool CrossAuto(PwtBox item, bool row) =>
		row ? item.MarginTopAuto || item.MarginBottomAuto : item.MarginLeftAuto || item.MarginRightAuto;

	private static bool MainStartAuto(PwtBox item, bool row) => row ? item.MarginLeftAuto : item.MarginTopAuto;

	private static bool MainEndAuto(PwtBox item, bool row) => row ? item.MarginRightAuto : item.MarginBottomAuto;

	/// <summary>
	/// Section 9.7 for the items from <paramref name="start"/> to <paramref name="end"/>, one line: each grows or
	/// shrinks from its base size by its factor, and an item that meets its least or greatest size is frozen there
	/// while the others share again.
	/// </summary>
	private static void Flex(
		PwtBox[] items,
		int start,
		int end,
		bool row,
		double innerMain,
		double mainGap,
		double[] baseSize,
		double[] least,
		double[] greatest,
		double[] target,
		bool[] frozen)
	{
		var gaps = mainGap * (end - start - 1);
		var hypothetical = gaps;
		for (var i = start; i < end; i++)
		{
			hypothetical += target[i] + MainMargins(items[i], row);
		}

		var grows = hypothetical < innerMain;
		var unfrozen = 0;
		for (var i = start; i < end; i++)
		{
			var factor = grows ? items[i].Grow : items[i].Shrink;
			frozen[i] = factor == 0 || (grows ? baseSize[i] > target[i] : baseSize[i] < target[i]);
			if (!frozen[i])
			{
				unfrozen++;
			}
		}

		var initialFree = Free(items, start, end, row, innerMain, gaps, baseSize, target, frozen);
		while (unfrozen > 0)
		{
			var remaining = Free(items, start, end, row, innerMain, gaps, baseSize, target, frozen);
			var factors = 0.0;
			var scaled = 0.0;
			for (var i = start; i < end; i++)
			{
				if (!frozen[i])
				{
					factors += grows ? items[i].Grow : items[i].Shrink;
					scaled += items[i].Shrink * InnerBase(items[i], row, baseSize[i]);
				}
			}

			if (factors < 1 && Math.Abs(initialFree * factors) < Math.Abs(remaining))
			{
				remaining = initialFree * factors;
			}

			var violation = 0.0;
			for (var i = start; i < end; i++)
			{
				if (frozen[i])
				{
					continue;
				}

				var size = baseSize[i];
				if (grows)
				{
					size += remaining * items[i].Grow / factors;
				}
				else if (scaled > 0)
				{
					size += remaining * items[i].Shrink * InnerBase(items[i], row, baseSize[i]) / scaled;
				}

				target[i] = size;
				violation += Clamp(size, least[i], greatest[i]) - size;
			}

			for (var i = start; i < end; i++)
			{
				if (frozen[i])
				{
					continue;
				}

				var clamped = Clamp(target[i], least[i], greatest[i]);
				if (violation == 0 || (violation > 0 ? clamped > target[i] : clamped < target[i]))
				{
					frozen[i] = true;
					unfrozen--;
				}

				target[i] = clamped;
			}
		}
	}

	/// <summary>The space of a line that its gaps, its margins, its frozen items' sizes and the others' base sizes leave.</summary>
	private static double Free(PwtBox[] items, int start, int end, bool row, double innerMain, double gaps, double[] baseSize, double[] target, bool[] frozen)
	{
		var free = innerMain - gaps;
		for (var i = start; i < end; i++)
		{
			free -= (frozen[i] ? target[i] : baseSize[i]) + MainMargins(items[i], row);
		}

		return free;
	}

	/// <summary>The base size without the item's padding and border, which a shrink is in proportion to.</summary>
	private static double InnerBase(PwtBox item, bool row, double baseSize) =>
		Math.Max(0, baseSize - (row ? item.FrameWidth : item.FrameHeight));

	private static double RowBase(PwtBox item, double innerWidth, IPwtContent content)
	{
		if (item.BasisUnit != PwtUnit.Auto)
		{
			return Length(item.BasisUnit, item.BasisValue, innerWidth, true, 0);
		}

		return item.WidthUnit != PwtUnit.Auto
			? Length(item.WidthUnit, item.WidthValue, innerWidth, true, 0)
			: PwtIntrinsic.MaxWidth(item, content);
	}

	/// <summary>The least width of a row's item: its <c>min-width</c>, or the automatic minimum of section 4.5.</summary>
	private static double RowLeast(PwtBox item, double innerWidth, IPwtContent content)
	{
		if (item.MinWidthUnit != PwtUnit.Auto)
		{
			return Length(item.MinWidthUnit, item.MinWidthValue, innerWidth, true, 0);
		}

		if (item.Clips)
		{
			return 0;
		}

		var least = PwtIntrinsic.MinWidth(item, content);
		if (item.WidthUnit != PwtUnit.Auto)
		{
			least = Math.Min(least, Length(item.WidthUnit, item.WidthValue, innerWidth, true, 0));
		}

		return Math.Min(least, Length(item.MaxWidthUnit, item.MaxWidthValue, innerWidth, true, Unbounded));
	}

	private static double ColumnBase(PwtBox item, double itemWidth, double innerHeight, bool definite, IPwtContent content)
	{
		if (item.BasisUnit == PwtUnit.Px || (item.BasisUnit == PwtUnit.Percent && definite))
		{
			return Length(item.BasisUnit, item.BasisValue, innerHeight, definite, 0);
		}

		if (item.BasisUnit == PwtUnit.Auto && (item.HeightUnit == PwtUnit.Px || (item.HeightUnit == PwtUnit.Percent && definite)))
		{
			return Length(item.HeightUnit, item.HeightValue, innerHeight, definite, 0);
		}

		Place(item, itemWidth, 0, false, content);
		return item.BoxHeight;
	}

	/// <summary>The least height of a column's item: its <c>min-height</c>, or the automatic minimum of section 4.5.</summary>
	private static double ColumnLeast(PwtBox item, double itemWidth, double innerHeight, bool definite, IPwtContent content)
	{
		if (item.MinHeightUnit != PwtUnit.Auto)
		{
			return Length(item.MinHeightUnit, item.MinHeightValue, innerHeight, definite, 0);
		}

		if (item.Clips)
		{
			return 0;
		}

		Place(item, itemWidth, 0, false, content);
		var least = item.BoxHeight;
		if (item.HeightUnit == PwtUnit.Px || (item.HeightUnit == PwtUnit.Percent && definite))
		{
			least = Math.Min(least, Length(item.HeightUnit, item.HeightValue, innerHeight, definite, 0));
		}

		return Math.Min(least, Length(item.MaxHeightUnit, item.MaxHeightValue, innerHeight, definite, Unbounded));
	}

	private static double ClampWidth(PwtBox item, double width, double innerWidth) =>
		Clamp(
			width,
			Math.Max(Length(item.MinWidthUnit, item.MinWidthValue, innerWidth, true, 0), item.FrameWidth),
			Length(item.MaxWidthUnit, item.MaxWidthValue, innerWidth, true, Unbounded));

	private static double ClampHeight(PwtBox item, double height, double innerHeight, bool definite) =>
		Clamp(
			height,
			Math.Max(Length(item.MinHeightUnit, item.MinHeightValue, innerHeight, definite, 0), item.FrameHeight),
			Length(item.MaxHeightUnit, item.MaxHeightValue, innerHeight, definite, Unbounded));

	/// <summary>
	/// A length in pixels. A percentage is of <paramref name="whole"/>, and <c>auto</c>, or a percentage of a
	/// <paramref name="whole"/> that is not <paramref name="definite"/>, is <paramref name="otherwise"/>.
	/// </summary>
	private static double Length(PwtUnit unit, double value, double whole, bool definite, double otherwise)
	{
		if (unit == PwtUnit.Px)
		{
			return value;
		}

		return unit == PwtUnit.Percent && definite ? value * whole / 100 : otherwise;
	}

	/// <summary>CSS's clamp: the least size wins over the greatest.</summary>
	private static double Clamp(double size, double least, double greatest) => Math.Max(least, Math.Min(size, greatest));

	private static PwtAlign Align(PwtBox box, PwtBox item) => item.AlignSelf == PwtAlign.Auto ? box.AlignItems : item.AlignSelf;

	private static double MainMargins(PwtBox item, bool row) => row ? item.MarginLeft + item.MarginRight : item.MarginTop + item.MarginBottom;

	private static double CrossMargins(PwtBox item, bool row) => row ? item.MarginTop + item.MarginBottom : item.MarginLeft + item.MarginRight;
}
