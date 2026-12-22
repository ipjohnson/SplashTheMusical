// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScopeBranch {
	ScopeElement? link = null;
	late ScopeElement child;

	ScopeBranch(ScopeElement? Link, ScopeElement Child) {
		this.link = Link;
		this.child = Child;
	}

	ScopeBranch._copy(ScopeBranch other) {
		this.link = other.link;
		this.child = other.child;
	}

	ScopeBranch copy() {
		return ScopeBranch._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScopeBranch && this.link == other.link && this.child == other.child;
	}

	@override
	int get hashCode => Object.hash(this.link, this.child);
}
