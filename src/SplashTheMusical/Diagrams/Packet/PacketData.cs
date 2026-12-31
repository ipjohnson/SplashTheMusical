namespace SplashTheMusical.Diagrams.Packet;

/// <summary>A piece of a block on one row, as <c>getNextFittingBlock</c> cuts it. <see cref="Bits"/> keeps its arithmetic.</summary>
internal readonly struct PacketPiece(double start, double end, double bits, string label)
{
	public double Start { get; } = start;

	public double End { get; } = end;

	public double Bits { get; } = bits;

	public string Label { get; } = label;
}

/// <summary>
/// The second half of <c>populate</c> in <c>packet/parser.ts</c>: the blocks cut into rows of
/// <paramref name="bitsPerRow"/> bits, the words <c>PacketDB.getPacket</c> returns. It stops adding words at
/// <see cref="MaxPacketSize"/>, then adds the word it holds.
/// </summary>
internal static class PacketData
{
	/// <summary><c>maxPacketSize</c>.</summary>
	public const int MaxPacketSize = 10_000;

	/// <summary>The words of a document <see cref="PacketParser.BlockError"/> accepts.</summary>
	public static List<List<PacketPiece>> Words(PacketDocument document, double bitsPerRow)
	{
		ArgumentNullException.ThrowIfNull(document);
		var packet = new List<List<PacketPiece>>();
		var lastBit = -1.0;
		var word = new List<PacketPiece>();
		var row = 1.0;
		foreach (var block in document.Blocks)
		{
			var start = block.Start ?? lastBit + 1;
			var end = block.End ?? start + (block.Bits ?? 1) - 1;
			var bits = block.Bits ?? end - start + 1;
			lastBit = end;
			var piece = new PacketPiece(start, end, bits, block.Label);
			while (word.Count <= bitsPerRow + 1 && packet.Count < MaxPacketSize)
			{
				var (fitting, next) = NextFittingBlock(piece, row, bitsPerRow);
				word.Add(fitting);
				if (fitting.End + 1 == row * bitsPerRow)
				{
					PushWord(packet, word);
					word = [];
					row++;
				}

				if (next is not { } rest)
				{
					break;
				}

				piece = rest;
			}
		}

		PushWord(packet, word);
		return packet;
	}

	private static void PushWord(List<List<PacketPiece>> packet, List<PacketPiece> word)
	{
		if (word.Count > 0)
		{
			packet.Add(word);
		}
	}

	/// <summary><c>getNextFittingBlock</c>: the block, or its piece on the row and the rest.</summary>
	private static (PacketPiece Fitting, PacketPiece? Next) NextFittingBlock(PacketPiece block, double row, double bitsPerRow)
	{
		if (block.Start > block.End)
		{
			throw new MermaidParseException(new MermaidDiagnostic(
				DiagnosticSeverity.Error,
				$"Block start {JsNumber.ToString(block.Start)} is greater than block end {JsNumber.ToString(block.End)}.",
				0,
				0));
		}

		if (block.End + 1 <= row * bitsPerRow)
		{
			return (block, null);
		}

		var rowEnd = (row * bitsPerRow) - 1;
		var rowStart = row * bitsPerRow;
		return (new PacketPiece(block.Start, rowEnd, rowEnd - block.Start, block.Label), new PacketPiece(rowStart, block.End, block.End - rowStart, block.Label));
	}
}
