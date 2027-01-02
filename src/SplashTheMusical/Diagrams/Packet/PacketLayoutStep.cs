// Upstream: packages/mermaid/src/diagrams/packet/renderer.ts
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The arithmetic of <c>draw</c> and <c>drawWord</c> in <c>renderer.ts</c>, with the config <c>PacketDB.getConfig</c>
/// gives: <c>paddingY</c> grows by 10 when <c>showBits</c> is on, to make room for the bit numbers.
/// </summary>
internal static class PacketLayoutStep
{
	public static PacketLayout Run(PacketDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var packet = config.Packet;
		var rowHeight = packet.RowHeight ?? 32;
		var paddingX = packet.PaddingX ?? 5;
		var showBits = packet.ShowBits ?? true;
		var paddingY = (packet.PaddingY ?? 5) + (showBits ? 10 : 0);
		var bitWidth = packet.BitWidth ?? 32;
		var bitsPerRow = packet.BitsPerRow ?? 32;
		var descending = packet.BitOrder == "descending";

		var words = PacketData.Words(document, bitsPerRow);
		var title = context.OwnTitle(Title(document)) ?? "";
		var totalRowHeight = rowHeight + paddingY;
		var svgHeight = (totalRowHeight * (words.Count + 1)) - (title.Length > 0 ? 0 : rowHeight);
		var svgWidth = (bitWidth * bitsPerRow) + 2;

		var drawn = new List<IReadOnlyList<PacketBlockDrawing>>(words.Count);
		for (var rowNumber = 0; rowNumber < words.Count; rowNumber++)
		{
			context.Checkpoint.Check();
			var word = words[rowNumber];
			var wordY = (rowNumber * (rowHeight + paddingY)) + paddingY;
			var blocks = new List<PacketBlockDrawing>(word.Count);
			foreach (var block in word)
			{
				var bits = block.End - block.Start + 1;
				var firstColumn = block.Start % bitsPerRow;
				var column = descending ? bitsPerRow - firstColumn - bits : firstColumn;
				var blockX = (column * bitWidth) + 1;
				var width = (bits * bitWidth) - paddingX;
				var label = new PacketText(Shown(block.Label), blockX + (width / 2), wordY + (rowHeight / 2), "middle", true);
				PacketText? leading = null;
				PacketText? trailing = null;
				if (showBits)
				{
					var (leadingBit, trailingBit) = descending ? (block.End, block.Start) : (block.Start, block.End);
					var isSingleBlock = bits == 1;
					var bitNumberY = wordY - 2;
					leading = new PacketText(JsNumber.ToString(leadingBit), blockX + (isSingleBlock ? width / 2 : 0), bitNumberY, isSingleBlock ? "middle" : "start", false);
					if (!isSingleBlock)
					{
						trailing = new PacketText(JsNumber.ToString(trailingBit), blockX + width, bitNumberY, "end", false);
					}
				}

				blocks.Add(new PacketBlockDrawing(block.Start, block.End, blockX, wordY, width, rowHeight, label, leading, trailing));
			}

			drawn.Add(blocks);
		}

		return new PacketLayout(svgWidth, packet.UseMaxWidth is false ? svgHeight : null, new(0, 0, svgWidth, svgHeight))
		{
			Words = drawn,
			Title = new PacketText(title, svgWidth / 2, svgHeight - (totalRowHeight / 2), "middle", true),
			CornerRadius = context.Look.CornerRadius,
			LabelFontSize = PacketStyles.FontSize(config, "labelFontSize", 12),
			ByteFontSize = PacketStyles.FontSize(config, "byteFontSize", 10),
			TitleFontSize = PacketStyles.FontSize(config, "titleFontSize", 14),
		};
	}

	/// <summary>
	/// The title the SVG shows: the <c>title</c> statement's text when it is not empty, else the front matter's
	/// <c>title</c>, which mermaid.js gives the db before it parses, each after <c>setDiagramTitle</c>'s
	/// <c>sanitizeText</c>.
	/// </summary>
	internal static string Title(PacketDocument document)
	{
		var title = !string.IsNullOrEmpty(document.DiagramTitle) ? document.DiagramTitle : document.Title;
		return string.IsNullOrEmpty(title) ? "" : Shown(FlowchartLabels.Sanitized(title));
	}

	/// <summary>A db text as the SVG shows it, with mermaid.js's entity codes as the characters they name.</summary>
	private static string Shown(string text) => text.Length == 0 ? text : EntityCodes.Decode(text);
}
