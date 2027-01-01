using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>Draws an <see cref="ErEnhancedDrawing"/>, from the groups at the back to the labels at the front.</summary>
/// <remarks>Every colour is an attribute, and no class is one that the rules of <see cref="ErStyles"/> name, but for the
/// <c>label</c> around the texts of a card, which have a font and a colour of their own.</remarks>
internal static class ErEnhancedRenderer
{
	/// <summary>The <c>stroke-dasharray</c> of a relationship that is not an identifying one.</summary>
	public const string Dash = "5 4";

	/// <summary>The width of a relationship's line.</summary>
	public const double LineWidth = 1.5;

	// The signs of a cardinality, by how far they are from the card.
	private const double FootLength = 10;
	private const double FootHalf = 5;
	private const double BarHalf = 5;
	private const double CircleRadius = 3.5;

	/// <param name="players">What an animation of the diagram draws, each part of it empty for a diagram that plays none.</param>
	public static void Render(ErEnhancedDrawing drawing, SvgWriter svg, string svgId, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, AnimationPlayers players = default)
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
				var played = players.Start(svg, area.Id);
				Start(svg, "stm-er-group");
				svg.WriteAttribute("data-et", "cluster");
				svg.WriteAttribute(SvgName.DataId, area.Id);
				Box(svg, area.Box, drawing.CornerRadius, area.Paint.Fill, area.Paint, "stm-er-area");
				svg.EndElement();
				Extent(svg, area.Id, ErAnimation.Bounds(area), players);
				AnimationPlayers.End(svg, played);
			}

			svg.EndElement();
		}

		if (drawing.Shadow is { } shadow)
		{
			// Under the lines, whose signs stand where the shadow of a card falls.
			Start(svg, "stm-er-shadows");
			foreach (var card in drawing.Cards)
			{
				checkpoint.Check();
				var (box, played) = (card.Box, players.Start(svg, card.Id));
				FlowchartEffects.WriteRectShadow(svg, Round(box.X), Round(box.Y), Round(box.Width), Round(box.Height), drawing.CornerRadius, shadow);
				svg.BeginEffect(apart: false);
				Extent(svg, card.Id, ErAnimation.Bounds(card, shadow), players);
				svg.EndEffect(apart: false);
				AnimationPlayers.End(svg, played);
			}

			svg.EndElement();
		}

		Start(svg, "stm-er-relationships");
		foreach (var line in drawing.Lines)
		{
			checkpoint.Check();
			var played = players.Start(svg, line.Id);
			Line(svg, line, drawing, played);
			Extent(svg, line.Id, ErAnimation.Bounds(line), players);
			players.Sheet?.WriteTravels(svg, line.Id);
			AnimationPlayers.End(svg, played);
			players.States?.WriteLink(svg, line.Id, ErAnimation.Path(line), LineWidth, line.IsDashed ? Dash : null);
			players.Messages?.WriteLink(svg, line.Id);
		}

		svg.EndElement();
		if (players.States is { } behind)
		{
			States(svg, drawing, behind, isBehind: true);
		}

		Start(svg, "stm-er-tables");
		foreach (var card in drawing.Cards)
		{
			checkpoint.Check();
			var played = players.Start(svg, card.Id);
			Card(svg, card, drawing, texts, svgId, checkpoint);
			if (drawing.Shadow is not null)
			{
				Extent(svg, card.Id, ErAnimation.Bounds(card, drawing.Shadow), players);
			}

			AnimationPlayers.End(svg, played);
		}

		svg.EndElement();
		Start(svg, "stm-er-labels");
		foreach (var area in drawing.Areas)
		{
			var played = players.Start(svg, area.Id);
			if (area.IsCrossed)
			{
				Box(svg, new SequenceRect(area.TitleX - 2, area.TitleY - 1, area.TitleWidth + 4, area.TitleHeight + 2), 3, area.Paint.Fill, null, "stm-er-title-box");
			}

			texts.Write(svg, area.Title, ErTextKind.Group, area.TitleX, area.TitleY + (area.TitleHeight / 2), false, area.Paint.Name);
			if (area.Tags.Items.Count > 0)
			{
				// A paint track of the group reaches each rect of a group in its own.
				Start(svg, "stm-er-tags");
				Tags(svg, area.Tags, area.TitleX + ErTagged.Left(area.Title), area.TitleY + ((area.TitleHeight - area.Tags.Height) / 2), drawing, texts);
				svg.EndElement();
			}

			Extent(svg, area.Id, ErAnimation.Bounds(area), players);
			AnimationPlayers.End(svg, played);
		}

		foreach (var line in drawing.Lines)
		{
			checkpoint.Check();
			if (line.HasLabel)
			{
				var played = players.Start(svg, line.Id);
				Box(svg, line.LabelBox, 3, line.LabelFill, null, "stm-er-label-box");
				var left = line.LabelX - (line.LabelWidth / 2);
				texts.Write(svg, line.Label, ErTextKind.Label, left + (line.Label.Width / 2), line.LabelY, true, drawing.Colors.Text);
				Tags(svg, line.Tags, left + ErTagged.Left(line.Label), line.LabelY - (line.Tags.Height / 2), drawing, texts);
				Extent(svg, line.Id, ErAnimation.Bounds(line), players);
				AnimationPlayers.End(svg, played);
			}
		}

		svg.EndElement();
		drawing.Frame.Write(svg);
		if (players.States is { } states)
		{
			States(svg, drawing, states, isBehind: false);
		}

		if (players.Messages is { } messages)
		{
			Tokens(svg, drawing, messages);
		}
	}

	/// <summary>The box that a scale of the element is about, in each of its groups.</summary>
	private static void Extent(SvgWriter svg, string element, ShapeBounds box, AnimationPlayers players)
	{
		if (players.Scales(element))
		{
			AnimationStylesheet.WriteExtent(svg, box);
		}
	}

	/// <summary>The replicas of the tables behind them, or the marks, badges, counts and meters in front of everything else.</summary>
	private static void States(SvgWriter svg, ErEnhancedDrawing drawing, StateDrawing states, bool isBehind)
	{
		var started = false;
		foreach (var card in drawing.Cards)
		{
			if (!(isBehind ? states.DrawsBehind(card.Id) : states.Draws(card.Id)))
			{
				continue;
			}

			if (!started)
			{
				Start(svg, isBehind ? "stm-replicas" : "stm-states");
				started = true;
			}

			var (x, y, width, height) = (Round(card.X + (card.Width / 2)), Round(card.Y + (card.Height / 2)), Round(card.Width), Round(card.Height));
			if (isBehind)
			{
				states.WriteBehind(svg, card.Id, x, y, width, height);
			}
			else
			{
				states.WriteOn(svg, card.Id, x, y, width, height);
			}
		}

		if (started)
		{
			svg.EndElement();
		}
	}

	/// <summary>The tokens of the travels, in front of the states.</summary>
	private static void Tokens(SvgWriter svg, ErEnhancedDrawing drawing, MessageDrawing messages)
	{
		var started = false;
		foreach (var line in drawing.Lines)
		{
			if (!messages.DrawsTokens(line.Id))
			{
				continue;
			}

			if (!started)
			{
				Start(svg, "stm-tokens");
				started = true;
			}

			messages.WriteTokens(svg, line.Id);
		}

		if (started)
		{
			svg.EndElement();
		}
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

	/// <remarks>
	/// The card itself is the first shape and the one a paint track changes, in both players: its fill shows in the head, and
	/// what stands on it is in a group of the class <c>label</c>, which <see cref="AnimationStylesheet"/> leaves as it is.
	/// </remarks>
	private static void Card(SvgWriter svg, ErCard card, ErEnhancedDrawing drawing, Texts texts, string svgId, Checkpoint checkpoint)
	{
		var (paint, box, radius) = (card.Paint, card.Box, drawing.CornerRadius);
		Start(svg, "stm-er-table");
		svg.WriteAttribute("data-et", "entity");
		svg.WriteAttribute(SvgName.DataId, card.Name);
		Box(svg, box, radius, paint.Fill, paint, "stm-er-card");
		Start(svg, "stm-er-content label");
		if (card.Rows.Count > 0)
		{
			Body(svg, card, radius);
		}

		if (drawing.Sheen is { } sheen && Keeps(sheen, card))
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

		svg.EndElement();
		svg.EndElement();
	}

	/// <summary>Whether every text of the card can be read with the sheen under it.</summary>
	private static bool Keeps(LookSheen sheen, ErCard card)
	{
		var paint = card.Paint;
		return sheen.KeepsReadable(paint.Name, paint.Fill) && (card.Rows.Count == 0 || sheen.KeepsReadable(paint.Text, paint.Body));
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

	/// <summary>The part of a card under its head, which is round at the bottom alone. It leaves the card's outline free.</summary>
	private static void Body(SvgWriter svg, ErCard card, double radius)
	{
		var inset = card.Paint.OutlineWidth / 2;
		var turn = Math.Max(0, radius - inset);
		var (left, top, right, bottom) = (Round(card.X + inset), Round(card.Y + card.HeadHeight), Round(card.Right - inset), Round(card.Bottom - inset));
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-er-body");
		svg.WriteAttribute(SvgName.D, $"M{left},{top}L{right},{top}L{right},{Round(bottom - turn)}Q{right},{bottom},{Round(right - turn)},{bottom}L{Round(left + turn)},{bottom}Q{left},{bottom},{left},{Round(bottom - turn)}Z");
		svg.WriteAttribute(SvgName.Fill, card.Paint.Body);
		svg.EndElement();
		Rule(svg, card, card.HeadHeight, card.Paint.Outline);
	}

	private static void Rule(SvgWriter svg, ErCard card, double top, string color)
	{
		var inset = card.Paint.OutlineWidth / 2;
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-er-rule");
		svg.WriteAttribute(SvgName.D, $"M{Round(card.X + inset)},{Round(card.Y + top)}L{Round(card.Right - inset)},{Round(card.Y + top)}");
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

	/// <param name="played">
	/// Whether the relationship is in the group of an animation, which paints its line by the line's own attributes.
	/// </param>
	private static void Line(SvgWriter svg, ErLine line, ErEnhancedDrawing drawing, bool played)
	{
		var color = drawing.Colors.Line;
		if (!played)
		{
			Start(svg, "stm-er-relationship");
			Data(svg, line, drawing);
		}

		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-er-line");
		svg.WriteAttribute(SvgName.D, new ErLinePath(line.Points));
		LinePaint(svg, color, line.IsDashed ? Dash : null);
		if (played)
		{
			svg.WriteAttribute("data-edge", "true");
			Data(svg, line, drawing);
		}

		svg.EndElement();
		Signs(svg, line.From.Cardinality, line.From.Point, line.From.Side, color, line.From.Behind);
		Signs(svg, line.To.Cardinality, line.To.Point, line.To.Side, color, line.To.Behind);
		svg.EndMarkers();
		if (!played)
		{
			svg.EndElement();
		}
	}

	private static void Data(SvgWriter svg, ErLine line, ErEnhancedDrawing drawing)
	{
		svg.WriteAttribute("data-et", "edge");
		svg.WriteAttribute(SvgName.DataId, line.Id);
		svg.WriteAttribute("data-from", NameOf(line.From, drawing));
		svg.WriteAttribute("data-to", NameOf(line.To, drawing));
	}

	private static string NameOf(ErEnd end, ErEnhancedDrawing drawing) => end.Card >= 0 ? drawing.Cards[end.Card].Name : drawing.Areas[end.Area].Id;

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
		LinePaint(svg, color, dash);
		svg.EndElement();
	}

	private static void LinePaint(SvgWriter svg, string color, string? dash)
	{
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, LineWidth);
		if (dash is not null)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, dash);
		}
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
