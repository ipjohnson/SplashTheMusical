// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PacketLayoutStep {

	static PacketLayout run(PacketDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		PacketDiagramConfig packet = config.packet;
		double rowHeight = packet.rowHeight ?? 32.0;
		double paddingX = packet.paddingX ?? 5.0;
		bool showBits = packet.showBits ?? true;
		double paddingY = (packet.paddingY ?? 5.0) + ((showBits ? 10 : 0).toDouble());
		double bitWidth = packet.bitWidth ?? 32.0;
		double bitsPerRow = packet.bitsPerRow ?? 32.0;
		bool descending = packet.bitOrder == "descending";
		List<List<PacketPiece>> words = PacketData.words(document, bitsPerRow);
		String title = PacketLayoutStep.title(document);
		double totalRowHeight = rowHeight + paddingY;
		double svgHeight = (totalRowHeight * ((words.length + 1).toDouble())) - ((title.length > 0) ? 0.0 : rowHeight);
		double svgWidth = (bitWidth * bitsPerRow) + 2.0;
		List<List<PacketBlockDrawing>> drawn = <List<PacketBlockDrawing>>[];
		for (int rowNumber = 0; rowNumber < words.length; rowNumber++) {
			context.checkpoint.check(0, 0);
			List<PacketPiece> word = words[rowNumber];
			double wordY = ((rowNumber.toDouble()) * (rowHeight + paddingY)) + paddingY;
			List<PacketBlockDrawing> blocks = <PacketBlockDrawing>[];
			List<PacketPiece> t13256_l = word;
			int t13257_n = t13256_l.length;
			for (int t13258_i = 0; t13258_i < t13257_n; t13258_i++) {
				PacketPiece block = t13256_l[t13258_i];
				{
					double bits = (block.end - block.start) + 1.0;
					double firstColumn = block.start.remainder(bitsPerRow);
					double column = descending ? ((bitsPerRow - firstColumn) - bits) : firstColumn;
					double blockX = (column * bitWidth) + 1.0;
					double width = (bits * bitWidth) - paddingX;
					PacketText label = PacketText.ofStringDoubleDoubleStringBool(PacketLayoutStep.shown(block.label), blockX + (width / 2.0), wordY + (rowHeight / 2.0), "middle", true);
					PacketText? leading = null;
					PacketText? trailing = null;
					if (showBits) {
						(double, double) t13259_t = descending ? (block.end, block.start) : (block.start, block.end);
						double leadingBit = t13259_t.$1;
						double trailingBit = t13259_t.$2;
						bool isSingleBlock = bits == 1.0;
						double bitNumberY = wordY - 2.0;
						leading = PacketText.ofStringDoubleDoubleStringBool(JsNumber.toString_(leadingBit), blockX + (isSingleBlock ? (width / 2.0) : 0.0), bitNumberY, isSingleBlock ? "middle" : "start", false);
						if (!isSingleBlock) {
							trailing = PacketText.ofStringDoubleDoubleStringBool(JsNumber.toString_(trailingBit), blockX + width, bitNumberY, "end", false);
						}
					}
					blocks.add(PacketBlockDrawing(block.start, block.end, blockX, wordY, width, rowHeight, label, leading, trailing));
				}
			}
			drawn.add(blocks);
		}
		bool? t13260_p;
		PacketLayout t13261_new = PacketLayout(svgWidth, (((t13260_p = packet.useMaxWidth) != null) && (t13260_p! == false)) ? svgHeight : null, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, svgWidth, svgHeight));
		t13261_new.words = drawn;
		t13261_new.title = PacketText.ofStringDoubleDoubleStringBool(title, svgWidth / 2.0, svgHeight - (totalRowHeight / 2.0), "middle", true);
		t13261_new.cornerRadius = context.look.cornerRadius;
		t13261_new.labelFontSize = PacketStyles.fontSize(config, "labelFontSize", 12.0);
		t13261_new.byteFontSize = PacketStyles.fontSize(config, "byteFontSize", 10.0);
		t13261_new.titleFontSize = PacketStyles.fontSize(config, "titleFontSize", 14.0);
		return t13261_new;
	}

	static String title(PacketDocument document) {
		String? title = (!((document.diagramTitle ?? "").isEmpty)) ? document.diagramTitle! : document.title;
		return ((title ?? "").isEmpty) ? "" : PacketLayoutStep.shown(FlowchartLabels.sanitizedString(title!));
	}

	static String shown(String text) {
		return (text.length == 0) ? text : EntityCodes.decodeCharSpan(chars(text), 0, text.length);
	}
}
