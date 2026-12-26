// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class DataLevels {
	static const int LineLength = 72;

	static LevelTree tree(DataTree data, int format) {
		DataNode root = data.root;
		String note = DataLevels.join(DataLevels.formatName(format), DataLevels.summary(root));
		Level t8572_c;
		if (root.kind == 3) {
			Level t8573_new = Level();
			t8573_new.title = "root";
			t8573_new.note = note;
			t8573_new.rows = <LevelRow>[DataLevels.row("value", root)];
			t8572_c = t8573_new;
		} else {
			t8572_c = DataLevels.levelOf("root", root, note);
		}
		Level top = t8572_c;
		LevelTree tree = LevelTree(top);
		List<DataNode> t8574_l = data.definitions;
		int t8575_n = t8574_l.length;
		for (int t8576_i = 0; t8576_i < t8575_n; t8576_i++) {
			DataNode node = t8574_l[t8576_i];
			{
				tree.define(node.definition!, () => DataLevels.levelOf(node.definition!, node, DataLevels.summary(node)));
			}
		}
		return tree;
	}

	static String preview(DataNode node) {
		int t8577_s;
		return ((t8577_s = node.kind) == 0) ? ((node.entries.length == 1) ? "{ 1 key }" : "{ ${DataLevels.count(node.entries.length)} keys }") : ((t8577_s == 1) ? ((node.entries.length == 1) ? "[ 1 item ]" : "[ ${DataLevels.count(node.entries.length)} items ]") : ((t8577_s == 2) ? ((node.entries.length == 1) ? "1 document" : "${DataLevels.count(node.entries.length)} documents") : ((t8577_s == 4) ? DataLevels.preview(node.target!) : (node.isString ? DataLevels.stringPreview(node.text) : node.text))));
	}

	static Level levelOf(String title, DataNode node, String note) {
		if (node.kind == 3) {
			return DataLevels.textLevel(title, node.text, note);
		}
		List<LevelRow?> rows = List<LevelRow?>.filled(node.entries.length, null);
		for (int i = 0; i < rows.length; i++) {
			DataEntry entry = node.entries[i];
			rows[i] = (node.kind == 2) ? DataLevels.documentRow(entry.key, entry.value) : DataLevels.row(entry.key, entry.value);
		}
		Level t8578_new = Level();
		t8578_new.title = title;
		t8578_new.note = note;
		t8578_new.rows = rows.cast<LevelRow>();
		return t8578_new;
	}

	static LevelRow row(String key, DataNode node) {
		if (node.kind == 4) {
			DataNode target = node.target!;
			LevelRow t8579_new = LevelRow();
			t8579_new.name = key;
			t8579_new.type = target.type;
			t8579_new.preview = DataLevels.preview(target);
			t8579_new.badges = <LevelMark>[LevelMark.ofStringLevelTone("*${node.text}", 4)];
			t8579_new.reference = target.opens ? target.definition : null;
			return t8579_new;
		}
		String? anchor = null;
		LevelRow t8580_new = LevelRow();
		t8580_new.name = key;
		t8580_new.type = node.type;
		t8580_new.preview = DataLevels.preview(node);
		t8580_new.badges = ((anchor = node.anchor) != null) ? (<LevelMark>[LevelMark.ofStringLevelTone("&${anchor!}", 4)]) : (<LevelMark>[]);
		t8580_new.child = node.opens ? (() => DataLevels.levelOf(key, node, DataLevels.summary(node))) : null;
		return t8580_new;
	}

	static LevelRow documentRow(String key, DataNode node) {
		String? anchor = null;
		LevelRow t8582_new = LevelRow();
		t8582_new.name = key;
		t8582_new.type = node.type;
		t8582_new.preview = DataLevels.preview(node);
		t8582_new.badges = ((anchor = node.anchor) != null) ? (<LevelMark>[LevelMark.ofStringLevelTone("&${anchor!}", 4)]) : (<LevelMark>[]);
		t8582_new.child = node.opens ? (() => DataLevels.withCrumb(DataLevels.levelOf("document ${key}", node, DataLevels.summary(node)), key)) : null;
		return t8582_new;
	}

	static Level withCrumb(Level level, String crumb) {
		Level t8584_new = Level();
		t8584_new.title = level.title;
		t8584_new.crumb = crumb;
		t8584_new.note = level.note;
		t8584_new.rows = level.rows;
		return t8584_new;
	}

	static Level textLevel(String title, String text, String note) {
		List<LevelRow> rows = <LevelRow>[];
		int start = 0;
		while (start < text.length) {
			int end = text.indexOf(String.fromCharCode(10), start);
			if (end < 0) {
				end = text.length;
			}
			DataLevels.addLine(rows, chars(text), start, end - start);
			start = end + 1;
		}
		Level t8585_new = Level();
		t8585_new.title = title;
		t8585_new.note = note;
		t8585_new.rows = rows;
		return t8585_new;
	}

	static void addLine(List<LevelRow> rows, Uint16List line_a, int line_o, int line_n) {
		do {
			int cut = line_n;
			int next = line_n;
			if (line_n > 72) {
				int space = CharSpan.lastIndexOfCharSpanChar(line_a, line_o, 73, 32);
				if (space > 0) {
					cut = space;
					next = space + 1;
				} else {
					cut = CharSurrogate.isHighSurrogate(line_a[line_o + 71]) ? 71 : 72;
					next = cut;
				}
			}
			String number = DataLevels.count(rows.length + 1);
			LevelRow t8586_new = LevelRow();
			t8586_new.name = String.fromCharCodes(line_a, line_o, line_o + cut);
			t8586_new.key = number;
			rows.add(t8586_new);
			int t8587_o = line_o + next;
			int t8588_n = line_n - next;
			line_a = line_a;
			line_o = t8587_o;
			line_n = t8588_n;
		} while (!(line_n == 0));
	}

	static String summary(DataNode node) {
		int t8589_s;
		return ((t8589_s = node.kind) == 2) ? DataLevels.preview(node) : (((t8589_s == 3) && node.isString) ? "${node.type} \u00b7 ${DataLevels.count(node.text.length)} characters" : DataLevels.join(node.type, DataLevels.preview(node)));
	}

	static String stringPreview(String text) {
		if (text.length == 0) {
			return "\"\"";
		}
		int line = text.indexOf(String.fromCharCode(10));
		int end = (line < 0) ? text.length : line;
		if (end > 60) {
			end = CharSurrogate.isHighSurrogate(text.codeUnitAt(59)) ? 59 : 60;
		}
		String t8594_c;
		if (end == text.length) {
			t8594_c = text;
		} else {
			Uint16List t8590_a = chars(text);
			int t8591_p = CharSpan.trimEndCharSpan(t8590_a, 0, end);
			int t8592_o = t8591_p ~/ 67108864;
			int t8593_n = t8591_p % 67108864;
			t8594_c = "${String.fromCharCodes(t8590_a, t8592_o, t8592_o + t8593_n)}\u2026";
		}
		return t8594_c;
	}

	static String formatName(int format) {
		return (format == 0) ? "JSON" : ((format == 1) ? "YAML" : "TOML");
	}

	static String join(String first, String second) {
		return "${first} \u00b7 ${second}";
	}

	static String count(int count) {
		return count.toString();
	}
}
