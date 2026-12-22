// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

base class ScopeWords {
	late String end;
	late String link;
	late String kinds;

	ScopeWords(String End, String Link, String Kinds) {
		this.end = End;
		this.link = Link;
		this.kinds = Kinds;
	}

	ScopeWords._copy(ScopeWords other) {
		this.end = other.end;
		this.link = other.link;
		this.kinds = other.kinds;
	}

	ScopeWords copy() {
		return ScopeWords._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other.runtimeType == runtimeType && other is ScopeWords && this.end == other.end && this.link == other.link && this.kinds == other.kinds;
	}

	@override
	int get hashCode => Object.hash(this.end, this.link, this.kinds);
}
