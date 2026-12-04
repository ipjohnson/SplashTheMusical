// Upstream: packages/mermaid/src/diagrams/packet/renderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// Writes a <see cref="PacketLayout"/> as <c>draw</c> builds its DOM: a <c>g</c> per word with each block's
/// <c>rect.packetBlock</c>, its <c>text.packetLabel</c> and its bit numbers, then the <c>text.packetTitle</c>.
/// </summary>
internal static class PacketRenderer
{
	public static void Render(PacketLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		foreach (var word in layout.Words)
		{
			svg.StartElement("g");
			foreach (var block in word)
			{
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
			}

			svg.EndElement();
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
