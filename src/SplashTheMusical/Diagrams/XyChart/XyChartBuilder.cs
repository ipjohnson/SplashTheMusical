namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// A short fluent way to build an <see cref="XyChartDocument"/> for the common case: the axes, then the plots. Each
/// call adds the statement the source would have, in order. For point labels, add points to
/// <see cref="XyChartPlot.Points"/>.
/// </summary>
/// <example>
/// <code>
/// var document = new XyChartBuilder(title: "Sales")
///     .XAxis("Month", "Jan", "Feb", "Mar")
///     .YAxis("Revenue", 0, 100)
///     .Bar("2024", 40, 55, 70)
///     .Line("Target", 50, 60, 75)
///     .Build();
/// </code>
/// </example>
public sealed class XyChartBuilder
{
	private readonly XyChartDocument _document;

	public XyChartBuilder(string? title = null, XyChartOrientation? orientation = null) =>
		_document = new XyChartDocument { DiagramTitle = title, Orientation = orientation };

	/// <summary>Adds a band x-axis: <c>x-axis "title" [categories]</c>.</summary>
	public XyChartBuilder XAxis(string? title, params string[] categories)
	{
		ArgumentNullException.ThrowIfNull(categories);
		_document.Statements.Add(new XyChartAxis(XyChartAxisKind.X) { Title = title, Categories = [.. categories] });
		return this;
	}

	/// <summary>Adds a linear x-axis: <c>x-axis "title" min --> max</c>.</summary>
	public XyChartBuilder XAxisRange(string? title, double min, double max)
	{
		_document.Statements.Add(new XyChartAxis(XyChartAxisKind.X) { Title = title, Range = new XyChartRange(min, max) });
		return this;
	}

	/// <summary>Adds a y-axis with a title: <c>y-axis "title"</c>.</summary>
	public XyChartBuilder YAxis(string title)
	{
		_document.Statements.Add(new XyChartAxis(XyChartAxisKind.Y) { Title = title });
		return this;
	}

	/// <summary>Adds a y-axis with a range: <c>y-axis "title" min --> max</c>.</summary>
	public XyChartBuilder YAxis(string? title, double min, double max)
	{
		_document.Statements.Add(new XyChartAxis(XyChartAxisKind.Y) { Title = title, Range = new XyChartRange(min, max) });
		return this;
	}

	/// <summary>Adds a line plot: <c>line "title" [values]</c>.</summary>
	public XyChartBuilder Line(string? title, params double[] values) => Plot(XyChartPlotKind.Line, title, values);

	/// <summary>Adds a bar plot: <c>bar "title" [values]</c>.</summary>
	public XyChartBuilder Bar(string? title, params double[] values) => Plot(XyChartPlotKind.Bar, title, values);

	public XyChartDocument Build() => _document;

	private XyChartBuilder Plot(XyChartPlotKind kind, string? title, double[] values)
	{
		ArgumentNullException.ThrowIfNull(values);
		var points = new List<XyChartPoint>(values.Length);
		foreach (var value in values)
		{
			points.Add(new XyChartPoint(value));
		}

		_document.Statements.Add(new XyChartPlot(kind) { Title = title, Points = points });
		return this;
	}
}
