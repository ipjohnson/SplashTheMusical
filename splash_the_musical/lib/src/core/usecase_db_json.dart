// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDbJson {
	late String id;
	late List<UsecaseJsonRow> rows;
	late List<String> classes;
	late List<String> styles;

	UsecaseDbJson(String Id, List<UsecaseJsonRow> Rows, List<String> Classes, List<String> Styles) {
		this.id = Id;
		this.rows = Rows;
		this.classes = Classes;
		this.styles = Styles;
	}

	UsecaseDbJson._copy(UsecaseDbJson other) {
		this.id = other.id;
		this.rows = other.rows;
		this.classes = other.classes;
		this.styles = other.styles;
	}

	UsecaseDbJson copy() {
		return UsecaseDbJson._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseDbJson && this.id == other.id && this.rows == other.rows && this.classes == other.classes && this.styles == other.styles;
	}

	@override
	int get hashCode => Object.hash(this.id, this.rows, this.classes, this.styles);
}
