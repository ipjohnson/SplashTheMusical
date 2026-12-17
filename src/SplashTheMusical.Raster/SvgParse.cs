using System.Globalization;
using SkiaSharp;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Raster;

/// <summary>The kind of a <see cref="Paint"/>.</summary>
internal enum PaintKind
{
	None,
	Color,
	Server,
}

/// <summary>A <c>fill</c> or <c>stroke</c>: none, a colour, or <c>url(#id)</c> with the paint used when the id names no gradient.</summary>
internal sealed record Paint(PaintKind Kind, SKColor Color, string Id = "", Paint? Fallback = null)
{
	public static readonly Paint None = new(PaintKind.None, SKColors.Transparent);

	public static readonly Paint Black = new(PaintKind.Color, SKColors.Black);
}

/// <summary>Reads the values of SVG attributes. A value that does not parse gives <c>null</c>, so the attribute is ignored, as Chromium ignores it.</summary>
internal static class SvgParse
{
	/// <summary>A finite number, without a unit.</summary>
	public static double? Number(ReadOnlySpan<char> value) =>
		double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number : null;

	/// <summary>
	/// A length in user units: a number, or a number with <c>px</c>, <c>pt</c>, <c>pc</c>, <c>in</c>, <c>cm</c>, <c>mm</c>,
	/// <c>em</c>, <c>ex</c> or <c>%</c>. A percentage is of <paramref name="reference"/>.
	/// </summary>
	public static double? Length(ReadOnlySpan<char> value, double reference, double fontSize)
	{
		value = value.Trim();
		if (value.EndsWith('%'))
		{
			return Number(value[..^1]) * reference / 100;
		}

		var end = value.Length;
		while (end > 0 && char.IsAsciiLetter(value[end - 1]))
		{
			end--;
		}

		var factor = value[end..] switch
		{
			"" or "px" => 1,
			"pt" => 4.0 / 3,
			"pc" => 16,
			"in" => 96,
			"cm" => 96 / 2.54,
			"mm" => 96 / 25.4,
			"em" => fontSize,
			"ex" => fontSize / 2,
			_ => double.NaN,
		};
		return double.IsNaN(factor) ? null : Number(value[..end]) * factor;
	}

	/// <summary>The numbers of a list separated by white space, commas or both, or <c>null</c> when one is not a number.</summary>
	public static List<double>? Numbers(ReadOnlySpan<char> value)
	{
		var numbers = new List<double>();
		var at = 0;
		while (true)
		{
			while (at < value.Length && (char.IsWhiteSpace(value[at]) || value[at] == ','))
			{
				at++;
			}

			if (at == value.Length)
			{
				return numbers;
			}

			var start = at;
			while (at < value.Length && !char.IsWhiteSpace(value[at]) && value[at] != ',')
			{
				at++;
			}

			if (Number(value[start..at]) is not { } number)
			{
				return null;
			}

			numbers.Add(number);
		}
	}

	/// <summary>The first length of a list such as a <c>text</c>'s <c>x</c>, which may hold one per character.</summary>
	public static double? FirstLength(ReadOnlySpan<char> value, double reference, double fontSize)
	{
		value = value.Trim();
		var end = value.IndexOfAny(" ,\t\n\r");
		return Length(end < 0 ? value : value[..end], reference, fontSize);
	}

	/// <summary>
	/// The matrix of a <c>transform</c>: <c>matrix</c>, <c>translate</c>, <c>scale</c>, <c>rotate</c>, <c>skewX</c> and
	/// <c>skewY</c>, applied right to left. A list that does not parse gives <c>null</c>, as Chromium then ignores the attribute.
	/// </summary>
	public static SKMatrix? Transform(ReadOnlySpan<char> value)
	{
		var matrix = SKMatrix.Identity;
		var at = 0;
		while (true)
		{
			while (at < value.Length && (char.IsWhiteSpace(value[at]) || value[at] == ','))
			{
				at++;
			}

			if (at == value.Length)
			{
				return matrix;
			}

			var open = value[at..].IndexOf('(');
			var close = value[at..].IndexOf(')');
			if (open < 0 || close < open)
			{
				return null;
			}

			var name = value.Slice(at, open).Trim();
			var arguments = Numbers(value.Slice(at + open + 1, close - open - 1));
			at += close + 1;
			if (arguments is null || Function(name, arguments) is not { } function)
			{
				return null;
			}

			matrix = matrix.PreConcat(function);
		}
	}

	/// <summary>A paint: <c>none</c>, a colour CSS reads, or <c>url(#id)</c> with an optional fallback.</summary>
	public static Paint? Paint(string value)
	{
		var text = value.AsSpan().Trim();
		if (text is "none")
		{
			return Raster.Paint.None;
		}

		if (text.StartsWith("url(", StringComparison.Ordinal))
		{
			var close = text.IndexOf(')');
			if (close < 0)
			{
				return null;
			}

			var reference = text[4..close].Trim().Trim("'\"");
			if (!reference.StartsWith('#'))
			{
				return null;
			}

			var rest = text[(close + 1)..].Trim();
			var fallback = rest.IsEmpty ? null : Paint(rest.ToString());
			return new Paint(PaintKind.Server, SKColors.Transparent, reference[1..].ToString(), fallback);
		}

		return Color(text.ToString()) is { } color ? new Paint(PaintKind.Color, color) : null;
	}

	/// <summary>A colour CSS reads, with its alpha.</summary>
	public static SKColor? Color(string value) =>
		Khroma.TryRgba(value.Trim(), out var r, out var g, out var b, out var a)
			? new SKColor(RasterImage.ToByte(r), RasterImage.ToByte(g), RasterImage.ToByte(b), RasterImage.ToByte(a * 255))
			: null;

	private static SKMatrix? Function(ReadOnlySpan<char> name, List<double> a)
	{
		float F(int i) => (float)a[i];
		return name switch
		{
			"matrix" when a.Count == 6 => new SKMatrix(F(0), F(2), F(4), F(1), F(3), F(5), 0, 0, 1),
			"translate" when a.Count is 1 or 2 => SKMatrix.CreateTranslation(F(0), a.Count == 2 ? F(1) : 0),
			"scale" when a.Count is 1 or 2 => SKMatrix.CreateScale(F(0), a.Count == 2 ? F(1) : F(0)),
			"rotate" when a.Count == 1 => SKMatrix.CreateRotationDegrees(F(0)),
			"rotate" when a.Count == 3 => SKMatrix.CreateRotationDegrees(F(0), F(1), F(2)),
			"skewX" when a.Count == 1 => SKMatrix.CreateSkew((float)Math.Tan(a[0] * Math.PI / 180), 0),
			"skewY" when a.Count == 1 => SKMatrix.CreateSkew(0, (float)Math.Tan(a[0] * Math.PI / 180)),
			_ => null,
		};
	}
}
