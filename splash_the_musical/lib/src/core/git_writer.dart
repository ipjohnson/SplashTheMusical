// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GitWriter {

	static void write(GitDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		GitWriter.check(document);
		StringBuffer body = StringBuffer();
		int? t12322_s;
		(body..write((((t12322_s = document.direction) == null) ? "gitGraph\n" : (((t12322_s != null) && (t12322_s! == 1)) ? "gitGraph TB:\n" : (((t12322_s != null) && (t12322_s! == 2)) ? "gitGraph BT:\n" : "gitGraph LR:\n"))) ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			GitWriter.checkLine(line, title!, 23);
			(((((body..write("    " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			GitWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 22);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			if (CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) {
				GitWriter.checkLine("accDescr: ${accDescr!}", accDescr!, 21);
			} else {
				GitWriter.checkLine("accDescr {\n${accDescr!}\n}", accDescr!, 21);
			}
		}
		PreambleWriter.writeAccessibility(body, document, "    ");
		List<GitStatement> t12326_l = document.statements;
		int t12327_n = t12326_l.length;
		for (int t12328_i = 0; t12328_i < t12327_n; t12328_i++) {
			GitStatement statement = t12326_l[t12328_i];
			{
				(body..write("    " ?? ""));
				GitWriter.writeStatement(body, statement);
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeStatement(StringBuffer output, GitStatement statement) {
		GitCommit? commit = null;
		GitBranch? branch = null;
		GitMerge? merge = null;
		GitCheckout? checkout = null;
		GitCherryPick? cherryPick = null;
		GitStatement t12329_s = statement;
		if ((commit = t12329_s is GitCommit ? t12329_s as GitCommit : null) != null) {
			(output..write("commit" ?? ""));
			GitWriter.option(output, "id", commit!.id);
			GitWriter.option(output, "msg", commit!.message);
			GitWriter.tags(output, commit!.tags);
			GitWriter.type(output, commit!.type);
		} else if ((branch = t12329_s is GitBranch ? t12329_s as GitBranch : null) != null) {
			(output..write("branch " ?? ""));
			GitWriter.name(output, branch!.name);
			double? t12330_p;
			if ((t12330_p = branch!.order) != null) {
				(output..write(" order: " ?? ""));
				GitWriter.number(output, t12330_p!);
			}
		} else if ((merge = t12329_s is GitMerge ? t12329_s as GitMerge : null) != null) {
			(output..write("merge " ?? ""));
			GitWriter.name(output, merge!.branch);
			GitWriter.option(output, "id", merge!.id);
			GitWriter.tags(output, merge!.tags);
			GitWriter.type(output, merge!.type);
		} else if ((checkout = t12329_s is GitCheckout ? t12329_s as GitCheckout : null) != null) {
			(output..write("checkout " ?? ""));
			GitWriter.name(output, checkout!.branch);
		} else if ((cherryPick = t12329_s is GitCherryPick ? t12329_s as GitCherryPick : null) != null) {
			(output..write("cherry-pick" ?? ""));
			GitWriter.option(output, "id", cherryPick!.id);
			GitWriter.option(output, "parent", cherryPick!.parent);
			GitWriter.tags(output, cherryPick!.tags);
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void option(StringBuffer output, String name, String? value) {
		if (value != null) {
			((((output..writeCharCode(32))..write(name ?? "")))..write(": " ?? ""));
			PieWriter.writeLabel(output, value!);
		}
	}

	static void tags(StringBuffer output, List<String> tags) {
		List<String> t12331_l = tags;
		int t12332_n = t12331_l.length;
		for (int t12333_i = 0; t12333_i < t12332_n; t12333_i++) {
			String tag = t12331_l[t12333_i];
			{
				if (tag == null) {
					throw ArgumentError("ArgumentNullException: tags");
				}
				GitWriter.option(output, "tag", tag);
			}
		}
	}

	static void type(StringBuffer output, int? type) {
		if (type != null) {
			(((output..write(" type: " ?? "")))..write(((type! == 1) ? "REVERSE" : ((type! == 2) ? "HIGHLIGHT" : "NORMAL")) ?? ""));
		}
	}

	static void name(StringBuffer output, String name) {
		if (GitLexer.isReference(chars(name), 0, name.length)) {
			(output..write(name ?? ""));
		} else {
			PieWriter.writeLabel(output, name);
		}
	}

	static void number(StringBuffer output, double value) {
		if (DoubleTests.isNegative(value) || (!(DoubleTests.isInteger(value) || (value == double.infinity)))) {
			throw ArgumentError("ArgumentException");
		}
		PieWriter.writeNumber(output, value);
	}

	static void check(GitDocument document) {
		GitDb db = GitDb.start();
		try {
			for (int i = 0; i < document.statements.length; i++) {
				String? error = null;
				if ((error = db.apply(document.statements[i], i)) != null) {
					throw ArgumentError("ArgumentException");
				}
			}
		} finally {
			db.dispose();
		}
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 23) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 22) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 23) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 22) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t12341_b = length != statement.length;
			if (!t12341_b) {
				int t12340_p = read.asSpan();
				Uint16List t12337_a = read._items ?? emptyU16;
				int t12338_o = t12340_p ~/ 67108864;
				int t12339_n = t12340_p % 67108864;
				t12341_b = !CharSpan.sequenceEqual(t12337_a, t12338_o, t12339_n, chars(value), 0, value.length);
			}
			if (t12341_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
