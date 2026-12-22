// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseLayoutEdge {
	late String id;
	late String start;
	late String end;

	CoseLayoutEdge.ofStringStringString(String Id, String Start, String End) {
		this.id = Id;
		this.start = Start;
		this.end = End;
	}

	CoseLayoutEdge();

	CoseLayoutEdge._copy(CoseLayoutEdge other) {
		this.id = other.id;
		this.start = other.start;
		this.end = other.end;
	}

	CoseLayoutEdge copy() {
		return CoseLayoutEdge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CoseLayoutEdge && this.id == other.id && this.start == other.start && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.id, this.start, this.end);
}
