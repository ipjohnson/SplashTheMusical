namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// The positioned boxes of a tree, after its flex layout: a relative box gets the shift of its offsets, and an
/// absolute box gets its size and place from its containing block, as CSS Positioned Layout 3 has them. An absolute
/// box takes no part in the flex layout, so it changes the place of no other box.
/// </summary>
/// <remarks>
/// The containing block of an absolute box is the padding box of the nearest box above it that is not static, or the
/// root's. Without an offset on an axis, the box stands where it would as its parent's only item, which is where
/// <c>justify-content</c> and <c>align-items</c> put it.
/// </remarks>
internal static class PwtPositioned
{
	public static void Run(PwtBox root, IPwtContent content) => Visit(root, 0, 0, root, 0, 0, content);

	/// <summary>
	/// Places the positioned boxes under <paramref name="box"/>, whose border box is at <paramref name="x"/> and
	/// <paramref name="y"/> from the root's corner. <paramref name="block"/> is the box whose padding box holds the
	/// absolute ones, at <paramref name="blockX"/> and <paramref name="blockY"/>.
	/// </summary>
	private static void Visit(PwtBox box, double x, double y, PwtBox block, double blockX, double blockY, IPwtContent content)
	{
		var innerWidth = Math.Max(0, box.BoxWidth - box.FrameWidth);
		var innerHeight = Math.Max(0, box.BoxHeight - box.FrameHeight);
		for (var i = 0; i < box.Children.Length; i++)
		{
			var child = box.Children[i];
			if (child.Hidden)
			{
				continue;
			}

			child.ShiftX = 0;
			child.ShiftY = 0;
			if (child.Position == PwtPosition.Absolute)
			{
				PlaceAbsolute(child, box, x, y, block, blockX, blockY, content);
			}
			else if (child.Position == PwtPosition.Relative)
			{
				// left wins over right and top over bottom, and a percentage is of the parent's content box.
				if (child.LeftUnit != PwtUnit.Auto)
				{
					child.ShiftX = Length(child.LeftUnit, child.LeftValue, innerWidth);
				}
				else if (child.RightUnit != PwtUnit.Auto)
				{
					child.ShiftX = -Length(child.RightUnit, child.RightValue, innerWidth);
				}

				if (child.TopUnit != PwtUnit.Auto)
				{
					child.ShiftY = Length(child.TopUnit, child.TopValue, innerHeight);
				}
				else if (child.BottomUnit != PwtUnit.Auto)
				{
					child.ShiftY = -Length(child.BottomUnit, child.BottomValue, innerHeight);
				}
			}

			var childX = x + child.X + child.ShiftX;
			var childY = y + child.Y + child.ShiftY;
			if (child.Position == PwtPosition.Static)
			{
				Visit(child, childX, childY, block, blockX, blockY, content);
			}
			else
			{
				Visit(child, childX, childY, child, childX, childY, content);
			}
		}
	}

	private static void PlaceAbsolute(PwtBox child, PwtBox parent, double parentX, double parentY, PwtBox block, double blockX, double blockY, IPwtContent content)
	{
		var blockLeft = blockX + block.BorderLeft;
		var blockTop = blockY + block.BorderTop;
		var blockWidth = Math.Max(0, block.BoxWidth - block.BorderLeft - block.BorderRight);
		var blockHeight = Math.Max(0, block.BoxHeight - block.BorderTop - block.BorderBottom);
		var hasLeft = child.LeftUnit != PwtUnit.Auto;
		var hasRight = child.RightUnit != PwtUnit.Auto;
		var hasTop = child.TopUnit != PwtUnit.Auto;
		var hasBottom = child.BottomUnit != PwtUnit.Auto;
		var left = Length(child.LeftUnit, child.LeftValue, blockWidth);
		var right = Length(child.RightUnit, child.RightValue, blockWidth);
		var top = Length(child.TopUnit, child.TopValue, blockHeight);
		var bottom = Length(child.BottomUnit, child.BottomValue, blockHeight);
		var marginsX = child.MarginLeft + child.MarginRight;
		var marginsY = child.MarginTop + child.MarginBottom;

		double width;
		if (child.WidthUnit != PwtUnit.Auto)
		{
			width = Length(child.WidthUnit, child.WidthValue, blockWidth);
		}
		else if (hasLeft && hasRight)
		{
			width = blockWidth - left - right - marginsX;
		}
		else
		{
			var available = Math.Max(0, blockWidth - left - right - marginsX);
			width = Math.Min(PwtIntrinsic.MaxWidth(child, content), Math.Max(PwtIntrinsic.MinWidth(child, content), available));
		}

		width = Clamp(width, child.MinWidthUnit, child.MinWidthValue, child.MaxWidthUnit, child.MaxWidthValue, blockWidth, child.FrameWidth);

		double height;
		if (child.HeightUnit != PwtUnit.Auto)
		{
			height = Length(child.HeightUnit, child.HeightValue, blockHeight);
		}
		else if (hasTop && hasBottom)
		{
			height = blockHeight - top - bottom - marginsY;
		}
		else
		{
			PwtFlex.Place(child, width, 0, false, content);
			height = child.BoxHeight;
		}

		height = Clamp(height, child.MinHeightUnit, child.MinHeightValue, child.MaxHeightUnit, child.MaxHeightValue, blockHeight, child.FrameHeight);
		PwtFlex.Place(child, width, height, true, content);

		// Where the box stands without an offset: as the only item of its parent's content box.
		var innerWidth = Math.Max(0, parent.BoxWidth - parent.FrameWidth);
		var innerHeight = Math.Max(0, parent.BoxHeight - parent.FrameHeight);
		var align = child.AlignSelf == PwtAlign.Auto ? parent.AlignItems : child.AlignSelf;
		var along = parent.Justify == PwtJustify.Center || parent.Justify == PwtJustify.SpaceAround || parent.Justify == PwtJustify.SpaceEvenly
			? 0.5
			: parent.Justify == PwtJustify.End ? 1 : 0;
		var across = align == PwtAlign.Center ? 0.5 : align == PwtAlign.End ? 1 : 0;
		var spareX = innerWidth - width - marginsX;
		var spareY = innerHeight - height - marginsY;

		double absoluteX;
		if (hasLeft)
		{
			absoluteX = blockLeft + left + child.MarginLeft;
		}
		else if (hasRight)
		{
			absoluteX = blockLeft + blockWidth - right - child.MarginRight - width;
		}
		else
		{
			absoluteX = parentX + parent.BorderLeft + parent.PaddingLeft + child.MarginLeft + (spareX * (parent.Row ? along : across));
		}

		double absoluteY;
		if (hasTop)
		{
			absoluteY = blockTop + top + child.MarginTop;
		}
		else if (hasBottom)
		{
			absoluteY = blockTop + blockHeight - bottom - child.MarginBottom - height;
		}
		else
		{
			absoluteY = parentY + parent.BorderTop + parent.PaddingTop + child.MarginTop + (spareY * (parent.Row ? across : along));
		}

		child.X = absoluteX - parentX;
		child.Y = absoluteY - parentY;
	}

	private static double Clamp(double size, PwtUnit leastUnit, double leastValue, PwtUnit greatestUnit, double greatestValue, double whole, double frame)
	{
		if (greatestUnit != PwtUnit.Auto)
		{
			size = Math.Min(size, Length(greatestUnit, greatestValue, whole));
		}

		return Math.Max(Math.Max(size, Length(leastUnit, leastValue, whole)), frame);
	}

	/// <summary>A length in pixels, with a percentage of <paramref name="whole"/> and <c>auto</c> as 0.</summary>
	private static double Length(PwtUnit unit, double value, double whole)
	{
		if (unit == PwtUnit.Px)
		{
			return value;
		}

		return unit == PwtUnit.Percent ? value * whole / 100 : 0;
	}
}
