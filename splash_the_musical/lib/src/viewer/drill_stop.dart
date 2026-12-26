// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class DrillStop {
	late String focus;
	int page = 0;
	String? filter = null;

	DrillStop(String Focus, int Page, String? Filter) {
		this.focus = Focus;
		this.page = Page;
		this.filter = Filter;
	}

	DrillStop._copy(DrillStop other) {
		this.focus = other.focus;
		this.page = other.page;
		this.filter = other.filter;
	}

	DrillStop copy() {
		return DrillStop._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DrillStop && this.focus == other.focus && this.page == other.page && this.filter == other.filter;
	}

	@override
	int get hashCode => Object.hash(this.focus, this.page, this.filter);
}
