// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScreenWords extends ScopeWords {
	late Map<String, String> where;
	late Map<String, String> captions;

	ScreenWords(Map<String, String> Where, Map<String, String> Captions) : super("element", "link", "element") {
		this.where = Where;
		this.captions = Captions;
	}

	ScreenWords._copy(ScreenWords other) : super._copy(other) {
		this.where = other.where;
		this.captions = other.captions;
	}

	ScreenWords copy() {
		return ScreenWords._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is ScreenWords && this.where == other.where && this.captions == other.captions;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.where, this.captions);
}
