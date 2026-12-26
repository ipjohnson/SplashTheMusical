// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartRenderer {

	static void renderFlowchartLayoutSvgWriterStringCheckpointFlowchartPicturesMermaidStyles(FlowchartLayout layout, SvgWriter svg, String svgId, Checkpoint checkpoint, FlowchartPictures? pictures, MermaidStyles? styles) {
		FlowchartRenderer.renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(layout.root, layout.title, layout.style, svg, svgId, checkpoint, pictures, styles, null, null, null);
	}

	static void renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(FlowchartDrawing root, FlowchartTitle? title, FlowchartStyle style, SvgWriter svg, String svgId, Checkpoint checkpoint, FlowchartPictures? pictures, MermaidStyles? styles, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		svg.startElementString("g");
		FlowchartRenderer.writeMarkers(svg, svgId, style, FlowchartRenderer.coloredMarkers(root), styles);
		FlowchartRenderer.writeRoot(svg, root, svgId, style, pictures, checkpoint, animation, states, messages);
		svg.endElement();
		FlowchartRenderer.writeLookDefsSvgWriterStringFlowchartStyleMermaidStyles(svg, svgId, style, styles);
		LookSheen? sheen = null;
		if ((sheen = style.sheen) != null) {
			FlowchartEffects.writeSheenGradient(svg, svgId, sheen!);
		}
		if (title != null) {
			svg.startElementString("text");
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringDouble("x", title!.x);
			svg.writeAttributeStringDouble("y", title!.y);
			svg.writeAttributeStringString("class", title!.class_);
			FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.textColor);
			svg.writeText(chars(title!.text), 0, title!.text.length);
			svg.endElement();
		}
	}

	static void writeLookDefsSvgWriterStringFlowchartStyleMermaidStyles(SvgWriter svg, String svgId, FlowchartStyle style, MermaidStyles? styles) {
		if ((styles != null) && svg.writesFragments) {
			svg.writeFragment(styles!.lookDefinitions<FlowchartStyle>(style, (SvgWriter writer, FlowchartStyle style) => FlowchartRenderer.writeLookDefsSvgWriterStringFlowchartStyle(writer, "\u0001", style)), svgId);
		} else {
			FlowchartRenderer.writeLookDefsSvgWriterStringFlowchartStyle(svg, svgId, style);
		}
	}

	static void writeLookDefsSvgWriterStringFlowchartStyle(SvgWriter svg, String svgId, FlowchartStyle style) {
		String? theme = null;
		String flood = (((theme = style.theme) != null) && theme!.contains("dark")) ? "#FFFFFF" : "#000000";
		List<(String, String, int)?> t10852_l = <(String, String, int)?>[("-drop-shadow", "130%", 4), ("-drop-shadow-small", "150%", 2)];
		int t10853_n = t10852_l.length;
		for (int t10854_i = 0; t10854_i < t10853_n; t10854_i++) {
			(String, String, int) t10855_e = t10852_l[t10854_i]!;
			String suffix = t10855_e.$1;
			String size = t10855_e.$2;
			int offset = t10855_e.$3;
			{
				svg.startElementString("defs");
				svg.startElementString("filter");
				svg.writeAttributeStringString("id", "${svgId}${suffix!}");
				svg.writeAttributeStringString("height", size!);
				svg.writeAttributeStringString("width", size!);
				svg.startElementString("feDropShadow");
				svg.writeAttributeStringDouble("dx", offset.toDouble());
				svg.writeAttributeStringDouble("dy", offset.toDouble());
				svg.writeAttributeStringDouble("stdDeviation", 0.0);
				svg.writeAttributeStringString("flood-opacity", "0.06");
				svg.writeAttributeStringString("flood-color", flood);
				svg.endElement();
				svg.endElement();
				svg.endElement();
			}
		}
		(String?, String?)? t10856_p;
		if ((t10856_p = style.gradient) == null) {
			return;
		}
		svg.startElementString("linearGradient");
		svg.writeAttributeStringString("id", "${svgId}-gradient");
		svg.writeAttributeStringString("gradientUnits", "objectBoundingBox");
		svg.writeAttributeStringString("x1", "0%");
		svg.writeAttributeStringString("y1", "0%");
		svg.writeAttributeStringString("x2", "100%");
		svg.writeAttributeStringString("y2", "0%");
		List<(String, String?)?> t10857_l = <(String, String?)?>[("0%", t10856_p!.$1), ("100%", t10856_p!.$2)];
		int t10858_n = t10857_l.length;
		for (int t10859_i = 0; t10859_i < t10858_n; t10859_i++) {
			(String, String?) t10860_e = t10857_l[t10859_i]!;
			String offset = t10860_e.$1;
			String? color = t10860_e.$2;
			{
				svg.startElementString("stop");
				svg.writeAttributeStringString("offset", offset!);
				FlowchartRenderer.paintSvgWriterStringString(svg, "stop-color", color);
				svg.writeAttributeStringDouble("stop-opacity", 1.0);
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static List<ColoredMarker> coloredMarkers(FlowchartDrawing root) {
		void walk(FlowchartDrawing drawing, List<ColoredMarker> markers, List<Set<String>?> seen) {
			List<FlowchartEdgeDrawing> t10861_l = drawing.edges;
			int t10862_n = t10861_l.length;
			for (int t10863_i = 0; t10863_i < t10862_n; t10863_i++) {
				FlowchartEdgeDrawing edge = t10861_l[t10863_i];
				{
					List<ColoredMarker> colored = edge.coloredMarkers;
					for (int i = 0; i < colored.length; i++) {
						if ((seen[0] = seen[0] ?? (<String>{})).add(colored[i].id)) {
							markers.add(colored[i]);
						}
					}
				}
			}
			List<FlowchartNodeDrawing> t10864_l = drawing.nodes;
			int t10865_n = t10864_l.length;
			for (int t10866_i = 0; t10866_i < t10865_n; t10866_i++) {
				FlowchartNodeDrawing node = t10864_l[t10866_i];
				{
					FlowchartDrawing? subgraph = null;
					if ((subgraph = node.subgraph) != null) {
						walk(subgraph!, markers, seen);
					}
				}
			}
		}
		List<ColoredMarker> markers = <ColoredMarker>[];
		List<Set<String>?> seen = List<Set<String>?>.filled(1, null);
		seen[0] = null;
		walk(root, markers, seen);
		return markers;
	}

	static void writeMarkers(SvgWriter svg, String svgId, FlowchartStyle style, List<ColoredMarker> colored, MermaidStyles? styles) {
		if ((styles != null) && svg.writesFragments) {
			svg.writeFragment(styles!.markers<FlowchartStyle>(style, (SvgWriter writer, FlowchartStyle style) => FlowchartRenderer.writeSetMarkers(writer, "\u0001", style)), svgId);
		} else {
			FlowchartRenderer.writeSetMarkers(svg, svgId, style);
		}
		if (colored.length == 0) {
			return;
		}
		Map<String, MarkerDefinition> definitions = <String, MarkerDefinition>{};
		List<MarkerDefinition> t10868_l = FlowchartRenderer.setMarkers(style);
		int t10869_n = t10868_l.length;
		for (int t10870_i = 0; t10870_i < t10869_n; t10870_i++) {
			MarkerDefinition marker = t10868_l[t10870_i];
			{
				definitions[EdgeMarkers.id(svgId, style.diagramType, marker)] = marker;
			}
		}
		List<ColoredMarker> t10871_l = colored;
		int t10872_n = t10871_l.length;
		for (int t10873_i = 0; t10873_i < t10872_n; t10873_i++) {
			ColoredMarker copy = t10871_l[t10873_i];
			{
				List<MarkerDefinition?> marker = List<MarkerDefinition?>.filled(1, null);
				if (dictionaryTryGetValue<String, MarkerDefinition>(definitions, copy.baseId, marker, null)) {
					FlowchartRenderer.writeMarker(svg, marker[0]!, copy.id, style, copy);
				}
			}
		}
	}

	static void writeSetMarkers(SvgWriter svg, String svgId, FlowchartStyle style) {
		List<MarkerDefinition> t10874_l = FlowchartRenderer.setMarkers(style);
		int t10875_n = t10874_l.length;
		for (int t10876_i = 0; t10876_i < t10875_n; t10876_i++) {
			MarkerDefinition marker = t10874_l[t10876_i];
			{
				FlowchartRenderer.writeMarker(svg, marker, EdgeMarkers.id(svgId, style.diagramType, marker), style, null);
			}
		}
	}

	static List<MarkerDefinition> setMarkers(FlowchartStyle style) {
		List<MarkerDefinition> markers = <MarkerDefinition>[];
		List<String> t10877_l = EdgeMarkers.setsFor(style.markers, style.look == "neo");
		int t10878_n = t10877_l.length;
		for (int t10879_i = 0; t10879_i < t10878_n; t10879_i++) {
			String name = t10877_l[t10879_i];
			{
				MarkerSet? set = null;
				if ((set = EdgeMarkers.findSet(name)) != null) {
					List<MarkerDefinition> t10881_l = set!.markers;
					int t10882_n = t10881_l.length;
					for (int t10883_i = 0; t10883_i < t10882_n; t10883_i++) {
						MarkerDefinition marker = t10881_l[t10883_i];
						{
							markers.add(marker);
						}
					}
				}
			}
		}
		return markers;
	}

	static void writeMarker(SvgWriter svg, MarkerDefinition marker, String id, FlowchartStyle style, ColoredMarker? color) {
		if (marker.inDefs) {
			svg.startElementString("defs");
		}
		svg.startElementString("marker");
		svg.writeAttributeStringString("id", id);
		String? cls = null;
		if ((cls = marker.class_) != null) {
			svg.writeAttributeStringString("class", "${cls!} ${style.diagramType}");
		}
		FlowchartRenderer.writeMarkerAttributes(svg, marker.attributes, style, null);
		List<MarkerElement> t10885_l = marker.children;
		int t10886_n = t10885_l.length;
		for (int t10887_i = 0; t10887_i < t10886_n; t10887_i++) {
			MarkerElement child = t10885_l[t10887_i];
			{
				FlowchartRenderer.writeMarkerElement(svg, child, style, color);
			}
		}
		svg.endElement();
		if (marker.inDefs) {
			svg.endElement();
		}
	}

	static void writeMarkerElement(SvgWriter svg, MarkerElement element, FlowchartStyle style, ColoredMarker? color) {
		if (!SvgValues.WriterElements.contains(element.tag)) {
			return;
		}
		svg.startElementString(element.tag);
		String t10888_p;
		FlowchartRenderer.writeMarkerAttributes(svg, element.attributes, style, ((((t10888_p = element.tag) == "path") || (t10888_p == "circle")) || (t10888_p == "line")) ? color : null);
		List<MarkerElement> t10889_l = element.children;
		int t10890_n = t10889_l.length;
		for (int t10891_i = 0; t10891_i < t10890_n; t10891_i++) {
			MarkerElement child = t10889_l[t10891_i];
			{
				FlowchartRenderer.writeMarkerElement(svg, child, style, color);
			}
		}
		svg.endElement();
	}

	static void writeMarkerAttributes(SvgWriter svg, List<MarkerAttribute> attributes, FlowchartStyle style, ColoredMarker? color) {
		bool written(List<MarkerAttribute> attributes, int index, bool styles) {
			String name = attributes[index].name;
			for (int j = 0; j < attributes.length; j++) {
				MarkerAttribute other = attributes[j];
				if ((other.name == name) && (styles ? (other.isStyle && (j < index)) : (other.isStyle || (j < index)))) {
					return true;
				}
			}
			return false;
		}
		bool has(List<MarkerAttribute> attributes, String name, ColoredMarker color) {
			List<MarkerAttribute> t10892_l = attributes;
			int t10893_n = t10892_l.length;
			for (int t10894_i = 0; t10894_i < t10893_n; t10894_i++) {
				MarkerAttribute attribute = t10892_l[t10894_i];
				{
					if ((attribute.name == name) && (attribute.isStyle || (!((attribute.name == "stroke") || (color.fill && (attribute.name == "fill")))))) {
						return true;
					}
				}
			}
			return false;
		}
		List<bool> t10895_a = List<bool>.of([true, false], growable: false);
		int t10896_o = 0;
		int t10897_n = 2;
		for (int t10898_i = 0; t10898_i < t10897_n; t10898_i++) {
			bool styles = t10895_a[t10896_o + t10898_i];
			{
				for (int i = 0; i < attributes.length; i++) {
					MarkerAttribute attribute = attributes[i];
					if (((attribute.isStyle != styles) || written(attributes, i, styles)) || (((!attribute.isStyle) && (color != null)) && ((attribute.name == "stroke") || (color!.fill && (attribute.name == "fill"))))) {
						continue;
					}
					int t10899_s;
					String value = ((t10899_s = attribute.theme) == 2) ? (style.nodeFill ?? attribute.value) : ((t10899_s == 3) ? (style.lineColor ?? attribute.value) : ((t10899_s == 1) ? (style.markerStrokeWidth ?? attribute.value) : attribute.value));
					FlowchartRenderer.writeChecked(svg, attribute.name, value);
				}
			}
		}
		if (color != null) {
			if (!has(attributes, "stroke", color!)) {
				FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", color!.color);
			}
			if (color!.fill && (!has(attributes, "fill", color!))) {
				FlowchartRenderer.paintSvgWriterStringString(svg, "fill", color!.color);
			}
		}
	}

	static void writeRoot(SvgWriter svg, FlowchartDrawing drawing, String svgId, FlowchartStyle style, FlowchartPictures? pictures, Checkpoint checkpoint, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "root");
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "clusters");
		List<FlowchartClusterDrawing> t10900_l = drawing.clusters;
		int t10901_n = t10900_l.length;
		for (int t10902_i = 0; t10902_i < t10901_n; t10902_i++) {
			FlowchartClusterDrawing cluster = t10900_l[t10902_i];
			{
				checkpoint.check(0, 0);
				svg.beginLayer(cluster.id);
				bool animated = FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(cluster.id, 0));
				FlowchartRenderer.writeCluster(svg, cluster, svgId, style);
				FlowchartRenderer.endAnimated(svg, animated);
				svg.endLayer();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "edgePaths");
		List<FlowchartEdgeDrawing> t10903_l = drawing.edges;
		int t10904_n = t10903_l.length;
		for (int t10905_i = 0; t10905_i < t10904_n; t10905_i++) {
			FlowchartEdgeDrawing edge = t10903_l[t10905_i];
			{
				checkpoint.check(0, 0);
				bool animated = (edge.pathData.length > 0) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(edge.id, 0));
				FlowchartRenderer.writeEdge(svg, edge, svgId, style, animated ? animation : null, null);
				FlowchartRenderer.endAnimated(svg, animated);
				if ((states != null) && (!edge.invisible)) {
					states!.writeLink(svg, edge.id, edge.pathData, edge.thick ? 3.5 : 1.0, edge.classes.contains("edge-pattern-dotted") ? "3" : null);
				}
				if (messages != null) {
					messages!.writeLink(svg, edge.id);
				}
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "edgeLabels");
		List<FlowchartEdgeDrawing> t10906_l = drawing.edges;
		int t10907_n = t10906_l.length;
		for (int t10908_i = 0; t10908_i < t10907_n; t10908_i++) {
			FlowchartEdgeDrawing edge = t10906_l[t10908_i];
			{
				checkpoint.check(0, 0);
				FlowchartLabelBox? t10909_p;
				bool animated = ((((t10909_p = edge.label) != null) && (t10909_p!.hasText == true)) || FlowchartRenderer.terminalHasText(edge)) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(edge.id, 0));
				FlowchartRenderer.writeEdgeLabel(svg, edge, style, null);
				FlowchartRenderer.endAnimated(svg, animated);
			}
		}
		svg.endElement();
		LookShadow? shadowEach = style.shadow;
		LookShadow? shadow = null;
		if (((shadow = style.shadow) != null) && FlowchartEffects.shadowOverlapsANode(drawing, shadow!)) {
			FlowchartEffects.writeShadows(svg, drawing, style, shadow!, animation);
			shadowEach = null;
		}
		FlowchartRenderer.writeReplicas(svg, drawing, states);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "nodes");
		List<FlowchartNodeDrawing> t10912_l = drawing.backgrounds;
		int t10913_n = t10912_l.length;
		for (int t10914_i = 0; t10914_i < t10913_n; t10914_i++) {
			FlowchartNodeDrawing background = t10912_l[t10914_i];
			{
				FlowchartRenderer.writeNode(svg, background, svgId, style, pictures, checkpoint, null, null, null, null);
			}
		}
		List<FlowchartNodeDrawing> t10915_l = drawing.nodes;
		int t10916_n = t10915_l.length;
		for (int t10917_i = 0; t10917_i < t10916_n; t10917_i++) {
			FlowchartNodeDrawing node = t10915_l[t10917_i];
			{
				checkpoint.check(0, 0);
				bool animated = ((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && (node.geometry != null)) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(node.id, 0));
				FlowchartRenderer.writeNode(svg, node, svgId, style, pictures, checkpoint, animation, states, messages, shadowEach);
				FlowchartRenderer.endAnimated(svg, animated);
			}
		}
		svg.endElement();
		FlowchartRenderer.writeStates(svg, drawing, states);
		FlowchartRenderer.writeTokens(svg, drawing, messages, "");
		FlowchartRenderer.writeStepBadges(svg, drawing);
		svg.endElement();
	}

	static void writeStates(SvgWriter svg, FlowchartDrawing drawing, StateDrawing? states) {
		if ((states == null) || (!drawing.nodes.any((FlowchartNodeDrawing n) => ((((n != null) && (n.subgraph == null)) && (n.isDummy == false)) && (n.geometry != null)) && states!.drawsString(n.id)))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		List<FlowchartNodeDrawing> t10924_l = drawing.nodes;
		int t10925_n = t10924_l.length;
		for (int t10926_i = 0; t10926_i < t10925_n; t10926_i++) {
			FlowchartNodeDrawing node = t10924_l[t10926_i];
			{
				ShapeGeometry? geometry = null;
				if ((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && ((geometry = node.geometry) != null)) {
					states!.writeOn(svg, node.id, node.x, node.y, geometry!.width, geometry!.height);
				}
			}
		}
		svg.endElement();
	}

	static void writeTokens(SvgWriter svg, FlowchartDrawing drawing, MessageDrawing? messages, String edgeIdPrefix) {
		if (messages == null) {
			return;
		}
		bool draws = false;
		List<FlowchartEdgeDrawing> t10930_l = drawing.edges;
		int t10931_n = t10930_l.length;
		for (int t10932_i = 0; t10932_i < t10931_n; t10932_i++) {
			FlowchartEdgeDrawing edge = t10930_l[t10932_i];
			{
				if (messages!.drawsTokens(FlowchartRenderer.elementId(edge, edgeIdPrefix))) {
					draws = true;
					break;
				}
			}
		}
		if (!draws) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
		List<FlowchartEdgeDrawing> t10933_l = drawing.edges;
		int t10934_n = t10933_l.length;
		for (int t10935_i = 0; t10935_i < t10934_n; t10935_i++) {
			FlowchartEdgeDrawing edge = t10933_l[t10935_i];
			{
				messages!.writeTokens(svg, FlowchartRenderer.elementId(edge, edgeIdPrefix));
			}
		}
		svg.endElement();
	}

	static void writeReplicas(SvgWriter svg, FlowchartDrawing drawing, StateDrawing? states) {
		if ((states == null) || (!drawing.nodes.any((FlowchartNodeDrawing n) => ((((n != null) && (n.subgraph == null)) && (n.isDummy == false)) && (n.geometry != null)) && states!.drawsBehind(n.id)))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-replicas");
		List<FlowchartNodeDrawing> t10939_l = drawing.nodes;
		int t10940_n = t10939_l.length;
		for (int t10941_i = 0; t10941_i < t10940_n; t10941_i++) {
			FlowchartNodeDrawing node = t10939_l[t10941_i];
			{
				ShapeGeometry? geometry = null;
				if ((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && ((geometry = node.geometry) != null)) {
					states!.writeBehind(svg, node.id, node.x, node.y, geometry!.width, geometry!.height);
				}
			}
		}
		svg.endElement();
	}

	static bool terminalHasText(FlowchartEdgeDrawing edge) {
		List<FlowchartTerminalLabel> t10945_l = edge.terminals;
		int t10946_n = t10945_l.length;
		for (int t10947_i = 0; t10947_i < t10946_n; t10947_i++) {
			FlowchartTerminalLabel terminal = t10945_l[t10947_i];
			{
				if (terminal.label.hasText) {
					return true;
				}
			}
		}
		return false;
	}

	static bool startAnimated(SvgWriter svg, String? classes) {
		return AnimationStylesheet.startGroup(svg, classes);
	}

	static void endAnimated(SvgWriter svg, bool animated) {
		AnimationStylesheet.endGroup(svg, animated);
	}

	static AnimationTarget targetOf(FlowchartDrawing root, FlowchartStyle style, AnimationElement element) {
		FlowchartEdgeDrawing? edge = null;
		int t10948_s;
		return ((t10948_s = element.kind) == 0) ? (AnimationTarget.ofStringStringStringDouble(style.nodeFill, style.nodeStroke, null, 1.0)) : ((t10948_s == 1) ? (AnimationTarget.ofStringStringStringDouble(style.clusterFill, style.clusterStroke, null, 1.0)) : (((edge = FlowchartRenderer.edgeOf(root, element.id)) != null) ? (AnimationTarget.ofStringStringStringDouble(null, edge!.strokePaint ?? style.lineColor, edge!.pathData, edge!.invisible ? 0.0 : (edge!.thick ? 3.5 : 1.0))) : (AnimationTarget.ofStringStringStringDouble(null, style.lineColor, null, 1.0))));
	}

	static FlowchartEdgeDrawing? edgeOf(FlowchartDrawing drawing, String id) {
		List<FlowchartEdgeDrawing> t10950_l = drawing.edges;
		int t10951_n = t10950_l.length;
		for (int t10952_i = 0; t10952_i < t10951_n; t10952_i++) {
			FlowchartEdgeDrawing edge = t10950_l[t10952_i];
			{
				if (edge.id == id) {
					return edge;
				}
			}
		}
		List<FlowchartNodeDrawing> t10953_l = drawing.nodes;
		int t10954_n = t10953_l.length;
		for (int t10955_i = 0; t10955_i < t10954_n; t10955_i++) {
			FlowchartNodeDrawing node = t10953_l[t10955_i];
			{
				FlowchartDrawing? subgraph = null;
				FlowchartEdgeDrawing? found = null;
				if (((subgraph = node.subgraph) != null) && ((found = FlowchartRenderer.edgeOf(subgraph!, id)) != null)) {
					return found!;
				}
			}
		}
		return null;
	}

	static AttentionPlace? placeOf(FlowchartDrawing drawing, AnimationElement element, double dx, double dy) {
		ShapePoint offset = ShapePoint.ofDoubleDouble(dx, dy);
		int t10958_s = element.kind;
		if (t10958_s == 0) {
			List<FlowchartNodeDrawing> t10959_l = drawing.nodes;
			int t10960_n = t10959_l.length;
			for (int t10961_i = 0; t10961_i < t10960_n; t10961_i++) {
				FlowchartNodeDrawing node = t10959_l[t10961_i];
				{
					ShapeGeometry? geometry = null;
					if (((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && ((geometry = node.geometry) != null)) && (node.id == element.id)) {
						ShapeBounds box = geometry!.bounds.offset(ShapePoint.ofDoubleDouble(node.x + dx, node.y + dy));
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
					}
				}
			}
		} else if (t10958_s == 1) {
			List<FlowchartClusterDrawing> t10965_l = drawing.clusters;
			int t10966_n = t10965_l.length;
			for (int t10967_i = 0; t10967_i < t10966_n; t10967_i++) {
				FlowchartClusterDrawing cluster = t10965_l[t10967_i];
				{
					if (cluster.id == element.id) {
						ShapeBounds box = (ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, cluster.y, cluster.x + cluster.width, cluster.y + cluster.height)).offset(offset);
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
					}
				}
			}
			List<FlowchartNodeDrawing> t10968_l = drawing.nodes;
			int t10969_n = t10968_l.length;
			for (int t10970_i = 0; t10970_i < t10969_n; t10970_i++) {
				FlowchartNodeDrawing node = t10968_l[t10970_i];
				{
					FlowchartDrawing? extracted = null;
					ShapeBounds t10972_p = ShapeBounds();
					if ((((extracted = node.subgraph) != null) && (node.id == element.id)) && ((t10972_p = extracted!.bounds()).isEmpty == false)) {
						ShapeBounds box = t10972_p.offset(ShapePoint.ofDoubleDouble(node.x + dx, node.y + dy));
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
					}
				}
			}
		} else {
			List<FlowchartEdgeDrawing> t10974_l = drawing.edges;
			int t10975_n = t10974_l.length;
			for (int t10976_i = 0; t10976_i < t10975_n; t10976_i++) {
				FlowchartEdgeDrawing edge = t10974_l[t10976_i];
				{
					if ((edge.id != element.id) || edge.invisible) {
						continue;
					}
					ShapeBounds box = edge.pathBounds;
					ShapeBounds anchor = ShapeBounds();
					FlowchartLabelBox? label = null;
					if (((label = edge.label) != null) && (label!.hasText == true)) {
						ShapeBounds labelBox = ShapeBounds.ofDoubleDoubleDoubleDouble(edge.labelX - (label!.width / 2.0), edge.labelY - (label!.height / 2.0), edge.labelX + (label!.width / 2.0), edge.labelY + (label!.height / 2.0));
						box = box.union(labelBox);
						anchor = ShapeBounds.ofDoubleDoubleDoubleDouble(edge.labelX, edge.labelY, edge.labelX, edge.labelY);
					} else {
						PathSampler? sampler = null;
						PathPoint? t10980_p = null;
						if (((sampler = PathSampler.read(edge.pathData)) != null) && ((t10980_p = sampler!.pointAtLength(sampler!.totalLength / 2.0)) != null)) {
							anchor = ShapeBounds.ofDoubleDoubleDoubleDouble(t10980_p!.x, t10980_p!.y, t10980_p!.x, t10980_p!.y);
						} else {
							anchor = box;
						}
					}
					return box.isEmpty ? null : (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box.offset(offset), anchor.offset(offset), null));
				}
			}
		}
		List<FlowchartNodeDrawing> t10981_l = drawing.nodes;
		int t10982_n = t10981_l.length;
		for (int t10983_i = 0; t10983_i < t10982_n; t10983_i++) {
			FlowchartNodeDrawing node = t10981_l[t10983_i];
			{
				FlowchartDrawing? subgraph = null;
				AttentionPlace? t10985_p = null;
				if (((subgraph = node.subgraph) != null) && ((t10985_p = FlowchartRenderer.placeOf(subgraph!, element, dx + node.x, dy + node.y)) != null)) {
					return t10985_p!;
				}
			}
		}
		return null;
	}

	static void renderBlock(FlowchartDrawing drawing, FlowchartStyle style, SvgWriter svg, String svgId, Checkpoint checkpoint, MermaidStyles? styles, String edgeIdPrefix, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		void writeBlockEdgeLabel(FlowchartEdgeDrawing edge, String id) {
			FlowchartLabelBox? t10986_p = null;
			bool animated = ((animation != null) && ((((t10986_p = edge.label) != null) && (t10986_p!.hasText == true)) || FlowchartRenderer.terminalHasText(edge))) && FlowchartRenderer.startAnimated(svg, animation!.classOf(id, 0));
			FlowchartRenderer.writeEdgeLabel(svg, edge, style, id);
			FlowchartRenderer.endAnimated(svg, animated);
		}
		FlowchartRenderer.writeLookDefsSvgWriterStringFlowchartStyleMermaidStyles(svg, svgId, style, styles);
		FlowchartRenderer.writeMarkers(svg, svgId, style, FlowchartRenderer.coloredMarkers(drawing), styles);
		LookSheen? sheen = null;
		if ((sheen = style.sheen) != null) {
			FlowchartEffects.writeSheenGradient(svg, svgId, sheen!);
		}
		LookShadow? shadow = null;
		if ((shadow = style.shadow) != null) {
			FlowchartEffects.writeShadows(svg, drawing, style, shadow!, animation);
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "block");
		if (states != null) {
			FlowchartRenderer.writeReplicas(svg, drawing, states!);
		}
		List<FlowchartNodeDrawing> t10990_l = drawing.nodes;
		int t10991_n = t10990_l.length;
		for (int t10992_i = 0; t10992_i < t10991_n; t10992_i++) {
			FlowchartNodeDrawing node = t10990_l[t10992_i];
			{
				checkpoint.check(0, 0);
				bool animated = ((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && (node.geometry != null)) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(node.id, 0));
				FlowchartRenderer.writeNode(svg, node, svgId, style, null, checkpoint, null, null, null, null);
				FlowchartRenderer.endAnimated(svg, animated);
			}
		}
		EdgeLabelBackground? t10996_p;
		bool labelsLast = (((t10996_p = style.edgeLabelBackground) != null) && (t10996_p!.opaque == true)) || (t10996_p is EdgeLabelTag);
		bool named = (((animation != null) || (states != null)) || (messages != null)) || svg.recordsLayers;
		List<FlowchartEdgeDrawing> t10998_l = drawing.edges;
		int t10999_n = t10998_l.length;
		for (int t11000_i = 0; t11000_i < t10999_n; t11000_i++) {
			FlowchartEdgeDrawing edge = t10998_l[t11000_i];
			{
				checkpoint.check(0, 0);
				String id = named ? FlowchartRenderer.elementId(edge, edgeIdPrefix) : edge.id;
				bool animated = (edge.pathData.length > 0) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(id, 0));
				FlowchartRenderer.writeEdge(svg, edge, svgId, style, animated ? animation : null, id);
				FlowchartRenderer.endAnimated(svg, animated);
				if ((states != null) && (!edge.invisible)) {
					states!.writeLink(svg, id, edge.pathData, edge.thick ? 3.5 : 1.0, edge.classes.contains("edge-pattern-dotted") ? "3" : null);
				}
				if (messages != null) {
					messages!.writeLink(svg, id);
				}
				if (!labelsLast) {
					writeBlockEdgeLabel(edge, id);
				}
			}
		}
		if (labelsLast) {
			List<FlowchartEdgeDrawing> t11001_l = drawing.edges;
			int t11002_n = t11001_l.length;
			for (int t11003_i = 0; t11003_i < t11002_n; t11003_i++) {
				FlowchartEdgeDrawing edge = t11001_l[t11003_i];
				{
					checkpoint.check(0, 0);
					writeBlockEdgeLabel(edge, named ? FlowchartRenderer.elementId(edge, edgeIdPrefix) : edge.id);
				}
			}
		}
		if (states != null) {
			FlowchartRenderer.writeStates(svg, drawing, states!);
		}
		FlowchartRenderer.writeTokens(svg, drawing, messages, edgeIdPrefix);
		svg.endElement();
	}

	static String elementId(FlowchartEdgeDrawing edge, String prefix) {
		return ((prefix.length > 0) && edge.id.startsWith(prefix)) ? edge.id.substring(prefix.length, edge.id.length) : edge.id;
	}

	static void writeEdgeLabel(SvgWriter svg, FlowchartEdgeDrawing edge, FlowchartStyle style, String? layer) {
		svg.beginLayer(layer ?? edge.id);
		FlowchartRenderer.writeCentreLabel(svg, edge, style);
		List<FlowchartTerminalLabel> t11004_l = edge.terminals;
		int t11005_n = t11004_l.length;
		for (int t11006_i = 0; t11006_i < t11005_n; t11006_i++) {
			FlowchartTerminalLabel terminal = t11004_l[t11006_i];
			{
				if (!terminal.label.hasText) {
					continue;
				}
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "edgeTerminals");
				svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(terminal.x, terminal.y));
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "inner");
				svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate((-terminal.label.width) / 2.0, (-terminal.label.height) / 2.0));
				EdgeLabelBackground? opaque = null;
				if (((opaque = style.edgeLabelBackground) != null) && (opaque!.opaque == true)) {
					FlowchartRenderer.writeLabelBox(svg, terminal.label, opaque!.paint);
				}
				FlowchartRenderer.writeText(svg, terminal.label, style, "edgeLabel", 11.0, false);
				svg.endElement();
				svg.endElement();
			}
		}
		svg.endLayer();
	}

	static void writeCentreLabel(SvgWriter svg, FlowchartEdgeDrawing edge, FlowchartStyle style) {
		FlowchartLabelBox? label = null;
		if (!(((label = edge.label) != null) && (label!.hasText == true))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, FlowchartRenderer.withStyleClass("edgeLabel", edge.labelStyleClass));
		svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(edge.labelX, edge.labelY), 0);
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "label");
		svg.writeAttributeSvgNameString(SvgName.DataId, edge.id);
		svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate((-label!.width) / 2.0, (-label!.height) / 2.0), 0);
		EdgeLabelTag? tag = null;
		EdgeLabelBackground? t11011_p;
		if ((tag = ((t11011_p = style.edgeLabelBackground) is EdgeLabelTag) ? (t11011_p as EdgeLabelTag?) : null) != null) {
			FlowchartRenderer.writeLabelTag(svg, label!, tag!);
		} else {
			EdgeLabelBackground? html = null;
			if (((html = style.edgeLabelBackground) != null) && (html!.html == true)) {
				for (int layer = 0; layer < html!.layers; layer++) {
					FlowchartRenderer.writeLabelBox(svg, label!, html!.paint);
				}
			} else {
				EdgeLabelBackground? background = null;
				if ((background = style.edgeLabelBackground) != null) {
					svg.startElementString("rect");
					svg.writeAttributeStringString("class", "background");
					svg.writeAttributeStringDouble("width", label!.width);
					svg.writeAttributeStringDouble("height", label!.height);
					FlowchartRenderer.paintSvgWriterStringString(svg, "fill", background!.paint);
					svg.endElement();
				}
			}
		}
		FlowchartRenderer.writeText(svg, label!, style, "edgeLabel", style.edgeLabelFontSize, false);
		svg.endElement();
		svg.endElement();
	}

	static void writePictureLabelBackground(SvgWriter svg, FlowchartLabelBox label, PictureLabelBackground background) {
		if (label.html) {
			String? faded = null;
			if ((faded = background.faded) != null) {
				FlowchartRenderer.writeLabelBox(svg, label, faded!);
			}
			FlowchartRenderer.writeLabelBox(svg, label, background.paint);
			return;
		}
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameString(SvgName.Class, "background");
		svg.writeAttributeSvgNameDouble(SvgName.X, label.x);
		svg.writeAttributeSvgNameDouble(SvgName.Y, label.y);
		svg.writeAttributeSvgNameDouble(SvgName.Width, label.width);
		svg.writeAttributeSvgNameDouble(SvgName.Height, label.height);
		svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		svg.endElement();
	}

	static void writeLabelTag(SvgWriter svg, FlowchartLabelBox label, EdgeLabelTag tag) {
		double left = -8.0;
		double top = -4.0;
		double right = label.width + 8.0;
		double bottom = label.height + 4.0;
		double r = math.min(6.0, math.min(right - left, bottom - top) / 2.0);
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "labelTag");
		SvgValueHandler t11016_h = SvgValueHandler.ofIntIntSvgWriter(47, 22, svg);
		t11016_h.appendLiteral("M");
		t11016_h.appendFormattedDouble(left + r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(top);
		t11016_h.appendLiteral("H");
		t11016_h.appendFormattedDouble(right - r);
		t11016_h.appendLiteral("A");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(" 0 0 1 ");
		t11016_h.appendFormattedDouble(right);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(top + r);
		t11016_h.appendLiteral("V");
		t11016_h.appendFormattedDouble(bottom - r);
		t11016_h.appendLiteral("A");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(" 0 0 1 ");
		t11016_h.appendFormattedDouble(right - r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(bottom);
		t11016_h.appendLiteral("H");
		t11016_h.appendFormattedDouble(left + r);
		t11016_h.appendLiteral("A");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(" 0 0 1 ");
		t11016_h.appendFormattedDouble(left);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(bottom - r);
		t11016_h.appendLiteral("V");
		t11016_h.appendFormattedDouble(top + r);
		t11016_h.appendLiteral("A");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(r);
		t11016_h.appendLiteral(" 0 0 1 ");
		t11016_h.appendFormattedDouble(left + r);
		t11016_h.appendLiteral(",");
		t11016_h.appendFormattedDouble(top);
		t11016_h.appendLiteral("Z");
		svg.writeAttributeStringSvgValueHandler("d", t11016_h);
		FlowchartRenderer.paintSvgWriterStringString(svg, "fill", tag.fill);
		FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", tag.stroke);
		svg.writeAttributeStringDouble("stroke-width", 1.0);
		svg.endElement();
	}

	static void writeLabelBox(SvgWriter svg, FlowchartLabelBox label, String paint) {
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "labelBkg");
		SvgValueHandler t11017_h = SvgValueHandler.ofIntIntSvgWriter(9, 2, svg);
		t11017_h.appendLiteral("M0,0H");
		t11017_h.appendFormattedDouble(label.width);
		t11017_h.appendLiteral("V");
		t11017_h.appendFormattedDouble(label.height);
		t11017_h.appendLiteral("H0Z");
		svg.writeAttributeStringSvgValueHandler("d", t11017_h);
		FlowchartRenderer.paintSvgWriterStringString(svg, "fill", paint);
		svg.endElement();
	}

	static void writeCluster(SvgWriter svg, FlowchartClusterDrawing cluster, String svgId, FlowchartStyle style) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", FlowchartRenderer.withStyleClass(cluster.classes, cluster.styleClass));
		SvgValueHandler t11018_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t11018_h.appendFormattedString(svgId);
		t11018_h.appendLiteral("-");
		t11018_h.appendFormattedString(cluster.domId);
		svg.writeAttributeStringSvgValueHandler("id", t11018_h);
		String t11019_p;
		if ((((t11019_p = cluster.shape) == "rect") || (t11019_p == "roundedWithTitle")) || (t11019_p == "swimlane")) {
			svg.writeAttributeStringString("data-id", cluster.id);
		}
		if (cluster.shape != "noteGroup") {
			svg.writeAttributeStringString("data-look", style.look);
		}
		String? colorId = null;
		if ((colorId = cluster.colorId) != null) {
			svg.writeAttributeStringString("data-color-id", colorId!);
		}
		List<ShapeElement>? frames = null;
		if ((frames = cluster.rough) != null) {
			int beforeLabel = (cluster.shape == "roundedWithTitle") ? math.min(1, frames!.length) : frames!.length;
			for (int i = 0; i < frames!.length; i++) {
				if (i == beforeLabel) {
					FlowchartRenderer.writeClusterLabel(svg, cluster, style);
				}
				FlowchartRenderer.writeShapeElement(svg, frames![i], style, null, null);
			}
			if ((beforeLabel == frames!.length) && (cluster.shape != "divider")) {
				FlowchartRenderer.writeClusterLabel(svg, cluster, style);
			}
			svg.endElement();
			return;
		}
		if (cluster.shape == "swimlane") {
			FlowchartRenderer.writeLane(svg, cluster, style);
			svg.endElement();
			return;
		}
		if (cluster.shape == "flowGroup") {
			FlowchartRenderer.writeFlowGroup(svg, cluster, style);
			svg.endElement();
			return;
		}
		if (cluster.shape == "usecaseSystemBoundary") {
			FlowchartRenderer.writeBoundary(svg, cluster, style);
			svg.endElement();
			return;
		}
		if (cluster.shape != "rect") {
			FlowchartRenderer.writeStateCluster(svg, cluster, style);
			svg.endElement();
			return;
		}
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", cluster.x);
		svg.writeAttributeStringDouble("y", cluster.y);
		svg.writeAttributeStringDouble("width", cluster.width);
		svg.writeAttributeStringDouble("height", cluster.height);
		FlowchartRenderer.writeCorners(svg, style.cornerRadius);
		FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.clusterFill);
		FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.clusterStroke);
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cluster-label");
		svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(cluster.labelX, cluster.labelY));
		FlowchartRenderer.writeText(svg, cluster.label, style, "nodeLabel", null, false);
		svg.endElement();
		svg.endElement();
	}

	static void writeClusterLabel(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", (cluster.shape == "swimlane") ? "cluster-label swimlane-label" : "cluster-label");
		if (cluster.labelTurned) {
			SvgValueHandler t11022_h = SvgValueHandler.ofIntIntSvgWriter(39, 4, svg);
			t11022_h.appendLiteral("translate(");
			t11022_h.appendFormattedDouble(cluster.labelX);
			t11022_h.appendLiteral(", ");
			t11022_h.appendFormattedDouble(cluster.labelY);
			t11022_h.appendLiteral(") rotate(-90) translate(");
			t11022_h.appendFormattedDouble((-cluster.label.width) / 2.0);
			t11022_h.appendLiteral(", ");
			t11022_h.appendFormattedDouble((-cluster.label.height) / 2.0);
			t11022_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t11022_h);
		} else {
			svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(cluster.labelX, cluster.labelY));
		}
		FlowchartRenderer.writeText(svg, cluster.label, style, "nodeLabel", null, false);
		svg.endElement();
	}

	static void writeBoundary(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style) {
		FlowchartRenderer.writeBoundaryBand(svg, cluster.boundaryTab, "boundary-tab system-boundary-package-tab label-container", style);
		FlowchartRenderer.writeBoundaryBand(svg, cluster.boundaryBody, "boundary-body label-container", style);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cluster-label system-boundary-title");
		svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(cluster.labelX, cluster.labelY));
		FlowchartRenderer.writeText(svg, cluster.label, style, "nodeLabel", null, false);
		svg.endElement();
	}

	static void writeBoundaryBand(SvgWriter svg, SwimlaneBand? band, String cls, FlowchartStyle style) {
		if (band == null) {
			return;
		}
		svg.startElementString("rect");
		svg.writeAttributeStringString("class", cls);
		svg.writeAttributeStringDouble("x", band!.x);
		svg.writeAttributeStringDouble("y", band!.y);
		svg.writeAttributeStringDouble("width", band!.width);
		svg.writeAttributeStringDouble("height", band!.height);
		FlowchartRenderer.writeCorners(svg, style.cornerRadius);
		FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.clusterFill);
		FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.clusterStroke);
		svg.endElement();
	}

	static void writeFlowGroup(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style) {
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("rx", 10.0);
		svg.writeAttributeStringDouble("ry", 10.0);
		svg.writeAttributeStringDouble("x", cluster.x);
		svg.writeAttributeStringDouble("y", cluster.y);
		svg.writeAttributeStringDouble("width", cluster.width);
		svg.writeAttributeStringDouble("height", cluster.height);
		svg.writeAttributeStringString("fill", "none");
		svg.writeAttributeStringString("stroke-width", "0.75px");
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cluster-label");
		svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(cluster.labelX, cluster.labelY));
		FlowchartRenderer.writeText(svg, cluster.label, style, "nodeLabel", null, false);
		svg.endElement();
	}

	static void writeLane(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style) {
		SwimlaneBand? t11023_p;
		if ((t11023_p = cluster.laneBody) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringString("class", "swimlane-body");
			svg.writeAttributeStringDouble("x", t11023_p!.x);
			svg.writeAttributeStringDouble("y", t11023_p!.y);
			svg.writeAttributeStringDouble("width", t11023_p!.width);
			svg.writeAttributeStringDouble("height", t11023_p!.height);
			svg.writeAttributeStringString("fill", "none");
			FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.clusterStroke);
			svg.endElement();
		}
		SwimlaneBand? t11024_p;
		if ((t11024_p = cluster.laneTitle) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringString("class", "swimlane-title");
			svg.writeAttributeStringDouble("x", t11024_p!.x);
			svg.writeAttributeStringDouble("y", t11024_p!.y);
			svg.writeAttributeStringDouble("width", t11024_p!.width);
			svg.writeAttributeStringDouble("height", t11024_p!.height);
			FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.clusterFill);
			FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.clusterStroke);
			svg.endElement();
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cluster-label swimlane-label");
		if (cluster.labelTurned) {
			SvgValueHandler t11025_h = SvgValueHandler.ofIntIntSvgWriter(39, 4, svg);
			t11025_h.appendLiteral("translate(");
			t11025_h.appendFormattedDouble(cluster.labelX);
			t11025_h.appendLiteral(", ");
			t11025_h.appendFormattedDouble(cluster.labelY);
			t11025_h.appendLiteral(") rotate(-90) translate(");
			t11025_h.appendFormattedDouble((-cluster.label.width) / 2.0);
			t11025_h.appendLiteral(", ");
			t11025_h.appendFormattedDouble((-cluster.label.height) / 2.0);
			t11025_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t11025_h);
		} else {
			svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(cluster.labelX, cluster.labelY));
		}
		FlowchartRenderer.writeText(svg, cluster.label, style, "nodeLabel", null, false);
		svg.endElement();
	}

	static void writeStateCluster(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style) {
		if (cluster.shape == "noteGroup") {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", cluster.x);
			svg.writeAttributeStringDouble("y", cluster.y);
			svg.writeAttributeStringDouble("width", cluster.width);
			svg.writeAttributeStringDouble("height", cluster.height);
			svg.writeAttributeStringString("fill", "none");
			svg.endElement();
			return;
		}
		svg.startElementString("g");
		svg.startElementString("rect");
		svg.writeAttributeStringString("class", (cluster.shape == "divider") ? "divider" : "outer");
		svg.writeAttributeStringDouble("x", cluster.x);
		svg.writeAttributeStringDouble("y", cluster.y);
		svg.writeAttributeStringDouble("width", cluster.width);
		svg.writeAttributeStringDouble("height", cluster.height);
		if (cluster.shape != "divider") {
			double? radius = style.cornerRadius;
			if ((radius == null) && (style.stateCorners != null)) {
				radius = style.stateCorners!.cluster;
			}
			FlowchartRenderer.writeCorners(svg, radius);
		}
		svg.writeAttributeStringString("data-look", style.look);
		FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.clusterFill);
		FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.nodeStroke);
		svg.endElement();
		svg.endElement();
		if (cluster.shape == "divider") {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cluster-label");
		svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(cluster.labelX, cluster.labelY));
		FlowchartRenderer.writeText(svg, cluster.label, style, "nodeLabel", null, false);
		svg.endElement();
		(double, double)? t11026_p;
		if ((t11026_p = cluster.inner) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringString("class", "inner");
			svg.writeAttributeStringDouble("x", cluster.x);
			svg.writeAttributeStringDouble("y", t11026_p!.$1);
			svg.writeAttributeStringDouble("width", cluster.width);
			svg.writeAttributeStringDouble("height", t11026_p!.$2);
			FlowchartRenderer.writeCorners(svg, style.cornerRadius);
			FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.nodeFill);
			FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.nodeStroke);
			svg.endElement();
		}
	}

	static void writeCorners(SvgWriter svg, double? radius) {
		if (radius != null) {
			svg.writeAttributeStringDouble("rx", radius!);
			svg.writeAttributeStringDouble("ry", radius!);
		}
	}

	static void writeEdge(SvgWriter svg, FlowchartEdgeDrawing edge, String svgId, FlowchartStyle style, AnimationStylesheet? animation, String? layer) {
		if (edge.pathData.length == 0) {
			return;
		}
		svg.beginLayer(layer ?? edge.id);
		svg.startElementSvgName(SvgName.Path);
		svg.writeAttributeSvgNameString(SvgName.D, edge.pathData);
		SvgValueHandler t11027_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t11027_h.appendFormattedString(svgId);
		t11027_h.appendLiteral("-");
		t11027_h.appendFormattedString(edge.id);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Id, t11027_h);
		svg.writeAttributeSvgNameString(SvgName.Class, FlowchartRenderer.withStyleClass(edge.classes, edge.styleClass));
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		if (edge.invisible) {
			svg.writeAttributeStringDouble("stroke-width", 0.0);
		} else {
			FlowchartRenderer.paintSvgWriterSvgNameString(svg, SvgName.Stroke, style.lineColor);
			svg.writeAttributeStringDouble("stroke-width", edge.thick ? 3.5 : 1.0);
			if (edge.classes.contains("edge-pattern-dotted")) {
				svg.writeAttributeStringString("stroke-dasharray", "3");
			}
		}
		svg.writeAttributeStringString("data-edge", "true");
		svg.writeAttributeStringString("data-et", "edge");
		svg.writeAttributeSvgNameString(SvgName.DataId, edge.id);
		svg.writeAttributeSvgNameString(SvgName.DataLook, style.look);
		String? start = null;
		if ((start = edge.markerStart) != null) {
			FlowchartRenderer.writeChecked(svg, "marker-start", "url(#${start!})");
		}
		String? end = null;
		if ((end = edge.markerEnd) != null) {
			FlowchartRenderer.writeChecked(svg, "marker-end", "url(#${end!})");
		}
		svg.endElement();
		if (animation != null) {
			animation!.writeTravels(svg, layer ?? edge.id);
		}
		FlowchartEdgeStep? step = null;
		if ((((step = edge.step) != null) && (step!.motionPath.length > 0)) && svg.writesAnimation) {
			FlowchartRenderer.writeStepMarks(svg, edge, step!, svgId);
		}
		svg.endLayer();
	}

	static void writeStepMarks(SvgWriter svg, FlowchartEdgeDrawing edge, FlowchartEdgeStep step, String svgId) {
		String motionId = FlowchartRenderer.animationId("${svgId}-${edge.id}-step");
		String parked = FlowchartRenderer.parkedTransform(step.motionPath);
		svg.startElementSvgName(SvgName.Path);
		svg.writeAttributeSvgNameString(SvgName.Class, "edge-step-highlight");
		svg.writeAttributeStringString("aria-hidden", "true");
		svg.writeAttributeSvgNameString(SvgName.D, step.motionPath);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, step.color ?? "currentColor");
		svg.writeAttributeStringDouble("stroke-width", 4.0);
		svg.writeAttributeStringString("stroke-linecap", "round");
		svg.writeAttributeStringDouble("stroke-opacity", 0.6);
		svg.writeAttributeStringString("pointer-events", "none");
		svg.writeAttributeSvgNameString(SvgName.Transform, parked);
		svg.writeAttributeStringDouble("data-step", step.step.toDouble());
		FlowchartRenderer.writeShowWhilePlaying(svg, motionId, step.duration);
		svg.endElement();
		svg.startElementString("circle");
		svg.writeAttributeSvgNameString(SvgName.Class, "edge-step-dot");
		svg.writeAttributeStringDouble("r", 4.0);
		svg.writeAttributeStringString("aria-hidden", "true");
		svg.writeAttributeSvgNameString(SvgName.Transform, parked);
		svg.writeAttributeStringDouble("data-step", step.step.toDouble());
		String? color = null;
		if ((color = step.color) != null) {
			svg.writeAttributeSvgNameString(SvgName.Fill, color!);
			svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		}
		svg.startElementString("animateMotion");
		svg.writeAttributeSvgNameString(SvgName.Id, motionId);
		svg.writeAttributeStringString("path", step.motionPath);
		SvgValueHandler t11032_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t11032_h.appendFormattedDouble(step.duration);
		t11032_h.appendLiteral("s");
		svg.writeAttributeStringSvgValueHandler("dur", t11032_h);
		SvgValueHandler t11033_h = SvgValueHandler.ofIntIntSvgWriter(8, 3, svg);
		t11033_h.appendFormattedDouble(step.begin);
		t11033_h.appendLiteral("s;");
		t11033_h.appendFormattedString(motionId);
		t11033_h.appendLiteral(".end+");
		t11033_h.appendFormattedDouble(step.gap);
		t11033_h.appendLiteral("s");
		svg.writeAttributeStringSvgValueHandler("begin", t11033_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "remove");
		svg.endElement();
		FlowchartRenderer.writeShowWhilePlaying(svg, motionId, step.duration);
		svg.endElement();
	}

	static void writeShowWhilePlaying(SvgWriter svg, String motionId, double duration) {
		svg.startElementString("animateTransform");
		svg.writeAttributeStringString("attributeName", "transform");
		svg.writeAttributeStringString("type", "scale");
		svg.writeAttributeStringString("values", "1;1");
		SvgValueHandler t11034_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t11034_h.appendFormattedDouble(duration);
		t11034_h.appendLiteral("s");
		svg.writeAttributeStringSvgValueHandler("dur", t11034_h);
		svg.writeAttributeStringString("begin", "${motionId}.begin");
		svg.writeAttributeSvgNameString(SvgName.Fill, "remove");
		svg.endElement();
	}

	static String animationId(String value) {
		int t11035_b = value.length + 5;
		StringBuffer id = StringBuffer("step_" ?? "");
		String t11036_t = value;
		int t11037_i = 0;
		while (t11037_i < t11036_t.length) {
			Rune rune = Rune.enumeratedAt(t11036_t, t11037_i);
			t11037_i = t11037_i + rune.utf16SequenceLength;
			{
				if (rune.isAscii && CharIsAscii.isAsciiLetterOrDigit(rune.value & 0xFFFF)) {
					(id..writeCharCode(rune.value & 0xFFFF));
				} else {
					((((id..writeCharCode(95))..write(NumberFormat.toHex(rune.value, 0, false) ?? "")))..writeCharCode(95));
				}
			}
		}
		return id.toString();
	}

	static String parkedTransform(String pathData) {
		int number(Uint16List text_a, int text_o, int text_n, Int32List at) {
			int start = at[0];
			if ((at[0] < text_n) && (text_a[text_o + at[0]] == 45)) {
				at[0]++;
			}
			int digits = at[0];
			int t11038_p;
			while ((at[0] < text_n) && (CharIsAscii.isAsciiDigit(text_a[text_o + at[0]]) || ((((t11038_p = text_a[text_o + at[0]]) == 46) || (t11038_p == 101)) || (t11038_p == 69)))) {
				at[0]++;
			}
			return ((at[0] == digits) ? 0 : (text_o + start)) * 67108864 + ((at[0] == digits) ? 0 : (at[0] - start));
		}
		Uint16List t11039_a = chars(pathData);
		int t11040_p = CharSpan.trimCharSpan(t11039_a, 0, pathData.length);
		int t11041_o = t11040_p ~/ 67108864;
		int t11042_n = t11040_p % 67108864;
		Uint16List data_a = t11039_a;
		int data_o = t11041_o;
		int data_n = t11042_n;
		int t11043_p = 0;
		if ((data_n == 0) || (!(((t11043_p = data_a[data_o]) == 77) || (t11043_p == 109)))) {
			return "scale(0)";
		}
		Int32List at = Int32List(1);
		at[0] = 1;
		while ((at[0] < data_n) && CharIsWhiteSpace.isWhiteSpace(data_a[data_o + at[0]])) {
			at[0]++;
		}
		int x_p = number(data_a, data_o, data_n, at);
		Uint16List x_a = data_a;
		int x_o = x_p ~/ 67108864;
		int x_n = x_p % 67108864;
		int separators = at[0];
		while ((at[0] < data_n) && ((data_a[data_o + at[0]] == 44) || CharIsWhiteSpace.isWhiteSpace(data_a[data_o + at[0]]))) {
			at[0]++;
		}
		if ((x_n == 0) || (at[0] == separators)) {
			return "scale(0)";
		}
		int y_p = number(data_a, data_o, data_n, at);
		Uint16List y_a = data_a;
		int y_o = y_p ~/ 67108864;
		int y_n = y_p % 67108864;
		return (y_n == 0) ? "scale(0)" : "translate(${String.fromCharCodes(x_a, x_o, x_o + x_n)},${String.fromCharCodes(y_a, y_o, y_o + y_n)}) scale(0)";
	}

	static void writeStepBadges(SvgWriter svg, FlowchartDrawing drawing) {
		if (!drawing.edges.any((FlowchartEdgeDrawing e) => e.badge != null)) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "edge-step-badges");
		List<FlowchartEdgeDrawing> t11044_l = drawing.edges;
		int t11045_n = t11044_l.length;
		for (int t11046_i = 0; t11046_i < t11045_n; t11046_i++) {
			FlowchartEdgeDrawing edge = t11044_l[t11046_i];
			{
				FlowchartStepBadge? badge = null;
				FlowchartEdgeStep? step = null;
				if (((badge = edge.badge) == null) || ((step = edge.step) == null)) {
					continue;
				}
				svg.startElementSvgName(SvgName.G);
				svg.writeAttributeSvgNameString(SvgName.Class, "edge-step-badge");
				SvgValueHandler t11049_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
				t11049_h.appendLiteral("translate(");
				t11049_h.appendFormattedDouble(badge!.x);
				t11049_h.appendLiteral(",");
				t11049_h.appendFormattedDouble(badge!.y);
				t11049_h.appendLiteral(")");
				svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t11049_h);
				if (svg.writesAnimation) {
					svg.writeAttributeStringString("pointer-events", "none");
				}
				svg.writeAttributeStringDouble("data-step", step!.step.toDouble());
				svg.startElementString("circle");
				svg.writeAttributeStringDouble("r", 9.0);
				svg.writeAttributeSvgNameString(SvgName.Fill, step!.badgeFill);
				svg.endElement();
				svg.startElementSvgName(SvgName.TextElement);
				svg.writeAttributeSvgNameString(SvgName.TextAnchor, "middle");
				svg.writeAttributeStringString("dominant-baseline", "central");
				svg.writeAttributeSvgNameDouble(SvgName.FontSize, 11.0);
				FlowchartRenderer.paintSvgWriterSvgNameString(svg, SvgName.Fill, step!.badgeText);
				Uint16List t11050_a = chars(step!.step.toString());
				svg.writeText(t11050_a, 0, t11050_a.length);
				svg.endElement();
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static void writeNode(SvgWriter svg, FlowchartNodeDrawing node, String svgId, FlowchartStyle style, FlowchartPictures? pictures, Checkpoint checkpoint, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages, LookShadow? shadow) {
		FlowchartDrawing? subgraph = null;
		if ((subgraph = node.subgraph) != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "root");
			SvgValueHandler t11052_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
			t11052_h.appendFormattedString(svgId);
			t11052_h.appendLiteral("-");
			t11052_h.appendFormattedString(node.domId);
			svg.writeAttributeStringSvgValueHandler("id", t11052_h);
			svg.writeAttributeStringT<SvgTranslate>("transform", FlowchartRenderer.translate(node.x, node.y));
			FlowchartRenderer.writeRoot(svg, subgraph!, svgId, style, pictures, checkpoint, animation, states, messages);
			svg.endElement();
			return;
		}
		ShapeGeometry? geometry = null;
		if (node.isDummy || ((geometry = node.geometry) == null)) {
			return;
		}
		if (!node.isBackground) {
			svg.beginLayer(node.id);
		}
		if (shadow != null) {
			FlowchartEffects.writeShadow(svg, node, style, shadow!, false, false);
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, FlowchartRenderer.withStyleClass(node.classes, node.styleClass));
		SvgValueHandler t11054_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t11054_h.appendFormattedString(svgId);
		t11054_h.appendLiteral("-");
		t11054_h.appendFormattedString(node.domId);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Id, t11054_h);
		if (!node.isBackground) {
			svg.writeAttributeSvgNameString(SvgName.DataId, node.id);
		}
		if ((!node.linked) && (!node.isBackground)) {
			svg.writeAttributeSvgNameString(SvgName.DataLook, style.look);
		}
		String? colorId = null;
		if ((colorId = node.colorId) != null) {
			svg.writeAttributeStringString("data-color-id", colorId!);
		}
		svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(node.x, node.y), 0);
		StateCorners? t11056_p = null;
		double? stateRadius = (((style.cornerRadius == null) && ((t11056_p = style.stateCorners) != null)) && FlowchartRenderer.hasClass(node.classes, "statediagram-state")) ? t11056_p!.state : null;
		for (int i = 0; i < geometry!.elements.length; i++) {
			FlowchartRenderer.writeShapeElement(svg, geometry!.elements[i], style, style.cornerRadius, stateRadius);
		}
		if (style.sheen != null) {
			FlowchartEffects.writeSheen(svg, geometry!, style, svgId);
		}
		List<FlowLabelGroup>? groups = null;
		if ((groups = node.labelGroups) != null) {
			List<FlowLabelGroup> t11058_l = groups!;
			int t11059_n = t11058_l.length;
			for (int t11060_i = 0; t11060_i < t11059_n; t11060_i++) {
				FlowLabelGroup group = t11058_l[t11060_i];
				{
					svg.startElementSvgName(SvgName.G);
					svg.writeAttributeSvgNameString(SvgName.Class, group.class_);
					svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(group.x, group.y), 0);
					List<(FlowchartLabelBox, double)> t11061_l = group.labels;
					int t11062_n = t11061_l.length;
					for (int t11063_i = 0; t11063_i < t11062_n; t11063_i++) {
						(FlowchartLabelBox, double) t11064_e = t11061_l[t11063_i];
						FlowchartLabelBox box = t11064_e.$1;
						double y = t11064_e.$2;
						{
							svg.startElementSvgName(SvgName.G);
							svg.writeAttributeSvgNameString(SvgName.Class, "label");
							svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(0.0, y), 0);
							FlowchartRenderer.writeText(svg, box!, style, "nodeLabel", null, false);
							svg.endElement();
						}
					}
					svg.endElement();
				}
			}
		} else {
			List<(FlowchartLabelBox, double, double)>? labels = null;
			if ((labels = node.labels) != null) {
				svg.startElementSvgName(SvgName.G);
				svg.writeAttributeSvgNameString(SvgName.Class, "label");
				for (int i = 0; i < labels!.length; i++) {
					(FlowchartLabelBox, double, double) t11066_t = labels![i];
					FlowchartLabelBox? box = t11066_t.$1;
					double x = t11066_t.$2;
					double y = t11066_t.$3;
					svg.startElementSvgName(SvgName.G);
					svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(x, y), 0);
					FlowchartRenderer.writeText(svg, box!, style, "nodeLabel", null, false);
					svg.endElement();
				}
				svg.endElement();
			} else {
				FlowchartLabelBox? label = null;
				if (((label = node.label) != null) && (label!.hasText == true)) {
					svg.startElementSvgName(SvgName.G);
					svg.writeAttributeSvgNameString(SvgName.Class, "label");
					svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(geometry!.labelTranslate.x, geometry!.labelTranslate.y), 0);
					PictureLabelBackground? background = null;
					if (((background = style.pictureLabelBackground) != null) && (FlowchartRenderer.hasClass(node.classes, "icon-shape") || FlowchartRenderer.hasClass(node.classes, "image-shape"))) {
						FlowchartRenderer.writePictureLabelBackground(svg, label!, background!);
					}
					FlowchartRenderer.writeText(svg, label!, style, "nodeLabel", null, true);
					svg.endElement();
				}
			}
		}
		ShapeBounds? t11070_p;
		if ((t11070_p = geometry!.picture) != null) {
			if (pictures != null) {
				pictures!.write(svg, node, t11070_p!, style);
			}
		}
		svg.endElement();
		if (!node.isBackground) {
			svg.endLayer();
		}
	}

	static bool isOutline(String? classes) {
		return FlowchartRenderer.hasClass(classes, "label-container") || FlowchartRenderer.hasClass(classes, "outer-path");
	}

	static bool hasClass(String? classes, String name) {
		Uint16List t11071_a = chars(classes ?? "");
		int t11072_o = 0;
		int t11073_n = (classes ?? "").length;
		int t11074_c = 32;
		int t11075_s = 0;
		int t11076_e = CharSpan.splitEnd(t11071_a, t11072_o, t11073_n, t11075_s, t11074_c);
		for (; t11075_s <= t11073_n; t11075_s = t11076_e + 1, t11076_e = CharSpan.splitEnd(t11071_a, t11072_o, t11073_n, t11075_s, t11074_c)) {
			{
				if (CharSpan.sequenceEqual(chars(classes ?? ""), t11075_s, t11076_e - t11075_s, chars(name), 0, name.length)) {
					return true;
				}
			}
		}
		return false;
	}

	static void writeShapeElement(SvgWriter svg, ShapeElement element, FlowchartStyle style, double? cornerRadius, double? stateRadius) {
		RoughDrawable? drawable = null;
		if ((drawable = element.drawable) != null) {
			svg.startElementSvgName(SvgName.G);
			String? roughClass = null;
			if ((roughClass = element.class_) != null) {
				svg.writeAttributeSvgNameString(SvgName.Class, roughClass!);
			}
			ShapePoint? t11079_p;
			if ((t11079_p = element.translate) != null) {
				svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(t11079_p!.x, t11079_p!.y), 0);
			}
			List<(String, String)> t11080_l = element.attributes ?? (<(String, String)>[]);
			int t11081_n = t11080_l.length;
			for (int t11082_i = 0; t11082_i < t11081_n; t11082_i++) {
				(String, String) attribute = t11080_l[t11082_i];
				{
					String key = attribute.$1;
					String value = attribute.$2;
					if (!(((key == "fill") || (key == "stroke")) || (key == "stroke-width"))) {
						FlowchartRenderer.writeChecked(svg, key, value);
					}
				}
			}
			RoughElements.writePaths(svg, drawable!);
			List<ShapeElement> t11083_l = element.children ?? (<ShapeElement>[]);
			int t11084_n = t11083_l.length;
			for (int t11085_i = 0; t11085_i < t11084_n; t11085_i++) {
				ShapeElement child = t11083_l[t11085_i];
				{
					FlowchartRenderer.writeShapeElement(svg, child, style, null, null);
				}
			}
			svg.endElement();
			return;
		}
		RoughPaint? paint = null;
		if (((paint = element.roughjs) != null) && (!(((cornerRadius != null) && (element.kind == 0)) && FlowchartRenderer.isOutline(element.class_)))) {
			svg.startElementSvgName(SvgName.G);
			String? groupClass = null;
			if ((groupClass = element.class_) != null) {
				svg.writeAttributeSvgNameString(SvgName.Class, groupClass!);
			}
			ShapePoint? t11088_p;
			if ((t11088_p = element.translate) != null) {
				svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(t11088_p!.x, t11088_p!.y), 0);
			}
			List<ShapeElement> t11089_l = RoughOutline.paths(element, paint!);
			int t11090_n = t11089_l.length;
			for (int t11091_i = 0; t11091_i < t11090_n; t11091_i++) {
				ShapeElement path = t11089_l[t11091_i];
				{
					FlowchartRenderer.writeShapeElement(svg, path, style, null, null);
				}
			}
			svg.endElement();
			return;
		}
		int t11092_s = element.kind;
		if (t11092_s == 0) {
			svg.startElementSvgName(SvgName.Rect);
			svg.writeAttributeSvgNameDouble(SvgName.X, element.x);
			svg.writeAttributeSvgNameDouble(SvgName.Y, element.y);
			svg.writeAttributeSvgNameDouble(SvgName.Width, element.width);
			svg.writeAttributeSvgNameDouble(SvgName.Height, element.height);
			if ((stateRadius != null) && (FlowchartRenderer.hasClass(element.class_, "basic") || FlowchartRenderer.hasClass(element.class_, "title-state"))) {
				svg.writeAttributeStringDouble("rx", stateRadius!);
				svg.writeAttributeStringDouble("ry", stateRadius!);
			} else if (element.rx != 0.0) {
				svg.writeAttributeStringDouble("rx", element.rx);
				svg.writeAttributeStringDouble("ry", element.ry);
			} else if ((cornerRadius != null) && FlowchartRenderer.isOutline(element.class_)) {
				svg.writeAttributeStringDouble("rx", cornerRadius!);
				svg.writeAttributeStringDouble("ry", cornerRadius!);
			}
		} else if (t11092_s == 1) {
			svg.startElementString("polygon");
			svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(element.points!));
		} else if (t11092_s == 2) {
			svg.startElementSvgName(SvgName.Path);
			svg.writeAttributeSvgNameString(SvgName.D, element.pathData!);
		} else if (t11092_s == 3) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("r", element.rx);
		} else if (t11092_s == 4) {
			svg.startElementString("ellipse");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("rx", element.rx);
			svg.writeAttributeStringDouble("ry", element.ry);
		} else if (t11092_s == 5) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", element.x);
			svg.writeAttributeStringDouble("y1", element.y);
			svg.writeAttributeStringDouble("x2", element.width);
			svg.writeAttributeStringDouble("y2", element.height);
		} else if (t11092_s == 6) {
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", element.x);
			svg.writeAttributeStringDouble("y", element.y);
		} else if (t11092_s == 7) {
			svg.startElementString("g");
		} else {
			return;
		}
		String? cls = null;
		if ((cls = element.class_) != null) {
			svg.writeAttributeSvgNameString(SvgName.Class, cls!);
		}
		ShapePoint? t11094_p;
		if ((t11094_p = element.translate) != null) {
			svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(t11094_p!.x, t11094_p!.y), 0);
		}
		int t11095_p;
		if (((!((t11095_p = element.kind) == 7)) && (!(t11095_p == 6))) && (!element.unpainted)) {
			if (!FlowchartRenderer.sets(element, "fill")) {
				FlowchartRenderer.paintSvgWriterSvgNameString(svg, SvgName.Fill, style.nodeFill);
			}
			if (!FlowchartRenderer.sets(element, "stroke")) {
				FlowchartRenderer.paintSvgWriterSvgNameString(svg, SvgName.Stroke, style.nodeStroke);
			}
		}
		List<(String, String)>? attributes = null;
		if ((attributes = element.attributes) != null) {
			for (int i = 0; i < attributes!.length; i++) {
				FlowchartRenderer.writeChecked(svg, attributes![i].$1, attributes![i].$2);
			}
		}
		String? text = null;
		if ((element.kind == 6) && ((text = element.text) != null)) {
			svg.writeText(chars(text!), 0, text!.length);
		}
		List<ShapeElement> t11098_l = element.children ?? (<ShapeElement>[]);
		int t11099_n = t11098_l.length;
		for (int t11100_i = 0; t11100_i < t11099_n; t11100_i++) {
			ShapeElement child = t11098_l[t11100_i];
			{
				FlowchartRenderer.writeShapeElement(svg, child, style, null, stateRadius);
			}
		}
		svg.endElement();
	}

	static void writeText(SvgWriter svg, FlowchartLabelBox label, FlowchartStyle style, String cls, double? fontSize, bool atShapeOrigin) {
		if (!label.hasText) {
			return;
		}
		double size = fontSize ?? (label.fontSize ?? style.fontSize);
		svg.startElementSvgName(SvgName.TextElement);
		svg.writeAttributeSvgNameString(SvgName.Class, cls);
		svg.writeAttributeSvgNameString(SvgName.TextAnchor, label.alignStart ? "start" : "middle");
		svg.writeAttributeSvgNameDouble(SvgName.FontSize, size);
		if (label.underline) {
			svg.writeAttributeStringString("text-decoration", "underline");
		}
		FlowchartRenderer.paintSvgWriterSvgNameString(svg, SvgName.Fill, style.textColor);
		svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		bool svgText = (!label.html) && ((atShapeOrigin && (!label.alignStart)) || label.atTextOrigin);
		double left = atShapeOrigin ? label.x : 0.0;
		double baseline = svgText ? size : ((label.inset + (label.lineHeight / 2.0)) + (size * 0.35));
		for (int i = 0; i < label.lines.length; i++) {
			List<LabelRun> line = label.lines[i];
			bool placed = false;
			for (int j = 0; j < line.length; j++) {
				LabelRun run = line[j];
				if (run.text.length == 0) {
					continue;
				}
				svg.startElementSvgName(SvgName.Tspan);
				if (!placed) {
					svg.writeAttributeSvgNameDouble(SvgName.X, left + (label.alignStart ? 0.0 : ((label.width / 2.0) + ((label.lineShifts == null) ? 0.0 : label.lineShifts![i]))));
					svg.writeAttributeSvgNameDouble(SvgName.Y, ((i.toDouble()) * label.lineHeight) + baseline);
					placed = true;
				}
				if (run.bold || label.runsSetStyle) {
					svg.writeAttributeStringString("font-weight", run.bold ? "bold" : "normal");
				}
				if (run.italic || label.runsSetStyle) {
					svg.writeAttributeStringString("font-style", run.italic ? "italic" : "normal");
				}
				svg.writeText(chars(run.text), 0, run.text.length);
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static bool sets(ShapeElement element, String name) {
		List<(String, String)>? attributes = null;
		if ((attributes = element.attributes) == null) {
			return false;
		}
		for (int i = 0; i < attributes!.length; i++) {
			if (attributes![i].$1 == name) {
				return true;
			}
		}
		return false;
	}

	static String withStyleClass(String classes, String? styleClass) {
		return (styleClass == null) ? classes : "${classes} ${styleClass!}";
	}

	static void paintSvgWriterStringString(SvgWriter svg, String name, String? value) {
		FlowchartRenderer.paintSvgWriterSvgNameString(svg, SvgName.of(name), value);
	}

	static void paintSvgWriterSvgNameString(SvgWriter svg, SvgName name, String? value) {
		if ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			svg.writeAttributeSvgNameString(name, value!);
		}
	}

	static void writeChecked(SvgWriter svg, String name, String value) {
		SvgName svgName = SvgName.of(name);
		if ((svgName.isWriterAttribute || svgName.isDataOrAria) && SvgValues.isAllowedValueSvgValueGrammarCharSpan(svgName.grammar, chars(value), 0, value.length)) {
			svg.writeAttributeSvgNameString(svgName, value);
		}
	}

	static SvgTranslate translate(double x, double y) {
		return SvgTranslate.ofDoubleDoubleString(x, y, ", ");
	}
}
