// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitLayoutStepCommit {
	late GitDataCommit data;
	int index = 0;

	GitLayoutStepCommit(GitDataCommit Data, int Index) {
		this.data = Data;
		this.index = Index;
	}

	GitLayoutStepCommit._copy(GitLayoutStepCommit other) {
		this.data = other.data;
		this.index = other.index;
	}

	GitLayoutStepCommit copy() {
		return GitLayoutStepCommit._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitLayoutStepCommit && this.data == other.data && this.index == other.index;
	}

	@override
	int get hashCode => Object.hash(this.data, this.index);
}
