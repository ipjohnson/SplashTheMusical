// Upstream: packages/mermaid/src/diagrams/packet/renderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// Writes a <see cref="PacketLayout"/> as <c>draw</c> builds its DOM: a <c>g</c> per word with each block's
/// <c>rect.packetBlock</c>, its <c>text.packetLabel</c> and its bit numbers, then the <c>text.packetTitle</c>.
/// </summary>
internal static class PacketRenderer
{
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each piece of a field, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on each field's first piece after the rows, or <c>null</c>.</param>
	public static void Render(PacketLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var fields = svg.RecordsLayers || animation is not null || states is not null ? layout.Fields : null;
		foreach (var word in layout.Words)
		{
			svg.StartElement("g");
			foreach (var block in word)
			{
				var index = fields is null ? -1 : PacketAnimation.FieldOf(fields, block.Start);
				var id = index < 0 ? null : PacketAnimation.FieldId(index);
				var animated = false;
				if (id is not null)
				{
					svg.BeginLayer(id);
					animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
				}

				svg.StartElement("rect");
				svg.WriteAttribute("x", block.X);
				svg.WriteAttribute("y", block.Y);
				svg.WriteAttribute("width", block.Width);
				svg.WriteAttribute("height", block.Height);
				if (layout.CornerRadius is { } radius)
				{
					svg.WriteAttribute("rx", radius);
					svg.WriteAttribute("ry", radius);
				}

				svg.WriteAttribute("class", "packetBlock");
				svg.EndElement();

				WriteText(svg, block.Label, "packetLabel");
				if (block.LeadingBit is { } leading)
				{
					WriteText(svg, leading, "packetByte start");
				}

				if (block.TrailingBit is { } trailing)
				{
					WriteText(svg, trailing, "packetByte end");
				}

				if (id is not null)
				{
					if (animated || svg.RecordsLayers)
					{
						WriteExtent(svg, block, layout.ByteFontSize);
					}

					AnimationStylesheet.EndGroup(svg, animated);
					svg.EndLayer();
				}
			}

			svg.EndElement();
		}

		if (states is not null)
		{
			WriteStates(layout, svg, states);
		}

		var title = layout.Title;
		svg.StartElement("text");
		svg.WriteAttribute("x", title.X);
		svg.WriteAttribute("y", title.Y);
		svg.WriteAttribute("dominant-baseline", "middle");
		svg.WriteAttribute("text-anchor", "middle");
		svg.WriteAttribute("class", "packetTitle");
		svg.WriteText(title.Text);
		svg.EndElement();
	}

	/// <summary>
	/// An unpainted rect over a piece and its bit numbers above it, with room for their ink. The browser scales an
	/// animated group about the centre of its shapes and text, and the layers of the attribute output about the centre of
	/// its shapes alone, so this rect gives both the same centre.
	/// </summary>
	private static void WriteExtent(SvgWriter svg, PacketBlockDrawing block, double byteFontSize)
	{
		const double Room = 4;
		var top = block.LeadingBit is { } bit ? Math.Min(block.Y, bit.Y - (byteFontSize * 1.25)) : block.Y;
		svg.StartElement("rect");
		svg.WriteAttribute("x", block.X - Room);
		svg.WriteAttribute("y", top - Room);
		svg.WriteAttribute("width", block.Width + (2 * Room));
		svg.WriteAttribute("height", block.Y + block.Height - top + (2 * Room));
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("stroke", "none");
		svg.EndElement();
	}

	// The state actions' drawings on the first piece of each field, after every row, so none is drawn over them.
	private static void WriteStates(PacketLayout layout, SvgWriter svg, StateDrawing states)
	{
		var first = new List<(string Id, PacketBlockDrawing Block)>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (id, block) in PacketAnimation.Pieces(layout))
		{
			if (id is not null && seen.Add(id) && states.Draws(id))
			{
				first.Add((id, block));
			}
		}

		if (first.Count == 0)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-states");
		foreach (var (id, block) in first)
		{
			states.WriteOn(svg, id, block.X + (block.Width / 2), block.Y + (block.Height / 2), block.Width, block.Height);
		}

		svg.EndElement();
	}

	private static void WriteText(SvgWriter svg, PacketText text, string className)
	{
		svg.StartElement("text");
		svg.WriteAttribute("x", text.X);
		svg.WriteAttribute("y", text.Y);
		svg.WriteAttribute("class", className);
		svg.WriteAttribute("dominant-baseline", text.Middle ? "middle" : "auto");
		svg.WriteAttribute("text-anchor", text.Anchor);
		svg.WriteText(text.Text);
		svg.EndElement();
	}
}
