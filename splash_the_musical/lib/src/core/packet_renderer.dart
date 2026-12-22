// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PacketRenderer {

	static void render(PacketLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		List<(double, double)>? fields = ((svg.recordsLayers || (animation != null)) || (states != null)) ? layout.fields : null;
		List<List<PacketBlockDrawing>> t13308_l = layout.words;
		int t13309_n = t13308_l.length;
		for (int t13310_i = 0; t13310_i < t13309_n; t13310_i++) {
			List<PacketBlockDrawing> word = t13308_l[t13310_i];
			{
				svg.startElementString("g");
				List<PacketBlockDrawing> t13311_l = word;
				int t13312_n = t13311_l.length;
				for (int t13313_i = 0; t13313_i < t13312_n; t13313_i++) {
					PacketBlockDrawing block = t13311_l[t13313_i];
					{
						int index = (fields == null) ? (-1) : PacketAnimation.fieldOf(fields!, block.start);
						String? id = (index < 0) ? null : PacketAnimation.fieldId(index);
						bool animated = false;
						if (id != null) {
							svg.beginLayer(id!);
							animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id!, 0));
						}
						svg.startElementString("rect");
						svg.writeAttributeStringDouble("x", block.x);
						svg.writeAttributeStringDouble("y", block.y);
						svg.writeAttributeStringDouble("width", block.width);
						svg.writeAttributeStringDouble("height", block.height);
						double? t13314_p;
						if ((t13314_p = layout.cornerRadius) != null) {
							svg.writeAttributeStringDouble("rx", t13314_p!);
							svg.writeAttributeStringDouble("ry", t13314_p!);
						}
						svg.writeAttributeStringString("class", "packetBlock");
						svg.endElement();
						PacketRenderer.writeText(svg, block.label, "packetLabel");
						PacketText? t13315_p;
						if ((t13315_p = block.leadingBit) != null) {
							PacketRenderer.writeText(svg, t13315_p!, "packetByte start");
						}
						PacketText? t13316_p;
						if ((t13316_p = block.trailingBit) != null) {
							PacketRenderer.writeText(svg, t13316_p!, "packetByte end");
						}
						if (id != null) {
							if (animated || svg.recordsLayers) {
								PacketRenderer.writeExtent(svg, block, layout.byteFontSize);
							}
							AnimationStylesheet.endGroup(svg, animated);
							svg.endLayer();
						}
					}
				}
				svg.endElement();
			}
		}
		if (states != null) {
			PacketRenderer.writeStates(layout, svg, states!);
		}
		PacketText title = layout.title;
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", title.x);
		svg.writeAttributeStringDouble("y", title.y);
		svg.writeAttributeStringString("dominant-baseline", "middle");
		svg.writeAttributeStringString("text-anchor", "middle");
		svg.writeAttributeStringString("class", "packetTitle");
		svg.writeText(chars(title.text), 0, title.text.length);
		svg.endElement();
	}

	static void writeExtent(SvgWriter svg, PacketBlockDrawing block, double byteFontSize) {
		double Room = 4.0;
		PacketText? t13317_p;
		double top = ((t13317_p = block.leadingBit) != null) ? math.min(block.y, t13317_p!.y - (byteFontSize * 1.25)) : block.y;
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", block.x - 4.0);
		svg.writeAttributeStringDouble("y", top - 4.0);
		svg.writeAttributeStringDouble("width", block.width + 8.0);
		svg.writeAttributeStringDouble("height", ((block.y + block.height) - top) + 8.0);
		svg.writeAttributeStringString("fill", "none");
		svg.writeAttributeStringString("stroke", "none");
		svg.endElement();
	}

	static void writeStates(PacketLayout layout, SvgWriter svg, StateDrawing states) {
		List<(String, PacketBlockDrawing)> first = <(String, PacketBlockDrawing)>[];
		Set<String> seen = <String>{};
		List<(String?, PacketBlockDrawing)> t13318_l = PacketAnimation.pieces(layout);
		int t13319_n = t13318_l.length;
		for (int t13320_i = 0; t13320_i < t13319_n; t13320_i++) {
			(String?, PacketBlockDrawing) t13321_e = t13318_l[t13320_i];
			String? id = t13321_e.$1;
			PacketBlockDrawing block = t13321_e.$2;
			{
				if (((id != null) && seen.add(id!)) && states.drawsString(id!)) {
					first.add((id!, block!));
				}
			}
		}
		if (first.length == 0) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-states");
		List<(String, PacketBlockDrawing)> t13322_l = first;
		int t13323_n = t13322_l.length;
		for (int t13324_i = 0; t13324_i < t13323_n; t13324_i++) {
			(String, PacketBlockDrawing) t13325_e = t13322_l[t13324_i];
			String id = t13325_e.$1;
			PacketBlockDrawing block = t13325_e.$2;
			{
				states.writeOn(svg, id!, block!.x + (block!.width / 2.0), block!.y + (block!.height / 2.0), block!.width, block!.height);
			}
		}
		svg.endElement();
	}

	static void writeText(SvgWriter svg, PacketText text, String className) {
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", text.x);
		svg.writeAttributeStringDouble("y", text.y);
		svg.writeAttributeStringString("class", className);
		svg.writeAttributeStringString("dominant-baseline", text.middle ? "middle" : "auto");
		svg.writeAttributeStringString("text-anchor", text.anchor);
		svg.writeText(chars(text.text), 0, text.text.length);
		svg.endElement();
	}
}
