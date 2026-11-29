using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>Where a line of SVG text sits on its <c>y</c>.</summary>
internal enum ZenUmlBaseline
{
	Alphabetic,

	/// <summary><c>dominant-baseline: central</c>: the middle between the ascent and the descent.</summary>
	Central,

	/// <summary><c>dominant-baseline: middle</c>: half the x-height above the baseline.</summary>
	Middle,
}

/// <summary>
/// The boxes of the drawn parts the oracle's ZenUML extractor names, as a browser's client rects give them: a text by
/// its advance and its whole-pixel ascent and descent, a shape by its geometry without its stroke, and a group by the
/// union of what it holds. They follow the drawing of <see cref="ZenUmlRenderer"/>.
/// </summary>
internal static class ZenUmlBoxes
{
	internal const string FontFamily = "Helvetica, Verdana, serif";

	/// <summary>Liberation Sans's x-height of 1082 units in 2048.</summary>
	private const double XHeight = 1082.0 / 2048;

	public static List<ZenUmlBox> Of(ZenUmlLayout layout, ITextMeasurer measurer)
	{
		var boxes = new List<ZenUmlBox>();
		if (layout.Title is { } title && Text(measurer, title, 5, TitleY, 16, 600, 0, ZenUmlBaseline.Central) is { } titleBox)
		{
			boxes.Add(new ZenUmlBox("title", title, titleBox));
		}

		var dx = layout.ContentX;
		var dy = layout.ContentY;
		void Add(string kind, string name, ZenUmlRect? rect)
		{
			if (rect is { } r)
			{
				boxes.Add(new ZenUmlBox(kind, name, r.Offset(dx, dy)));
			}
		}

		foreach (var p in layout.Participants)
		{
			Add("participant", p.Name, Participant(measurer, p));
		}

		foreach (var g in layout.Groups)
		{
			var rect = new ZenUmlRect(g.X - 0.5, g.Y - 2, g.Width + 1, g.Height + 1.5);
			Add("group", g.Name, Union(rect, Text(measurer, g.Name, g.X + (g.Width / 2), g.Y + 10, 13, 400, 0.5, ZenUmlBaseline.Middle)));
		}

		foreach (var m in layout.Messages)
		{
			Add("message", m.From + " --> " + m.To, Message(measurer, m));
		}

		foreach (var s in layout.SelfCalls)
		{
			Add("message", s.Participant + " --> " + s.Participant, SelfCall(measurer, s));
		}

		foreach (var c in layout.Creations)
		{
			Add("message", c.Message.From + " --> " + c.Message.To, Creation(measurer, c));
		}

		foreach (var r in layout.Returns)
		{
			Add("message", r.From + " --> " + r.To, Return(measurer, r));
		}

		foreach (var f in layout.Fragments)
		{
			var kind = f.Kind == "tcf" ? "try" : f.Kind;
			var condition = Norm(f.Label);
			Add("fragment", condition.Length > 0 ? kind + " " + condition : kind, Fragment(measurer, f));
		}

		return boxes;
	}

	/// <summary>The <c>y</c> of the title: the middle of the header above its line at 33.5.</summary>
	internal const double TitleY = (ZenUmlLayoutStep.FrameHeaderHeight + ZenUmlLayoutStep.ContentPaddingTop - 0.5) / 2;

	/// <summary>
	/// The box of a <c>text</c> at <paramref name="x"/>, <paramref name="y"/>, or <c>null</c> when it draws nothing.
	/// </summary>
	/// <param name="anchor">0 for <c>start</c>, 0.5 for <c>middle</c> and 1 for <c>end</c>.</param>
	/// <param name="width">The width <c>textLength</c> sets, or <c>null</c>.</param>
	internal static ZenUmlRect? Text(ITextMeasurer measurer, string text, double x, double y, double size, int weight, double anchor, ZenUmlBaseline baseline, double? width = null)
	{
		var shown = Norm(text);
		if (shown.Length == 0)
		{
			return null;
		}

		var metrics = measurer.Measure(shown, new FontSpec(FontFamily, size, weight));
		var advance = width ?? Math.Ceiling(metrics.Width * 64) / 64;
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var line = baseline switch
		{
			ZenUmlBaseline.Central => y + ((ascent - descent) / 2),
			ZenUmlBaseline.Middle => y + (size * XHeight / 2),
			_ => y,
		};
		return new ZenUmlRect(x - (advance * anchor), line - ascent, advance, ascent + descent);
	}

	/// <summary>The advance of a text as <see cref="Text"/> measures it.</summary>
	internal static double Advance(ITextMeasurer measurer, string text, double size, int weight = 400)
	{
		var shown = Norm(text);
		return shown.Length == 0 ? 0 : Math.Ceiling(measurer.Measure(shown, new FontSpec(FontFamily, size, weight)).Width * 64) / 64;
	}

	/// <summary>SVG text's white space: each run of space one space, and none at the ends.</summary>
	internal static string Norm(string text) => string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));

	private static ZenUmlRect Union(ZenUmlRect rect, ZenUmlRect? other) => other is { } o ? rect.Union(o) : rect;

	private static ZenUmlRect Participant(ITextMeasurer measurer, ZenUmlParticipantGeometry p)
	{
		var rect = new ZenUmlRect(p.X - (p.Width / 2) + 1, p.Y + 1, p.Width - 2, p.Height - 2);
		if (p.IsStarter)
		{
			return rect;
		}

		var label = ZenUmlRenderer.ParticipantLabel(p);
		rect = Union(rect, Text(measurer, p.Label, label.X, label.Y, 16, 400, label.Anchor, ZenUmlBaseline.Central, p.Name.Contains(':', StringComparison.Ordinal) ? p.LabelWidth : null));
		if (p.Stereotype is { } stereotype)
		{
			rect = Union(rect, Text(measurer, "«" + stereotype + "»", label.StereotypeX, label.StereotypeY, 16, 400, 0.5, ZenUmlBaseline.Central));
		}

		return rect;
	}

	private static ZenUmlRect Message(ITextMeasurer measurer, ZenUmlMessageGeometry m)
	{
		var d = ZenUmlRenderer.MessageDrawing(m);
		var rect = ZenUmlRect.FromEdges(Math.Min(d.X1, d.X2), d.LineY, Math.Max(d.X1, d.X2), d.LineY);
		rect = rect.Union(ArrowHead(d.X2, d.LineY, m.IsReverse));
		rect = Union(rect, Text(measurer, m.Label, d.LabelX, d.LabelY, 14, 400, 0.5, ZenUmlBaseline.Alphabetic));
		return Union(rect, Number(measurer, m.Number, Math.Min(d.X1, d.X2) - 4, d.LabelY));
	}

	/// <summary>The path of <c>renderArrowHead</c>, in its 7 by 10 viewport, which centers the 7 by 9 viewBox.</summary>
	internal static ZenUmlRect ArrowHead(double tipX, double tipY, bool pointsLeft)
	{
		var svgX = pointsLeft ? tipX : tipX - 7;
		var svgY = tipY - 5;
		var left = pointsLeft ? svgX + 0.85 : svgX + 1;
		return new ZenUmlRect(left, svgY + 1.75, 5.15, 6.5);
	}

	private static ZenUmlRect? Number(ITextMeasurer measurer, string? number, double x, double y) =>
		number is null ? null : Text(measurer, number, x, y, 12, 100, 1, ZenUmlBaseline.Alphabetic);

	private static ZenUmlRect SelfCall(ITextMeasurer measurer, ZenUmlSelfCallGeometry s)
	{
		var svgX = s.X + 1;
		var svgY = s.Y + (s.Open ? 20 : 14);
		var rect = new ZenUmlRect(svgX, svgY + 2, 28, 16.25);
		rect = Union(rect, Text(measurer, s.Label.Trim(), s.X + 6, s.Y + (s.Open ? 15 : 12), 14, 400, 0, ZenUmlBaseline.Alphabetic));
		return Union(rect, Number(measurer, s.Number, s.X - 3, s.Y + 12));
	}

	private static ZenUmlRect Creation(ITextMeasurer measurer, ZenUmlCreationGeometry c)
	{
		var d = ZenUmlRenderer.CreationDrawing(c);
		var rect = ZenUmlRect.FromEdges(Math.Min(d.FromX, d.ToX), c.Message.Y, Math.Max(d.FromX, d.ToX), c.Message.Y);
		var arrowX = d.ToX + ((d.IsRtl ? 1 : -1) * 5.15);
		rect = rect.Union(ZenUmlRect.FromEdges(Math.Min(arrowX, d.ToX), c.Message.Y - 3.25, Math.Max(arrowX, d.ToX), c.Message.Y + 3.25));
		var parts = ZenUmlRenderer.CreationLabel(c.Message.Label);
		var width = 0.0;
		foreach (var (text, dx) in parts)
		{
			width += dx + Advance(measurer, text, 14);
		}

		if (Text(measurer, c.Message.Label, d.LabelX, d.LabelY, 14, 400, 0.5, ZenUmlBaseline.Alphabetic) is { } label)
		{
			rect = rect.Union(label with { X = d.LabelX - (width / 2), Width = width });
		}

		return Union(rect, Number(measurer, c.Message.Number, Math.Min(d.FromX, d.ToX) - 4, d.LabelY));
	}

	private static ZenUmlRect Return(ITextMeasurer measurer, ZenUmlReturnGeometry r)
	{
		if (r.IsSelf)
		{
			var iconX = r.FromX + 4;
			var icon = new ZenUmlRect(iconX, r.Y - 12, 12, 12);
			return Union(icon, Text(measurer, r.Label, iconX + 16, r.Y - 1, 14, 400, 0, ZenUmlBaseline.Alphabetic));
		}

		var d = ZenUmlRenderer.ReturnDrawing(r);
		var rect = ZenUmlRect.FromEdges(Math.Min(r.FromX, r.ToX), d.LineY, Math.Max(r.FromX, r.ToX), d.LineY);
		rect = rect.Union(ZenUmlRect.FromEdges(Math.Min(d.ArrowX, r.ToX), d.LineY - 3.25, Math.Max(d.ArrowX, r.ToX), d.LineY + 3.25));
		rect = Union(rect, Text(measurer, r.Label, d.LabelX, d.LabelY, 14, 400, 0.5, ZenUmlBaseline.Alphabetic));
		return Union(rect, Number(measurer, r.Number, Math.Min(r.FromX, r.ToX) - 4, d.LabelY));
	}

	private static ZenUmlRect Fragment(ITextMeasurer measurer, ZenUmlFragmentGeometry f)
	{
		var rect = new ZenUmlRect(f.X + 0.5, f.Y + 0.5, f.Width - 1, f.Height - 1);
		rect = rect.Union(new ZenUmlRect(f.X + 1, f.HeaderY, f.Width - 2, ZenUmlRenderer.FragmentHeaderHeight));
		rect = Union(rect, Text(measurer, ZenUmlRenderer.KindLabel(f.Kind), f.X + 27, f.HeaderY + 12, 14, 600, 0, ZenUmlBaseline.Central));
		rect = Union(rect, f.Number is null ? null : Text(measurer, f.Number, f.X - 3, f.HeaderY + 8, 12, 100, 1, ZenUmlBaseline.Central));
		if (f.Label.Length > 0)
		{
			rect = Bracketed(measurer, rect, f.X + 1, f.HeaderY + 40, f.Label, f.LabelWidth);
		}

		for (var i = 1; i < f.Sections.Count; i++)
		{
			var section = f.Sections[i];
			if (section.Label.Length == 0)
			{
				continue;
			}

			var labelY = section.Y + 16;
			if (section.InnerLabel is { } inner && section.Label != "[else]")
			{
				rect = Bracketed(measurer, rect, f.X + 1, labelY, inner, section.InnerLabelWidth);
				continue;
			}

			if (section.Keyword is { } keyword)
			{
				var keywordX = f.X + 5;
				var keywordWidth = section.KeywordWidth ?? 0;
				rect = rect.Union(new ZenUmlRect(keywordX - 4, section.Y + 1, keywordWidth + (section.DetailWidth ?? 0) + 16, 20));
				rect = Union(rect, Text(measurer, keyword, keywordX, labelY, 14, 400, 0, ZenUmlBaseline.Alphabetic));
				rect = Union(rect, Text(measurer, section.Detail ?? "", keywordX + keywordWidth + 8, labelY, 14, 400, 0, ZenUmlBaseline.Alphabetic));
				continue;
			}

			if (section.Label != "[else]")
			{
				rect = rect.Union(new ZenUmlRect(f.X + 1, section.Y + 1, (section.LabelWidth ?? 0) + 8, 20));
			}

			rect = Union(rect, Text(measurer, section.Label, f.X + 5, labelY, 14, 400, 0, ZenUmlBaseline.Alphabetic));
		}

		return rect;
	}

	private static ZenUmlRect Bracketed(ITextMeasurer measurer, ZenUmlRect rect, double x, double y, string inner, double? innerWidth)
	{
		var innerX = x + ZenUmlRenderer.BracketWidth + 4;
		rect = Union(rect, Text(measurer, "[", x, y, 14, 400, 0, ZenUmlBaseline.Alphabetic));
		rect = Union(rect, Text(measurer, inner, innerX, y, 14, 400, 0, ZenUmlBaseline.Alphabetic));
		return Union(rect, Text(measurer, "]", innerX + (innerWidth ?? 0) + 4, y, 14, 400, 0, ZenUmlBaseline.Alphabetic));
	}
}
