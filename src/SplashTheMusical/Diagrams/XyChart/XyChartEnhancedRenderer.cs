using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>Draws an <see cref="XyChartDrawing"/>, from the grid at the back to the texts at the front.</summary>
internal static class XyChartEnhancedRenderer
{
	private const double TargetWidth = 1.5;

	public static void Render(XyChartDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var (colors, frame) = (drawing.Colors, drawing.Frame);
		if (colors.Filled)
		{
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.Class, "stm-xy-background");
			svg.WriteAttribute(SvgName.Width, Round(frame.Width));
			svg.WriteAttribute(SvgName.Height, Round(frame.Height));
			svg.WriteAttribute(SvgName.Fill, colors.Background);
			svg.EndElement();
		}

		if (drawing.Grid.Count > 0)
		{
			Start(svg, "stm-xy-grid");
			foreach (var line in drawing.Grid)
			{
				Straight(svg, line, colors.Grid, 1, "stm-xy-step");
			}

			svg.EndElement();
		}

		foreach (var line in drawing.Events)
		{
			Line(svg, line.Points, line.Color, 1, "stm-xy-event", null);
		}

		if (drawing.Bars.Count > 0)
		{
			Start(svg, "stm-xy-bars");
			foreach (var bar in drawing.Bars)
			{
				checkpoint.Check();
				SeriesDrawing.WriteBar(svg, bar.Paint, bar.Box.MinX, bar.Box.MinY, bar.Box.Width, bar.Box.Height, drawing.CornerRadius, bar.Id);
			}

			svg.EndElement();
		}

		if (drawing.Baseline is not null || drawing.Ticks.Count > 0)
		{
			Start(svg, "stm-xy-axis");
			if (drawing.Baseline is { } baseline)
			{
				Straight(svg, baseline, colors.Baseline, 1.25, "stm-xy-baseline");
			}

			foreach (var tick in drawing.Ticks)
			{
				Straight(svg, tick, colors.Baseline, 1, "stm-xy-tick");
			}

			svg.EndElement();
		}

		foreach (var leader in drawing.Leaders)
		{
			Line(svg, leader.Points, leader.Color, 1.25, "stm-xy-leader", null, "2 2");
		}

		foreach (var target in drawing.Targets)
		{
			if (drawing.Bars.Count > 0)
			{
				Line(svg, target.Points, colors.Background, TargetWidth + 2, "stm-xy-casing", null);
			}

			Line(svg, target.Points, target.Color, TargetWidth, "stm-xy-target", null, "7 4");
		}

		foreach (var line in drawing.Lines)
		{
			checkpoint.Check();
			Curve(svg, line);
		}

		foreach (var dot in drawing.Dots)
		{
			svg.StartElement("circle");
			svg.WriteAttribute(SvgName.Class, "stm-xy-dot");
			svg.WriteAttribute("cx", Round(dot.At.X));
			svg.WriteAttribute("cy", Round(dot.At.Y));
			svg.WriteAttribute("r", XyChartDot.Radius);
			svg.WriteAttribute(SvgName.Fill, dot.Paint.Color);
			svg.WriteAttribute(SvgName.Stroke, dot.Paint.Background);
			svg.WriteAttribute(SvgName.StrokeWidth, 2);
			svg.EndElement();
		}

		foreach (var label in drawing.Labels)
		{
			checkpoint.Check();
			Label(svg, label, colors.Background, fontFamily, measurer);
		}

		for (var i = 0; i < drawing.Marks.Count; i++)
		{
			NumberedMark.Write(svg, colors.Tones, i + 1, drawing.Marks[i].X, drawing.Marks[i].Y, fontFamily, measurer);
		}

		frame.Write(svg);
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Start(SvgWriter svg, string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	private static void Curve(SvgWriter svg, XyChartCurve line)
	{
		if (line.Points.Count > 1)
		{
			if (line.Cased)
			{
				Line(svg, line.Points, line.Paint.Background, line.Width + 3, "stm-xy-casing", null);
			}

			Line(svg, line.Points, line.Paint.Color, line.Width, "stm-xy-line", line.Id);
		}

		foreach (var point in line.Marked)
		{
			SeriesDrawing.WriteMarker(svg, line.Paint, point.X, point.Y);
		}
	}

	private static void Line(SvgWriter svg, List<PathPoint> points, string color, double width, string @class, string? id, string? dash = null)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		if (id is not null)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		svg.WriteAttribute(SvgName.D, new Polyline(points));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, width);
		if (dash is not null)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, dash);
		}

		if (points.Count > 2)
		{
			svg.WriteAttribute("stroke-linejoin", "round");
		}

		svg.EndElement();
	}

	private static void Straight(SvgWriter svg, in XyChartStroke line, string color, double width, string @class)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.D, $"M{Round(line.X1)},{Round(line.Y1)}L{Round(line.X2)},{Round(line.Y2)}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, width);
		svg.EndElement();
	}

	private static string ClassOf(XyChartLabelKind kind) => kind switch
	{
		XyChartLabelKind.Name => "stm-xy-name",
		XyChartLabelKind.Value => "stm-xy-value",
		XyChartLabelKind.AxisTitle => "stm-xy-title",
		XyChartLabelKind.Series => "stm-xy-series",
		XyChartLabelKind.Data => "stm-xy-data",
		XyChartLabelKind.Target => "stm-xy-target-text",
		XyChartLabelKind.Event => "stm-xy-event-text",
		XyChartLabelKind.Called => "stm-xy-called",
		XyChartLabelKind.Callout => "stm-xy-callout",
		_ => "stm-xy-point",
	};

	private static void Label(SvgWriter svg, XyChartLabel label, string background, string fontFamily, ITextMeasurer measurer)
	{
		if (label.Plate is { } plate)
		{
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.Class, "stm-xy-plate");
			svg.WriteAttribute(SvgName.X, Round(plate.MinX));
			svg.WriteAttribute(SvgName.Y, Round(plate.MinY));
			svg.WriteAttribute(SvgName.Width, Round(plate.Width));
			svg.WriteAttribute(SvgName.Height, Round(plate.Height));
			svg.WriteAttribute(SvgName.Fill, background);
			svg.EndElement();
		}

		var font = XyChartEnhancedLayoutStep.Font(label.Kind, fontFamily);
		var height = XyChartEnhancedLayoutStep.LineHeight(label.Kind);
		var metrics = measurer.Measure("x", font);
		var turned = label.Angle != 0;
		var (x, y) = turned ? (0, 0) : (label.X, label.Y);
		var baseline = y - ((label.Lines.Count - 1) * height / 2) + ((metrics.Ascent - metrics.Descent) / 2);
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, ClassOf(label.Kind));
		svg.WriteAttribute("font-family", fontFamily);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (font.Weight != 400)
		{
			svg.WriteAttribute("font-weight", font.Weight);
		}

		if (label.Anchor >= 0)
		{
			svg.WriteAttribute(SvgName.TextAnchor, label.Anchor == 0 ? "middle" : "end");
		}

		svg.WriteAttribute(SvgName.Fill, label.Color);
		if (turned)
		{
			svg.WriteAttribute(SvgName.Transform, $"translate({Round(label.X)}, {Round(label.Y)}) rotate({label.Angle})");
		}

		if (label.Lines.Count == 1)
		{
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(baseline));
			svg.WriteText(label.Lines[0]);
			svg.EndElement();
			return;
		}

		for (var i = 0; i < label.Lines.Count; i++)
		{
			svg.StartElement(SvgName.Tspan);
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(baseline + (i * height)));
			svg.WriteText(label.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>The points of a line as a path's <c>d</c>.</summary>
	private readonly struct Polyline(List<PathPoint> points) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			for (var i = 0; i < points.Count; i++)
			{
				text.Append(i == 0 ? "M" : "L");
				text.Append(Round(points[i].X));
				text.Append(",");
				text.Append(Round(points[i].Y));
			}

			written = text.Length;
			return !text.Overflowed;
		}
	}
}
