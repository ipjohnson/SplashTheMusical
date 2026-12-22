// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLayoutStepOrdinal {
	final Map<String, int> _index = <String, int>{};
	late final List<String?> _range;

	TreemapLayoutStepOrdinal(String? first, List<String?> rest) {
		this._range = (first == null) ? rest : (List<String?>.of(<String?>[first!, ...rest], growable: false));
	}

	String? getItem(String name) {
		Int32List i = Int32List(1);
		if (!(dictionaryTryGetValue<String, int>(this._index, name, i, 0))) {
			this._index[name] = i[0] = this._index.length;
		}
		return this._range[i[0].remainder(this._range.length)];
	}
}
