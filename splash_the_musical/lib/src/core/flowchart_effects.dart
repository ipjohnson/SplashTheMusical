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
		List<(String, String, double)?> t9735_l = <(String, String, double)?>[("0%", sheen.color, sheen.topOpacity), ("100%", sheen.bottomColor ?? sheen.color, sheen.bottomOpacity)];
		int t9736_n = t9735_l.length;
		for (int t9737_i = 0; t9737_i < t9736_n; t9737_i++) {
			(String, String, double) t9738_e = t9735_l[t9737_i]!;
			String offset = t9738_e.$1;
			String color = t9738_e.$2;
			double opacity = t9738_e.$3;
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
		List<FlowchartNodeDrawing> t9739_l = drawing.nodes;
		int t9740_n = t9739_l.length;
		for (int t9741_i = 0; t9741_i < t9740_n; t9741_i++) {
			FlowchartNodeDrawing node = t9739_l[t9741_i];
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
			(double, double) t9743_t = glow ? (0.0, 0.0) : (shadow.offsetX.abs(), shadow.offsetY.abs());
			double dx = t9743_t.$1;
			double dy = t9743_t.$2;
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
			ShapeBounds? t9744_p;
			if (!(((t9744_p = FlowchartEffects.cast(nodes[k], shadow)) != null) && (t9744_p!.isEmpty == false))) {
				continue;
			}
			if (earlier == null) {
				earlier = List<ShapeBounds?>.filled(nodes.length, null);
				for (int i = 0; i < nodes.length; i++) {
					earlier![i] = FlowchartEffects.extent(nodes[i], shadow);
				}
			}
			for (int j = 0; j < k; j++) {
				if (FlowchartEffects.overlap(t9744_p!, earlier![j]!)) {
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
		ShapeBounds? t9751_p;
		if ((t9751_p = geometry!.picture) != null) {
			box = box.union(t9751_p!);
		}
		List<FlowLabelGroup>? groups = null;
		if ((groups = node.labelGroups) != null) {
			List<FlowLabelGroup> t9753_l = groups!;
			int t9754_n = t9753_l.length;
			for (int t9755_i = 0; t9755_i < t9754_n; t9755_i++) {
				FlowLabelGroup group = t9753_l[t9755_i];
				{
					List<(FlowchartLabelBox, double)> t9756_l = group.labels;
					int t9757_n = t9756_l.length;
					for (int t9758_i = 0; t9758_i < t9757_n; t9758_i++) {
						(FlowchartLabelBox, double) t9759_e = t9756_l[t9758_i];
						FlowchartLabelBox label = t9759_e.$1;
						double y = t9759_e.$2;
						{
							box = box.union(FlowchartEffects.text(label!, group.x, group.y + y));
						}
					}
				}
			}
		} else {
			List<(FlowchartLabelBox, double, double)>? labels = null;
			if ((labels = node.labels) != null) {
				List<(FlowchartLabelBox, double, double)> t9761_l = labels!;
				int t9762_n = t9761_l.length;
				for (int t9763_i = 0; t9763_i < t9762_n; t9763_i++) {
					(FlowchartLabelBox, double, double) t9764_e = t9761_l[t9763_i];
					FlowchartLabelBox label = t9764_e.$1;
					double x = t9764_e.$2;
					double y = t9764_e.$3;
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
		List<FlowchartClusterDrawing> t9766_l = drawing.clusters;
		int t9767_n = t9766_l.length;
		for (int t9768_i = 0; t9768_i < t9767_n; t9768_i++) {
			FlowchartClusterDrawing cluster = t9766_l[t9768_i];
			{
				box = box.union(FlowchartEffects.grow(ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, cluster.y, cluster.x + cluster.width, cluster.y + cluster.height), 4.0, 4.0));
				box = box.union(FlowchartEffects.text(cluster.label, cluster.labelX, cluster.labelY));
			}
		}
		List<FlowchartEdgeDrawing> t9769_l = drawing.edges;
		int t9770_n = t9769_l.length;
		for (int t9771_i = 0; t9771_i < t9770_n; t9771_i++) {
			FlowchartEdgeDrawing edge = t9769_l[t9771_i];
			{
				if (!edge.pathBounds.isEmpty) {
					box = box.union(FlowchartEffects.grow(edge.pathBounds, 12.0, 12.0));
				}
				FlowchartLabelBox? label = null;
				if ((label = edge.label) != null) {
					box = box.union(FlowchartEffects.text(label!, edge.labelX - (label!.width / 2.0), edge.labelY - (label!.height / 2.0)));
				}
				List<FlowchartTerminalLabel> t9773_l = edge.terminals;
				int t9774_n = t9773_l.length;
				for (int t9775_i = 0; t9775_i < t9774_n; t9775_i++) {
					FlowchartTerminalLabel terminal = t9773_l[t9775_i];
					{
						box = box.union(FlowchartEffects.text(terminal.label, terminal.x - (terminal.label.width / 2.0), terminal.y - (terminal.label.height / 2.0)));
					}
				}
			}
		}
		List<FlowchartNodeDrawing> t9776_l = drawing.nodes;
		int t9777_n = t9776_l.length;
		for (int t9778_i = 0; t9778_i < t9777_n; t9778_i++) {
			FlowchartNodeDrawing node = t9776_l[t9778_i];
			{
				box = box.union(FlowchartEffects.extent(node, shadow));
				ShapeBounds? t9779_p;
				if ((t9779_p = FlowchartEffects.cast(node, shadow)) != null) {
					box = box.union(t9779_p!);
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
		(double, double) t9780_t = label.alignStart ? (0.0, spread) : (spread / 2.0, spread / 2.0);
		double left = t9780_t.$1;
		double right = t9780_t.$2;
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
		List<ShapeElement> t9781_l = outlines;
		int t9782_n = t9781_l.length;
		for (int t9783_i = 0; t9783_i < t9782_n; t9783_i++) {
			ShapeElement element = t9781_l[t9783_i];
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
			List<ShapeElement> t9784_l = outlines;
			int t9785_n = t9784_l.length;
			for (int t9786_i = 0; t9786_i < t9785_n; t9786_i++) {
				ShapeElement element = t9784_l[t9786_i];
				{
					FlowchartEffects.writeCopy(svg, element, cornerRadius, color, color, spread * 2.0, each);
				}
			}
		}
		svg.endElement();
		svg.endEffect(apart);
	}

	static void writeCopy(SvgWriter svg, ShapeElement element, double? cornerRadius, String fill, String? stroke, double strokeWidth, double opacity) {
		int t9787_s = element.kind;
		if (t9787_s == 0) {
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
		} else if (t9787_s == 1) {
			svg.startElementString("polygon");
			svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(element.points!));
		} else if (t9787_s == 2) {
			svg.startElementSvgName(SvgName.Path);
			svg.writeAttributeSvgNameString(SvgName.D, element.pathData!);
		} else if (t9787_s == 3) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("r", element.rx);
		} else if (t9787_s == 4) {
			svg.startElementString("ellipse");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("rx", element.rx);
			svg.writeAttributeStringDouble("ry", element.ry);
		} else {
			return;
		}
		ShapePoint? t9788_p;
		if ((t9788_p = element.translate) != null) {
			svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, SvgTranslate.ofDoubleDoubleString(t9788_p!.x, t9788_p!.y, ", "), 0);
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
			List<ShapeElement> t9789_l = elements;
			int t9790_n = t9789_l.length;
			for (int t9791_i = 0; t9791_i < t9790_n; t9791_i++) {
				ShapeElement element = t9789_l[t9791_i];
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
			List<ShapeElement> t9792_l = geometry.elements;
			int t9793_n = t9792_l.length;
			for (int t9794_i = 0; t9794_i < t9793_n; t9794_i++) {
				ShapeElement element = t9792_l[t9794_i];
				{
					int t9795_p;
					if (((((((t9795_p = element.kind) == 0) || (t9795_p == 1)) || (t9795_p == 2)) || (t9795_p == 3)) || (t9795_p == 4)) && (!FlowchartEffects.isUnfilled(element))) {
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
		List<(String, String)> t9797_l = attributes!;
		int t9798_n = t9797_l.length;
		for (int t9799_i = 0; t9799_i < t9798_n; t9799_i++) {
			(String, String) attribute = t9797_l[t9799_i];
			{
				if ((attribute.$1 == "fill") && (attribute.$2 == "none")) {
					return true;
				}
			}
		}
		return false;
	}

	static bool hasClass(String? classes, String name) {
		Uint16List t9800_a = chars(classes ?? "");
		int t9801_o = 0;
		int t9802_n = (classes ?? "").length;
		int t9803_c = 32;
		int t9804_s = 0;
		int t9805_e = CharSpan.splitEnd(t9800_a, t9801_o, t9802_n, t9804_s, t9803_c);
		for (; t9804_s <= t9802_n; t9804_s = t9805_e + 1, t9805_e = CharSpan.splitEnd(t9800_a, t9801_o, t9802_n, t9804_s, t9803_c)) {
			{
				if (CharSpan.sequenceEqual(chars(classes ?? ""), t9804_s, t9805_e - t9804_s, chars(name), 0, name.length)) {
					return true;
				}
			}
		}
		return false;
	}
}
