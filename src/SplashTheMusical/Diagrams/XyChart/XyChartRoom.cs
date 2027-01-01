using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>What a text in the plot keeps off: the lines, their markers, the bars and the texts placed before it.</summary>
/// <param name="horizontal">Whether the points of a line go down and not to the right.</param>
/// <param name="plot">The area the texts stay in.</param>
internal sealed class XyChartRoom(bool horizontal, ShapeBounds plot, Checkpoint checkpoint)
{
	/// <summary>The room between a text and the middle of a line.</summary>
	private const double LineGap = 3;

	private readonly List<List<PathPoint>> _lines = [];
	private readonly List<List<PathPoint>> _events = [];
	private readonly List<ShapeBounds> _boxes = [];
	private readonly List<ShapeBounds> _texts = [];

	/// <param name="points">The points of a line, which never turn back along the axis of the categories.</param>
	public void AddLine(List<PathPoint> points)
	{
		if (points.Count > 1 && Along(points[0]) > Along(points[^1]))
		{
			points = new List<PathPoint>(points);
			points.Reverse();
		}

		_lines.Add(points);
	}

	/// <summary>Adds a part of an event's line, which the value of a bar may interrupt and no other text.</summary>
	public void AddEvent(List<PathPoint> points) => _events.Add(points);

	public void Add(ShapeBounds box) => _boxes.Add(box);

	/// <summary>Adds a text, which no line to a later text crosses.</summary>
	public void AddText(ShapeBounds box)
	{
		_boxes.Add(box);
		_texts.Add(box);
	}

	/// <summary>Whether a line from <paramref name="from"/> to <paramref name="to"/> crosses no text.</summary>
	public bool IsClear(PathPoint from, PathPoint to)
	{
		foreach (var text in _texts)
		{
			if (Crosses(text, from, to))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>Whether nothing stands in <paramref name="box"/>.</summary>
	/// <param name="own">A bar that the text belongs to, which it may stand on, or <c>null</c>.</param>
	/// <param name="overEvents">Whether the text may interrupt the line of an event.</param>
	public bool IsFree(ShapeBounds box, ShapeBounds? own = null, bool overEvents = false)
	{
		checkpoint.Check();
		if (box.MinX < plot.MinX || box.MinY < plot.MinY || box.MaxX > plot.MaxX || box.MaxY > plot.MaxY)
		{
			return false;
		}

		foreach (var other in _boxes)
		{
			if (Meets(box, other) && !(own is { } bar && Same(other, bar)))
			{
				return false;
			}
		}

		var wide = new ShapeBounds(box.MinX - LineGap, box.MinY - LineGap, box.MaxX + LineGap, box.MaxY + LineGap);
		for (var i = 0; !overEvents && i < _events.Count; i++)
		{
			if (Crosses(wide, _events[i][0], _events[i][1]))
			{
				return false;
			}
		}

		foreach (var line in _lines)
		{
			var (from, to) = horizontal ? (wide.MinY, wide.MaxY) : (wide.MinX, wide.MaxX);
			for (var i = Math.Max(1, First(line, from)); i < line.Count && Along(line[i - 1]) <= to; i++)
			{
				if (Crosses(wide, line[i - 1], line[i]))
				{
					return false;
				}
			}
		}

		return true;
	}

	/// <summary>Whether no text stands in <paramref name="box"/>, which may cover lines and bars.</summary>
	public bool IsFreeOfTexts(ShapeBounds box)
	{
		checkpoint.Check();
		foreach (var text in _texts)
		{
			if (Meets(box, text))
			{
				return false;
			}
		}

		return box.MinX >= plot.MinX && box.MinY >= plot.MinY && box.MaxX <= plot.MaxX && box.MaxY <= plot.MaxY;
	}

	private static bool Meets(ShapeBounds a, ShapeBounds b) => a.MinX < b.MaxX && b.MinX < a.MaxX && a.MinY < b.MaxY && b.MinY < a.MaxY;

	private static bool Same(ShapeBounds a, ShapeBounds b) => a.MinX == b.MinX && a.MinY == b.MinY && a.MaxX == b.MaxX && a.MaxY == b.MaxY;

	private double Along(PathPoint point) => horizontal ? point.Y : point.X;

	/// <summary>The first point of a line at <paramref name="from"/> or after it.</summary>
	private int First(List<PathPoint> line, double from)
	{
		var (low, high) = (0, line.Count);
		while (low < high)
		{
			var middle = (low + high) / 2;
			if (Along(line[middle]) < from)
			{
				low = middle + 1;
			}
			else
			{
				high = middle;
			}
		}

		return low;
	}

	private static bool Crosses(ShapeBounds box, PathPoint a, PathPoint b)
	{
		var enter = 0.0;
		var leave = 1.0;
		return Clip(a.X, b.X - a.X, box.MinX, box.MaxX, ref enter, ref leave) && Clip(a.Y, b.Y - a.Y, box.MinY, box.MaxY, ref enter, ref leave);
	}

	/// <summary>Cuts the part of a line from <paramref name="enter"/> to <paramref name="leave"/> to what is between two sides.</summary>
	private static bool Clip(double start, double length, double low, double high, ref double enter, ref double leave)
	{
		if (length == 0)
		{
			return start >= low && start <= high;
		}

		var (first, last) = ((low - start) / length, (high - start) / length);
		enter = Math.Max(enter, Math.Min(first, last));
		leave = Math.Min(leave, Math.Max(first, last));
		return enter <= leave;
	}
}
