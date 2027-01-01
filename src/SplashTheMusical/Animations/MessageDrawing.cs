using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Animations;

/// <summary>
/// Draws the <see cref="MessageOverlay"/>s of a link, each in a layer of its own id and, in the stylesheet output, in a
/// group of its animated class. A drawing, a trail and a stream are the link's path again, drawn after the link. A token
/// is a pill with its text, or a dot, at the start of the path it runs along, drawn after the nodes so none covers it.
/// Every overlay is hidden from a screen reader.
/// </summary>
internal sealed class MessageDrawing(AnimationMessages messages, AnimationRoles roles, ITextMeasurer measurer, string fontFamily, AnimationStylesheet? sheet)
{
	private const double PillHeight = 18;
	private const double PillPadding = 7;

	/// <summary>The gap between the end of a bar and the pill of its value.</summary>
	private const double ValueGap = 4;

	/// <summary>Whether the link with the id has a token to draw.</summary>
	public bool DrawsTokens(string ownerId) => Has(messages.Of(ownerId), MessageOverlayKind.Token);

	/// <summary>Writes the drawing, the trails and the streams of the link with the id, in the link's coordinates.</summary>
	public void WriteLink(SvgWriter svg, string ownerId)
	{
		foreach (var kind in (MessageOverlayKind[])[MessageOverlayKind.Draw, MessageOverlayKind.Trail, MessageOverlayKind.Stream])
		{
			foreach (var overlay in messages.Of(ownerId))
			{
				if (overlay.Kind == kind)
				{
					WritePath(svg, overlay);
				}
			}
		}
	}

	/// <summary>Whether the animation has a sweep's playhead to draw.</summary>
	public bool DrawsPlayheads => Has(messages.Overlays, MessageOverlayKind.Playhead);

	/// <summary>Writes each sweep's playhead, in the chart's coordinates.</summary>
	public void WritePlayheads(SvgWriter svg)
	{
		foreach (var overlay in messages.Overlays)
		{
			if (overlay.Kind == MessageOverlayKind.Playhead)
			{
				WritePath(svg, overlay);
			}
		}
	}

	private void WritePath(SvgWriter svg, MessageOverlay overlay)
	{
		Begin(svg, overlay);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, overlay.Path);
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, overlay.Kind != MessageOverlayKind.Stream && overlay.Token.Role is { } role ? roles[role].Color : Paint(overlay.Stroke));
		svg.WriteAttribute("stroke-width", overlay.Width);
		if (overlay.Opacity < 1)
		{
			svg.WriteAttribute("stroke-opacity", overlay.Opacity);
		}

		svg.EndElement();
		End(svg, overlay);
	}

	/// <summary>
	/// Writes each copy of the name of the task with the id that a sweep shows, each in its layer and group, drawn by
	/// <paramref name="write"/> as the task's own name is, without its id.
	/// </summary>
	public void WriteName(SvgWriter svg, string ownerId, Action<SvgWriter> write)
	{
		ArgumentNullException.ThrowIfNull(write);
		foreach (var overlay in messages.Of(ownerId))
		{
			if (overlay.Kind == MessageOverlayKind.Name)
			{
				Begin(svg, overlay);
				write(svg);
				End(svg, overlay);
			}
		}
	}

	/// <summary>Whether a move grows the column with the id.</summary>
	public bool DrawsGrown(string ownerId) => Has(messages.Of(ownerId), MessageOverlayKind.Grow);

	private static bool Has(IReadOnlyList<MessageOverlay> overlays, MessageOverlayKind kind)
	{
		foreach (var overlay in overlays)
		{
			if (overlay.Kind == kind)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Writes each copy of the rect of the column with the id that a move grows it to, each in its layer and group,
	/// drawn by <paramref name="write"/> with the copy's box as the column's own rect is.
	/// </summary>
	public void WriteGrown(SvgWriter svg, string ownerId, Action<SvgWriter, (double X, double Y, double Width, double Height)> write)
	{
		ArgumentNullException.ThrowIfNull(write);
		foreach (var overlay in messages.Of(ownerId))
		{
			if (overlay.Kind == MessageOverlayKind.Grow)
			{
				Begin(svg, overlay);
				write(svg, overlay.Box);
				End(svg, overlay);
			}
		}
	}

	/// <summary>
	/// Writes each value the bar with the id holds still at, a pill above the end the value reaches, or right of it on a
	/// bar that lies, and on the other side for a bar that grows down or to the left.
	/// </summary>
	public void WriteValues(SvgWriter svg, string ownerId)
	{
		foreach (var overlay in messages.Of(ownerId))
		{
			if (overlay.Kind != MessageOverlayKind.Value)
			{
				continue;
			}

			Begin(svg, overlay);
			var (x, y) = overlay.Start;
			if (overlay.Beside)
			{
				var width = measurer.Measure(overlay.Token.Text, new FontSpec(fontFamily, StateDrawing.FontSize)).Width + (2 * PillPadding);
				x = overlay.Behind ? x - ValueGap - (width / 2) : x + ValueGap + (width / 2);
				if (overlay.Limit is { } limit)
				{
					x = overlay.Behind ? Math.Max(x, limit + (width / 2)) : Math.Min(x, limit - (width / 2));
				}
			}
			else
			{
				y = overlay.Behind ? y + ValueGap + (PillHeight / 2) : y - ValueGap - (PillHeight / 2);
				if (overlay.Limit is { } limit)
				{
					y = overlay.Behind ? Math.Min(y, limit - (PillHeight / 2)) : Math.Max(y, limit + (PillHeight / 2));
				}
			}

			WritePill(svg, overlay.Token, x, y);
			End(svg, overlay);
		}
	}

	/// <summary>Writes the tokens of the link with the id, in the link's coordinates.</summary>
	public void WriteTokens(SvgWriter svg, string ownerId)
	{
		foreach (var overlay in messages.Of(ownerId))
		{
			if (overlay.Kind != MessageOverlayKind.Token)
			{
				continue;
			}

			Begin(svg, overlay);
			var (x, y) = overlay.Start;
			if (overlay.Token.Text.Length == 0)
			{
				svg.StartElement("circle");
				svg.WriteAttribute(SvgName.Class, "stm-message-dot");
				svg.WriteAttribute("cx", x);
				svg.WriteAttribute("cy", y);
				svg.WriteAttribute("r", overlay.Radius);
				svg.WriteAttribute(SvgName.Fill, overlay.Token.Role is { } role ? roles[role].Color : overlay.Fill is { } fill && SvgValues.IsAllowedPaint(fill) ? fill : Paint(overlay.Stroke));
				svg.WriteAttribute(SvgName.Stroke, "none");
				svg.EndElement();
			}
			else
			{
				WritePill(svg, overlay.Token, x, y);
			}

			End(svg, overlay);
		}
	}

	private string Paint(string? stroke) => stroke is not null && SvgValues.IsAllowedPaint(stroke) ? stroke : roles.Border;

	private void WritePill(SvgWriter svg, AnimationToken token, double cx, double cy)
	{
		var paint = roles.Of(token.Role);
		var width = measurer.Measure(token.Text, new FontSpec(fontFamily, StateDrawing.FontSize)).Width + (2 * PillPadding);
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Transform, $"translate({cx}, {cy})");
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, -width / 2);
		svg.WriteAttribute(SvgName.Y, -PillHeight / 2);
		svg.WriteAttribute(SvgName.Width, width);
		svg.WriteAttribute(SvgName.Height, PillHeight);
		svg.WriteAttribute("rx", PillHeight / 2);
		svg.WriteAttribute("ry", PillHeight / 2);
		svg.WriteAttribute(SvgName.Fill, paint.Color);
		svg.WriteAttribute(SvgName.Stroke, token.Role is null ? roles.Border : paint.Color);
		svg.WriteAttribute("stroke-width", 1);
		svg.EndElement();
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.TextAnchor, "middle");
		svg.WriteAttribute("dominant-baseline", "central");
		svg.WriteAttribute(SvgName.FontSize, StateDrawing.FontSize);
		svg.WriteAttribute(SvgName.Fill, paint.On);
		svg.WriteText(token.Text);
		svg.EndElement();
		svg.EndElement();
	}

	private void Begin(SvgWriter svg, MessageOverlay overlay)
	{
		svg.BeginLayer(overlay.Id);
		if (sheet?.ClassOf(overlay.Id) is { } classes)
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, classes);
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, overlay.Kind switch
		{
			MessageOverlayKind.Token => "stm-message stm-message-token",
			MessageOverlayKind.Trail => "stm-message stm-message-trail",
			MessageOverlayKind.Stream => "stm-message stm-message-stream",
			MessageOverlayKind.Name => "stm-message stm-message-name",
			MessageOverlayKind.Playhead => "stm-message stm-message-playhead",
			MessageOverlayKind.Grow => "stm-message stm-message-grow",
			MessageOverlayKind.Value => "stm-message stm-message-value",
			_ => "stm-message stm-message-draw",
		});
		svg.WriteAttribute("aria-hidden", "true");
	}

	private void End(SvgWriter svg, MessageOverlay overlay)
	{
		svg.EndElement();
		if (sheet?.ClassOf(overlay.Id) is not null)
		{
			svg.EndElement();
		}

		svg.EndLayer();
	}
}
