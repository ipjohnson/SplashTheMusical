using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Draws a laid out mockup: for each box its shadow, its background, its border, its text and then its children. No
/// CSS of the source reaches the SVG as text. Each box is drawn with the values its style computed to. In the
/// <c>handDrawn</c> look each border and line is a rough stroke of <see cref="MockupRenderContext.Sketch"/>.
/// </summary>
internal ref struct MockupRenderer
{
	private const double LabelSize = 12;

	/// <summary>The size of the title's text, as the title of a Mermaid type is drawn.</summary>
	private const double TitleSize = 18;

	/// <summary>How far under the top of the title's band its baseline is.</summary>
	private const double TitleBaseline = 22;

	/// <summary>The opacity of a placeholder's text, of the field's colour.</summary>
	private const double PlaceholderOpacity = 0.5;

	/// <summary>The width at the right of a select that its chevron is centred in.</summary>
	internal const double Chevron = 28;

	/// <summary>How far outside a control's box a walk draws its focus ring.</summary>
	private const double RingGap = 2;

	/// <summary>The outline of the pointer a walk moves, with its tip at the origin.</summary>
	private const string PointerPath = "M0 0 L0 17 L4.2 13 L7.2 19.6 L9.9 18.4 L7 11.9 L12.6 11.9 Z";

	/// <summary>The pack whose icon a name without a prefix names: Material Symbols, which the stm command carries.</summary>
	internal const string BareIconPack = "material-symbols";

	private readonly MockupLayout _layout;
	private readonly SvgWriter _svg;
	private readonly MockupRenderContext _context;
	private readonly HashSet<MockupElement> _unknownIcons = new(ReferenceEqualityComparer.Instance);
	private MockupTexts _texts;
	private MockupFrame _frame;
	private int _clips;
	private int _icons;

	private MockupRenderer(MockupLayout layout, SvgWriter svg, MockupRenderContext context)
	{
		_layout = layout;
		_svg = svg;
		_context = context;
		_texts = layout.Texts;
		_frame = layout.Frames[0];
	}

	/// <summary>
	/// The text a control or an img shows: a field's value or else its placeholder, the text of a select's selected
	/// option or else of its first, and an img's alt.
	/// </summary>
	public static string? ShownText(MockupElement element) => element.Tag switch
	{
		"input" when element.IsToggle => null,
		"select" when element.Children.Count > 0 => (element.Children.Find(static option => option.Selected) ?? element.Children[0]).Text,
		"input" when element.Type == "password" && !string.IsNullOrEmpty(element.Value) => new string('\u2022', element.Value.Length),
		"input" or "select" or "textarea" => string.IsNullOrEmpty(element.Value) ? element.Placeholder : element.Value,
		"img" => element.Alt,
		_ => null,
	};

	public static void Draw(MockupLayout layout, SvgWriter svg, MockupRenderContext context)
	{
		var renderer = new MockupRenderer(layout, svg, context);
		if (layout.Title is { } title)
		{
			renderer.DrawTitle(title);
		}

		// An output that does not play an animation draws the state it ends in.
		IReadOnlyList<MockupFrame> frames = context.FinalOnly && layout.Final is { } final ? [final] : layout.Frames;
		foreach (var frame in frames)
		{
			renderer.DrawFrame(frame);
		}

		context.Marks?.Finish(layout, frames);
		if (context.Marks?.PointerId is { } pointer)
		{
			renderer.DrawPointer(pointer);
		}
	}

	/// <summary>
	/// Where the border box of <paramref name="node"/> is drawn, from the place of its parent's: its place in the
	/// parent, its shift and its <c>transform</c>'s translate.
	/// </summary>
	public static (double X, double Y) Origin(MockupNode node, double originX, double originY)
	{
		var box = node.Box;
		var style = node.Style;
		return (originX + box.X + box.ShiftX + Translate(style.TranslateX, box.BoxWidth), originY + box.Y + box.ShiftY + Translate(style.TranslateY, box.BoxHeight));
	}

	/// <summary>The front matter's title, centred over the frames in the canvas's font and text colour.</summary>
	private readonly void DrawTitle(string title)
	{
		var style = _layout.Root.Style;
		_svg.StartElement("text");
		_svg.WriteAttribute("x", _layout.Width / 2);
		_svg.WriteAttribute("y", TitleBaseline - MockupLayoutStep.TitleHeight);
		_svg.WriteAttribute("text-anchor", "middle");
		_svg.WriteAttribute("font-family", style.FontFamily);
		_svg.WriteAttribute("font-size", TitleSize);
		WriteFill("fill", style.Color);
		_svg.WriteText(title);
		_svg.EndElement();
	}

	/// <summary>
	/// Draws one state, with the canvas as the root of its stacking contexts, and under the canvas the state's name when
	/// the drawing holds several.
	/// </summary>
	private void DrawFrame(MockupFrame frame)
	{
		_texts = frame.Texts;
		_frame = frame;
		var several = _layout.Frames.Count > 1 && !_layout.Stacked;
		if (several)
		{
			_svg.StartElement("g");
			if (frame.X != 0)
			{
				_svg.WriteAttribute("transform", $"translate({frame.X},0)");
			}
		}

		DrawBox(frame.Root, 0, 0, null, null);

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

	/// <summary>Whether a box is positioned, and so is painted by the stacking context it is in and not in the order of the tree.</summary>
	private static bool IsPositioned(MockupNode node) => node.Parent is not null && node.Run < 0 && node.Style.Position != PwtPosition.Static;

	/// <summary>
	/// Whether a box is the root of a stacking context, which holds the positioned boxes inside it: the canvas, a
	/// positioned box with a <c>z-index</c>, and a box with an <c>opacity</c> under 1.
	/// </summary>
	private static bool FormsContext(MockupNode node) =>
		node.Parent is null || (IsPositioned(node) && node.Style.ZIndex is not null) || node.Style.Opacity < 1;

	/// <summary>
	/// The clips that hold what is inside a box: <paramref name="clips"/>, the box's own, and over them the box's padding
	/// box when it has <c>overflow: hidden</c>.
	/// </summary>
	private static MockupClip? Inner(MockupNode node, double x, double y, MockupClip? clips)
	{
		var style = node.Style;
		var box = node.Box;
		if (!style.OverflowHidden || node.Children.Count == 0)
		{
			return clips;
		}

		var corners = MockupCorners.Of(style, box.BoxWidth, box.BoxHeight);
		return new MockupClip(new MockupRoundedBox(x, y, box.BoxWidth, box.BoxHeight, corners).Inset(box.BorderTop, box.BorderRight, box.BorderBottom, box.BorderLeft), clips);
	}

	/// <summary>
	/// Adds the positioned boxes under <paramref name="parent"/> that the stacking context it is in or roots paints, in
	/// the order of the tree, without going into a box that roots a context of its own. A relative box is clipped as its
	/// parent's content is, and an absolute one as the content of its containing block, the nearest positioned box above
	/// it or the canvas, is: <paramref name="block"/>.
	/// </summary>
	private static void Collect(MockupNode parent, double x, double y, MockupClip? clips, MockupClip? block, List<MockupLayer> into)
	{
		foreach (var child in parent.Children)
		{
			if (child.Box.Hidden || child.Run >= 0)
			{
				continue;
			}

			var (childX, childY) = Origin(child, x, y);
			if (IsPositioned(child))
			{
				var own = child.Style.Position == PwtPosition.Absolute ? block : clips;
				into.Add(new MockupLayer(child, x, y, own));
				if (!FormsContext(child))
				{
					var inner = Inner(child, childX, childY, own);
					Collect(child, childX, childY, inner, inner, into);
				}
			}
			else if (!FormsContext(child))
			{
				Collect(child, childX, childY, Inner(child, childX, childY, clips), block, into);
			}
		}
	}

	/// <summary>
	/// Draws the boxes a stacking context holds whose <c>z-index</c> is under 0, or else the others, in the order of their
	/// <c>z-index</c> and of the tree among equals. Each is drawn inside the clips it has besides <paramref name="applied"/>,
	/// those the context is drawn inside.
	/// </summary>
	private void DrawLayers(List<MockupLayer> layers, bool negative, MockupClip? applied)
	{
		foreach (var layer in layers)
		{
			if ((layer.Z < 0) != negative)
			{
				continue;
			}

			var clips = new List<MockupClip>();
			for (var clip = layer.Clips; clip is not null && !Applies(applied, clip); clip = clip.Next)
			{
				clips.Add(clip);
			}

			for (var i = clips.Count - 1; i >= 0; i--)
			{
				StartClip(clips[i].Shape);
			}

			DrawBox(layer.Node, layer.X, layer.Y, layer.Clips, null);
			for (var i = 0; i < clips.Count; i++)
			{
				_svg.EndElement();
			}
		}

		static bool Applies(MockupClip? applied, MockupClip clip)
		{
			for (var each = applied; each is not null; each = each.Next)
			{
				if (ReferenceEquals(each, clip))
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>Writes a clip path of <paramref name="shape"/> and starts the group it clips.</summary>
	private void StartClip(MockupRoundedBox shape)
	{
		var id = $"{_context.SvgId}-clip-{_clips++}";
		_svg.StartElement("clipPath");
		_svg.WriteAttribute("id", id);
		WriteShape(shape);
		_svg.EndElement();
		_svg.EndElement();
		_svg.StartElement("g");
		_svg.WriteAttribute("clip-path", $"url(#{id})");
	}

	/// <summary>
	/// Draws a box and the boxes in the flow inside it. <paramref name="clips"/> are the clips the box is drawn inside,
	/// and <paramref name="block"/> those of the content of its containing block. A box that roots a stacking context
	/// draws the positioned boxes it holds: those with a negative <c>z-index</c> after its own drawing and under its
	/// flow, and the others over its flow.
	/// </summary>
	private void DrawBox(MockupNode node, double originX, double originY, MockupClip? clips, MockupClip? block)
	{
		_context.Checkpoint.Check();
		var box = node.Box;
		var style = node.Style;
		if (box.Hidden)
		{
			return;
		}

		var (x, y) = Origin(node, originX, originY);
		if (node.Run >= 0)
		{
			if (!style.VisibilityHidden)
			{
				DrawText(node, x, y);
			}

			return;
		}

		var inner = Inner(node, x, y, clips);
		if (node.Parent is null || IsPositioned(node))
		{
			block = inner;
		}

		List<MockupLayer>? layers = null;
		if (FormsContext(node))
		{
			layers = [];
			Collect(node, x, y, inner, block, layers);
			Order(layers);
		}

		var faded = style.Opacity < 1;
		if (faded)
		{
			_svg.StartElement("g");
			_svg.WriteAttribute("opacity", style.Opacity);
		}

		// An animation fades and focuses the box's own drawing, with its text, and each box inside it on its own. A frame
		// of the states it shows fades the canvas's own drawing.
		var marks = _context.Marks;
		var marked = marks is not null && (node.Element is not null || (node.Parent is null && _layout.Stacked));
		var grouped = marked && marks!.Begin(node, _frame);
		var holdsBoxes = marked && node.Children.Exists(static child => child.Run < 0);

		// A walk draws what a control it types in or presses shows, in layers of its own after the control.
		var taken = marks is not null && node.Element is { Tag: "input" or "select" or "textarea" } && marks.TakesText(node, _frame);
		if (!style.VisibilityHidden)
		{
			if (node.Tag is "table" or "fieldset" && box.Head() is { } head)
			{
				DrawHeadedSurface(style, box, head, x, y);
			}
			else if (taken && node.Element!.IsToggle)
			{
				DrawToggleSurface(style, x, y, box.BoxWidth, box.BoxHeight, on: false);
			}
			else
			{
				DrawSurface(style, x, y, box.BoxWidth, box.BoxHeight);
			}

			if (node.Element is { DrawsPart: true } element)
			{
				DrawPart(node, element, x, y, taken);
			}

			if (node.Marker >= 0)
			{
				DrawMarker(node, x, y);
			}

			if (node.Tag == "summary")
			{
				DrawDisclosure(node, x, y);
			}
		}

		if (marked && holdsBoxes)
		{
			marks!.End(grouped);
			marked = false;
		}

		if (layers is { Count: > 0 })
		{
			DrawLayers(layers, negative: true, clips);
		}

		var clipped = inner != clips;
		if (clipped)
		{
			StartClip(inner!.Shape);
		}

		foreach (var child in node.Children)
		{
			if (!IsPositioned(child))
			{
				DrawBox(child, x, y, inner, block);
			}
		}

		if (clipped)
		{
			_svg.EndElement();
		}

		if (layers is { Count: > 0 })
		{
			DrawLayers(layers, negative: false, clips);
		}

		if (marked)
		{
			marks!.End(grouped);
		}

		if (marks is not null && node.Element is { } control && !style.VisibilityHidden && control.Tag is "input" or "select" or "textarea" or "button" or "a")
		{
			DrawWalk(node, control, x, y);
		}

		if (faded)
		{
			_svg.EndElement();
		}
	}

	/// <summary>Sorts the boxes of a stacking context by their <c>z-index</c>, and keeps the order of the tree among equals.</summary>
	private static void Order(List<MockupLayer> layers)
	{
		for (var i = 1; i < layers.Count; i++)
		{
			var layer = layers[i];
			var at = i;
			while (at > 0 && layers[at - 1].Z > layer.Z)
			{
				layers[at] = layers[at - 1];
				at--;
			}

			layers[at] = layer;
		}
	}

	/// <summary>The layers a walk draws on a control: each text it shows, each place of its caret, and its focus ring.</summary>
	private void DrawWalk(MockupNode node, MockupElement element, double x, double y)
	{
		var marks = _context.Marks!;
		foreach (var layer in marks.Walk(node, _frame))
		{
			var grouped = marks.BeginLayer(layer.Id);
			switch (layer.Kind)
			{
				case MockupWalkKind.Text:
					DrawShown(node, element, x, y, layer.Text);
					break;
				case MockupWalkKind.Caret:
					DrawCaret(node, element, x, y, layer.Text);
					break;
				default:
					DrawRing(node, x, y);
					break;
			}

			marks.End(grouped);
		}
	}

	/// <summary>
	/// One text a walk shows in a control: the placeholder for an empty text, the characters typed so far, as dots in a
	/// password, or a select's option, each placed as the control's own text is. A toggle's text draws it checked.
	/// </summary>
	private void DrawShown(MockupNode node, MockupElement element, double x, double y, string text)
	{
		var box = node.Box;
		var style = node.Style;
		if (element.IsToggle)
		{
			if (text.Length > 0)
			{
				DrawToggleSurface(style, x, y, box.BoxWidth, box.BoxHeight, on: true);
				DrawMark(element.Type == "radio", Variable(style, "--on-accent", style.Color), x, y, box.BoxWidth, box.BoxHeight);
			}

			return;
		}

		var placeholder = text.Length == 0;
		var shown = placeholder ? element.Placeholder ?? "" : element.Type == "password" ? new string('\u2022', text.Length) : text;
		if (shown.Length == 0)
		{
			return;
		}

		var color = placeholder ? style.Color with { A = style.Color.A * PlaceholderOpacity } : style.Color;

		// The run's text is the shown text with its white space collapsed, as a control's own text is.
		var run = _texts.Add(shown, style);
		shown = _texts.Text(run);
		var left = x + box.BorderLeft + box.PaddingLeft;
		var top = y + box.BorderTop + box.PaddingTop;
		var width = Math.Max(0, box.BoxWidth - box.FrameWidth);
		var height = Math.Max(0, box.BoxHeight - box.FrameHeight);
		if (element.Tag == "textarea")
		{
			var lineHeight = _texts.LineHeight(run);
			var lines = _texts.Lines(run, width);
			for (var i = 0; i < lines.Count && (i == 0 || (i + 1) * lineHeight <= height + 0.01); i++)
			{
				WriteText(run, shown.AsSpan(lines[i].Start, lines[i].Length), Anchor(style, left, width), top + (i * lineHeight) + _texts.Baseline(run), style.TextAlign, style.Decoration, color);
			}

			return;
		}

		var room = element.Tag == "select" ? Math.Max(0, width - Math.Max(0, Chevron - box.PaddingRight)) : width;
		var lineTop = top + ((height - _texts.LineHeight(run)) / 2);
		WriteText(run, Fit(run, 0, shown.Length, room), Anchor(style, left, room), lineTop + _texts.Baseline(run), style.TextAlign, style.Decoration, color);
	}

	/// <summary>A walk's caret in a field or a textarea, after <paramref name="before"/>, in the text's colour.</summary>
	private void DrawCaret(MockupNode node, MockupElement element, double x, double y, string before)
	{
		var box = node.Box;
		var style = node.Style;
		var left = x + box.BorderLeft + box.PaddingLeft;
		var top = y + box.BorderTop + box.PaddingTop;
		var width = Math.Max(0, box.BoxWidth - box.FrameWidth);
		var height = Math.Max(0, box.BoxHeight - box.FrameHeight);
		var shown = element.Type == "password" ? new string('\u2022', before.Length) : before;
		var lineHeight = _texts.LineHeight(style);

		// A space typed last moves the caret, though the text drawn has none at its end.
		double caretX;
		double caretTop;
		if (element.Tag == "textarea")
		{
			var lines = shown.Length > 0 ? _texts.Lines(_texts.Add(shown, style), width) : [];
			var last = lines.Count > 0 ? lines[^1].Width : 0;
			caretX = Anchor(style, left, width) + (style.TextAlign switch { MockupTextAlign.Center => last / 2, MockupTextAlign.Right => 0, _ => last });
			caretTop = top + (Math.Max(0, lines.Count - 1) * lineHeight);
		}
		else
		{
			var textWidth = shown.Length > 0 ? _texts.Width(_texts.Add(shown, style), shown) : 0;
			caretX = style.TextAlign switch
			{
				MockupTextAlign.Center => left + ((width + textWidth) / 2),
				MockupTextAlign.Right => left + width,
				_ => left + textWidth,
			};
			caretTop = top + ((height - lineHeight) / 2);
		}

		caretX = Math.Min(caretX, left + width);
		_svg.StartElement("line");
		_svg.WriteAttribute("x1", caretX);
		_svg.WriteAttribute("y1", caretTop + (lineHeight * 0.15));
		_svg.WriteAttribute("x2", caretX);
		_svg.WriteAttribute("y2", caretTop + (lineHeight * 0.85));
		WriteFill("stroke", style.Color);
		_svg.WriteAttribute("stroke-width", 1.5);
		_svg.EndElement();
	}

	/// <summary>A walk's focus ring, <see cref="RingGap"/> outside the control's box, in the accent's colour.</summary>
	private readonly void DrawRing(MockupNode node, double x, double y)
	{
		var box = node.Box;
		var style = node.Style;
		var (rx, ry) = MockupCorners.Of(style, box.BoxWidth, box.BoxHeight).Radius(0);
		WriteRect(x - RingGap, y - RingGap, box.BoxWidth + (2 * RingGap), box.BoxHeight + (2 * RingGap), rx > 0 ? rx + RingGap : 0, ry > 0 ? ry + RingGap : 0);
		_svg.WriteAttribute("fill", "none");
		WriteFill("stroke", Variable(style, "--accent", style.Color));
		_svg.WriteAttribute("stroke-width", 2);
		_svg.EndElement();
	}

	/// <summary>
	/// A toggle a walk presses, drawn off in the preset's <c>--bg</c> and <c>--muted</c>, or on in its <c>--accent</c>,
	/// as the presets draw an unchecked and a checked box. A style without them keeps its own colours.
	/// </summary>
	private void DrawToggleSurface(MockupStyle style, double x, double y, double width, double height, bool on)
	{
		var background = style.Background;
		var borders = (style.BorderColor[0], style.BorderColor[1], style.BorderColor[2], style.BorderColor[3]);
		style.Background = Variable(style, on ? "--accent" : "--bg", background);
		var border = Variable(style, on ? "--accent" : "--muted", style.BorderColor[0]);
		for (var side = 0; side < 4; side++)
		{
			style.BorderColor[side] = border;
		}

		DrawSurface(style, x, y, width, height);
		style.Background = background;
		(style.BorderColor[0], style.BorderColor[1], style.BorderColor[2], style.BorderColor[3]) = borders;
	}

	/// <summary>The pointer a walk moves, drawn with its tip at the origin above everything else, which its translate moves.</summary>
	private readonly void DrawPointer(string id)
	{
		var marks = _context.Marks!;
		var grouped = marks.BeginLayer(id);
		_svg.StartElement("path");
		_svg.WriteAttribute("d", PointerPath);
		_svg.WriteAttribute("fill", "rgb(17,17,17)");
		_svg.WriteAttribute("stroke", "rgb(255,255,255)");
		_svg.WriteAttribute("stroke-width", 1.2);
		_svg.WriteAttribute("stroke-linejoin", "round");
		_svg.EndElement();
		marks.End(grouped);
	}

	/// <summary>The colour of the custom property <paramref name="name"/> of the style, or <paramref name="fallback"/>.</summary>
	private static MockupColor Variable(MockupStyle style, string name, MockupColor fallback) =>
		style.Variables.TryGetValue(name, out var value) && MockupProperties.TryColor(value, out var color) ? color : fallback;

	private static double Translate(MockupLength length, double size) => length.Unit == PwtUnit.Percent ? length.Value * size / 100 : length.Value;

	/// <summary>
	/// The surface of a table under its caption, or of a fieldset with its border moved down to the middle of its legend
	/// and broken behind the legend's border box, as Chromium paints them.
	/// </summary>
	private void DrawHeadedSurface(MockupStyle style, PwtBox box, PwtBox head, double x, double y)
	{
		if (head.Caption)
		{
			DrawSurface(style, x, y + box.TopSpace, box.BoxWidth, box.BoxHeight - box.TopSpace);
			return;
		}

		var down = Math.Max(0, (head.BoxHeight - box.BorderTop) / 2);
		var gap = new MockupGap(x + head.X, x + head.X + head.BoxWidth, y + Math.Max(head.BoxHeight, box.BorderTop));
		DrawSurface(style, x, y + down, box.BoxWidth, box.BoxHeight - down, gap);
	}

	/// <summary>
	/// The shadow, the background and the border of a box. A <paramref name="gap"/> is a part of the top border that is
	/// not drawn, from its left to its right and from above the box down to its bottom.
	/// </summary>
	private void DrawSurface(MockupStyle style, double x, double y, double width, double height, MockupGap? gap = null)
	{
		var outer = new MockupRoundedBox(x, y, width, height, MockupCorners.Of(style, width, height));
		if (style.HasShadow && style.Resolve(style.ShadowColor) is { A: > 0 } shadow && width + (2 * style.ShadowSpread) > 0 && height + (2 * style.ShadowSpread) > 0)
		{
			var spread = style.ShadowSpread;
			WriteShape(new MockupRoundedBox(
				x + style.ShadowX - spread,
				y + style.ShadowY - spread,
				width + (2 * spread),
				height + (2 * spread),
				outer.Corners.Spread(spread)));
			WriteFill("fill", shadow);
			_svg.EndElement();
		}

		if (style.Background.A > 0 || style.Background.Current)
		{
			WriteShape(outer);
			WriteFill("fill", style.Resolve(style.Background));
			_svg.EndElement();
		}

		if (gap is not { } cut || style.BorderUsed(0) <= 0)
		{
			DrawBorder(style, outer);
			return;
		}

		// Everything around the box but the gap, reaching past the box for the strokes of the handDrawn look.
		const double Reach = 8;
		var (left, top, right, bottom) = (x - Reach, y - Reach, x + width + Reach, y + height + Reach);
		var id = $"{_context.SvgId}-clip-{_clips++}";
		_svg.StartElement("clipPath");
		_svg.WriteAttribute("id", id);
		_svg.StartElement("path");
		_svg.WriteAttribute("d", new MockupPolygon([left, top, cut.Left, top, cut.Left, cut.Bottom, cut.Right, cut.Bottom, cut.Right, top, right, top, right, bottom, left, bottom], 16));
		_svg.EndElement();
		_svg.EndElement();
		_svg.StartElement("g");
		_svg.WriteAttribute("clip-path", $"url(#{id})");
		DrawBorder(style, outer);
		_svg.EndElement();
	}

	/// <summary>The border of a box whose outline is <paramref name="outer"/>.</summary>
	private void DrawBorder(MockupStyle style, MockupRoundedBox outer)
	{
		var top = style.BorderUsed(0);
		var uniform = top > 0;
		for (var side = 1; side < 4; side++)
		{
			uniform &= style.BorderUsed(side) == top && SameLine(style, side, 0);
		}

		if (uniform)
		{
			// A stroke is centred on its outline, so the outline is half the border's width inside the box.
			var half = top / 2;
			var middle = outer.Inset(half, half, half, half);
			if (_context.Sketch is { } sketch)
			{
				WriteSketch(sketch.Outline(new MockupOutline(middle)), style, 0);
				return;
			}

			WriteShape(middle);
			_svg.WriteAttribute("fill", "none");
			WriteStroke(style, 0);
			_svg.EndElement();
			return;
		}

		if (outer.Corners.Square)
		{
			DrawSideLines(style, outer);
			return;
		}

		DrawRoundedSides(style, outer);
	}

	/// <summary>Whether two sides of a border have the same style and colour.</summary>
	private static bool SameLine(MockupStyle style, int side, int other) =>
		style.BorderStyle[side] == style.BorderStyle[other] && style.Resolve(style.BorderColor[side]).Same(style.Resolve(style.BorderColor[other]));

	/// <summary>The sides of a square box's border as a line each.</summary>
	private readonly void DrawSideLines(MockupStyle style, MockupRoundedBox outer)
	{
		var (x, y, width, height) = (outer.X, outer.Y, outer.Width, outer.Height);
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
			WriteLine(style, side, x1, y1, x2, y2);
		}
	}

	/// <summary>
	/// The border of a rounded box whose sides differ: the ring between the box's outline and the inside of its border.
	/// A ring of one style and colour is one path. Otherwise each side paints the part of the ring that the lines from
	/// its outer corners through the border's inner corners cut out, as Chromium joins two sides. A dashed or dotted
	/// side of such a border, and every side in the <c>handDrawn</c> look, is a line along the side between its corners.
	/// </summary>
	private void DrawRoundedSides(MockupStyle style, MockupRoundedBox outer)
	{
		var (top, right, bottom, left) = (style.BorderUsed(0), style.BorderUsed(1), style.BorderUsed(2), style.BorderUsed(3));
		var ring = new MockupOutline(outer, outer.Inset(top, right, bottom, left));
		var first = -1;
		var oneLine = true;
		for (var side = 0; side < 4; side++)
		{
			if (style.BorderUsed(side) > 0)
			{
				first = first < 0 ? side : first;
				oneLine &= SameLine(style, side, first);
			}
		}

		if (first < 0)
		{
			return;
		}

		var sketched = _context.Sketch is not null;
		if (oneLine && style.BorderStyle[first] == MockupBorderStyle.Solid && !sketched)
		{
			WriteRing(ring, style.Resolve(style.BorderColor[first]));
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

			if (style.BorderStyle[side] != MockupBorderStyle.Solid || sketched)
			{
				var (x, y, width, height) = (outer.X, outer.Y, outer.Width, outer.Height);
				var half = used / 2;
				var (x1, y1, x2, y2) = side switch
				{
					0 => (x + outer.Corners.Radius(0).X, y + half, x + width - outer.Corners.Radius(1).X, y + half),
					1 => (x + width - half, y + outer.Corners.Radius(1).Y, x + width - half, y + height - outer.Corners.Radius(2).Y),
					2 => (x + width - outer.Corners.Radius(2).X, y + height - half, x + outer.Corners.Radius(3).X, y + height - half),
					_ => (x + half, y + height - outer.Corners.Radius(3).Y, x + half, y + outer.Corners.Radius(0).Y),
				};
				WriteLine(style, side, x1, y1, x2, y2);
				continue;
			}

			var id = $"{_context.SvgId}-clip-{_clips++}";
			_svg.StartElement("clipPath");
			_svg.WriteAttribute("id", id);
			_svg.StartElement("path");
			_svg.WriteAttribute("d", SideArea(side, outer, top, right, bottom, left));
			_svg.EndElement();
			_svg.EndElement();
			WriteRing(ring, style.Resolve(style.BorderColor[side]));
			_svg.WriteAttribute("clip-path", $"url(#{id})");
			_svg.EndElement();
		}
	}

	/// <summary>
	/// The part of a box a side of its border paints: the box cut along the line from each of the side's outer corners
	/// through the border's inner corner there, and along the box's middle, so that two sides never paint the same place.
	/// </summary>
	private static MockupPolygon SideArea(int side, MockupRoundedBox outer, double top, double right, double bottom, double left)
	{
		var (x, y, width, height) = (outer.X, outer.Y, outer.Width, outer.Height);
		ReadOnlySpan<double> corners = [x, y, x + width, y, x + width, y + height, x, y + height];
		ReadOnlySpan<double> inner = [x + left, y + top, x + width - right, y + top, x + width - right, y + height - bottom, x + left, y + height - bottom];
		var next = (side + 1) % 4;
		var (startX, startY, endX, endY) = (corners[2 * side], corners[(2 * side) + 1], corners[2 * next], corners[(2 * next) + 1]);
		var (middleX, middleY) = ((startX + endX) / 2, (startY + endY) / 2);
		var points = new List<(double X, double Y)>(8) { (x, y), (x + width, y), (x + width, y + height), (x, y + height) };
		foreach (var corner in (ReadOnlySpan<int>)[side, next])
		{
			var (cornerX, cornerY) = (corners[2 * corner], corners[(2 * corner) + 1]);
			points = Cut(points, cornerX, cornerY, inner[2 * corner] - cornerX, inner[(2 * corner) + 1] - cornerY, middleX, middleY);
		}

		points = Cut(points, x + (width / 2), y + (height / 2), endX - startX, endY - startY, middleX, middleY);
		var values = new double[points.Count * 2];
		for (var i = 0; i < points.Count; i++)
		{
			(values[2 * i], values[(2 * i) + 1]) = points[i];
		}

		return new MockupPolygon(values, values.Length);
	}

	/// <summary>
	/// The part of a polygon on the side of the line through (<paramref name="x"/>, <paramref name="y"/>) along
	/// (<paramref name="dx"/>, <paramref name="dy"/>) where (<paramref name="keepX"/>, <paramref name="keepY"/>) is. A
	/// line that the kept point is on cuts nothing.
	/// </summary>
	private static List<(double X, double Y)> Cut(List<(double X, double Y)> polygon, double x, double y, double dx, double dy, double keepX, double keepY)
	{
		var keep = (dx * (keepY - y)) - (dy * (keepX - x));
		if (Math.Abs(keep) < 1e-9)
		{
			return polygon;
		}

		double Side((double X, double Y) point) => ((dx * (point.Y - y)) - (dy * (point.X - x))) * Math.Sign(keep);

		var cut = new List<(double X, double Y)>(polygon.Count + 2);
		for (var i = 0; i < polygon.Count; i++)
		{
			var from = polygon[i];
			var to = polygon[(i + 1) % polygon.Count];
			var (fromSide, toSide) = (Side(from), Side(to));
			if (fromSide >= 0)
			{
				cut.Add(from);
			}

			if ((fromSide >= 0) != (toSide >= 0))
			{
				var t = fromSide / (fromSide - toSide);
				cut.Add((from.X + (t * (to.X - from.X)), from.Y + (t * (to.Y - from.Y))));
			}
		}

		return cut;
	}

	/// <summary>Starts a path of a border's ring, filled with <paramref name="color"/>, which the caller ends.</summary>
	private readonly void WriteRing(MockupOutline ring, MockupColor color)
	{
		_svg.StartElement("path");
		_svg.WriteAttribute("d", ring);
		_svg.WriteAttribute("fill-rule", "evenodd");
		WriteFill("fill", color);
	}

	private readonly void WriteLine(MockupStyle style, int side, double x1, double y1, double x2, double y2)
	{
		if (_context.Sketch is { } sketch)
		{
			WriteSketch(sketch.Line(x1, y1, x2, y2), style, side);
			return;
		}

		_svg.StartElement("line");
		_svg.WriteAttribute("x1", x1);
		_svg.WriteAttribute("y1", y1);
		_svg.WriteAttribute("x2", x2);
		_svg.WriteAttribute("y2", y2);
		WriteStroke(style, side);
		_svg.EndElement();
	}

	private readonly void DrawText(MockupNode node, double x, double y)
	{
		var texts = _texts;
		var style = node.Style;
		var run = node.Run;
		if (texts.HasRuns(run))
		{
			DrawRuns(node, x, y);
			return;
		}

		var text = texts.Text(run).AsSpan();
		var width = node.Box.BoxWidth;

		// The layout makes a text that an ellipsis cuts at most as wide as its element's content box.
		var cuts = MockupLayoutStep.Cuts(style);
		var lines = texts.Lines(run, width);
		var color = style.Color;
		for (var i = 0; i < lines.Count; i++)
		{
			var line = lines[i];
			var content = text.Slice(line.Start, line.Length);
			var lineWidth = line.Width;
			string? shortened = null;
			if (cuts && lineWidth > width + 0.01)
			{
				shortened = Fit(run, line.Start, line.Length, width);
			}

			// A line wider than its box starts at the box's start, whatever its text-align, as CSS has it.
			var align = lineWidth > width + 0.01 ? MockupTextAlign.Left : style.TextAlign;
			var left = align switch
			{
				MockupTextAlign.Center => x + (width / 2),
				MockupTextAlign.Right => x + width,
				_ => x,
			};
			WriteText(run, shortened ?? content, left, y + line.Top + line.Baseline, align, style.Decoration, color);
		}
	}

	/// <summary>
	/// A text of runs: a <c>text</c> for each line, in the element's font at the line's start, with a <c>tspan</c> at its
	/// own <c>x</c> for each part of a run on the line, so a viewer with another font moves no part. A part writes only
	/// what differs from the element's font, colour and decoration. An ellipsis is in the element's style. A line that a
	/// break leaves empty draws nothing. A text that keeps its spaces draws no space, and the part after a run of them
	/// stands at its own <c>x</c>.
	/// </summary>
	private readonly void DrawRuns(MockupNode node, double x, double y)
	{
		var texts = _texts;
		var style = node.Style;
		var run = node.Run;
		var text = texts.Text(run).AsSpan();
		var width = node.Box.BoxWidth;
		var cuts = MockupLayoutStep.Cuts(style);
		var spacing = texts.LetterSpacing(run);
		var font = texts.Font(run);
		var keeps = texts.KeepsSpaces(run);
		var fragments = new List<MockupFragment>();
		var backgrounds = new List<(MockupNode Run, int Depth, double Left, double Right)>();
		foreach (var line in texts.Lines(run, width))
		{
			fragments.Clear();
			texts.Fragments(run, line, fragments);
			if (fragments.Count == 0)
			{
				continue;
			}

			var kept = cuts && line.Width > width + 0.01 ? texts.Kept(run, line.Start, line.Length, width) : -1;
			var end = kept >= 0 ? line.Start + kept : line.Start + line.Length;

			// A line wider than its box starts at the box's start, whatever its text-align, as CSS has it.
			var spare = line.Width > width + 0.01 ? 0 : width - line.Width;
			var left = x + style.TextAlign switch
			{
				MockupTextAlign.Center => spare / 2,
				MockupTextAlign.Right => spare,
				_ => 0,
			};
			DrawRunBackgrounds(run, fragments, backgrounds, end, left, y + line.Top + line.Baseline);
			_svg.StartElement("text");
			_svg.WriteAttribute("x", left);
			_svg.WriteAttribute("y", y + line.Top + line.Baseline);
			WriteFont(font, style, null);
			foreach (var fragment in fragments)
			{
				var length = Math.Min(fragment.Length, end - fragment.Start);
				if (length <= 0)
				{
					continue;
				}

				var segment = fragment.Segment;
				if (!keeps)
				{
					WritePart(text.Slice(fragment.Start, length), left + fragment.X, segment, (font, style), spacing);
					continue;
				}

				// A viewer drops the spaces at a text's start and collapses a run of them, so each part between two spaces or more has its own x.
				var stop = fragment.Start + length;
				var at = fragment.Start;
				while (true)
				{
					while (at < stop && text[at] == ' ')
					{
						at++;
					}

					if (at == stop)
					{
						break;
					}

					var partEnd = at;
					while (partEnd < stop && (text[partEnd] != ' ' || (partEnd + 1 < stop && text[partEnd + 1] != ' ')))
					{
						partEnd++;
					}

					WritePart(text[at..partEnd], left + texts.Width(run, line.Start, at), segment, (font, style), spacing);
					at = partEnd;
				}
			}

			if (kept >= 0)
			{
				_svg.StartElement("tspan");
				_svg.WriteAttribute("x", left + texts.Width(run, line.Start, end));
				_svg.WriteText(MockupTexts.Ellipsis);
				_svg.EndElement();
			}

			_svg.EndElement();
		}
	}

	/// <summary>A part of a line of runs at its own <paramref name="x"/>, with what of its segment's font differs from the text's.</summary>
	private readonly void WritePart(ReadOnlySpan<char> part, double x, MockupSegment segment, (FontSpec Font, MockupStyle Style) outer, double spacing)
	{
		_svg.StartElement("tspan");
		_svg.WriteAttribute("x", x);
		WriteFont(segment.Font, segment.Style, outer);
		if (spacing == 0)
		{
			_svg.WriteText(part);
		}
		else
		{
			WriteSpaced(part, spacing);
		}

		_svg.EndElement();
	}

	/// <summary>
	/// The background of each run on a line that has one, behind the glyphs of its parts before <paramref name="end"/>: as
	/// wide as they are, and as tall as the run's font's ascent and descent over and under the line's baseline, as
	/// Chromium paints an inline box. A run's background is drawn before the runs inside it.
	/// </summary>
	private readonly void DrawRunBackgrounds(int run, List<MockupFragment> fragments, List<(MockupNode Run, int Depth, double Left, double Right)> backgrounds, int end, double left, double baseline)
	{
		backgrounds.Clear();
		foreach (var fragment in fragments)
		{
			var length = Math.Min(fragment.Length, end - fragment.Start);
			if (length <= 0)
			{
				continue;
			}

			var right = fragment.X + (length == fragment.Length ? fragment.Width : _texts.Width(run, fragment.Start, fragment.Start + length));
			var depth = 0;
			for (var owner = fragment.Segment.Owner; owner is { IsRun: true }; owner = owner.Parent)
			{
				depth++;
			}

			for (var owner = fragment.Segment.Owner; owner is { IsRun: true }; owner = owner.Parent, depth--)
			{
				if (owner.Style.Background.A <= 0 && !owner.Style.Background.Current)
				{
					continue;
				}

				var found = false;
				for (var i = 0; i < backgrounds.Count; i++)
				{
					if (ReferenceEquals(backgrounds[i].Run, owner))
					{
						backgrounds[i] = backgrounds[i] with { Left = Math.Min(backgrounds[i].Left, fragment.X), Right = Math.Max(backgrounds[i].Right, right) };
						found = true;
						break;
					}
				}

				if (!found)
				{
					var at = backgrounds.Count;
					while (at > 0 && backgrounds[at - 1].Depth > depth)
					{
						at--;
					}

					backgrounds.Insert(at, (owner, depth, fragment.X, right));
				}
			}
		}

		foreach (var (owner, _, from, to) in backgrounds)
		{
			var (ascent, height) = _texts.Glyphs(MockupTexts.FontOf(owner.Style));
			WriteRect(left + from, baseline - ascent, to - from, height, 0, 0);
			WriteFill("fill", owner.Style.Resolve(owner.Style.Background));
			_svg.EndElement();
		}
	}

	/// <summary>
	/// The font, the decoration and the fill of a text, or of a part of it those that differ from <paramref name="outer"/>,
	/// the text's own.
	/// </summary>
	private readonly void WriteFont(FontSpec font, MockupStyle style, (FontSpec Font, MockupStyle Style)? outer)
	{
		var whole = outer is null;
		var (outerFont, outerStyle) = outer ?? (font, style);
		if (whole || font.Family != outerFont.Family)
		{
			_svg.WriteAttribute("font-family", font.Family);
		}

		if (whole || font.Size != outerFont.Size)
		{
			_svg.WriteAttribute("font-size", font.Size);
		}

		if (whole ? font.Weight != 400 : font.Weight != outerFont.Weight)
		{
			_svg.WriteAttribute("font-weight", font.Weight);
		}

		if (whole ? font.Style == FontStyle.Italic : font.Style != outerFont.Style)
		{
			_svg.WriteAttribute("font-style", font.Style == FontStyle.Italic ? "italic" : "normal");
		}

		if ((whole || style.Decoration != outerStyle.Decoration) && style.Decoration != MockupDecoration.None)
		{
			_svg.WriteAttribute("text-decoration", style.Decoration == MockupDecoration.Underline ? "underline" : "line-through");
		}

		if (whole || !style.Color.Same(outerStyle.Color))
		{
			WriteFill("fill", style.Color);
		}
	}

	/// <summary>
	/// An item's marker on its first line, with its end and the space after it at the start of the item's content box,
	/// in the item's font and colour. It is never underlined, as a browser draws no line under an absolute box's text.
	/// </summary>
	private readonly void DrawMarker(MockupNode node, double x, double y)
	{
		var run = node.Marker;
		var box = node.Box;
		var marker = _texts.Text(run);
		var width = _texts.Width(run, marker + " ");
		var top = y + box.BorderTop + box.PaddingTop;
		WriteText(run, marker, x + box.BorderLeft + box.PaddingLeft - width, top + _texts.Baseline(run), MockupTextAlign.Left, MockupDecoration.None, node.Style.Color);
	}

	/// <summary>One line of text in the font of <paramref name="run"/>, anchored at <paramref name="x"/> as <paramref name="align"/> says.</summary>
	private readonly void WriteText(int run, ReadOnlySpan<char> text, double x, double baseline, MockupTextAlign align, MockupDecoration decoration, MockupColor color)
	{
		var font = _texts.Font(run);
		var spacing = _texts.LetterSpacing(run);

		// The spacing after the last character is in the line's width, and a dx is only between two characters.
		x -= align switch
		{
			MockupTextAlign.Center => spacing / 2,
			MockupTextAlign.Right => spacing,
			_ => 0,
		};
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

		if (decoration != MockupDecoration.None)
		{
			_svg.WriteAttribute("text-decoration", decoration == MockupDecoration.Underline ? "underline" : "line-through");
		}

		WriteFill("fill", color);
		if (spacing == 0)
		{
			_svg.WriteText(text);
		}
		else
		{
			WriteSpaced(text, spacing);
		}

		_svg.EndElement();
	}

	/// <summary>
	/// A text with <paramref name="spacing"/> after each character: each character after the first is a <c>tspan</c>
	/// with that <c>dx</c>, which every viewer and both outputs draw. A space goes with the character before it, and the
	/// character after it takes its spacing too.
	/// </summary>
	private readonly void WriteSpaced(ReadOnlySpan<char> text, double spacing)
	{
		var at = 0;
		var gap = 0.0;
		while (at < text.Length)
		{
			var length = char.IsHighSurrogate(text[at]) && at + 1 < text.Length ? 2 : 1;
			while (at + length < text.Length && text[at + length] == ' ')
			{
				length++;
			}

			var spaces = 0;
			while (spaces < length && text[at + length - 1 - spaces] == ' ')
			{
				spaces++;
			}

			if (at == 0)
			{
				_svg.WriteText(text[..length]);
			}
			else
			{
				_svg.StartElement("tspan");
				_svg.WriteAttribute("dx", gap);
				_svg.WriteText(text.Slice(at, length));
				_svg.EndElement();
			}

			gap = spacing * (1 + spaces);
			at += length;
		}
	}

	/// <summary>
	/// What a control, an img or an icon draws inside its box: a field's value or its dimmed placeholder, the mark of a
	/// check box or a radio that is on, a select's chevron, an img's crossed lines and alt, or the icon.
	/// </summary>
	/// <param name="taken">Whether a walk draws what the control shows, which the part then leaves out.</param>
	private void DrawPart(MockupNode node, MockupElement element, double x, double y, bool taken = false)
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
				if (element.Checked && !taken)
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

				if (node.Shown >= 0 && !taken)
				{
					var lineTop = top + ((height - _texts.LineHeight(node.Shown)) / 2);
					DrawLine(node, element, left, lineTop, room);
				}

				break;
			case "textarea" when node.Shown >= 0 && !taken:
				var lineHeight = _texts.LineHeight(node.Shown);
				var lines = _texts.Lines(node.Shown, width);
				var text = _texts.Text(node.Shown).AsSpan();
				var color = TextColor(element, style);
				for (var i = 0; i < lines.Count && (i == 0 || (i + 1) * lineHeight <= height + 0.01); i++)
				{
					WriteText(node.Shown, text.Slice(lines[i].Start, lines[i].Length), Anchor(style, left, width), top + (i * lineHeight) + _texts.Baseline(node.Shown), style.TextAlign, style.Decoration, color);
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
			case "progress":
				DrawProgress(element, style, x, y, box);
				break;
		}
	}

	/// <summary>
	/// The filled part of a progress bar: its content box from the left to its value over its max, in the text's colour,
	/// inside the content box's rounded corners.
	/// </summary>
	private void DrawProgress(MockupElement element, MockupStyle style, double x, double y, PwtBox box)
	{
		var content = new MockupRoundedBox(x, y, box.BoxWidth, box.BoxHeight, MockupCorners.Of(style, box.BoxWidth, box.BoxHeight))
			.Inset(box.BorderTop + box.PaddingTop, box.BorderRight + box.PaddingRight, box.BorderBottom + box.PaddingBottom, box.BorderLeft + box.PaddingLeft);
		var filled = content.Width * element.Filled;
		if (filled <= 0 || content.Height <= 0)
		{
			return;
		}

		var id = $"{_context.SvgId}-clip-{_clips++}";
		_svg.StartElement("clipPath");
		_svg.WriteAttribute("id", id);
		WriteShape(content);
		_svg.EndElement();
		_svg.EndElement();
		WriteRect(content.X, content.Y, filled, content.Height, 0, 0);
		WriteFill("fill", style.Color);
		_svg.WriteAttribute("clip-path", $"url(#{id})");
		_svg.EndElement();
	}

	/// <summary>
	/// A summary's disclosure triangle, half its font size wide and tall, pointing right when its details is closed and
	/// down when it is open. It ends 0.3 of the font size before the content box and is centred on the first line.
	/// </summary>
	private readonly void DrawDisclosure(MockupNode node, double x, double y)
	{
		var style = node.Style;
		var box = node.Box;
		var size = style.FontSize / 2;
		var left = x + box.BorderLeft + box.PaddingLeft - (style.FontSize * 0.3) - size;
		var top = y + box.ContentTop + ((_texts.LineHeight(style) - size) / 2);
		var d = node.Parent?.Element is { Open: true }
			? $"M{left} {top} L{left + size} {top} L{left + (size / 2)} {top + size} Z"
			: $"M{left} {top} L{left + size} {top + (size / 2)} L{left} {top + size} Z";
		_svg.StartElement("path");
		_svg.WriteAttribute("d", d);
		WriteFill("fill", style.Color);
		_svg.EndElement();
	}

	/// <summary>A field's one line of text in a box <paramref name="room"/> wide, cut with an ellipsis when it is wider.</summary>
	private readonly void DrawLine(MockupNode node, MockupElement element, double left, double lineTop, double room)
	{
		var run = node.Shown;
		var text = _texts.Text(run);
		var shown = Fit(run, 0, text.Length, room);
		WriteText(run, shown, Anchor(node.Style, left, room), lineTop + _texts.Baseline(run), node.Style.TextAlign, node.Style.Decoration, TextColor(element, node.Style));
	}

	/// <summary>An img's alt in the middle of its box, on its background so that the crossed lines do not run through it.</summary>
	private readonly void DrawAlt(MockupNode node, double left, double top, double width, double height)
	{
		var run = node.Shown;
		var style = node.Style;
		var shown = Fit(run, 0, _texts.Text(run).Length, width);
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

		WriteText(run, shown, left + (width / 2), lineTop + _texts.Baseline(run), MockupTextAlign.Center, style.Decoration, style.Color);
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
			if (_context.Sketch is { } sketch)
			{
				foreach (var d in sketch.Line(x1, top, x2, bottom))
				{
					_svg.StartElement("path");
					_svg.WriteAttribute("d", d);
					_svg.WriteAttribute("fill", "none");
					WriteFill("stroke", style.Color);
					_svg.WriteAttribute("stroke-width", 1);
					_svg.EndElement();
				}

				continue;
			}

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
	/// <c>currentColor</c>. A name without a colon that the host lacks is looked up again under
	/// <see cref="BareIconPack"/>, so <c>add</c> is <c>material-symbols:add</c>. A name the host lacks draws mermaid's
	/// unknown icon and gives a warning.
	/// </summary>
	private void DrawIcon(MockupElement element, MockupStyle style, double left, double top, double width, double height)
	{
		var name = element.Name ?? "";
		var icon = _context.Icons.GetIcon(name) ?? (name.Length == 0 || name.Contains(':', StringComparison.Ordinal) ? null : _context.Icons.GetIcon(BareIconPack + ":" + name));
		if (icon is null)
		{
			if (_unknownIcons.Add(element))
			{
				_context.Report(new MermaidDiagnostic(
					DiagnosticSeverity.Warning,
					$"The icon '{name}' is not one the host gives, so it is drawn as the unknown icon. A name is the pack's prefix and the icon's name, such as mdi:magnify, and a name without a prefix is one of {BareIconPack}, as add is {BareIconPack}:add.",
					element.Line,
					element.Column)
				{ Code = MockupProblems.UnknownIcon, File = element.File });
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

	/// <summary>The text from <paramref name="start"/>, or as much of it as fits in <paramref name="room"/> with an ellipsis after it.</summary>
	private readonly string Fit(int run, int start, int length, double room)
	{
		var text = _texts.Text(run).AsSpan(start, length);
		var kept = _texts.Kept(run, start, length, room);
		return kept < 0 ? text.ToString() : string.Concat(text[..kept], MockupTexts.Ellipsis);
	}

	/// <summary>A field's text colour: the style's, at half its opacity for a placeholder.</summary>
	private static MockupColor TextColor(MockupElement element, MockupStyle style)
	{
		if (!element.ShowsValue)
		{
			return style.Color with { A = style.Color.A * PlaceholderOpacity };
		}

		return style.Color;
	}

	private static double Anchor(MockupStyle style, double left, double width) => style.TextAlign switch
	{
		MockupTextAlign.Center => left + (width / 2),
		MockupTextAlign.Right => left + width,
		_ => left,
	};

	/// <summary>
	/// Starts the shape of a rounded box, which the caller ends after its paint: a <c>rect</c> when its corners are
	/// alike, and else a <c>path</c>.
	/// </summary>
	private readonly void WriteShape(MockupRoundedBox box)
	{
		if (box.Corners.Uniform)
		{
			var (rx, ry) = box.Corners.Radius(0);
			WriteRect(box.X, box.Y, box.Width, box.Height, rx, ry);
			return;
		}

		_svg.StartElement("path");
		_svg.WriteAttribute("d", new MockupOutline(box));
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

	/// <summary>The paths of a rough stroke, each painted as the side <paramref name="side"/> of the border.</summary>
	private readonly void WriteSketch(IReadOnlyList<string> paths, MockupStyle style, int side)
	{
		foreach (var d in paths)
		{
			_svg.StartElement("path");
			_svg.WriteAttribute("d", d);
			_svg.WriteAttribute("fill", "none");
			WriteStroke(style, side);
			_svg.EndElement();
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
			_svg.WriteAttribute(name == "stroke" ? "stroke-opacity" : "fill-opacity", color.A);
		}
	}

	private static int Channel(double value) => (int)Math.Round(Math.Clamp(value, 0, 255));
}

/// <summary>The part of a fieldset's top border its legend breaks: from <see cref="Left"/> to <see cref="Right"/>, down to <see cref="Bottom"/>.</summary>
internal readonly struct MockupGap(double left, double right, double bottom)
{
	public double Left { get; } = left;

	public double Right { get; } = right;

	public double Bottom { get; } = bottom;
}

/// <summary>A clip a box is drawn inside: the padding box of a box with <c>overflow: hidden</c>, inside the clips of that box.</summary>
internal sealed class MockupClip(MockupRoundedBox shape, MockupClip? next)
{
	public MockupRoundedBox Shape { get; } = shape;

	public MockupClip? Next { get; } = next;
}

/// <summary>
/// A positioned box a stacking context paints: the box, where its parent's border box is drawn, and the clips it is
/// drawn inside.
/// </summary>
internal sealed class MockupLayer(MockupNode node, double x, double y, MockupClip? clips)
{
	public MockupNode Node { get; } = node;

	public double X { get; } = x;

	public double Y { get; } = y;

	public MockupClip? Clips { get; } = clips;

	/// <summary>The box's <c>z-index</c>, with <c>auto</c> as 0.</summary>
	public int Z => Node.Style.ZIndex ?? 0;
}
