// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyDb {
	late final List<String> nodes;
	late final List<SankeyDbLink> links;

	SankeyDb(List<String> nodes, List<SankeyDbLink> links) {
		this.nodes = nodes;
		this.links = links;
	}

	static SankeyDb from(SankeyDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		Map<String, int> indexes = <String, int>{};
		List<String> nodes = <String>[];
		List<SankeyDbLink> links = <SankeyDbLink>[];
		List<SankeyLink> t14429_l = document.links;
		int t14430_n = t14429_l.length;
		for (int t14431_i = 0; t14431_i < t14430_n; t14431_i++) {
			SankeyLink link = t14429_l[t14431_i];
			{
				int source = SankeyDb.node(link.source, indexes, nodes);
				int target = SankeyDb.node(link.target, indexes, nodes);
				links.add(SankeyDbLink.ofIntIntDouble(source, target, link.value));
			}
		}
		return SankeyDb(nodes, links);
	}

	bool hasCircularLink() {
		Int32List incoming = Int32List(this.nodes.length);
		List<List<int>?> outgoing = List<List<int>?>.filled(this.nodes.length, null);
		List<SankeyDbLink> t14432_l = this.links;
		int t14433_n = t14432_l.length;
		for (int t14434_i = 0; t14434_i < t14433_n; t14434_i++) {
			SankeyDbLink link = t14432_l[t14434_i];
			{
				incoming[link.target]++;
				(outgoing[link.source] = outgoing[link.source] ?? (<int>[])).add(link.target);
			}
		}
		Stack<int> ready = Stack<int>();
		for (int node = 0; node < incoming.length; node++) {
			if (incoming[node] == 0) {
				ready.push(node);
			}
		}
		int placed = 0;
		List<int> node = List<int>.filled(1, 0);
		while (ready.tryPop(node, 0)) {
			placed++;
			List<int> t14435_l = outgoing[node[0]]! ?? (<int>[]);
			int t14436_n = t14435_l.length;
			for (int t14437_i = 0; t14437_i < t14436_n; t14437_i++) {
				int target = t14435_l[t14437_i];
				{
					if ((--incoming[target]) == 0) {
						ready.push(target);
					}
				}
			}
		}
		return placed < this.nodes.length;
	}

	static int node(String text, Map<String, int> indexes, List<String> nodes) {
		String id = FlowchartLabels.sanitizedString(text);
		Int32List index = Int32List(1);
		if (!(dictionaryTryGetValue<String, int>(indexes, id, index, 0))) {
			index[0] = nodes.length;
			dictionaryAdd(indexes, id, index[0]);
			nodes.add(id);
		}
		return index[0];
	}
}
