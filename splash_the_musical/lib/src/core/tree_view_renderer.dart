// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewRenderer {

	static void render(TreeViewLayout layout, SvgWriter svg, String svgId, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		Int32List icons = Int32List(1);
		icons[0] = 0;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "tree-view");
		String? open = null;
		bool animated = false;
		void close() {
			if (open != null) {
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
				open = null;
				animated = false;
			}
		}
		List<TreeViewPart> t16123_l = layout.parts;
		int t16124_n = t16123_l.length;
		for (int t16125_i = 0; t16125_i < t16124_n; t16125_i++) {
			TreeViewPart part_ = t16123_l[t16125_i];
			{
				if (part_.owner != open) {
					close();
					String? owner = null;
					if ((owner = part_.owner) != null) {
						svg.beginLayer(owner!);
						animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(owner!, 0));
					}
					open = part_.owner;
				}
				TreeViewRow? row = null;
				TreeViewLine? line = null;
				TreeViewPart t16127_s = part_;
				if ((row = t16127_s is TreeViewRow ? t16127_s as TreeViewRow : null) != null) {
					TreeViewRenderer.row(row!, svg, svgId, icons);
				} else if ((line = t16127_s is TreeViewLine ? t16127_s as TreeViewLine : null) != null) {
					svg.startElementString("line");
					svg.writeAttributeStringDouble("x1", line!.x1);
					svg.writeAttributeStringDouble("y1", line!.y1);
					svg.writeAttributeStringDouble("x2", line!.x2);
					svg.writeAttributeStringDouble("y2", line!.y2);
					svg.writeAttributeStringDouble("stroke-width", layout.lineThickness);
					svg.writeAttributeStringString("class", "treeView-node-line");
					svg.endElement();
				}
			}
		}
		close();
		svg.endElement();
		List<TreeViewRow> rows = <TreeViewRow>[];
		List<TreeViewPart> t16128_l = layout.parts;
		int t16129_n = t16128_l.length;
		for (int t16130_i = 0; t16130_i < t16129_n; t16130_i++) {
			TreeViewPart part_ = t16128_l[t16130_i];
			{
				TreeViewRow? row = null;
				if (((row = part_ is TreeViewRow ? part_ as TreeViewRow : null) != null) && (row!.owner != null)) {
					rows.add(row!);
				}
			}
		}
		if ((states != null) && rows.any((TreeViewRow r) => states!.drawsString(r.owner!))) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<TreeViewRow> t16132_l = rows;
			int t16133_n = t16132_l.length;
			for (int t16134_i = 0; t16134_i < t16133_n; t16134_i++) {
				TreeViewRow row = t16132_l[t16134_i];
				{
					TreeViewBox box = row.drawn ?? row.box;
					states!.writeOn(svg, row.owner!, box.x + (box.width / 2.0), box.y + (box.height / 2.0), box.width, box.height);
				}
			}
			svg.endElement();
		}
	}

	static void row(TreeViewRow row, SvgWriter svg, String svgId, Int32List icons) {
		svg.startElementString("g");
		TreeViewBox? t16135_p;
		if ((t16135_p = row.highlight) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", t16135_p!.x);
			svg.writeAttributeStringDouble("y", t16135_p!.y);
			svg.writeAttributeStringDouble("width", t16135_p!.width);
			svg.writeAttributeStringDouble("height", t16135_p!.height);
			svg.writeAttributeStringDouble("rx", 3.0);
			svg.writeAttributeStringString("class", "treeView-highlight-bg");
			svg.endElement();
		}
		MermaidIcon? icon = null;
		if ((icon = row.icon) != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "treeView-node-icon");
			svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(row.iconX, row.iconY, ", "));
			TreeViewRenderer.icon(svg, icon!, "${svgId}-icon${(icons[0]++).toString()}-");
			svg.endElement();
		}
		TreeViewRenderer.text(svg, row.name, row.classes, row.labelX, row.centerY);
		String? description = null;
		if ((description = row.description) != null) {
			TreeViewRenderer.text(svg, description!, "treeView-node-description", row.descriptionX, row.centerY);
		}
		svg.endElement();
	}

	static void text(SvgWriter svg, String text, String classes, double x, double y) {
		svg.startElementString("text");
		svg.writeAttributeStringString("dominant-baseline", "middle");
		svg.writeAttributeStringString("class", classes);
		svg.writeAttributeStringDouble("x", x);
		svg.writeAttributeStringDouble("y", y);
		svg.writeText(chars(text), 0, text.length);
		svg.endElement();
	}

	static void icon(SvgWriter svg, MermaidIcon icon, String idPrefix) {
		(double, double, double, double, String?) t16138_t = icon.drawing();
		double left = t16138_t.$1;
		double top = t16138_t.$2;
		double width = t16138_t.$3;
		double height = t16138_t.$4;
		String? transform = t16138_t.$5;
		svg.startElementString("svg");
		svg.writeAttributeStringDouble("width", 14.0);
		svg.writeAttributeStringDouble("height", 14.0);
		SvgValueHandler t16139_h = SvgValueHandler.ofIntIntSvgWriter(3, 4, svg);
		t16139_h.appendFormattedDouble(left);
		t16139_h.appendLiteral(" ");
		t16139_h.appendFormattedDouble(top);
		t16139_h.appendLiteral(" ");
		t16139_h.appendFormattedDouble(width);
		t16139_h.appendLiteral(" ");
		t16139_h.appendFormattedDouble(height);
		svg.writeAttributeStringSvgValueHandler("viewBox", t16139_h);
		if (transform != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("transform", transform!);
		}
		List<IconElement> t16140_l = icon.content;
		int t16141_n = t16140_l.length;
		for (int t16142_i = 0; t16142_i < t16141_n; t16142_i++) {
			IconElement element = t16140_l[t16142_i];
			{
				FlowchartPictures.writeContent(svg, element, idPrefix);
			}
		}
		if (transform != null) {
			svg.endElement();
		}
		svg.endElement();
	}
}
