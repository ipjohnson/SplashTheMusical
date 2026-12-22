// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class GreedyFas {

	static List<int> find(LayoutGraph g) {
		List<int> result = <int>[];
		if (g.nodeCount <= 1) {
			return result;
		}
		(Graph<GreedyFasEntry, GreedyFasWeight>, List<GreedyFasBucket?>, int) t499_t = GreedyFas.buildState(g);
		Graph<GreedyFasEntry, GreedyFasWeight>? fasGraph = t499_t.$1;
		List<GreedyFasBucket?>? buckets = t499_t.$2;
		int zeroIdx = t499_t.$3;
		List<(int, int)> t500_l = GreedyFas.doGreedyFas(fasGraph!, buckets!, zeroIdx);
		int t501_n = t500_l.length;
		for (int t502_i = 0; t502_i < t501_n; t502_i++) {
			(int, int) t503_e = t500_l[t502_i];
			int v = t503_e.$1;
			int w = t503_e.$2;
			{
				listAddRange(result, g.outEdgesIntInt(v, w));
			}
		}
		return result;
	}

	static List<(int, int)> doGreedyFas(Graph<GreedyFasEntry, GreedyFasWeight> g, List<GreedyFasBucket?> buckets, int zeroIdx) {
		List<(int, int)> results = <(int, int)>[];
		GreedyFasBucket? sources = buckets[buckets.length - 1];
		GreedyFasBucket? sinks = buckets[0];
		while (g.nodeCount > 0) {
			GreedyFasEntry? entry;
			while ((entry = sinks!.dequeue()) != null) {
				GreedyFas.removeNode(g, buckets, zeroIdx, entry!, null);
			}
			while ((entry = sources!.dequeue()) != null) {
				GreedyFas.removeNode(g, buckets, zeroIdx, entry!, null);
			}
			if (g.nodeCount > 0) {
				for (int i = buckets.length - 2; i > 0; --i) {
					g.check.tick();
					entry = buckets[i]!.dequeue();
					if (entry != null) {
						GreedyFas.removeNode(g, buckets, zeroIdx, entry!, results);
						break;
					}
				}
			}
		}
		return results;
	}

	static void removeNode(Graph<GreedyFasEntry, GreedyFasWeight> g, List<GreedyFasBucket?> buckets, int zeroIdx, GreedyFasEntry entry, List<(int, int)>? results) {
		g.check.tick();
		Int32List t504_a = g.inEdgesInt(entry.handle);
		int t505_o = 0;
		int t506_n = t504_a.length;
		for (int t507_i = 0; t507_i < t506_n; t507_i++) {
			int edge = t504_a[t505_o + t507_i];
			{
				double weight = g.edge(edge).value;
				GreedyFasEntry uEntry = g.node(g.edgeV(edge));
				if (results != null) {
					results!.add((uEntry.v, entry.v));
				}
				uEntry.out_ -= weight;
				GreedyFas.assignBucket(buckets, zeroIdx, uEntry);
			}
		}
		Int32List t508_a = g.outEdgesInt(entry.handle);
		int t509_o = 0;
		int t510_n = t508_a.length;
		for (int t511_i = 0; t511_i < t510_n; t511_i++) {
			int edge = t508_a[t509_o + t511_i];
			{
				double weight = g.edge(edge).value;
				GreedyFasEntry wEntry = g.node(g.edgeW(edge));
				wEntry.in_ -= weight;
				GreedyFas.assignBucket(buckets, zeroIdx, wEntry);
			}
		}
		g.removeNode(entry.handle);
	}

	static (Graph<GreedyFasEntry, GreedyFasWeight>, List<GreedyFasBucket?>, int) buildState(LayoutGraph g) {
		Graph<GreedyFasEntry, GreedyFasWeight> fasGraph = Graph<GreedyFasEntry, GreedyFasWeight>(true, false, false, 16);
		fasGraph.check = g.check;
		double maxIn = 0.0;
		double maxOut = 0.0;
		HandleMap handles = g.scratch.handles(g.nodeHandleCount);
		KeyOrderWalker t512_e = g.walkNodes().getEnumerator();
		while (t512_e.moveNext()) {
			int v = t512_e.current;
			{
				g.check.tick();
				GreedyFasEntry entry = GreedyFasEntry(v);
				HandleMap t513_v = handles;
				int t514_v = v;
				int t515_v = fasGraph.addNode(g.name(v), g.arrayIndex(v), entry);
				t513_v.setItem(t514_v, t515_v);
				entry.handle = t515_v;
			}
		}
		KeyOrderWalker t516_e = g.walkEdges().getEnumerator();
		while (t516_e.moveNext()) {
			int e = t516_e.current;
			{
				g.check.tick();
				int v = handles.getItem(g.edgeV(e));
				int w = handles.getItem(g.edgeW(e));
				int existing = fasGraph.findEdge(v, w, null);
				double prevWeight = (existing >= 0) ? fasGraph.edge(existing).value : 0.0;
				double weight = g.edge(e).weight;
				fasGraph.setEdgeIntIntTEdgeString(v, w, GreedyFasWeight(prevWeight + weight), null);
				maxOut = math.max(maxOut, fasGraph.node(v).out_ += weight);
				maxIn = math.max(maxIn, fasGraph.node(w).in_ += weight);
			}
		}
		List<GreedyFasBucket?> buckets = List<GreedyFasBucket?>.filled(((maxOut + maxIn) + 3.0).toInt(), null);
		for (int i = 0; i < buckets.length; i++) {
			buckets[i] = GreedyFasBucket();
		}
		int zeroIdx = (maxIn.toInt()) + 1;
		Int32List t517_a = fasGraph.nodes();
		int t518_o = 0;
		int t519_n = t517_a.length;
		for (int t520_i = 0; t520_i < t519_n; t520_i++) {
			int v = t517_a[t518_o + t520_i];
			{
				GreedyFas.assignBucket(buckets, zeroIdx, fasGraph.node(v));
			}
		}
		return (fasGraph, buckets, zeroIdx);
	}

	static void assignBucket(List<GreedyFasBucket?> buckets, int zeroIdx, GreedyFasEntry entry) {
		if ((entry.out_ == 0.0) || entry.out_.isNaN) {
			buckets[0]!.enqueue(entry);
		} else if ((entry.in_ == 0.0) || entry.in_.isNaN) {
			buckets[buckets.length - 1]!.enqueue(entry);
		} else {
			buckets[((entry.out_ - entry.in_).toInt()) + zeroIdx]!.enqueue(entry);
		}
	}
}
