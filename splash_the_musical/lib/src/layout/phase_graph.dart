// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PhaseGraph {
	late List<String> nodes;
	late List<PhaseEdge> edges;
	late SwimlaneGraph layout;
	late Map<String, SwimlaneNode> nodeById;
	late List<String> nodeOrder;

	static PhaseGraph normalize(PhaseGraph g) {
		Set<String> seen = <String>{};
		List<PhaseEdge> edges = <PhaseEdge>[];
		List<PhaseEdge> t1832_l = g.edges;
		int t1833_n = t1832_l.length;
		for (int t1834_i = 0; t1834_i < t1833_n; t1834_i++) {
			PhaseEdge e = t1832_l[t1834_i];
			{
				if ((!g.nodeById.containsKey(e.src)) || (!g.nodeById.containsKey(e.dst))) {
					continue;
				}
				if (seen.add("${e.id}:${e.src}->${e.dst}")) {
					edges.add(e);
				}
			}
		}
		PhaseGraph t1835_new = PhaseGraph();
		t1835_new.nodes = <String>[...g.nodeOrder];
		t1835_new.edges = edges;
		t1835_new.layout = g.layout;
		t1835_new.nodeById = Map<String, SwimlaneNode>.of(g.nodeById);
		t1835_new.nodeOrder = <String>[...g.nodeOrder];
		return t1835_new;
	}

	bool isGroup(String id) {
		List<SwimlaneNode?> node = List<SwimlaneNode?>.filled(1, null);
		return (dictionaryTryGetValue<String, SwimlaneNode>(this.nodeById, id, node, null)) && node[0]!.isGroup;
	}

	List<PhaseEdge> incoming(String v) {
		List<PhaseEdge> incoming = <PhaseEdge>[];
		List<PhaseEdge> t1836_l = this.edges;
		int t1837_n = t1836_l.length;
		for (int t1838_i = 0; t1838_i < t1837_n; t1838_i++) {
			PhaseEdge e = t1836_l[t1838_i];
			{
				if (e.dst == v) {
					incoming.add(e);
				}
			}
		}
		return incoming;
	}
}
