// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLanes {
	final Map<String, SwimlaneNode> _byId = <String, SwimlaneNode>{};
	final Set<String> _lanes = <String>{};
	final Map<String, String?> _laneOf = <String, String?>{};

	SwimlaneLanes(List<SwimlaneNode> nodes) {
		List<SwimlaneNode> t1817_l = nodes;
		int t1818_n = t1817_l.length;
		for (int t1819_i = 0; t1819_i < t1818_n; t1819_i++) {
			SwimlaneNode node = t1817_l[t1819_i];
			{
				this._byId[node.id] = node;
				if (node.isGroup && ((node.parentId ?? "").isEmpty)) {
					this._lanes.add(node.id);
				}
			}
		}
	}

	bool isLane(String id) {
		return this._lanes.contains(id);
	}

	String? laneIdOf(String id) {
		List<String?> cached = List<String?>.filled(1, null);
		if (dictionaryTryGetValue<String, String?>(this._laneOf, id, cached, null)) {
			return cached[0];
		}
		String? lane = null;
		Set<String> seen = <String>{id};
		SwimlaneNode? node = this._byId[id];
		String? current = (node == null) ? null : node!.parentId;
		while ((!((current ?? "").isEmpty)) && (!seen.contains(current!))) {
			if (this._lanes.contains(current!)) {
				lane = current!;
				break;
			}
			seen.add(current!);
			node = this._byId[current!];
			current = (node == null) ? null : node!.parentId;
		}
		this._laneOf[id] = lane;
		return lane;
	}

	static String? Function(String) resolver(PhaseGraph g) {
		SwimlaneLanes model = SwimlaneLanes(g.layout.nodes);
		Map<String, String?> map = <String, String?>{};
		List<String> t1820_l = g.nodes;
		int t1821_n = t1820_l.length;
		for (int t1822_i = 0; t1822_i < t1821_n; t1822_i++) {
			String id = t1820_l[t1822_i];
			{
				map[id] = model.laneIdOf(id);
			}
		}
		return (String id) => map[id];
	}

	static List<String> sourceOrder(PhaseGraph g) {
		SwimlaneLanes model = SwimlaneLanes(g.layout.nodes);
		Set<String> seen = <String>{};
		List<String> lanes = <String>[];
		List<SwimlaneNode> t1823_l = g.layout.nodes;
		int t1824_n = t1823_l.length;
		for (int t1825_i = 0; t1825_i < t1824_n; t1825_i++) {
			SwimlaneNode node = t1823_l[t1825_i];
			{
				if (model.isLane(node.id) && seen.add(node.id)) {
					lanes.add(node.id);
				}
			}
		}
		listReverse(lanes);
		return lanes;
	}

	static List<String> order(PhaseGraph g, List<String>? preferred) {
		List<String> source = SwimlaneLanes.sourceOrder(g);
		if ((preferred == null) || (preferred!.length == 0)) {
			return source;
		}
		Set<String> known = Set.of(source);
		Set<String> seen = <String>{};
		List<String> resolved = <String>[];
		List<String> t1826_l = preferred!;
		int t1827_n = t1826_l.length;
		for (int t1828_i = 0; t1828_i < t1827_n; t1828_i++) {
			String lane = t1826_l[t1828_i];
			{
				if (known.contains(lane) && seen.add(lane)) {
					resolved.add(lane);
				}
			}
		}
		List<String> t1829_l = source;
		int t1830_n = t1829_l.length;
		for (int t1831_i = 0; t1831_i < t1830_n; t1831_i++) {
			String lane = t1829_l[t1831_i];
			{
				if (!seen.contains(lane)) {
					resolved.add(lane);
				}
			}
		}
		return resolved;
	}
}
