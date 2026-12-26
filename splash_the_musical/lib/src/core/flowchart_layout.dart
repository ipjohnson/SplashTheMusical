// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLayout extends DiagramLayout {
	late List<StyleClass> _classes;
	late List<CssRule> _elementRules;
	late final FlowchartDrawing root;
	FlowchartTitle? title = null;
	late final FlowchartStyle style;
	late final List<DagreInput> dagreInputs;

	FlowchartLayout(double width, double? height, SvgViewBox viewBox, FlowchartDrawing root, FlowchartTitle? title, FlowchartStyle style, List<DagreInput> dagreInputs, List<StyleClass> classes) : super(width, height) {
		this.viewBox = viewBox;
		this.root = root;
		this.title = title;
		this.style = style;
		this.dagreInputs = dagreInputs;
		this._classes = classes;
		this._elementRules = FlowchartStyles.elementRules(root);
	}

	@override
	List<StyleClass> get classes {
		return this._classes;
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}

	List<FlowchartBox> boxesBool(bool selfLoopSegments) {
		return FlowchartLayout.boxesOf(this.root, selfLoopSegments);
	}

	static List<FlowchartBox> boxesOf(FlowchartDrawing root, bool selfLoopSegments) {
		List<FlowchartBox> boxes = <FlowchartBox>[];
		List<(FlowchartEdgeDrawing, double, double)> edges = <(FlowchartEdgeDrawing, double, double)>[];
		FlowchartLayout.collect(root, 0.0, 0.0, boxes, edges);
		Map<String, int> used = <String, int>{};
		List<(FlowchartEdgeDrawing, double, double, int)> sorted = <(FlowchartEdgeDrawing, double, double, int)>[];
		for (int i = 0; i < edges.length; i++) {
			sorted.add((edges[i].$1, edges[i].$2, edges[i].$3, i));
		}
		sorted.sort(((FlowchartEdgeDrawing, double, double, int) a, (FlowchartEdgeDrawing, double, double, int) b) => (a.$1.index != b.$1.index) ? a.$1.index.compareTo(b.$1.index) : a.$4.compareTo(b.$4));
		List<(FlowchartEdgeDrawing, double, double, int)> t10251_l = sorted;
		int t10252_n = t10251_l.length;
		for (int t10253_i = 0; t10253_i < t10252_n; t10253_i++) {
			(FlowchartEdgeDrawing, double, double, int) t10254_e = t10251_l[t10253_i];
			FlowchartEdgeDrawing edge = t10254_e.$1;
			double dx = t10254_e.$2;
			double dy = t10254_e.$3;
			{
				if ((!selfLoopSegments) && edge!.id.contains("-cyclic-special-")) {
					continue;
				}
				String name = "${edge!.start} --> ${edge!.end}";
				int t10255_b = (dictionaryGetValueOrDefault<String, int>(used, name, 0)) + 1;
				used[name] = t10255_b;
				int count = t10255_b;
				String unique = (count > 1) ? "${name} #${count}" : name;
				if (!edge!.pathBounds.isEmpty) {
					boxes.add(FlowchartBox.ofStringStringDoubleDoubleDoubleDouble("edge", unique, edge!.pathBounds.minX + dx, edge!.pathBounds.minY + dy, edge!.pathBounds.width, edge!.pathBounds.height));
				}
				FlowchartLabelBox? label = null;
				if (((label = edge!.label) != null) && (label!.hasText == true)) {
					boxes.add(FlowchartBox.ofStringStringDoubleDoubleDoubleDouble("edge-label", unique, (edge!.labelX - (label!.width / 2.0)) + dx, (edge!.labelY - (label!.height / 2.0)) + dy, label!.width, label!.height));
				}
				FlowchartStepBadge? badge = null;
				if ((badge = edge!.badge) != null) {
					double R = 9.0;
					boxes.add(FlowchartBox.ofStringStringDoubleDoubleDoubleDouble("step-badge", unique, (badge!.x - 9.0) + dx, (badge!.y - 9.0) + dy, 18.0, 18.0));
				}
			}
		}
		return boxes;
	}

	static void collect(FlowchartDrawing drawing, double dx, double dy, List<FlowchartBox> boxes, List<(FlowchartEdgeDrawing, double, double)> edges) {
		List<FlowchartClusterDrawing> t10259_l = drawing.clusters;
		int t10260_n = t10259_l.length;
		for (int t10261_i = 0; t10261_i < t10260_n; t10261_i++) {
			FlowchartClusterDrawing cluster = t10259_l[t10261_i];
			{
				if (cluster.id == "__swimlane_default__") {
					continue;
				}
				ShapeBounds bounds = ((cluster.width > 0.0) && (cluster.height > 0.0)) ? (ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.x, cluster.y, cluster.x + cluster.width, cluster.y + cluster.height)) : ShapeBounds.none;
				if (cluster.label.hasText && (!cluster.labelTurned)) {
					bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.labelX, cluster.labelY, cluster.labelX + cluster.label.width, cluster.labelY + cluster.label.height));
				}
				if (!bounds.isEmpty) {
					boxes.add(FlowchartBox.ofStringStringDoubleDoubleDoubleDouble("group", cluster.id, bounds.minX + dx, bounds.minY + dy, bounds.width, bounds.height));
				}
			}
		}
		List<FlowchartEdgeDrawing> t10262_l = drawing.edges;
		int t10263_n = t10262_l.length;
		for (int t10264_i = 0; t10264_i < t10263_n; t10264_i++) {
			FlowchartEdgeDrawing edge = t10262_l[t10264_i];
			{
				edges.add((edge, dx, dy));
			}
		}
		List<FlowchartNodeDrawing> t10265_l = drawing.nodes;
		int t10266_n = t10265_l.length;
		for (int t10267_i = 0; t10267_i < t10266_n; t10267_i++) {
			FlowchartNodeDrawing node = t10265_l[t10267_i];
			{
				FlowchartDrawing? subgraph = null;
				if ((subgraph = node.subgraph) != null) {
					FlowchartLayout.collect(subgraph!, dx + node.x, dy + node.y, boxes, edges);
				} else {
					ShapeGeometry? geometry = null;
					if ((((geometry = node.geometry) != null) && (!node.isDummy)) && (!geometry!.bounds.isEmpty)) {
						ShapeBounds bounds = geometry!.bounds;
						boxes.add(FlowchartBox.ofStringStringDoubleDoubleDoubleDouble(node.isGroup ? "group" : "node", node.id, (bounds.minX + node.x) + dx, (bounds.minY + node.y) + dy, bounds.width, bounds.height));
					}
				}
			}
		}
	}
}
