// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneNodeMap {
	final Map<String, int> _index = <String, int>{};
	final List<SwimlaneNode> _values = <SwimlaneNode>[];

	SwimlaneNodeMap(List<SwimlaneNode> nodes) {
		List<SwimlaneNode> t2509_l = nodes;
		int t2510_n = t2509_l.length;
		for (int t2511_i = 0; t2511_i < t2510_n; t2511_i++) {
			SwimlaneNode node = t2509_l[t2511_i];
			{
				Int32List at = Int32List(1);
				if (dictionaryTryGetValue<String, int>(this._index, node.id, at, 0)) {
					this._values[at[0]] = node;
				} else {
					this._index[node.id] = this._values.length;
					this._values.add(node);
				}
			}
		}
	}

	List<SwimlaneNode> get values {
		return this._values;
	}

	SwimlaneNode? get(String? id) {
		Int32List at = Int32List(1);
		return ((id != null) && (dictionaryTryGetValue<String, int>(this._index, id!, at, 0))) ? this._values[at[0]] : null;
	}

	bool tryGetValue(String? id, List<SwimlaneNode?> node) {
		node[0] = this.get(id)!;
		return node[0] != null;
	}
}
