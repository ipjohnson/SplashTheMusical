// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateOverlay {
	late final String id;
	AnimationElement owner = AnimationElement();
	int kind = 0;
	late List<AnimationElement> members;
	int characters = 0;
	int? role = null;
	String text = "";
	int slots = 0;
	int slot = 0;
	bool initial = false;
	final List<(TimeSpan, bool)> changes = <(TimeSpan, bool)>[];

	StateOverlay(String id, AnimationElement owner, int kind) {
		this.id = id;
		this.owner = owner;
		this.kind = kind;
		this.members = <AnimationElement>[owner];
	}

	bool get onElement {
		int t5022_p;
		return !(((((t5022_p = this.kind) == 6) || (t5022_p == 7)) || (t5022_p == 8)) || (t5022_p == 13));
	}

	bool get inElement {
		int t5023_p;
		return ((t5023_p = this.kind) == 15) || (t5023_p == 16);
	}

	bool get shownAtEnd {
		return (this.changes.length > 0) ? this.changes[this.changes.length - 1].$2 : this.initial;
	}
}
