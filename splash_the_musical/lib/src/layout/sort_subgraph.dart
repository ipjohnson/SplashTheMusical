// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SortSubgraph {

	static SortSubgraphResult run(LayerGraph g, int v, ConstraintGraph cg, bool biasRight, OrderScratch scratch) {
		Int32List movable = g.children(v);
		LayerNode node = g.node(v);
		bool hasBorders = node.hasBorders;
		int bl = node.borderLeft;
		int br = node.borderRight;
		List<SortSubgraphEntry> barycenters = SortSubgraph.barycenters(g, movable, hasBorders, bl, br, scratch);
		List<SortSubgraphEntry> t820_l = barycenters;
		int t821_n = t820_l.length;
		for (int t822_i = 0; t822_i < t821_n; t822_i++) {
			SortSubgraphEntry entry = t820_l[t822_i];
			{
				g.check.tick();
				if (g.hasChildren(entry.v)) {
					SortSubgraphResult subgraphResult = SortSubgraph.run(g, entry.v, cg, biasRight, scratch);
					scratch.subgraphs[entry.v] = subgraphResult;
					if (subgraphResult.barycenter != null) {
						SortSubgraph.mergeBarycenters(entry, subgraphResult);
					}
				}
			}
		}
		List<ResolveConflictsResolved> entries = ResolveConflicts.run(g, barycenters, cg, scratch);
		SortSubgraph.expandSubgraphs(entries, scratch);
		SortSubgraphResult result = SortSubgraph.sort(entries, biasRight, scratch);
		if (hasBorders) {
			List<int> vs = scratch.intList();
			vs.add(bl);
			listAddRange(vs, result.vs);
			vs.add(br);
			result.vs = vs;
			Int32List blPreds = g.predecessors(bl);
			if (blPreds.length > 0) {
				LayoutNode blPred = g.node(blPreds[0]).shared!;
				LayoutNode brPred = g.node(g.predecessors(br)[0]).shared!;
				if (result.barycenter == null) {
					result.barycenter = 0.0;
					result.weight = 0.0;
				}
				result.barycenter = (result.barycenter == null) ? null : ((((result.barycenter! * result.weight) + (blPred.order.toDouble())) + (brPred.order.toDouble())) / (result.weight + 2.0));
				result.weight += 2.0;
			}
		}
		return result;
	}

	static List<SortSubgraphEntry> barycenters(LayerGraph g, Int32List movable, bool hasBorders, int bl, int br, OrderScratch scratch) {
		List<SortSubgraphEntry> result = scratch.entryList();
		Int32List t823_a = movable;
		int t824_o = 0;
		int t825_n = movable.length;
		for (int t826_i = 0; t826_i < t825_n; t826_i++) {
			int v = t823_a[t824_o + t826_i];
			{
				if (hasBorders && ((v == bl) || (v == br))) {
					continue;
				}
				g.check.tick();
				SortSubgraphEntry entry = scratch.entry(v);
				Int32List inV = g.inEdgesInt(v);
				if (inV.length > 0) {
					double sum = 0.0;
					double weight = 0.0;
					Int32List t827_a = inV;
					int t828_o = 0;
					int t829_n = inV.length;
					for (int t830_i = 0; t830_i < t829_n; t830_i++) {
						int e = t827_a[t828_o + t830_i];
						{
							double edgeWeight = g.edge(e).weight;
							sum += edgeWeight * (g.node(g.edgeV(e)).shared!.order.toDouble());
							weight += edgeWeight;
						}
					}
					entry.barycenter = sum / weight;
					entry.weight = weight;
				}
				result.add(entry);
			}
		}
		return result;
	}

	static SortSubgraphResult sort(List<ResolveConflictsResolved> entries, bool biasRight, OrderScratch scratch) {
		List<ResolveConflictsResolved> sortable = scratch.resolvedList();
		List<ResolveConflictsResolved> unsortable = scratch.resolvedList();
		List<ResolveConflictsResolved> t831_l = entries;
		int t832_n = t831_l.length;
		for (int t833_i = 0; t833_i < t832_n; t833_i++) {
			ResolveConflictsResolved entry = t831_l[t833_i];
			{
				((entry.barycenter != null) ? sortable : unsortable).add(entry);
			}
		}
		for (int i = 1; i < unsortable.length; i++) {
			ResolveConflictsResolved entry = unsortable[i];
			int j = i;
			for (; (j > 0) && (unsortable[j - 1].i < entry.i); j--) {
				unsortable[j] = unsortable[j - 1];
			}
			unsortable[j] = entry;
		}
		List<int> vs = scratch.intList();
		double sum = 0.0;
		double weight = 0.0;
		if (biasRight) {
			JsSort.sort<ResolveConflictsResolved>(sortable, SortSubgraph.compareRight);
		} else {
			JsSort.sort<ResolveConflictsResolved>(sortable, SortSubgraph.compareLeft);
		}
		int vsIndex = SortSubgraph.consumeUnsortable(vs, unsortable, 0);
		List<ResolveConflictsResolved> t834_l = sortable;
		int t835_n = t834_l.length;
		for (int t836_i = 0; t836_i < t835_n; t836_i++) {
			ResolveConflictsResolved entry = t834_l[t836_i];
			{
				vsIndex += entry.vs.length;
				listAddRange(vs, entry.vs);
				sum += entry.barycenter! * entry.weight;
				weight += entry.weight;
				vsIndex = SortSubgraph.consumeUnsortable(vs, unsortable, vsIndex);
			}
		}
		SortSubgraphResult result = scratch.result(vs);
		if ((weight != 0.0) && (!weight.isNaN)) {
			result.barycenter = sum / weight;
			result.weight = weight;
		}
		return result;
	}

	static int consumeUnsortable(List<int> vs, List<ResolveConflictsResolved> unsortable, int index) {
		while ((unsortable.length > 0) && (unsortable[unsortable.length - 1].i <= index)) {
			listAddRange(vs, unsortable[unsortable.length - 1].vs);
			unsortable.removeAt(unsortable.length - 1);
			index++;
		}
		return index;
	}

	static double compareLeft(ResolveConflictsResolved entryV, ResolveConflictsResolved entryW) {
		return SortSubgraph.compareWithBias(entryV, entryW, false);
	}

	static double compareRight(ResolveConflictsResolved entryV, ResolveConflictsResolved entryW) {
		return SortSubgraph.compareWithBias(entryV, entryW, true);
	}

	static double compareWithBias(ResolveConflictsResolved entryV, ResolveConflictsResolved entryW, bool bias) {
		if ((entryV.barycenter != null) && ((entryW.barycenter != null) && (entryV.barycenter! < entryW.barycenter!))) {
			return -1.0;
		}
		if ((entryV.barycenter != null) && ((entryW.barycenter != null) && (entryV.barycenter! > entryW.barycenter!))) {
			return 1.0;
		}
		return ((!bias) ? (entryV.i - entryW.i) : (entryW.i - entryV.i)).toDouble();
	}

	static void expandSubgraphs(List<ResolveConflictsResolved> entries, OrderScratch scratch) {
		List<SortSubgraphResult?> subgraphs = scratch.subgraphs;
		List<ResolveConflictsResolved> t837_l = entries;
		int t838_n = t837_l.length;
		for (int t839_i = 0; t839_i < t838_n; t839_i++) {
			ResolveConflictsResolved entry = t837_l[t839_i];
			{
				List<int> vs = scratch.intList();
				List<int> t840_l = entry.vs;
				int t841_n = t840_l.length;
				for (int t842_i = 0; t842_i < t841_n; t842_i++) {
					int v = t840_l[t842_i];
					{
						SortSubgraphResult? subgraph = null;
						if ((subgraph = subgraphs[v]) != null) {
							listAddRange(vs, subgraph!.vs);
						} else {
							vs.add(v);
						}
					}
				}
				entry.vs = vs;
			}
		}
	}

	static void mergeBarycenters(SortSubgraphEntry target, SortSubgraphResult other) {
		if (target.barycenter != null) {
			target.barycenter = ((target.barycenter == null) || (other.barycenter == null)) ? null : (((target.barycenter! * target.weight) + (other.barycenter! * other.weight)) / (target.weight + other.weight));
			target.weight += other.weight;
		} else {
			target.barycenter = other.barycenter;
			target.weight = other.weight;
		}
	}
}
