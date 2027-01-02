using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Animations;

/// <summary>
/// Where the badge, the count, the replica tag and the meter of an element stand that <see cref="StateDrawing.WriteRow"/>
/// draws: in that order on one line at the end of the element's row, because other rows are close over and under it.
/// </summary>
internal readonly struct StateRow
{
	/// <summary>The width that a meter's slots share.</summary>
	public const double MeterWidth = 64;

	/// <param name="left">Where the row ends.</param>
	/// <param name="middle">The middle height of the row.</param>
	/// <param name="pillWidth">The width of the pill of a text.</param>
	public StateRow(IReadOnlyList<StateOverlay> overlays, double left, double middle, Func<string, double> pillWidth)
	{
		ArgumentNullException.ThrowIfNull(overlays);
		ArgumentNullException.ThrowIfNull(pillWidth);
		var (badge, count, replicas, slots) = (0.0, 0.0, 0.0, 0.0);
		foreach (var overlay in overlays)
		{
			switch (overlay.Kind)
			{
				case StateOverlayKind.Badge:
					badge = Math.Max(badge, pillWidth(overlay.Text));
					break;
				case StateOverlayKind.Count:
					count = Math.Max(count, pillWidth(overlay.Text));
					break;
				case StateOverlayKind.Replicas:
					replicas = Math.Max(replicas, pillWidth(overlay.Text));
					break;
				case StateOverlayKind.Meter:
					slots = Math.Max(slots, StateDrawing.SlotsWidth(overlay.Slots, MeterWidth));
					break;
			}
		}

		Badge = left + StateDrawing.Gap;
		Count = Badge + (badge > 0 ? badge + StateDrawing.Gap : 0);
		Replicas = Count + (count > 0 ? count + StateDrawing.Gap : 0);
		Slots = Replicas + (replicas > 0 ? replicas + StateDrawing.Gap : 0);
		var right = Slots + (slots > 0 ? slots + StateDrawing.Gap : 0) - StateDrawing.Gap;
		Bounds = right > left
			? new ShapeBounds(Badge, middle - (StateDrawing.PillHeight / 2), right, middle + (StateDrawing.PillHeight / 2))
			: ShapeBounds.None;
	}

	/// <summary>The left of the badges.</summary>
	public double Badge { get; }

	/// <summary>The left of the counts.</summary>
	public double Count { get; }

	/// <summary>The left of the replica tags.</summary>
	public double Replicas { get; }

	/// <summary>The left of the slots of a meter.</summary>
	public double Slots { get; }

	/// <summary>The box of all of them together, or <see cref="ShapeBounds.None"/>.</summary>
	public ShapeBounds Bounds { get; }
}
