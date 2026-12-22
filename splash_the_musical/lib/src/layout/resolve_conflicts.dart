// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class ResolveConflicts {

	static List<ResolveConflictsResolved> run(LayerGraph g, List<SortSubgraphEntry> entries, ConstraintGraph cg, OrderScratch scratch) {
		List<ResolveConflictsResolved?> mapped = scratch.mapped;
		HandleMap bySource = scratch.bySource.start(g.sourceHandleCount);
		bool hasArrayIndex = false;
		for (int i = 0; i < entries.length; i++) {
			g.check.tick();
			SortSubgraphEntry entry = entries[i];
			ResolveConflictsResolved tmp = scratch.resolved(entry.v, i);
			if (entry.barycenter != null) {
				tmp.barycenter = entry.barycenter;
				tmp.weight = entry.weight;
			}
			mapped[entry.v] = tmp;
			bySource.setItem(g.source(entry.v), entry.v);
			hasArrayIndex |= g.arrayIndex(entry.v) >= 0;
		}
		KeyOrderWalker t798_e = cg.walkEdges().getEnumerator();
		while (t798_e.moveNext()) {
			int e = t798_e.current;
			{
				g.check.tick();
				int v = bySource.getItem(cg.source(cg.edgeV(e)));
				int w = bySource.getItem(cg.source(cg.edgeW(e)));
				ResolveConflictsResolved? entryV = null;
				ResolveConflictsResolved? entryW = null;
				if ((((v >= 0) && (w >= 0)) && ((entryV = mapped[v]) != null)) && ((entryW = mapped[w]) != null)) {
					entryW!.indegree++;
					entryV!.out_.add(entryW!);
				}
			}
		}
		List<ResolveConflictsResolved> sourceSet = scratch.resolvedList();
		if (hasArrayIndex) {
			List<(int, ResolveConflictsResolved)> indexed = <(int, ResolveConflictsResolved)>[];
			List<SortSubgraphEntry> t801_l = entries;
			int t802_n = t801_l.length;
			for (int t803_i = 0; t803_i < t802_n; t803_i++) {
				SortSubgraphEntry entry = t801_l[t803_i];
				{
					int t804_p;
					if ((t804_p = g.arrayIndex(entry.v)) >= 0) {
						indexed.add((t804_p, mapped[entry.v]!));
					}
				}
			}
			indexed.sort(((int, ResolveConflictsResolved) a, (int, ResolveConflictsResolved) b) => a.$1.compareTo(b.$1));
			List<(int, ResolveConflictsResolved)> t805_l = indexed;
			int t806_n = t805_l.length;
			for (int t807_i = 0; t807_i < t806_n; t807_i++) {
				(int, ResolveConflictsResolved) t808_e = t805_l[t807_i];
				ResolveConflictsResolved entry = t808_e.$2;
				{
					if (entry!.indegree == 0) {
						sourceSet.add(entry!);
					}
				}
			}
		}
		List<SortSubgraphEntry> t809_l = entries;
		int t810_n = t809_l.length;
		for (int t811_i = 0; t811_i < t810_n; t811_i++) {
			SortSubgraphEntry entry = t809_l[t811_i];
			{
				ResolveConflictsResolved resolved = mapped[entry.v]!;
				mapped[entry.v] = null;
				if (((!hasArrayIndex) || (g.arrayIndex(entry.v) < 0)) && (resolved.indegree == 0)) {
					sourceSet.add(resolved);
				}
			}
		}
		return ResolveConflicts.doResolveConflicts(sourceSet, g.check, scratch);
	}

	static List<ResolveConflictsResolved> doResolveConflicts(List<ResolveConflictsResolved> sourceSet, LayoutCheck check, OrderScratch scratch) {
		List<ResolveConflictsResolved> entries = scratch.resolvedList();
		while (sourceSet.length > 0) {
			check.tick();
			ResolveConflictsResolved entry = sourceSet[sourceSet.length - 1];
			sourceSet.removeAt(sourceSet.length - 1);
			entries.add(entry);
			listReverse(entry.in_);
			List<ResolveConflictsResolved> t812_l = entry.in_;
			int t813_n = t812_l.length;
			for (int t814_i = 0; t814_i < t813_n; t814_i++) {
				ResolveConflictsResolved uEntry = t812_l[t814_i];
				{
					if (uEntry.merged) {
						continue;
					}
					if (((uEntry.barycenter == null) || (entry.barycenter == null)) || ((uEntry.barycenter != null) && ((entry.barycenter != null) && (uEntry.barycenter! >= entry.barycenter!)))) {
						ResolveConflicts.mergeEntries(entry, uEntry);
					}
				}
			}
			List<ResolveConflictsResolved> t815_l = entry.out_;
			int t816_n = t815_l.length;
			for (int t817_i = 0; t817_i < t816_n; t817_i++) {
				ResolveConflictsResolved wEntry = t815_l[t817_i];
				{
					wEntry.in_.add(entry);
					if ((--wEntry.indegree) == 0) {
						sourceSet.add(wEntry);
					}
				}
			}
		}
		ListMembers.removeAll<ResolveConflictsResolved>(entries, (ResolveConflictsResolved entry) => entry.merged);
		return entries;
	}

	static void mergeEntries(ResolveConflictsResolved target, ResolveConflictsResolved source) {
		double sum = 0.0;
		double weight = 0.0;
		if (ResolveConflicts.isTruthy(target.weight)) {
			sum += target.barycenter! * target.weight;
			weight += target.weight;
		}
		if (ResolveConflicts.isTruthy(source.weight)) {
			sum += source.barycenter! * source.weight;
			weight += source.weight;
		}
		ListMembers.insertRange<int>(target.vs, 0, source.vs);
		target.barycenter = sum / weight;
		target.weight = weight;
		target.i = math.min(source.i, target.i);
		source.merged = true;
	}

	static bool isTruthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}
}
