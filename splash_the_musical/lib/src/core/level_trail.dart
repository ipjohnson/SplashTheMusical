// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelTrail {
	late final List<Level?> _levels;
	late final List<LevelRow?> _rows;
	late final LevelTree tree;

	LevelTrail(LevelTree tree, List<Level?> levels, List<LevelRow?> rows) {
		this.tree = tree;
		this._levels = levels;
		this._rows = rows;
	}

	int get depth {
		return this._rows.length;
	}

	Level get level {
		return this._levels[this._rows.length]!;
	}

	static LevelTrail top(LevelTree tree) {
		return LevelTrail(tree, <Level?>[tree.root], <LevelRow?>[]);
	}

	Level levelAt(int depth) {
		return this._levels[depth]!;
	}

	LevelRow rowAt(int depth) {
		return this._rows[depth]!;
	}

	List<String> crumbs() {
		List<String?> crumbs = List<String?>.filled(this._levels.length, null);
		for (int i = 0; i < this._levels.length; i++) {
			crumbs[i] = this._levels[i]!.crumbText;
		}
		return crumbs.cast<String>();
	}

	LevelTrail? drill(LevelRow row) {
		if (!LevelTrail.holds(this.level, row)) {
			throw ArgumentError("ArgumentException");
		}
		Level? opened = this.tree.open(row);
		return (opened == null) ? null : this.push(row, opened!);
	}

	LevelTrail up(int depth) {
		if (depth < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: depth");
		}
		if (depth > this.depth) {
			throw ArgumentError("ArgumentOutOfRangeException: depth");
		}
		if (depth == this.depth) {
			return this;
		}
		List<Level?> levels = List<Level?>.filled(depth + 1, null);
		levels.setRange(0, depth + 1, this._levels, 0);
		List<LevelRow?> rows = List<LevelRow?>.filled(depth, null);
		rows.setRange(0, depth, this._rows, 0);
		return LevelTrail(this.tree, levels, rows);
	}

	String focus() {
		StringBuffer text = StringBuffer();
		for (int i = 0; i < this._rows.length; i++) {
			LevelTrail.append(text, this._rows[i]!, i == 0);
		}
		return text.toString();
	}

	String focusThrough(LevelRow row) {
		StringBuffer text = StringBuffer(this.focus() ?? "");
		LevelTrail.append(text, row, this._rows.length == 0);
		return text.toString();
	}

	static void append(StringBuffer text, LevelRow row, bool first) {
		if ((!first) && (!row.continues)) {
			(text..write(" > " ?? ""));
		}
		String key = row.trailKey;
		for (int c = 0; c < key.length; c++) {
			int t19133_p;
			if (((t19133_p = key.codeUnitAt(c)) == 62) || (t19133_p == 92)) {
				(text..writeCharCode(92));
			}
			(text..writeCharCode(key.codeUnitAt(c)));
		}
	}

	static LevelTrail resolve(LevelTree tree, String? focus, List<MermaidDiagnostic>? diagnostics) {
		List<String?> why = List<String?>.filled(1, null);
		LevelTrail? trail = null;
		if ((trail = LevelTrail.tryResolve(tree, focus, why)) != null) {
			return trail!;
		}
		if (diagnostics != null) {
			diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The focus '${focus ?? ""}' names no level, so the top level is shown. ${why[0] ?? ""}", 0, 0));
		}
		return LevelTrail.top(tree);
	}

	static LevelTrail? tryResolve(LevelTree tree, String? focus, List<String?> why) {
		why[0] = null;
		LevelTrail top = LevelTrail.top(tree);
		if (CharIsWhiteSpace.isNullOrWhiteSpace(focus)) {
			return top;
		}
		LevelTrail trail = top;
		List<String> segments = LevelTrail.segments(focus!);
		for (int s = 0; s < segments.length; s++) {
			String segment = segments[s];
			Level from = trail.level;
			String rest = segment;
			bool continuing = false;
			if (rest.length == 0) {
				why[0] = "It has an empty segment after '${from.crumbText}'.";
				return null;
			}
			while (rest.length > 0) {
				List<bool> exact = List<bool>.filled(1, false);
				LevelRow? row = LevelTrail.match(trail.level, rest, continuing, exact);
				if (row == null) {
					why[0] = "${from.crumbText} has no row '${segment}'.";
					return null;
				}
				Level? opened = tree.open(row!);
				if (opened == null) {
					why[0] = (row!.kind == 2) ? "The row '${row!.trailKey}' of ${trail.level.crumbText} refers to '${row!.reference ?? ""}', which is not defined." : "The row '${row!.trailKey}' of ${trail.level.crumbText} opens no level.";
					return null;
				}
				trail = trail.push(row!, opened!);
				rest = exact[0] ? "" : rest.substring(row!.trailKey.length);
				continuing = true;
			}
		}
		return trail;
	}

	LevelTrail push(LevelRow row, Level opened) {
		List<Level?> levels = List<Level?>.filled(this._levels.length + 1, null);
		levels.setRange(0, this._levels.length, this._levels, 0);
		levels[this._levels.length] = opened;
		List<LevelRow?> rows = List<LevelRow?>.filled(this._rows.length + 1, null);
		rows.setRange(0, this._rows.length, this._rows, 0);
		rows[this._rows.length] = row;
		return LevelTrail(this.tree, levels, rows);
	}

	static bool holds(Level level, LevelRow row) {
		for (int i = 0; i < level.rows.length; i++) {
			if (identical(level.rows[i], row)) {
				return true;
			}
		}
		return false;
	}

	static LevelRow? match(Level level, String rest, bool continuing, List<bool> exact) {
		exact[0] = true;
		LevelRow? longest = null;
		for (int i = 0; i < level.rows.length; i++) {
			LevelRow row = level.rows[i];
			if (continuing && (!row.continues)) {
				continue;
			}
			String key = row.trailKey;
			if (key == rest) {
				return row;
			}
			if ((((key.length > 0) && (key.length < rest.length)) && rest.startsWith(key)) && ((longest == null) || (key.length > longest!.trailKey.length))) {
				longest = row;
			}
		}
		if (!continuing) {
			for (int i = 0; i < level.rows.length; i++) {
				if (level.rows[i].reference == rest) {
					return level.rows[i];
				}
			}
		}
		exact[0] = false;
		return longest;
	}

	static List<String> segments(String focus) {
		List<String> segments = <String>[];
		StringBuffer current = StringBuffer();
		for (int i = 0; i < focus.length; i++) {
			int c = focus.codeUnitAt(i);
			int t19135_p = 0;
			if (((c == 92) && ((i + 1) < focus.length)) && (((t19135_p = focus.codeUnitAt(i + 1)) == 62) || (t19135_p == 92))) {
				(current..writeCharCode(focus.codeUnitAt(i + 1)));
				i++;
			} else if (c == 62) {
				segments.add(StringTrim.trimString(current.toString()));
				(current..clear());
			} else {
				(current..writeCharCode(c));
			}
		}
		segments.add(StringTrim.trimString(current.toString()));
		return segments;
	}
}
