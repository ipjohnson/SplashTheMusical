using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>Draws an <see cref="ErEnhancedDrawing"/>, from the groups at the back to the labels at the front.</summary>
/// <remarks>Every colour is an attribute, and no class is one that the rules of <see cref="ErStyles"/> name.</remarks>
internal static class ErEnhancedRenderer
{
	/// <summary>The <c>stroke-dasharray</c> of a relationship that is not an identifying one.</summary>
	public const string Dash = "5 4";

	private const double LineWidth = 1.5;
	private const double TurnRadius = 5;

	// The signs of a cardinality, by how far they are from the card.
	private const double FootLength = 10;
	private const double FootHalf = 5;
	private const double BarHalf = 5;
	private const double CircleRadius = 3.5;

	public static void Render(ErEnhancedDrawing drawing, SvgWriter svg, string svgId, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var texts = new Texts(fontFamily, measurer);
		if (drawing.Sheen is { } sheen)
		{
			FlowchartEffects.WriteSheenGradient(svg, svgId, sheen);
		}

		if (drawing.Areas.Count > 0)
		{
			Start(svg, "stm-er-groups");
			foreach (var area in drawing.Areas)
			{
				checkpoint.Check();
				Start(svg, "stm-er-group");
				svg.WriteAttribute("data-et", "cluster");
				svg.WriteAttribute(SvgName.DataId, area.Id);
				Box(svg, area.Box, drawing.CornerRadius, area.Paint.Fill, area.Paint, "stm-er-area");
				svg.EndElement();
			}

			svg.EndElement();
		}

		Start(svg, "stm-er-relationships");
		foreach (var line in drawing.Lines)
		{
			checkpoint.Check();
			Line(svg, line, drawing);
		}

		svg.EndElement();
		Start(svg, "stm-er-tables");
		foreach (var card in drawing.Cards)
		{
			checkpoint.Check();
			Card(svg, card, drawing, texts, svgId, checkpoint);
		}

		svg.EndElement();
		Start(svg, "stm-er-labels");
		foreach (var area in drawing.Areas)
		{
			if (area.IsCrossed)
			{
				Box(svg, new SequenceRect(area.TitleX - 2, area.TitleY - 1, area.TitleWidth + 4, area.TitleHeight + 2), 3, area.Paint.Fill, null, "stm-er-title-box");
			}

			texts.Write(svg, area.Title, ErTextKind.Group, area.TitleX, area.TitleY + (area.TitleHeight / 2), false, area.Paint.Name);
			Tags(svg, area.Tags, area.TitleX + ErTagged.Left(area.Title), area.TitleY + ((area.TitleHeight - area.Tags.Height) / 2), drawing, texts);
		}

		foreach (var line in drawing.Lines)
		{
			checkpoint.Check();
			if (line.HasLabel)
			{
				Box(svg, line.LabelBox, 3, line.LabelFill, null, "stm-er-label-box");
				var left = line.LabelX - (line.LabelWidth / 2);
				texts.Write(svg, line.Label, ErTextKind.Label, left + (line.Label.Width / 2), line.LabelY, true, drawing.Colors.Text);
				Tags(svg, line.Tags, left + ErTagged.Left(line.Label), line.LabelY - (line.Tags.Height / 2), drawing, texts);
			}
		}

		svg.EndElement();
		drawing.Frame.Write(svg);
	}

	/// <summary>Writes a line from <paramref name="x1"/> to <paramref name="x2"/> with a cardinality at its second end, for the legend.</summary>
	public static void WriteSample(SvgWriter svg, ErCardinality cardinality, double x1, double x2, double y, string color, string behind)
	{
		Stroke(svg, $"M{Round(x1)},{Round(y)}L{Round(x2)},{Round(y)}", color, "stm-er-line", null);
		Signs(svg, cardinality, new PathPoint(x2, y), ErSide.Left, color, behind);
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Start(SvgWriter svg, string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	private static void Box(SvgWriter svg, SequenceRect box, double radius, string fill, ErPaint? outline, string @class)
	{
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.X, Round(box.X));
		svg.WriteAttribute(SvgName.Y, Round(box.Y));
		svg.WriteAttribute(SvgName.Width, Round(box.Width));
		svg.WriteAttribute(SvgName.Height, Round(box.Height));
		if (radius > 0)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}

		svg.WriteAttribute(SvgName.Fill, fill);
		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline.Outline);
			svg.WriteAttribute(SvgName.StrokeWidth, outline.OutlineWidth);
			if (outline.OutlineDash is { } dash)
			{
				svg.WriteAttribute(SvgName.StrokeDashArray, dash);
			}
		}

		svg.EndElement();
	}

	private static void Card(SvgWriter svg, ErCard card, ErEnhancedDrawing drawing, Texts texts, string svgId, Checkpoint checkpoint)
	{
		var (paint, box, radius) = (card.Paint, card.Box, drawing.CornerRadius);
		Start(svg, "stm-er-table");
		svg.WriteAttribute("data-et", "entity");
		svg.WriteAttribute(SvgName.DataId, card.Name);
		if (drawing.Shadow is { } shadow)
		{
			FlowchartEffects.WriteRectShadow(svg, Round(box.X), Round(box.Y), Round(box.Width), Round(box.Height), radius, shadow);
		}

		Box(svg, box, radius, card.Rows.Count > 0 ? paint.Body : paint.Fill, null, "stm-er-card");
		if (card.Rows.Count > 0)
		{
			Head(svg, card, radius);
		}

		if (drawing.Sheen is not null)
		{
			FlowchartEffects.WriteRectSheen(svg, Round(box.X), Round(box.Y), Round(box.Width), Round(box.Height), radius, svgId);
		}

		HeadTexts(svg, card, drawing, texts);
		for (var i = 0; i < card.Rows.Count; i++)
		{
			checkpoint.Check();
			var row = card.Rows[i];
			Start(svg, "stm-er-row");
			svg.WriteAttribute("data-et", "column");
			if (i > 0)
			{
				Rule(svg, card, row.Top, paint.Rule);
			}

			Row(svg, card, row, drawing, texts);
			svg.EndElement();
		}

		if (card.Foot.Parts.Count > 0)
		{
			Start(svg, "stm-er-foot");
			Rule(svg, card, card.FootTop, card.Rows.Count > 0 ? paint.Outline : paint.Rule);
			Parts(svg, card.Foot, card.X + card.KeysX, card.Y + card.FootTop + ErCard.FootPad, paint, texts);
			svg.EndElement();
		}

		Box(svg, box, radius, "none", paint, "stm-er-outline");
		svg.EndElement();
	}

	private static void HeadTexts(SvgWriter svg, ErCard card, ErEnhancedDrawing drawing, Texts texts)
	{
		var (head, paint, top) = (card.Head, card.Paint, card.Y + ((card.HeadHeight - card.Head.Height) / 2));
		if (head.IsCentred)
		{
			texts.Write(svg, head.Title, ErTextKind.Table, card.X + (card.Width / 2), card.Y + (card.HeadHeight / 2), true, paint.Name);
			return;
		}

		var left = card.X + card.KeysX;
		texts.Write(svg, head.Title, ErTextKind.Table, left, top + (head.Title.Height / 2), false, paint.Name);
		if (head.Count.Lines.Count > 0)
		{
			// The number stands at the height of the name's first line.
			var middle = top + ((ErEnhancedLayoutStep.LineHeight(ErTextKind.Table) - ErEnhancedLayoutStep.LineHeight(ErTextKind.Count) + head.Count.Height) / 2);
			texts.Write(svg, head.Count, ErTextKind.Count, card.Right - card.KeysX - head.Count.Width, middle, false, paint.About);
		}

		Tags(svg, head.Tags, left + head.TagsX, top + head.TagsY, drawing, texts);
		texts.Write(svg, head.About, ErTextKind.About, left, top + head.AboutY + (head.About.Height / 2), false, paint.About);
	}

	/// <summary>Writes the pills of the marks and the numbers of the notes from their left and their top.</summary>
	private static void Tags(SvgWriter svg, ErTags tags, double left, double top, ErEnhancedDrawing drawing, Texts texts)
	{
		var paint = drawing.Tones[DiagramTone.Plain];
		foreach (var tag in tags.Items)
		{
			var (x, y) = (left + tag.X, top + tag.Y);
			if (tag.Note is not null)
			{
				texts.WriteNumber(svg, drawing.Tones, tag.Number, x + (tag.Width / 2), y + (tag.Height / 2));
				continue;
			}

			// The outline stands inside the pill, as in the legend.
			Start(svg, "stm-er-tag");
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.Class, "stm-er-mark");
			svg.WriteAttribute(SvgName.X, Round(x + 0.5));
			svg.WriteAttribute(SvgName.Y, Round(y + 0.5));
			svg.WriteAttribute(SvgName.Width, Round(tag.Width - 1));
			svg.WriteAttribute(SvgName.Height, Round(tag.Height - 1));
			svg.WriteAttribute("rx", 7.5);
			svg.WriteAttribute("ry", 7.5);
			svg.WriteAttribute(SvgName.Fill, paint.Fill);
			svg.WriteAttribute(SvgName.Stroke, paint.Outline);
			svg.WriteAttribute(SvgName.StrokeWidth, 1);
			svg.EndElement();
			texts.Write(svg, tag.Name, ErTextKind.Mark, x + ErEnhancedLayoutStep.PillPadX, y + (tag.Height / 2), false, paint.Text);
			svg.EndElement();
		}
	}

	private static void Parts(SvgWriter svg, ErParts parts, double left, double top, ErPaint paint, Texts texts)
	{
		foreach (var part in parts.Parts)
		{
			var color = part.Kind is ErTextKind.Values or ErTextKind.NoteHeading ? paint.Text : paint.Quiet;
			texts.Write(svg, part.Text, part.Kind, left, top + part.Top + (part.Text.Height / 2), false, color);
		}
	}

	/// <summary>The part of a card with the table's name, which is round at the top alone.</summary>
	private static void Head(SvgWriter svg, ErCard card, double radius)
	{
		var (left, top, right, bottom) = (Round(card.X), Round(card.Y), Round(card.Right), Round(card.Y + card.HeadHeight));
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-er-head");
		svg.WriteAttribute(SvgName.D, $"M{left},{bottom}L{left},{Round(top + radius)}Q{left},{top},{Round(left + radius)},{top}L{Round(right - radius)},{top}Q{right},{top},{right},{Round(top + radius)}L{right},{bottom}Z");
		svg.WriteAttribute(SvgName.Fill, card.Paint.Fill);
		svg.EndElement();
		Rule(svg, card, card.HeadHeight, card.Paint.Outline);
	}

	private static void Rule(SvgWriter svg, ErCard card, double top, string color)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-er-rule");
		svg.WriteAttribute(SvgName.D, $"M{Round(card.X)},{Round(card.Y + top)}L{Round(card.Right)},{Round(card.Y + top)}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, 1);
		svg.EndElement();
	}

	private static void Row(SvgWriter svg, ErCard card, ErRow row, ErEnhancedDrawing drawing, Texts texts)
	{
		var (paint, middle) = (card.Paint, card.Y + row.Middle);
		for (var i = 0; i < row.Keys.Count; i++)
		{
			var x = card.X + card.KeysX + (i * ErEnhancedLayoutStep.KeyWidth);
			ErKeySign.Write(svg, row.Keys[i], x + (ErEnhancedLayoutStep.KeySignWidth / 2), middle, paint.Text);
			texts.Write(svg, ErKeySign.Letters(row.Keys[i]), ErTextKind.Key, x + ErEnhancedLayoutStep.KeySignWidth + 3, middle, paint.Quiet);
		}

		texts.Write(svg, row.Name, ErEnhancedLayoutStep.NameKind(row.Keys), card.X + card.NameX, middle, false, paint.Text);
		texts.Write(svg, row.Type, ErTextKind.Type, card.X + card.TypeX, middle, false, paint.Quiet);
		Tags(svg, row.Tags, card.X + card.TagsX, middle - (row.Tags.Height / 2), drawing, texts);
		Parts(svg, row.Details, card.X + card.DetailsX, middle - (row.Details.Height / 2), paint, texts);
	}

	private static void Line(SvgWriter svg, ErLine line, ErEnhancedDrawing drawing)
	{
		var color = drawing.Colors.Line;
		Start(svg, "stm-er-relationship");
		svg.WriteAttribute("data-et", "edge");
		svg.WriteAttribute(SvgName.DataId, line.Id);
		svg.WriteAttribute("data-from", NameOf(line.From, drawing));
		svg.WriteAttribute("data-to", NameOf(line.To, drawing));
		var points = line.Points;
		var handler = new SvgValueHandler(0, 0, svg);
		handler.AppendLiteral("M");
		Append(ref handler, points[0]);
		for (var i = 1; i < points.Count; i++)
		{
			var (here, before) = (points[i], points[i - 1]);
			if (i < points.Count - 1)
			{
				// A turn is round where both of its parts are long enough.
				var after = points[i + 1];
				var (reach, leave) = (Distance(before, here), Distance(here, after));
				var radius = Math.Min(TurnRadius, Math.Min(reach, leave) / 2);
				handler.AppendLiteral("L");
				Append(ref handler, Toward(here, before, radius / reach));
				handler.AppendLiteral("Q");
				Append(ref handler, here);
				handler.AppendLiteral(",");
				Append(ref handler, Toward(here, after, radius / leave));
			}
			else
			{
				handler.AppendLiteral("L");
				Append(ref handler, here);
			}
		}

		Stroke(svg, ref handler, color, "stm-er-line", line.IsDashed ? Dash : null);
		Signs(svg, line.From.Cardinality, line.From.Point, line.From.Side, color, line.From.Behind);
		Signs(svg, line.To.Cardinality, line.To.Point, line.To.Side, color, line.To.Behind);
		svg.EndElement();
	}

	private static string NameOf(ErEnd end, ErEnhancedDrawing drawing) => end.Card >= 0 ? drawing.Cards[end.Card].Name : drawing.Areas[end.Area].Id;

	private static void Append(ref SvgValueHandler handler, PathPoint point)
	{
		handler.AppendFormatted(Round(point.X));
		handler.AppendLiteral(",");
		handler.AppendFormatted(Round(point.Y));
	}

	private static double Distance(PathPoint a, PathPoint b) => Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));

	private static PathPoint Toward(PathPoint from, PathPoint to, double share) => new(from.X + ((to.X - from.X) * share), from.Y + ((to.Y - from.Y) * share));

	/// <summary>
	/// The signs of a cardinality at the end of a line: a crow's foot on the card for many, a bar for one, and a circle for
	/// zero.
	/// </summary>
	/// <param name="side">The side of the card that <paramref name="at"/> is on, which the signs stand out from.</param>
	private static void Signs(SvgWriter svg, ErCardinality cardinality, PathPoint at, ErSide side, string color, string behind)
	{
		var (dx, dy) = side switch
		{
			ErSide.Top => (0, -1),
			ErSide.Bottom => (0, 1),
			ErSide.Left => (-1, 0),
			_ => (1, 0),
		};
		const string Class = "stm-er-sign";

		// A point so far out from the card and so far to the side of the line.
		double X(double away, double aside) => Round(at.X + (dx * away) + (dy * aside));
		double Y(double away, double aside) => Round(at.Y + (dy * away) + (dx * aside));
		void Circle(double away)
		{
			svg.StartElement("circle");
			svg.WriteAttribute(SvgName.Class, Class);
			svg.WriteAttribute("cx", X(away, 0));
			svg.WriteAttribute("cy", Y(away, 0));
			svg.WriteAttribute("r", CircleRadius);
			svg.WriteAttribute(SvgName.Fill, behind);
			svg.WriteAttribute(SvgName.Stroke, color);
			svg.WriteAttribute(SvgName.StrokeWidth, LineWidth);
			svg.EndElement();
		}

		switch (cardinality)
		{
			case ErCardinality.OnlyOne:
				Stroke(svg, $"M{X(6, -BarHalf)},{Y(6, -BarHalf)}L{X(6, BarHalf)},{Y(6, BarHalf)}M{X(10, -BarHalf)},{Y(10, -BarHalf)}L{X(10, BarHalf)},{Y(10, BarHalf)}", color, Class, null);
				break;
			case ErCardinality.ZeroOrOne:
				Stroke(svg, $"M{X(6, -BarHalf)},{Y(6, -BarHalf)}L{X(6, BarHalf)},{Y(6, BarHalf)}", color, Class, null);
				Circle(6 + 3 + CircleRadius);
				break;
			case ErCardinality.OneOrMore:
				Stroke(svg, $"M{X(0, -FootHalf)},{Y(0, -FootHalf)}L{X(FootLength, 0)},{Y(FootLength, 0)}L{X(0, FootHalf)},{Y(0, FootHalf)}M{X(FootLength, 0)},{Y(FootLength, 0)}L{X(0, 0)},{Y(0, 0)}M{X(13, -BarHalf)},{Y(13, -BarHalf)}L{X(13, BarHalf)},{Y(13, BarHalf)}", color, Class, null);
				break;
			case ErCardinality.ZeroOrMore:
				Stroke(svg, $"M{X(0, -FootHalf)},{Y(0, -FootHalf)}L{X(FootLength, 0)},{Y(FootLength, 0)}L{X(0, FootHalf)},{Y(0, FootHalf)}M{X(FootLength, 0)},{Y(FootLength, 0)}L{X(0, 0)},{Y(0, 0)}", color, Class, null);
				Circle(FootLength + CircleRadius);
				break;
			default:
				break;
		}
	}

	private static void Stroke(SvgWriter svg, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument("svg")] ref SvgValueHandler d, string color, string @class, string? dash)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.D, d.Text);
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, LineWidth);
		if (dash is not null)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, dash);
		}

		svg.EndElement();
	}

	private static string ClassOf(ErTextKind kind) => kind switch
	{
		ErTextKind.Table => "stm-er-name",
		ErTextKind.Group => "stm-er-group-title",
		ErTextKind.PrimaryKey or ErTextKind.Column => "stm-er-column",
		ErTextKind.Type => "stm-er-type",
		ErTextKind.Comment => "stm-er-comment",
		ErTextKind.Key => "stm-er-key",
		ErTextKind.About => "stm-er-about",
		ErTextKind.Count => "stm-er-count",
		ErTextKind.Mark => "stm-er-mark-name",
		ErTextKind.Values => "stm-er-values",
		ErTextKind.Note => "stm-er-note",
		ErTextKind.NoteHeading => "stm-er-note-heading",
		_ => "stm-er-label",
	};

	/// <summary>Writes the texts in the font of the render.</summary>
	private readonly struct Texts(string fontFamily, ITextMeasurer measurer)
	{
		/// <param name="middle">The middle of the whole text, from its top to its bottom.</param>
		public void Write(SvgWriter svg, ErText text, ErTextKind kind, double x, double middle, bool isCentred, string color)
		{
			if (text.Lines.Count == 0)
			{
				return;
			}

			var height = ErEnhancedLayoutStep.LineHeight(kind);
			var baseline = Begin(svg, kind, isCentred, color) + middle - ((text.Lines.Count - 1) * height / 2);
			if (text.Lines.Count == 1)
			{
				svg.WriteAttribute(SvgName.X, Round(x));
				svg.WriteAttribute(SvgName.Y, Round(baseline));
				svg.WriteText(text.Lines[0]);
				svg.EndElement();
				return;
			}

			for (var i = 0; i < text.Lines.Count; i++)
			{
				svg.StartElement(SvgName.Tspan);
				svg.WriteAttribute(SvgName.X, Round(x));
				svg.WriteAttribute(SvgName.Y, Round(baseline + (i * height)));
				svg.WriteText(text.Lines[i]);
				svg.EndElement();
			}

			svg.EndElement();
		}

		public void WriteNumber(SvgWriter svg, DiagramTones tones, int number, double x, double y) =>
			NumberedMark.Write(svg, tones, number, x, y, fontFamily, measurer);

		public void Write(SvgWriter svg, string text, ErTextKind kind, double x, double middle, string color)
		{
			var baseline = Begin(svg, kind, false, color) + middle;
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(baseline));
			svg.WriteText(text);
			svg.EndElement();
		}

		// Starts the element, and gives how far under its middle a line's baseline is.
		private double Begin(SvgWriter svg, ErTextKind kind, bool isCentred, string color)
		{
			var font = ErEnhancedLayoutStep.Font(kind, fontFamily);
			svg.StartElement(SvgName.TextElement);
			svg.WriteAttribute(SvgName.Class, ClassOf(kind));
			svg.WriteAttribute("font-family", fontFamily);
			svg.WriteAttribute(SvgName.FontSize, font.Size);
			if (font.Weight != 400)
			{
				svg.WriteAttribute("font-weight", font.Weight);
			}

			if (isCentred)
			{
				svg.WriteAttribute(SvgName.TextAnchor, "middle");
			}

			svg.WriteAttribute(SvgName.Fill, color);
			var metrics = measurer.Measure("x", font);
			return (metrics.Ascent - metrics.Descent) / 2;
		}
	}
}
