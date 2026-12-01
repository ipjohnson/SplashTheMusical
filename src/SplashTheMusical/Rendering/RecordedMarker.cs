using System.Buffers;
using System.Globalization;

namespace SplashTheMusical.Rendering;

/// <summary>
/// A <c>marker</c> the attribute output kept instead of writing: its attributes, the values its shapes inherit, and its
/// children as the cascade wrote them. <see cref="SvgWriter"/> draws the children in a <c>g</c> at each end that names
/// the marker.
/// </summary>
internal sealed class RecordedMarker
{
	private const double DefaultSize = 3;

	public string Id { get; private set; } = string.Empty;

	/// <summary>The values the marker's children inherit from it.</summary>
	public ComputedStyle Style { get; private set; } = null!;

	/// <summary>The marker's children, written with the attributes the cascade gave them.</summary>
	public ArrayBufferWriter<byte> Content { get; } = new();

	public double RefX { get; private set; }

	public double RefY { get; private set; }

	/// <summary>Whether <c>markerUnits</c> is <c>userSpaceOnUse</c>, so the marker is not scaled by the stroke width.</summary>
	public bool UserSpace { get; private set; }

	/// <summary><c>auto</c> or <c>auto-start-reverse</c>, or <c>null</c> for the fixed <see cref="Angle"/>.</summary>
	public string? Orient { get; private set; }

	public double Angle { get; private set; }

	/// <summary>The scale from the marker's content to its viewport, or 0 when it draws nothing.</summary>
	public double ScaleX { get; private set; }

	public double ScaleY { get; private set; }

	/// <summary>The marker's viewport in the coordinates of its content, which a browser clips the content to.</summary>
	public ViewportClip Clip { get; private set; }

	/// <summary>
	/// Reads the attributes of <paramref name="marker"/>, which <see cref="AttributeStyles"/> resolved, into a marker
	/// with no content, a new one or one a render before this one recorded.
	/// </summary>
	/// <param name="id">The marker's id.</param>
	/// <exception cref="FormatException">An attribute has a value a browser would read and this does not.</exception>
	public static RecordedMarker Read(CssElement marker, string id, RecordedMarker? reuse = null)
	{
		var width = Length(marker, "markerWidth") ?? DefaultSize;
		var height = Length(marker, "markerHeight") ?? DefaultSize;
		var hasOrient = marker.TryAttribute("orient", out var orient);
		orient = orient.Trim();
		marker.TryAttribute("markerUnits", out var units);
		double sx = 1, sy = 1, tx = 0, ty = 0, bx = 0, by = 0;
		var drawn = width > 0 && height > 0;
		if (marker.TryAttribute("viewBox", out var viewBox))
		{
			Span<Range> parts = stackalloc Range[5];
			var count = Tokens(viewBox, " ,\t\n\r", parts);
			if (count != 4 || Number(viewBox[parts[0]]) is not { } x || Number(viewBox[parts[1]]) is not { } y || Number(viewBox[parts[2]]) is not { } w || Number(viewBox[parts[3]]) is not { } h)
			{
				throw new FormatException($"The marker's viewBox '{viewBox}' is not four numbers.");
			}

			drawn &= w > 0 && h > 0;
			if (drawn)
			{
				(bx, by) = (x, y);
				(sx, sy) = (width / w, height / h);
				var aspect = marker.TryAttribute("preserveAspectRatio", out var given) ? given : "xMidYMid meet";
				Span<Range> words = stackalloc Range[3];
				var wordCount = Tokens(aspect, " ", words);
				var align = wordCount > 0 ? aspect[words[0]] : [];
				if (align.Length == 8)
				{
					sx = sy = wordCount > 1 && aspect[words[1]].SequenceEqual("slice") ? Math.Max(sx, sy) : Math.Min(sx, sy);
					tx = Align(align[..4], width - (w * sx));
					ty = Align(align[4..], height - (h * sy));
				}
				else if (wordCount != 1 || !align.SequenceEqual("none"))
				{
					throw new FormatException($"The marker's preserveAspectRatio '{aspect}' is not one a browser reads.");
				}
			}
		}

		var auto = orient.SequenceEqual("auto") ? "auto" : orient.SequenceEqual("auto-start-reverse") ? "auto-start-reverse" : null;
		var recorded = reuse ?? new RecordedMarker();
		recorded.Content.ResetWrittenCount();
		recorded.Id = id;
		recorded.Style = marker.Style!;
		recorded.RefX = Length(marker, "refX") ?? 0;
		recorded.RefY = Length(marker, "refY") ?? 0;
		recorded.UserSpace = units.Trim().SequenceEqual("userSpaceOnUse");
		recorded.Orient = auto;
		recorded.Angle = !hasOrient || auto is not null ? 0 : Degrees(orient);
		recorded.ScaleX = drawn ? sx : 0;
		recorded.ScaleY = drawn ? sy : 0;
		recorded.Clip = drawn ? new(bx - (tx / sx), by - (ty / sy), width / sx, height / sy) : default;
		return recorded;

		static double Align(ReadOnlySpan<char> align, double space) =>
			align.EndsWith("Mid", StringComparison.OrdinalIgnoreCase) ? space / 2 : align.EndsWith("Max", StringComparison.OrdinalIgnoreCase) ? space : 0;
	}

	// The ranges of the non-empty words of text between the separators, up to the length of words, and their count,
	// which goes past that length when there are more.
	private static int Tokens(ReadOnlySpan<char> text, string separators, Span<Range> words)
	{
		var count = 0;
		var at = 0;
		while (at < text.Length)
		{
			while (at < text.Length && separators.Contains(text[at]))
			{
				at++;
			}

			var start = at;
			while (at < text.Length && !separators.Contains(text[at]))
			{
				at++;
			}

			if (at > start)
			{
				if (count < words.Length)
				{
					words[count] = start..at;
				}

				count++;
			}
		}

		return count;
	}

	/// <summary>
	/// The transform that puts the marker's <c>refX</c>, <c>refY</c> point on an end of <paramref name="ends"/>, turned
	/// as <c>orient</c> says and scaled to the viewport, and by <paramref name="strokeWidth"/> unless the marker is in
	/// user space. It follows <paramref name="elementTransform"/>, the transform of the element that names the marker.
	/// </summary>
	/// <returns>Whether the marker draws there. When it does, the transform is added to <paramref name="into"/>.</returns>
	public bool AppendTransform(CssDocument into, MarkerEnds ends, bool atStart, double strokeWidth, string? elementTransform)
	{
		var k = UserSpace ? 1 : strokeWidth;
		if (ScaleX == 0 || ScaleY == 0 || k <= 0)
		{
			return false;
		}

		var angle = Orient switch
		{
			"auto" => atStart ? ends.StartAngle : ends.EndAngle,
			"auto-start-reverse" => atStart ? ends.StartAngle + 180 : ends.EndAngle,
			_ => Angle,
		};
		if (elementTransform is not null)
		{
			into.Append(elementTransform);
			into.Append(" ");
		}

		into.Append("translate(");
		N(atStart ? ends.StartX : ends.EndX);
		into.Append(", ");
		N(atStart ? ends.StartY : ends.EndY);
		into.Append(") rotate(");
		N(angle);
		into.Append(") scale(");
		N(k * ScaleX);
		if (ScaleX != ScaleY)
		{
			into.Append(", ");
			N(k * ScaleY);
		}

		into.Append(") translate(");
		N(-RefX);
		into.Append(", ");
		N(-RefY);
		into.Append(")");
		return true;

		void N(double value) => into.AppendNumber(value == 0 ? 0 : value);
	}

	/// <summary>The angle of a fixed <c>orient</c>: a number of degrees, with or without a unit.</summary>
	private static double Degrees(ReadOnlySpan<char> orient)
	{
		var text = orient;
		var (unit, factor) = text.EndsWith("grad", StringComparison.Ordinal) ? (4, 0.9)
			: text.EndsWith("turn", StringComparison.Ordinal) ? (4, 360.0)
			: text.EndsWith("deg", StringComparison.Ordinal) ? (3, 1.0)
			: text.EndsWith("rad", StringComparison.Ordinal) ? (3, 180 / Math.PI)
			: (0, 1.0);
		return Number(text[..^unit]) is { } number
			? number * factor
			: throw new FormatException($"The marker's orient '{orient}' is not auto, auto-start-reverse or an angle.");
	}

	private static double? Length(CssElement marker, string name)
	{
		if (!marker.TryAttribute(name, out var text))
		{
			return null;
		}

		var trimmed = text.Trim();
		return Number(trimmed.EndsWith("px", StringComparison.Ordinal) ? trimmed[..^2] : trimmed)
			?? throw new FormatException($"The marker's {name} '{text}' is not a number.");
	}

	private static double? Number(ReadOnlySpan<char> text) =>
		double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number : null;
}
