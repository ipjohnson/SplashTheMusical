// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ArchitectureConstraints {

	static FcoseConstraints of(ArchitectureDocument document, double gap) {
		Map<String, (String?, List<ArchitectureEdge>)> nodes = ArchitectureConstraints.nodes(document);
		(List<Map<String, (int, int)>>, Map<(String, String), String>) t6707_t = ArchitectureConstraints.dataStructures(nodes);
		List<Map<String, (int, int)>>? spatialMaps = t6707_t.$1;
		Map<(String, String), String>? groupAlignments = t6707_t.$2;
		(List<List<String>>, List<List<String>>) t6708_t = ArchitectureConstraints.alignments(nodes, spatialMaps!, groupAlignments!, document.alignments);
		List<List<String>>? horizontal = t6708_t.$1;
		List<List<String>>? vertical = t6708_t.$2;
		List<FcoseRelativeConstraint> relative = <FcoseRelativeConstraint>[];
		ArchitectureConstraints.addRelativeConstraints(relative, spatialMaps!, document.alignments, gap);
		FcoseConstraints t6709_new = FcoseConstraints();
		t6709_new.horizontal = horizontal!;
		t6709_new.vertical = vertical!;
		t6709_new.relative = relative;
		return t6709_new;
	}

	static Map<String, (String?, List<ArchitectureEdge>)> nodes(ArchitectureDocument document) {
		Map<String, (String?, List<ArchitectureEdge>)> nodes = <String, (String?, List<ArchitectureEdge>)>{};
		List<ArchitectureService> t6710_l = document.services;
		int t6711_n = t6710_l.length;
		for (int t6712_i = 0; t6712_i < t6711_n; t6712_i++) {
			ArchitectureService service = t6710_l[t6712_i];
			{
				nodes[service.id] = (service.parent, <ArchitectureEdge>[]);
			}
		}
		List<ArchitectureJunction> t6713_l = document.junctions;
		int t6714_n = t6713_l.length;
		for (int t6715_i = 0; t6715_i < t6714_n; t6715_i++) {
			ArchitectureJunction junction = t6713_l[t6715_i];
			{
				nodes[junction.id] = (junction.parent, <ArchitectureEdge>[]);
			}
		}
		List<ArchitectureEdge> t6716_l = document.edges;
		int t6717_n = t6716_l.length;
		for (int t6718_i = 0; t6718_i < t6717_n; t6718_i++) {
			ArchitectureEdge edge = t6716_l[t6718_i];
			{
				List<(String?, List<ArchitectureEdge>)?> lhs = List<(String?, List<ArchitectureEdge>)?>.filled(1, null);
				List<(String?, List<ArchitectureEdge>)?> rhs = List<(String?, List<ArchitectureEdge>)?>.filled(1, null);
				if ((dictionaryTryGetValue<String, (String?, List<ArchitectureEdge>)>(nodes, edge.lhsId, lhs, null)) && (dictionaryTryGetValue<String, (String?, List<ArchitectureEdge>)>(nodes, edge.rhsId, rhs, null))) {
					lhs[0]!.$2.add(edge);
					rhs[0]!.$2.add(edge);
				}
			}
		}
		return nodes;
	}

	static (List<Map<String, (int, int)>>, Map<(String, String), String>) dataStructures(Map<String, (String?, List<ArchitectureEdge>)> nodes) {
		Map<(String, String), String> groupAlignments = <(String, String), String>{};
		Map<String, Map<String, String>> adjacency = <String, Map<String, String>>{};
		for (final MapEntry(key: id, value: t6719_k) in nodes.entries) {
			String? node_1 = t6719_k.$1;
			List<ArchitectureEdge> node_2 = t6719_k.$2;
			{
				Map<String, String> directions = <String, String>{};
				List<ArchitectureEdge> t6720_l = node_2;
				int t6721_n = t6720_l.length;
				for (int t6722_i = 0; t6722_i < t6721_n; t6722_i++) {
					ArchitectureEdge edge = t6720_l[t6722_i];
					{
						List<(String?, List<ArchitectureEdge>)?> l = List<(String?, List<ArchitectureEdge>)?>.filled(1, null);
						String? lhsGroup = (dictionaryTryGetValue<String, (String?, List<ArchitectureEdge>)>(nodes, edge.lhsId, l, null)) ? l[0]!.$1 : null;
						List<(String?, List<ArchitectureEdge>)?> r = List<(String?, List<ArchitectureEdge>)?>.filled(1, null);
						String? rhsGroup = (dictionaryTryGetValue<String, (String?, List<ArchitectureEdge>)>(nodes, edge.rhsId, r, null)) ? r[0]!.$1 : null;
						if ((((lhsGroup != null) && (lhsGroup!.length > 0)) && ((rhsGroup != null) && (rhsGroup!.length > 0))) && (!(lhsGroup! == rhsGroup!))) {
							String alignment = ArchitectureConstraints.alignment(edge.lhsDir, edge.rhsDir);
							if (alignment != "bend") {
								groupAlignments[ArchitectureConstraints.groupKey(lhsGroup!, rhsGroup!)] = alignment;
							}
						}
						if (edge.lhsId == id) {
							String? pair = null;
							if ((pair = ArchitectureConstraints.pair(edge.lhsDir, edge.rhsDir)) != null) {
								directions[pair!] = edge.rhsId;
							}
						} else {
							String? pair = null;
							if ((pair = ArchitectureConstraints.pair(edge.rhsDir, edge.lhsDir)) != null) {
								directions[pair!] = edge.lhsId;
							}
						}
					}
				}
				adjacency[id] = directions;
			}
		}
		Set<String> visited = <String>{};
		Map<String, bool> notVisited = <String, bool>{};
		for (final String id in adjacency.keys) {
			{
				notVisited[id] = true;
			}
		}
		List<Map<String, (int, int)>> spatialMaps = <Map<String, (int, int)>>[];
		while (notVisited.length > 0) {
			String start = (orderedDictionaryGetAt<String, bool>(notVisited, 0)).$1;
			Map<String, (int, int)> spatialMap = <String, (int, int)>{};
			spatialMap[start] = (0, 0);
			Queue<String> queue = Queue<String>();
			queue.enqueue(start);
			while (queue.count > 0) {
				String id = queue.dequeue();
				visited.add(id);
				dictionaryRemove(notVisited, id);
				(int, int) t6728_t = dictionaryGet<String, (int, int)>(spatialMap, id);
				int position_1 = t6728_t.$1;
				int position_2 = t6728_t.$2;
				for (final MapEntry(key: pair, value: other) in (dictionaryGet<String, Map<String, String>>(adjacency, id)).entries) {
					{
						if (!visited.contains(other)) {
							spatialMap[other] = ArchitectureConstraints.shift((position_1, position_2), pair);
							queue.enqueue(other);
						}
					}
				}
			}
			spatialMaps.add(spatialMap);
		}
		return (spatialMaps, groupAlignments);
	}

	static (List<List<String>>, List<List<String>>) alignments(Map<String, (String?, List<ArchitectureEdge>)> nodes, List<Map<String, (int, int)>> spatialMaps, Map<(String, String), String> groupAlignments, List<ArchitectureAlignment> hints) {
		List<List<String>> horizontalRaw = <List<String>>[];
		List<List<String>> verticalRaw = <List<String>>[];
		List<Map<String, (int, int)>> t6730_l = spatialMaps;
		int t6731_n = t6730_l.length;
		for (int t6732_i = 0; t6732_i < t6731_n; t6732_i++) {
			Map<String, (int, int)> spatialMap = t6730_l[t6732_i];
			{
				Map<int, Map<String, List<String>>> horizontalAlignments = <int, Map<String, List<String>>>{};
				Map<int, Map<String, List<String>>> verticalAlignments = <int, Map<String, List<String>>>{};
				for (final MapEntry(key: id, value: t6733_k) in spatialMap.entries) {
					int x = t6733_k.$1;
					int y = t6733_k.$2;
					{
						List<(String?, List<ArchitectureEdge>)?> node = List<(String?, List<ArchitectureEdge>)?>.filled(1, null);
						String? parent = null;
						String group = ((dictionaryTryGetValue<String, (String?, List<ArchitectureEdge>)>(nodes, id, node, null)) && ((parent = node[0]!.$1) != null)) ? parent! : "default";
						List<Map<String, List<String>>?> t6735_a = <Map<String, List<String>>?>[ArchitectureConstraints.getOrAdd(horizontalAlignments, y), ArchitectureConstraints.getOrAdd(verticalAlignments, x)];
						int t6736_o = 0;
						int t6737_n = 2;
						for (int t6738_i = 0; t6738_i < t6737_n; t6738_i++) {
							Map<String, List<String>> alignment = t6735_a[t6736_o + t6738_i]!;
							{
								List<List<String>?> list = List<List<String>?>.filled(1, null);
								if (!(dictionaryTryGetValue<String, List<String>>(alignment, group, list, null))) {
									list[0] = <String>[];
									alignment[group] = list[0]!;
								}
								list[0]!.add(id);
							}
						}
					}
				}
				ArchitectureConstraints.addAligned(horizontalRaw, ArchitectureConstraints.flatten(horizontalAlignments, "horizontal", groupAlignments));
				ArchitectureConstraints.addAligned(verticalRaw, ArchitectureConstraints.flatten(verticalAlignments, "vertical", groupAlignments));
			}
		}
		Set<String> declared = <String>{};
		List<ArchitectureAlignment> t6740_l = hints;
		int t6741_n = t6740_l.length;
		for (int t6742_i = 0; t6742_i < t6741_n; t6742_i++) {
			ArchitectureAlignment hint = t6740_l[t6742_i];
			{
				List<String> t6743_b = hint.members;
				declared.addAll(t6743_b);
			}
		}
		List<List<String>> horizontal = ArchitectureConstraints.undeclared(horizontalRaw, declared);
		List<List<String>> vertical = ArchitectureConstraints.undeclared(verticalRaw, declared);
		List<ArchitectureAlignment> t6744_l = hints;
		int t6745_n = t6744_l.length;
		for (int t6746_i = 0; t6746_i < t6745_n; t6746_i++) {
			ArchitectureAlignment hint = t6744_l[t6746_i];
			{
				if (hint.members.length < 2) {
					continue;
				}
				((hint.direction == 0) ? horizontal : vertical).add(<String>[...hint.members]);
			}
		}
		return (horizontal, vertical);
	}

	static Map<String, List<String>> getOrAdd(Map<int, Map<String, List<String>>> map, int key) {
		List<Map<String, List<String>>?> value = List<Map<String, List<String>>?>.filled(1, null);
		if (!(dictionaryTryGetValue<int, Map<String, List<String>>>(map, key, value, null))) {
			value[0] = <String, List<String>>{};
			map[key] = value[0]!;
		}
		return value[0]!;
	}

	static void addAligned(List<List<String>> raw, List<List<String>> flattened) {
		List<List<String>> t6747_l = flattened;
		int t6748_n = t6747_l.length;
		for (int t6749_i = 0; t6749_i < t6748_n; t6749_i++) {
			List<String> ids = t6747_l[t6749_i];
			{
				if (ids.length > 1) {
					raw.add(ids);
				}
			}
		}
	}

	static List<List<String>> undeclared(List<List<String>> raw, Set<String> declared) {
		List<List<String>> kept = <List<String>>[];
		List<List<String>> t6750_l = raw;
		int t6751_n = t6750_l.length;
		for (int t6752_i = 0; t6752_i < t6751_n; t6752_i++) {
			List<String> ids = t6750_l[t6752_i];
			{
				bool any = false;
				List<String> t6753_l = ids;
				int t6754_n = t6753_l.length;
				for (int t6755_i = 0; t6755_i < t6754_n; t6755_i++) {
					String id = t6753_l[t6755_i];
					{
						if (declared.contains(id)) {
							any = true;
							break;
						}
					}
				}
				if (!any) {
					kept.add(ids);
				}
			}
		}
		return kept;
	}

	static List<List<String>> flatten(Map<int, Map<String, List<String>>> alignmentMap, String direction, Map<(String, String), String> groupAlignments) {
		Map<String, List<String>> flattened = <String, List<String>>{};
		for (final MapEntry(key: numeric, value: alignments) in alignmentMap.entries) {
			{
				String dir = numeric.toString();
				int count = 0;
				if (alignments.length == 1) {
					flattened[dir] = (orderedDictionaryGetAt<String, List<String>>(alignments, 0)).$2;
					continue;
				}
				for (int i = 0; i < (alignments.length - 1); i++) {
					for (int j = i + 1; j < alignments.length; j++) {
						(String, List<String>) a = orderedDictionaryGetAt<String, List<String>>(alignments, i);
						(String, List<String>) b = orderedDictionaryGetAt<String, List<String>>(alignments, j);
						String aGroup = a.$1;
						List<String> aIds = a.$2;
						String bGroup = b.$1;
						List<String> bIds = b.$2;
						List<String?> alignment = List<String?>.filled(1, null);
						if ((((dictionaryTryGetValue<(String, String), String>(groupAlignments, ArchitectureConstraints.groupKey(aGroup, bGroup), alignment, null)) && (alignment[0]! == direction)) || (aGroup == "default")) || (bGroup == "default")) {
							List<List<String>?> before = List<List<String>?>.filled(1, null);
							flattened[dir] = <String>[...((dictionaryTryGetValue<String, List<String>>(flattened, dir, before, null)) ? before[0]! : (<String>[])), ...aIds, ...bIds];
						} else {
							flattened["${dir}-${(count++).toString()}"] = aIds;
							flattened["${dir}-${(count++).toString()}"] = bIds;
						}
					}
				}
			}
		}
		return List.of(<List<String>>[...(flattened.values)]);
	}

	static void addRelativeConstraints(List<FcoseRelativeConstraint> constraints, List<Map<String, (int, int)>> spatialMaps, List<ArchitectureAlignment> hints, double gap) {
		Set<(String, String)> declaredPairs = <(String, String)>{};
		List<ArchitectureAlignment> t6757_l = hints;
		int t6758_n = t6757_l.length;
		for (int t6759_i = 0; t6759_i < t6758_n; t6759_i++) {
			ArchitectureAlignment hint = t6757_l[t6759_i];
			{
				for (int i = 0; i < (hint.members.length - 1); i++) {
					String? a = hint.members[i];
					String? b = hint.members[i + 1];
					declaredPairs.add((a!, b!));
					declaredPairs.add((b!, a!));
					constraints.add(FcoseRelativeConstraint.ofBoolStringStringDouble(hint.direction == 0, a!, b!, gap));
				}
			}
		}
		List<(int, int, int)?> directions_a = <(int, int, int)?>[(76, -1, 0), (82, 1, 0), (84, 0, 1), (66, 0, -1)];
		int directions_o = 0;
		int directions_n = 4;
		List<Map<String, (int, int)>> t6760_l = spatialMaps;
		int t6761_n = t6760_l.length;
		for (int t6762_i = 0; t6762_i < t6761_n; t6762_i++) {
			Map<String, (int, int)> spatialMap = t6760_l[t6762_i];
			{
				Map<(int, int), String> inverse = <(int, int), String>{};
				for (final MapEntry(key: id, value: t6763_k) in spatialMap.entries) {
					int position_1 = t6763_k.$1;
					int position_2 = t6763_k.$2;
					{
						inverse[(position_1, position_2)] = id;
					}
				}
				Queue<(int, int)> queue = Queue<(int, int)>();
				queue.enqueue((0, 0));
				Set<(int, int)> visited = <(int, int)>{};
				while (queue.count > 0) {
					(int, int) t6765_t = queue.dequeue();
					int current_1 = t6765_t.$1;
					int current_2 = t6765_t.$2;
					visited.add((current_1, current_2));
					List<String?> currentId = List<String?>.filled(1, null);
					if (!(dictionaryTryGetValue<(int, int), String>(inverse, (current_1, current_2), currentId, null))) {
						continue;
					}
					List<(int, int, int)?> t6766_a = directions_a;
					int t6767_o = directions_o;
					int t6768_n = directions_n;
					for (int t6769_i = 0; t6769_i < t6768_n; t6769_i++) {
						(int, int, int) t6770_e = t6766_a[t6767_o + t6769_i]!;
						int direction_1 = t6770_e.$1;
						int direction_2 = t6770_e.$2;
						int direction_3 = t6770_e.$3;
						{
							int dir = direction_1;
							int next_1 = current_1 + direction_2;
							int next_2 = current_2 + direction_3;
							List<String?> nextId = List<String?>.filled(1, null);
							if ((!(dictionaryTryGetValue<(int, int), String>(inverse, (next_1, next_2), nextId, null))) || visited.contains((next_1, next_2))) {
								continue;
							}
							queue.enqueue((next_1, next_2));
							if (declaredPairs.contains((currentId[0]!, nextId[0]!))) {
								continue;
							}
							constraints.add((dir == 76) ? (FcoseRelativeConstraint.ofBoolStringStringDouble(true, nextId[0]!, currentId[0]!, gap)) : ((dir == 82) ? (FcoseRelativeConstraint.ofBoolStringStringDouble(true, currentId[0]!, nextId[0]!, gap)) : ((dir == 84) ? (FcoseRelativeConstraint.ofBoolStringStringDouble(false, nextId[0]!, currentId[0]!, gap)) : (FcoseRelativeConstraint.ofBoolStringStringDouble(false, currentId[0]!, nextId[0]!, gap)))));
						}
					}
				}
			}
		}
	}

	static (String, String) groupKey(String a, String b) {
		return (StringCompareOrdinal.compareOrdinalStringString(a, b) <= 0) ? (a, b) : (b, a);
	}

	static String alignment(int a, int b) {
		return (ArchitectureConstraints.isX(a) != ArchitectureConstraints.isX(b)) ? "bend" : (ArchitectureConstraints.isX(a) ? "horizontal" : "vertical");
	}

	static String? pair(int source, int target) {
		return (source == target) ? null : "${String.fromCharCode(ArchitectureConstraints.letter(source))}${String.fromCharCode(ArchitectureConstraints.letter(target))}";
	}

	static (int, int) shift((int, int) position, String pair) {
		(int, int) t6772_t = position;
		int x = t6772_t.$1;
		int y = t6772_t.$2;
		int lhs = pair.codeUnitAt(0);
		int rhs = pair.codeUnitAt(1);
		if ((lhs == 76) || (lhs == 82)) {
			return ((rhs == 84) || (rhs == 66)) ? (x + ((lhs == 76) ? (-1) : 1), y + ((rhs == 84) ? 1 : (-1))) : (x + ((lhs == 76) ? (-1) : 1), y);
		}
		return ((rhs == 76) || (rhs == 82)) ? (x + ((rhs == 76) ? 1 : (-1)), y + ((lhs == 84) ? 1 : (-1))) : (x, y + ((lhs == 84) ? 1 : (-1)));
	}

	static bool isX(int direction) {
		return (direction == 0) || (direction == 1);
	}

	static int letter(int direction) {
		return (direction == 0) ? 76 : ((direction == 1) ? 82 : ((direction == 2) ? 84 : 66));
	}
}
