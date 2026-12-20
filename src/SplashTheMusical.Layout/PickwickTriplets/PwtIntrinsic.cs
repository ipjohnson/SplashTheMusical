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

	/// <summary>
	/// The width of what the box holds, and at least its legend's with its frame, or its caption's min-content width,
	/// which is outside its frame.
	/// </summary>
	private static double Measure(PwtBox box, IPwtContent content, bool max)
	{
		var width = box.Table ? PwtTable.Intrinsic(box, content, max) : box.Grid ? PwtGrid.Intrinsic(box, content, max) : MeasureFlex(box, content, max);
		if (box.Head() is not { } head)
		{
			return width;
		}

		return head.Caption
			? Math.Max(width, Contribution(head, content, false))
			: Math.Max(width, Contribution(head, content, max) + box.FrameWidth);
	}

	private static double MeasureFlex(PwtBox box, IPwtContent content, bool max)
	{

		var inner = 0.0;
		if (box.Content >= 0)
		{
			inner = max ? content.MaxWidth(box.Content) : content.MinWidth(box.Content);
		}

		// The items of a row stand side by side, unless the row wraps and is as narrow as it gets.
		var sums = box.Row && (max || !box.Wrap);
		var lines = box.InlineLines && !box.Row;
		var count = 0;
		var line = 0.0;
		for (var i = 0; i < box.Children.Length; i++)
		{
			var child = box.Children[i];
			if (!child.InFlow)
			{
				continue;
			}

			var width = Contribution(child, content, max);
			if (lines && child.Inline)
			{
				// A run of inline items is a line that wraps, as wide as all of them at its widest.
				line = max ? line + width : Math.Max(line, width);
				inner = Math.Max(inner, line);
				continue;
			}

			line = 0;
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
