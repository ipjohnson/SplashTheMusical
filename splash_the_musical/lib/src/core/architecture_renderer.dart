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
		List<ArchitectureEdgeDrawing> t7010_l = layout.edges;
		int t7011_n = t7010_l.length;
		for (int t7012_i = 0; t7012_i < t7011_n; t7012_i++) {
			ArchitectureEdgeDrawing edge = t7010_l[t7012_i];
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
			List<ArchitectureServiceDrawing> t7013_l = layout.services;
			int t7014_n = t7013_l.length;
			for (int t7015_i = 0; t7015_i < t7014_n; t7015_i++) {
				ArchitectureServiceDrawing service = t7013_l[t7015_i];
				{
					ShapeBounds icon = ArchitectureAnimation.icon(service);
					states!.writeBehind(svg, service.id, (icon.minX + icon.maxX) / 2.0, (icon.minY + icon.maxY) / 2.0, icon.width, icon.height);
				}
			}
			svg.endElement();
		}
		List<ArchitectureServiceDrawing> t7016_l = layout.services;
		int t7017_n = t7016_l.length;
		for (int t7018_i = 0; t7018_i < t7017_n; t7018_i++) {
			ArchitectureServiceDrawing service = t7016_l[t7018_i];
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
		List<ArchitectureJunctionDrawing> t7019_l = layout.junctions;
		int t7020_n = t7019_l.length;
		for (int t7021_i = 0; t7021_i < t7020_n; t7021_i++) {
			ArchitectureJunctionDrawing junction = t7019_l[t7021_i];
			{
				svg.beginLayer(junction.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(junction.id, 0));
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "architecture-junction");
				SvgValueHandler t7022_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
				t7022_h.appendLiteral("translate(");
				t7022_h.appendFormattedDouble(junction.x);
				t7022_h.appendLiteral(",");
				t7022_h.appendFormattedDouble(junction.y);
				t7022_h.appendLiteral(")");
				svg.writeAttributeStringSvgValueHandler("transform", t7022_h);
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
		List<ArchitectureGroupDrawing> t7023_l = layout.groups;
		int t7024_n = t7023_l.length;
		for (int t7025_i = 0; t7025_i < t7024_n; t7025_i++) {
			ArchitectureGroupDrawing group = t7023_l[t7025_i];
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
			List<ArchitectureEdgeDrawing> t7026_l = layout.edges;
			int t7027_n = t7026_l.length;
			for (int t7028_i = 0; t7028_i < t7027_n; t7028_i++) {
				ArchitectureEdgeDrawing edge = t7026_l[t7028_i];
				{
					messages!.writeTokens(svg, ArchitectureAnimation.edgeId(edge.source, edge.target));
				}
			}
			svg.endElement();
		}
	}

	static bool anyService(ArchitectureLayout layout, bool Function(String) test) {
		List<ArchitectureServiceDrawing> t7029_l = layout.services;
		int t7030_n = t7029_l.length;
		for (int t7031_i = 0; t7031_i < t7030_n; t7031_i++) {
			ArchitectureServiceDrawing service = t7029_l[t7031_i];
			{
				if (test(service.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyJunction(ArchitectureLayout layout, bool Function(String) test) {
		List<ArchitectureJunctionDrawing> t7032_l = layout.junctions;
		int t7033_n = t7032_l.length;
		for (int t7034_i = 0; t7034_i < t7033_n; t7034_i++) {
			ArchitectureJunctionDrawing junction = t7032_l[t7034_i];
			{
				if (test(junction.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyEdge(ArchitectureLayout layout, bool Function(String) test) {
		List<ArchitectureEdgeDrawing> t7035_l = layout.edges;
		int t7036_n = t7035_l.length;
		for (int t7037_i = 0; t7037_i < t7036_n; t7037_i++) {
			ArchitectureEdgeDrawing edge = t7035_l[t7037_i];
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
		List<ArchitectureServiceDrawing> t7038_l = layout.services;
		int t7039_n = t7038_l.length;
		for (int t7040_i = 0; t7040_i < t7039_n; t7040_i++) {
			ArchitectureServiceDrawing service = t7038_l[t7040_i];
			{
				ShapeBounds icon = ArchitectureAnimation.icon(service);
				states!.writeOn(svg, service.id, (icon.minX + icon.maxX) / 2.0, (icon.minY + icon.maxY) / 2.0, icon.width, icon.height);
			}
		}
		List<ArchitectureJunctionDrawing> t7041_l = layout.junctions;
		int t7042_n = t7041_l.length;
		for (int t7043_i = 0; t7043_i < t7042_n; t7043_i++) {
			ArchitectureJunctionDrawing junction = t7041_l[t7043_i];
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
		SvgValueHandler t7044_h = SvgValueHandler.ofIntIntSvgWriter(10, 6, svg);
		t7044_h.appendLiteral("M ");
		t7044_h.appendFormattedDouble(edge.start.x);
		t7044_h.appendLiteral(",");
		t7044_h.appendFormattedDouble(edge.start.y);
		t7044_h.appendLiteral(" L ");
		t7044_h.appendFormattedDouble(edge.middle.x);
		t7044_h.appendLiteral(",");
		t7044_h.appendFormattedDouble(edge.middle.y);
		t7044_h.appendLiteral(" L");
		t7044_h.appendFormattedDouble(edge.end.x);
		t7044_h.appendLiteral(",");
		t7044_h.appendFormattedDouble(edge.end.y);
		svg.writeAttributeStringSvgValueHandler("d", t7044_h);
		svg.writeAttributeStringString("class", "edge");
		svg.writeAttributeStringString("id", "${idPrefix}L_${edge.source}_${edge.target}_0");
		if (classes != null) {
			svg.writeAttributeStringString("data-edge", "true");
		}
		svg.endElement();
		if (classes != null) {
			animation!.writeTravels(svg, id);
		}
		List<ArchitectureArrow?> t7045_a = <ArchitectureArrow?>[edge.sourceArrow, edge.targetArrow];
		int t7046_o = 0;
		int t7047_n = 2;
		for (int t7048_i = 0; t7048_i < t7047_n; t7048_i++) {
			ArchitectureArrow? arrow = t7045_a[t7046_o + t7048_i];
			{
				if (arrow != null) {
					svg.startElementString("polygon");
					svg.writeAttributeStringString("points", arrow!.points);
					SvgValueHandler t7049_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
					t7049_h.appendLiteral("translate(");
					t7049_h.appendFormattedDouble(arrow!.x);
					t7049_h.appendLiteral(",");
					t7049_h.appendFormattedDouble(arrow!.y);
					t7049_h.appendLiteral(")");
					svg.writeAttributeStringSvgValueHandler("transform", t7049_h);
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
		SvgValueHandler t7051_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
		t7051_h.appendLiteral("translate(");
		t7051_h.appendFormattedDouble(service.x);
		t7051_h.appendLiteral(",");
		t7051_h.appendFormattedDouble(service.y);
		t7051_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t7051_h);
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
			SvgValueHandler t7055_h = SvgValueHandler.ofIntIntSvgWriter(28, 5, svg);
			t7055_h.appendLiteral("M0,");
			t7055_h.appendFormattedDouble(size);
			t7055_h.appendLiteral(" V5 Q0,0 5,0 H");
			t7055_h.appendFormattedDouble(size - 5.0);
			t7055_h.appendLiteral(" Q");
			t7055_h.appendFormattedDouble(size);
			t7055_h.appendLiteral(",0 ");
			t7055_h.appendFormattedDouble(size);
			t7055_h.appendLiteral(",5 V");
			t7055_h.appendFormattedDouble(size);
			t7055_h.appendLiteral(" Z");
			svg.writeAttributeStringSvgValueHandler("d", t7055_h);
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
			SvgValueHandler t7057_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
			t7057_h.appendLiteral("translate(");
			t7057_h.appendFormattedDouble(group.iconX);
			t7057_h.appendLiteral(", ");
			t7057_h.appendFormattedDouble(group.iconY);
			t7057_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t7057_h);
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
		(double, double, double, double, String?) t7059_t = icon.drawing();
		double left = t7059_t.$1;
		double top = t7059_t.$2;
		double width = t7059_t.$3;
		double height = t7059_t.$4;
		String? transform = t7059_t.$5;
		svg.startElementString("g");
		svg.startElementString("svg");
		svg.writeAttributeStringDouble("width", size);
		svg.writeAttributeStringDouble("height", size);
		SvgValueHandler t7060_h = SvgValueHandler.ofIntIntSvgWriter(3, 4, svg);
		t7060_h.appendFormattedDouble(left);
		t7060_h.appendLiteral(" ");
		t7060_h.appendFormattedDouble(top);
		t7060_h.appendLiteral(" ");
		t7060_h.appendFormattedDouble(width);
		t7060_h.appendLiteral(" ");
		t7060_h.appendFormattedDouble(height);
		svg.writeAttributeStringSvgValueHandler("viewBox", t7060_h);
		if (transform != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("transform", transform!);
		}
		List<IconElement> t7061_l = icon.content;
		int t7062_n = t7061_l.length;
		for (int t7063_i = 0; t7063_i < t7062_n; t7063_i++) {
			IconElement element = t7061_l[t7063_i];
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
			List<LabelRun> t7064_l = lines[i];
			int t7065_n = t7064_l.length;
			for (int t7066_i = 0; t7066_i < t7065_n; t7066_i++) {
				LabelRun word = t7064_l[t7066_i];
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
