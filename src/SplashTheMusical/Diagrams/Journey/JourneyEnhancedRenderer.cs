using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>Draws a <see cref="JourneyCurveDrawing"/>, from the areas at the back to the texts at the front.</summary>
/// <remarks>Every line is a path, because <see cref="JourneyStyles"/> has a rule for every <c>line</c> element.</remarks>
internal static class JourneyEnhancedRenderer
{
	private const double CurveWidth = 2.5;

	public static void Render(JourneyCurveDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		foreach (var row in drawing.Rows)
		{
			checkpoint.Check();
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-journey-row");
			Row(svg, row, drawing, fontFamily, measurer);
			svg.EndElement();
		}

		drawing.Frame.Write(svg);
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

	private static void Row(SvgWriter svg, JourneyRow row, JourneyCurveDrawing drawing, string fontFamily, ITextMeasurer measurer)
	{
		var colors = drawing.Colors;
		foreach (var area in row.Areas)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, area.IsGood ? "stm-journey-good" : "stm-journey-bad");
			svg.WriteAttribute(SvgName.D, new CurvePath(area.Edge, area.Middle));
			svg.WriteAttribute(SvgName.Fill, colors.Paint(area.IsGood ? JourneyMood.Smile : JourneyMood.Sad).Fill);
			svg.EndElement();
		}

		foreach (var line in row.Grid)
		{
			Straight(svg, line, line.IsMiddle ? colors.Middle : colors.Grid, "stm-journey-step", null);
		}

		foreach (var line in row.Borders)
		{
			Straight(svg, line, colors.Grid, "stm-journey-border", null);
		}

		foreach (var line in row.Drops)
		{
			Straight(svg, line, colors.Middle, "stm-journey-drop", "1 3");
		}

		foreach (var line in row.Stems)
		{
			Straight(svg, line, colors.Quiet, "stm-journey-stem", null);
		}

		foreach (var band in row.Bands)
		{
			Band(svg, band, colors.Tones[DiagramTone.Plain], drawing.CornerRadius);
		}

		foreach (var curve in row.Curves)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-journey-curve");
			svg.WriteAttribute(SvgName.D, new CurvePath(curve, null));
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, colors.Curve);
			svg.WriteAttribute(SvgName.StrokeWidth, CurveWidth);
			svg.EndElement();
		}

		if (row.Onward is { } end)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-journey-onward");
			svg.WriteAttribute(SvgName.D, $"M{Round(end.X)},{Round(end.Y - 5)}L{Round(end.X + 8)},{Round(end.Y)}L{Round(end.X)},{Round(end.Y + 5)}Z");
			svg.WriteAttribute(SvgName.Fill, colors.Curve);
			svg.EndElement();
		}

		foreach (var point in row.Points)
		{
			Face(svg, point, colors.Paint(point.Mood));
		}

		foreach (var box in row.Panels)
		{
			Box(svg, box, colors, drawing.CornerRadius);
		}

		foreach (var (number, x, y) in row.Notes)
		{
			NumberedMark.Write(svg, colors.Tones, number, x, y, fontFamily, measurer);
		}

		foreach (var mark in row.Marks)
		{
			WritePerson(svg, mark.Person, mark.X, mark.Middle, fontFamily, measurer);
		}

		foreach (var text in row.Texts)
		{
			Text(svg, text, fontFamily, measurer);
		}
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
	private static void Face(SvgWriter svg, JourneyPoint point, TonePaint paint)
	{
		var (ground, features) = point.IsFull ? (paint.Outline, paint.Fill) : (paint.Fill, paint.Outline);
		var r = point.Radius;
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-journey-point");
		svg.WriteAttribute(SvgName.DataId, point.Id);
		svg.WriteAttribute(SvgName.Transform, $"translate({Round(point.X)}, {Round(point.Y)})");
		svg.StartElement("circle");
		svg.WriteAttribute("r", r - 0.75);
		svg.WriteAttribute(SvgName.Fill, ground);
		svg.WriteAttribute(SvgName.Stroke, paint.Outline);
		svg.WriteAttribute(SvgName.StrokeWidth, 1.5);
		svg.EndElement();
		foreach (var side in (ReadOnlySpan<int>)[-1, 1])
		{
			svg.StartElement("circle");
			svg.WriteAttribute("cx", Round(side * r * 0.33));
			svg.WriteAttribute("cy", Round(r * -0.22));
			svg.WriteAttribute("r", Round(r * 0.13));
			svg.WriteAttribute(SvgName.Fill, features);
			svg.EndElement();
		}

		var (corner, bend) = point.Mood switch
		{
			JourneyMood.Smile => (0.2, 0.72),
			JourneyMood.Sad => (0.52, 0.02),
			_ => (0.36, 0.36),
		};
		var x = Round(r * 0.45);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{-x},{Round(r * corner)}Q0,{Round(r * bend)},{x},{Round(r * corner)}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, features);
		svg.WriteAttribute(SvgName.StrokeWidth, Round(r * 0.15));
		svg.WriteAttribute("stroke-linecap", "round");
		svg.EndElement();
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
