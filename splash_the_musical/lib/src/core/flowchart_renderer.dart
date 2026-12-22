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
		List<(String, String, int)?> t10981_l = <(String, String, int)?>[("-drop-shadow", "130%", 4), ("-drop-shadow-small", "150%", 2)];
		int t10982_n = t10981_l.length;
		for (int t10983_i = 0; t10983_i < t10982_n; t10983_i++) {
			(String, String, int) t10984_e = t10981_l[t10983_i]!;
			String suffix = t10984_e.$1;
			String size = t10984_e.$2;
			int offset = t10984_e.$3;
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
		(String?, String?)? t10985_p;
		if ((t10985_p = style.gradient) == null) {
			return;
		}
		svg.startElementString("linearGradient");
		svg.writeAttributeStringString("id", "${svgId}-gradient");
		svg.writeAttributeStringString("gradientUnits", "objectBoundingBox");
		svg.writeAttributeStringString("x1", "0%");
		svg.writeAttributeStringString("y1", "0%");
		svg.writeAttributeStringString("x2", "100%");
		svg.writeAttributeStringString("y2", "0%");
		List<(String, String?)?> t10986_l = <(String, String?)?>[("0%", t10985_p!.$1), ("100%", t10985_p!.$2)];
		int t10987_n = t10986_l.length;
		for (int t10988_i = 0; t10988_i < t10987_n; t10988_i++) {
			(String, String?) t10989_e = t10986_l[t10988_i]!;
			String offset = t10989_e.$1;
			String? color = t10989_e.$2;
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
			List<FlowchartEdgeDrawing> t10990_l = drawing.edges;
			int t10991_n = t10990_l.length;
			for (int t10992_i = 0; t10992_i < t10991_n; t10992_i++) {
				FlowchartEdgeDrawing edge = t10990_l[t10992_i];
				{
					List<ColoredMarker> colored = edge.coloredMarkers;
					for (int i = 0; i < colored.length; i++) {
						if ((seen[0] = seen[0] ?? (<String>{})).add(colored[i].id)) {
							markers.add(colored[i]);
						}
					}
				}
			}
			List<FlowchartNodeDrawing> t10993_l = drawing.nodes;
			int t10994_n = t10993_l.length;
			for (int t10995_i = 0; t10995_i < t10994_n; t10995_i++) {
				FlowchartNodeDrawing node = t10993_l[t10995_i];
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
		List<MarkerDefinition> t10997_l = FlowchartRenderer.setMarkers(style);
		int t10998_n = t10997_l.length;
		for (int t10999_i = 0; t10999_i < t10998_n; t10999_i++) {
			MarkerDefinition marker = t10997_l[t10999_i];
			{
				definitions[EdgeMarkers.id(svgId, style.diagramType, marker)] = marker;
			}
		}
		List<ColoredMarker> t11000_l = colored;
		int t11001_n = t11000_l.length;
		for (int t11002_i = 0; t11002_i < t11001_n; t11002_i++) {
			ColoredMarker copy = t11000_l[t11002_i];
			{
				List<MarkerDefinition?> marker = List<MarkerDefinition?>.filled(1, null);
				if (dictionaryTryGetValue<String, MarkerDefinition>(definitions, copy.baseId, marker, null)) {
					FlowchartRenderer.writeMarker(svg, marker[0]!, copy.id, style, copy);
				}
			}
		}
	}

	static void writeSetMarkers(SvgWriter svg, String svgId, FlowchartStyle style) {
		List<MarkerDefinition> t11003_l = FlowchartRenderer.setMarkers(style);
		int t11004_n = t11003_l.length;
		for (int t11005_i = 0; t11005_i < t11004_n; t11005_i++) {
			MarkerDefinition marker = t11003_l[t11005_i];
			{
				FlowchartRenderer.writeMarker(svg, marker, EdgeMarkers.id(svgId, style.diagramType, marker), style, null);
			}
		}
	}

	static List<MarkerDefinition> setMarkers(FlowchartStyle style) {
		List<MarkerDefinition> markers = <MarkerDefinition>[];
		List<String> t11006_l = EdgeMarkers.setsFor(style.markers, style.look == "neo");
		int t11007_n = t11006_l.length;
		for (int t11008_i = 0; t11008_i < t11007_n; t11008_i++) {
			String name = t11006_l[t11008_i];
			{
				MarkerSet? set = null;
				if ((set = EdgeMarkers.findSet(name)) != null) {
					List<MarkerDefinition> t11010_l = set!.markers;
					int t11011_n = t11010_l.length;
					for (int t11012_i = 0; t11012_i < t11011_n; t11012_i++) {
						MarkerDefinition marker = t11010_l[t11012_i];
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
		List<MarkerElement> t11014_l = marker.children;
		int t11015_n = t11014_l.length;
		for (int t11016_i = 0; t11016_i < t11015_n; t11016_i++) {
			MarkerElement child = t11014_l[t11016_i];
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
		String t11017_p;
		FlowchartRenderer.writeMarkerAttributes(svg, element.attributes, style, ((((t11017_p = element.tag) == "path") || (t11017_p == "circle")) || (t11017_p == "line")) ? color : null);
		List<MarkerElement> t11018_l = element.children;
		int t11019_n = t11018_l.length;
		for (int t11020_i = 0; t11020_i < t11019_n; t11020_i++) {
			MarkerElement child = t11018_l[t11020_i];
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
			List<MarkerAttribute> t11021_l = attributes;
			int t11022_n = t11021_l.length;
			for (int t11023_i = 0; t11023_i < t11022_n; t11023_i++) {
				MarkerAttribute attribute = t11021_l[t11023_i];
				{
					if ((attribute.name == name) && (attribute.isStyle || (!((attribute.name == "stroke") || (color.fill && (attribute.name == "fill")))))) {
						return true;
					}
				}
			}
			return false;
		}
		List<bool> t11024_a = List<bool>.of([true, false], growable: false);
		int t11025_o = 0;
		int t11026_n = 2;
		for (int t11027_i = 0; t11027_i < t11026_n; t11027_i++) {
			bool styles = t11024_a[t11025_o + t11027_i];
			{
				for (int i = 0; i < attributes.length; i++) {
					MarkerAttribute attribute = attributes[i];
					if (((attribute.isStyle != styles) || written(attributes, i, styles)) || (((!attribute.isStyle) && (color != null)) && ((attribute.name == "stroke") || (color!.fill && (attribute.name == "fill"))))) {
						continue;
					}
					int t11028_s;
					String value = ((t11028_s = attribute.theme) == 2) ? (style.nodeFill ?? attribute.value) : ((t11028_s == 3) ? (style.lineColor ?? attribute.value) : ((t11028_s == 1) ? (style.markerStrokeWidth ?? attribute.value) : attribute.value));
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
		List<FlowchartClusterDrawing> t11029_l = drawing.clusters;
		int t11030_n = t11029_l.length;
		for (int t11031_i = 0; t11031_i < t11030_n; t11031_i++) {
			FlowchartClusterDrawing cluster = t11029_l[t11031_i];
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
		List<FlowchartEdgeDrawing> t11032_l = drawing.edges;
		int t11033_n = t11032_l.length;
		for (int t11034_i = 0; t11034_i < t11033_n; t11034_i++) {
			FlowchartEdgeDrawing edge = t11032_l[t11034_i];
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
		List<FlowchartEdgeDrawing> t11035_l = drawing.edges;
		int t11036_n = t11035_l.length;
		for (int t11037_i = 0; t11037_i < t11036_n; t11037_i++) {
			FlowchartEdgeDrawing edge = t11035_l[t11037_i];
			{
				checkpoint.check(0, 0);
				FlowchartLabelBox? t11038_p;
				bool animated = ((((t11038_p = edge.label) != null) && (t11038_p!.hasText == true)) || FlowchartRenderer.terminalHasText(edge)) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(edge.id, 0));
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
		List<FlowchartNodeDrawing> t11041_l = drawing.backgrounds;
		int t11042_n = t11041_l.length;
		for (int t11043_i = 0; t11043_i < t11042_n; t11043_i++) {
			FlowchartNodeDrawing background = t11041_l[t11043_i];
			{
				FlowchartRenderer.writeNode(svg, background, svgId, style, pictures, checkpoint, null, null, null, null);
			}
		}
		List<FlowchartNodeDrawing> t11044_l = drawing.nodes;
		int t11045_n = t11044_l.length;
		for (int t11046_i = 0; t11046_i < t11045_n; t11046_i++) {
			FlowchartNodeDrawing node = t11044_l[t11046_i];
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
		List<FlowchartNodeDrawing> t11053_l = drawing.nodes;
		int t11054_n = t11053_l.length;
		for (int t11055_i = 0; t11055_i < t11054_n; t11055_i++) {
			FlowchartNodeDrawing node = t11053_l[t11055_i];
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
		List<FlowchartEdgeDrawing> t11059_l = drawing.edges;
		int t11060_n = t11059_l.length;
		for (int t11061_i = 0; t11061_i < t11060_n; t11061_i++) {
			FlowchartEdgeDrawing edge = t11059_l[t11061_i];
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
		List<FlowchartEdgeDrawing> t11062_l = drawing.edges;
		int t11063_n = t11062_l.length;
		for (int t11064_i = 0; t11064_i < t11063_n; t11064_i++) {
			FlowchartEdgeDrawing edge = t11062_l[t11064_i];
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
		List<FlowchartNodeDrawing> t11068_l = drawing.nodes;
		int t11069_n = t11068_l.length;
		for (int t11070_i = 0; t11070_i < t11069_n; t11070_i++) {
			FlowchartNodeDrawing node = t11068_l[t11070_i];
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
		List<FlowchartTerminalLabel> t11074_l = edge.terminals;
		int t11075_n = t11074_l.length;
		for (int t11076_i = 0; t11076_i < t11075_n; t11076_i++) {
			FlowchartTerminalLabel terminal = t11074_l[t11076_i];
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
		int t11077_s;
		return ((t11077_s = element.kind) == 0) ? (AnimationTarget.ofStringStringStringDouble(style.nodeFill, style.nodeStroke, null, 1.0)) : ((t11077_s == 1) ? (AnimationTarget.ofStringStringStringDouble(style.clusterFill, style.clusterStroke, null, 1.0)) : (((edge = FlowchartRenderer.edgeOf(root, element.id)) != null) ? (AnimationTarget.ofStringStringStringDouble(null, edge!.strokePaint ?? style.lineColor, edge!.pathData, edge!.invisible ? 0.0 : (edge!.thick ? 3.5 : 1.0))) : (AnimationTarget.ofStringStringStringDouble(null, style.lineColor, null, 1.0))));
	}

	static FlowchartEdgeDrawing? edgeOf(FlowchartDrawing drawing, String id) {
		List<FlowchartEdgeDrawing> t11079_l = drawing.edges;
		int t11080_n = t11079_l.length;
		for (int t11081_i = 0; t11081_i < t11080_n; t11081_i++) {
			FlowchartEdgeDrawing edge = t11079_l[t11081_i];
			{
				if (edge.id == id) {
					return edge;
				}
			}
		}
		List<FlowchartNodeDrawing> t11082_l = drawing.nodes;
		int t11083_n = t11082_l.length;
		for (int t11084_i = 0; t11084_i < t11083_n; t11084_i++) {
			FlowchartNodeDrawing node = t11082_l[t11084_i];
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
		int t11087_s = element.kind;
		if (t11087_s == 0) {
			List<FlowchartNodeDrawing> t11088_l = drawing.nodes;
			int t11089_n = t11088_l.length;
			for (int t11090_i = 0; t11090_i < t11089_n; t11090_i++) {
				FlowchartNodeDrawing node = t11088_l[t11090_i];
				{
					ShapeGeometry? geometry = null;
					if (((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && ((geometry = node.geometry) != null)) && (node.id == element.id)) {
						ShapeBounds box = geometry!.bounds.offset(ShapePoint.ofDoubleDouble(node.x + dx, node.y + dy));
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
					}
				}
			}
		} else if (t11087_s == 1) {
			List<FlowchartClusterDrawing> t11094_l = drawing.clusters;
			int t11095_n = t11094_l.length;
			for (int t11096_i = 0; t11096_i < t11095_n; t11096_i++) {
				FlowchartClusterDrawing cluster = t11094_l[t11096_i];
				{
					if (cluster.id == element.id) {
						ShapeBounds box = (ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, cluster.y, cluster.x + cluster.width, cluster.y + cluster.height)).offset(offset);
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
					}
				}
			}
			List<FlowchartNodeDrawing> t11097_l = drawing.nodes;
			int t11098_n = t11097_l.length;
			for (int t11099_i = 0; t11099_i < t11098_n; t11099_i++) {
				FlowchartNodeDrawing node = t11097_l[t11099_i];
				{
					FlowchartDrawing? extracted = null;
					ShapeBounds t11101_p = ShapeBounds();
					if ((((extracted = node.subgraph) != null) && (node.id == element.id)) && ((t11101_p = extracted!.bounds()).isEmpty == false)) {
						ShapeBounds box = t11101_p.offset(ShapePoint.ofDoubleDouble(node.x + dx, node.y + dy));
						return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
					}
				}
			}
		} else {
			List<FlowchartEdgeDrawing> t11103_l = drawing.edges;
			int t11104_n = t11103_l.length;
			for (int t11105_i = 0; t11105_i < t11104_n; t11105_i++) {
				FlowchartEdgeDrawing edge = t11103_l[t11105_i];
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
						PathPoint? t11109_p = null;
						if (((sampler = PathSampler.read(edge.pathData)) != null) && ((t11109_p = sampler!.pointAtLength(sampler!.totalLength / 2.0)) != null)) {
							anchor = ShapeBounds.ofDoubleDoubleDoubleDouble(t11109_p!.x, t11109_p!.y, t11109_p!.x, t11109_p!.y);
						} else {
							anchor = box;
						}
					}
					return box.isEmpty ? null : (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box.offset(offset), anchor.offset(offset), null));
				}
			}
		}
		List<FlowchartNodeDrawing> t11110_l = drawing.nodes;
		int t11111_n = t11110_l.length;
		for (int t11112_i = 0; t11112_i < t11111_n; t11112_i++) {
			FlowchartNodeDrawing node = t11110_l[t11112_i];
			{
				FlowchartDrawing? subgraph = null;
				AttentionPlace? t11114_p = null;
				if (((subgraph = node.subgraph) != null) && ((t11114_p = FlowchartRenderer.placeOf(subgraph!, element, dx + node.x, dy + node.y)) != null)) {
					return t11114_p!;
				}
			}
		}
		return null;
	}

	static void renderBlock(FlowchartDrawing drawing, FlowchartStyle style, SvgWriter svg, String svgId, Checkpoint checkpoint, MermaidStyles? styles, String edgeIdPrefix, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		void writeBlockEdgeLabel(FlowchartEdgeDrawing edge, String id) {
			FlowchartLabelBox? t11115_p = null;
			bool animated = ((animation != null) && ((((t11115_p = edge.label) != null) && (t11115_p!.hasText == true)) || FlowchartRenderer.terminalHasText(edge))) && FlowchartRenderer.startAnimated(svg, animation!.classOf(id, 0));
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
		List<FlowchartNodeDrawing> t11119_l = drawing.nodes;
		int t11120_n = t11119_l.length;
		for (int t11121_i = 0; t11121_i < t11120_n; t11121_i++) {
			FlowchartNodeDrawing node = t11119_l[t11121_i];
			{
				checkpoint.check(0, 0);
				bool animated = ((((node != null) && (node.subgraph == null)) && (node.isDummy == false)) && (node.geometry != null)) && FlowchartRenderer.startAnimated(svg, (animation == null) ? null : animation!.classOf(node.id, 0));
				FlowchartRenderer.writeNode(svg, node, svgId, style, null, checkpoint, null, null, null, null);
				FlowchartRenderer.endAnimated(svg, animated);
			}
		}
		EdgeLabelBackground? t11125_p;
		bool labelsLast = ((t11125_p = style.edgeLabelBackground) != null) && (t11125_p!.opaque == true);
		bool named = (((animation != null) || (states != null)) || (messages != null)) || svg.recordsLayers;
		List<FlowchartEdgeDrawing> t11127_l = drawing.edges;
		int t11128_n = t11127_l.length;
		for (int t11129_i = 0; t11129_i < t11128_n; t11129_i++) {
			FlowchartEdgeDrawing edge = t11127_l[t11129_i];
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
			List<FlowchartEdgeDrawing> t11130_l = drawing.edges;
			int t11131_n = t11130_l.length;
			for (int t11132_i = 0; t11132_i < t11131_n; t11132_i++) {
				FlowchartEdgeDrawing edge = t11130_l[t11132_i];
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
		List<FlowchartTerminalLabel> t11133_l = edge.terminals;
		int t11134_n = t11133_l.length;
		for (int t11135_i = 0; t11135_i < t11134_n; t11135_i++) {
			FlowchartTerminalLabel terminal = t11133_l[t11135_i];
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

	static void writeLabelBox(SvgWriter svg, FlowchartLabelBox label, String paint) {
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "labelBkg");
		SvgValueHandler t11144_h = SvgValueHandler.ofIntIntSvgWriter(9, 2, svg);
		t11144_h.appendLiteral("M0,0H");
		t11144_h.appendFormattedDouble(label.width);
		t11144_h.appendLiteral("V");
		t11144_h.appendFormattedDouble(label.height);
		t11144_h.appendLiteral("H0Z");
		svg.writeAttributeStringSvgValueHandler("d", t11144_h);
		FlowchartRenderer.paintSvgWriterStringString(svg, "fill", paint);
		svg.endElement();
	}

	static void writeCluster(SvgWriter svg, FlowchartClusterDrawing cluster, String svgId, FlowchartStyle style) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", FlowchartRenderer.withStyleClass(cluster.classes, cluster.styleClass));
		SvgValueHandler t11145_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t11145_h.appendFormattedString(svgId);
		t11145_h.appendLiteral("-");
		t11145_h.appendFormattedString(cluster.domId);
		svg.writeAttributeStringSvgValueHandler("id", t11145_h);
		String t11146_p;
		if ((((t11146_p = cluster.shape) == "rect") || (t11146_p == "roundedWithTitle")) || (t11146_p == "swimlane")) {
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
			SvgValueHandler t11149_h = SvgValueHandler.ofIntIntSvgWriter(39, 4, svg);
			t11149_h.appendLiteral("translate(");
			t11149_h.appendFormattedDouble(cluster.labelX);
			t11149_h.appendLiteral(", ");
			t11149_h.appendFormattedDouble(cluster.labelY);
			t11149_h.appendLiteral(") rotate(-90) translate(");
			t11149_h.appendFormattedDouble((-cluster.label.width) / 2.0);
			t11149_h.appendLiteral(", ");
			t11149_h.appendFormattedDouble((-cluster.label.height) / 2.0);
			t11149_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t11149_h);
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
		SwimlaneBand? t11150_p;
		if ((t11150_p = cluster.laneBody) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringString("class", "swimlane-body");
			svg.writeAttributeStringDouble("x", t11150_p!.x);
			svg.writeAttributeStringDouble("y", t11150_p!.y);
			svg.writeAttributeStringDouble("width", t11150_p!.width);
			svg.writeAttributeStringDouble("height", t11150_p!.height);
			svg.writeAttributeStringString("fill", "none");
			FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.clusterStroke);
			svg.endElement();
		}
		SwimlaneBand? t11151_p;
		if ((t11151_p = cluster.laneTitle) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringString("class", "swimlane-title");
			svg.writeAttributeStringDouble("x", t11151_p!.x);
			svg.writeAttributeStringDouble("y", t11151_p!.y);
			svg.writeAttributeStringDouble("width", t11151_p!.width);
			svg.writeAttributeStringDouble("height", t11151_p!.height);
			FlowchartRenderer.paintSvgWriterStringString(svg, "fill", style.clusterFill);
			FlowchartRenderer.paintSvgWriterStringString(svg, "stroke", style.clusterStroke);
			svg.endElement();
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cluster-label swimlane-label");
		if (cluster.labelTurned) {
			SvgValueHandler t11152_h = SvgValueHandler.ofIntIntSvgWriter(39, 4, svg);
			t11152_h.appendLiteral("translate(");
			t11152_h.appendFormattedDouble(cluster.labelX);
			t11152_h.appendLiteral(", ");
			t11152_h.appendFormattedDouble(cluster.labelY);
			t11152_h.appendLiteral(") rotate(-90) translate(");
			t11152_h.appendFormattedDouble((-cluster.label.width) / 2.0);
			t11152_h.appendLiteral(", ");
			t11152_h.appendFormattedDouble((-cluster.label.height) / 2.0);
			t11152_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t11152_h);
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
		(double, double)? t11153_p;
		if ((t11153_p = cluster.inner) != null) {
			svg.startElementString("rect");
			svg.writeAttributeStringString("class", "inner");
			svg.writeAttributeStringDouble("x", cluster.x);
			svg.writeAttributeStringDouble("y", t11153_p!.$1);
			svg.writeAttributeStringDouble("width", cluster.width);
			svg.writeAttributeStringDouble("height", t11153_p!.$2);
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
		SvgValueHandler t11154_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t11154_h.appendFormattedString(svgId);
		t11154_h.appendLiteral("-");
		t11154_h.appendFormattedString(edge.id);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Id, t11154_h);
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
		SvgValueHandler t11159_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t11159_h.appendFormattedDouble(step.duration);
		t11159_h.appendLiteral("s");
		svg.writeAttributeStringSvgValueHandler("dur", t11159_h);
		SvgValueHandler t11160_h = SvgValueHandler.ofIntIntSvgWriter(8, 3, svg);
		t11160_h.appendFormattedDouble(step.begin);
		t11160_h.appendLiteral("s;");
		t11160_h.appendFormattedString(motionId);
		t11160_h.appendLiteral(".end+");
		t11160_h.appendFormattedDouble(step.gap);
		t11160_h.appendLiteral("s");
		svg.writeAttributeStringSvgValueHandler("begin", t11160_h);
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
		SvgValueHandler t11161_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t11161_h.appendFormattedDouble(duration);
		t11161_h.appendLiteral("s");
		svg.writeAttributeStringSvgValueHandler("dur", t11161_h);
		svg.writeAttributeStringString("begin", "${motionId}.begin");
		svg.writeAttributeSvgNameString(SvgName.Fill, "remove");
		svg.endElement();
	}

	static String animationId(String value) {
		int t11162_b = value.length + 5;
		StringBuffer id = StringBuffer("step_" ?? "");
		String t11163_t = value;
		int t11164_i = 0;
		while (t11164_i < t11163_t.length) {
			Rune rune = Rune.enumeratedAt(t11163_t, t11164_i);
			t11164_i = t11164_i + rune.utf16SequenceLength;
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
			int t11165_p;
			while ((at[0] < text_n) && (CharIsAscii.isAsciiDigit(text_a[text_o + at[0]]) || ((((t11165_p = text_a[text_o + at[0]]) == 46) || (t11165_p == 101)) || (t11165_p == 69)))) {
				at[0]++;
			}
			return ((at[0] == digits) ? 0 : (text_o + start)) * 67108864 + ((at[0] == digits) ? 0 : (at[0] - start));
		}
		Uint16List t11166_a = chars(pathData);
		int t11167_p = CharSpan.trimCharSpan(t11166_a, 0, pathData.length);
		int t11168_o = t11167_p ~/ 67108864;
		int t11169_n = t11167_p % 67108864;
		Uint16List data_a = t11166_a;
		int data_o = t11168_o;
		int data_n = t11169_n;
		int t11170_p = 0;
		if ((data_n == 0) || (!(((t11170_p = data_a[data_o]) == 77) || (t11170_p == 109)))) {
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
		List<FlowchartEdgeDrawing> t11171_l = drawing.edges;
		int t11172_n = t11171_l.length;
		for (int t11173_i = 0; t11173_i < t11172_n; t11173_i++) {
			FlowchartEdgeDrawing edge = t11171_l[t11173_i];
			{
				FlowchartStepBadge? badge = null;
				FlowchartEdgeStep? step = null;
				if (((badge = edge.badge) == null) || ((step = edge.step) == null)) {
					continue;
				}
				svg.startElementSvgName(SvgName.G);
				svg.writeAttributeSvgNameString(SvgName.Class, "edge-step-badge");
				SvgValueHandler t11176_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
				t11176_h.appendLiteral("translate(");
				t11176_h.appendFormattedDouble(badge!.x);
				t11176_h.appendLiteral(",");
				t11176_h.appendFormattedDouble(badge!.y);
				t11176_h.appendLiteral(")");
				svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t11176_h);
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
				Uint16List t11177_a = chars(step!.step.toString());
				svg.writeText(t11177_a, 0, t11177_a.length);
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
			SvgValueHandler t11179_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
			t11179_h.appendFormattedString(svgId);
			t11179_h.appendLiteral("-");
			t11179_h.appendFormattedString(node.domId);
			svg.writeAttributeStringSvgValueHandler("id", t11179_h);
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
		SvgValueHandler t11181_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t11181_h.appendFormattedString(svgId);
		t11181_h.appendLiteral("-");
		t11181_h.appendFormattedString(node.domId);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Id, t11181_h);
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
		StateCorners? t11183_p = null;
		double? stateRadius = (((style.cornerRadius == null) && ((t11183_p = style.stateCorners) != null)) && FlowchartRenderer.hasClass(node.classes, "statediagram-state")) ? t11183_p!.state : null;
		for (int i = 0; i < geometry!.elements.length; i++) {
			FlowchartRenderer.writeShapeElement(svg, geometry!.elements[i], style, style.cornerRadius, stateRadius);
		}
		if (style.sheen != null) {
			FlowchartEffects.writeSheen(svg, geometry!, style, svgId);
		}
		List<FlowLabelGroup>? groups = null;
		if ((groups = node.labelGroups) != null) {
			List<FlowLabelGroup> t11185_l = groups!;
			int t11186_n = t11185_l.length;
			for (int t11187_i = 0; t11187_i < t11186_n; t11187_i++) {
				FlowLabelGroup group = t11185_l[t11187_i];
				{
					svg.startElementSvgName(SvgName.G);
					svg.writeAttributeSvgNameString(SvgName.Class, group.class_);
					svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(group.x, group.y), 0);
					List<(FlowchartLabelBox, double)> t11188_l = group.labels;
					int t11189_n = t11188_l.length;
					for (int t11190_i = 0; t11190_i < t11189_n; t11190_i++) {
						(FlowchartLabelBox, double) t11191_e = t11188_l[t11190_i];
						FlowchartLabelBox box = t11191_e.$1;
						double y = t11191_e.$2;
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
					(FlowchartLabelBox, double, double) t11193_t = labels![i];
					FlowchartLabelBox? box = t11193_t.$1;
					double x = t11193_t.$2;
					double y = t11193_t.$3;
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
		ShapeBounds? t11197_p;
		if ((t11197_p = geometry!.picture) != null) {
			if (pictures != null) {
				pictures!.write(svg, node, t11197_p!, style);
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
		Uint16List t11198_a = chars(classes ?? "");
		int t11199_o = 0;
		int t11200_n = (classes ?? "").length;
		int t11201_c = 32;
		int t11202_s = 0;
		int t11203_e = CharSpan.splitEnd(t11198_a, t11199_o, t11200_n, t11202_s, t11201_c);
		for (; t11202_s <= t11200_n; t11202_s = t11203_e + 1, t11203_e = CharSpan.splitEnd(t11198_a, t11199_o, t11200_n, t11202_s, t11201_c)) {
			{
				if (CharSpan.sequenceEqual(chars(classes ?? ""), t11202_s, t11203_e - t11202_s, chars(name), 0, name.length)) {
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
			ShapePoint? t11206_p;
			if ((t11206_p = element.translate) != null) {
				svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(t11206_p!.x, t11206_p!.y), 0);
			}
			List<(String, String)> t11207_l = element.attributes ?? (<(String, String)>[]);
			int t11208_n = t11207_l.length;
			for (int t11209_i = 0; t11209_i < t11208_n; t11209_i++) {
				(String, String) attribute = t11207_l[t11209_i];
				{
					String key = attribute.$1;
					String value = attribute.$2;
					if (!(((key == "fill") || (key == "stroke")) || (key == "stroke-width"))) {
						FlowchartRenderer.writeChecked(svg, key, value);
					}
				}
			}
			RoughElements.writePaths(svg, drawable!);
			List<ShapeElement> t11210_l = element.children ?? (<ShapeElement>[]);
			int t11211_n = t11210_l.length;
			for (int t11212_i = 0; t11212_i < t11211_n; t11212_i++) {
				ShapeElement child = t11210_l[t11212_i];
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
			ShapePoint? t11215_p;
			if ((t11215_p = element.translate) != null) {
				svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(t11215_p!.x, t11215_p!.y), 0);
			}
			List<ShapeElement> t11216_l = RoughOutline.paths(element, paint!);
			int t11217_n = t11216_l.length;
			for (int t11218_i = 0; t11218_i < t11217_n; t11218_i++) {
				ShapeElement path = t11216_l[t11218_i];
				{
					FlowchartRenderer.writeShapeElement(svg, path, style, null, null);
				}
			}
			svg.endElement();
			return;
		}
		int t11219_s = element.kind;
		if (t11219_s == 0) {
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
		} else if (t11219_s == 1) {
			svg.startElementString("polygon");
			svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(element.points!));
		} else if (t11219_s == 2) {
			svg.startElementSvgName(SvgName.Path);
			svg.writeAttributeSvgNameString(SvgName.D, element.pathData!);
		} else if (t11219_s == 3) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("r", element.rx);
		} else if (t11219_s == 4) {
			svg.startElementString("ellipse");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("rx", element.rx);
			svg.writeAttributeStringDouble("ry", element.ry);
		} else if (t11219_s == 5) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", element.x);
			svg.writeAttributeStringDouble("y1", element.y);
			svg.writeAttributeStringDouble("x2", element.width);
			svg.writeAttributeStringDouble("y2", element.height);
		} else if (t11219_s == 6) {
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", element.x);
			svg.writeAttributeStringDouble("y", element.y);
		} else if (t11219_s == 7) {
			svg.startElementString("g");
		} else {
			return;
		}
		String? cls = null;
		if ((cls = element.class_) != null) {
			svg.writeAttributeSvgNameString(SvgName.Class, cls!);
		}
		ShapePoint? t11221_p;
		if ((t11221_p = element.translate) != null) {
			svg.writeAttributeSvgNameTInt<SvgTranslate>(SvgName.Transform, FlowchartRenderer.translate(t11221_p!.x, t11221_p!.y), 0);
		}
		int t11222_p;
		if (((!((t11222_p = element.kind) == 7)) && (!(t11222_p == 6))) && (!element.unpainted)) {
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
		List<ShapeElement> t11225_l = element.children ?? (<ShapeElement>[]);
		int t11226_n = t11225_l.length;
		for (int t11227_i = 0; t11227_i < t11226_n; t11227_i++) {
			ShapeElement child = t11225_l[t11227_i];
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
