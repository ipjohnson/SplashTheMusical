using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>An opaque sRGB colour with whole channels from 0 to 255, as <c>#rrggbb</c> holds it.</summary>
internal readonly struct SchemeColor(byte r, byte g, byte b)
{
	/// <summary>
	/// <see cref="Linear"/> of each channel. A look's colours compare thousands of contrasts, and <see cref="JsMath.Pow"/>
	/// took half of the npm <c>stm</c>'s start, because JavaScript has no fused multiply-add.
	/// </summary>
	private static readonly double[] LinearChannels = BuildLinearChannels();

	public byte R { get; } = r;

	public byte G { get; } = g;

	public byte B { get; } = b;

	public static SchemeColor Black { get; } = new(0, 0, 0);

	public static SchemeColor White { get; } = new(255, 255, 255);

	/// <summary>
	/// A colour of a host, checked as a theme variable of a site config is: the stylesheet's grammar must take it and
	/// khroma must read it. It must also be opaque, because its contrast is computed on no other colour.
	/// </summary>
	/// <exception cref="ArgumentException">The colour fails a check.</exception>
	public static SchemeColor Parse(string color, string parameter)
	{
		ArgumentNullException.ThrowIfNull(color, parameter);
		if (CssDeclaration.FromTheme("fill", color) is null || !Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a))
		{
			throw new ArgumentException($"The {parameter} colour '{color}' is not a colour STM reads.", parameter);
		}

		if (a < 1)
		{
			throw new ArgumentException($"The {parameter} colour '{color}' is not opaque.", parameter);
		}

		return From(r, g, b);
	}

	/// <summary>The colour of channels from 0 to 255, rounded to whole channels.</summary>
	public static SchemeColor FromRgb(double r, double g, double b) => From(r, g, b);

	/// <summary>A colour khroma wrote, such as the result of <see cref="Khroma.Lighten"/>.</summary>
	public static SchemeColor FromKhroma(string color) =>
		Khroma.TryRgba(color, out var r, out var g, out var b, out _) ? From(r, g, b) : throw new MermaidFormatException($"Unsupported color format: \"{color}\"");

	/// <summary>
	/// <c>color-mix(in srgb, <paramref name="color"/> <paramref name="weight"/>, <paramref name="other"/>)</c>, rounded
	/// to whole channels.
	/// </summary>
	public static SchemeColor Mix(SchemeColor color, SchemeColor other, double weight) => From(
		(color.R * weight) + (other.R * (1 - weight)),
		(color.G * weight) + (other.G * (1 - weight)),
		(color.B * weight) + (other.B * (1 - weight)));

	/// <summary>The relative luminance of WCAG 2.</summary>
	public double Luminance => (0.2126 * LinearChannels[R]) + (0.7152 * LinearChannels[G]) + (0.0722 * LinearChannels[B]);

	/// <summary>The hue of HSL in degrees, from 0 up to 360. A grey's is 0.</summary>
	public double Hue
	{
		get
		{
			var (max, min) = (Math.Max(R, Math.Max(G, B)), Math.Min(R, Math.Min(G, B)));
			double range = max - min;
			if (range == 0)
			{
				return 0;
			}

			var sector = max == R ? (G - B) / range : max == G ? 2 + ((B - R) / range) : 4 + ((R - G) / range);
			return sector < 0 ? (sector + 6) * 60 : sector * 60;
		}
	}

	/// <summary>The saturation of HSL, from 0 to 1.</summary>
	public double Saturation
	{
		get
		{
			var (max, min) = (Math.Max(R, Math.Max(G, B)), Math.Min(R, Math.Min(G, B)));
			return max == min ? 0 : (max - min) / (255.0 - Math.Abs(max + min - 255));
		}
	}

	/// <summary>The contrast ratio of WCAG 2, from 1 to 21.</summary>
	public static double Contrast(SchemeColor a, SchemeColor b)
	{
		var (light, dark) = a.Luminance >= b.Luminance ? (a.Luminance, b.Luminance) : (b.Luminance, a.Luminance);
		return (light + 0.05) / (dark + 0.05);
	}

	/// <summary>
	/// <paramref name="text"/>, or the first colour on its way to black or white, whichever is further from the fills,
	/// whose contrast with each of <paramref name="fills"/> is at least <paramref name="ratio"/>. Black or white always
	/// reaches 4.5 to 1 with one colour, and with fills of one side of mid grey, with all of them.
	/// </summary>
	public static SchemeColor Readable(SchemeColor text, ReadOnlySpan<SchemeColor> fills, double ratio = 4.5)
	{
		if (MinContrast(text, fills) >= ratio)
		{
			return text;
		}

		var target = MinContrast(Black, fills) >= MinContrast(White, fills) ? Black : White;
		for (var step = 1; step < 50; step++)
		{
			var moved = Mix(target, text, step / 50.0);
			if (MinContrast(moved, fills) >= ratio)
			{
				return moved;
			}
		}

		return target;
	}

	public string Hex => string.Create(CultureInfo.InvariantCulture, $"#{R:x2}{G:x2}{B:x2}");

	private static double MinContrast(SchemeColor text, ReadOnlySpan<SchemeColor> fills)
	{
		var min = double.PositiveInfinity;
		foreach (var fill in fills)
		{
			min = Math.Min(min, Contrast(text, fill));
		}

		return min;
	}

	private static SchemeColor From(double r, double g, double b) => new(Channel(r), Channel(g), Channel(b));

	private static byte Channel(double value) => (byte)Math.Clamp(Math.Round(value, MidpointRounding.AwayFromZero), 0, 255);

	private static double[] BuildLinearChannels()
	{
		var channels = new double[256];
		for (var channel = 0; channel < channels.Length; channel++)
		{
			channels[channel] = Linear(channel);
		}

		return channels;
	}

	private static double Linear(int channel)
	{
		var c = channel / 255.0;
		return c <= 0.04045 ? c / 12.92 : JsMath.Pow((c + 0.055) / 1.055, 2.4);
	}
}
