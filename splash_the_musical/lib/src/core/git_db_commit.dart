// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitDbCommit {
	int statement = 0;
	int kind = 0;
	int branch = 0;
	int id = 0;
	int parent = 0;
	int otherParent = 0;

	GitDbCommit.ofIntGitCommitKindIntIntIntInt(int Statement, int Kind, int Branch, int Id, int Parent, int OtherParent) {
		this.statement = Statement;
		this.kind = Kind;
		this.branch = Branch;
		this.id = Id;
		this.parent = Parent;
		this.otherParent = OtherParent;
	}

	GitDbCommit();

	GitDbCommit._copy(GitDbCommit other) {
		this.statement = other.statement;
		this.kind = other.kind;
		this.branch = other.branch;
		this.id = other.id;
		this.parent = other.parent;
		this.otherParent = other.otherParent;
	}

	GitDbCommit copy() {
		return GitDbCommit._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitDbCommit && this.statement == other.statement && this.kind == other.kind && this.branch == other.branch && this.id == other.id && this.parent == other.parent && this.otherParent == other.otherParent;
	}

	@override
	int get hashCode => Object.hash(this.statement, this.kind, this.branch, this.id, this.parent, this.otherParent);
}
