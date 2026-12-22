// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitBuilder {
	final GitDocument _document = GitDocument();

	GitBuilder(int? direction, String? title) {
		this._document.direction = direction;
		this._document.diagramTitle = title;
	}

	GitBuilder commit(String? id, String? tag, int? type) {
		GitCommit commit = GitCommit();
		commit.id = id;
		commit.type = type;
		if (tag != null) {
			commit.tags.add(tag!);
		}
		return this.add(commit);
	}

	GitBuilder branch(String name, double? order) {
		GitBranch t12127_new = GitBranch(name);
		t12127_new.order = order;
		return this.add(t12127_new);
	}

	GitBuilder checkout(String branch) {
		return this.add(GitCheckout(branch));
	}

	GitBuilder merge(String branch, String? id, String? tag) {
		GitMerge merge = GitMerge(branch);
		merge.id = id;
		if (tag != null) {
			merge.tags.add(tag!);
		}
		return this.add(merge);
	}

	GitBuilder cherryPick(String id, String? parent) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		GitCherryPick t12128_new = GitCherryPick();
		t12128_new.id = id;
		t12128_new.parent = parent;
		return this.add(t12128_new);
	}

	GitDocument build() {
		return this._document;
	}

	GitBuilder add(GitStatement statement) {
		this._document.statements.add(statement);
		return this;
	}
}
