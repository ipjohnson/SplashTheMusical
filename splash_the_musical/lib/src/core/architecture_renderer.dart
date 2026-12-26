// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ArchitectureRenderer {

	static void render(ArchitectureLayout layout, SvgWriter svg, DiagramRenderContext context) {
		String idPrefix = "${context.svgId}-";
		AnimationStylesheet? animation = context.animation;
		StateDrawing? states = context.states;
		MessageDrawing? messages = context.messages;
		double edgeWidth = (states == null) ? 0.0 : ArchitectureAnimation.edgeWidth(context.config);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "architecture-edges");
		List<ArchitectureEdgeDrawing> t7062_l = layout.edges;
		int t7063_n = t7062_l.length;
		for (int t7064_i = 0; t7064_i < t7063_n; t7064_i++) {
			ArchitectureEdgeDrawing edge = t7062_l[t7064_i];
			{
				String id = ArchitectureAnimation.edgeId(edge.source, edge.target);
				svg.beginLayer(id);
				ArchitectureRenderer.writeEdge(svg, edge, layout.fontSize, idPrefix, id, animation);
				svg.endLayer();
				if (states != null) {
					states!.writeLink(svg, id, ArchitectureAnimation.pathData(edge), edgeWidth, null);
				}
				if (messages != null) {
					messages!.writeLink(svg, id);
				}
			}
		}
		svg.endElement();
		Int32List icons = Int32List(1);
		icons[0] = 0;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "architecture-services");
		if ((states != null) && ArchitectureRenderer.anyService(layout, states!.drawsBehind)) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-replicas");
			List<ArchitectureServiceDrawing> t7065_l = layout.services;
			int t7066_n = t7065_l.length;
			for (int t7067_i = 0; t7067_i < t7066_n; t7067_i++) {
				ArchitectureServiceDrawing service = t7065_l[t7067_i];
				{
					ShapeBounds icon = ArchitectureAnimation.icon(service);
					states!.writeBehind(svg, service.id, (icon.minX + icon.maxX) / 2.0, (icon.minY + icon.maxY) / 2.0, icon.width, icon.height);
				}
			}
			svg.endElement();
		}
		List<ArchitectureServiceDrawing> t7068_l = layout.services;
		int t7069_n = t7068_l.length;
		for (int t7070_i = 0; t7070_i < t7069_n; t7070_i++) {
			ArchitectureServiceDrawing service = t7068_l[t7070_i];
			{
				svg.beginLayer(service.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(service.id, 0));
				ArchitectureRenderer.writeService(svg, service, layout.fontSize, idPrefix, icons);
				if (animated || svg.recordsLayers) {
					ArchitectureRenderer.writeExtent(svg, service.box);
				}
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
			}
		}
		List<ArchitectureJunctionDrawing> t7071_l = layout.junctions;
		int t7072_n = t7071_l.length;
		for (int t7073_i = 0; t7073_i < t7072_n; t7073_i++) {
			ArchitectureJunctionDrawing junction = t7071_l[t7073_i];
			{
				svg.beginLayer(junction.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(junction.id, 0));
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "architecture-junction");
				SvgValueHandler t7074_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
				t7074_h.appendLiteral("translate(");
				t7074_h.appendFormattedDouble(junction.x);
				t7074_h.appendLiteral(",");
				t7074_h.appendFormattedDouble(junction.y);
				t7074_h.appendLiteral(")");
				svg.writeAttributeStringSvgValueHandler("transform", t7074_h);
				svg.startElementString("g");
				svg.startElementString("rect");
				svg.writeAttributeStringString("id", "${idPrefix}node-${junction.id}");
				svg.writeAttributeStringString("fill-opacity", "0");
				svg.writeAttributeStringDouble("width", junction.size);
				svg.writeAttributeStringDouble("height", junction.size);
				svg.endElement();
				svg.endElement();
				svg.endElement();
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "architecture-groups");
		List<ArchitectureGroupDrawing> t7075_l = layout.groups;
		int t7076_n = t7075_l.length;
		for (int t7077_i = 0; t7077_i < t7076_n; t7077_i++) {
			ArchitectureGroupDrawing group = t7075_l[t7077_i];
			{
				svg.beginLayer(group.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(group.id, 0));
				if (animated) {
					svg.startElementString("g");
				}
				ArchitectureRenderer.writeGroup(svg, group, layout.fontSize, idPrefix, context.look.cornerRadius, icons);
				if (animated) {
					svg.endElement();
				}
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
			}
		}
		svg.endElement();
		ArchitectureRenderer.writeStates(svg, layout, states);
		if ((messages != null) && ArchitectureRenderer.anyEdge(layout, messages!.drawsTokens)) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
			List<ArchitectureEdgeDrawing> t7078_l = layout.edges;
			int t7079_n = t7078_l.length;
			for (int t7080_i = 0; t7080_i < t7079_n; t7080_i++) {
				ArchitectureEdgeDrawing edge = t7078_l[t7080_i];
				{
					messages!.writeTokens(svg, ArchitectureAnimation.edgeId(edge.source, edge.target));
				}
			}
			svg.endElement();
		}
	}

	static bool anyService(ArchitectureLayout layout, bool Function(String) test) {
		List<ArchitectureServiceDrawing> t7081_l = layout.services;
		int t7082_n = t7081_l.length;
		for (int t7083_i = 0; t7083_i < t7082_n; t7083_i++) {
			ArchitectureServiceDrawing service = t7081_l[t7083_i];
			{
				if (test(service.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyJunction(ArchitectureLayout layout, bool Function(String) test) {
		List<ArchitectureJunctionDrawing> t7084_l = layout.junctions;
		int t7085_n = t7084_l.length;
		for (int t7086_i = 0; t7086_i < t7085_n; t7086_i++) {
			ArchitectureJunctionDrawing junction = t7084_l[t7086_i];
			{
				if (test(junction.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyEdge(ArchitectureLayout layout, bool Function(String) test) {
		List<ArchitectureEdgeDrawing> t7087_l = layout.edges;
		int t7088_n = t7087_l.length;
		for (int t7089_i = 0; t7089_i < t7088_n; t7089_i++) {
			ArchitectureEdgeDrawing edge = t7087_l[t7089_i];
			{
				if (test(ArchitectureAnimation.edgeId(edge.source, edge.target))) {
					return true;
				}
			}
		}
		return false;
	}

	static void writeExtent(SvgWriter svg, ArchitectureBox box) {
		double Room = 4.0;
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, box.x - 4.0);
		svg.writeAttributeSvgNameDouble(SvgName.Y, box.y - 4.0);
		svg.writeAttributeSvgNameDouble(SvgName.Width, box.width + 8.0);
		svg.writeAttributeSvgNameDouble(SvgName.Height, box.height + 8.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		svg.endElement();
	}

	static void writeStates(SvgWriter svg, ArchitectureLayout layout, StateDrawing? states) {
		if ((states == null) || (!(ArchitectureRenderer.anyService(layout, states!.drawsString) || ArchitectureRenderer.anyJunction(layout, states!.drawsString)))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		List<ArchitectureServiceDrawing> t7090_l = layout.services;
		int t7091_n = t7090_l.length;
		for (int t7092_i = 0; t7092_i < t7091_n; t7092_i++) {
			ArchitectureServiceDrawing service = t7090_l[t7092_i];
			{
				ShapeBounds icon = ArchitectureAnimation.icon(service);
				states!.writeOn(svg, service.id, (icon.minX + icon.maxX) / 2.0, (icon.minY + icon.maxY) / 2.0, icon.width, icon.height);
			}
		}
		List<ArchitectureJunctionDrawing> t7093_l = layout.junctions;
		int t7094_n = t7093_l.length;
		for (int t7095_i = 0; t7095_i < t7094_n; t7095_i++) {
			ArchitectureJunctionDrawing junction = t7093_l[t7095_i];
			{
				states!.writeOn(svg, junction.id, junction.x + (junction.size / 2.0), junction.y + (junction.size / 2.0), junction.size, junction.size);
			}
		}
		svg.endElement();
	}

	static void writeEdge(SvgWriter svg, ArchitectureEdgeDrawing edge, double fontSize, String idPrefix, String id, AnimationStylesheet? animation) {
		String? classes = (animation == null) ? null : animation!.classOf(id, 0);
		svg.startElementString("g");
		if (classes != null) {
			svg.writeAttributeStringString("class", classes!);
		}
		svg.startElementString("path");
		SvgValueHandler t7096_h = SvgValueHandler.ofIntIntSvgWriter(10, 6, svg);
		t7096_h.appendLiteral("M ");
		t7096_h.appendFormattedDouble(edge.start.x);
		t7096_h.appendLiteral(",");
		t7096_h.appendFormattedDouble(edge.start.y);
		t7096_h.appendLiteral(" L ");
		t7096_h.appendFormattedDouble(edge.middle.x);
		t7096_h.appendLiteral(",");
		t7096_h.appendFormattedDouble(edge.middle.y);
		t7096_h.appendLiteral(" L");
		t7096_h.appendFormattedDouble(edge.end.x);
		t7096_h.appendLiteral(",");
		t7096_h.appendFormattedDouble(edge.end.y);
		svg.writeAttributeStringSvgValueHandler("d", t7096_h);
		svg.writeAttributeStringString("class", "edge");
		svg.writeAttributeStringString("id", "${idPrefix}L_${edge.source}_${edge.target}_0");
		if (classes != null) {
			svg.writeAttributeStringString("data-edge", "true");
		}
		svg.endElement();
		if (classes != null) {
			animation!.writeTravels(svg, id);
		}
		List<ArchitectureArrow?> t7097_a = <ArchitectureArrow?>[edge.sourceArrow, edge.targetArrow];
		int t7098_o = 0;
		int t7099_n = 2;
		for (int t7100_i = 0; t7100_i < t7099_n; t7100_i++) {
			ArchitectureArrow? arrow = t7097_a[t7098_o + t7100_i];
			{
				if (arrow != null) {
					svg.startElementString("polygon");
					svg.writeAttributeStringString("points", arrow!.points);
					SvgValueHandler t7101_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
					t7101_h.appendLiteral("translate(");
					t7101_h.appendFormattedDouble(arrow!.x);
					t7101_h.appendLiteral(",");
					t7101_h.appendFormattedDouble(arrow!.y);
					t7101_h.appendLiteral(")");
					svg.writeAttributeStringSvgValueHandler("transform", t7101_h);
					svg.writeAttributeStringString("class", "arrow");
					svg.endElement();
				}
			}
		}
		ArchitectureLabel? label = null;
		if ((label = edge.label) != null) {
			ArchitectureRenderer.writeLabel(svg, label!, fontSize);
		}
		svg.endElement();
	}

	static void writeService(SvgWriter svg, ArchitectureServiceDrawing service, double fontSize, String idPrefix, Int32List icons) {
		svg.startElementString("g");
		svg.writeAttributeStringString("id", "${idPrefix}service-${service.id}");
		svg.writeAttributeStringString("class", "architecture-service");
		SvgValueHandler t7103_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
		t7103_h.appendLiteral("translate(");
		t7103_h.appendFormattedDouble(service.x);
		t7103_h.appendLiteral(",");
		t7103_h.appendFormattedDouble(service.y);
		t7103_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t7103_h);
		ArchitectureLabel? title = null;
		if ((title = service.title) != null) {
			ArchitectureRenderer.writeLabel(svg, title!, fontSize);
		}
		svg.startElementString("g");
		MermaidIcon? icon = null;
		if ((icon = service.icon) != null) {
			ArchitectureRenderer.writeIcon(svg, icon!, service.iconSize, "${idPrefix}icon${(icons[0]++).toString()}-");
			ArchitectureIconText? text = null;
			if ((text = service.iconText) != null) {
				ArchitectureRenderer.writeIconText(svg, text!);
			}
		} else {
			double size = service.iconSize;
			svg.startElementString("path");
			svg.writeAttributeStringString("class", "node-bkg");
			svg.writeAttributeStringString("id", "${idPrefix}node-${service.id}");
			SvgValueHandler t7107_h = SvgValueHandler.ofIntIntSvgWriter(28, 5, svg);
			t7107_h.appendLiteral("M0,");
			t7107_h.appendFormattedDouble(size);
			t7107_h.appendLiteral(" V5 Q0,0 5,0 H");
			t7107_h.appendFormattedDouble(size - 5.0);
			t7107_h.appendLiteral(" Q");
			t7107_h.appendFormattedDouble(size);
			t7107_h.appendLiteral(",0 ");
			t7107_h.appendFormattedDouble(size);
			t7107_h.appendLiteral(",5 V");
			t7107_h.appendFormattedDouble(size);
			t7107_h.appendLiteral(" Z");
			svg.writeAttributeStringSvgValueHandler("d", t7107_h);
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
	}

	static void writeGroup(SvgWriter svg, ArchitectureGroupDrawing group, double fontSize, String idPrefix, double? cornerRadius, Int32List icons) {
		svg.startElementString("rect");
		svg.writeAttributeStringString("id", "${idPrefix}group-${group.id}");
		svg.writeAttributeStringDouble("x", group.box.x);
		svg.writeAttributeStringDouble("y", group.box.y);
		svg.writeAttributeStringDouble("width", group.box.width);
		svg.writeAttributeStringDouble("height", group.box.height);
		if ((cornerRadius != null) && (cornerRadius! > 0.0)) {
			svg.writeAttributeStringDouble("rx", cornerRadius!);
			svg.writeAttributeStringDouble("ry", cornerRadius!);
		}
		svg.writeAttributeStringString("class", "node-bkg");
		svg.endElement();
		svg.startElementString("g");
		MermaidIcon? icon = null;
		if ((icon = group.icon) != null) {
			svg.startElementString("g");
			SvgValueHandler t7109_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
			t7109_h.appendLiteral("translate(");
			t7109_h.appendFormattedDouble(group.iconX);
			t7109_h.appendLiteral(", ");
			t7109_h.appendFormattedDouble(group.iconY);
			t7109_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t7109_h);
			ArchitectureRenderer.writeIcon(svg, icon!, group.iconSize, "${idPrefix}icon${(icons[0]++).toString()}-");
			svg.endElement();
		}
		ArchitectureLabel? title = null;
		if ((title = group.title) != null) {
			ArchitectureRenderer.writeLabel(svg, title!, fontSize);
		}
		svg.endElement();
	}

	static void writeIcon(SvgWriter svg, MermaidIcon icon, double size, String idPrefix) {
		(double, double, double, double, String?) t7111_t = icon.drawing();
		double left = t7111_t.$1;
		double top = t7111_t.$2;
		double width = t7111_t.$3;
		double height = t7111_t.$4;
		String? transform = t7111_t.$5;
		svg.startElementString("g");
		svg.startElementString("svg");
		svg.writeAttributeStringDouble("width", size);
		svg.writeAttributeStringDouble("height", size);
		SvgValueHandler t7112_h = SvgValueHandler.ofIntIntSvgWriter(3, 4, svg);
		t7112_h.appendFormattedDouble(left);
		t7112_h.appendLiteral(" ");
		t7112_h.appendFormattedDouble(top);
		t7112_h.appendLiteral(" ");
		t7112_h.appendFormattedDouble(width);
		t7112_h.appendLiteral(" ");
		t7112_h.appendFormattedDouble(height);
		svg.writeAttributeStringSvgValueHandler("viewBox", t7112_h);
		if (transform != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("transform", transform!);
		}
		List<IconElement> t7113_l = icon.content;
		int t7114_n = t7113_l.length;
		for (int t7115_i = 0; t7115_i < t7114_n; t7115_i++) {
			IconElement element = t7113_l[t7115_i];
			{
				FlowchartPictures.writeContent(svg, element, idPrefix);
			}
		}
		if (transform != null) {
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
	}

	static void writeIconText(SvgWriter svg, ArchitectureIconText text) {
		if (text.lines.length == 0) {
			return;
		}
		svg.startElementString("g");
		svg.startElementString("text");
		svg.writeAttributeStringString("class", "node-icon-text");
		svg.writeAttributeStringString("text-anchor", "middle");
		for (int i = 0; i < text.lines.length; i++) {
			svg.startElementString("tspan");
			svg.writeAttributeStringDouble("x", text.centerX);
			svg.writeAttributeStringDouble("y", text.firstBaseline + ((i.toDouble()) * text.lineHeight));
			svg.writeText(chars(text.lines[i]), 0, text.lines[i].length);
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
	}

	static void writeLabel(SvgWriter svg, ArchitectureLabel label, double fontSize) {
		svg.startElementString("g");
		svg.writeAttributeStringString("alignment-baseline", "middle");
		svg.writeAttributeStringString("dominant-baseline", label.baseline);
		svg.writeAttributeStringString("text-anchor", label.anchor);
		svg.writeAttributeStringString("transform", label.transform);
		svg.startElementString("g");
		svg.startElementString("text");
		List<List<LabelRun>> lines = label.text.lines;
		for (int i = 0; i < lines.length; i++) {
			if (lines[i].length == 0) {
				continue;
			}
			svg.startElementString("tspan");
			svg.writeAttributeStringString("class", "text-outer-tspan row");
			svg.writeAttributeStringDouble("x", 0.0);
			svg.writeAttributeStringDouble("y", (((i.toDouble()) * 1.1) - 0.1) * fontSize);
			svg.writeAttributeStringDouble("dy", 1.1 * fontSize);
			List<LabelRun> t7116_l = lines[i];
			int t7117_n = t7116_l.length;
			for (int t7118_i = 0; t7118_i < t7117_n; t7118_i++) {
				LabelRun word = t7116_l[t7118_i];
				{
					svg.startElementString("tspan");
					svg.writeAttributeStringString("class", "text-inner-tspan");
					svg.writeText(chars(word.text), 0, word.text.length);
					svg.endElement();
				}
			}
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
		svg.endElement();
	}
}
