// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/orchestrator.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/chartTitle.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/legend.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/plot/index.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/plot/barPlot.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/plot/linePlot.ts
// Upstream: packages/mermaid/src/diagrams/xychart/xychartRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// A laid out XY chart: the drawable elements <c>XYChartBuilder.build</c> returns, in the chart's <c>width</c> by
/// <c>height</c> view box, with the data labels <c>xychartRenderer.ts</c> adds to each group of bars.
/// </summary>
public sealed class XyChartLayout : DiagramLayout
{
	internal XyChartLayout(double width, double height, string? background, IReadOnlyList<XyChartShape> shapes)
		: base(width)
	{
		ViewBox = new SvgViewBox(0, 0, width, height);
		ChartWidth = width;
		ChartHeight = height;
		Background = background;
		Shapes = shapes;
	}

	/// <summary>A chart in the enhanced layout, whose <see cref="Shapes"/> are empty.</summary>
	internal XyChartLayout(double width, double height, bool useMaxWidth, XyChartDrawing enhanced)
		: base(width, useMaxWidth ? null : height)
	{
		ViewBox = new SvgViewBox(0, 0, width, height);
		ChartWidth = width;
		ChartHeight = height;
		Shapes = [];
		Enhanced = enhanced;
	}

	/// <summary>The chart in the enhanced layout, or <c>null</c> in mermaid.js's.</summary>
	internal XyChartDrawing? Enhanced { get; }

	internal double ChartWidth { get; }

	internal double ChartHeight { get; }

	/// <summary>The fill of the background rect, the theme's <c>xyChart.backgroundColor</c>.</summary>
	internal string? Background { get; }

	/// <summary>The drawable elements, in the order of the title, the plots, the legend, the x-axis and the y-axis.</summary>
	internal IReadOnlyList<XyChartShape> Shapes { get; }

	/// <summary>Each bar, by its animation id, as a <c>value</c> track grows it.</summary>
	internal IReadOnlyDictionary<string, BarGeometry> Bars { get; init; } = new Dictionary<string, BarGeometry>(StringComparer.Ordinal);
}

/// <summary>
/// A <c>DrawableElem</c>: the classes of the nested groups it goes in, and its rects, texts or paths. The data labels
/// are the texts the renderer adds to a group of rects when <c>showDataLabel</c> is set.
/// </summary>
internal sealed class XyChartShape(
	IReadOnlyList<string> groups,
	IReadOnlyList<XyChartRect> rects,
	IReadOnlyList<XyChartText> texts,
	IReadOnlyList<XyChartPath> paths,
	IReadOnlyList<XyChartDataLabel> dataLabels)
{
	public IReadOnlyList<string> Groups { get; } = groups;

	public IReadOnlyList<XyChartRect> Rects { get; } = rects;

	public IReadOnlyList<XyChartText> Texts { get; } = texts;

	public IReadOnlyList<XyChartPath> Paths { get; } = paths;

	public IReadOnlyList<XyChartDataLabel> DataLabels { get; } = dataLabels;

	public static XyChartShape OfRects(IReadOnlyList<string> groups, IReadOnlyList<XyChartRect> rects) => new(groups, rects, [], [], []);

	public static XyChartShape OfTexts(IReadOnlyList<string> groups, IReadOnlyList<XyChartText> texts) => new(groups, [], texts, [], []);

	public static XyChartShape OfPaths(IReadOnlyList<string> groups, IReadOnlyList<XyChartPath> paths) => new(groups, [], [], paths, []);

	public bool IsEmpty => Rects.Count == 0 && Texts.Count == 0 && Paths.Count == 0;

	/// <summary>
	/// The animation ids of a plot's parts: of each rect of a bar plot, or the one of a line plot, for its path and its
	/// labels. Empty for a shape that is no plot.
	/// </summary>
	public IReadOnlyList<string> Owners { get; init; } = [];

	public XyChartShape WithDataLabels(IReadOnlyList<XyChartDataLabel> dataLabels) => new(Groups, Rects, Texts, Paths, dataLabels) { Owners = Owners };

	public XyChartShape WithOwners(IReadOnlyList<string> owners) => new(Groups, Rects, Texts, Paths, DataLabels) { Owners = owners };
}

/// <summary>A <c>RectElem</c>.</summary>
internal sealed class XyChartRect(double x, double y, double width, double height, string? fill, string? stroke, double strokeWidth)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string? Fill { get; } = fill;

	public string? Stroke { get; } = stroke;

	public double StrokeWidth { get; } = strokeWidth;
}

/// <summary>
/// A <c>TextElem</c>: <see cref="Text"/> is the db's, with mermaid.js's entity placeholders, as the builder measures
/// it. <see cref="Shown"/> is what the SVG shows.
/// </summary>
internal sealed class XyChartText(string text, double x, double y, string? fill, double fontSize, double rotation, string verticalPos, string horizontalPos)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public string? Fill { get; } = fill;

	public double FontSize { get; } = fontSize;

	public double Rotation { get; } = rotation;

	/// <summary><c>top</c> or <c>middle</c>, which the renderer draws as <c>dominant-baseline</c> <c>text-before-edge</c> or <c>middle</c>.</summary>
	public string VerticalPos { get; } = verticalPos;

	/// <summary><c>left</c>, <c>center</c> or <c>right</c>, which the renderer draws as <c>text-anchor</c> <c>start</c>, <c>middle</c> or <c>end</c>.</summary>
	public string HorizontalPos { get; } = horizontalPos;

	public string Shown => XyChartText.ShownOf(Text);

	/// <summary>
	/// What the SVG shows of a db text: <c>sanitizeText</c>'s DOMPurify pass, which changes only a text with a tag, and
	/// mermaid.js's entity codes as the characters they name.
	/// </summary>
	internal static string ShownOf(string text) => text.Length == 0 ? text : Parsing.EntityCodes.Decode(Flowchart.FlowchartLabels.Sanitized(text));
}

/// <summary>A <c>PathElem</c>, with the points of its path for the boxes: two for a line, the defined points of a plot.</summary>
internal sealed class XyChartPath(string d, string? fill, string? stroke, double strokeWidth, IReadOnlyList<PathPoint> points)
{
	public string D { get; } = d;

	public string? Fill { get; } = fill;

	public string? Stroke { get; } = stroke;

	public double StrokeWidth { get; } = strokeWidth;

	public IReadOnlyList<PathPoint> Points { get; } = points;
}

/// <summary>A value text the renderer writes over a bar: <c>font-size</c> is in pixels.</summary>
internal sealed class XyChartDataLabel(string text, double x, double y, string anchor, string baseline, string? fill, double fontSize)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	/// <summary>The <c>text-anchor</c>.</summary>
	public string Anchor { get; } = anchor;

	/// <summary>The <c>dominant-baseline</c>.</summary>
	public string Baseline { get; } = baseline;

	public string? Fill { get; } = fill;

	public double FontSize { get; } = fontSize;
}

/// <summary>The resolved <c>XYChartAxisConfig</c>.</summary>
internal sealed class XyChartAxisSettings(
	bool showLabel,
	double labelFontSize,
	double labelPadding,
	bool showTitle,
	double titleFontSize,
	double titlePadding,
	bool showTick,
	double tickLength,
	double tickWidth,
	bool showAxisLine,
	double axisLineWidth,
	double labelRotation)
{
	public bool ShowLabel { get; } = showLabel;

	public double LabelFontSize { get; } = labelFontSize;

	public double LabelPadding { get; } = labelPadding;

	public bool ShowTitle { get; } = showTitle;

	public double TitleFontSize { get; } = titleFontSize;

	public double TitlePadding { get; } = titlePadding;

	public bool ShowTick { get; } = showTick;

	public double TickLength { get; } = tickLength;

	public double TickWidth { get; } = tickWidth;

	public bool ShowAxisLine { get; } = showAxisLine;

	public double AxisLineWidth { get; } = axisLineWidth;

	public double LabelRotation { get; } = labelRotation;

	public static XyChartAxisSettings From(XYChartAxisConfig c) =>
		new(
			c.ShowLabel ?? true,
			c.LabelFontSize ?? 14,
			c.LabelPadding ?? 5,
			c.ShowTitle ?? true,
			c.TitleFontSize ?? 16,
			c.TitlePadding ?? 5,
			c.ShowTick ?? true,
			c.TickLength ?? 5,
			c.TickWidth ?? 2,
			c.ShowAxisLine ?? true,
			c.AxisLineWidth ?? 2,
			c.LabelRotation ?? 0);
}

/// <summary>The colours of an axis: <c>AxisThemeConfig</c>.</summary>
internal sealed class XyChartAxisTheme(string? titleColor, string? labelColor, string? tickColor, string? axisLineColor)
{
	public string? TitleColor { get; } = titleColor;

	public string? LabelColor { get; } = labelColor;

	public string? TickColor { get; } = tickColor;

	public string? AxisLineColor { get; } = axisLineColor;
}

/// <summary>A mutable <c>BoundingRect</c>.</summary>
internal struct XyChartBounds
{
	public double X;
	public double Y;
	public double Width;
	public double Height;
}

/// <summary>
/// <c>TextDimensionCalculatorWithFont</c>: the client rect of a <c>tspan</c> of the text in a hidden group with the
/// font size, in the SVG's font. Chromium lays an advance out in 64ths of a pixel and rounds it up, and rounds the
/// ascent and the descent to whole pixels.
/// </summary>
internal sealed class XyChartTextMeasure(ITextMeasurer measurer, string family)
{
	public (double Width, double Height) Max(IEnumerable<string> texts, double fontSize)
	{
		double width = 0, height = 0;
		foreach (var text in texts)
		{
			var (w, h) = One(text, fontSize);
			width = Math.Max(width, w);
			height = Math.Max(height, h);
		}

		return (width, height);
	}

	private (double Width, double Height) One(string text, double fontSize)
	{
		var shown = Collapse(Measured(text));
		if (shown.Length == 0)
		{
			return (0, 0);
		}

		var metrics = measurer.Measure(shown, new FontSpec(family, fontSize));
		return (Math.Ceiling(metrics.Width * 64) / 64, Math.Floor(metrics.Ascent + 0.5) + Math.Floor(metrics.Descent + 0.5));
	}

	/// <summary>The text the builder measures: the db's, after <c>sanitizeText</c>, which keeps the entity placeholders.</summary>
	private static string Measured(string text) => Flowchart.FlowchartLabels.Sanitized(XyChartEntities.Encode(text));

	/// <summary>SVG text's white space: each run of space one space, and none at the ends.</summary>
	internal static string Collapse(string text) => string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
}

/// <summary>
/// <c>xychartDb.getDrawableElem</c> and <c>XYChartBuilder.build</c>: the chart's components are sized and placed by
/// the orchestrator, and give their drawable elements. The data labels of <c>xychartRenderer.ts</c> are added to each
/// group of rects.
/// </summary>
internal static class XyChartLayoutStep
{
	/// <summary>What mermaid.js throws when a data label's value is missing.</summary>
	internal const string MissingLabelMessage = "Cannot read properties of undefined (reading 'toString')";

	private static MermaidValue? DefaultTheme => MermaidValue.DefaultThemeVariables?["xyChart"];

	public static XyChartLayout Run(XyChartDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var measurer = context.TextMeasurer;
		var db = XyChartDb.From(document, config.XyChart.ChartOrientation);
		var c = config.XyChart;
		var family = config.ThemeVariables?["fontFamily"] is { Kind: MermaidValueKind.String } f ? f.String : (config.FontFamily ?? "").TrimEnd(';');
		var measure = new XyChartTextMeasure(measurer, family);
		var theme = new Theme(config.ThemeVariables?["xyChart"]);
		var palette = (theme.Get("plotColorPalette") ?? "").Split(',');
		for (var i = 0; i < palette.Length; i++)
		{
			palette[i] = palette[i].Trim();
		}

		var chart = new Chart
		{
			Width = c.Width ?? 700,
			Height = c.Height ?? 500,
			TitleFontSize = c.TitleFontSize ?? 20,
			TitlePadding = c.TitlePadding ?? 10,
			ShowTitle = c.ShowTitle ?? true,
			ShowLegend = c.ShowLegend ?? true,
			LegendFontSize = c.LegendFontSize ?? 14,
			LegendPadding = c.LegendPadding ?? 10,
			PlotReservedSpacePercent = c.PlotReservedSpacePercent ?? 50,
			Horizontal = db.Horizontal,
			Title = context.OwnTitle(db.Title) ?? "",
		};

		for (var i = 0; i < db.Plots.Count; i++)
		{
			var color = palette[i == 0 ? 0 : i % palette.Length];
			chart.Plots.Add(new Plot(db.Plots[i], color));
		}

		var xAxis = Axis(db.XAxis, XyChartAxisSettings.From(c.XAxis), new(theme.Get("xAxisTitleColor"), theme.Get("xAxisLabelColor"), theme.Get("xAxisTickColor"), theme.Get("xAxisLineColor")), measure);
		var yAxis = Axis(db.YAxis, XyChartAxisSettings.From(c.YAxis), new(theme.Get("yAxisTitleColor"), theme.Get("yAxisLabelColor"), theme.Get("yAxisTickColor"), theme.Get("yAxisLineColor")), measure);
		var title = new ChartTitle(measure, chart, theme.Get("titleColor"));
		var plot = new PlotArea(chart);
		var legend = new Legend(measure, chart, theme.Get("legendTextColor"));
		if (chart.Horizontal)
		{
			CalculateHorizontalSpace(chart, title, plot, legend, xAxis, yAxis);
		}
		else
		{
			CalculateVerticalSpace(chart, title, plot, legend, xAxis, yAxis);
		}

		var shapes = new List<XyChartShape>();
		shapes.AddRange(title.Drawables());
		shapes.AddRange(plot.Drawables(xAxis, yAxis));
		shapes.AddRange(legend.Drawables());
		shapes.AddRange(xAxis.Drawables());
		shapes.AddRange(yAxis.Drawables());

		if (c.ShowDataLabel ?? false)
		{
			var labelData = db.Plots[0].Data.ConvertAll(d => d.Value);
			var outside = c.ShowDataLabelOutsideBar ?? false;
			var labelColor = theme.Get("dataLabelColor");
			if (outside && theme.Get(ColorSchemeTheme.OutsideLabel) is { } onBackground && !Readable(labelColor, theme.Get("backgroundColor")))
			{
				labelColor = onBackground;
			}

			for (var i = 0; i < shapes.Count; i++)
			{
				if (shapes[i].Rects.Count > 0)
				{
					var labels = DataLabels(shapes[i].Rects, labelData, chart.Horizontal, outside, labelColor);
					shapes[i] = shapes[i].WithDataLabels(labels);
				}
			}
		}

		return new XyChartLayout(chart.Width, chart.Height, theme.Get("backgroundColor"), shapes) { Bars = plot.Bars };
	}

	private static bool Readable(string? color, string? background) =>
		color is not null && background is not null
		&& Khroma.TryRgba(color, out var r, out var g, out var b, out _) && Khroma.TryRgba(background, out var r2, out var g2, out var b2, out _)
		&& SchemeColor.Contrast(SchemeColor.FromRgb(r, g, b), SchemeColor.FromRgb(r2, g2, b2)) >= DiagramTones.TextContrast;

	private static XyChartDrawnAxis Axis(XyChartDbAxis data, XyChartAxisSettings settings, XyChartAxisTheme theme, XyChartTextMeasure measure) =>
		data.Categories is { } categories
			? new XyChartBandAxis(settings, theme, categories, data.Title, measure)
			: new XyChartLinearAxis(settings, theme, data.Min, data.Max, data.Title, measure);

	/// <summary><c>Orchestrator.calculateVerticalSpace</c>.</summary>
	private static void CalculateVerticalSpace(Chart chart, ChartTitle title, PlotArea plot, Legend legend, XyChartDrawnAxis xAxis, XyChartDrawnAxis yAxis)
	{
		var availableWidth = chart.Width;
		var availableHeight = chart.Height;
		var chartWidth = Math.Floor(availableWidth * chart.PlotReservedSpacePercent / 100);
		var chartHeight = Math.Floor(availableHeight * chart.PlotReservedSpacePercent / 100);
		var spaceUsed = plot.CalculateSpace(chartWidth, chartHeight);
		availableWidth -= spaceUsed.Width;
		availableHeight -= spaceUsed.Height;
		spaceUsed = title.CalculateSpace(chart.Width, availableHeight);
		var plotY = spaceUsed.Height;
		availableHeight -= spaceUsed.Height;
		xAxis.SetAxisPosition("bottom");
		spaceUsed = xAxis.CalculateSpace(availableWidth, availableHeight);
		availableHeight -= spaceUsed.Height;
		yAxis.SetAxisPosition("left");
		spaceUsed = yAxis.CalculateSpace(availableWidth, availableHeight);
		var plotX = spaceUsed.Width;
		availableWidth -= spaceUsed.Width;
		var legendSpace = legend.CalculateSpace(availableWidth, chartHeight);
		availableWidth -= legendSpace.Width;
		if (availableWidth > 0)
		{
			chartWidth += availableWidth;
		}

		if (availableHeight > 0)
		{
			chartHeight += availableHeight;
		}

		plot.CalculateSpace(chartWidth, chartHeight);
		plot.SetBoundingBoxXY(plotX, plotY);
		title.AlignTo(plotX, plotX + chartWidth);
		legend.SetBoundingBoxXY(plotX + chartWidth, plotY + Math.Max((chartHeight - legendSpace.Height) / 2, 0));
		xAxis.SetRange(plotX, plotX + chartWidth);
		xAxis.SetBoundingBoxXY(plotX, plotY + chartHeight);
		yAxis.SetRange(plotY, plotY + chartHeight);
		yAxis.SetBoundingBoxXY(0, plotY);
		if (chart.Plots.Exists(p => p.Kind == XyChartPlotKind.Bar))
		{
			xAxis.RecalculateOuterPaddingToDrawBar();
		}
	}

	/// <summary><c>Orchestrator.calculateHorizontalSpace</c>.</summary>
	private static void CalculateHorizontalSpace(Chart chart, ChartTitle title, PlotArea plot, Legend legend, XyChartDrawnAxis xAxis, XyChartDrawnAxis yAxis)
	{
		var availableWidth = chart.Width;
		var availableHeight = chart.Height;
		var chartWidth = Math.Floor(availableWidth * chart.PlotReservedSpacePercent / 100);
		var chartHeight = Math.Floor(availableHeight * chart.PlotReservedSpacePercent / 100);
		var spaceUsed = plot.CalculateSpace(chartWidth, chartHeight);
		availableWidth -= spaceUsed.Width;
		availableHeight -= spaceUsed.Height;
		spaceUsed = title.CalculateSpace(chart.Width, availableHeight);
		var titleYEnd = spaceUsed.Height;
		availableHeight -= spaceUsed.Height;
		xAxis.SetAxisPosition("left");
		spaceUsed = xAxis.CalculateSpace(availableWidth, availableHeight);
		availableWidth -= spaceUsed.Width;
		var plotX = spaceUsed.Width;
		yAxis.SetAxisPosition("top");
		spaceUsed = yAxis.CalculateSpace(availableWidth, availableHeight);
		availableHeight -= spaceUsed.Height;
		var plotY = titleYEnd + spaceUsed.Height;
		var legendSpace = legend.CalculateSpace(availableWidth, chartHeight);
		availableWidth -= legendSpace.Width;
		if (availableWidth > 0)
		{
			chartWidth += availableWidth;
		}

		if (availableHeight > 0)
		{
			chartHeight += availableHeight;
		}

		plot.CalculateSpace(chartWidth, chartHeight);
		plot.SetBoundingBoxXY(plotX, plotY);
		title.AlignTo(plotX, plotX + chartWidth);
		legend.SetBoundingBoxXY(plotX + chartWidth, plotY + Math.Max((chartHeight - legendSpace.Height) / 2, 0));
		yAxis.SetRange(plotX, plotX + chartWidth);
		yAxis.SetBoundingBoxXY(plotX, titleYEnd);
		xAxis.SetRange(plotY, plotY + chartHeight);
		xAxis.SetBoundingBoxXY(0, plotY);
		if (chart.Plots.Exists(p => p.Kind == XyChartPlotKind.Bar))
		{
			xAxis.RecalculateOuterPaddingToDrawBar();
		}
	}

	/// <summary>
	/// The value texts <c>xychartRenderer.ts</c> writes over each rect of a group, with the values of the first plot:
	/// one font size for the group, the largest whole size, down from a guess, at which every label fits its bar when
	/// a character is 0.7 of the size wide.
	/// </summary>
	private static List<XyChartDataLabel> DataLabels(IReadOnlyList<XyChartRect> rects, List<double?> labelData, bool horizontal, bool outside, string? fill)
	{
		var items = new List<(XyChartRect Data, string Label)>();
		for (var i = 0; i < rects.Count; i++)
		{
			if (i >= labelData.Count || labelData[i] is not { } value)
			{
				throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, MissingLabelMessage, 0, 0));
			}

			var data = rects[i];
			if (data.Width > 0 && data.Height > 0)
			{
				items.Add((data, JsNumber.ToString(value)));
			}
		}

		var labels = new List<XyChartDataLabel>(items.Count);
		var sizes = new List<double>(items.Count);
		if (horizontal)
		{
			const double rightMargin = 10;
			static bool Fits(XyChartRect data, string label, double fontSize) => fontSize * label.Length * 0.7 <= data.Width - rightMargin;
			foreach (var (data, label) in items)
			{
				var fontSize = data.Height * 0.7;
				while (!Fits(data, label, fontSize) && fontSize > 0)
				{
					fontSize -= 1;
				}

				sizes.Add(fontSize);
			}

			var size = sizes.Count == 0 ? double.PositiveInfinity : Math.Floor(Smallest(sizes));
			foreach (var (data, label) in items)
			{
				var x = outside ? data.X + data.Width + rightMargin : data.X + data.Width - rightMargin;
				labels.Add(new XyChartDataLabel(label, x, data.Y + (data.Height / 2), outside ? "start" : "end", "middle", fill, size));
			}
		}
		else
		{
			const double yOffset = 10;
			static bool Fits(XyChartRect data, string label, double fontSize)
			{
				var textWidth = fontSize * label.Length * 0.7;
				var centerX = data.X + (data.Width / 2);
				var leftEdge = centerX - (textWidth / 2);
				var rightEdge = centerX + (textWidth / 2);
				var horizontalFits = leftEdge >= data.X && rightEdge <= data.X + data.Width;
				var verticalFits = data.Y + yOffset + fontSize <= data.Y + data.Height;
				return horizontalFits && verticalFits;
			}

			foreach (var (data, label) in items)
			{
				var fontSize = data.Width / (label.Length * 0.7);
				while (!Fits(data, label, fontSize) && fontSize > 0)
				{
					fontSize -= 1;
				}

				sizes.Add(fontSize);
			}

			var size = sizes.Count == 0 ? double.PositiveInfinity : Math.Floor(Smallest(sizes));
			foreach (var (data, label) in items)
			{
				var y = outside ? data.Y - yOffset : data.Y + yOffset;
				labels.Add(new XyChartDataLabel(label, data.X + (data.Width / 2), y, "middle", outside ? "auto" : "hanging", fill, size));
			}
		}

		return labels;
	}

	/// <summary>The smallest size, or NaN when a size is NaN.</summary>
	private static double Smallest(List<double> sizes)
	{
		var smallest = sizes[0];
		for (var i = 1; i < sizes.Count && !double.IsNaN(smallest); i++)
		{
			if (sizes[i] < smallest || double.IsNaN(sizes[i]))
			{
				smallest = sizes[i];
			}
		}

		return smallest;
	}

	/// <summary>The chart config and data the components share.</summary>
	private sealed class Chart
	{
		public double Width { get; init; }

		public double Height { get; init; }

		public double TitleFontSize { get; init; }

		public double TitlePadding { get; init; }

		public bool ShowTitle { get; init; }

		public bool ShowLegend { get; init; }

		public double LegendFontSize { get; init; }

		public double LegendPadding { get; init; }

		public double PlotReservedSpacePercent { get; init; }

		public bool Horizontal { get; init; }

		public required string Title { get; init; }

		public List<Plot> Plots { get; } = [];
	}

	/// <summary>A plot of the chart data, with its colour from the palette.</summary>
	private sealed class Plot(XyChartDbPlot data, string color)
	{
		public XyChartDbPlot Data { get; } = data;

		public string Color { get; } = color;

		public XyChartPlotKind Kind => Data.Kind;
	}

	/// <summary><c>ChartTitle</c>.</summary>
	private sealed class ChartTitle(XyChartTextMeasure measure, Chart chart, string? color)
	{
		private XyChartBounds _rect;
		private double _titleWidth;
		private bool _show;

		public (double Width, double Height) CalculateSpace(double width, double height)
		{
			var dimension = measure.Max([chart.Title], chart.TitleFontSize);
			var widthRequired = Math.Max(dimension.Width, width);
			var heightRequired = dimension.Height + (2 * chart.TitlePadding);
			if (heightRequired <= height && chart.ShowTitle && chart.Title.Length > 0)
			{
				_rect.Width = widthRequired;
				_rect.Height = heightRequired;
				_titleWidth = dimension.Width;
				_show = true;
			}

			return (_rect.Width, _rect.Height);
		}

		public void AlignTo(double start, double end)
		{
			var halfWidth = Math.Min(_titleWidth, chart.Width) / 2;
			var center = Math.Min(Math.Max((start + end) / 2, halfWidth), chart.Width - halfWidth);
			_rect.X = center - halfWidth;
			_rect.Width = halfWidth * 2;
		}

		public List<XyChartShape> Drawables()
		{
			var shapes = new List<XyChartShape>();
			if (_show)
			{
				shapes.Add(XyChartShape.OfTexts(
					["chart-title"],
					[new XyChartText(chart.Title, _rect.X + (_rect.Width / 2), _rect.Y + (_rect.Height / 2), color, chart.TitleFontSize, 0, "middle", "center")]));
			}

			return shapes;
		}
	}

	/// <summary><c>ChartLegend</c>.</summary>
	private sealed class Legend(XyChartTextMeasure measure, Chart chart, string? textColor)
	{
		private XyChartBounds _rect;
		private List<Plot> _visible = [];

		private double MarkerSize => chart.LegendFontSize * 0.75;

		private double MarkerSpacing => chart.LegendFontSize * 0.35;

		private double ItemSpacing => chart.LegendFontSize * 0.5;

		public void SetBoundingBoxXY(double x, double y)
		{
			_rect.X = x;
			_rect.Y = y;
		}

		public (double Width, double Height) CalculateSpace(double width, double height)
		{
			_visible = chart.ShowLegend ? chart.Plots.FindAll(p => p.Data.Title.Length > 0) : [];
			if (_visible.Count == 0)
			{
				_rect.Width = 0;
				_rect.Height = 0;
				return (0, 0);
			}

			var fontSize = chart.LegendFontSize;
			var titles = new string[_visible.Count];
			for (var i = 0; i < _visible.Count; i++)
			{
				titles[i] = _visible[i].Data.Title;
			}

			var text = measure.Max(titles, fontSize);
			var widthRequired = (chart.LegendPadding * 2) + MarkerSize + MarkerSpacing + text.Width;
			var heightRequired = (chart.LegendPadding * 2) + (_visible.Count * fontSize) + ((_visible.Count - 1) * ItemSpacing);
			if (widthRequired <= width && heightRequired <= height)
			{
				_rect.Width = widthRequired;
				_rect.Height = heightRequired;
			}
			else
			{
				_visible = [];
				_rect.Width = 0;
				_rect.Height = 0;
			}

			return (_rect.Width, _rect.Height);
		}

		public IEnumerable<XyChartShape> Drawables()
		{
			if (_visible.Count == 0)
			{
				return [];
			}

			var fontSize = chart.LegendFontSize;
			var markerSize = MarkerSize;
			var rowHeight = fontSize + ItemSpacing;
			var startX = _rect.X + chart.LegendPadding;
			var startY = _rect.Y + chart.LegendPadding;
			var bars = new List<XyChartRect>();
			var lines = new List<XyChartPath>();
			var texts = new List<XyChartText>();
			for (var i = 0; i < _visible.Count; i++)
			{
				var plot = _visible[i];
				if (plot.Kind == XyChartPlotKind.Bar)
				{
					bars.Add(new XyChartRect(startX, startY + (i * rowHeight), markerSize, markerSize, plot.Color, plot.Color, 0));
				}
				else
				{
					var markerY = startY + (i * rowHeight) + (markerSize / 2);
					lines.Add(XyChartDrawnAxis.Line(startX, markerY, startX + markerSize, markerY, "", plot.Color, 2));
				}

				texts.Add(new XyChartText(plot.Data.Title, startX + markerSize + MarkerSpacing, startY + (i * rowHeight) + (markerSize / 2), textColor, fontSize, 0, "middle", "left"));
			}

			return [XyChartShape.OfRects(["legend", "markers"], bars), XyChartShape.OfPaths(["legend", "markers"], lines), XyChartShape.OfTexts(["legend", "label"], texts)];
		}
	}

	/// <summary><c>BasePlot</c>, with <c>LinePlot</c> and <c>BarPlot</c>.</summary>
	private sealed class PlotArea(Chart chart)
	{
		private XyChartBounds _rect;

		public Dictionary<string, BarGeometry> Bars { get; } = new(StringComparer.Ordinal);

		public (double Width, double Height) CalculateSpace(double width, double height)
		{
			_rect.Width = width;
			_rect.Height = height;
			return (width, height);
		}

		public void SetBoundingBoxXY(double x, double y)
		{
			_rect.X = x;
			_rect.Y = y;
		}

		public List<XyChartShape> Drawables(XyChartDrawnAxis xAxis, XyChartDrawnAxis yAxis)
		{
			var drawn = new List<XyChartShape>();
			var (bars, lines) = (0, 0);
			for (var i = 0; i < chart.Plots.Count; i++)
			{
				var plot = chart.Plots[i];
				var finalData = plot.Data.Data.ConvertAll(d => (X: xAxis.ScaleCategory(d.Category), Y: yAxis.ScaleNumber(d.Value)));
				if (plot.Kind == XyChartPlotKind.Line)
				{
					var owner = XyChartAnimation.LineId(lines++);
					foreach (var shape in Line(plot, finalData, i))
					{
						drawn.Add(shape.WithOwners([owner]));
					}
				}
				else
				{
					var shape = Bar(plot, finalData, xAxis, i);
					var owners = new List<string>(shape.Rects.Count);
					for (var k = 0; k < shape.Rects.Count; k++)
					{
						var id = XyChartAnimation.BarId(bars++);
						owners.Add(id);
						var rect = shape.Rects[k];
						if (plot.Data.Data[k].Value is { } value)
						{
							Bars[id] = chart.Horizontal
								? new BarGeometry(rect.Y + (rect.Height / 2), rect.Height, true, _rect.X, _rect.X + _rect.Width, v => yAxis.ScaleNumber(v), plot.Color, value)
								: new BarGeometry(rect.X + (rect.Width / 2), rect.Width, false, _rect.Y + _rect.Height, _rect.Y, v => yAxis.ScaleNumber(v), plot.Color, value);
						}
					}

					drawn.Add(shape.WithOwners(owners));
				}
			}

			return drawn;
		}

		private List<XyChartShape> Line(Plot plot, List<(double X, double Y)> finalData, int index)
		{
			var shapes = new List<XyChartShape>();
			if (finalData.Count == 0)
			{
				return shapes;
			}

			var points = new List<PathPoint>(finalData.Count);
			foreach (var (px, py) in finalData)
			{
				var point = chart.Horizontal ? new PathPoint(py, px) : new PathPoint(px, py);
				if (double.IsNaN(point.X) || double.IsNaN(point.Y))
				{
					break;
				}

				points.Add(point);
			}

			var d = CurveWriter.ToString(Curve.Linear, [.. points]);
			shapes.Add(XyChartShape.OfPaths(["plot", $"line-plot-{index}"], [new XyChartPath(d, null, plot.Color, 2, points)]));
			if (plot.Data.PointLabels is { Count: > 0 } pointLabels)
			{
				var texts = new List<XyChartText>();
				for (var i = 0; i < finalData.Count; i++)
				{
					var label = i < pointLabels.Count ? pointLabels[i] : "";
					if (label.Length == 0)
					{
						continue;
					}

					var (px, py) = finalData[i];
					texts.Add(chart.Horizontal
						? new XyChartText(label, py + 10, px, plot.Color, 12, 0, "middle", "left")
						: new XyChartText(label, px, py - 10, plot.Color, 12, 0, "middle", "center"));
				}

				if (texts.Count > 0)
				{
					shapes.Add(XyChartShape.OfTexts(["plot", $"line-plot-{index}", "labels"], texts));
				}
			}

			return shapes;
		}

		private XyChartShape Bar(Plot plot, List<(double X, double Y)> finalData, XyChartDrawnAxis xAxis, int index)
		{
			var barWidth = Math.Min(xAxis.OuterPadding * 2, xAxis.TickDistance()) * (1 - 0.05);
			var half = barWidth / 2;
			var rects = finalData.ConvertAll(data => chart.Horizontal
				? new XyChartRect(_rect.X, data.X - half, data.Y - _rect.X, barWidth, plot.Color, plot.Color, 0)
				: new XyChartRect(data.X - half, data.Y, barWidth, _rect.Y + _rect.Height - data.Y, plot.Color, plot.Color, 0));
			return XyChartShape.OfRects(["plot", $"bar-plot-{index}"], rects);
		}
	}

	/// <summary>
	/// <c>getChartDefaultThemeConfig</c>: the default theme's <c>xyChart</c> variables, under the drawn theme's.
	/// </summary>
	private readonly struct Theme(MermaidValue? applied)
	{
		public string? Get(string name) => Text(applied?[name]) ?? Text(DefaultTheme?[name]);

		private static string? Text(MermaidValue? value)
		{
			if (value is null)
			{
				return null;
			}

			return value.Kind switch
			{
				MermaidValueKind.String => value.String,
				MermaidValueKind.Number => JsNumber.ToString(value.Number),
				_ => null,
			};
		}
	}
}

/// <summary>mermaid.js's <c>encodeEntities</c> of <c>/#\w+;/g</c>: <c>#123;</c> becomes <c>ﬂ°°123¶ß</c> and <c>#name;</c> becomes <c>ﬂ°name¶ß</c>.</summary>
internal static class XyChartEntities
{
	public static string Encode(string text)
	{
		var hash = text.IndexOf('#', StringComparison.Ordinal);
		if (hash < 0)
		{
			return text;
		}

		var output = new System.Text.StringBuilder(text.Length + 8);
		output.Append(text, 0, hash);
		var i = hash;
		while (i < text.Length)
		{
			var end = i + 1;
			while (text[i] == '#' && end < text.Length && (char.IsAsciiLetterOrDigit(text[end]) || text[end] == '_'))
			{
				end++;
			}

			if (text[i] == '#' && end > i + 1 && end < text.Length && text[end] == ';')
			{
				var inner = text.AsSpan(i + 1, end - i - 1);
				output.Append(inner.ContainsAnyExceptInRange('0', '9') ? "ﬂ°" : "ﬂ°°").Append(inner).Append("¶ß");
				i = end + 1;
			}
			else
			{
				output.Append(text[i]);
				i++;
			}
		}

		return output.ToString();
	}
}
