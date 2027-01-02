using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Rendering;

/// <summary>Which mark of the row at one part has its middle at the <see cref="MarkSpot"/>.</summary>
internal enum MarkAlign : byte
{
	/// <summary>The first one, and the row runs to the right.</summary>
	First,

	/// <summary>The row's own middle.</summary>
	Middle,

	/// <summary>The last one, and the row runs to the left.</summary>
	Last,
}

/// <summary>A place where the marks of one part can stand, in the coordinates of the module's picture.</summary>
internal readonly struct MarkSpot(double x, double y, MarkAlign align)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public MarkAlign Align { get; } = align;
}

/// <summary>
/// Where the numbered marks of one part can stand, the best place first. <see cref="PartMarks"/> takes the first one that
/// covers nothing.
/// </summary>
/// <param name="order">The box that gives the part its turn in the reading order of the picture.</param>
/// <param name="spots">The places, of which there is at least one.</param>
internal sealed class MarkPlace(ShapeBounds order, IReadOnlyList<MarkSpot> spots)
{
	private const double Radius = NumberedMark.Height / 2;

	// A step along an edge, and the most steps along one, so that a wide box has no more places than a small one.
	private const double Step = 6;
	private const int MostSteps = 40;

	// How far from its box's corner a rounded corner comes, and no circle that holds a text.
	private const double RoundedCorner = 4;

	public ShapeBounds Order { get; } = order;

	public IReadOnlyList<MarkSpot> Spots { get; } = spots;

	/// <summary>
	/// Half over the edge of <paramref name="box"/>, from its top right corner along the top, the right, the bottom and the
	/// left edge, and then further out, for a box whose text comes close to its edge.
	/// </summary>
	public static MarkPlace Around(ShapeBounds box)
	{
		var spots = new List<MarkSpot>();
		foreach (var outwards in (ReadOnlySpan<double>)[0, 4, 8, Radius + 2])
		{
			var (left, top, right, bottom) = (box.MinX - outwards, box.MinY - outwards, box.MaxX + outwards, box.MaxY + outwards);
			Along(spots, right, left, top, MarkAlign.Last, vertical: false);
			Along(spots, top, bottom, right, MarkAlign.First, vertical: true);
			Along(spots, right, left, bottom, MarkAlign.Last, vertical: false);
			Along(spots, top, bottom, left, MarkAlign.Last, vertical: true);
		}

		return new MarkPlace(box, spots);
	}

	/// <summary><see cref="Around"/> for an area with other parts in it, which comes before them in the reading order.</summary>
	public static MarkPlace AroundArea(ShapeBounds box) => new(new ShapeBounds(box.MinX, box.MinY, box.MaxX, box.MinY), Around(box).Spots);

	/// <summary>
	/// Half over <paramref name="outline"/>, the closed line around a shape that is not its box, such as a circle: from the
	/// point nearest to the top right corner of <paramref name="box"/> along the line both ways, and then further out. A
	/// shape that reaches to the corner gets <see cref="Around"/>.
	/// </summary>
	/// <param name="outline">Points along the line, close to each other.</param>
	public static MarkPlace OnOutline(ShapeBounds box, IReadOnlyList<ShapePoint> outline)
	{
		var (x, y) = ((box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2);
		var (halfWidth, halfHeight) = (Math.Max(box.Width / 2, 1), Math.Max(box.Height / 2, 1));
		var nearest = -1;
		var furthest = double.NegativeInfinity;
		for (var i = 0; i < outline.Count; i++)
		{
			var towards = ((outline[i].X - x) / halfWidth) - ((outline[i].Y - y) / halfHeight);
			if (towards > furthest)
			{
				nearest = i;
				furthest = towards;
			}
		}

		if (nearest < 0 || Math.Max(box.MaxX - outline[nearest].X, outline[nearest].Y - box.MinY) < RoundedCorner)
		{
			return Around(box);
		}

		var spots = new List<MarkSpot>();
		var steps = Math.Min(outline.Count, 4 * MostSteps);
		foreach (var outwards in (ReadOnlySpan<double>)[0, 4, 8, Radius + 2])
		{
			for (var i = 0; i < steps; i++)
			{
				// 0, 1, -1, 2, -2 and so on steps from the nearest point.
				var step = (i + 1) / 2 * (i % 2 == 0 ? -1 : 1) * outline.Count / steps;
				var point = outline[(nearest + step + outline.Count) % outline.Count];
				var (dx, dy) = (point.X - x, point.Y - y);
				var length = Math.Max(Math.Sqrt((dx * dx) + (dy * dy)), 1);
				spots.Add(new MarkSpot(point.X + (dx / length * outwards), point.Y + (dy / length * outwards), dx < 0 ? MarkAlign.Last : MarkAlign.First));
			}
		}

		return new MarkPlace(box, spots);
	}

	/// <summary>
	/// Beside <paramref name="text"/>, a label with no outline: after it, before it, over it and under it, and then over and
	/// under its ends and its corners.
	/// </summary>
	public static MarkPlace Beside(ShapeBounds text)
	{
		var (x, y) = ((text.MinX + text.MaxX) / 2, (text.MinY + text.MaxY) / 2);
		var spots = new List<MarkSpot>();
		foreach (var gap in (ReadOnlySpan<double>)[2, 6, 12, 20, 32])
		{
			spots.Add(new MarkSpot(text.MaxX + gap + Radius, y, MarkAlign.First));
			spots.Add(new MarkSpot(text.MinX - gap - Radius, y, MarkAlign.Last));
			spots.Add(new MarkSpot(x, text.MinY - gap - Radius, MarkAlign.Middle));
			spots.Add(new MarkSpot(x, text.MaxY + gap + Radius, MarkAlign.Middle));
		}

		foreach (var gap in (ReadOnlySpan<double>)[2, 6])
		{
			foreach (var across in (ReadOnlySpan<double>)[text.MinY - gap - Radius, text.MaxY + gap + Radius])
			{
				spots.Add(new MarkSpot(text.MaxX, across, MarkAlign.Middle));
				spots.Add(new MarkSpot(text.MinX, across, MarkAlign.Middle));
				spots.Add(new MarkSpot(text.MaxX + gap + Radius, across, MarkAlign.First));
				spots.Add(new MarkSpot(text.MinX - gap - Radius, across, MarkAlign.Last));
			}
		}

		return new MarkPlace(text, spots);
	}

	/// <summary>On the point, and then beside it, as on a line with no label.</summary>
	public static MarkPlace On(double x, double y)
	{
		var point = new ShapeBounds(x, y, x, y);
		return new MarkPlace(point, [new MarkSpot(x, y, MarkAlign.Middle), .. Beside(point).Spots]);
	}

	// From one end of an edge to the other, both ends with it.
	private static void Along(List<MarkSpot> spots, double from, double to, double across, MarkAlign align, bool vertical)
	{
		var length = to - from;
		var steps = Math.Clamp((int)Math.Ceiling(Math.Abs(length) / Step), 1, MostSteps);
		for (var i = 0; i <= steps; i++)
		{
			var at = from + (length * i / steps);
			spots.Add(vertical ? new MarkSpot(across, at, align) : new MarkSpot(at, across, align));
		}
	}
}

/// <summary>What the numbered marks of a picture keep off.</summary>
internal sealed class MarkSurroundings
{
	// The length of a line that one box covers, and the most boxes along one line.
	private const double LineStep = 8;
	private const int MostLineSteps = 100;

	/// <summary>The boxes of the texts, which no mark covers while it has another place.</summary>
	public List<ShapeBounds> Texts { get; } = [];

	/// <summary>
	/// What a mark leaves free where it can: the shape of an element, which only the element's own marks stand on, and a sign
	/// with no element, such as an arrowhead.
	/// </summary>
	public List<(string? Element, ShapeBounds Box)> Shapes { get; } = [];

	/// <summary>Adds the straight line from one point to the other, as small boxes along it.</summary>
	/// <param name="element">The element the line draws, or <c>null</c> for a line that every mark leaves free.</param>
	public void AddLine(double fromX, double fromY, double toX, double toY, string? element = null)
	{
		var (dx, dy) = (toX - fromX, toY - fromY);
		var steps = Math.Clamp((int)Math.Ceiling(Math.Sqrt((dx * dx) + (dy * dy)) / LineStep), 1, MostLineSteps);
		for (var i = 0; i < steps; i++)
		{
			var (x, y) = (fromX + (dx * i / steps), fromY + (dy * i / steps));
			var (endX, endY) = (fromX + (dx * (i + 1) / steps), fromY + (dy * (i + 1) / steps));
			Shapes.Add((element, new ShapeBounds(Math.Min(x, endX) - 1, Math.Min(y, endY) - 1, Math.Max(x, endX) + 1, Math.Max(y, endY) + 1)));
		}
	}
}
