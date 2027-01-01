namespace SplashTheMusical.Viewer;

/// <summary>A band of a level's frame that a <see cref="DrillSlide"/> moves.</summary>
public enum DrillBand
{
	/// <summary>The bar of breadcrumbs across the top.</summary>
	Bar,

	/// <summary>Everything under the bar: the title, the switch, the rows and the pager.</summary>
	Body,
}

/// <summary>
/// The motion of one band of one drawing over a <see cref="DrillPlan"/>: across from one offset to another along x, in
/// the diagram's units, and from one opacity to another, between two times in seconds from the start of the transition.
/// <see cref="Leaving"/> is whether it is the old drawing's band. Before <see cref="Begin"/> the band is at its start, and
/// after <see cref="End"/> at its end.
/// </summary>
public sealed record DrillSlide(DrillBand Band, bool Leaving, double FromX, double ToX, double FromOpacity, double ToOpacity, double Begin, double End);

/// <summary>
/// The motion from one level's drawing to the next. Both drawings have the frame's size and place, so the camera does not
/// move. A viewer clips each drawing's bar to <see cref="Bar"/> and its body to <see cref="Body"/>, and plays each band
/// by its slide. A band with no slide is drawn from the new drawing, still. What lies outside both boxes, the frame's
/// outline, is the new drawing's.
/// </summary>
public sealed record DrillPlan(ViewerRect Bar, ViewerRect Body, IReadOnlyList<DrillSlide> Slides);

/// <summary>Plans the slide of a move through levels, within the budget of docs/viewers.md.</summary>
public static class DrillTransition
{
	/// <summary>The seconds a transition lasts.</summary>
	public const double Duration = 0.25;

	/// <summary>The seconds by which the old drawing's bands have faded out.</summary>
	public const double LeaveEnd = 0.15;

	/// <summary>The seconds after which the new drawing's bands start to fade in, while the old ones are already moving.</summary>
	public const double EnterBegin = 0.05;

	/// <summary>The share of the frame's width a body slides by.</summary>
	public const double Shift = 0.25;

	/// <summary>The width of the frame's outline, which the bands lie inside.</summary>
	public const double Outline = 1;

	/// <summary>
	/// The slide of <paramref name="kind"/> from the drawing of <paramref name="before"/> to that of
	/// <paramref name="after"/>. A move down or to the next page slides the old body out to the left and the new one in
	/// from the right, and a move up or to the previous page the other way. A switch of filter fades the bodies in place.
	/// The bar fades from the old crumbs to the new when the level changed. A move that drew the same level, page and
	/// filter has no slides, and <see cref="OutlineTransition.Plan"/> gives the motion of one that opened or closed a row.
	/// </summary>
	public static DrillPlan Plan(DrillMoveKind kind, DiagramLevel before, DiagramLevel after)
	{
		var width = Math.Max(after.Width - (2 * Outline), 0);
		var bar = new ViewerRect(Outline, Outline, width, Math.Max(after.BarHeight - Outline, 0));
		var body = new ViewerRect(Outline, after.BarHeight, width, Math.Max(after.Height - after.BarHeight - Outline, 0));
		var slides = new List<DrillSlide>();
		var moved = before.Focus != after.Focus;
		if (!moved && before.Page == after.Page && before.Filter == after.Filter)
		{
			return new DrillPlan(bar, body, slides);
		}

		var shift = after.Width * Shift;
		var forward = kind is DrillMoveKind.Down or DrillMoveKind.NextPage;
		var across = kind == DrillMoveKind.Switch ? 0 : forward ? shift : -shift;
		slides.Add(new DrillSlide(DrillBand.Body, true, 0, -across, 1, 0, 0, LeaveEnd));
		slides.Add(new DrillSlide(DrillBand.Body, false, across, 0, 0, 1, EnterBegin, Duration));
		if (moved)
		{
			slides.Add(new DrillSlide(DrillBand.Bar, true, 0, 0, 1, 0, 0, LeaveEnd));
			slides.Add(new DrillSlide(DrillBand.Bar, false, 0, 0, 0, 1, EnterBegin, Duration));
		}

		return new DrillPlan(bar, body, slides);
	}
}
