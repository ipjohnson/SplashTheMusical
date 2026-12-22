// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4DbItem {
	final Map<String, C4Value> _fields = <String, C4Value>{};

	C4Value? getItem(String name) {
		List<C4Value?> value = List<C4Value?>.filled(1, null);
		return (dictionaryTryGetValue<String, C4Value>(this._fields, name, value, C4Value())) ? value[0]! : null;
	}

	void setItem(String name, C4Value? value) {
		if (value != null) {
			this._fields[name] = value!;
		} else {
			dictionaryRemove(this._fields, name);
		}
	}

	String? textOf(String name) {
		return (this.getItem(name) == null) ? null : this.getItem(name)!.wrappedText;
	}

	String? stringOf(String name) {
		return (this.getItem(name) == null) ? null : this.getItem(name)!.text;
	}
}
