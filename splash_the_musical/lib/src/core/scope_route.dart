// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScopeRoute {
	late List<ScopeHop> hops;
	String? text = null;

	ScopeRoute(List<ScopeHop> Hops, String? Text) {
		this.hops = Hops;
		this.text = Text;
	}

	ScopeRoute._copy(ScopeRoute other) {
		this.hops = other.hops;
		this.text = other.text;
	}

	ScopeRoute copy() {
		return ScopeRoute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScopeRoute && this.hops == other.hops && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.hops, this.text);

	ScopeElement get first {
		return this.hops[0].from;
	}

	ScopeElement get last {
		return this.hops[this.hops.length - 1].to;
	}
}
