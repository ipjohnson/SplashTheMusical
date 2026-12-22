// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PacketData {
	static const int MaxPacketSize = 10000;

	static List<List<PacketPiece>> words(PacketDocument document, double bitsPerRow) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<List<PacketPiece>> packet = <List<PacketPiece>>[];
		double lastBit = -1.0;
		List<PacketPiece> word = <PacketPiece>[];
		double row = 1.0;
		List<PacketBlock> t13252_l = document.blocks;
		int t13253_n = t13252_l.length;
		for (int t13254_i = 0; t13254_i < t13253_n; t13254_i++) {
			PacketBlock block = t13252_l[t13254_i];
			{
				double start = block.start ?? (lastBit + 1.0);
				double end = block.end ?? ((start + (block.bits ?? 1.0)) - 1.0);
				double bits = block.bits ?? ((end - start) + 1.0);
				lastBit = end;
				PacketPiece piece = PacketPiece.ofDoubleDoubleDoubleString(start, end, bits, block.label);
				while (((word.length.toDouble()) <= (bitsPerRow + 1.0)) && (packet.length < 10000)) {
					(PacketPiece, PacketPiece?) t13255_t = PacketData.nextFittingBlock(piece, row, bitsPerRow);
					PacketPiece fitting = t13255_t.$1;
					PacketPiece? next = t13255_t.$2;
					word.add(fitting);
					if ((fitting.end + 1.0) == (row * bitsPerRow)) {
						PacketData.pushWord(packet, word);
						word = <PacketPiece>[];
						row++;
					}
					if (next == null) {
						break;
					}
					piece = next!;
				}
			}
		}
		PacketData.pushWord(packet, word);
		return packet;
	}

	static void pushWord(List<List<PacketPiece>> packet, List<PacketPiece> word) {
		if (word.length > 0) {
			packet.add(word);
		}
	}

	static (PacketPiece, PacketPiece?) nextFittingBlock(PacketPiece block, double row, double bitsPerRow) {
		if (block.start > block.end) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Block start ${JsNumber.toString_(block.start)} is greater than block end ${JsNumber.toString_(block.end)}.", 0, 0));
		}
		if ((block.end + 1.0) <= (row * bitsPerRow)) {
			return (block, null);
		}
		double rowEnd = (row * bitsPerRow) - 1.0;
		double rowStart = row * bitsPerRow;
		return (PacketPiece.ofDoubleDoubleDoubleString(block.start, rowEnd, rowEnd - block.start, block.label), PacketPiece.ofDoubleDoubleDoubleString(rowStart, block.end, block.end - rowStart, block.label));
	}
}
