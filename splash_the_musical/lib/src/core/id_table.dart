// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IdTable {
	late final Map<String, int> _indexes;
	late final Map<String, int> _lookup;
	late final List<String> _ids;

	IdTable(int capacity) {
		this._indexes = <String, int>{};
		this._lookup = this._indexes;
		this._ids = <String>[];
	}

	int get count {
		return this._ids.length;
	}

	String getItem(int index) {
		return this._ids[index];
	}

	int getOrAdd(Uint16List id_a, int id_o, int id_n) {
		Int32List index = Int32List(1);
		if (dictionaryTryGetValue<String, int>(this._lookup, String.fromCharCodes(id_a, id_o, id_o + id_n), index, 0)) {
			return index[0];
		}
		String text = String.fromCharCodes(id_a, id_o, id_o + id_n);
		index[0] = this._ids.length;
		dictionaryAdd(this._indexes, text, index[0]);
		this._ids.add(text);
		return index[0];
	}

	bool tryGetIndex(Uint16List id_a, int id_o, int id_n, Int32List index) {
		return dictionaryTryGetValue<String, int>(this._lookup, String.fromCharCodes(id_a, id_o, id_o + id_n), index, 0);
	}
}
