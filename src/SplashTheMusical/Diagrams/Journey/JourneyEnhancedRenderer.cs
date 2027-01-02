using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>Draws a <see cref="JourneyCurveDrawing"/>, from the areas at the back to the texts at the front.</summary>
/// <remarks>Every line is a path, because <see cref="JourneyStyles"/> has a rule for every <c>line</c> element.</remarks>
internal static class JourneyEnhancedRenderer
{
	private const double CurveWidth = 2.5;

	/// <param name="players">What an animation of the journey draws, each part of it empty for a journey that plays none.</param>
	public static void Render(JourneyCurveDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, JourneyPlayers players = default)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		foreach (var row in drawing.Rows)
		{
			checkpoint.Check();
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-journey-row");
			Row(svg, row, drawing, fontFamily, measurer, checkpoint, players);
			svg.EndElement();
		}

		drawing.Frame.Write(svg);
		States(svg, drawing, players.States);
	}

	/// <summary>The marks, badges, counts and meters of the tasks, in front of everything else.</summary>
	private static void States(SvgWriter svg, JourneyCurveDrawing drawing, StateDrawing? states)
	{
		if (states is null)
		{
			return;
		}

		var started = false;
		foreach (var row in drawing.Rows)
		{
			foreach (var stop in row.Stops)
			{
				if (!states.Draws(stop.Id))
				{
					continue;
				}

				if (!started)
				{
					svg.StartElement(SvgName.G);
					svg.WriteAttribute(SvgName.Class, "stm-states");
					started = true;
				}

				var head = JourneyAnimation.Ringed(stop);
				states.WriteOn(svg, stop.Id, Round((head.MinX + head.MaxX) / 2), Round((head.MinY + head.MaxY) / 2), Round(head.Width), Round(head.Height), stack: stop.Stack);
			}
		}

		if (started)
		{
			svg.EndElement();
		}
	}

	/// <summary>Writes a person's mark, in a row and in the legend.</summary>
	public static void WritePerson(SvgWriter svg, JourneyPerson person, double x, double middle, string fontFamily, ITextMeasurer measurer)
	{
		const double Height = 20;
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-journey-person");
		svg.StartElement("title");
		svg.WriteText(person.Name);
		svg.EndElement();
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, Round(x + 0.5));
		svg.WriteAttribute(SvgName.Y, Round(middle - (Height / 2) + 0.5));
		svg.WriteAttribute(SvgName.Width, Round(person.Width - 1));
		svg.WriteAttribute(SvgName.Height, Height - 1);
		svg.WriteAttribute("rx", (Height - 1) / 2);
		svg.WriteAttribute("ry", (Height - 1) / 2);
		svg.WriteAttribute(SvgName.Fill, person.Fill);
		svg.WriteAttribute(SvgName.Stroke, person.Outline);
		svg.WriteAttribute(SvgName.StrokeWidth, 1);
		svg.EndElement();
		var font = JourneyEnhancedLayoutStep.InitialsFont(fontFamily);
		var metrics = measurer.Measure(person.Initials, font);
		StartText(svg, "stm-journey-initials", font, "middle", person.Text);
		svg.WriteAttribute(SvgName.X, Round(x + (person.Width / 2)));
		svg.WriteAttribute(SvgName.Y, Round(middle + ((metrics.Ascent - metrics.Descent) / 2)));
		svg.WriteText(person.Initials);
		svg.EndElement();
		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Row(SvgWriter svg, JourneyRow row, JourneyCurveDrawing drawing, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, in JourneyPlayers players)
	{
		var colors = drawing.Colors;
		foreach (var area in row.Areas)
		{
			if (!players.Plays)
			{
				Area(svg, area, area.Edge, colors);
				continue;
			}

			foreach (var part in ByTask(area.Edge))
			{
				var played = players.StartTexts(svg, part[0].Task);
				Area(svg, area, part, colors);
				JourneyPlayers.End(svg, played);
			}
		}

		foreach (var line in row.Grid)
		{
			Straight(svg, line, line.IsMiddle ? colors.Middle : colors.Grid, "stm-journey-step", null);
		}

		foreach (var line in row.Borders)
		{
			Straight(svg, line, colors.Grid, "stm-journey-border", null);
		}

		foreach (var text in row.Texts)
		{
			Text(svg, text, fontFamily, measurer);
		}

		foreach (var curve in row.Curves)
		{
			if (!players.Plays)
			{
				Curve(svg, curve, colors);
				continue;
			}

			foreach (var part in ByTask(curve))
			{
				var played = players.StartTexts(svg, part[0].Task);
				Curve(svg, part, colors);
				JourneyPlayers.End(svg, played);
			}
		}

		if (row.Onward is { } end)
		{
			var played = players.StartTexts(svg, end.Task);
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-journey-onward");
			svg.WriteAttribute(SvgName.D, $"M{Round(end.X)},{Round(end.Y - 5)}L{Round(end.X + 8)},{Round(end.Y)}L{Round(end.X)},{Round(end.Y + 5)}Z");
			svg.WriteAttribute(SvgName.Fill, colors.Curve);
			svg.EndElement();
			JourneyPlayers.End(svg, played);
		}

		foreach (var band in row.Bands)
		{
			Section(svg, band, drawing, fontFamily, measurer, players);
		}

		foreach (var stop in row.Stops)
		{
			var played = players.Start(svg, stop.Id);
			if (stop.Point is { } point)
			{
				Face(svg, stop.Id, point, colors.Paint(point.Mood), played);
			}
			else if (stop.Missing is { } missing)
			{
				if (players.Scales(stop.Id))
				{
					AnimationStylesheet.WriteExtent(svg, stop.Head);
				}

				Text(svg, missing, fontFamily, measurer);
			}

			JourneyPlayers.End(svg, played);
		}

		foreach (var stop in row.Stops)
		{
			checkpoint.Check();
			var played = players.StartTexts(svg, stop.Id);
			Around(svg, stop, drawing, fontFamily, measurer);
			JourneyPlayers.End(svg, played);
		}
	}

	/// <summary>What stands around a task's point and under it.</summary>
	private static void Around(SvgWriter svg, JourneyStop stop, JourneyCurveDrawing drawing, string fontFamily, ITextMeasurer measurer)
	{
		var colors = drawing.Colors;
		foreach (var line in stop.Drops)
		{
			Straight(svg, line, colors.Middle, "stm-journey-drop", "1 3");
		}

		if (stop.Stem is { } stem)
		{
			Straight(svg, stem, colors.Quiet, "stm-journey-stem", null);
		}

		foreach (var box in stop.Panels)
		{
			Box(svg, box, colors, drawing.CornerRadius);
		}

		foreach (var (number, x, y) in stop.Notes)
		{
			NumberedMark.Write(svg, colors.Tones, number, x, y, fontFamily, measurer);
		}

		foreach (var mark in stop.Marks)
		{
			WritePerson(svg, mark.Person, mark.X, mark.Middle, fontFamily, measurer);
		}

		foreach (var text in stop.Texts)
		{
			Text(svg, text, fontFamily, measurer);
		}
	}

	/// <summary>The pieces of a curve in runs of one task each.</summary>
	private static List<List<JourneyBezier>> ByTask(List<JourneyBezier> pieces)
	{
		var parts = new List<List<JourneyBezier>>();
		foreach (var piece in pieces)
		{
			if (parts.Count == 0 || parts[^1][^1].Task != piece.Task)
			{
				parts.Add([]);
			}

			parts[^1].Add(piece);
		}

		return parts;
	}

	private static void Area(SvgWriter svg, JourneyArea area, List<JourneyBezier> edge, JourneyColors colors)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, area.IsGood ? "stm-journey-good" : "stm-journey-bad");
		svg.WriteAttribute(SvgName.D, new CurvePath(edge, area.Middle));
		svg.WriteAttribute(SvgName.Fill, colors.Paint(area.IsGood ? JourneyMood.Smile : JourneyMood.Sad).Fill);
		svg.EndElement();
	}

	private static void Curve(SvgWriter svg, List<JourneyBezier> curve, JourneyColors colors)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-journey-curve");
		svg.WriteAttribute(SvgName.D, new CurvePath(curve, null));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, colors.Curve);
		svg.WriteAttribute(SvgName.StrokeWidth, CurveWidth);
		svg.EndElement();
	}

	/// <summary>A section's band with its name and the marks of its notes.</summary>
	private static void Section(SvgWriter svg, JourneyBand band, JourneyCurveDrawing drawing, string fontFamily, ITextMeasurer measurer, in JourneyPlayers players)
	{
		var colors = drawing.Colors;
		var played = players.Start(svg, band.Id);
		if (band.Id is { } id && players.Scales(id) && drawing.Sections[id] is { Count: > 1 } bands)
		{
			// The bands of one section are scaled about one middle.
			var all = ShapeBounds.None;
			foreach (var each in bands)
			{
				all = all.Union(each.Box);
			}

			AnimationStylesheet.WriteExtent(svg, all);
		}

		// A paint track reaches a band in a group. The layers hold one painted shape of an element, which is its first.
		var painted = played && band.Id is { } own && drawing.Sections[own][0] == band;
		if (painted)
		{
			svg.StartElement(SvgName.G);
		}

		Band(svg, band, colors.Tones[DiagramTone.Plain], drawing.CornerRadius);
		if (painted)
		{
			svg.EndElement();
		}

		// A paint track reaches every rect of a group in the section's own, and the numbered marks are not to change.
		var apart = played && band.Notes.Count > 0;
		if (apart)
		{
			svg.StartElement(SvgName.G);
		}

		foreach (var (number, x, y) in band.Notes)
		{
			NumberedMark.Write(svg, colors.Tones, number, x, y, fontFamily, measurer);
		}

		if (apart)
		{
			svg.EndElement();
		}

		if (band.Name is { } name)
		{
			Text(svg, name, fontFamily, measurer);
		}

		JourneyPlayers.End(svg, played);
	}

	/// <summary>A card or a cell, with its outline inside its bounds.</summary>
	private static void Box(SvgWriter svg, in JourneyPanel box, JourneyColors colors, double radius)
	{
		var plain = colors.Tones[DiagramTone.Plain];
		var good = colors.Tones[DiagramTone.Good];
		var (@class, fill, stroke) = box.Kind switch
		{
			JourneyPanelKind.Quote => ("stm-journey-quote-card", colors.Background, colors.Quiet),
			JourneyPanelKind.Fix => ("stm-journey-fix-card", good.Fill, good.Outline),
			JourneyPanelKind.Cell => ("stm-journey-cell-box", plain.Fill, colors.Middle),
			_ => ("stm-journey-cell-empty", "none", colors.Grid),
		};
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.X, Round(box.Bounds.MinX + 0.5));
		svg.WriteAttribute(SvgName.Y, Round(box.Bounds.MinY + 0.5));
		svg.WriteAttribute(SvgName.Width, Round(box.Bounds.MaxX - box.Bounds.MinX - 1));
		svg.WriteAttribute(SvgName.Height, Round(box.Bounds.MaxY - box.Bounds.MinY - 1));
		svg.WriteAttribute("rx", radius);
		svg.WriteAttribute("ry", radius);
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.WriteAttribute(SvgName.Stroke, stroke);
		svg.WriteAttribute(SvgName.StrokeWidth, 1);
		svg.EndElement();
	}

	/// <summary>A section's band. A side where the section goes on in another row is open and has no round corners.</summary>
	private static void Band(SvgWriter svg, JourneyBand band, TonePaint paint, double radius)
	{
		var (left, top, right, bottom) = (Round(band.Box.MinX + 0.5), Round(band.Box.MinY + 0.5), Round(band.Box.MaxX - 0.5), Round(band.Box.MaxY - 0.5));
		var (start, end) = (band.Opens ? radius : 0, band.Closes ? radius : 0);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-journey-band");
		if (band.Id is { } id)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		svg.WriteAttribute(SvgName.D, $"M{left + start},{top}L{right - end},{top}A{end},{end},0,0,1,{right},{top + end}L{right},{bottom - end}A{end},{end},0,0,1,{right - end},{bottom}L{left + start},{bottom}A{start},{start},0,0,1,{left},{bottom - start}L{left},{top + start}A{start},{start},0,0,1,{left + start},{top}Z");
		svg.WriteAttribute(SvgName.Fill, paint.Fill);
		svg.WriteAttribute(SvgName.Stroke, paint.Outline);
		svg.WriteAttribute(SvgName.StrokeWidth, 1);
		svg.EndElement();
	}

	/// <summary>The face mermaid.js gives the score: it smiles over 3 and is sad under it. The best and the worst are full.</summary>
	/// <param name="played">Whether the face is in the group of an animation, which paints only the shapes of a group in it.</param>
	private static void Face(SvgWriter svg, string id, JourneyPoint point, TonePaint paint, bool played)
	{
		var (ground, features) = Colors(point, paint);
		var (cx, cy, r) = (Round(point.X), Round(point.Y), point.Radius);
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-journey-point");
		svg.WriteAttribute(SvgName.DataId, id);
		Circle(svg, "stm-journey-face", cx, cy, r - 0.75, ground, paint.Outline);
		if (played)
		{
			svg.EndElement();
		}

		foreach (var side in (ReadOnlySpan<int>)[-1, 1])
		{
			Circle(svg, "stm-journey-eye", Round(cx + (side * r * 0.33)), Round(cy - (r * 0.22)), Round(r * 0.13), features, null);
		}

		var (corner, bend) = point.Mood switch
		{
			JourneyMood.Smile => (0.2, 0.72),
			JourneyMood.Sad => (0.52, 0.02),
			_ => (0.36, 0.36),
		};
		var x = r * 0.45;
		var y = Round(cy + (r * corner));
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{Round(cx - x)},{y}Q{cx},{Round(cy + (r * bend))},{Round(cx + x)},{y}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, features);
		svg.WriteAttribute(SvgName.StrokeWidth, Round(r * 0.15));
		svg.WriteAttribute("stroke-linecap", "round");
		svg.EndElement();
		if (!played)
		{
			svg.EndElement();
		}
	}

	/// <summary>The fill of a face, and the colour of its eyes and its mouth.</summary>
	public static (string Ground, string Features) Colors(JourneyPoint point, TonePaint paint) =>
		point.IsFull ? (paint.Outline, paint.Fill) : (paint.Fill, paint.Outline);

	private static void Circle(SvgWriter svg, string @class, double cx, double cy, double r, string fill, string? outline)
	{
		svg.StartElement("circle");
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute("cx", cx);
		svg.WriteAttribute("cy", cy);
		svg.WriteAttribute("r", r);
		svg.WriteAttribute(SvgName.Fill, fill);
		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute(SvgName.StrokeWidth, 1.5);
		}

		svg.EndElement();
	}

	private static void Straight(SvgWriter svg, in JourneyStroke line, string color, string @class, string? dash)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.D, $"M{Round(line.X1)},{Round(line.Y1)}L{Round(line.X2)},{Round(line.Y2)}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, 1);
		if (dash is not null)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, dash);
		}

		svg.EndElement();
	}

	private static string ClassOf(JourneyTextKind kind) => kind switch
	{
		JourneyTextKind.Section => "stm-journey-section",
		JourneyTextKind.Task => "stm-journey-task",
		JourneyTextKind.Score => "stm-journey-score",
		JourneyTextKind.Axis => "stm-journey-axis",
		JourneyTextKind.Quote => "stm-journey-quote",
		JourneyTextKind.FixHeading => "stm-journey-fix-heading",
		JourneyTextKind.Fix => "stm-journey-fix",
		JourneyTextKind.Lane => "stm-journey-lane",
		JourneyTextKind.Cell => "stm-journey-cell",
		_ => "stm-journey-missing",
	};

	private static void StartText(SvgWriter svg, string @class, in FontSpec font, string anchor, string color)
	{
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute("font-family", font.Family);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (font.Weight != 400)
		{
			svg.WriteAttribute("font-weight", font.Weight);
		}

		svg.WriteAttribute(SvgName.TextAnchor, anchor);
		svg.WriteAttribute(SvgName.Fill, color);
	}

	private static void Text(SvgWriter svg, JourneyText text, string fontFamily, ITextMeasurer measurer)
	{
		var font = JourneyEnhancedLayoutStep.Font(text.Kind, fontFamily);
		var height = JourneyEnhancedLayoutStep.LineHeight(text.Kind);
		var metrics = measurer.Measure("x", font);
		var baseline = text.Middle - ((text.Lines.Count - 1) * height / 2) + ((metrics.Ascent - metrics.Descent) / 2);
		StartText(svg, ClassOf(text.Kind), font, text.Kind switch { JourneyTextKind.Axis => "end", JourneyTextKind.Lane => "start", _ => "middle" }, text.Color);
		if (text.Lines.Count == 1)
		{
			svg.WriteAttribute(SvgName.X, Round(text.X));
			svg.WriteAttribute(SvgName.Y, Round(baseline));
			svg.WriteText(text.Lines[0]);
			svg.EndElement();
			return;
		}

		for (var i = 0; i < text.Lines.Count; i++)
		{
			svg.StartElement(SvgName.Tspan);
			svg.WriteAttribute(SvgName.X, Round(text.X));
			svg.WriteAttribute(SvgName.Y, Round(baseline + (i * height)));
			svg.WriteText(text.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>A curve as a path's <c>d</c>, closed along a level line when <paramref name="floor"/> gives one.</summary>
	private readonly struct CurvePath(List<JourneyBezier> pieces, double? floor) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			if (floor is { } level)
			{
				Point(ref text, "M", pieces[0].X1, level);
				Point(ref text, "L", pieces[0].X1, pieces[0].Y1);
			}
			else
			{
				Point(ref text, "M", pieces[0].X1, pieces[0].Y1);
			}

			foreach (var piece in pieces)
			{
				Point(ref text, "C", piece.X1 + piece.Third, piece.C1);
				Point(ref text, ",", piece.X2 - piece.Third, piece.C2);
				Point(ref text, ",", piece.X2, piece.Y2);
			}

			if (floor is { } end)
			{
				Point(ref text, "L", pieces[^1].X2, end);
				text.Append("Z");
			}

			written = text.Length;
			return !text.Overflowed;
		}

		private static void Point(ref SvgText text, string command, double x, double y)
		{
			text.Append(command);
			text.Append(Round(x));
			text.Append(",");
			text.Append(Round(y));
		}
	}
}

/// <summary>What the animation of a journey draws on it, and the layer and group each part of a task plays in.</summary>
/// <param name="plays">
/// Whether the source has an animation, so the curve is drawn in a part for each task. An output that plays nothing draws the
/// same parts, because a player's last frame is that drawing.
/// </param>
internal readonly struct JourneyPlayers(bool plays, AnimationStylesheet? sheet, StateDrawing? states, IReadOnlySet<string>? scaled)
{
	public bool Plays { get; } = plays;

	public StateDrawing? States { get; } = states;

	/// <summary>Whether a track scales the element, so its group needs the box that the scale is about.</summary>
	public bool Scales(string element) => scaled is not null && scaled.Contains(element);

	/// <summary>Starts the layer and the group of an element, and returns whether the element has a group.</summary>
	public bool Start(SvgWriter svg, string? element)
	{
		svg.BeginLayer(element ?? "");
		return AnimationStylesheet.StartGroup(svg, element is null ? null : sheet?.ClassOf(element));
	}

	/// <summary>Starts a part of a task that fades with it and stands still while its face is raised.</summary>
	public bool StartTexts(SvgWriter svg, string task) => Plays ? Start(svg, AnimationFollowers.TextsId(task)) : Start(svg, null);

	public static void End(SvgWriter svg, bool started)
	{
		AnimationStylesheet.EndGroup(svg, started);
		svg.EndLayer();
	}
}
