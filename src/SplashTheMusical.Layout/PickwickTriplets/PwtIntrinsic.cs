namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// The min-content and max-content widths of a box, as CSS Sizing 3 names them: the widths its border box takes when
/// its content wraps at every chance and at none. A percentage counts as <c>auto</c> here, as CSS has it for a
/// container whose width is being found.
/// </summary>
internal static class PwtIntrinsic
{
	public static double MinWidth(PwtBox box, IPwtContent content)
	{
		if (!box.HasMinContent)
		{
			box.MinContent = Measure(box, content, false);
			box.HasMinContent = true;
		}

		return box.MinContent;
	}

	public static double MaxWidth(PwtBox box, IPwtContent content)
	{
		if (!box.HasMaxContent)
		{
			box.MaxContent = Measure(box, content, true);
			box.HasMaxContent = true;
		}

		return box.MaxContent;
	}

	private static double Measure(PwtBox box, IPwtContent content, bool max)
	{
		if (box.Table)
		{
			return PwtTable.Intrinsic(box, content, max);
		}

		var inner = 0.0;
		if (box.Content >= 0)
		{
			inner = max ? content.MaxWidth(box.Content) : content.MinWidth(box.Content);
		}

		// The items of a row stand side by side, unless the row wraps and is as narrow as it gets.
		var sums = box.Row && (max || !box.Wrap);
		var count = 0;
		for (var i = 0; i < box.Children.Length; i++)
		{
			var child = box.Children[i];
			if (!child.InFlow)
			{
				continue;
			}

			var width = Contribution(child, content, max);
			inner = sums ? inner + width : Math.Max(inner, width);
			count++;
		}

		if (sums && count > 1)
		{
			inner += box.ColumnGap * (count - 1);
		}

		return inner + box.FrameWidth;
	}

	/// <summary>What an item adds to its container's width: its own width in pixels or else its content's, held between its least and greatest width, with its margins.</summary>
	private static double Contribution(PwtBox item, IPwtContent content, bool max)
	{
		var size = item.WidthUnit == PwtUnit.Px ? item.WidthValue : max ? MaxWidth(item, content) : MinWidth(item, content);
		if (item.MaxWidthUnit == PwtUnit.Px && size > item.MaxWidthValue)
		{
			size = item.MaxWidthValue;
		}

		if (item.MinWidthUnit == PwtUnit.Px && size < item.MinWidthValue)
		{
			size = item.MinWidthValue;
		}

		return size + item.MarginLeft + item.MarginRight;
	}
}
