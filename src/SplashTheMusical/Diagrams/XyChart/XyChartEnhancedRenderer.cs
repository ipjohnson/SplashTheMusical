using SplashTheMusical.Animations;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>Draws an <see cref="XyChartDrawing"/>, from the grid at the back to the texts at the front.</summary>
internal static class XyChartEnhancedRenderer
{
	private const double TargetWidth = 1.5;

	/// <param name="players">What an animation of the chart draws, each part of it empty for a chart that plays none.</param>
	public static void Render(XyChartDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, XyChartPlayers players = default)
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
				var played = players.Start(svg, bar.Id);
				SeriesDrawing.WriteBar(svg, bar.Paint, bar.Box.MinX, bar.Box.MinY, bar.Box.Width, bar.Box.Height, drawing.CornerRadius, bar.Id, grouped: played);
				Extent(svg, drawing, bar.Id, players);
				XyChartPlayers.End(svg, played);
				players.Messages?.WriteLink(svg, bar.Id);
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
			var played = players.StartTexts(svg, leader.Element);
			Line(svg, leader.Points, leader.Color, 1.25, "stm-xy-leader", null, "2 2");
			XyChartPlayers.End(svg, played);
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
			var played = players.Start(svg, line.Id);
			Curve(svg, line, played);
			Extent(svg, drawing, line.Id, players);
			XyChartPlayers.End(svg, played);
		}

		foreach (var dot in drawing.Dots)
		{
			var played = players.Start(svg, dot.Element);
			svg.BeginEffect(apart: false);
			svg.StartElement("circle");
			svg.WriteAttribute(SvgName.Class, "stm-xy-dot");
			svg.WriteAttribute("cx", Round(dot.At.X));
			svg.WriteAttribute("cy", Round(dot.At.Y));
			svg.WriteAttribute("r", XyChartDot.Radius);
			svg.WriteAttribute(SvgName.Fill, dot.Paint.Color);
			svg.WriteAttribute(SvgName.Stroke, dot.Paint.Background);
			svg.WriteAttribute(SvgName.StrokeWidth, 2);
			svg.EndElement();
			svg.EndEffect(apart: false);
			Extent(svg, drawing, dot.Element, players);
			XyChartPlayers.End(svg, played);
		}

		for (var i = 0; i < drawing.Labels.Count;)
		{
			// The labels of an element that follow each other, such as the number of a callout and its text, play in one group.
			var (element, data) = (drawing.Labels[i].Element, drawing.Labels[i].Kind == XyChartLabelKind.Data);
			var played = data ? players.Start(svg, element!) : players.StartTexts(svg, element);
			for (; i < drawing.Labels.Count && drawing.Labels[i].Element == element && drawing.Labels[i].Kind == XyChartLabelKind.Data == data; i++)
			{
				checkpoint.Check();
				Label(svg, drawing.Labels[i], colors.Background, fontFamily, measurer);
			}

			if (data)
			{
				Extent(svg, drawing, element!, players);
			}

			XyChartPlayers.End(svg, played);
		}

		for (var i = 0; i < drawing.Marks.Count; i++)
		{
			var (at, element) = drawing.Marks[i];
			var played = players.StartTexts(svg, element);
			NumberedMark.Write(svg, colors.Tones, i + 1, at.X, at.Y, fontFamily, measurer);
			XyChartPlayers.End(svg, played);
		}

		frame.Write(svg);
		if (players.Messages is { } values)
		{
			foreach (var bar in drawing.Bars)
			{
				values.WriteValues(svg, bar.Id);
			}
		}

		if (players.States is { } states)
		{
			States(svg, drawing, states);
		}
	}

	/// <summary>The marks, badges, counts and meters of the bars and the lines, in front of everything else.</summary>
	private static void States(SvgWriter svg, XyChartDrawing drawing, StateDrawing states)
	{
		List<ShapeBounds>? texts = null;
		foreach (var (id, place) in drawing.Places)
		{
			if (!states.Draws(id))
			{
				continue;
			}

			if (texts is null)
			{
				texts = drawing.TextBoxes();
				Start(svg, "stm-states");
			}

			var shape = place.Shape;
			states.WriteOn(svg, id, Round((shape.MinX + shape.MaxX) / 2), Round((shape.MinY + shape.MaxY) / 2), Round(shape.Width), Round(shape.Height), texts);
		}

		if (texts is not null)
		{
			svg.EndElement();
		}
	}

	/// <summary>Writes the box that a scale of the bar or the line is about, which its groups, such as the bar and its value, share.</summary>
	private static void Extent(SvgWriter svg, XyChartDrawing drawing, string element, XyChartPlayers players)
	{
		if (players.Scales(element) && drawing.Places[element].Scaled is { } box)
		{
			AnimationStylesheet.WriteExtent(svg, box);
		}
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Start(SvgWriter svg, string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	/// <param name="played">
	/// Whether the line is in the group of an animation, which paints only the shapes of a group in it, so its casing and its
	/// markers keep their colours.
	/// </param>
	private static void Curve(SvgWriter svg, XyChartCurve line, bool played)
	{
		if (line.Points.Count > 1)
		{
			if (line.Cased)
			{
				svg.BeginEffect(apart: false);
				Line(svg, line.Points, line.Paint.Background, line.Width + 3, "stm-xy-casing", null);
				svg.EndEffect(apart: false);
			}

			if (played)
			{
				svg.StartElement(SvgName.G);
			}

			Line(svg, line.Points, line.Paint.Color, line.Width, "stm-xy-line", line.Id);
			if (played)
			{
				svg.EndElement();
			}
		}

		var alone = played && line.Points.Count == 1;
		if (alone)
		{
			svg.StartElement(SvgName.G);
		}

		foreach (var point in line.Marked)
		{
			SeriesDrawing.WriteMarker(svg, line.Paint, point.X, point.Y);
		}

		if (alone)
		{
			svg.EndElement();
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

/// <summary>What the animation of a chart draws on it, and the layer and group each part of a bar or a line plays in.</summary>
internal readonly struct XyChartPlayers(AnimationStylesheet? sheet, StateDrawing? states, MessageDrawing? messages, IReadOnlySet<string>? scaled, bool recorded)
{
	private readonly bool _plays = recorded || sheet is not null;

	public StateDrawing? States { get; } = states;

	public MessageDrawing? Messages { get; } = messages;

	/// <summary>Whether a track scales the element.</summary>
	public bool Scales(string element) => scaled is not null && scaled.Contains(element);

	/// <summary>Starts the layer and the group of a bar or a line, and returns whether it has a group.</summary>
	public bool Start(SvgWriter svg, string element)
	{
		svg.BeginLayer(element);
		return AnimationStylesheet.StartGroup(svg, sheet?.ClassOf(element));
	}

	/// <summary>Starts a text or a sign that fades with its bar or its line and stands still while that is raised.</summary>
	/// <param name="element">The bar or the line, or <c>null</c> for a part that is always shown.</param>
	public bool StartTexts(SvgWriter svg, string? element) =>
		Start(svg, _plays && element is not null ? AnimationFollowers.TextsId(element) : "");

	public static void End(SvgWriter svg, bool started)
	{
		AnimationStylesheet.EndGroup(svg, started);
		svg.EndLayer();
	}
}
