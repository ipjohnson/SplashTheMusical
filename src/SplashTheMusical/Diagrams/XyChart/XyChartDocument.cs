namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// An XY chart: the header and the statements <c>xychart.jison</c> parses. mermaid.js's <c>xychartDb.ts</c> fills
/// a plot's values from the x-axis set before it, and a later <c>x-axis</c> statement replaces the axis but not the
/// values, so the model keeps the axis and plot statements in source order. Text keeps the space and the entity codes,
/// such as <c>#quot;</c>, as the source wrote them, and the db trims it.
/// </summary>
public sealed class XyChartDocument : MermaidDocument
{
	public override string DiagramType => "xychart";

	/// <summary>Whether the header is <c>xychart-beta</c> rather than <c>xychart</c>.</summary>
	public bool Beta { get; set; }

	/// <summary>
	/// The orientation the header names, or <c>null</c> when it names none and <c>xyChart.chartOrientation</c> of the
	/// config applies. The lexer reads <c>vertical</c> and <c>horizontal</c> in any case, and the db's
	/// <c>setOrientation</c> takes anything but <c>horizontal</c> in lower case as <see cref="XyChartOrientation.Vertical"/>.
	/// </summary>
	public XyChartOrientation? Orientation { get; set; }

	/// <summary>The text of the last <c>title</c> statement, which the db trims.</summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The <c>x-axis</c>, <c>y-axis</c>, <c>line</c> and <c>bar</c> statements, in source order.</summary>
	public List<XyChartStatement> Statements { get; init; } = [];
}

/// <summary>The orientation of an XY chart.</summary>
public enum XyChartOrientation
{
	/// <summary>The x-axis along the bottom.</summary>
	Vertical,

	/// <summary>The x-axis along the left side.</summary>
	Horizontal,
}

/// <summary>An axis or a plot statement.</summary>
public abstract class XyChartStatement
{
	private protected XyChartStatement() { }

	/// <summary>
	/// The annotations above the statement, such as <c>%% @callout max</c>, in source order. A write puts them above it again.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>The axis of an <see cref="XyChartAxis"/> statement.</summary>
public enum XyChartAxisKind
{
	/// <summary><c>x-axis</c>.</summary>
	X,

	/// <summary><c>y-axis</c>.</summary>
	Y,
}

/// <summary>
/// An <c>x-axis</c> or <c>y-axis</c> statement: a title, data, or both. The data of an x-axis is categories, which make
/// it a band axis, or a range, which makes it a linear one. A y-axis has only a range.
/// </summary>
public sealed class XyChartAxis : XyChartStatement
{
	public XyChartAxis(XyChartAxisKind axis) => Axis = axis;

	public XyChartAxisKind Axis { get; }

	/// <summary>The title, or <c>null</c> when the statement has none, which sets the axis's title to empty.</summary>
	public string? Title { get; set; }

	/// <summary>The categories of <c>[a, "b"]</c>, or <c>null</c> when the statement has none.</summary>
	public List<string>? Categories { get; set; }

	/// <summary>The range of <c>min --> max</c>, or <c>null</c> when the statement has none.</summary>
	public XyChartRange? Range { get; set; }
}

/// <summary>The range of <c>min --> max</c>, as JavaScript's <c>Number</c> reads each.</summary>
public readonly record struct XyChartRange(double Min, double Max);

/// <summary>The kind of an <see cref="XyChartPlot"/>.</summary>
public enum XyChartPlotKind
{
	/// <summary><c>line</c>.</summary>
	Line,

	/// <summary><c>bar</c>.</summary>
	Bar,
}

/// <summary>A <c>line</c> or <c>bar</c> statement: an optional title and the values between brackets.</summary>
public sealed class XyChartPlot : XyChartStatement
{
	public XyChartPlot(XyChartPlotKind kind) => Kind = kind;

	public XyChartPlotKind Kind { get; }

	/// <summary>The title, or <c>null</c> when the statement has none.</summary>
	public string? Title { get; set; }

	/// <summary>The values. The grammar needs one.</summary>
	public List<XyChartPoint> Points { get; init; } = [];
}

/// <summary>
/// One value of a plot, as JavaScript's <c>Number</c> reads it, and the quoted label after it, or <c>null</c> when it
/// has none. The db keeps the labels of a line plot only.
/// </summary>
public readonly record struct XyChartPoint(double Value, string? Label = null);
