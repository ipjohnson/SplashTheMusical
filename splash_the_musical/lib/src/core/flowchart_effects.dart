// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartEffects {
	static const String ShadowClass = "stm-shadow";
	static const String GlowClass = "stm-glow";
	static const String ShadowsClass = "stm-shadows";

	static void writeSheenGradient(SvgWriter svg, String svgId, LookSheen sheen) {
		svg.startElementString("linearGradient");
		svg.writeAttributeStringString("id", "${svgId}-stm-sheen");
		svg.writeAttributeStringString("gradientUnits", "objectBoundingBox");
		svg.writeAttributeStringString("x1", "0%");
		svg.writeAttributeStringString("y1", "0%");
		svg.writeAttributeStringString("x2", "0%");
		svg.writeAttributeStringString("y2", "100%");
		List<(String, String, double)?> t9601_l = <(String, String, double)?>[("0%", sheen.color, sheen.topOpacity), ("100%", sheen.bottomColor ?? sheen.color, sheen.bottomOpacity)];
		int t9602_n = t9601_l.length;
		for (int t9603_i = 0; t9603_i < t9602_n; t9603_i++) {
			(String, String, double) t9604_e = t9601_l[t9603_i]!;
			String offset = t9604_e.$1;
			String color = t9604_e.$2;
			double opacity = t9604_e.$3;
			{
				svg.startElementString("stop");
				svg.writeAttributeStringString("offset", offset!);
				svg.writeAttributeStringString("stop-color", color!);
				svg.writeAttributeStringDouble("stop-opacity", opacity);
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static void writeShadows(SvgWriter svg, FlowchartDrawing drawing, FlowchartStyle style, LookShadow shadow, AnimationStylesheet? animation) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-shadows");
		List<FlowchartNodeDrawing> t9605_l = drawing.nodes;
		int t9606_n = t9605_l.length;
		for (int t9607_i = 0; t9607_i < t9606_n; t9607_i++) {
			FlowchartNodeDrawing node = t9605_l[t9607_i];
			{
				if (((node.subgraph != null) || node.isDummy) || (node.geometry == null)) {
					continue;
				}
				svg.beginLayer(node.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(node.id, 0));
				FlowchartEffects.writeShadow(svg, node, style, shadow, true, animated);
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
			}
		}
		svg.endElement();
	}

	static void writeShadow(SvgWriter svg, FlowchartNodeDrawing node, FlowchartStyle style, LookShadow shadow, bool apart, bool centred) {
		ShapeGeometry? geometry = null;
		if ((geometry = node.geometry) == null) {
			return;
		}
		List<ShapeElement> outlines = FlowchartEffects.outlines(geometry!);
		if (outlines.length == 0) {
			return;
		}
		bool glow = (shadow.activeColor != null) && FlowchartEffects.hasClass(node.classes, "active");
		if (centred && (!geometry!.bounds.isEmpty)) {
			(double, double) t9609_t = glow ? (0.0, 0.0) : (shadow.offsetX.abs(), shadow.offsetY.abs());
			double dx = t9609_t.$1;
			double dy = t9609_t.$2;
			svg.startElementSvgName(SvgName.Rect);
			svg.writeAttributeSvgNameDouble(SvgName.X, (node.x + geometry!.bounds.minX) - dx);
			svg.writeAttributeSvgNameDouble(SvgName.Y, (node.y + geometry!.bounds.minY) - dy);
			svg.writeAttributeSvgNameDouble(SvgName.Width, geometry!.bounds.width + (2.0 * dx));
			svg.writeAttributeSvgNameDouble(SvgName.Height, geometry!.bounds.height + (2.0 * dy));
			svg.writeAttributeSvgNameString(SvgName.Fill, "none");
			svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
			svg.endElement();
		}
		if (glow) {
			FlowchartEffects.writeLayers(svg, "stm-glow", outlines, style.cornerRadius, node.x, node.y, shadow.activeBlur, shadow.activeColor!, shadow.activeOpacity, apart);
		} else {
			FlowchartEffects.writeLayers(svg, "stm-shadow", outlines, style.cornerRadius, node.x + shadow.offsetX, node.y + shadow.offsetY, shadow.blur, shadow.color, shadow.opacity, apart);
		}
	}

	static bool shadowOverlapsANode(FlowchartDrawing drawing, LookShadow shadow) {
		List<FlowchartNodeDrawing> nodes = drawing.nodes;
		List<ShapeBounds?>? earlier = null;
		for (int k = 0; k < nodes.length; k++) {
			ShapeBounds? t9610_p;
			if (!(((t9610_p = FlowchartEffects.cast(nodes[k], shadow)) != null) && (t9610_p!.isEmpty == false))) {
				continue;
			}
			if (earlier == null) {
				earlier = List<ShapeBounds?>.filled(nodes.length, null);
				for (int i = 0; i < nodes.length; i++) {
					earlier![i] = FlowchartEffects.extent(nodes[i], shadow);
				}
			}
			for (int j = 0; j < k; j++) {
				if (FlowchartEffects.overlap(t9610_p!, earlier![j]!)) {
					return true;
				}
			}
		}
		return false;
	}

	static ShapeBounds? cast(FlowchartNodeDrawing node, LookShadow shadow) {
		ShapeGeometry? geometry = null;
		if ((((!(((node != null) && (node.subgraph == null)) && (node.isDummy == false))) || ((geometry = node.geometry) == null)) || geometry!.bounds.isEmpty) || (FlowchartEffects.outlines(geometry!).length == 0)) {
			return null;
		}
		bool glow = (shadow.activeColor != null) && FlowchartEffects.hasClass(node.classes, "active");
		double reach = glow ? shadow.activeBlur : shadow.blur;
		double dx = node.x + (glow ? 0.0 : shadow.offsetX);
		double dy = node.y + (glow ? 0.0 : shadow.offsetY);
		return ShapeBounds.ofDoubleDoubleDoubleDouble((geometry!.bounds.minX + dx) - reach, (geometry!.bounds.minY + dy) - reach, (geometry!.bounds.maxX + dx) + reach, (geometry!.bounds.maxY + dy) + reach);
	}

	static ShapeBounds extent(FlowchartNodeDrawing node, LookShadow shadow) {
		ShapePoint origin = ShapePoint.ofDoubleDouble(node.x, node.y);
		FlowchartDrawing? subgraph = null;
		if ((subgraph = node.subgraph) != null) {
			return FlowchartEffects.drawn(subgraph!, shadow).offset(origin);
		}
		ShapeGeometry? geometry = null;
		if (node.isDummy || ((geometry = node.geometry) == null)) {
			return ShapeBounds.none;
		}
		ShapeBounds box = FlowchartEffects.grow(geometry!.bounds, 4.0, 4.0);
		ShapeBounds? t9617_p;
		if ((t9617_p = geometry!.picture) != null) {
			box = box.union(t9617_p!);
		}
		List<FlowLabelGroup>? groups = null;
		if ((groups = node.labelGroups) != null) {
			List<FlowLabelGroup> t9619_l = groups!;
			int t9620_n = t9619_l.length;
			for (int t9621_i = 0; t9621_i < t9620_n; t9621_i++) {
				FlowLabelGroup group = t9619_l[t9621_i];
				{
					List<(FlowchartLabelBox, double)> t9622_l = group.labels;
					int t9623_n = t9622_l.length;
					for (int t9624_i = 0; t9624_i < t9623_n; t9624_i++) {
						(FlowchartLabelBox, double) t9625_e = t9622_l[t9624_i];
						FlowchartLabelBox label = t9625_e.$1;
						double y = t9625_e.$2;
						{
							box = box.union(FlowchartEffects.text(label!, group.x, group.y + y));
						}
					}
				}
			}
		} else {
			List<(FlowchartLabelBox, double, double)>? labels = null;
			if ((labels = node.labels) != null) {
				List<(FlowchartLabelBox, double, double)> t9627_l = labels!;
				int t9628_n = t9627_l.length;
				for (int t9629_i = 0; t9629_i < t9628_n; t9629_i++) {
					(FlowchartLabelBox, double, double) t9630_e = t9627_l[t9629_i];
					FlowchartLabelBox label = t9630_e.$1;
					double x = t9630_e.$2;
					double y = t9630_e.$3;
					{
						box = box.union(FlowchartEffects.text(label!, x, y));
					}
				}
			} else {
				FlowchartLabelBox? single = null;
				if ((single = node.label) != null) {
					box = box.union(FlowchartEffects.text(single!, geometry!.labelTranslate.x, geometry!.labelTranslate.y));
				}
			}
		}
		return box.offset(origin);
	}

	static ShapeBounds drawn(FlowchartDrawing drawing, LookShadow shadow) {
		ShapeBounds box = drawing.bounds();
		List<FlowchartClusterDrawing> t9632_l = drawing.clusters;
		int t9633_n = t9632_l.length;
		for (int t9634_i = 0; t9634_i < t9633_n; t9634_i++) {
			FlowchartClusterDrawing cluster = t9632_l[t9634_i];
			{
				box = box.union(FlowchartEffects.grow(ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, cluster.y, cluster.x + cluster.width, cluster.y + cluster.height), 4.0, 4.0));
				box = box.union(FlowchartEffects.text(cluster.label, cluster.labelX, cluster.labelY));
			}
		}
		List<FlowchartEdgeDrawing> t9635_l = drawing.edges;
		int t9636_n = t9635_l.length;
		for (int t9637_i = 0; t9637_i < t9636_n; t9637_i++) {
			FlowchartEdgeDrawing edge = t9635_l[t9637_i];
			{
				if (!edge.pathBounds.isEmpty) {
					box = box.union(FlowchartEffects.grow(edge.pathBounds, 12.0, 12.0));
				}
				FlowchartLabelBox? label = null;
				if ((label = edge.label) != null) {
					box = box.union(FlowchartEffects.text(label!, edge.labelX - (label!.width / 2.0), edge.labelY - (label!.height / 2.0)));
				}
				List<FlowchartTerminalLabel> t9639_l = edge.terminals;
				int t9640_n = t9639_l.length;
				for (int t9641_i = 0; t9641_i < t9640_n; t9641_i++) {
					FlowchartTerminalLabel terminal = t9639_l[t9641_i];
					{
						box = box.union(FlowchartEffects.text(terminal.label, terminal.x - (terminal.label.width / 2.0), terminal.y - (terminal.label.height / 2.0)));
					}
				}
			}
		}
		List<FlowchartNodeDrawing> t9642_l = drawing.nodes;
		int t9643_n = t9642_l.length;
		for (int t9644_i = 0; t9644_i < t9643_n; t9644_i++) {
			FlowchartNodeDrawing node = t9642_l[t9644_i];
			{
				box = box.union(FlowchartEffects.extent(node, shadow));
				ShapeBounds? t9645_p;
				if ((t9645_p = FlowchartEffects.cast(node, shadow)) != null) {
					box = box.union(t9645_p!);
				}
			}
		}
		return box;
	}

	static ShapeBounds text(FlowchartLabelBox label, double x, double y) {
		if (!label.hasText) {
			return ShapeBounds.none;
		}
		double spread = label.width * 1.0;
		double line = label.height / (math.max(1, label.lines.length).toDouble());
		(double, double) t9646_t = label.alignStart ? (0.0, spread) : (spread / 2.0, spread / 2.0);
		double left = t9646_t.$1;
		double right = t9646_t.$2;
		return ShapeBounds.ofDoubleDoubleDoubleDouble(x - left, y - (line / 2.0), (x + label.width) + right, (y + label.height) + (line / 2.0));
	}

	static ShapeBounds grow(ShapeBounds box, double x, double y) {
		return box.isEmpty ? box : (ShapeBounds.ofDoubleDoubleDoubleDouble(box.minX - x, box.minY - y, box.maxX + x, box.maxY + y));
	}

	static bool overlap(ShapeBounds a, ShapeBounds b) {
		return (((!a.isEmpty) && (!b.isEmpty)) && (math.min(a.maxX, b.maxX) > math.max(a.minX, b.minX))) && (math.min(a.maxY, b.maxY) > math.max(a.minY, b.minY));
	}

	static void writeSheen(SvgWriter svg, ShapeGeometry geometry, FlowchartStyle style, String svgId) {
		List<ShapeElement> outlines = FlowchartEffects.outlines(geometry);
		if (outlines.length == 0) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-sheen");
		String fill = "url(#${svgId}-stm-sheen)";
		List<ShapeElement> t9647_l = outlines;
		int t9648_n = t9647_l.length;
		for (int t9649_i = 0; t9649_i < t9648_n; t9649_i++) {
			ShapeElement element = t9647_l[t9649_i];
			{
				FlowchartEffects.writeCopy(svg, element, style.cornerRadius, fill, null, 0.0, 1.0);
			}
		}
		svg.endElement();
	}

	static void writeRectShadow(SvgWriter svg, double x, double y, double width, double height, double radius, LookShadow shadow) {
		ShapeElement rect = ShapeElement();
		rect.kind = 0;
		rect.x = x;
		rect.y = y;
		rect.width = width;
		rect.height = height;
		rect.rx = radius;
		rect.ry = radius;
		FlowchartEffects.writeLayers(svg, "stm-shadow", <ShapeElement>[rect], null, shadow.offsetX, shadow.offsetY, shadow.blur, shadow.color, shadow.opacity, false);
	}

	static void writeRectSheen(SvgWriter svg, double x, double y, double width, double height, double radius, String svgId) {
		ShapeElement rect = ShapeElement();
		rect.kind = 0;
		rect.x = x;
		rect.y = y;
		rect.width = width;
		rect.height = height;
		rect.rx = radius;
		rect.ry = radius;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-sheen");
		FlowchartEffects.writeCopy(svg, rect, null, "url(#${svgId}-stm-sheen)", null, 0.0, 1.0);
		svg.endElement();
	}

	static void writeLayers(SvgWriter svg, String className, List<ShapeElement> outlines, double? cornerRadius, double dx, double dy, double blur, String color, double opacity, bool apart) {
		int layers = (blur <= 0.0) ? 1 : (MathRound.roundDouble(blur / 2.0).toInt()).clamp(3, 6);
		double each = 1.0 - JsMath.pow(1.0 - opacity, 1.0 / (layers.toDouble()));
		svg.beginEffect(apart);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", className);
		svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, SvgTranslate.ofDoubleDoubleString(dx, dy, ", "), 0);
		for (int i = 0; i < layers; i++) {
			double spread = (layers == 1) ? 0.0 : ((blur * ((i + 1).toDouble())) / (layers.toDouble()));
			List<ShapeElement> t9650_l = outlines;
			int t9651_n = t9650_l.length;
			for (int t9652_i = 0; t9652_i < t9651_n; t9652_i++) {
				ShapeElement element = t9650_l[t9652_i];
				{
					FlowchartEffects.writeCopy(svg, element, cornerRadius, color, color, spread * 2.0, each);
				}
			}
		}
		svg.endElement();
		svg.endEffect(apart);
	}

	static void writeCopy(SvgWriter svg, ShapeElement element, double? cornerRadius, String fill, String? stroke, double strokeWidth, double opacity) {
		int t9653_s = element.kind;
		if (t9653_s == 0) {
			svg.startElementSvgName(SvgName.Rect);
			svg.writeAttributeSvgNameDouble(SvgName.X, element.x);
			svg.writeAttributeSvgNameDouble(SvgName.Y, element.y);
			svg.writeAttributeSvgNameDouble(SvgName.Width, element.width);
			svg.writeAttributeSvgNameDouble(SvgName.Height, element.height);
			double radius = (element.rx != 0.0) ? element.rx : (cornerRadius ?? 0.0);
			if (radius != 0.0) {
				svg.writeAttributeStringDouble("rx", radius);
				svg.writeAttributeStringDouble("ry", (element.rx != 0.0) ? element.ry : radius);
			}
		} else if (t9653_s == 1) {
			svg.startElementString("polygon");
			svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(element.points!));
		} else if (t9653_s == 2) {
			svg.startElementSvgName(SvgName.Path);
			svg.writeAttributeSvgNameString(SvgName.D, element.pathData!);
		} else if (t9653_s == 3) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("r", element.rx);
		} else if (t9653_s == 4) {
			svg.startElementString("ellipse");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("rx", element.rx);
			svg.writeAttributeStringDouble("ry", element.ry);
		} else {
			return;
		}
		ShapePoint? t9654_p;
		if ((t9654_p = element.translate) != null) {
			svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, SvgTranslate.ofDoubleDoubleString(t9654_p!.x, t9654_p!.y, ", "), 0);
		}
		svg.writeAttributeSvgNameString(SvgName.Fill, fill);
		if ((stroke != null) && (strokeWidth > 0.0)) {
			svg.writeAttributeSvgNameString(SvgName.Stroke, stroke!);
			svg.writeAttributeStringDouble("stroke-width", strokeWidth);
			svg.writeAttributeStringString("stroke-linejoin", "round");
		} else {
			svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		}
		if (opacity < 1.0) {
			svg.writeAttributeStringDouble("opacity", MathRound.roundDoubleInt(opacity, 4));
		}
		svg.endElement();
	}

	static List<ShapeElement> outlines(ShapeGeometry geometry) {
		void collect(List<ShapeElement> elements, List<ShapeElement> outlines) {
			List<ShapeElement> t9655_l = elements;
			int t9656_n = t9655_l.length;
			for (int t9657_i = 0; t9657_i < t9656_n; t9657_i++) {
				ShapeElement element = t9655_l[t9657_i];
				{
					if (element.kind == 7) {
						if (element.translate == null) {
							collect(element.children ?? (<ShapeElement>[]), outlines);
						}
					} else if (FlowchartEffects.hasClass(element.class_, "label-container") || FlowchartEffects.hasClass(element.class_, "outer-path")) {
						outlines.add(element);
					}
				}
			}
		}
		List<ShapeElement> outlines = <ShapeElement>[];
		collect(geometry.elements, outlines);
		if (outlines.length == 0) {
			List<ShapeElement> t9658_l = geometry.elements;
			int t9659_n = t9658_l.length;
			for (int t9660_i = 0; t9660_i < t9659_n; t9660_i++) {
				ShapeElement element = t9658_l[t9660_i];
				{
					int t9661_p;
					if (((((((t9661_p = element.kind) == 0) || (t9661_p == 1)) || (t9661_p == 2)) || (t9661_p == 3)) || (t9661_p == 4)) && (!FlowchartEffects.isUnfilled(element))) {
						outlines.add(element);
						break;
					}
				}
			}
		}
		return outlines;
	}

	static bool isUnfilled(ShapeElement element) {
		List<(String, String)>? attributes = null;
		if ((attributes = element.attributes) == null) {
			return false;
		}
		List<(String, String)> t9663_l = attributes!;
		int t9664_n = t9663_l.length;
		for (int t9665_i = 0; t9665_i < t9664_n; t9665_i++) {
			(String, String) attribute = t9663_l[t9665_i];
			{
				if ((attribute.$1 == "fill") && (attribute.$2 == "none")) {
					return true;
				}
			}
		}
		return false;
	}

	static bool hasClass(String? classes, String name) {
		Uint16List t9666_a = chars(classes ?? "");
		int t9667_o = 0;
		int t9668_n = (classes ?? "").length;
		int t9669_c = 32;
		int t9670_s = 0;
		int t9671_e = CharSpan.splitEnd(t9666_a, t9667_o, t9668_n, t9670_s, t9669_c);
		for (; t9670_s <= t9668_n; t9670_s = t9671_e + 1, t9671_e = CharSpan.splitEnd(t9666_a, t9667_o, t9668_n, t9670_s, t9669_c)) {
			{
				if (CharSpan.sequenceEqual(chars(classes ?? ""), t9670_s, t9671_e - t9670_s, chars(name), 0, name.length)) {
					return true;
				}
			}
		}
		return false;
	}
}
