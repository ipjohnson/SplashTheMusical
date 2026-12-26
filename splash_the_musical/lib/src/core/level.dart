// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Level {
	late String title;
	String? crumb = null;
	String? note = null;
	List<LevelRow> rows = <LevelRow>[];
	List<LevelFilter> filters = <LevelFilter>[];
	int defaultFilter = 0;

	String get crumbText {
		return this.crumb ?? this.title;
	}

	List<LevelRow> rowsOf(int filter) {
		if (this.filters.length == 0) {
			return this.rows;
		}
		if (filter < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: filter");
		}
		if (filter >= this.filters.length) {
			throw ArgumentError("ArgumentOutOfRangeException: filter");
		}
		List<LevelRow> kept = <LevelRow>[];
		LevelFilter keep = this.filters[filter];
		for (int i = 0; i < this.rows.length; i++) {
			if (keep.includes(this.rows[i])) {
				kept.add(this.rows[i]);
			}
		}
		return kept;
	}
}
