using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The radii of a box's four corners in pixels, each a horizontal and a vertical radius, from the top left in CSS's
/// order. A corner with either radius 0 is square.
/// </summary>
internal readonly struct MockupCorners(double topLeftX, double topLeftY, double topRightX, double topRightY,
	double bottomRightX, double bottomRightY, double bottomLeftX, double bottomLeftY)
{
	public double TopLeftX { get; } = topLeftX;

	public double TopLeftY { get; } = topLeftY;

	public double TopRightX { get; } = topRightX;

	public double TopRightY { get; } = topRightY;

	public double BottomRightX { get; } = bottomRightX;

	public double BottomRightY { get; } = bottomRightY;

	public double BottomLeftX { get; } = bottomLeftX;

	public double BottomLeftY { get; } = bottomLeftY;

	public bool Square => Radius(0).X == 0 && Radius(1).X == 0 && Radius(2).X == 0 && Radius(3).X == 0;

	public bool Uniform =>
		TopRightX == TopLeftX && BottomRightX == TopLeftX && BottomLeftX == TopLeftX
		&& TopRightY == TopLeftY && BottomRightY == TopLeftY && BottomLeftY == TopLeftY;

	/// <summary>
	/// The corners of a box <paramref name="width"/> by <paramref name="height"/>: a percentage is of the width across and of
	/// the height down, and the radii are scaled down together until no two corners overlap on a side, as CSS does.
	/// </summary>
	public static MockupCorners Of(MockupStyle style, double width, double height)
	{
		Span<double> radii = stackalloc double[8];
		for (var corner = 0; corner < 4; corner++)
		{
			var length = style.Radii[corner];
			var x = length.Unit == PwtUnit.Percent ? length.Value * width / 100 : length.Value;
			var y = length.Unit == PwtUnit.Percent ? length.Value * height / 100 : length.Value;
			(radii[2 * corner], radii[(2 * corner) + 1]) = x > 0 && y > 0 ? (x, y) : (0, 0);
		}

		var scale = 1.0;
		scale = Fit(scale, width, radii[0] + radii[2]);
		scale = Fit(scale, height, radii[3] + radii[5]);
		scale = Fit(scale, width, radii[4] + radii[6]);
		scale = Fit(scale, height, radii[7] + radii[1]);
		return new(radii[0] * scale, radii[1] * scale, radii[2] * scale, radii[3] * scale, radii[4] * scale, radii[5] * scale, radii[6] * scale, radii[7] * scale);
	}

	/// <summary>The corners of the box inside this one by the four widths, as the inner edge of a border or a padding box is rounded.</summary>
	public MockupCorners Inset(double top, double right, double bottom, double left) => new(
		Math.Max(0, TopLeftX - left),
		Math.Max(0, TopLeftY - top),
		Math.Max(0, TopRightX - right),
		Math.Max(0, TopRightY - top),
		Math.Max(0, BottomRightX - right),
		Math.Max(0, BottomRightY - bottom),
		Math.Max(0, BottomLeftX - left),
		Math.Max(0, BottomLeftY - bottom));

	/// <summary>The corners of a shadow grown by <paramref name="spread"/>: a rounded corner grows with it, and a square one stays square.</summary>
	public MockupCorners Spread(double spread) => new(
		Grow(TopLeftX, TopLeftY, spread),
		Grow(TopLeftY, TopLeftX, spread),
		Grow(TopRightX, TopRightY, spread),
		Grow(TopRightY, TopRightX, spread),
		Grow(BottomRightX, BottomRightY, spread),
		Grow(BottomRightY, BottomRightX, spread),
		Grow(BottomLeftX, BottomLeftY, spread),
		Grow(BottomLeftY, BottomLeftX, spread));

	private static double Grow(double radius, double other, double spread) => radius > 0 && other > 0 ? Math.Max(0, radius + spread) : 0;

	/// <summary>The radii of a corner, 0 to 3 from the top left, with both 0 when either is.</summary>
	public (double X, double Y) Radius(int corner)
	{
		var (x, y) = corner switch
		{
			0 => (TopLeftX, TopLeftY),
			1 => (TopRightX, TopRightY),
			2 => (BottomRightX, BottomRightY),
			_ => (BottomLeftX, BottomLeftY),
		};
		return x > 0 && y > 0 ? (x, y) : (0, 0);
	}

	private static double Fit(double scale, double side, double sum) => sum > side ? Math.Min(scale, side / sum) : scale;
}

/// <summary>A box at (<see cref="X"/>, <see cref="Y"/>) with rounded corners.</summary>
internal readonly struct MockupRoundedBox(double x, double y, double width, double height, MockupCorners corners)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public MockupCorners Corners { get; } = corners;

	public bool IsEmpty => Width <= 0 || Height <= 0;

	/// <summary>The box inside this one by the four widths, with its corners rounded as CSS rounds a border's inner edge.</summary>
	public MockupRoundedBox Inset(double top, double right, double bottom, double left) =>
		new(X + left, Y + top, Width - left - right, Height - top - bottom, Corners.Inset(top, right, bottom, left));
}

/// <summary>
/// The path of a rounded box, clockwise from the end of its top left corner, and with <see cref="Inner"/> a second
/// one inside it. Filled with <c>fill-rule="evenodd"</c>, the two are a border's ring.
/// </summary>
internal readonly struct MockupOutline(MockupRoundedBox outer, MockupRoundedBox? inner = null) : ISvgValue
{
	public MockupRoundedBox Outer { get; } = outer;

	public MockupRoundedBox? Inner { get; } = inner;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		Append(ref text, Outer);
		if (Inner is { IsEmpty: false } inner)
		{
			text.Append(" ");
			Append(ref text, inner);
		}

		written = text.Length;
		return !text.Overflowed;
	}

	private static void Append(ref SvgText text, MockupRoundedBox box)
	{
		var (x, y, width, height) = (box.X, box.Y, box.Width, box.Height);
		var (topLeftX, topLeftY) = box.Corners.Radius(0);
		var (topRightX, topRightY) = box.Corners.Radius(1);
		var (bottomRightX, bottomRightY) = box.Corners.Radius(2);
		var (bottomLeftX, bottomLeftY) = box.Corners.Radius(3);
		Point(ref text, "M", x + topLeftX, y);
		Point(ref text, " H", x + width - topRightX);
		Arc(ref text, topRightX, topRightY, x + width, y + topRightY);
		Point(ref text, " V", y + height - bottomRightY);
		Arc(ref text, bottomRightX, bottomRightY, x + width - bottomRightX, y + height);
		Point(ref text, " H", x + bottomLeftX);
		Arc(ref text, bottomLeftX, bottomLeftY, x, y + height - bottomLeftY);
		Point(ref text, " V", y + topLeftY);
		Arc(ref text, topLeftX, topLeftY, x + topLeftX, y);
		text.Append(" Z");
	}

	private static void Point(ref SvgText text, string command, double first, double? second = null)
	{
		text.Append(command);
		text.Append(first);
		if (second is { } value)
		{
			text.Append(" ");
			text.Append(value);
		}
	}

	private static void Arc(ref SvgText text, double rx, double ry, double x, double y)
	{
		if (rx <= 0)
		{
			return;
		}

		text.Append(" A");
		text.Append(rx);
		text.Append(" ");
		text.Append(ry);
		text.Append(" 0 0 1 ");
		text.Append(x);
		text.Append(" ");
		text.Append(y);
	}
}

/// <summary>A closed polygon as path data, from pairs of numbers.</summary>
internal readonly struct MockupPolygon(double[] points, int count) : ISvgValue
{
	public double[] Points { get; } = points;

	public int Count { get; } = count;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		for (var i = 0; i + 1 < Count; i += 2)
		{
			text.Append(i == 0 ? "M" : " L");
			text.Append(Points[i]);
			text.Append(" ");
			text.Append(Points[i + 1]);
		}

		text.Append(" Z");
		written = text.Length;
		return !text.Overflowed;
	}
}
