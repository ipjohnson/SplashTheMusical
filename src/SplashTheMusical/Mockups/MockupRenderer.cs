using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Draws a laid out mockup: for each box its shadow, its background, its border, its text and then its children. No
/// CSS of the source reaches the SVG as text. Each box is drawn with the values its style computed to.
/// </summary>
internal ref struct MockupRenderer
{
	private const string Ellipsis = "…";

	private const double LabelSize = 12;

	/// <summary>The opacity of a placeholder's text, of the field's colour.</summary>
	private const double PlaceholderOpacity = 0.5;

	/// <summary>The width at the right of a select that its chevron is centred in.</summary>
	private const double Chevron = 28;

	private readonly MockupLayout _layout;
	private readonly SvgWriter _svg;
	private readonly DiagramRenderContext _context;
	private readonly List<(MockupNode Node, double X, double Y)> _positioned = [];
	private readonly HashSet<MockupElement> _unknownIcons = new(ReferenceEqualityComparer.Instance);
	private MockupTexts _texts;
	private int _clips;
	private int _icons;

	private MockupRenderer(MockupLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		_layout = layout;
		_svg = svg;
		_context = context;
		_texts = layout.Texts;
	}

	/// <summary>The text a control or an img shows: a field's value or else its placeholder, and an img's alt.</summary>
	public static string? ShownText(MockupElement element) => element.Tag switch
	{
		"input" when element.IsToggle => null,
		"input" or "select" or "textarea" => string.IsNullOrEmpty(element.Value) ? element.Placeholder : element.Value,
		"img" => element.Alt,
		_ => null,
	};

	public static void Draw(MockupLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		var renderer = new MockupRenderer(layout, svg, context);
		foreach (var frame in layout.Frames)
		{
			renderer.DrawFrame(frame);
		}
	}

	/// <summary>
	/// Draws one state: the boxes that are not positioned in the order of the tree, then the positioned ones over them
	/// in the order of their <c>z-index</c>, and under the canvas the state's name when the drawing holds several.
	/// </summary>
	private void DrawFrame(MockupFrame frame)
	{
		_texts = frame.Texts;
		var several = _layout.Frames.Count > 1;
		if (several)
		{
			_svg.StartElement("g");
			if (frame.X != 0)
			{
				_svg.WriteAttribute("transform", $"translate({frame.X},0)");
			}
		}

		_positioned.Clear();
		DrawBox(frame.Root, 0, 0);
		for (var next = 0; next < _positioned.Count; next++)
		{
			// The lowest z-index that is left, and the earliest of the tree among equals. A box drawn here may add more.
			var lowest = next;
			for (var i = next + 1; i < _positioned.Count; i++)
			{
				if (_positioned[i].Node.Style.ZIndex < _positioned[lowest].Node.Style.ZIndex)
				{
					lowest = i;
				}
			}

			var (node, x, y) = _positioned[lowest];
			_positioned.RemoveAt(lowest);
			_positioned.Insert(next, (node, x, y));
			DrawBox(node, x, y, positioned: true);
		}

		if (several && frame.State is { } state)
		{
			var style = frame.Root.Style;
			var color = style.Variables.TryGetValue("--muted", out var muted) && MockupProperties.TryColor(muted, out var parsed) ? parsed : style.Color;
			_svg.StartElement("text");
			_svg.WriteAttribute("x", _layout.CanvasWidth / 2);
			_svg.WriteAttribute("y", _layout.CanvasHeight + 19);
			_svg.WriteAttribute("text-anchor", "middle");
			_svg.WriteAttribute("font-family", style.FontFamily);
			_svg.WriteAttribute("font-size", LabelSize);
			WriteFill("fill", color);
			_svg.WriteText(state.Name);
			_svg.EndElement();
		}

		if (several)
		{
			_svg.EndElement();
		}
	}

	private void DrawBox(MockupNode node, double originX, double originY, bool positioned = false)
	{
		_context.Checkpoint.Check();
		var box = node.Box;
		var style = node.Style;
		if (box.Hidden)
		{
			return;
		}

		if (!positioned && node.Run < 0 && node.Parent is not null && style.Position != PwtPosition.Static)
		{
			_positioned.Add((node, originX, originY));
			return;
		}

		var x = originX + box.X + box.ShiftX;
		var y = originY + box.Y + box.ShiftY;
		if (node.Run >= 0)
		{
			if (!style.VisibilityHidden)
			{
				DrawText(node, x, y);
			}

			return;
		}

		var faded = style.Opacity < 1;
		if (faded)
		{
			_svg.StartElement("g");
			_svg.WriteAttribute("opacity", style.Opacity);
		}

		if (!style.VisibilityHidden)
		{
			DrawSurface(style, x, y, box.BoxWidth, box.BoxHeight);
			if (node.Element is { HoldsNothing: true } element)
			{
				DrawPart(node, element, x, y);
			}
		}

		var clipped = style.OverflowHidden && node.Children.Count > 0;
		if (clipped)
		{
			var id = $"{_context.SvgId}-clip-{_clips++}";
			_svg.StartElement("clipPath");
			_svg.WriteAttribute("id", id);
			WriteRect(
				x + box.BorderLeft,
				y + box.BorderTop,
				box.BoxWidth - box.BorderLeft - box.BorderRight,
				box.BoxHeight - box.BorderTop - box.BorderBottom,
				Math.Max(0, Radius(style, box.BoxWidth, box.BoxHeight).X - box.BorderLeft),
				Math.Max(0, Radius(style, box.BoxWidth, box.BoxHeight).Y - box.BorderTop));
			_svg.EndElement();
			_svg.EndElement();
			_svg.StartElement("g");
			_svg.WriteAttribute("clip-path", $"url(#{id})");
		}

		foreach (var child in node.Children)
		{
			DrawBox(child, x, y);
		}

		if (clipped)
		{
			_svg.EndElement();
		}

		if (faded)
		{
			_svg.EndElement();
		}
	}

	/// <summary>The shadow, the background and the border of a box.</summary>
	private readonly void DrawSurface(MockupStyle style, double x, double y, double width, double height)
	{
		var (rx, ry) = Radius(style, width, height);
		if (style.HasShadow && style.Resolve(style.ShadowColor) is { A: > 0 } shadow)
		{
			WriteRect(x + style.ShadowX, y + style.ShadowY, width, height, rx, ry);
			WriteFill("fill", shadow);
			_svg.EndElement();
		}

		if (style.Background.A > 0 || style.Background.Current)
		{
			WriteRect(x, y, width, height, rx, ry);
			WriteFill("fill", style.Resolve(style.Background));
			_svg.EndElement();
		}

		var top = style.BorderUsed(0);
		var uniform = top > 0;
		for (var side = 1; side < 4; side++)
		{
			uniform &= style.BorderUsed(side) == top
				&& style.BorderStyle[side] == style.BorderStyle[0]
				&& style.Resolve(style.BorderColor[side]) == style.Resolve(style.BorderColor[0]);
		}

		if (uniform)
		{
			// A stroke is centred on its outline, so the outline is half the border's width inside the box.
			WriteRect(x + (top / 2), y + (top / 2), width - top, height - top, Math.Max(0, rx - (top / 2)), Math.Max(0, ry - (top / 2)));
			_svg.WriteAttribute("fill", "none");
			WriteStroke(style, 0);
			_svg.EndElement();
			return;
		}

		for (var side = 0; side < 4; side++)
		{
			var used = style.BorderUsed(side);
			if (used <= 0)
			{
				continue;
			}

			var half = used / 2;
			var (x1, y1, x2, y2) = side switch
			{
				0 => (x, y + half, x + width, y + half),
				1 => (x + width - half, y, x + width - half, y + height),
				2 => (x, y + height - half, x + width, y + height - half),
				_ => (x + half, y, x + half, y + height),
			};
			_svg.StartElement("line");
			_svg.WriteAttribute("x1", x1);
			_svg.WriteAttribute("y1", y1);
			_svg.WriteAttribute("x2", x2);
			_svg.WriteAttribute("y2", y2);
			WriteStroke(style, side);
			_svg.EndElement();
		}
	}

	private readonly void DrawText(MockupNode node, double x, double y)
	{
		var texts = _texts;
		var style = node.Style;
		var run = node.Run;
		var text = texts.Text(run).AsSpan();
		var width = node.Box.BoxWidth;
		var parent = node.Parent!;

		// A text that does not wrap may be wider than its element, which then cuts it.
		var room = parent.Box.BoxWidth - parent.Box.FrameWidth;
		var cuts = parent.Style.Ellipsis && parent.Style.OverflowHidden && style.NoWrap;
		var lines = texts.Lines(run, width);
		var color = style.Color;
		for (var i = 0; i < lines.Count; i++)
		{
			var line = lines[i];
			var content = text.Slice(line.Start, line.Length);
			var lineWidth = line.Width;
			string? shortened = null;
			if (cuts && lineWidth > room + 0.01)
			{
				var keep = content.Length;
				while (keep > 0 && texts.Width(run, shortened = string.Concat(content[..keep].TrimEnd(), Ellipsis)) > room)
				{
					keep--;
				}

				shortened = keep == 0 ? Ellipsis : shortened;
				width = room;
			}

			var left = style.TextAlign switch
			{
				MockupTextAlign.Center => x + (width / 2),
				MockupTextAlign.Right => x + width,
				_ => x,
			};
			WriteText(run, shortened ?? content, left, y + (i * texts.LineHeight(run)) + texts.Baseline(run), style.TextAlign, style, color);
		}
	}

	/// <summary>One line of text in the font of <paramref name="run"/>, anchored at <paramref name="x"/> as <paramref name="align"/> says.</summary>
	private readonly void WriteText(int run, ReadOnlySpan<char> text, double x, double baseline, MockupTextAlign align, MockupStyle style, MockupColor color)
	{
		var font = _texts.Font(run);
		_svg.StartElement("text");
		_svg.WriteAttribute("x", x);
		_svg.WriteAttribute("y", baseline);
		if (align != MockupTextAlign.Left)
		{
			_svg.WriteAttribute("text-anchor", align == MockupTextAlign.Center ? "middle" : "end");
		}

		_svg.WriteAttribute("font-family", font.Family);
		_svg.WriteAttribute("font-size", font.Size);
		if (font.Weight != 400)
		{
			_svg.WriteAttribute("font-weight", font.Weight);
		}

		if (font.Style == FontStyle.Italic)
		{
			_svg.WriteAttribute("font-style", "italic");
		}

		if (style.Decoration != MockupDecoration.None)
		{
			_svg.WriteAttribute("text-decoration", style.Decoration == MockupDecoration.Underline ? "underline" : "line-through");
		}

		WriteFill("fill", color);
		_svg.WriteText(text);
		_svg.EndElement();
	}

	/// <summary>
	/// What a control, an img or an icon draws inside its box: a field's value or its dimmed placeholder, the mark of a
	/// check box or a radio that is on, a select's chevron, an img's crossed lines and alt, or the icon.
	/// </summary>
	private void DrawPart(MockupNode node, MockupElement element, double x, double y)
	{
		var box = node.Box;
		var style = node.Style;
		var left = x + box.BorderLeft + box.PaddingLeft;
		var top = y + box.BorderTop + box.PaddingTop;
		var width = Math.Max(0, box.BoxWidth - box.FrameWidth);
		var height = Math.Max(0, box.BoxHeight - box.FrameHeight);
		switch (element.Tag)
		{
			case "input" when element.IsToggle:
				if (element.Checked)
				{
					DrawMark(element.Type == "radio", style.Color, x, y, box.BoxWidth, box.BoxHeight);
				}

				break;
			case "input" or "select":
				var room = width;
				if (element.Tag == "select")
				{
					var right = x + box.BoxWidth - box.BorderRight;
					room = Math.Max(0, width - Math.Max(0, Chevron - box.PaddingRight));
					DrawChevron(style.Color, right - (Chevron / 2), y + (box.BoxHeight / 2));
				}

				if (node.Shown >= 0)
				{
					var lineTop = top + ((height - _texts.LineHeight(node.Shown)) / 2);
					DrawLine(node, element, left, lineTop, room);
				}

				break;
			case "textarea" when node.Shown >= 0:
				var lineHeight = _texts.LineHeight(node.Shown);
				var lines = _texts.Lines(node.Shown, width);
				var text = _texts.Text(node.Shown).AsSpan();
				var color = TextColor(element, style);
				for (var i = 0; i < lines.Count && (i == 0 || (i + 1) * lineHeight <= height + 0.01); i++)
				{
					WriteText(node.Shown, text.Slice(lines[i].Start, lines[i].Length), Anchor(style, left, width), top + (i * lineHeight) + _texts.Baseline(node.Shown), style.TextAlign, style, color);
				}

				break;
			case "img":
				DrawCross(style, x, y, box);
				if (node.Shown >= 0)
				{
					DrawAlt(node, left, top, width, height);
				}

				break;
			case "icon":
				DrawIcon(element, style, left, top, width, height);
				break;
		}
	}

	/// <summary>A field's one line of text in a box <paramref name="room"/> wide, cut with an ellipsis when it is wider.</summary>
	private readonly void DrawLine(MockupNode node, MockupElement element, double left, double lineTop, double room)
	{
		var run = node.Shown;
		var text = _texts.Text(run);
		var shown = Fit(run, text, room);
		WriteText(run, shown, Anchor(node.Style, left, room), lineTop + _texts.Baseline(run), node.Style.TextAlign, node.Style, TextColor(element, node.Style));
	}

	/// <summary>An img's alt in the middle of its box, on its background so that the crossed lines do not run through it.</summary>
	private readonly void DrawAlt(MockupNode node, double left, double top, double width, double height)
	{
		var run = node.Shown;
		var style = node.Style;
		var shown = Fit(run, _texts.Text(run), width);
		var textWidth = _texts.Width(run, shown);
		var lineHeight = _texts.LineHeight(run);
		var lineTop = top + ((height - lineHeight) / 2);
		if (style.Resolve(style.Background) is { A: > 0 } background)
		{
			var pad = Math.Min(4, Math.Max(0, (width - textWidth) / 2));
			WriteRect(left + ((width - textWidth) / 2) - pad, lineTop, textWidth + (2 * pad), lineHeight, 0, 0);
			WriteFill("fill", background);
			_svg.EndElement();
		}

		WriteText(run, shown, left + (width / 2), lineTop + _texts.Baseline(run), MockupTextAlign.Center, style, style.Color);
	}

	/// <summary>The two diagonals of an img's box inside its border, in the text's colour.</summary>
	private readonly void DrawCross(MockupStyle style, double x, double y, PwtBox box)
	{
		var (left, top) = (x + box.BorderLeft, y + box.BorderTop);
		var (right, bottom) = (x + box.BoxWidth - box.BorderRight, y + box.BoxHeight - box.BorderBottom);
		if (right <= left || bottom <= top)
		{
			return;
		}

		foreach (var (x1, x2) in ((double, double)[])[(left, right), (right, left)])
		{
			_svg.StartElement("line");
			_svg.WriteAttribute("x1", x1);
			_svg.WriteAttribute("y1", top);
			_svg.WriteAttribute("x2", x2);
			_svg.WriteAttribute("y2", bottom);
			WriteFill("stroke", style.Color);
			_svg.WriteAttribute("stroke-width", 1);
			_svg.EndElement();
		}
	}

	/// <summary>A check mark, or a radio's dot, in the middle of a box <paramref name="width"/> by <paramref name="height"/>.</summary>
	private readonly void DrawMark(bool radio, MockupColor color, double x, double y, double width, double height)
	{
		if (radio)
		{
			_svg.StartElement("circle");
			_svg.WriteAttribute("cx", x + (width / 2));
			_svg.WriteAttribute("cy", y + (height / 2));
			_svg.WriteAttribute("r", Math.Min(width, height) / 4);
			WriteFill("fill", color);
			_svg.EndElement();
			return;
		}

		_svg.StartElement("path");
		_svg.WriteAttribute("d", $"M{x + (width * 0.24)} {y + (height * 0.52)} L{x + (width * 0.42)} {y + (height * 0.7)} L{x + (width * 0.76)} {y + (height * 0.32)}");
		_svg.WriteAttribute("fill", "none");
		WriteFill("stroke", color);
		_svg.WriteAttribute("stroke-width", Math.Max(1.5, Math.Min(width, height) / 8));
		_svg.WriteAttribute("stroke-linecap", "round");
		_svg.WriteAttribute("stroke-linejoin", "round");
		_svg.EndElement();
	}

	/// <summary>A select's chevron, centred on (<paramref name="cx"/>, <paramref name="cy"/>).</summary>
	private readonly void DrawChevron(MockupColor color, double cx, double cy)
	{
		_svg.StartElement("path");
		_svg.WriteAttribute("d", $"M{cx - 4} {cy - 2} L{cx} {cy + 2} L{cx + 4} {cy - 2}");
		_svg.WriteAttribute("fill", "none");
		WriteFill("stroke", color);
		_svg.WriteAttribute("stroke-width", 1.5);
		_svg.WriteAttribute("stroke-linecap", "round");
		_svg.WriteAttribute("stroke-linejoin", "round");
		_svg.EndElement();
	}

	/// <summary>
	/// The host's icon of the element's name, fitted to the box and drawn in the text's colour through
	/// <c>currentColor</c>. A name the host lacks draws mermaid's unknown icon and gives a warning.
	/// </summary>
	private void DrawIcon(MockupElement element, MockupStyle style, double left, double top, double width, double height)
	{
		var name = element.Name ?? "";
		var icon = _context.Icons.GetIcon(name);
		if (icon is null)
		{
			if (_unknownIcons.Add(element))
			{
				_context.Report(new MermaidDiagnostic(
					DiagnosticSeverity.Warning,
					$"The icon '{name}' is not one the host gives, so it is drawn as the unknown icon. A name is the pack's prefix and the icon's name, such as mdi:magnify.",
					element.Line,
					element.Column)
				{ Code = MockupProblems.UnknownIcon });
			}

			icon = MermaidIcons.Unknown;
		}

		if (width <= 0 || height <= 0)
		{
			return;
		}

		var (viewLeft, viewTop, viewWidth, viewHeight, transform) = icon.Drawing();
		var color = style.Color;
		_svg.StartElement("g");
		_svg.WriteAttribute("transform", new SvgTranslate(left, top));
		_svg.WriteAttribute("color", $"rgb({Channel(color.R)},{Channel(color.G)},{Channel(color.B)})");
		if (color.A < 1)
		{
			_svg.WriteAttribute("opacity", color.A);
		}

		_svg.StartElement("svg");
		_svg.WriteAttribute("width", width);
		_svg.WriteAttribute("height", height);
		_svg.WriteAttribute("viewBox", $"{viewLeft} {viewTop} {viewWidth} {viewHeight}");
		if (transform is not null)
		{
			_svg.StartElement("g");
			_svg.WriteAttribute("transform", transform);
		}

		var idPrefix = $"{_context.SvgId}-icon{_icons++}-";
		foreach (var part in icon.Content)
		{
			FlowchartPictures.WriteContent(_svg, part, idPrefix);
		}

		if (transform is not null)
		{
			_svg.EndElement();
		}

		_svg.EndElement();
		_svg.EndElement();
	}

	/// <summary>The text, or as much of it as fits in <paramref name="room"/> with an ellipsis after it.</summary>
	private readonly string Fit(int run, string text, double room)
	{
		if (_texts.Width(run, text) <= room + 0.01)
		{
			return text;
		}

		for (var keep = text.Length - 1; keep > 0; keep--)
		{
			var shortened = string.Concat(text.AsSpan(0, keep).TrimEnd(), Ellipsis);
			if (_texts.Width(run, shortened) <= room)
			{
				return shortened;
			}
		}

		return Ellipsis;
	}

	/// <summary>A field's text colour: the style's, at half its opacity for a placeholder.</summary>
	private static MockupColor TextColor(MockupElement element, MockupStyle style) =>
		string.IsNullOrEmpty(element.Value) ? style.Color with { A = style.Color.A * PlaceholderOpacity } : style.Color;

	private static double Anchor(MockupStyle style, double left, double width) => style.TextAlign switch
	{
		MockupTextAlign.Center => left + (width / 2),
		MockupTextAlign.Right => left + width,
		_ => left,
	};

	/// <summary>The corner radii of a box, which are at most half of its sides.</summary>
	private static (double X, double Y) Radius(MockupStyle style, double width, double height)
	{
		var rx = style.Radius.Unit == PwtUnit.Percent ? style.Radius.Value * width / 100 : style.Radius.Value;
		var ry = style.Radius.Unit == PwtUnit.Percent ? style.Radius.Value * height / 100 : style.Radius.Value;
		var scale = Math.Min(1, Math.Min(rx > 0 ? width / (2 * rx) : 1, ry > 0 ? height / (2 * ry) : 1));
		return (rx * scale, ry * scale);
	}

	/// <summary>Starts a <c>rect</c>, which the caller ends after its paint.</summary>
	private readonly void WriteRect(double x, double y, double width, double height, double rx, double ry)
	{
		_svg.StartElement("rect");
		_svg.WriteAttribute("x", x);
		_svg.WriteAttribute("y", y);
		_svg.WriteAttribute("width", Math.Max(0, width));
		_svg.WriteAttribute("height", Math.Max(0, height));
		if (rx > 0 || ry > 0)
		{
			_svg.WriteAttribute("rx", rx);
			_svg.WriteAttribute("ry", ry);
		}
	}

	private readonly void WriteStroke(MockupStyle style, int side)
	{
		var width = style.BorderUsed(side);
		var color = style.Resolve(style.BorderColor[side]);
		_svg.WriteAttribute("stroke", $"rgb({Channel(color.R)},{Channel(color.G)},{Channel(color.B)})");
		if (color.A < 1)
		{
			_svg.WriteAttribute("stroke-opacity", color.A);
		}

		_svg.WriteAttribute("stroke-width", width);
		if (style.BorderStyle[side] == MockupBorderStyle.Dashed)
		{
			_svg.WriteAttribute("stroke-dasharray", $"{width * 3} {width * 2}");
		}
		else if (style.BorderStyle[side] == MockupBorderStyle.Dotted)
		{
			_svg.WriteAttribute("stroke-dasharray", $"{width} {width}");
		}
	}

	private readonly void WriteFill(string name, MockupColor color)
	{
		_svg.WriteAttribute(name, $"rgb({Channel(color.R)},{Channel(color.G)},{Channel(color.B)})");
		if (color.A < 1)
		{
			_svg.WriteAttribute("fill-opacity", color.A);
		}
	}

	private static int Channel(double value) => (int)Math.Round(Math.Clamp(value, 0, 255));
}
