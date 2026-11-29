// Upstream: packages/mermaid/src/diagrams/quadrant-chart/quadrantBuilder.ts
// Upstream: packages/mermaid/src/diagrams/quadrant-chart/quadrantRenderer.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// A laid out quadrant chart: what <c>QuadrantBuilder.build</c> returns, in the chart's <c>chartWidth</c> by
/// <c>chartHeight</c> view box. The points are in the builder's order, the last point of the source first.
/// </summary>
public sealed class QuadrantLayout : DiagramLayout
{
	internal QuadrantLayout(
		double width,
		double height,
		bool useMaxWidth,
		IReadOnlyList<QuadrantArea> quadrants,
		IReadOnlyList<QuadrantLine> borderLines,
		IReadOnlyList<QuadrantText> axisLabels,
		IReadOnlyList<QuadrantDot> points,
		QuadrantText? title)
		: base(width, useMaxWidth ? null : height)
	{
		ViewBox = new SvgViewBox(0, 0, width, height);
		Quadrants = quadrants;
		BorderLines = borderLines;
		AxisLabels = axisLabels;
		Points = points;
		Title = title;
	}

	/// <summary>Quadrants 1 to 4: the top right, the top left, the bottom left and the bottom right.</summary>
	internal IReadOnlyList<QuadrantArea> Quadrants { get; }

	/// <summary>The four outer borders, then the vertical and the horizontal inner border.</summary>
	internal IReadOnlyList<QuadrantLine> BorderLines { get; }

	/// <summary>The axis labels that have text: the x axis's left and right, then the y axis's bottom and top.</summary>
	internal IReadOnlyList<QuadrantText> AxisLabels { get; }

	internal IReadOnlyList<QuadrantDot> Points { get; }

	internal QuadrantText? Title { get; }
}

/// <summary>
/// A <c>QuadrantTextType</c>: a text drawn at <see cref="X"/>, <see cref="Y"/>, turned by <see cref="Rotation"/>
/// degrees. <see cref="Text"/> is what the SVG shows.
/// </summary>
/// <param name="Start">Whether <c>verticalPos</c> is <c>left</c>, which the renderer draws with <c>text-anchor: start</c> rather than <c>middle</c>.</param>
/// <param name="Hanging">Whether <c>horizontalPos</c> is <c>top</c>, which the renderer draws with <c>dominant-baseline: hanging</c> rather than <c>middle</c>.</param>
internal sealed record QuadrantText(string Text, string? Fill, double X, double Y, double FontSize, bool Start, bool Hanging, double Rotation);

/// <summary>A <c>QuadrantQuadrantsType</c>: one quadrant's rect and its text.</summary>
internal sealed record QuadrantArea(double X, double Y, double Width, double Height, string? Fill, QuadrantText Text);

/// <summary>A <c>QuadrantLineType</c>.</summary>
internal sealed record QuadrantLine(double X1, double Y1, double X2, double Y2, string? Stroke, double StrokeWidth);

/// <summary>A <c>QuadrantPointType</c>: a point's circle and its text.</summary>
internal sealed record QuadrantDot(double X, double Y, double Radius, string? Fill, string? Stroke, string StrokeWidth, QuadrantText Text);

/// <summary>
/// <c>quadrantDb.getQuadrantData</c> and <c>QuadrantBuilder.build</c>: the builder takes the <c>quadrantChart</c>
/// config and the theme's quadrant variables, and places the quadrants, the borders, the axis labels, the points and
/// the title in the chart.
/// </summary>
internal static class QuadrantLayoutStep
{
	public static QuadrantLayout Run(QuadrantDocument document, MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(config);
		var db = QuadrantDb.From(document);
		var c = config.QuadrantChart;
		var theme = new Theme(config);
		var chartWidth = c.ChartWidth ?? 500;
		var chartHeight = c.ChartHeight ?? 500;
		var titlePadding = c.TitlePadding ?? 10;
		var titleFontSize = c.TitleFontSize ?? 20;
		var quadrantPadding = c.QuadrantPadding ?? 5;
		var xAxisLabelPadding = c.XAxisLabelPadding ?? 5;
		var yAxisLabelPadding = c.YAxisLabelPadding ?? 5;
		var xAxisLabelFontSize = c.XAxisLabelFontSize ?? 16;
		var yAxisLabelFontSize = c.YAxisLabelFontSize ?? 16;
		var quadrantLabelFontSize = c.QuadrantLabelFontSize ?? 16;
		var quadrantTextTopPadding = c.QuadrantTextTopPadding ?? 5;
		var pointTextPadding = c.PointTextPadding ?? 5;
		var pointLabelFontSize = c.PointLabelFontSize ?? 12;
		var pointRadius = c.PointRadius ?? 5;
		var yAxisPosition = c.YAxisPosition ?? "left";
		var internalWidth = c.QuadrantInternalBorderStrokeWidth ?? 1;
		var externalWidth = c.QuadrantExternalBorderStrokeWidth ?? 2;

		var title = Shown(db.Title);
		var xLeft = Shown(db.XAxisLeft);
		var xRight = Shown(db.XAxisRight);
		var yBottom = Shown(db.YAxisBottom);
		var yTop = Shown(db.YAxisTop);
		var showXAxis = xLeft.Length > 0 || xRight.Length > 0;
		var showYAxis = yTop.Length > 0 || yBottom.Length > 0;
		var showTitle = title.Length > 0;
		var xAxisPosition = db.Points.Count > 0 ? "bottom" : c.XAxisPosition ?? "top";

		// calculateSpace
		var xAxisSpace = (xAxisLabelPadding * 2) + xAxisLabelFontSize;
		var xAxisTop = xAxisPosition == "top" && showXAxis ? xAxisSpace : 0;
		var xAxisBottom = xAxisPosition == "bottom" && showXAxis ? xAxisSpace : 0;
		var yAxisSpace = (yAxisLabelPadding * 2) + yAxisLabelFontSize;
		var yAxisLeft = yAxisPosition == "left" && showYAxis ? yAxisSpace : 0;
		var yAxisRight = yAxisPosition == "right" && showYAxis ? yAxisSpace : 0;
		var titleTop = showTitle ? titleFontSize + (titlePadding * 2) : 0;
		var left = quadrantPadding + yAxisLeft;
		var top = quadrantPadding + xAxisTop + titleTop;
		var width = chartWidth - (quadrantPadding * 2) - yAxisLeft - yAxisRight;
		var height = chartHeight - (quadrantPadding * 2) - xAxisTop - xAxisBottom - titleTop;
		var halfWidth = width / 2;
		var halfHeight = height / 2;

		// getQuadrantPoints
		var points = new List<QuadrantDot>(db.Points.Count);
		foreach (var point in db.Points)
		{
			var styles = point.Styles;
			var classStyles = db.Classes.GetValueOrDefault(point.ClassName);
			var x = Scale(left, width + left, Number(point.X));
			var y = Scale(height + top, top, Number(point.Y));
			var text = new QuadrantText(Shown(point.Text), theme.Get("quadrantPointTextFill"), x, y + pointTextPadding, pointLabelFontSize, false, true, 0);
			points.Add(new QuadrantDot(
				x,
				y,
				styles.Radius ?? classStyles?.Radius ?? pointRadius,
				styles.Color ?? classStyles?.Color ?? theme.Get("quadrantPointFill"),
				styles.StrokeColor ?? classStyles?.StrokeColor ?? theme.Get("quadrantPointFill"),
				styles.StrokeWidth ?? classStyles?.StrokeWidth ?? "0px",
				text));
		}

		// getQuadrants
		var quadrants = new List<QuadrantArea>(4);
		(double X, double Y)[] corners = [(left + halfWidth, top), (left, top), (left, top + halfHeight), (left + halfWidth, top + halfHeight)];
		for (var i = 0; i < 4; i++)
		{
			var (x, y) = corners[i];
			var number = (i + 1).ToString(CultureInfo.InvariantCulture);
			var hanging = db.Points.Count > 0;
			var text = new QuadrantText(
				Shown(db.Quadrants[i]),
				theme.Get("quadrant" + number + "TextFill"),
				x + (halfWidth / 2),
				hanging ? y + quadrantTextTopPadding : y + (halfHeight / 2),
				quadrantLabelFontSize,
				false,
				hanging,
				0);
			quadrants.Add(new QuadrantArea(x, y, halfWidth, halfHeight, theme.Get("quadrant" + number + "Fill"), text));
		}

		// getAxisLabels
		var axisLabels = new List<QuadrantText>(4);
		var xInMiddle = xRight.Length > 0;
		var yInMiddle = yTop.Length > 0;
		var xAxisY = xAxisPosition == "top" ? xAxisLabelPadding + titleTop : xAxisLabelPadding + top + height + quadrantPadding;
		var yAxisX = yAxisPosition == "left" ? yAxisLabelPadding : yAxisLabelPadding + left + width + quadrantPadding;
		var xFill = theme.Get("quadrantXAxisTextFill");
		var yFill = theme.Get("quadrantYAxisTextFill");
		if (xLeft.Length > 0 && showXAxis)
		{
			axisLabels.Add(new QuadrantText(xLeft, xFill, left + (xInMiddle ? halfWidth / 2 : 0), xAxisY, xAxisLabelFontSize, !xInMiddle, true, 0));
		}

		if (xRight.Length > 0 && showXAxis)
		{
			axisLabels.Add(new QuadrantText(xRight, xFill, left + halfWidth + (xInMiddle ? halfWidth / 2 : 0), xAxisY, xAxisLabelFontSize, !xInMiddle, true, 0));
		}

		if (yBottom.Length > 0 && showYAxis)
		{
			axisLabels.Add(new QuadrantText(yBottom, yFill, yAxisX, top + height - (yInMiddle ? halfHeight / 2 : 0), yAxisLabelFontSize, !yInMiddle, true, -90));
		}

		if (yTop.Length > 0 && showYAxis)
		{
			axisLabels.Add(new QuadrantText(yTop, yFill, yAxisX, top + halfHeight - (yInMiddle ? halfHeight / 2 : 0), yAxisLabelFontSize, !yInMiddle, true, -90));
		}

		// getBorders
		var half = externalWidth / 2;
		var external = theme.Get("quadrantExternalBorderStrokeFill");
		var inner = theme.Get("quadrantInternalBorderStrokeFill");
		QuadrantLine[] borderLines =
		[
			new(left - half, top, left + width + half, top, external, externalWidth),
			new(left + width, top + half, left + width, top + height - half, external, externalWidth),
			new(left - half, top + height, left + width + half, top + height, external, externalWidth),
			new(left, top + half, left, top + height - half, external, externalWidth),
			new(left + halfWidth, top + half, left + halfWidth, top + height - half, inner, internalWidth),
			new(left + half, top + halfHeight, left + width - half, top + halfHeight, inner, internalWidth),
		];

		var titleText = showTitle ? new QuadrantText(title, theme.Get("quadrantTitleFill"), chartWidth / 2, titlePadding, titleFontSize, false, true, 0) : null;
		return new QuadrantLayout(chartWidth, chartHeight, c.UseMaxWidth ?? true, quadrants, borderLines, axisLabels, points, titleText);
	}

	/// <summary>
	/// What the SVG shows of a db text: <c>sanitizeText</c>'s DOMPurify pass, which changes only a text with a tag, and
	/// then mermaid.js's entity codes as the characters they name. The renderer sets it as the text's content.
	/// </summary>
	internal static string Shown(string text) => text.Length == 0 ? text : EntityCodes.Decode(FlowchartLabels.Sanitized(text));

	/// <summary>d3's <c>scaleLinear().domain([0, 1]).range([from, to])</c>, which interpolates as <c>interpolateNumber</c> does.</summary>
	private static double Scale(double from, double to, double t) => (from * (1 - t)) + (to * t);

	/// <summary>A position as JavaScript's <c>Number</c> reads the source's text: <c>NaN</c> when it is not a number.</summary>
	private static double Number(string text) =>
		double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) ? value : double.NaN;

	/// <summary>The theme variables the db gives the builder's theme config.</summary>
	private readonly struct Theme(MermaidConfig config)
	{
		public string? Get(string name) =>
			config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables.Entries.TryGetValue(name, out var value)
				? value.Kind switch
				{
					MermaidValueKind.String => value.String,
					MermaidValueKind.Number => JsNumber.ToString(value.Number),
					_ => null,
				}
				: null;
	}
}
