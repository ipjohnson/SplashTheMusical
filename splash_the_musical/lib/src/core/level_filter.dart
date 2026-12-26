// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelFilter {
	late final bool Function(LevelRow) _includes;
	late final String name;

	LevelFilter(String name, bool Function(LevelRow) includes) {
		this.name = name;
		this._includes = includes;
	}

	bool includes(LevelRow row) {
		return this._includes(row);
	}
}
