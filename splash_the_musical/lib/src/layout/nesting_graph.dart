// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class NestingGraph {

	static void run(LayoutGraph g) {
		int root = Util.addDummyNode(g, "root", LayoutNode(), "_root");
		Map<int, int> depths = NestingGraph.treeDepths(g);
		int height = 0;
		for (final int depth in depths.values) {
			{
				height = math.max(height, depth);
			}
		}
		height--;
		int nodeSep = (2 * height) + 1;
		g.label.nestingRoot = root;
		Int32List t559_a = g.edges();
		int t560_o = 0;
		int t561_n = t559_a.length;
		for (int t562_i = 0; t562_i < t561_n; t562_i++) {
			int e = t559_a[t560_o + t562_i];
			{
				g.check.tick();
				g.edge(e).minLen *= nodeSep.toDouble();
			}
		}
		double weight = 0.0;
		Int32List t563_a = g.edges();
		int t564_o = 0;
		int t565_n = t563_a.length;
		for (int t566_i = 0; t566_i < t565_n; t566_i++) {
			int e = t563_a[t564_o + t566_i];
			{
				g.check.tick();
				weight += g.edge(e).weight;
			}
		}
		weight++;
		Int32List t567_a = g.children(-1);
		int t568_o = 0;
		int t569_n = t567_a.length;
		for (int t570_i = 0; t570_i < t569_n; t570_i++) {
			int child = t567_a[t568_o + t570_i];
			{
				NestingGraph.dfs(g, root, nodeSep, weight, height, depths, child);
			}
		}
		g.label.nodeRankFactor = nodeSep.toDouble();
	}

	static void cleanup(LayoutGraph g) {
		g.removeNode(g.label.nestingRoot);
		g.label.nestingRoot = -1;
		Int32List t571_a = g.edges();
		int t572_o = 0;
		int t573_n = t571_a.length;
		for (int t574_i = 0; t574_i < t573_n; t574_i++) {
			int e = t571_a[t572_o + t574_i];
			{
				g.check.tick();
				if (g.edge(e).nestingEdge) {
					g.removeEdge(e);
				}
			}
		}
	}

	static void dfs(LayoutGraph g, int root, int nodeSep, double weight, int height, Map<int, int> depths, int v) {
		g.check.tick();
		Int32List children = g.children(v);
		if (children.length == 0) {
			if (v != root) {
				LayoutEdge t575_new = LayoutEdge();
				t575_new.weight = 0.0;
				t575_new.minLen = nodeSep.toDouble();
				g.setEdgeIntIntTEdgeString(root, v, t575_new, null);
			}
			return;
		}
		int top = Util.addBorderNode(g, "_bt");
		int bottom = Util.addBorderNode(g, "_bb");
		LayoutNode label = g.node(v);
		g.setParent(top, v);
		label.borderTop = top;
		g.setParent(bottom, v);
		label.borderBottom = bottom;
		Int32List t576_a = children;
		int t577_o = 0;
		int t578_n = children.length;
		for (int t579_i = 0; t579_i < t578_n; t579_i++) {
			int child = t576_a[t577_o + t579_i];
			{
				NestingGraph.dfs(g, root, nodeSep, weight, height, depths, child);
				LayoutNode childNode = g.node(child);
				int childTop = (childNode.borderTop >= 0) ? childNode.borderTop : child;
				int childBottom = (childNode.borderBottom >= 0) ? childNode.borderBottom : child;
				double thisWeight = (childNode.borderTop >= 0) ? weight : (2.0 * weight);
				int minlen = (childTop != childBottom) ? 1 : ((height - (dictionaryGet<int, int>(depths, v))) + 1);
				LayoutEdge t580_new = LayoutEdge();
				t580_new.weight = thisWeight;
				t580_new.minLen = minlen.toDouble();
				t580_new.nestingEdge = true;
				g.setEdgeIntIntTEdgeString(top, childTop, t580_new, null);
				LayoutEdge t581_new = LayoutEdge();
				t581_new.weight = thisWeight;
				t581_new.minLen = minlen.toDouble();
				t581_new.nestingEdge = true;
				g.setEdgeIntIntTEdgeString(childBottom, bottom, t581_new, null);
			}
		}
		if (g.parent(v) == (-1)) {
			LayoutEdge t582_new = LayoutEdge();
			t582_new.weight = 0.0;
			t582_new.minLen = (height + (dictionaryGet<int, int>(depths, v))).toDouble();
			g.setEdgeIntIntTEdgeString(root, top, t582_new, null);
		}
	}

	static Map<int, int> treeDepths(LayoutGraph g) {
		Map<int, int> depths = <int, int>{};
		void dfs(int v, int depth) {
			g.check.tick();
			Int32List t583_a = g.children(v);
			int t584_o = 0;
			int t585_n = t583_a.length;
			for (int t586_i = 0; t586_i < t585_n; t586_i++) {
				int child = t583_a[t584_o + t586_i];
				{
					dfs(child, depth + 1);
				}
			}
			depths[v] = depth;
		}
		Int32List t587_a = g.children(-1);
		int t588_o = 0;
		int t589_n = t587_a.length;
		for (int t590_i = 0; t590_i < t589_n; t590_i++) {
			int v = t587_a[t588_o + t590_i];
			{
				dfs(v, 1);
			}
		}
		return depths;
	}
}
