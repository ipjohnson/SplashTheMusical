using SplashTheMusical.Rendering;

namespace SplashTheMusical.Looks;

/// <summary>Draws the parts of a tone that tell it without its colour: its sign, and the hatch of a wait.</summary>
internal static class ToneDrawing
{
	/// <summary>The distance between two lines of a hatch along the box's edge.</summary>
	private const double HatchGap = 7;

	/// <summary>
	/// Writes the sign of <paramref name="paint"/> as a disc of <paramref name="radius"/> with a glyph, or a ring for
	/// <see cref="ToneSign.Ring"/>. A tone without a sign writes nothing.
	/// </summary>
	public static void WriteSign(SvgWriter svg, TonePaint paint, double cx, double cy, double radius)
	{
		if (paint.Sign == ToneSign.None)
		{
			return;
		}

		var ring = paint.Sign == ToneSign.Ring;
		var width = radius / 4;
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-tone-sign");
		svg.WriteAttribute(SvgName.Transform, $"translate({cx}, {cy})");
		svg.StartElement("circle");
		svg.WriteAttribute("r", ring ? radius - (width / 2) : radius);
		svg.WriteAttribute(SvgName.Fill, ring ? paint.Fill : paint.Outline);
		if (ring)
		{
			svg.WriteAttribute(SvgName.Stroke, paint.Outline);
			svg.WriteAttribute("stroke-width", width);
		}

		svg.EndElement();
		if (!ring)
		{
			WriteGlyph(svg, paint, radius / 8);
		}

		svg.EndElement();
	}

	/// <summary>
	/// Writes the hatch of a wait over a box: diagonal lines in the tone's outline, cut at the box and its round corners.
	/// Text does not stand on it, because no colour is readable on both the lines and the fill in every look.
	/// </summary>
	public static void WriteHatch(SvgWriter svg, TonePaint paint, double x, double y, double width, double height, double radius) =>
		WriteHatch(svg, paint.Outline, x, y, width, height, radius);

	/// <summary>Writes the same hatch in <paramref name="color"/>, which a series of a chart has too.</summary>
	public static void WriteHatch(SvgWriter svg, string color, double x, double y, double width, double height, double radius)
	{
		if (width <= 0 || height <= 0 || width + height <= HatchGap)
		{
			return;
		}

		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-tone-hatch");
		svg.WriteAttribute(SvgName.D, new HatchPath(x, y, width, height, Math.Clamp(radius, 0, Math.Min(width, height) / 2)));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute("stroke-width", 1.25);
		svg.EndElement();
	}

	// The glyph on the disc, drawn for a disc of radius 8 and scaled.
	private static void WriteGlyph(SvgWriter svg, TonePaint paint, double scale)
	{
		var solid = paint.Sign == ToneSign.Play;
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, paint.Sign switch
		{
			ToneSign.Play => "M-2.4,-4L4.4,0L-2.4,4Z",
			ToneSign.Question => "M-2.4,-2C-2.4,-5.2,2.6,-5.2,2.6,-2.1C2.6,-0.2,0,-0.2,0,1.6M0,4.3L0,4.4",
			ToneSign.Tick => "M-3.5,0.2L-1,2.8L3.8,-2.6",
			ToneSign.Bar => "M-3.8,0L3.8,0",
			ToneSign.Again => "M3.6,1.3A3.8,3.8,0,1,1,2.8,-2.6M3.2,-5.2L3.2,-2.4L0.4,-2.4",
			ToneSign.Important => "M0,-4.2L0,0.8M0,4.1L0,4.2",
			_ => "M-3,-3L3,3M3,-3L-3,3",
		});
		svg.WriteAttribute(SvgName.Transform, $"scale({scale})");
		svg.WriteAttribute(SvgName.Fill, solid ? paint.Fill : "none");
		if (!solid)
		{
			svg.WriteAttribute(SvgName.Stroke, paint.Fill);
			svg.WriteAttribute("stroke-width", 2);
			svg.WriteAttribute("stroke-linecap", "round");
			svg.WriteAttribute("stroke-linejoin", "round");
		}

		svg.EndElement();
	}

	/// <summary>
	/// The lines of a hatch as a path's <c>d</c>. The attribute output has no <c>pattern</c>, so each line is written.
	/// </summary>
	private readonly struct HatchPath(double x, double y, double width, double height, double radius) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			for (var sum = HatchGap; sum < width + height; sum += HatchGap)
			{
				// The line's points are (p, sum - p), with p from the left or bottom edge to the top or right one.
				var from = Math.Max(0, sum - height);
				var to = Math.Min(width, sum);
				if (!Cut(sum, from, -1, ref from) || !Cut(sum, to, 1, ref to))
				{
					continue;
				}

				text.Append("M");
				text.Append(Rounded(x + from));
				text.Append(",");
				text.Append(Rounded(y + sum - from));
				text.Append("L");
				text.Append(Rounded(x + to));
				text.Append(",");
				text.Append(Rounded(y + sum - to));
			}

			written = text.Length;
			return !text.Overflowed;
		}

		/// <summary>Moves an end inside a corner's square to the corner's arc, or returns false when the line misses the arc.</summary>
		private bool Cut(double sum, double end, int side, ref double moved)
		{
			var other = sum - end;
			if ((end >= radius && end <= width - radius) || (other >= radius && other <= height - radius))
			{
				return true;
			}

			var a = end < radius ? radius : width - radius;
			var c = sum - (other < radius ? radius : height - radius);
			var root = (2 * radius * radius) - ((a - c) * (a - c));
			if (root <= 0)
			{
				return false;
			}

			moved = (a + c + (side * Math.Sqrt(root))) / 2;
			return true;
		}

		private static double Rounded(double value) => Math.Round(value * 100) / 100;
	}
}
