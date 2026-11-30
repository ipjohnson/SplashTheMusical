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

	private RecordedMarker(string id, ComputedStyle style)
	{
		Id = id;
		Style = style;
	}

	public string Id { get; }

	/// <summary>The values the marker's children inherit from it.</summary>
	public ComputedStyle Style { get; }

	/// <summary>The marker's children, written with the attributes the cascade gave them.</summary>
	public ArrayBufferWriter<byte> Content { get; } = new();

	public double RefX { get; private init; }

	public double RefY { get; private init; }

	/// <summary>Whether <c>markerUnits</c> is <c>userSpaceOnUse</c>, so the marker is not scaled by the stroke width.</summary>
	public bool UserSpace { get; private init; }

	/// <summary><c>auto</c> or <c>auto-start-reverse</c>, or <c>null</c> for the fixed <see cref="Angle"/>.</summary>
	public string? Orient { get; private init; }

	public double Angle { get; private init; }

	/// <summary>The scale from the marker's content to its viewport, or 0 when it draws nothing.</summary>
	public double ScaleX { get; private init; }

	public double ScaleY { get; private init; }

	/// <summary>The marker's viewport in the coordinates of its content, which a browser clips the content to.</summary>
	public ViewportClip Clip { get; private init; }

	/// <summary>Reads the attributes of <paramref name="marker"/>, which <see cref="AttributeStyles"/> resolved.</summary>
	/// <exception cref="FormatException">An attribute has a value a browser would read and this does not.</exception>
	public static RecordedMarker Read(CssElement marker)
	{
		var width = Length(marker, "markerWidth") ?? DefaultSize;
		var height = Length(marker, "markerHeight") ?? DefaultSize;
		var orient = marker.AttributeText("orient")?.Trim();
		var units = marker.AttributeText("markerUnits")?.Trim();
		double sx = 1, sy = 1, tx = 0, ty = 0, bx = 0, by = 0;
		var drawn = width > 0 && height > 0;
		if (marker.AttributeText("viewBox") is { } viewBox)
		{
			var box = viewBox.Split([' ', ',', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
			if (box.Length != 4 || Number(box[0]) is not { } x || Number(box[1]) is not { } y || Number(box[2]) is not { } w || Number(box[3]) is not { } h)
			{
				throw new FormatException($"The marker's viewBox '{viewBox}' is not four numbers.");
			}

			drawn &= w > 0 && h > 0;
			if (drawn)
			{
				(bx, by) = (x, y);
				(sx, sy) = (width / w, height / h);
				var aspect = (marker.AttributeText("preserveAspectRatio") ?? "xMidYMid meet").Split(' ', StringSplitOptions.RemoveEmptyEntries);
				if (aspect.Length > 0 && aspect[0].Length == 8)
				{
					sx = sy = aspect.Length > 1 && aspect[1] == "slice" ? Math.Max(sx, sy) : Math.Min(sx, sy);
					tx = Align(aspect[0].AsSpan(0, 4), width - (w * sx));
					ty = Align(aspect[0].AsSpan(4), height - (h * sy));
				}
				else if (aspect is not ["none"])
				{
					throw new FormatException($"The marker's preserveAspectRatio '{marker.AttributeText("preserveAspectRatio")}' is not one a browser reads.");
				}
			}
		}

		return new RecordedMarker(marker.Id.ToString(), marker.Style!)
		{
			RefX = Length(marker, "refX") ?? 0,
			RefY = Length(marker, "refY") ?? 0,
			UserSpace = units == "userSpaceOnUse",
			Orient = orient is "auto" or "auto-start-reverse" ? orient : null,
			Angle = orient is null or "auto" or "auto-start-reverse" ? 0 : Degrees(orient),
			ScaleX = drawn ? sx : 0,
			ScaleY = drawn ? sy : 0,
			Clip = drawn ? new(bx - (tx / sx), by - (ty / sy), width / sx, height / sy) : default,
		};

		static double Align(ReadOnlySpan<char> align, double space) =>
			align.EndsWith("Mid", StringComparison.OrdinalIgnoreCase) ? space / 2 : align.EndsWith("Max", StringComparison.OrdinalIgnoreCase) ? space : 0;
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
	private static double Degrees(string orient)
	{
		var text = orient.AsSpan();
		var (unit, factor) = text.EndsWith("grad", StringComparison.Ordinal) ? (4, 0.9)
			: text.EndsWith("turn", StringComparison.Ordinal) ? (4, 360.0)
			: text.EndsWith("deg", StringComparison.Ordinal) ? (3, 1.0)
			: text.EndsWith("rad", StringComparison.Ordinal) ? (3, 180 / Math.PI)
			: (0, 1.0);
		return Number(text[..^unit].ToString()) is { } number
			? number * factor
			: throw new FormatException($"The marker's orient '{orient}' is not auto, auto-start-reverse or an angle.");
	}

	private static double? Length(CssElement marker, string name)
	{
		if (marker.AttributeText(name) is not { } text)
		{
			return null;
		}

		var trimmed = text.Trim();
		return Number(trimmed.EndsWith("px", StringComparison.Ordinal) ? trimmed[..^2] : trimmed)
			?? throw new FormatException($"The marker's {name} '{text}' is not a number.");
	}

	private static double? Number(string text) =>
		double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number : null;
}
