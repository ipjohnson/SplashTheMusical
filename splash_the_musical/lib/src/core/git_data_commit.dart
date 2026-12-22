// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitDataCommit {
	String? id = null;
	late String branch;
	int kind = 0;
	late List<String> tags;
	String? mergedFrom = null;
	int? customType = null;
	int seq = 0;
	String drawnId = "";
	List<String> parents = <String>[];
	String? message = null;

	GitDataCommit(String? Id, String Branch, int Kind, List<String> Tags, String? MergedFrom, int? CustomType) {
		this.id = Id;
		this.branch = Branch;
		this.kind = Kind;
		this.tags = Tags;
		this.mergedFrom = MergedFrom;
		this.customType = CustomType;
	}

	GitDataCommit._copy(GitDataCommit other) {
		this.id = other.id;
		this.branch = other.branch;
		this.kind = other.kind;
		this.tags = other.tags;
		this.mergedFrom = other.mergedFrom;
		this.customType = other.customType;
		this.seq = other.seq;
		this.drawnId = other.drawnId;
		this.parents = other.parents;
		this.message = other.message;
	}

	GitDataCommit copy() {
		return GitDataCommit._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitDataCommit && this.id == other.id && this.branch == other.branch && this.kind == other.kind && this.tags == other.tags && this.mergedFrom == other.mergedFrom && this.customType == other.customType && this.seq == other.seq && this.drawnId == other.drawnId && this.parents == other.parents && this.message == other.message;
	}

	@override
	int get hashCode => Object.hash(this.id, this.branch, this.kind, this.tags, this.mergedFrom, this.customType, this.seq, this.drawnId, this.parents, this.message);
}
