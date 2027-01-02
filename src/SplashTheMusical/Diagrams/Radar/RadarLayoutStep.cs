// Upstream: packages/mermaid/src/diagrams/radar/renderer.ts
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>renderer.ts</c>: the frame of <c>drawFrame</c>, the rings of
/// <c>drawGraticule</c>, the axes of <c>drawAxes</c>, the points of <c>drawCurves</c>, the legend of
/// <c>drawLegend</c> and the title. The options are <c>db.ts</c>'s, with <c>ticks</c> at most 32.
/// </summary>
/// <remarks>
/// mermaid.js computes an axis's angle as <c>(2 * i * Math.PI) / n - Math.PI / 2</c> and a curve point's as
/// <c>(2 * Math.PI * i) / n - Math.PI / 2</c>, which can differ in the last bit, so the port keeps both, and takes
/// <c>Math.cos</c> and <c>Math.sin</c> from <see cref="JsMath"/>.
/// </remarks>
internal static class RadarLayoutStep
{
	private const double MaxTicks = 32;
	private const double LabelPad = 4;
	private const double LegendLineHeight = 20;

	public static RadarLayout Run(RadarDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config.Radar;
		var width = config.Width ?? 600;
		var height = config.Height ?? 600;
		var marginTop = config.MarginTop ?? 50;
		var marginRight = config.MarginRight ?? 50;
		var marginBottom = config.MarginBottom ?? 50;
		var marginLeft = config.MarginLeft ?? 50;
		var axisScaleFactor = config.AxisScaleFactor ?? 1;
		var axisLabelFactor = config.AxisLabelFactor ?? 1.05;

		var totalWidth = width + marginLeft + marginRight;
		var totalHeight = height + marginTop + marginBottom;
		var center = new ShapePoint(marginLeft + (width / 2), marginTop + (height / 2));
		var radius = Math.Min(width, height) / 2;

		var ticks = document.Ticks ?? 5;
		if (ticks > MaxTicks)
		{
			ticks = MaxTicks;
		}

		var rings = new double[ticks > 0 ? (int)Math.Ceiling(ticks) : 0];
		for (var i = 0; i < rings.Length; i++)
		{
			rings[i] = radius * (i + 1) / ticks;
		}

		var numAxes = document.Axes.Count;
		var directions = new ShapePoint[numAxes];
		var axes = new RadarAxisDrawing[numAxes];
		for (var i = 0; i < numAxes; i++)
		{
			var angle = (2 * i * Math.PI / numAxes) - (Math.PI / 2);
			var cos = JsMath.Cos(angle);
			var sin = JsMath.Sin(angle);
			directions[i] = new ShapePoint(cos, sin);
			var anchor = cos > 0.01 ? "start" : cos < -0.01 ? "end" : "middle";
			var baseline = sin > 0.01 ? "hanging" : sin < -0.01 ? "auto" : "central";
			var axis = document.Axes[i];
			axes[i] = new RadarAxisDrawing(
				RadarDb.Label(axis.Name, axis.Label),
				new ShapePoint(radius * axisScaleFactor * cos, radius * axisScaleFactor * sin),
				new ShapePoint((radius * axisLabelFactor * cos) + (LabelPad * cos), (radius * axisLabelFactor * sin) + (LabelPad * sin)),
				anchor,
				baseline);
		}

		var values = new double[document.Curves.Count][];
		for (var i = 0; i < values.Length; i++)
		{
			values[i] = RadarDb.Values(document, document.Curves[i]);
		}

		var maxValue = document.Max ?? CurvesMax(values);
		var minValue = document.Min ?? 0;
		var curves = new List<RadarCurveDrawing>(values.Length);
		for (var index = 0; index < values.Length; index++)
		{
			var entries = values[index];
			if (entries.Length != numAxes || numAxes == 0)
			{
				continue;
			}

			var points = new ShapePoint[numAxes];
			for (var i = 0; i < numAxes; i++)
			{
				var angle = (2 * Math.PI * i / numAxes) - (Math.PI / 2);
				var r = RelativeRadius(entries[i], minValue, maxValue, radius);
				points[i] = new ShapePoint(r * JsMath.Cos(angle), r * JsMath.Sin(angle));
			}

			var curve = document.Curves[index];
			curves.Add(new RadarCurveDrawing(index, RadarDb.Label(curve.Name, curve.Label), points));
		}

		var legend = Array.Empty<RadarLegendDrawing>();
		if (document.ShowLegend ?? true)
		{
			var legendX = ((width / 2) + marginRight) * 3 / 4;
			var legendY = -((height / 2) + marginTop) * 3 / 4;
			legend = new RadarLegendDrawing[document.Curves.Count];
			for (var i = 0; i < legend.Length; i++)
			{
				var curve = document.Curves[i];
				legend[i] = new RadarLegendDrawing(i, RadarDb.Label(curve.Name, curve.Label), new ShapePoint(legendX, legendY + (i * LegendLineHeight)));
			}
		}

		var graticule = document.Graticule ?? RadarGraticule.Circle;
		var tension = config.CurveTension ?? 0.17;
		var top = context.TitleInFrame ? Top(context, center.Y, radius, graticule, tension, axes, curves, legend) : 0;
		return new RadarLayout(totalWidth, !(config.UseMaxWidth ?? true) ? totalHeight - top : null, new SvgViewBox(0, top, totalWidth, totalHeight - top))
		{
			Center = center,
			Graticule = graticule,
			Rings = rings,
			RingDirections = directions,
			Axes = axes,
			Curves = [.. curves],
			Legend = legend,
			Title = context.OwnTitle(!string.IsNullOrEmpty(document.DiagramTitle) ? document.DiagramTitle : document.Title) ?? "",
			TitleY = (-height / 2) - marginTop,
			CurveTension = tension,
		};
	}

	/// <summary>The top of the rings, the axes, their labels, the curves and the legend, where the chart starts when the frame has the title.</summary>
	private static double Top(DiagramRenderContext context, double center, double radius, RadarGraticule graticule, double tension, RadarAxisDrawing[] axes, List<RadarCurveDrawing> curves, RadarLegendDrawing[] legend)
	{
		var variables = context.Config.ThemeVariables is { Kind: MermaidValueKind.Mapping } theme ? theme : null;
		var options = variables?["radar"] is { Kind: MermaidValueKind.Mapping } radar ? radar : null;
		double Option(string name, double missing) => options?[name] is { Kind: MermaidValueKind.Number } given ? given.Number : missing;
		var family = variables?["fontFamily"] is { Kind: MermaidValueKind.String } font ? font.String : context.Config.FontFamily ?? "";
		double Ascent(string text, double size) => Math.Ceiling(context.TextMeasurer.Measure(text, new FontSpec(family, size)).Ascent);

		var top = -radius - (Option("graticuleStrokeWidth", 1) / 2);
		var labelSize = Option("axisLabelFontSize", 12);
		var axisStroke = Option("axisStrokeWidth", 2) / 2;
		foreach (var axis in axes)
		{
			// A label stands on its point, and the baselines of the others only bring them lower.
			top = Math.Min(top, Math.Min(axis.End.Y - axisStroke, axis.LabelAt.Y - Ascent(axis.Label, labelSize)));
		}

		var curveStroke = Option("curveStrokeWidth", 2) / 2;
		foreach (var curve in curves)
		{
			// The smooth curve swings out past its points.
			var box = graticule == RadarGraticule.Polygon ? ShapeBounds.Of(curve.Points) : PathBounds.Measure(SvgText.Format(new RadarCurvePath(curve.Points, tension)));

			// The points of a chart whose values are all its lowest are no numbers.
			if (double.IsFinite(box.MinY))
			{
				top = Math.Min(top, box.MinY - curveStroke);
			}
		}

		var legendSize = Option("legendFontSize", 12);
		foreach (var entry in legend)
		{
			// The text hangs four fifths of its ascent from the top of its swatch, whose stroke is one wide.
			top = Math.Min(top, entry.At.Y - Math.Max(0.5, 0.2 * Ascent(entry.Label, legendSize)));
		}

		return Math.Max(0, center + top);
	}

	/// <summary>
	/// <c>Math.max(...curves.map((curve) => Math.max(...curve.entries)))</c>: negative infinity without curves or
	/// values, and NaN when a value is NaN.
	/// </summary>
	internal static double CurvesMax(double[][] values)
	{
		var max = double.NegativeInfinity;
		foreach (var entries in values)
		{
			var curveMax = double.NegativeInfinity;
			foreach (var value in entries)
			{
				curveMax = Math.Max(curveMax, value);
			}

			max = Math.Max(max, curveMax);
		}

		return max;
	}

	/// <summary><c>relativeRadius</c>: the value clipped to the range, as a share of the radius.</summary>
	internal static double RelativeRadius(double value, double minValue, double maxValue, double radius)
	{
		var clipped = Math.Min(Math.Max(value, minValue), maxValue);
		return radius * (clipped - minValue) / (maxValue - minValue);
	}
}
