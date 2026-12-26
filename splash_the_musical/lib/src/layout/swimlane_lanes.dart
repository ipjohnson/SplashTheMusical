// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLanes {
	final Map<String, SwimlaneNode> _byId = <String, SwimlaneNode>{};
	final Set<String> _lanes = <String>{};
	final Map<String, String?> _laneOf = <String, String?>{};

	SwimlaneLanes(List<SwimlaneNode> nodes) {
		List<SwimlaneNode> t1818_l = nodes;
		int t1819_n = t1818_l.length;
		for (int t1820_i = 0; t1820_i < t1819_n; t1820_i++) {
			SwimlaneNode node = t1818_l[t1820_i];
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
		List<String> t1821_l = g.nodes;
		int t1822_n = t1821_l.length;
		for (int t1823_i = 0; t1823_i < t1822_n; t1823_i++) {
			String id = t1821_l[t1823_i];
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
		List<SwimlaneNode> t1824_l = g.layout.nodes;
		int t1825_n = t1824_l.length;
		for (int t1826_i = 0; t1826_i < t1825_n; t1826_i++) {
			SwimlaneNode node = t1824_l[t1826_i];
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
		List<String> t1827_l = preferred!;
		int t1828_n = t1827_l.length;
		for (int t1829_i = 0; t1829_i < t1828_n; t1829_i++) {
			String lane = t1827_l[t1829_i];
			{
				if (known.contains(lane) && seen.add(lane)) {
					resolved.add(lane);
				}
			}
		}
		List<String> t1830_l = source;
		int t1831_n = t1830_l.length;
		for (int t1832_i = 0; t1832_i < t1831_n; t1832_i++) {
			String lane = t1830_l[t1832_i];
			{
				if (!seen.contains(lane)) {
					resolved.add(lane);
				}
			}
		}
		return resolved;
	}
}
