// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class ParentDummyChains {

	static void run(LayoutGraph g) {
		Map<int, (int, int)> postorderNums = ParentDummyChains.postorder(g);
		List<int> t759_l = g.label.dummyChains;
		int t760_n = t759_l.length;
		for (int t761_i = 0; t761_i < t760_n; t761_i++) {
			int chainStart = t759_l[t761_i];
			{
				int v = chainStart;
				LayoutNode node = g.node(v);
				int edgeObj = node.edgeObj;
				(List<int>, int) t762_t = ParentDummyChains.findPath(g, postorderNums, g.edgeV(edgeObj), g.edgeW(edgeObj));
				List<int>? path = t762_t.$1;
				int lca = t762_t.$2;
				int pathIdx = 0;
				int pathV;
				bool ascending = true;
				int end = g.edgeW(edgeObj);
				while (v != end) {
					g.check.tick();
					node = g.node(v);
					if (ascending) {
						while (((pathV = path![pathIdx]) != lca) && (g.node(pathV).maxRank < node.rank)) {
							pathIdx++;
						}
						if (pathV == lca) {
							ascending = false;
						}
					}
					if (!ascending) {
						while ((pathIdx < (path!.length - 1)) && (g.node(path![pathIdx + 1]).minRank <= node.rank)) {
							pathIdx++;
						}
					}
					g.setParent(v, path![pathIdx]);
					v = g.successors(v)[0];
				}
			}
		}
	}

	static (List<int>, int) findPath(LayoutGraph g, Map<int, (int, int)> postorderNums, int v, int w) {
		List<int> vPath = <int>[];
		List<int> wPath = <int>[];
		int low = math.min((dictionaryGet<int, (int, int)>(postorderNums, v)).$1, (dictionaryGet<int, (int, int)>(postorderNums, w)).$1);
		int lim = math.max((dictionaryGet<int, (int, int)>(postorderNums, v)).$2, (dictionaryGet<int, (int, int)>(postorderNums, w)).$2);
		int parent = v;
		do {
			parent = g.parent(parent);
			vPath.add(parent);
		} while ((parent != (-1)) && (((dictionaryGet<int, (int, int)>(postorderNums, parent)).$1 > low) || (lim > (dictionaryGet<int, (int, int)>(postorderNums, parent)).$2)));
		int lca = parent;
		parent = w;
		while ((parent = g.parent(parent)) != lca) {
			wPath.add(parent);
		}
		listReverse(wPath);
		listAddRange(vPath, wPath);
		return (vPath, lca);
	}

	static Map<int, (int, int)> postorder(LayoutGraph g) {
		Map<int, (int, int)> result = <int, (int, int)>{};
		int lim = 0;
		void dfs(int v) {
			g.check.tick();
			int low = lim;
			Int32List t763_a = g.children(v);
			int t764_o = 0;
			int t765_n = t763_a.length;
			for (int t766_i = 0; t766_i < t765_n; t766_i++) {
				int child = t763_a[t764_o + t766_i];
				{
					dfs(child);
				}
			}
			result[v] = (low, lim++);
		}
		Int32List t767_a = g.children(-1);
		int t768_o = 0;
		int t769_n = t767_a.length;
		for (int t770_i = 0; t770_i < t769_n; t770_i++) {
			int v = t767_a[t768_o + t770_i];
			{
				dfs(v);
			}
		}
		return result;
	}
}
