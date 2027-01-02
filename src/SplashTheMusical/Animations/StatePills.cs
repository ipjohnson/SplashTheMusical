using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Animations;

/// <summary>
/// Where the badges, the meters and the counts of an element stand, clear of the texts that <see cref="StateDrawing"/> is
/// given.
/// </summary>
internal readonly struct StatePills
{
	// How much of a pill that is moved to the side stays over or under the middle of its element.
	private const double Hold = 10;

	// The left of the pills beside the element, and the middle of the others.
	private readonly bool _isBeside;
	private readonly double _badge;
	private readonly double _count;

	/// <param name="cx">The middle of the element's box.</param>
	/// <param name="cy">The middle height of the element's box.</param>
	/// <param name="texts">The boxes that a pill goes past, or <c>null</c>.</param>
	/// <param name="pillWidth">The width of the pill of a text.</param>
	public StatePills(
		IReadOnlyList<StateOverlay> overlays,
		double cx,
		double cy,
		double width,
		double height,
		IReadOnlyList<ShapeBounds>? texts,
		StateStack stack,
		Func<string, double> pillWidth)
	{
		ArgumentNullException.ThrowIfNull(overlays);
		ArgumentNullException.ThrowIfNull(pillWidth);
		(_badge, _count) = (cx, cx);
		var ring = Has(overlays, StateOverlayKind.Ring) ? StateDrawing.RingGap : 0;
		var (badge, count) = (WidthOf(overlays, StateOverlayKind.Badge, pillWidth), WidthOf(overlays, StateOverlayKind.Count, pillWidth));
		var slots = Has(overlays, StateOverlayKind.Meter) ? StateDrawing.SlotHeight + StateDrawing.Gap : 0;
		var above = cy - (height / 2) - StateDrawing.Gap - ring;
		var under = cy + (height / 2) + StateDrawing.Gap + ring;
		if (stack == StateStack.Beside)
		{
			_isBeside = true;
			var from = cx + (width / 2) + ring;
			Bounds = ShapeBounds.None;
			if (badge > 0)
			{
				_badge = Right(texts ?? [], from + StateDrawing.Gap, cy, badge);
				from = _badge + badge;
				Bounds = Pill(_badge, cy, badge);
			}

			if (count > 0)
			{
				_count = Right(texts ?? [], from + StateDrawing.Gap, cy, count);
				Bounds = Bounds.Union(Pill(_count, cy, count));
			}

			(BadgeY, CountY, SlotTop) = (cy, cy, under);
			return;
		}

		if (stack == StateStack.Clear)
		{
			texts ??= [];
			SlotTop = slots > 0 ? Past(texts, width / 2, cx, under, slots, up: false) : under;
			var next = SlotTop + slots;
			Bounds = ShapeBounds.None;
			if (badge > 0)
			{
				BadgeY = above - (StateDrawing.PillHeight / 2);
				if (Past(texts, badge / 2, cx, above, StateDrawing.PillHeight, up: true) != above)
				{
					(_badge, next) = Near(texts, cx, next, badge);
					BadgeY = next + (StateDrawing.PillHeight / 2);
					next += StateDrawing.PillHeight + StateDrawing.Gap;
				}

				Bounds = Pill(_badge - (badge / 2), BadgeY, badge);
			}

			if (count > 0)
			{
				(_count, next) = Near(texts, cx, next, count);
				CountY = next + (StateDrawing.PillHeight / 2);
				Bounds = Bounds.Union(Pill(_count - (count / 2), CountY, count));
			}

			return;
		}

		var pill = StateDrawing.PillHeight;
		if (texts is not null)
		{
			var below = stack == StateStack.Below ? badge : 0;
			above = Past(texts, badge / 2, cx, above, pill, up: true);
			under = Past(texts, Math.Max(slots > 0 ? width / 2 : 0, Math.Max(count, below) / 2), cx, under, slots + (count > 0 || below == 0 ? pill : 0) + (below > 0 ? pill + StateDrawing.Gap : 0), up: false);
		}

		var first = stack != StateStack.Split ? slots : 0;
		var before = slots + (stack != StateStack.Split && badge > 0 ? pill + StateDrawing.Gap : 0);
		SlotTop = stack == StateStack.Above ? above - StateDrawing.SlotHeight : under;
		BadgeY = stack == StateStack.Below ? under + first + (pill / 2) : above - first - (pill / 2);
		CountY = stack == StateStack.Above ? above - before - (pill / 2) : under + before + (pill / 2);
		Bounds = badge > 0 ? Pill(cx - (badge / 2), BadgeY, badge) : ShapeBounds.None;
		if (count > 0)
		{
			Bounds = Bounds.Union(Pill(cx - (count / 2), CountY, count));
		}
	}

	/// <summary>The middle of a badge of the width.</summary>
	public double BadgeX(double width) => _isBeside ? _badge + (width / 2) : _badge;

	/// <summary>The middle of a count of the width.</summary>
	public double CountX(double width) => _isBeside ? _count + (width / 2) : _count;

	/// <summary>The middle height of a badge.</summary>
	public double BadgeY { get; }

	/// <summary>The middle height of a count.</summary>
	public double CountY { get; }

	/// <summary>The top of the slots of a meter.</summary>
	public double SlotTop { get; }

	/// <summary>The box of the badges and the counts together, or <see cref="ShapeBounds.None"/>.</summary>
	public ShapeBounds Bounds { get; }

	private static bool Has(IReadOnlyList<StateOverlay> overlays, StateOverlayKind kind)
	{
		foreach (var overlay in overlays)
		{
			if (overlay.Kind == kind)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The width of the widest pill of a kind, or 0 for none.</summary>
	private static double WidthOf(IReadOnlyList<StateOverlay> overlays, StateOverlayKind kind, Func<string, double> pillWidth)
	{
		var width = 0.0;
		foreach (var overlay in overlays)
		{
			if (overlay.Kind == kind)
			{
				width = Math.Max(width, pillWidth(overlay.Text));
			}
		}

		return width;
	}

	private static ShapeBounds Pill(double left, double middle, double width) =>
		new(left, middle - (StateDrawing.PillHeight / 2), left + width, middle + (StateDrawing.PillHeight / 2));

	/// <summary>Where a pill beside the element starts, from <paramref name="left"/> to the right past each text in the way.</summary>
	private static double Right(IReadOnlyList<ShapeBounds> texts, double left, double middle, double width)
	{
		for (var i = 0; i < texts.Count; i++)
		{
			var text = texts[i];
			if (text.MinX < left + width && text.MaxX > left && text.MinY < middle + (StateDrawing.PillHeight / 2) && text.MaxY > middle - (StateDrawing.PillHeight / 2))
			{
				left = text.MaxX + StateDrawing.Gap;
				i = -1;
			}
		}

		return left;
	}

	/// <summary>
	/// The middle and the top of a pill under the element that covers no text: as high as it can stand with a part of it
	/// under the element, and there as near to the element's middle as it can.
	/// </summary>
	private static (double X, double Top) Near(IReadOnlyList<ShapeBounds> texts, double cx, double top, double width)
	{
		var half = width / 2;
		var reach = Math.Max(0, half - Hold);
		while (true)
		{
			double? best = IsFree(texts, cx, top, half) ? cx : null;
			var next = double.PositiveInfinity;
			for (var i = 0; i < texts.Count && best != cx; i++)
			{
				var text = texts[i];
				if (text.MinY >= top + StateDrawing.PillHeight || text.MaxY <= top || text.MinX >= cx + half + reach || text.MaxX <= cx - half - reach)
				{
					continue;
				}

				next = Math.Min(next, text.MaxY + 2);
				foreach (var x in (ReadOnlySpan<double>)[text.MinX - 2 - half, text.MaxX + 2 + half])
				{
					if (Math.Abs(x - cx) <= reach && (best is null || Math.Abs(x - cx) < Math.Abs(best.Value - cx)) && IsFree(texts, x, top, half))
					{
						best = x;
					}
				}
			}

			if (best is { } found)
			{
				return (found, top);
			}

			top = next;
		}
	}

	private static bool IsFree(IReadOnlyList<ShapeBounds> texts, double x, double top, double half)
	{
		foreach (var text in texts)
		{
			if (text.MinX < x + half && text.MaxX > x - half && text.MinY < top + StateDrawing.PillHeight && text.MaxY > top)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>Where the pills over or under the element start, from <paramref name="from"/> up or down past each text in the way.</summary>
	/// <param name="half">Half of the width of what stands there, or 0 for nothing.</param>
	private static double Past(IReadOnlyList<ShapeBounds> texts, double half, double cx, double from, double height, bool up)
	{
		for (var i = 0; i < texts.Count && half > 0; i++)
		{
			var text = texts[i];
			if (text.MaxX > cx - half && text.MinX < cx + half && (up ? text.MaxY > from - height && text.MinY < from : text.MinY < from + height && text.MaxY > from))
			{
				from = up ? text.MinY - 2 : text.MaxY + 2;
				i = -1;
			}
		}

		return from;
	}
}
