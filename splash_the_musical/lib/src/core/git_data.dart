// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitData {
	late final List<GitDataBranch> branches;
	late final List<GitDataCommit> commits;
	late final List<GitDataCommit> mapOrder;

	GitData(List<GitDataBranch> branches, List<GitDataCommit> commits, List<GitDataCommit> mapOrder) {
		this.branches = branches;
		this.commits = commits;
		this.mapOrder = mapOrder;
	}

	static GitData build(GitDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		GitDb db = GitDb.start();
		try {
			List<List<String>> tags = <List<String>>[];
			for (int i = 0; i < document.statements.length; i++) {
				GitStatement statement = document.statements[i];
				String? error = null;
				if ((error = db.apply(statement, i)) != null) {
					throw ArgumentError("ArgumentException");
				}
				(List<GitDbCommit?>, int, int) t12027_r = db.commits;
				List<GitDbCommit?> t12024_a = t12027_r.$1;
				int t12025_o = t12027_r.$2;
				int t12026_n = t12027_r.$3;
				if (t12026_n > tags.length) {
					tags.add(GitData.tagsOf(statement, db));
				}
			}
			List<GitDataBranch> branches = <GitDataBranch>[GitDataBranch(db.branchName(0), null)];
			List<GitStatement> t12028_l = document.statements;
			int t12029_n = t12028_l.length;
			for (int t12030_i = 0; t12030_i < t12029_n; t12030_i++) {
				GitStatement statement = t12028_l[t12030_i];
				{
					GitBranch? branch = null;
					if ((branch = statement is GitBranch ? statement as GitBranch : null) != null) {
						branches.add(GitDataBranch(db.branchName(branches.length), branch!.order ?? 0.0));
					}
				}
			}
			(List<GitDbCommit?>, int, int) t12034_r = db.commits;
			List<GitDbCommit?> t12031_a = t12034_r.$1;
			int t12032_o = t12034_r.$2;
			int t12033_n = t12034_r.$3;
			List<GitDataCommit?> bySeq = List<GitDataCommit?>.filled(t12033_n, null);
			(List<GitDbCommit?>, int, int) t12038_r = db.commits;
			List<GitDbCommit?> t12035_a = t12038_r.$1;
			int t12036_o = t12038_r.$2;
			int t12037_n = t12038_r.$3;
			List<GitDataCommit> commits = <GitDataCommit>[];
			for (int seq = 0; seq < db.commits.$3; seq++) {
				if (!db.isKept(seq)) {
					continue;
				}
				(List<GitDbCommit?>, int, int) t12042_r = db.commits;
				List<GitDbCommit?> t12039_a = t12042_r.$1;
				int t12040_o = t12042_r.$2;
				int t12041_n = t12042_r.$3;
				GitDbCommit commit = t12039_a[t12040_o + seq]!;
				GitMerge? merge = (commit.kind == 3) ? (document.statements[commit.statement] as GitMerge) : null;
				List<String> parents = <String>[];
				if (commit.parent != (-2147483648)) {
					parents.add(GitData.drawnId(commit.parent, db));
					if (commit.otherParent != (-2147483648)) {
						parents.add(GitData.drawnId(commit.otherParent, db));
					}
				}
				String? t12043_b = db.idOf(commit.id);
				String t12044_b = db.branchName(commit.branch);
				String? t12049_c;
				if (merge == null) {
					t12049_c = null;
				} else {
					(List<GitDbCommit?>, int, int) t12048_r = db.commits;
					List<GitDbCommit?> t12045_a = t12048_r.$1;
					int t12046_o = t12048_r.$2;
					int t12047_n = t12048_r.$3;
					t12049_c = db.branchName(t12045_a[t12046_o + db.resolve(commit.otherParent)]!.branch);
				}
				GitDataCommit data = GitDataCommit(t12043_b, t12044_b, commit.kind, tags[seq], t12049_c, (merge == null) ? null : merge!.type);
				data.seq = seq;
				data.drawnId = GitData.drawnId(commit.id, db);
				data.parents = parents;
				data.message = ((document.statements[commit.statement] is GitCommit ? document.statements[commit.statement] as GitCommit : null) == null) ? null : (document.statements[commit.statement] is GitCommit ? document.statements[commit.statement] as GitCommit : null)!.message;
				bySeq[seq] = data;
				commits.add(data);
			}
			List<GitDataCommit> mapOrder = <GitDataCommit>[];
			Set<int> used = <int>{};
			for (int seq = 0; seq < db.commits.$3; seq++) {
				(List<GitDbCommit?>, int, int) t12053_r = db.commits;
				List<GitDbCommit?> t12050_a = t12053_r.$1;
				int t12051_o = t12053_r.$2;
				int t12052_n = t12053_r.$3;
				int id = t12050_a[t12051_o + seq]!.id;
				if ((id < 0) || used.add(id)) {
					mapOrder.add(bySeq[db.resolve(id)]!);
				}
			}
			return GitData(branches, commits, mapOrder);
		} finally {
			db.dispose();
		}
	}

	static String generatedId(int seq) {
		int digits_n = 7;
		int digits_o = stack.allocU16(digits_n);
		Uint16List digits_a = stack.u16;
		final digits_ma = digits_a;
		final digits_mo = digits_o;
		try {
			int state = (((seq.toUnsigned(32)) * 2654435761).toUnsigned(32)) ^ 2654435769;
			for (int i = 0; i < digits_n; i++) {
				state = state ^ ((state << 13).toUnsigned(32));
				state = state ^ (state >> 17);
				state = state ^ ((state << 5).toUnsigned(32));
				digits_a[digits_o + i] = "0123456789abde".codeUnitAt((state.remainder("0123456789abde".length.toUnsigned(32))).toSigned(32));
			}
			return "${seq}-${String.fromCharCodes(digits_a, digits_o, digits_o + digits_n)}";
		} finally {
			stack.freeU16(digits_ma, digits_mo);
		}
	}

	static String drawnId(int reference, GitDb db) {
		return db.idOf(reference) ?? GitData.generatedId(~reference);
	}

	static List<String> tagsOf(GitStatement statement, GitDb db) {
		GitCommit? commit = null;
		GitMerge? merge = null;
		GitCherryPick? cherryPick = null;
		GitStatement t12054_s = statement;
		if ((commit = t12054_s is GitCommit ? t12054_s as GitCommit : null) != null) {
			List<String?> sanitized = List<String?>.filled(commit!.tags.length, null);
			for (int i = 0; i < sanitized.length; i++) {
				sanitized[i] = FlowchartLabels.sanitizedString(commit!.tags[i]);
			}
			return sanitized.cast<String>();
		} else if ((merge = t12054_s is GitMerge ? t12054_s as GitMerge : null) != null) {
			return <String>[...merge!.tags];
		} else if (((cherryPick = t12054_s is GitCherryPick ? t12054_s as GitCherryPick : null) != null) && (cherryPick!.tags.length > 0)) {
			List<String> tags = <String>[];
			List<String> t12055_l = cherryPick!.tags;
			int t12056_n = t12055_l.length;
			for (int t12057_i = 0; t12057_i < t12056_n; t12057_i++) {
				String tag = t12055_l[t12057_i];
				{
					String text = FlowchartLabels.sanitizedString(tag);
					if (text.length > 0) {
						tags.add(text);
					}
				}
			}
			return tags;
		} else {
			(List<GitDbCommit?>, int, int) t12061_r = db.commits;
			List<GitDbCommit?> t12058_a = t12061_r.$1;
			int t12059_o = t12061_r.$2;
			int t12060_n = t12061_r.$3;
			int source = t12058_a[t12059_o + (t12060_n - 1)]!.otherParent;
			(List<GitDbCommit?>, int, int) t12065_r = db.commits;
			List<GitDbCommit?> t12062_a = t12065_r.$1;
			int t12063_o = t12065_r.$2;
			int t12064_n = t12065_r.$3;
			bool merged = t12062_a[t12063_o + db.resolve(source)]!.kind == 3;
			String parent = FlowchartLabels.sanitizedString((statement as GitCherryPick).parent ?? "");
			return <String>["cherry-pick:${db.idOf(source) ?? ""}${merged ? "|parent:${parent}" : ""}"];
		}
	}
}
