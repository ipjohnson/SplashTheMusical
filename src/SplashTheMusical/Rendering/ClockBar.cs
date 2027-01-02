using SplashTheMusical.Looks;

namespace SplashTheMusical.Rendering;

/// <summary>A box by its edges.</summary>
internal readonly struct ShapeBox(double left, double top, double right, double bottom)
{
	public double Left { get; } = left;

	public double Top { get; } = top;

	public double Right { get; } = right;

	public double Bottom { get; } = bottom;
}

/// <summary>Draws what takes time on a clock: a task of a gantt chart's enhanced layout, and a span of a figure's lane.</summary>
internal static class ClockBar
{
	/// <summary>How deep the teeth of a torn edge go into the bar.</summary>
	public const double ToothDepth = 5;

	private const double Radius = 3;
	private const double ToothHeight = 6;

	/// <summary>
	/// Writes a bar and returns the box inside its outline. The outline stands inside the bar, so a bar that ends where the
	/// next one starts does not cover it.
	/// </summary>
	public static ShapeBox Write(SvgWriter svg, ShapeBox box, string fill, string outline, double outlineWidth, string @class, string? id = null)
	{
		ArgumentNullException.ThrowIfNull(svg);
		var inset = Math.Min(outlineWidth / 2, (box.Right - box.Left) / 4);
		svg.StartElement(SvgName.Rect);
		if (id is not null)
		{
			svg.WriteAttribute(SvgName.Id, id);
		}

		svg.WriteAttribute(SvgName.Class, @class);
		Place(svg, Inside(box, inset), Radius);
		WritePaint(svg, fill, outline, 2 * inset);
		svg.EndElement();
		return Inside(box, 2 * inset);
	}

	/// <summary>Writes a bar that goes on past the picture, whose right edge is torn, and returns the box inside its outline and its teeth.</summary>
	public static ShapeBox WriteTorn(SvgWriter svg, ShapeBox box, string fill, string outline, double outlineWidth, string @class)
	{
		ArgumentNullException.ThrowIfNull(svg);
		var inset = outlineWidth / 2;
		WriteTorn(svg, Inside(box, inset), Radius, fill, outline, outlineWidth, @class);
		var inside = Inside(box, outlineWidth);
		return new ShapeBox(inside.Left, inside.Top, inside.Right - ToothDepth, inside.Bottom);
	}

	/// <summary>Writes a shape with round corners at its left and a torn edge at its right.</summary>
	/// <param name="outline">The colour of the outline, or <c>null</c> for none.</param>
	public static void WriteTorn(SvgWriter svg, ShapeBox box, double radius, string fill, string? outline, double outlineWidth, string @class)
	{
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.D, new ClosedPath(Torn(box, radius)));
		WritePaint(svg, fill, outline, outlineWidth);
		if (outline is not null)
		{
			svg.WriteAttribute("stroke-linejoin", "round");
		}

		svg.EndElement();
	}

	/// <summary>Writes the hatch of a wait over the part of a bar from <paramref name="from"/> on.</summary>
	/// <param name="inside">The box inside the bar's outline.</param>
	public static void WriteHatch(SvgWriter svg, TonePaint wait, ShapeBox inside, double from) =>
		ToneDrawing.WriteHatch(svg, wait, Round(from), Round(inside.Top), Round(inside.Right - from), Round(inside.Bottom - inside.Top), 2);

	/// <summary>Writes the place of a <c>rect</c>.</summary>
	public static void Place(SvgWriter svg, ShapeBox box, double radius)
	{
		ArgumentNullException.ThrowIfNull(svg);
		svg.WriteAttribute(SvgName.X, Round(box.Left));
		svg.WriteAttribute(SvgName.Y, Round(box.Top));
		svg.WriteAttribute(SvgName.Width, Round(box.Right - box.Left));
		svg.WriteAttribute(SvgName.Height, Round(box.Bottom - box.Top));
		if (radius > 0)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}
	}

	private static void WritePaint(SvgWriter svg, string fill, string? outline, double outlineWidth)
	{
		svg.WriteAttribute(SvgName.Fill, fill);
		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute("stroke-width", Round(outlineWidth));
		}
	}

	private static ShapeBox Inside(ShapeBox box, double inset) => new(box.Left + inset, box.Top + inset, box.Right - inset, box.Bottom - inset);

	private static double Round(double value) => FrameLayout.Round(value);

	/// <summary>The outline of a torn shape, from the top left and down the teeth.</summary>
	private static List<(string Command, double X, double Y)> Torn(ShapeBox box, double radius)
	{
		var height = box.Bottom - box.Top;
		var corner = Math.Min(radius, Math.Min(height / 2, (box.Right - box.Left) / 2));
		var parts = new List<(string Command, double X, double Y)> { ("M", box.Left + corner, box.Top), ("L", box.Right, box.Top) };
		var edges = 2 * Math.Max(1, Math.Round(height / (2 * ToothHeight)));
		for (var i = 1; i <= edges; i++)
		{
			parts.Add(("L", i % 2 == 0 ? box.Right : box.Right - ToothDepth, box.Top + (height * i / edges)));
		}

		parts.Add(("L", box.Left + corner, box.Bottom));
		parts.Add(("Q", box.Left, box.Bottom));
		parts.Add((",", box.Left, box.Bottom - corner));
		parts.Add(("L", box.Left, box.Top + corner));
		parts.Add(("Q", box.Left, box.Top));
		parts.Add((",", box.Left + corner, box.Top));
		return parts;
	}

	/// <summary>A closed path's <c>d</c>.</summary>
	private readonly struct ClosedPath(List<(string Command, double X, double Y)> parts) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			foreach (var (command, x, y) in parts)
			{
				text.Append(command);
				text.Append(Round(x));
				text.Append(",");
				text.Append(Round(y));
			}

			text.Append("Z");
			written = text.Length;
			return !text.Overflowed;
		}
	}
}
