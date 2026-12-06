// Upstream: packages/mermaid/src/diagrams/cynefin/cynefinBoundaries.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// <c>cynefinBoundaries.ts</c>: the wavy fold and horizontal boundary, the cliff and the confusion ellipse, with the
/// seeded random numbers that place the waves. The arithmetic keeps the JavaScript's order and its 32-bit integer
/// operations, so the paths are mermaid.js's to the bit.
/// </summary>
internal static class CynefinBoundaries
{
	private const int Segments = 7;

	/// <summary><c>seededRandom</c>: a number in [0, 1) from <paramref name="seed"/>, as JavaScript's <c>| 0</c> reads it.</summary>
	public static double SeededRandom(double seed)
	{
		var t = unchecked(ToInt32(seed + 1831565813));
		t = unchecked((t ^ (int)((uint)t >> 15)) * (t | 1));
		t ^= unchecked(t + ((t ^ (int)((uint)t >> 7)) * (t | 61)));
		return (uint)(t ^ (int)((uint)t >> 14)) / 4294967296.0;
	}

	/// <summary><c>hashString</c>: the 32-bit hash of the UTF-16 code units of <paramref name="text"/>.</summary>
	public static int HashString(string text)
	{
		var hash = 0;
		foreach (var c in text)
		{
			hash = unchecked((hash << 5) - hash + c);
		}

		return hash;
	}

	/// <summary><c>resolveSeed</c>: the config's seed when it is a finite number other than 0, else the hash of the SVG's id.</summary>
	public static double ResolveSeed(double? configured, string svgId) =>
		configured is { } seed && double.IsFinite(seed) && seed != 0 ? seed : HashString(svgId);

	/// <summary><c>generateFoldPath</c>: the vertical boundary down the middle, as a start and seven cubic segments.</summary>
	public static CynefinCurve FoldPath(double width, double height, double seed, double? amplitudeOverride)
	{
		var cx = width / 2;
		var amplitude = amplitudeOverride ?? width * 0.015;
		var segHeight = height / Segments;
		Span<(double X, double Y)> points = stackalloc (double, double)[Segments + 1];
		for (var i = 0; i <= Segments; i++)
		{
			var jitter = (SeededRandom(seed + (i * 17)) * amplitude * 2) - amplitude;
			points[i] = (cx + jitter, i * segHeight);
		}

		var values = new double[2 + (Segments * 6)];
		values[0] = points[0].X;
		values[1] = points[0].Y;
		for (var i = 0; i < Segments; i++)
		{
			var (p0, p1) = (points[i], points[i + 1]);
			var midY = (p0.Y + p1.Y) / 2;
			var dir = i % 2 == 0 ? 1 : -1;
			var offset = amplitude * 1.5 * dir * SeededRandom(seed + (i * 31) + 7);
			Segment(values, i, p0.X + offset, midY, p1.X - offset, midY, p1.X, p1.Y);
		}

		return new CynefinCurve(values);
	}

	/// <summary><c>generateHorizontalBoundary</c>: the boundary across the middle, as a start and seven cubic segments.</summary>
	public static CynefinCurve HorizontalBoundary(double width, double height, double seed, double? amplitudeOverride)
	{
		var cy = height / 2;
		var amplitude = amplitudeOverride ?? height * 0.015;
		var segWidth = width / Segments;
		Span<(double X, double Y)> points = stackalloc (double, double)[Segments + 1];
		for (var i = 0; i <= Segments; i++)
		{
			var jitter = (SeededRandom(seed + (i * 23)) * amplitude * 2) - amplitude;
			points[i] = (i * segWidth, cy + jitter);
		}

		var values = new double[2 + (Segments * 6)];
		values[0] = points[0].X;
		values[1] = points[0].Y;
		for (var i = 0; i < Segments; i++)
		{
			var (p0, p1) = (points[i], points[i + 1]);
			var midX = (p0.X + p1.X) / 2;
			var dir = i % 2 == 0 ? 1 : -1;
			var offset = amplitude * 1.5 * dir * SeededRandom(seed + (i * 37) + 11);
			Segment(values, i, midX, p0.Y + offset, midX, p1.Y - offset, p1.X, p1.Y);
		}

		return new CynefinCurve(values);
	}

	/// <summary><c>generateCliffPath</c>: the cliff from the centre down to the bottom edge, as two cubic segments.</summary>
	public static CynefinCurve CliffPath(double width, double height)
	{
		var cx = width / 2;
		var topY = height * 0.5;
		var bottomY = height;
		var amplitude = width * 0.03;
		return new CynefinCurve(
		[
			cx, topY,
			cx + amplitude, topY + ((bottomY - topY) * 0.2),
			cx - (amplitude * 1.5), topY + ((bottomY - topY) * 0.55),
			cx + (amplitude * 0.5), topY + ((bottomY - topY) * 0.75),
			cx - amplitude, topY + ((bottomY - topY) * 0.85),
			cx + (amplitude * 0.3), topY + ((bottomY - topY) * 0.95),
			cx, bottomY,
		]);
	}

	private static void Segment(double[] values, int i, double cp1X, double cp1Y, double cp2X, double cp2Y, double x, double y)
	{
		var at = 2 + (i * 6);
		values[at] = cp1X;
		values[at + 1] = cp1Y;
		values[at + 2] = cp2X;
		values[at + 3] = cp2Y;
		values[at + 4] = x;
		values[at + 5] = y;
	}

	/// <summary>JavaScript's <c>ToInt32</c>: the value truncated and taken modulo 2^32 as a signed integer, and 0 when it is not finite.</summary>
	private static int ToInt32(double value)
	{
		if (!double.IsFinite(value))
		{
			return 0;
		}

		var modulo = Math.Truncate(value) % 4294967296.0;
		if (modulo < 0)
		{
			modulo += 4294967296.0;
		}

		return unchecked((int)(uint)modulo);
	}
}

/// <summary>
/// A path of a start point and cubic segments, written as <c>cynefinBoundaries.ts</c> writes it:
/// <c>Mx,y</c>, then <c> Cx1,y1 x2,y2 x,y</c> for each segment.
/// </summary>
/// <param name="Values">The start's x and y, then six numbers per segment.</param>
internal readonly record struct CynefinCurve(double[] Values) : ISvgValue
{
	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		text.Append("M");
		text.Append(Values[0]);
		text.Append(",");
		text.Append(Values[1]);
		for (var at = 2; at + 5 < Values.Length; at += 6)
		{
			text.Append(" C");
			text.Append(Values[at]);
			text.Append(",");
			text.Append(Values[at + 1]);
			text.Append(" ");
			text.Append(Values[at + 2]);
			text.Append(",");
			text.Append(Values[at + 3]);
			text.Append(" ");
			text.Append(Values[at + 4]);
			text.Append(",");
			text.Append(Values[at + 5]);
		}

		written = text.Length;
		return !text.Overflowed;
	}

	public override string ToString() => SvgText.Format(this);
}
