using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>Draws a <see cref="GanttEnhancedDrawing"/>, from the excluded days at the back to the texts at the front.</summary>
/// <remarks>
/// Every colour is an attribute, and no class is one that the rules of <see cref="GanttStyles"/> name. A line of the
/// clock is a path, and only a marker is a <c>line</c>, which the rule of a <c>todayMarker</c> style selects.
/// </remarks>
internal static class GanttEnhancedRenderer
{
	/// <param name="players">What an animation of the chart draws, each part of it empty for a chart that plays none.</param>
	public static void Render(GanttEnhancedDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, GanttPlayers players = default)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var colors = drawing.Colors;
		Start(svg, "stm-gantt-clock");
		foreach (var band in drawing.Bands)
		{
			Box(svg, band, 0, colors.Band, "stm-gantt-excluded");
		}

		foreach (var rule in drawing.Rules)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.D, $"M{Round(rule.X1)},{Round(rule.Y1)}L{Round(rule.X2)},{Round(rule.Y2)}");
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, rule.Strong ? colors.Rule : colors.Grid);
			svg.WriteAttribute("stroke-width", 1);
			svg.EndElement();
		}

		svg.EndElement();
		Start(svg, "stm-gantt-waits");
		foreach (var wait in drawing.Waits)
		{
			var played = players.StartTexts(svg, wait.Task);
			Wait(svg, wait, colors.Wait);
			GanttPlayers.End(svg, played);
			players.WriteCopy(svg, wait.Task, writer => Wait(writer, wait, colors.Wait));
		}

		svg.EndElement();
		if (drawing.Plans.Count > 0)
		{
			Start(svg, "stm-gantt-plans");
			foreach (var plan in drawing.Plans)
			{
				var played = players.StartTexts(svg, plan.Task);
				Plan(svg, plan, colors.Plan);
				GanttPlayers.End(svg, played);
				players.WriteCopy(svg, plan.Task, writer => Plan(writer, plan, colors.Plan));
			}

			svg.EndElement();
		}

		Start(svg, "stm-gantt-markers");
		foreach (var marker in drawing.Markers)
		{
			var played = players.StartTexts(svg, marker.Task);
			Marker(svg, marker, colors);
			GanttPlayers.End(svg, played);
		}

		svg.EndElement();
		Start(svg, "stm-gantt-bars");
		foreach (var bar in drawing.Bars)
		{
			var played = players.Start(svg, bar.Task.Id);
			Bar(svg, bar, played);
			GanttPlayers.End(svg, played);
			players.Messages?.WriteLink(svg, bar.Task.Id ?? "");
		}

		svg.EndElement();
		if (players.Messages is { DrawsPlayheads: true } messages)
		{
			messages.WritePlayheads(svg);
		}

		Start(svg, "stm-gantt-labels");
		foreach (var texts in drawing.Texts)
		{
			var played = players.Start(svg, texts.Element);
			if (texts.Extent is { } extent && players.Scales(texts.Element))
			{
				AnimationStylesheet.WriteExtent(svg, extent);
			}

			Texts(svg, texts, drawing, withIds: true, fontFamily, measurer);
			GanttPlayers.End(svg, played);
			players.WriteCopy(svg, texts.Task, writer => Texts(writer, texts, drawing, withIds: false, fontFamily, measurer));
		}

		svg.EndElement();
		drawing.Frame.Write(svg);
		States(svg, drawing, players.States);
	}

	/// <summary>The marks, badges, counts and meters of the tasks, in front of every text.</summary>
	private static void States(SvgWriter svg, GanttEnhancedDrawing drawing, StateDrawing? states)
	{
		if (states is null)
		{
			return;
		}

		var started = false;
		foreach (var (id, place) in drawing.Places)
		{
			if (!states.Draws(id))
			{
				continue;
			}

			if (!started)
			{
				Start(svg, "stm-states");
				started = true;
			}

			var shape = place.Shape;
			states.WriteOn(svg, id, (shape.MinX + shape.MaxX) / 2, (shape.MinY + shape.MaxY) / 2, shape.Width, shape.Height);
		}

		if (started)
		{
			svg.EndElement();
		}
	}

	/// <param name="withIds">Whether each text has its id, which a sweep's copy of it leaves out.</param>
	private static void Texts(SvgWriter svg, GanttTexts texts, GanttEnhancedDrawing drawing, bool withIds, string fontFamily, ITextMeasurer measurer)
	{
		foreach (var plate in texts.Plates)
		{
			Box(svg, plate, 2, drawing.Colors.Background, "stm-gantt-plate");
		}

		foreach (var sign in texts.Signs)
		{
			ToneDrawing.WriteSign(svg, sign.Paint, Round(sign.X), Round(sign.Y), GanttEnhancedLayoutStep.SignRadius);
		}

		foreach (var label in texts.Labels)
		{
			Label(svg, label, withIds, fontFamily, measurer);
		}

		foreach (var mark in texts.Marks)
		{
			NumberedMark.Write(svg, drawing.Tones, mark.Number, mark.X, mark.Y, fontFamily, measurer);
		}
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Start(SvgWriter svg, string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	private static void Box(SvgWriter svg, ShapeBox box, double radius, string fill, string @class)
	{
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, @class);
		Place(svg, box, radius);
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.EndElement();
	}

	private static void Place(SvgWriter svg, ShapeBox box, double radius)
	{
		svg.WriteAttribute(SvgName.X, Round(box.Left));
		svg.WriteAttribute(SvgName.Y, Round(box.Top));
		svg.WriteAttribute(SvgName.Width, Round(box.Right - box.Left));
		svg.WriteAttribute(SvgName.Height, Round(box.Bottom - box.Top));
		if (radius > 0)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}
	}

	/// <param name="played">Whether the bar is in the group of an animation, which paints only the shapes of a group in it.</param>
	private static void Bar(SvgWriter svg, GanttEnhancedBar bar, bool played)
	{
		var box = bar.Box;
		var outlineWidth = bar.Task.Crit ? 2 : 1;
		var @class = bar.Task.Milestone ? "stm-gantt-milestone" : "stm-gantt-bar";
		if (bar.Task.Classes.Contains("clickable"))
		{
			@class += " clickable";
		}

		if (played)
		{
			svg.StartElement(SvgName.G);
		}

		if (bar.Task.Milestone)
		{
			Diamond.Write(svg, (box.Left + box.Right) / 2, (box.Top + box.Bottom) / 2, (box.Bottom - box.Top) / 2, bar.Fill, bar.Outline, outlineWidth, bar.Id, @class);
			if (played)
			{
				svg.EndElement();
			}

			return;
		}

		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Id, bar.Id);
		svg.WriteAttribute(SvgName.Class, @class);

		// The outline stands inside the bar, so a bar that ends where the next one starts does not cover it.
		var inset = Math.Min(outlineWidth / 2.0, (box.Right - box.Left) / 4);
		Place(svg, new ShapeBox(box.Left + inset, box.Top + inset, box.Right - inset, box.Bottom - inset), 3);
		svg.WriteAttribute(SvgName.Fill, bar.Fill);
		svg.WriteAttribute(SvgName.Stroke, bar.Outline);
		svg.WriteAttribute("stroke-width", Round(2 * inset));
		svg.EndElement();
		if (played)
		{
			svg.EndElement();
		}

		var inside = new ShapeBox(box.Left + (2 * inset), box.Top + (2 * inset), box.Right - (2 * inset), box.Bottom - (2 * inset));
		var done = inside.Left + (bar.Progress * (inside.Right - inside.Left));
		if (bar.ProgressFill is { } fill)
		{
			Box(svg, new ShapeBox(inside.Left, inside.Top, done, inside.Bottom), Math.Min(2, (done - inside.Left) / 2), fill, "stm-gantt-progress");
		}

		if (bar.Wait is { } wait)
		{
			ToneDrawing.WriteHatch(svg, wait, Round(done), Round(inside.Top), Round(inside.Right - done), Round(inside.Bottom - inside.Top), 2);
		}
	}

	private static void Plan(SvgWriter svg, GanttPlan plan, string color)
	{
		var box = plan.Box;
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-gantt-plan");
		if (plan.Milestone)
		{
			var (x, y) = ((box.Left + box.Right) / 2, (box.Top + box.Bottom) / 2);
			svg.WriteAttribute(SvgName.D, $"M{Round(x)},{Round(box.Top)}L{Round(box.Right)},{Round(y)}L{Round(x)},{Round(box.Bottom)}L{Round(box.Left)},{Round(y)}Z");
		}
		else
		{
			svg.WriteAttribute(SvgName.D, $"M{Round(box.Left + 0.5)},{Round(box.Top)}L{Round(box.Right - 0.5)},{Round(box.Top)}L{Round(box.Right - 0.5)},{Round(box.Bottom)}L{Round(box.Left + 0.5)},{Round(box.Bottom)}Z");
		}

		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute("stroke-width", 1);
		svg.WriteAttribute("stroke-dasharray", GanttEnhancedLayoutStep.PlanDash);
		svg.EndElement();
	}

	private static void Wait(SvgWriter svg, GanttWait wait, string color)
	{
		const double Arrow = 5;
		const double HalfArrow = 3;
		var points = wait.Points;
		var (x, y) = points[^1];
		var (fromX, fromY) = points[^2];
		var (dx, dy) = (Math.Sign(x - fromX), Math.Sign(y - fromY));
		var length = Math.Min(Arrow, Math.Abs(x - fromX) + Math.Abs(y - fromY));
		var (backX, backY) = (x - (dx * length), y - (dy * length));
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-gantt-wait");
		svg.WriteAttribute(SvgName.D, new WaitPath(points, backX, backY));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute("stroke-width", 1.2);
		svg.EndElement();
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{Round(x)},{Round(y)}L{Round(backX + (dy * HalfArrow))},{Round(backY + (dx * HalfArrow))}L{Round(backX - (dy * HalfArrow))},{Round(backY - (dx * HalfArrow))}Z");
		svg.WriteAttribute(SvgName.Fill, color);
		svg.EndElement();
	}

	private static void Marker(SvgWriter svg, GanttMarker marker, GanttColors colors)
	{
		svg.StartElement("line");
		if (marker.Id is { } id)
		{
			svg.WriteAttribute(SvgName.Id, id);
		}

		var @class = marker.Today ? "stm-gantt-today" : "stm-gantt-vert";
		svg.WriteAttribute(SvgName.Class, marker.StyleClass is { } style ? string.Concat(@class, " ", style) : @class);
		svg.WriteAttribute("x1", Round(marker.X));
		svg.WriteAttribute("y1", Round(marker.Top));
		svg.WriteAttribute("x2", Round(marker.X));
		svg.WriteAttribute("y2", Round(marker.Bottom));
		svg.WriteAttribute(SvgName.Stroke, marker.Today ? colors.Today : colors.Marker);
		svg.WriteAttribute("stroke-width", 1.5);
		if (!marker.Today)
		{
			svg.WriteAttribute("stroke-dasharray", "4 3");
		}

		svg.EndElement();
	}

	private static void Label(SvgWriter svg, GanttLabel label, bool withId, string fontFamily, ITextMeasurer measurer)
	{
		var font = GanttEnhancedLayoutStep.Font(label.Kind, fontFamily);
		var lineHeight = GanttEnhancedLayoutStep.LineHeight(label.Kind);
		if (label.Lines.Count == 0)
		{
			return;
		}

		svg.StartElement(SvgName.TextElement);
		if (withId && label.TaskId is { } id)
		{
			svg.WriteAttribute(SvgName.Id, id + "-text");
		}

		svg.WriteAttribute(SvgName.Class, ClassOf(label.Kind));
		svg.WriteAttribute("font-family", fontFamily);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (font.Weight != 400)
		{
			svg.WriteAttribute("font-weight", font.Weight);
		}

		svg.WriteAttribute(SvgName.Fill, label.Color);
		var metrics = measurer.Measure("x", font);
		var baseline = label.Middle + ((metrics.Ascent - metrics.Descent) / 2);
		if (label.Lines.Count == 1)
		{
			svg.WriteAttribute(SvgName.X, Round(label.X));
			svg.WriteAttribute(SvgName.Y, Round(baseline));
			svg.WriteText(label.Lines[0]);
			svg.EndElement();
			return;
		}

		for (var i = 0; i < label.Lines.Count; i++)
		{
			svg.StartElement(SvgName.Tspan);
			svg.WriteAttribute(SvgName.X, Round(label.X));
			svg.WriteAttribute(SvgName.Y, Round(baseline + (i * lineHeight)));
			svg.WriteText(label.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static string ClassOf(GanttLabelKind kind) => kind switch
	{
		GanttLabelKind.Head => "stm-gantt-head",
		GanttLabelKind.Tick => "stm-gantt-tick",
		GanttLabelKind.Section => "stm-gantt-section",
		GanttLabelKind.Task => "stm-gantt-task",
		GanttLabelKind.Owner => "stm-gantt-owner",
		GanttLabelKind.Date => "stm-gantt-date",
		GanttLabelKind.Values => "stm-gantt-values",
		GanttLabelKind.Note => "stm-gantt-note",
		_ => "stm-gantt-marker",
	};

	/// <summary>The line of a wait up to the back of its arrow.</summary>
	private readonly struct WaitPath(List<(double X, double Y)> points, double endX, double endY) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			for (var i = 0; i < points.Count; i++)
			{
				var (x, y) = i == points.Count - 1 ? (endX, endY) : points[i];
				text.Append(i == 0 ? "M" : "L");
				text.Append(Round(x));
				text.Append(",");
				text.Append(Round(y));
			}

			written = text.Length;
			return !text.Overflowed;
		}
	}
}

/// <summary>What the animation of a chart draws on it, and the layer and group each part of a task plays in.</summary>
internal readonly struct GanttPlayers(AnimationStylesheet? sheet, StateDrawing? states, MessageDrawing? messages, IReadOnlySet<string>? scaled)
{
	public StateDrawing? States { get; } = states;

	public MessageDrawing? Messages { get; } = messages;

	/// <summary>Whether a track scales the element, so its group needs the box that the scale is about.</summary>
	public bool Scales(string? element) => element is not null && scaled is not null && scaled.Contains(element);

	/// <summary>Starts the layer and the group of an element, and returns whether the element has a group.</summary>
	public bool Start(SvgWriter svg, string? element)
	{
		svg.BeginLayer(element ?? "");
		return AnimationStylesheet.StartGroup(svg, element is null || sheet is null ? null : sheet.ClassOf(element));
	}

	/// <summary>Starts a part of a task that fades with it and stands still while its bar is raised.</summary>
	public bool StartTexts(SvgWriter svg, string? task) => Start(svg, task is null ? null : AnimationFollowers.TextsId(task));

	public static void End(SvgWriter svg, bool started)
	{
		AnimationStylesheet.EndGroup(svg, started);
		svg.EndLayer();
	}

	/// <summary>Writes the part again for a sweep, which shows the copy while the playhead is on the task.</summary>
	public void WriteCopy(SvgWriter svg, string? task, Action<SvgWriter> write)
	{
		if (task is not null)
		{
			Messages?.WriteName(svg, task, write);
		}
	}
}
