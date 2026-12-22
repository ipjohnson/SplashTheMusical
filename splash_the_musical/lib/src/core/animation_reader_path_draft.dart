// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderPathDraft {
	late List<ScopeElement> nodes;
	late List<ScopeHop> hops;

	AnimationReaderPathDraft(List<ScopeElement> Nodes, List<ScopeHop> Hops) {
		this.nodes = Nodes;
		this.hops = Hops;
	}

	AnimationReaderPathDraft._copy(AnimationReaderPathDraft other) {
		this.nodes = other.nodes;
		this.hops = other.hops;
	}

	AnimationReaderPathDraft copy() {
		return AnimationReaderPathDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderPathDraft && this.nodes == other.nodes && this.hops == other.hops;
	}

	@override
	int get hashCode => Object.hash(this.nodes, this.hops);
}
