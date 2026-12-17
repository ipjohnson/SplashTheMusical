using SplashTheMusical.Diagrams;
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

	private readonly MockupLayout _layout;
	private readonly SvgWriter _svg;
	private readonly DiagramRenderContext _context;
	private readonly List<(MockupNode Node, double X, double Y)> _positioned = [];
	private MockupTexts _texts;
	private int _clips;

	private MockupRenderer(MockupLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		_layout = layout;
		_svg = svg;
		_context = context;
		_texts = layout.Texts;
	}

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
		var font = texts.Font(run);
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

			_svg.StartElement("text");
			_svg.WriteAttribute("x", style.TextAlign switch
			{
				MockupTextAlign.Center => x + (width / 2),
				MockupTextAlign.Right => x + width,
				_ => x,
			});
			_svg.WriteAttribute("y", y + (i * texts.LineHeight(run)) + texts.Baseline(run));
			if (style.TextAlign != MockupTextAlign.Left)
			{
				_svg.WriteAttribute("text-anchor", style.TextAlign == MockupTextAlign.Center ? "middle" : "end");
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
			_svg.WriteText(shortened ?? content);
			_svg.EndElement();
		}
	}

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
