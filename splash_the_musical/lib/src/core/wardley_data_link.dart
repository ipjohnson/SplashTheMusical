// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDataLink {
	late String source;
	late String target;
	bool dashed = false;
	String? label = null;
	int? flow = null;

	WardleyDataLink(String Source, String Target, bool Dashed, String? Label, int? Flow) {
		this.source = Source;
		this.target = Target;
		this.dashed = Dashed;
		this.label = Label;
		this.flow = Flow;
	}

	WardleyDataLink._copy(WardleyDataLink other) {
		this.source = other.source;
		this.target = other.target;
		this.dashed = other.dashed;
		this.label = other.label;
		this.flow = other.flow;
	}

	WardleyDataLink copy() {
		return WardleyDataLink._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyDataLink && this.source == other.source && this.target == other.target && this.dashed == other.dashed && this.label == other.label && this.flow == other.flow;
	}

	@override
	int get hashCode => Object.hash(this.source, this.target, this.dashed, this.label, this.flow);
}
