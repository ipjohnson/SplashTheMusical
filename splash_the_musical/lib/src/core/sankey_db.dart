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
		List<SankeyLink> t14598_l = document.links;
		int t14599_n = t14598_l.length;
		for (int t14600_i = 0; t14600_i < t14599_n; t14600_i++) {
			SankeyLink link = t14598_l[t14600_i];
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
		List<SankeyDbLink> t14601_l = this.links;
		int t14602_n = t14601_l.length;
		for (int t14603_i = 0; t14603_i < t14602_n; t14603_i++) {
			SankeyDbLink link = t14601_l[t14603_i];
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
			List<int> t14604_l = outgoing[node[0]]! ?? (<int>[]);
			int t14605_n = t14604_l.length;
			for (int t14606_i = 0; t14606_i < t14605_n; t14606_i++) {
				int target = t14604_l[t14606_i];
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
