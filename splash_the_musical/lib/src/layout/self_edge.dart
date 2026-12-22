// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SelfEdge {
	int v = 0;
	int w = 0;
	String? name = null;
	late LayoutEdge label;

	SelfEdge(int V, int W, String? Name, LayoutEdge Label) {
		this.v = V;
		this.w = W;
		this.name = Name;
		this.label = Label;
	}

	SelfEdge._copy(SelfEdge other) {
		this.v = other.v;
		this.w = other.w;
		this.name = other.name;
		this.label = other.label;
	}

	SelfEdge copy() {
		return SelfEdge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SelfEdge && this.v == other.v && this.w == other.w && this.name == other.name && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.v, this.w, this.name, this.label);
}
