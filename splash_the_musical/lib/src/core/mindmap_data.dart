// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MindmapData {
	static const int MaxSections = 12;

	static (List<MindmapLayoutNode>, List<FlowEdge>) get(MindmapDocument document, MermaidConfig config) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		List<MindmapLayoutNode> nodes = <MindmapLayoutNode>[];
		List<FlowEdge> edges = <FlowEdge>[];
		MindmapNode? root = null;
		if ((root = document.root) == null) {
			return (nodes, edges);
		}
		MindmapDiagramConfig mindmap = config.mindmap;
		double basePadding = mindmap.padding ?? 10.0;
		double maxNodeWidth = mindmap.maxNodeWidth ?? 200.0;
		bool byDepth = mindmap.colorBy == "depth";
		bool redux = InvariantCase.toLowerInvariantString(config.theme ?? "").contains("redux");
		Stack<(MindmapNode, int, int, int?, int, int)> stack_ = Stack<(MindmapNode, int, int, int?, int, int)>();
		stack_.push((root!, 0, 0, null, -1, 0));
		List<(MindmapNode, int, int, int?, int, int)?> item = List<(MindmapNode, int, int, int?, int, int)?>.filled(1, null);
		while (stack_.tryPop(item, null)) {
			(MindmapNode, int, int, int?, int, int) t13116_t = item[0]!;
			MindmapNode? node = t13116_t.$1;
			int level = t13116_t.$2;
			int depth = t13116_t.$3;
			int? section = t13116_t.$4;
			int parent = t13116_t.$5;
			int parentLevel = t13116_t.$6;
			int id = nodes.length;
			nodes.add(MindmapData.node(node!, id, level == 0, section, basePadding, maxNodeWidth, redux));
			if (parent >= 0) {
				edges.add(MindmapData.edge(parent, id, section, parentLevel, edges.length));
			}
			for (int i = node!.children.length - 1; i >= 0; i--) {
				MindmapNode child = node!.children[i];
				int childLevel = child.level ?? (level + 2);
				int? childSection = (level == 0) ? (i.remainder(11)) : section;
				if (byDepth) {
					childSection = depth.remainder(11);
				}
				stack_.push((child, childLevel, depth + 1, childSection, id, level));
			}
		}
		return (nodes, edges);
	}

	static MindmapLayoutNode node(MindmapNode node, int id, bool isRoot, int? section, double basePadding, double maxNodeWidth, bool redux) {
		int t13117_p;
		double padding = ((((t13117_p = node.shape) == 1) || (t13117_p == 2)) || (t13117_p == 6)) ? (basePadding * 2.0) : basePadding;
		double? width = maxNodeWidth;
		double? height = null;
		int t13118_s;
		String shape = ((t13118_s = node.shape) == 3) ? "mindmapCircle" : ((t13118_s == 2) ? "rect" : ((t13118_s == 1) ? "rounded" : ((t13118_s == 4) ? "cloud" : ((t13118_s == 5) ? "bang" : ((t13118_s == 6) ? "hexagon" : (redux ? "rounded" : "defaultMindmapNode"))))));
		if (shape == "rounded") {
			width = null;
			padding = 15.0;
		} else if (shape == "rect") {
			width = null;
			padding = 10.0;
		} else if (shape == "hexagon") {
			width = null;
			height = null;
		}
		String classes = "mindmap-node${isRoot ? " section-root section--1" : ((section != null) ? " section-${MindmapData.number(section!)}" : "")}";
		if (!((node.class_ ?? "").isEmpty)) {
			classes = "${classes}${" ${node.class_!}"}";
		}
		String key = MindmapData.number(id);
		FlowNode flowNode = FlowNode();
		flowNode.id = key;
		flowNode.domId = "node_${key}";
		flowNode.label = node.label;
		flowNode.labelType = 2;
		flowNode.shape = (shape == "rect") ? "squareRect" : ((shape == "rounded") ? "roundedRect" : shape);
		flowNode.padding = padding;
		flowNode.type = MindmapData.number(MindmapData.typeNumber(node.shape));
		flowNode.classes = classes;
		flowNode.centerLabel = true;
		return MindmapLayoutNode.ofFlowNodeNullableDoubleNullableDouble(flowNode, width, height);
	}

	static FlowEdge edge(int parent, int child, int? section, int parentLevel, int index) {
		String classes = "edge${(section != null) ? " section-edge-${MindmapData.number(section!)}" : ""} edge-depth-${MindmapData.number(parentLevel + 1)}";
		FlowEdge t13119_new = FlowEdge();
		t13119_new.id = "edge_${MindmapData.number(parent)}_${MindmapData.number(child)}";
		t13119_new.index = index;
		t13119_new.start = MindmapData.number(parent);
		t13119_new.end = MindmapData.number(child);
		t13119_new.labelType = 2;
		t13119_new.arrowTypeStart = "none";
		t13119_new.arrowTypeEnd = "none";
		t13119_new.curve = "basis";
		t13119_new.classes = classes;
		return t13119_new;
	}

	static int typeNumber(int shape) {
		return (shape == 1) ? 1 : ((shape == 2) ? 2 : ((shape == 3) ? 3 : ((shape == 4) ? 4 : ((shape == 5) ? 5 : ((shape == 6) ? 6 : 0)))));
	}

	static String number(int value) {
		return value.toString();
	}
}
