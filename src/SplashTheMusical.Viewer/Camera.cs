namespace SplashTheMusical.Viewer;

/// <summary>
/// How a viewer draws a diagram: the point <c>p</c> of the diagram, in the units of its <c>viewBox</c>, is drawn at the
/// pixel <c>Scale · p + (OffsetX, OffsetY)</c> of the viewer's box. Each call gives a new camera.
/// </summary>
public sealed record Camera(double Scale, double OffsetX, double OffsetY)
{
	/// <summary>The camera that draws a unit of the diagram as a pixel, with the diagram's origin at the box's top left.</summary>
	public static Camera Identity => new(1, 0, 0);

	/// <summary>The pixel of the viewer's box that the point of the diagram is drawn at.</summary>
	public ViewerPoint ToScreen(double x, double y) => new(x * Scale + OffsetX, y * Scale + OffsetY);

	/// <summary>The point of the diagram that the pixel of the viewer's box shows.</summary>
	public ViewerPoint ToDiagram(double x, double y) => new((x - OffsetX) / Scale, (y - OffsetY) / Scale);

	/// <summary>The part of the diagram a viewer's box of the size shows.</summary>
	public ViewerRect Visible(ViewerSize viewport)
	{
		var corner = ToDiagram(0, 0);
		return new ViewerRect(corner.X, corner.Y, viewport.Width / Scale, viewport.Height / Scale);
	}

	/// <summary>Moves the drawing by a distance in the viewer's pixels.</summary>
	public Camera Pan(double dx, double dy) => new(Scale, OffsetX + dx, OffsetY + dy);

	/// <summary>
	/// Multiplies the scale by <paramref name="factor"/> and keeps the point of the diagram under the pixel
	/// (<paramref name="x"/>, <paramref name="y"/>) there. A zoom in stops at <see cref="CameraLimits.MaxScale"/> and a
	/// zoom out at <see cref="CameraLimits.MinScale"/>. A scale already past a limit moves only toward the limits. A
	/// factor that is not a positive number changes nothing.
	/// </summary>
	public Camera ZoomAbout(double factor, double x, double y, CameraLimits limits)
	{
		if (!(factor > 0) || double.IsInfinity(factor))
		{
			return this;
		}

		var scale = Scale * factor;
		scale = factor > 1 ? Math.Min(scale, Math.Max(limits.MaxScale, Scale)) : Math.Max(scale, Math.Min(limits.MinScale, Scale));
		return About(scale, x, y);
	}

	/// <summary>
	/// Sets the scale, held between the limits, and keeps the point of the diagram under the pixel
	/// (<paramref name="x"/>, <paramref name="y"/>) there, as a viewer's 100% does about the middle of its box. A scale
	/// that is not a positive number changes nothing.
	/// </summary>
	public Camera ScaleAbout(double scale, double x, double y, CameraLimits limits)
	{
		if (!(scale > 0) || double.IsInfinity(scale))
		{
			return this;
		}

		return About(Math.Min(Math.Max(scale, limits.MinScale), limits.MaxScale), x, y);
	}

	/// <summary>
	/// The camera that shows the box of the diagram whole and centred in a viewer's box of the size, with
	/// <paramref name="padding"/> pixels free on each side: the whole diagram, its <c>viewBox</c>, or one element's
	/// bounds. Its scale is at most <see cref="CameraLimits.MaxScale"/>, and under <see cref="CameraLimits.MinScale"/>
	/// when the box needs it to show whole. A box with no width or no height is fitted by its other side, and a point is
	/// shown at a scale of 1.
	/// </summary>
	public static Camera Fit(ViewerRect bounds, ViewerSize viewport, double padding, CameraLimits limits)
	{
		var width = Math.Max(viewport.Width - 2 * padding, 0);
		var height = Math.Max(viewport.Height - 2 * padding, 0);
		var boundsWidth = Math.Max(bounds.Width, 0);
		var boundsHeight = Math.Max(bounds.Height, 0);
		double scale;
		if (boundsWidth > 0 && boundsHeight > 0)
		{
			scale = Math.Min(width / boundsWidth, height / boundsHeight);
		}
		else if (boundsWidth > 0)
		{
			scale = width / boundsWidth;
		}
		else if (boundsHeight > 0)
		{
			scale = height / boundsHeight;
		}
		else
		{
			scale = 1;
		}

		scale = Math.Min(scale, limits.MaxScale);
		if (!(scale > 0))
		{
			scale = limits.MinScale;
		}

		var centreX = bounds.X + boundsWidth / 2;
		var centreY = bounds.Y + boundsHeight / 2;
		return new Camera(scale, viewport.Width / 2 - centreX * scale, viewport.Height / 2 - centreY * scale);
	}

	/// <summary>
	/// The camera that draws the point <paramref name="to"/> of the diagram at the pixel this one draws
	/// <paramref name="from"/> at, with the same scale. After a new drawing moved an element from one point to the other,
	/// it keeps the element under the pointer.
	/// </summary>
	public Camera Holding(ViewerPoint from, ViewerPoint to) => new(Scale, OffsetX + (from.X - to.X) * Scale, OffsetY + (from.Y - to.Y) * Scale);

	/// <summary>
	/// The camera that shows the box of the diagram with <paramref name="padding"/> pixels free on each side, moved from
	/// this one by the least that does. A box that is shown already gives this camera. One that fits at this scale moves
	/// the camera on each axis only as far as its nearer edge needs. One that does not fit is fitted, as
	/// <see cref="Fit"/> does.
	/// </summary>
	public Camera Reveal(ViewerRect box, ViewerSize viewport, double padding, CameraLimits limits)
	{
		var width = Math.Max(box.Width, 0) * Scale;
		var height = Math.Max(box.Height, 0) * Scale;
		if (width + 2 * padding > viewport.Width || height + 2 * padding > viewport.Height)
		{
			return Fit(box, viewport, padding, limits);
		}

		var dx = RevealAxis(box.X * Scale + OffsetX, width, viewport.Width, padding);
		var dy = RevealAxis(box.Y * Scale + OffsetY, height, viewport.Height, padding);
		return dx == 0 && dy == 0 ? this : new Camera(Scale, OffsetX + dx, OffsetY + dy);
	}

	private static double RevealAxis(double start, double length, double viewport, double padding)
	{
		if (start < padding)
		{
			return padding - start;
		}

		var over = start + length - (viewport - padding);
		return over > 0 ? -over : 0;
	}

	/// <summary>
	/// Holds the camera to the limits over a diagram whose box is <paramref name="diagram"/>. The scale goes between
	/// <see cref="CameraLimits.MinScale"/>, or the scale that fits the whole diagram when that is less, and
	/// <see cref="CameraLimits.MaxScale"/>, about the middle of the viewer's box. Then, on each axis, a diagram larger
	/// than the box less two margins keeps the box inside it and <see cref="CameraLimits.Margin"/> pixels around it,
	/// and a smaller one stays inside the box and its margin.
	/// </summary>
	public Camera Clamp(ViewerRect diagram, ViewerSize viewport, CameraLimits limits)
	{
		var least = Math.Min(limits.MinScale, Fit(diagram, viewport, 0, limits).Scale);
		var scale = Math.Min(Math.Max(Scale, least), Math.Max(limits.MaxScale, least));
		var camera = scale == Scale ? this : About(scale, viewport.Width / 2, viewport.Height / 2);
		return new Camera(
			scale,
			ClampAxis(camera.OffsetX, diagram.X, diagram.Width, scale, viewport.Width, limits.Margin),
			ClampAxis(camera.OffsetY, diagram.Y, diagram.Height, scale, viewport.Height, limits.Margin));
	}

	/// <summary>
	/// The camera at <paramref name="progress"/> of the way from <paramref name="from"/> to <paramref name="to"/>, the
	/// scale and each offset moved on their own. A point of the diagram that both cameras draw at the same pixel stays
	/// at it. A progress of 1 or more is <paramref name="to"/>, and of 0 or less is <paramref name="from"/>.
	/// </summary>
	public static Camera Lerp(Camera from, Camera to, double progress)
	{
		if (progress >= 1)
		{
			return to;
		}

		if (!(progress > 0))
		{
			return from;
		}

		return new Camera(
			from.Scale + (to.Scale - from.Scale) * progress,
			from.OffsetX + (to.OffsetX - from.OffsetX) * progress,
			from.OffsetY + (to.OffsetY - from.OffsetY) * progress);
	}

	private Camera About(double scale, double x, double y)
	{
		if (scale == Scale)
		{
			return this;
		}

		var diagramX = (x - OffsetX) / Scale;
		var diagramY = (y - OffsetY) / Scale;
		return new Camera(scale, x - diagramX * scale, y - diagramY * scale);
	}

	private static double ClampAxis(double offset, double start, double length, double scale, double view, double margin)
	{
		var edge = start * scale + offset;
		var free = view - margin - Math.Max(length, 0) * scale;
		var low = Math.Min(margin, free);
		var high = Math.Max(margin, free);
		if (edge < low)
		{
			return low - start * scale;
		}

		return edge > high ? high - start * scale : offset;
	}
}

/// <summary>
/// The least and the greatest scale a zoom reaches, and the pixels a pan may show beyond the diagram's box.
/// </summary>
public sealed record CameraLimits(double MinScale, double MaxScale, double Margin)
{
	/// <summary>A tenth to eight times, with 40 pixels beyond the diagram.</summary>
	public static CameraLimits Default => new(0.1, 8, 40);
}

/// <summary>How a <see cref="CameraTransition"/> moves over its duration.</summary>
public enum CameraEasing
{
	/// <summary>At a constant speed.</summary>
	Linear,

	/// <summary>Fast at first and slowing to a stop, as a cubic.</summary>
	EaseOut,

	/// <summary>Slow at both ends, as a cubic.</summary>
	EaseInOut,
}

/// <summary>
/// An animated move from one camera to another, which starts at <see cref="Start"/> on the viewer's clock and lasts
/// <see cref="Duration"/> seconds. A viewer asks for the camera at each frame's time.
/// </summary>
public sealed class CameraTransition
{
	/// <summary>The seconds a viewer's move of the camera lasts, under the 300 ms of viewers.md's budget.</summary>
	public const double DefaultDuration = 0.25;

	public CameraTransition(Camera from, Camera to, double start, double duration, CameraEasing easing)
	{
		From = from;
		To = to;
		Start = start;
		Duration = duration;
		Easing = easing;
	}

	public Camera From { get; }

	public Camera To { get; }

	/// <summary>The time on the viewer's clock, in seconds, at which the move starts.</summary>
	public double Start { get; }

	/// <summary>The seconds the move lasts. One of 0 or less is at <see cref="To"/> from its start.</summary>
	public double Duration { get; }

	public CameraEasing Easing { get; }

	/// <summary>The camera to draw at the time on the viewer's clock.</summary>
	public Camera At(double now)
	{
		if (IsDone(now))
		{
			return To;
		}

		return now <= Start ? From : Camera.Lerp(From, To, Ease(Easing, (now - Start) / Duration));
	}

	/// <summary>Whether the move has reached <see cref="To"/> at the time on the viewer's clock.</summary>
	public bool IsDone(double now) => !(Duration > 0) || now >= Start + Duration;

	/// <summary>The share of the way an easing has moved at a share of the duration, from 0 to 1.</summary>
	public static double Ease(CameraEasing easing, double progress)
	{
		var p = Math.Min(Math.Max(progress, 0), 1);
		switch (easing)
		{
			case CameraEasing.EaseOut:
				{
					var rest = 1 - p;
					return 1 - rest * rest * rest;
				}
			case CameraEasing.EaseInOut:
				{
					if (p < 0.5)
					{
						return 4 * p * p * p;
					}

					var rest = 2 - 2 * p;
					return 1 - rest * rest * rest / 2;
				}
			default:
				return p;
		}
	}
}
