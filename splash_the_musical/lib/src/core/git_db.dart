// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitDb {
	static const String MainBranch = "main";
	static const int None = -2147483648;
	PooledStringTable _branches = PooledStringTable();
	PooledInts _heads = PooledInts();
	PooledStringTable _ids = PooledStringTable();
	PooledInts _latest = PooledInts();
	PooledList<GitDbCommit> _commits = PooledList<GitDbCommit>();
	int _current = 0;

	GitDb();

	GitDb._copy(GitDb other) {
		this._branches = other._branches.copy();
		this._heads = other._heads.copy();
		this._ids = other._ids.copy();
		this._latest = other._latest.copy();
		this._commits = other._commits.copy();
		this._current = other._current;
	}

	GitDb copy() {
		return GitDb._copy(this);
	}

	static GitDb start() {
		GitDb db = GitDb();
		db._branches.getOrAddString("main");
		db._heads.add(-2147483648);
		return db;
	}

	(List<GitDbCommit?>, int, int) get commits {
		int t12176_p = this._commits.asSpan();
		List<GitDbCommit?> t12173_a = this._commits._items ?? (const <GitDbCommit?>[]);
		int t12174_o = t12176_p ~/ 67108864;
		int t12175_n = t12176_p % 67108864;
		return (t12173_a, t12174_o, t12175_n);
	}

	int get branchCount {
		return this._branches.count;
	}

	String branchName(int branch) {
		return this._branches.getItem(branch);
	}

	bool isKept(int seq) {
		return (this._commits.getItem(seq).id < 0) || (this._latest.getItem(this._commits.getItem(seq).id) == seq);
	}

	String? idOf(int reference) {
		return (reference >= 0) ? this._ids.getItem(reference) : null;
	}

	int resolve(int reference) {
		return (reference >= 0) ? this._latest.getItem(reference) : (~reference);
	}

	void dispose() {
		this._branches.dispose();
		this._heads.dispose();
		this._ids.dispose();
		this._latest.dispose();
		this._commits.dispose();
	}

	String? apply(GitStatement statement, int index) {
		GitCommit? commit = null;
		GitBranch? branch = null;
		GitMerge? merge = null;
		GitCheckout? checkout = null;
		GitCherryPick? cherryPick = null;
		return ((commit = statement is GitCommit ? statement as GitCommit : null) != null) ? this.commit(commit!, index) : (((branch = statement is GitBranch ? statement as GitBranch : null) != null) ? this.branch(branch!) : (((merge = statement is GitMerge ? statement as GitMerge : null) != null) ? this.merge(merge!, index) : (((checkout = statement is GitCheckout ? statement as GitCheckout : null) != null) ? this.checkout(checkout!.branch) : (((cherryPick = statement is GitCherryPick ? statement as GitCherryPick : null) != null) ? this.cherryPick(cherryPick!, index) : (throw ArgumentError("ArgumentException"))))));
	}

	String? commit(GitCommit commit, int index) {
		String id = (commit.id == null) ? "" : FlowchartLabels.sanitizedString(commit.id!);
		int? t12177_s;
		int kind = (((t12177_s = commit.type) != null) && (t12177_s! == 1)) ? 1 : (((t12177_s != null) && (t12177_s! == 2)) ? 2 : 0);
		this.add(index, kind, id, this._heads.getItem(this._current), -2147483648);
		return null;
	}

	String? branch(GitBranch branch) {
		String name = FlowchartLabels.sanitizedString(branch.name);
		if (this._branches.tryGetIndex(chars(name), 0, name.length, Int32List(1))) {
			return "Trying to create an existing branch. (Help: Either use a new name if you want create a new branch or try using \"checkout ${name}\")";
		}
		this._branches.getOrAddString(name);
		this._heads.add(this._heads.getItem(this._current));
		this._current = this._branches.count - 1;
		return null;
	}

	String? checkout(String branch) {
		String name = FlowchartLabels.sanitizedString(branch);
		Int32List index = Int32List(1);
		if (!this._branches.tryGetIndex(chars(name), 0, name.length, index)) {
			return "Trying to checkout branch which is not yet created. (Help try using \"branch ${name}\")";
		}
		this._current = index[0];
		return null;
	}

	String? merge(GitMerge merge, int index) {
		String other = FlowchartLabels.sanitizedString(merge.branch);
		String? given = null;
		String id = (((given = merge.id) != null) && (given!.length > 0)) ? FlowchartLabels.sanitizedString(given!) : "";
		int t12180_p;
		int current = (((identical(t12180_p = this._heads.getItem(this._current), t12180_p)) || true) && (t12180_p != (-2147483648))) ? this.resolve(t12180_p) : (-1);
		Int32List otherBranch = Int32List(1);
		bool exists = this._branches.tryGetIndex(chars(other), 0, other.length, otherBranch);
		int otherHead = exists ? this._heads.getItem(otherBranch[0]) : (-2147483648);
		int otherCommit = (otherHead != (-2147483648)) ? this.resolve(otherHead) : (-1);
		if (((current >= 0) && (otherCommit >= 0)) && (this._commits.getItem(current).branch == otherBranch[0])) {
			return "Cannot merge branch '${other}' into itself.";
		}
		if (exists && (otherBranch[0] == this._current)) {
			return "Incorrect usage of \"merge\". Cannot merge a branch to itself";
		}
		if (current < 0) {
			return "Incorrect usage of \"merge\". Current branch (${this._branches.getItem(this._current)})has no commits";
		}
		if (!exists) {
			return "Incorrect usage of \"merge\". Branch to be merged (${other}) does not exist";
		}
		if (otherCommit < 0) {
			return "Incorrect usage of \"merge\". Branch to be merged (${other}) has no commits";
		}
		if (current == otherCommit) {
			return "Incorrect usage of \"merge\". Both branches have same head";
		}
		if ((id.length > 0) && this._ids.tryGetIndex(chars(id), 0, id.length, Int32List(1))) {
			return "Incorrect usage of \"merge\". Commit with id:${id} already exists, use different custom id";
		}
		this.add(index, 3, id, this._heads.getItem(this._current), otherHead);
		return null;
	}

	String? cherryPick(GitCherryPick cherryPick, int index) {
		String Missing = "Incorrect usage of \"cherryPick\". Source commit id should exist and provided";
		String id = (cherryPick.id == null) ? "" : FlowchartLabels.sanitizedString(cherryPick.id!);
		Int32List source = Int32List(1);
		if ((id.length == 0) || (!this._ids.tryGetIndex(chars(id), 0, id.length, source))) {
			return "Incorrect usage of \"cherryPick\". Source commit id should exist and provided";
		}
		GitDbCommit commit = this._commits.getItem(this._latest.getItem(source[0]));
		String parent = (cherryPick.parent == null) ? "" : FlowchartLabels.sanitizedString(cherryPick.parent!);
		if (((parent.length > 0) && (this.idOf(commit.parent) != parent)) && (this.idOf(commit.otherParent) != parent)) {
			return "Invalid operation: The specified parent commit is not an immediate parent of the cherry-picked commit.";
		}
		if ((commit.kind == 3) && (parent.length == 0)) {
			return "Incorrect usage of cherry-pick: If the source commit is a merge commit, an immediate parent commit must be specified.";
		}
		if (commit.branch == this._current) {
			return "Incorrect usage of \"cherryPick\". Source commit is already on current branch";
		}
		if (this._heads.getItem(this._current) == (-2147483648)) {
			return "Incorrect usage of \"cherry-pick\". Current branch (${this._branches.getItem(this._current)})has no commits";
		}
		this.add(index, 4, "", this._heads.getItem(this._current), source[0]);
		return null;
	}

	void add(int statement, int kind, String id, int parent, int otherParent) {
		int seq = this._commits.count;
		Int32List reference = Int32List(1);
		if (id.length == 0) {
			reference[0] = ~seq;
		} else if (this._ids.tryGetIndex(chars(id), 0, id.length, reference)) {
			this._latest.setItem(reference[0], seq);
		} else {
			reference[0] = this._ids.getOrAddString(id);
			this._latest.add(seq);
		}
		this._commits.add(GitDbCommit.ofIntGitCommitKindIntIntIntInt(statement, kind, this._current, reference[0], parent, otherParent));
		this._heads.setItem(this._current, reference[0]);
	}
}
