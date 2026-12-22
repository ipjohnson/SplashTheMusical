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
				(List<GitDbCommit?>, int, int) t12134_r = db.commits;
				List<GitDbCommit?> t12131_a = t12134_r.$1;
				int t12132_o = t12134_r.$2;
				int t12133_n = t12134_r.$3;
				if (t12133_n > tags.length) {
					tags.add(GitData.tagsOf(statement, db));
				}
			}
			List<GitDataBranch> branches = <GitDataBranch>[GitDataBranch(db.branchName(0), null)];
			List<GitStatement> t12135_l = document.statements;
			int t12136_n = t12135_l.length;
			for (int t12137_i = 0; t12137_i < t12136_n; t12137_i++) {
				GitStatement statement = t12135_l[t12137_i];
				{
					GitBranch? branch = null;
					if ((branch = statement is GitBranch ? statement as GitBranch : null) != null) {
						branches.add(GitDataBranch(db.branchName(branches.length), branch!.order ?? 0.0));
					}
				}
			}
			(List<GitDbCommit?>, int, int) t12141_r = db.commits;
			List<GitDbCommit?> t12138_a = t12141_r.$1;
			int t12139_o = t12141_r.$2;
			int t12140_n = t12141_r.$3;
			List<GitDataCommit?> bySeq = List<GitDataCommit?>.filled(t12140_n, null);
			(List<GitDbCommit?>, int, int) t12145_r = db.commits;
			List<GitDbCommit?> t12142_a = t12145_r.$1;
			int t12143_o = t12145_r.$2;
			int t12144_n = t12145_r.$3;
			List<GitDataCommit> commits = <GitDataCommit>[];
			for (int seq = 0; seq < db.commits.$3; seq++) {
				if (!db.isKept(seq)) {
					continue;
				}
				(List<GitDbCommit?>, int, int) t12149_r = db.commits;
				List<GitDbCommit?> t12146_a = t12149_r.$1;
				int t12147_o = t12149_r.$2;
				int t12148_n = t12149_r.$3;
				GitDbCommit commit = t12146_a[t12147_o + seq]!;
				GitMerge? merge = (commit.kind == 3) ? (document.statements[commit.statement] as GitMerge) : null;
				List<String> parents = <String>[];
				if (commit.parent != (-2147483648)) {
					parents.add(GitData.drawnId(commit.parent, db));
					if (commit.otherParent != (-2147483648)) {
						parents.add(GitData.drawnId(commit.otherParent, db));
					}
				}
				String? t12150_b = db.idOf(commit.id);
				String t12151_b = db.branchName(commit.branch);
				String? t12156_c;
				if (merge == null) {
					t12156_c = null;
				} else {
					(List<GitDbCommit?>, int, int) t12155_r = db.commits;
					List<GitDbCommit?> t12152_a = t12155_r.$1;
					int t12153_o = t12155_r.$2;
					int t12154_n = t12155_r.$3;
					t12156_c = db.branchName(t12152_a[t12153_o + db.resolve(commit.otherParent)]!.branch);
				}
				GitDataCommit data = GitDataCommit(t12150_b, t12151_b, commit.kind, tags[seq], t12156_c, (merge == null) ? null : merge!.type);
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
				(List<GitDbCommit?>, int, int) t12160_r = db.commits;
				List<GitDbCommit?> t12157_a = t12160_r.$1;
				int t12158_o = t12160_r.$2;
				int t12159_n = t12160_r.$3;
				int id = t12157_a[t12158_o + seq]!.id;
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
		GitStatement t12161_s = statement;
		if ((commit = t12161_s is GitCommit ? t12161_s as GitCommit : null) != null) {
			List<String?> sanitized = List<String?>.filled(commit!.tags.length, null);
			for (int i = 0; i < sanitized.length; i++) {
				sanitized[i] = FlowchartLabels.sanitizedString(commit!.tags[i]);
			}
			return sanitized.cast<String>();
		} else if ((merge = t12161_s is GitMerge ? t12161_s as GitMerge : null) != null) {
			return <String>[...merge!.tags];
		} else if (((cherryPick = t12161_s is GitCherryPick ? t12161_s as GitCherryPick : null) != null) && (cherryPick!.tags.length > 0)) {
			List<String> tags = <String>[];
			List<String> t12162_l = cherryPick!.tags;
			int t12163_n = t12162_l.length;
			for (int t12164_i = 0; t12164_i < t12163_n; t12164_i++) {
				String tag = t12162_l[t12164_i];
				{
					String text = FlowchartLabels.sanitizedString(tag);
					if (text.length > 0) {
						tags.add(text);
					}
				}
			}
			return tags;
		} else {
			(List<GitDbCommit?>, int, int) t12168_r = db.commits;
			List<GitDbCommit?> t12165_a = t12168_r.$1;
			int t12166_o = t12168_r.$2;
			int t12167_n = t12168_r.$3;
			int source = t12165_a[t12166_o + (t12167_n - 1)]!.otherParent;
			(List<GitDbCommit?>, int, int) t12172_r = db.commits;
			List<GitDbCommit?> t12169_a = t12172_r.$1;
			int t12170_o = t12172_r.$2;
			int t12171_n = t12172_r.$3;
			bool merged = t12169_a[t12170_o + db.resolve(source)]!.kind == 3;
			String parent = FlowchartLabels.sanitizedString((statement as GitCherryPick).parent ?? "");
			return <String>["cherry-pick:${db.idOf(source) ?? ""}${merged ? "|parent:${parent}" : ""}"];
		}
	}
}
