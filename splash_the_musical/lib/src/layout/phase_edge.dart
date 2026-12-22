// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PhaseEdge {
	late String id;
	late String src;
	late String dst;
	late SwimlaneEdge ref_;

	PhaseEdge(String Id, String Src, String Dst, SwimlaneEdge Ref) {
		this.id = Id;
		this.src = Src;
		this.dst = Dst;
		this.ref_ = Ref;
	}

	PhaseEdge._copy(PhaseEdge other) {
		this.id = other.id;
		this.src = other.src;
		this.dst = other.dst;
		this.ref_ = other.ref_;
	}

	PhaseEdge copy() {
		return PhaseEdge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PhaseEdge && this.id == other.id && this.src == other.src && this.dst == other.dst && this.ref_ == other.ref_;
	}

	@override
	int get hashCode => Object.hash(this.id, this.src, this.dst, this.ref_);
}
