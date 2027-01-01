using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>An XY chart in the enhanced layout. Every place is on the canvas.</summary>
internal sealed class XyChartDrawing(FrameLayout frame, XyChartColors colors)
{
	private Dictionary<string, XyChartPlace>? _places;

	public FrameLayout Frame { get; } = frame;

	public XyChartColors Colors { get; } = colors;

	/// <summary>The radius of a bar's corners.</summary>
	public double CornerRadius { get; init; }

	/// <summary>The quiet lines at the steps of the value axis.</summary>
	public List<XyChartStroke> Grid { get; } = [];

	/// <summary>The short lines from the other axis to its labels.</summary>
	public List<XyChartStroke> Ticks { get; } = [];

	/// <summary>The line that the bars stand on, or the low end of the value axis, or <c>null</c> for none.</summary>
	public XyChartStroke? Baseline { get; set; }

	/// <summary>The bars, one series after the other.</summary>
	public List<XyChartBar> Bars { get; } = [];

	public List<XyChartCurve> Lines { get; } = [];

	/// <summary>The lines of the events, which stand behind the bars, each on to its text.</summary>
	public List<XyChartLeader> Events { get; } = [];

	/// <summary>The dashed lines of the targets, each on to its text.</summary>
	public List<XyChartLeader> Targets { get; } = [];

	/// <summary>The dots on the values that are called out.</summary>
	public List<XyChartDot> Dots { get; } = [];

	/// <summary>The lines from a series to its name and from a point to its text.</summary>
	public List<XyChartLeader> Leaders { get; } = [];

	public List<XyChartLabel> Labels { get; } = [];

	/// <summary>
	/// The numbered marks by their middle, each with the animation id of the bar or the line whose text it stands for, or
	/// <c>null</c> for a target's or an event's. The first is mark 1.
	/// </summary>
	public List<(PathPoint At, string? Element)> Marks { get; } = [];

	/// <summary>Where the values are on the value axis, for an animation that moves a bar.</summary>
	public required XyChartValueScale Scale { get; init; }

	/// <summary>The width of a line of a label.</summary>
	public required Func<string, XyChartLabelKind, double> Measure { get; init; }

	/// <summary>The places of the bars and the lines by their animation id, which only an animation reads.</summary>
	public Dictionary<string, XyChartPlace> Places => _places ??= XyChartAnimation.Places(this);

	/// <summary>The box of a label's lines, around its turn for a turned one.</summary>
	public ShapeBounds BoxOf(XyChartLabel label)
	{
		ArgumentNullException.ThrowIfNull(label);
		var width = 0.0;
		foreach (var line in label.Lines)
		{
			width = Math.Max(width, Measure(line, label.Kind));
		}

		var half = label.Lines.Count * XyChartEnhancedLayoutStep.LineHeight(label.Kind) / 2;
		var left = label.Anchor < 0 ? 0 : label.Anchor == 0 ? -width / 2 : -width;
		if (label.Angle == 0)
		{
			return new ShapeBounds(label.X + left, label.Y - half, label.X + left + width, label.Y + half);
		}

		var turn = label.Angle * Math.PI / 180;
		var (sin, cos) = (InauguralSwim.JsMath.Sin(turn), InauguralSwim.JsMath.Cos(turn));
		var box = ShapeBounds.None;
		foreach (var (x, y) in ((double X, double Y)[])[(left, -half), (left + width, -half), (left, half), (left + width, half)])
		{
			box = box.Add(label.X + (x * cos) - (y * sin), label.Y + (x * sin) + (y * cos));
		}

		return box;
	}

	/// <summary>The boxes of the labels, the numbered marks and the texts of the frame.</summary>
	public List<ShapeBounds> TextBoxes()
	{
		var boxes = Labels.ConvertAll(BoxOf);
		foreach (var (at, _) in Marks)
		{
			const double Half = NumberedMark.Height / 2;
			boxes.Add(new ShapeBounds(at.X - Half, at.Y - Half, at.X + Half, at.Y + Half));
		}

		foreach (var (_, x, y, width, height) in Frame.TextBoxes())
		{
			boxes.Add(new ShapeBounds(x, y, x + width, y + height));
		}

		return boxes;
	}
}

/// <summary>The value axis of a chart as a bar grows along it.</summary>
/// <param name="base">The place the bars stand on.</param>
/// <param name="near">The bottom of the plot, or its left in a horizontal chart.</param>
/// <param name="far">The top of the plot, or its right.</param>
/// <param name="at">The place of a value, also of one past the axis.</param>
internal sealed class XyChartValueScale(bool horizontal, double @base, double near, double far, Func<double, double> at)
{
	public bool Horizontal { get; } = horizontal;

	public double Base { get; } = @base;

	public double Near { get; } = near;

	public double Far { get; } = far;

	public Func<double, double> At { get; } = at;
}

/// <summary>What the enhanced layout draws in besides the series, each as <c>#rrggbb</c>.</summary>
internal sealed class XyChartColors(DiagramTones tones)
{
	public DiagramTones Tones { get; } = tones;

	public required string Background { get; init; }

	/// <summary>Whether the chart has a background of its own, which is not the page's.</summary>
	public bool Filled { get; init; }

	public required string Text { get; init; }

	/// <summary>The labels of the axis of the categories.</summary>
	public required string Names { get; init; }

	/// <summary>The labels of the value axis.</summary>
	public required string Values { get; init; }

	/// <summary>The title of the axis of the categories.</summary>
	public required string NamesTitle { get; init; }

	public required string ValuesTitle { get; init; }

	public required string Grid { get; init; }

	public required string Baseline { get; init; }
}

/// <summary>A level or an upright line.</summary>
internal readonly struct XyChartStroke(double x1, double y1, double x2, double y2)
{
	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;
}

/// <summary>A bar of a series.</summary>
/// <param name="id">The id of <see cref="XyChartAnimation.BarId"/>.</param>
internal sealed class XyChartBar(string id, SeriesPaint paint, ShapeBounds box)
{
	public string Id { get; } = id;

	public SeriesPaint Paint { get; } = paint;

	public ShapeBounds Box { get; } = box;

	public double Value { get; init; }

	/// <summary>Whether a callout gives its value.</summary>
	public bool IsCalled { get; set; }
}

/// <summary>The line of a series.</summary>
/// <param name="id">The id of <see cref="XyChartAnimation.LineId"/>.</param>
internal sealed class XyChartCurve(string id, SeriesPaint paint, List<PathPoint> points)
{
	public string Id { get; } = id;

	public SeriesPaint Paint { get; } = paint;

	public List<PathPoint> Points { get; } = points;

	/// <summary>The points with a marker, which are some of <see cref="Points"/> where those stand close.</summary>
	public List<PathPoint> Marked { get; } = [];

	public double Width { get; init; }

	/// <summary>Whether a line in the background's colour stands under it, so it stays apart from the bars it crosses.</summary>
	public bool Cased { get; init; }
}

/// <summary>The dot on a value that is called out.</summary>
/// <param name="element">The animation id of the bar or the line with the value.</param>
internal sealed class XyChartDot(SeriesPaint paint, PathPoint at, string element)
{
	public const double Radius = 5.5;

	public SeriesPaint Paint { get; } = paint;

	public PathPoint At { get; } = at;

	public string Element { get; } = element;
}

/// <summary>A dotted line in the colour of a series, or the line of a target or an event.</summary>
internal sealed class XyChartLeader(string color, List<PathPoint> points)
{
	public string Color { get; } = color;

	public List<PathPoint> Points { get; } = points;

	/// <summary>The animation id of the bar or the line it leads from, or <c>null</c> for a target or an event.</summary>
	public string? Element { get; init; }
}

/// <summary>What a text of the chart is, which its class and its font tell.</summary>
internal enum XyChartLabelKind
{
	/// <summary>A category or a number of its axis.</summary>
	Name,

	/// <summary>A number of the value axis.</summary>
	Value,
	AxisTitle,

	/// <summary>The name of a series.</summary>
	Series,

	/// <summary>The value of a bar.</summary>
	Data,

	/// <summary>The source's text at a point of a line.</summary>
	Point,

	/// <summary>The words of a target.</summary>
	Target,
	Event,

	/// <summary>The number of a value that is called out.</summary>
	Called,

	/// <summary>The text under <see cref="Called"/>.</summary>
	Callout,
}

/// <summary>A text of one line or more.</summary>
/// <param name="y">The middle of the lines.</param>
/// <param name="anchor">-1 for lines that start at <paramref name="x"/>, 0 for centred ones and 1 for lines that end there.</param>
internal sealed class XyChartLabel(XyChartLabelKind kind, List<string> lines, double x, double y, int anchor, string color)
{
	public XyChartLabelKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	public double X { get; } = x;

	public double Y { get; } = y;

	public int Anchor { get; } = anchor;

	public string Color { get; } = color;

	/// <summary>The turn around <see cref="X"/> and <see cref="Y"/> in degrees, clockwise.</summary>
	public double Angle { get; init; }

	/// <summary>The area in the background's colour under the text, which interrupts the grid, or <c>null</c> for none.</summary>
	public ShapeBounds? Plate { get; init; }

	/// <summary>The animation id of the bar or the line the text belongs to, or <c>null</c> for a text of the whole chart.</summary>
	public string? Element { get; init; }
}
