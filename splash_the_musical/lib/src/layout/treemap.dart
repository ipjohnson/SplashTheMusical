// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Treemap {
	static final double Phi = (1.0 + math.sqrt(5.0)) / 2.0;

	static void sum(TreemapNode root) {
		List<TreemapNode> nodes = Treemap.preOrder(root);
		for (int n = nodes.length - 1; n >= 0; n--) {
			TreemapNode node = nodes[n];
			double sum = node.ownValue.isNaN ? 0.0 : node.ownValue;
			List<TreemapNode> children = node.children;
			for (int i = children.length - 1; i >= 0; i--) {
				sum += children[i].value;
			}
			node.value = sum;
		}
	}

	static void sortByValue(TreemapNode root) {
		List<TreemapNode> t2917_l = Treemap.preOrder(root);
		int t2918_n = t2917_l.length;
		for (int t2919_i = 0; t2919_i < t2918_n; t2919_i++) {
			TreemapNode node = t2917_l[t2919_i];
			{
				if (node.hasChildren) {
					JsSort.sort<TreemapNode>(node.childList, (TreemapNode a, TreemapNode b) => b.value - a.value);
				}
			}
		}
	}

	static List<TreemapNode> descendants(TreemapNode root) {
		List<TreemapNode> nodes = <TreemapNode>[root];
		for (int i = 0; i < nodes.length; i++) {
			listAddRange(nodes, nodes[i].children);
		}
		return nodes;
	}

	static List<TreemapNode> leaves(TreemapNode root) {
		List<TreemapNode> leaves = <TreemapNode>[];
		List<TreemapNode> t2920_l = Treemap.preOrder(root);
		int t2921_n = t2920_l.length;
		for (int t2922_i = 0; t2922_i < t2921_n; t2922_i++) {
			TreemapNode node = t2920_l[t2922_i];
			{
				if (!node.hasChildren) {
					leaves.add(node);
				}
			}
		}
		return leaves;
	}

	static void layout(TreemapNode root, double width, double height, TreemapPadding padding, bool round, double? ratio) {
		if (root.parent != null) {
			throw ArgumentError("ArgumentException: The treemap lays out a root.");
		}
		double tileRatio = (ratio != null) ? ((ratio! > 1.0) ? ratio! : 1.0) : Treemap.Phi;
		root.x0 = 0.0;
		root.y0 = 0.0;
		root.x1 = width;
		root.y1 = height;
		List<TreemapNode> nodes = Treemap.preOrder(root);
		List<TreemapNode> t2923_l = nodes;
		int t2924_n = t2923_l.length;
		for (int t2925_i = 0; t2925_i < t2924_n; t2925_i++) {
			TreemapNode node = t2923_l[t2925_i];
			{
				Treemap.position(node, (node == root) ? 0.0 : (padding.inner / 2.0), padding, tileRatio);
			}
		}
		if (round) {
			List<TreemapNode> t2926_l = nodes;
			int t2927_n = t2926_l.length;
			for (int t2928_i = 0; t2928_i < t2927_n; t2928_i++) {
				TreemapNode node = t2926_l[t2928_i];
				{
					node.x0 = JsMath.round(node.x0);
					node.y0 = JsMath.round(node.y0);
					node.x1 = JsMath.round(node.x1);
					node.y1 = JsMath.round(node.y1);
				}
			}
		}
	}

	static void position(TreemapNode node, double p, TreemapPadding padding, double ratio) {
		double x0 = node.x0 + p;
		double y0 = node.y0 + p;
		double x1 = node.x1 - p;
		double y1 = node.y1 - p;
		if (x1 < x0) {
			x0 = x1 = (x0 + x1) / 2.0;
		}
		if (y1 < y0) {
			y0 = y1 = (y0 + y1) / 2.0;
		}
		node.x0 = x0;
		node.y0 = y0;
		node.x1 = x1;
		node.y1 = y1;
		if (!node.hasChildren) {
			return;
		}
		p = padding.inner / 2.0;
		x0 += padding.left - p;
		y0 += padding.top - p;
		x1 -= padding.right - p;
		y1 -= padding.bottom - p;
		if (x1 < x0) {
			x0 = x1 = (x0 + x1) / 2.0;
		}
		if (y1 < y0) {
			y0 = y1 = (y0 + y1) / 2.0;
		}
		Treemap.squarify(ratio, node, x0, y0, x1, y1);
	}

	static void squarify(double ratio, TreemapNode parent, double x0, double y0, double x1, double y1) {
		List<TreemapNode> nodes = parent.childList;
		int i0 = 0;
		int i1 = 0;
		int n = nodes.length;
		double value = parent.value;
		while (i0 < n) {
			double dx = x1 - x0;
			double dy = y1 - y0;
			double sumValue;
			do {
				sumValue = nodes[i1++].value;
			} while ((!Treemap.truthy(sumValue)) && (i1 < n));
			double minValue = sumValue;
			double maxValue = sumValue;
			double alpha = math.max(dy / dx, dx / dy) / (value * ratio);
			double beta = (sumValue * sumValue) * alpha;
			double minRatio = math.max(maxValue / beta, beta / minValue);
			for (; i1 < n; ++i1) {
				double nodeValue = nodes[i1].value;
				sumValue += nodeValue;
				if (nodeValue < minValue) {
					minValue = nodeValue;
				}
				if (nodeValue > maxValue) {
					maxValue = nodeValue;
				}
				beta = (sumValue * sumValue) * alpha;
				double newRatio = math.max(maxValue / beta, beta / minValue);
				if (newRatio > minRatio) {
					sumValue -= nodeValue;
					break;
				}
				minRatio = newRatio;
			}
			if (dx < dy) {
				double rowY1 = y1;
				if (Treemap.truthy(value)) {
					rowY1 = y0 + ((dy * sumValue) / value);
				}
				Treemap.dice(nodes, i0, i1, sumValue, x0, y0, x1, rowY1);
				if (Treemap.truthy(value)) {
					y0 = rowY1;
				}
			} else {
				double rowX1 = x1;
				if (Treemap.truthy(value)) {
					rowX1 = x0 + ((dx * sumValue) / value);
				}
				Treemap.slice(nodes, i0, i1, sumValue, x0, y0, rowX1, y1);
				if (Treemap.truthy(value)) {
					x0 = rowX1;
				}
			}
			value -= sumValue;
			i0 = i1;
		}
	}

	static void dice(List<TreemapNode> nodes, int start, int end, double value, double x0, double y0, double x1, double y1) {
		double k = Treemap.truthy(value) ? ((x1 - x0) / value) : value;
		for (int i = start; i < end; i++) {
			TreemapNode node = nodes[i];
			node.y0 = y0;
			node.y1 = y1;
			node.x0 = x0;
			x0 += node.value * k;
			node.x1 = x0;
		}
	}

	static void slice(List<TreemapNode> nodes, int start, int end, double value, double x0, double y0, double x1, double y1) {
		double k = Treemap.truthy(value) ? ((y1 - y0) / value) : value;
		for (int i = start; i < end; i++) {
			TreemapNode node = nodes[i];
			node.x0 = x0;
			node.x1 = x1;
			node.y0 = y0;
			y0 += node.value * k;
			node.y1 = y0;
		}
	}

	static bool truthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	static List<TreemapNode> preOrder(TreemapNode root) {
		List<TreemapNode> order = <TreemapNode>[];
		Stack<TreemapNode> stack_ = Stack<TreemapNode>();
		stack_.push(root);
		List<TreemapNode?> node = List<TreemapNode?>.filled(1, null);
		while (stack_.tryPop(node, null)) {
			order.add(node[0]!);
			List<TreemapNode> children = node[0]!.children;
			for (int i = children.length - 1; i >= 0; i--) {
				stack_.push(children[i]);
			}
		}
		return order;
	}
}
