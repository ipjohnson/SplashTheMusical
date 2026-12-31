using SplashTheMusical.Diagrams.State;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// The port of <c>xychartDb.ts</c>'s <c>getXYChartData</c> and <c>getChartConfig().chartOrientation</c>: the statements
/// of an <see cref="XyChartDocument"/> run in order, as the grammar's actions call the db. Text is trimmed, before
/// <c>sanitizeText</c>.
/// </summary>
internal sealed class XyChartDb
{
	private bool _hasSetXAxis;
	private bool _hasSetYAxis;

	private XyChartDb() { }

	/// <summary>The trimmed title, or empty.</summary>
	public string Title { get; private set; } = "";

	/// <summary>Whether the chart is horizontal: as the header says, or as <c>xyChart.chartOrientation</c> says when it says nothing.</summary>
	public bool Horizontal { get; private set; }

	public XyChartDbAxis XAxis { get; private set; } = XyChartDbAxis.Band("", []);

	public XyChartDbAxis YAxis { get; private set; } = XyChartDbAxis.Linear("", double.PositiveInfinity, double.NegativeInfinity);

	public List<XyChartDbPlot> Plots { get; } = [];

	/// <param name="chartOrientation">The <c>xyChart.chartOrientation</c> of the config the chart is drawn with.</param>
	public static XyChartDb From(XyChartDocument document, string? chartOrientation)
	{
		ArgumentNullException.ThrowIfNull(document);
		var db = new XyChartDb
		{
			Title = Trim(document.DiagramTitle),
			Horizontal = document.Orientation is { } orientation
				? orientation == XyChartOrientation.Horizontal
				: chartOrientation == "horizontal",
		};
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case XyChartAxis { Axis: XyChartAxisKind.X } axis:
					if (axis.Categories is { } categories)
					{
						var trimmed = new List<string>(categories.Count);
						foreach (var category in categories)
						{
							trimmed.Add(Trim(category));
						}

						db.XAxis = XyChartDbAxis.Band(db.XAxis.Title, trimmed);
						db._hasSetXAxis = true;
					}
					else if (axis.Range is { } range)
					{
						db.SetXAxisRange(range.Min, range.Max);
					}

					db.XAxis = db.XAxis.WithTitle(Trim(axis.Title));
					break;
				case XyChartAxis axis:
					if (axis.Range is { } yRange)
					{
						db.YAxis = XyChartDbAxis.Linear(db.YAxis.Title, yRange.Min, yRange.Max);
						db._hasSetYAxis = true;
					}

					db.YAxis = db.YAxis.WithTitle(Trim(axis.Title));
					break;
				case XyChartPlot plot:
					db.AddPlot(plot);
					break;
			}
		}

		return db;
	}

	private void SetXAxisRange(double min, double max)
	{
		XAxis = XyChartDbAxis.Linear(XAxis.Title, min, max);
		_hasSetXAxis = true;
	}

	/// <summary><c>setLineData</c> and <c>setBarData</c>, through <c>transformDataWithoutCategory</c>.</summary>
	private void AddPlot(XyChartPlot plot)
	{
		var data = plot.Points.ConvertAll(p => p.Value);
		var values = new List<(string Category, double? Value)>();
		if (data.Count > 0)
		{
			if (!_hasSetXAxis)
			{
				var previousMin = XAxis.Categories is null ? XAxis.Min : double.PositiveInfinity;
				var previousMax = XAxis.Categories is null ? XAxis.Max : double.NegativeInfinity;
				SetXAxisRange(Math.Min(previousMin, 1), Math.Max(previousMax, data.Count));
			}

			if (XAxis.Categories is { } categories && data.Count > categories.Count)
			{
				data = data.GetRange(0, categories.Count);
			}

			if (!_hasSetYAxis)
			{
				var min = double.PositiveInfinity;
				var max = double.NegativeInfinity;
				foreach (var value in data)
				{
					min = Math.Min(min, value);
					max = Math.Max(max, value);
				}

				var previousMin = YAxis.Categories is null ? YAxis.Min : double.PositiveInfinity;
				var previousMax = YAxis.Categories is null ? YAxis.Max : double.NegativeInfinity;
				YAxis = XyChartDbAxis.Linear(YAxis.Title, Math.Min(previousMin, min), Math.Max(previousMax, max));
			}

			if (XAxis.Categories is { } band)
			{
				for (var i = 0; i < band.Count; i++)
				{
					values.Add((band[i], i < data.Count ? data[i] : null));
				}
			}
			else if (data.Count == 1)
			{
				values.Add((JsNumber.ToString(XAxis.Min), data[0]));
			}
			else
			{
				var step = (XAxis.Max - XAxis.Min) / (data.Count - 1);
				for (var i = 0; i < data.Count; i++)
				{
					values.Add((JsNumber.ToString(XAxis.Min + (i * step)), data[i]));
				}
			}
		}

		List<string>? labels = null;
		if (plot.Kind == XyChartPlotKind.Line && plot.Points.Exists(p => Trim(p.Label).Length > 0))
		{
			labels = plot.Points.ConvertAll(p => Trim(p.Label));
		}

		Plots.Add(new XyChartDbPlot(plot.Kind, Trim(plot.Title), values, labels));
	}

	private static string Trim(string? text) => text is null ? "" : StateLexer.Trim(text).ToString();
}

/// <summary>
/// An axis of the db: a band axis with its categories, or a linear one with its range, which starts at infinity and
/// minus infinity until data sets it.
/// </summary>
internal sealed class XyChartDbAxis(string title, List<string>? categories, double min, double max)
{
	public string Title { get; } = title;

	public List<string>? Categories { get; } = categories;

	public double Min { get; } = min;

	public double Max { get; } = max;

	public static XyChartDbAxis Band(string title, List<string> categories) => new(title, categories, 0, 0);

	public static XyChartDbAxis Linear(string title, double min, double max) => new(title, null, min, max);

	public XyChartDbAxis WithTitle(string title) => new(title, Categories, Min, Max);
}

/// <summary>
/// A plot of the db: its kind, trimmed title, the category and value of each point, which is <c>null</c> where a band
/// axis has more categories than the plot has values, and the labels of a line plot that has one.
/// </summary>
internal sealed class XyChartDbPlot(XyChartPlotKind kind, string title, List<(string Category, double? Value)> data, List<string>? pointLabels)
{
	public XyChartPlotKind Kind { get; } = kind;

	public string Title { get; } = title;

	public List<(string Category, double? Value)> Data { get; } = data;

	public List<string>? PointLabels { get; } = pointLabels;
}
