// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewBoxDrawing {
	static const String Keyword = "treeView-beta";
	static const int TabWidth = 4;
	static const String IndentUnit = "    ";
	static final SearchValues BoxChars = SearchValues(chars("\u2500\u2501\u2502\u2503\u2514\u2517\u251c\u2523"), 0, 8);
	static final SearchValues BranchChars = SearchValues(chars("\u2514\u2517\u251c\u2523"), 0, 4);

	static bool convert(Uint16List text_a, int text_o, int text_n, PooledChars output, PooledInts lines, List<String?> error) {
		error[0] = null;
		int keywordLine = -1;
		int keywordEnd = 0;
		int number = 0;
		TreeViewBoxDrawingLineRangesEnumerator t15979_e = (TreeViewBoxDrawingLineRanges.ofCharSpan(text_a, text_o, text_n)).getEnumerator();
		while (t15979_e.moveNext()) {
			(int, int) t15980_t = t15979_e.current;
			int range_1 = t15980_t.$1;
			int range_2 = t15980_t.$2;
			{
				int start = range_1;
				int end = range_2;
				int t15984_p = TreeViewBoxDrawing.trim(text_a, text_o + start, end - start);
				Uint16List t15981_a = text_a;
				int t15982_o = t15984_p ~/ 67108864;
				int t15983_n = t15984_p % 67108864;
				if (CharSpan.sequenceEqual(t15981_a, t15982_o, t15983_n, chars("treeView-beta"), 0, 13)) {
					keywordLine = number;
					keywordEnd = end;
					break;
				}
				number++;
			}
		}
		Int32List width = Int32List(1);
		if ((keywordLine < 0) || (!TreeViewBoxDrawing.hasBoxRows(text_a, text_o + keywordEnd, text_n - keywordEnd, width))) {
			return false;
		}
		number = 0;
		List<bool> first = List<bool>.filled(1, false);
		first[0] = true;
		TreeViewBoxDrawingLineRangesEnumerator t15985_e = (TreeViewBoxDrawingLineRanges.ofCharSpan(text_a, text_o, text_n)).getEnumerator();
		while (t15985_e.moveNext()) {
			(int, int) t15986_t = t15985_e.current;
			int range_1 = t15986_t.$1;
			int range_2 = t15986_t.$2;
			{
				int start = range_1;
				int end = range_2;
				Uint16List line_a = text_a;
				int line_o = text_o + start;
				int line_n = end - start;
				number++;
				bool t15991_b = number <= (keywordLine + 1);
				if (!t15991_b) {
					int t15990_p = TreeViewBoxDrawing.trim(line_a, line_o, line_n);
					Uint16List t15987_a = line_a;
					int t15988_o = t15990_p ~/ 67108864;
					int t15989_n = t15990_p % 67108864;
					t15991_b = t15989_n == 0;
				}
				if ((t15991_b || TreeViewBoxDrawing.isComment(line_a, line_o, line_n)) || TreeViewBoxDrawing.isMetadata(line_a, line_o, line_n)) {
					TreeViewBoxDrawing.emit(line_a, line_o, line_n, number, output, lines, first);
					continue;
				}
				if (TreeViewBoxDrawing.isDecorationOnly(line_a, line_o, line_n)) {
					continue;
				}
				int branch = SearchValues.indexOfAny(line_a, line_o, line_n, TreeViewBoxDrawing.BranchChars);
				if (branch >= 0) {
					int depth = ((((TreeViewBoxDrawing.column(line_a, line_o, line_n, branch).toDouble()) / (width[0].toDouble())) + 0.5).floorToDouble().toInt()) + 1;
					int at = branch + 1;
					int t15992_p;
					while ((at < line_n) && (((t15992_p = line_a[line_o + at]) == 9472) || (t15992_p == 9473))) {
						at++;
					}
					int t15993_p;
					while ((at < line_n) && (((t15993_p = line_a[line_o + at]) == 32) || (t15993_p == 9))) {
						at++;
					}
					int content_p = TreeViewBoxDrawing.trimEnd(line_a, line_o + at, line_n - at);
					Uint16List content_a = line_a;
					int content_o = content_p ~/ 67108864;
					int content_n = content_p % 67108864;
					if (content_n == 0) {
						error[0] = "Line ${number}: Empty node \u2014 expected a filename or directory name after the box-drawing prefix";
						return true;
					}
					TreeViewBoxDrawing.startLine(number, output, lines, first);
					for (int level = 0; level < depth; level++) {
						output.addRange(chars("    "), 0, 4);
					}
					Uint16List t15994_a = content_a;
					int t15995_o = content_o;
					int t15996_n = content_n;
					for (int t15997_i = 0; t15997_i < t15996_n; t15997_i++) {
						int c = t15994_a[t15995_o + t15997_i];
						{
							if (c == 9) {
								output.addRange(chars("    "), 0, 4);
							} else {
								output.add(c);
							}
						}
					}
					continue;
				}
				if (TreeViewBoxDrawing.isDecoration(line_a, line_o, line_n)) {
					continue;
				}
				if (SearchValues.containsAny(line_a, line_o, line_n, TreeViewBoxDrawing.BoxChars) || (!PreambleParser.isSpace(line_a[line_o]))) {
					TreeViewBoxDrawing.emit(line_a, line_o, line_n, number, output, lines, first);
					continue;
				}
				error[0] = "Line ${number}: Unexpected indentation without box-drawing characters. In box-drawing format, use \u251c\u2500\u2500 or \u2514\u2500\u2500 prefixes for indented nodes.";
				return true;
			}
		}
		return true;
	}

	static bool hasBoxRows(Uint16List body_a, int body_o, int body_n, Int32List width) {
		width[0] = 0;
		bool found = false;
		TreeViewBoxDrawingLineRangesEnumerator t15998_e = (TreeViewBoxDrawingLineRanges.ofCharSpan(body_a, body_o, body_n)).getEnumerator();
		while (t15998_e.moveNext()) {
			(int, int) t15999_t = t15998_e.current;
			int range_1 = t15999_t.$1;
			int range_2 = t15999_t.$2;
			{
				int start = range_1;
				int end = range_2;
				Uint16List line_a = body_a;
				int line_o = body_o + start;
				int line_n = end - start;
				int t16003_p = TreeViewBoxDrawing.trim(line_a, line_o, line_n);
				Uint16List t16000_a = line_a;
				int t16001_o = t16003_p ~/ 67108864;
				int t16002_n = t16003_p % 67108864;
				if ((((t16002_n == 0) || TreeViewBoxDrawing.isComment(line_a, line_o, line_n)) || TreeViewBoxDrawing.isMetadata(line_a, line_o, line_n)) || TreeViewBoxDrawing.isDecorationOnly(line_a, line_o, line_n)) {
					continue;
				}
				found |= SearchValues.containsAny(line_a, line_o, line_n, TreeViewBoxDrawing.BoxChars);
				int branch = SearchValues.indexOfAny(line_a, line_o, line_n, TreeViewBoxDrawing.BranchChars);
				if (((width[0] == 0) && (branch >= 0)) && (TreeViewBoxDrawing.column(line_a, line_o, line_n, branch) > 0)) {
					width[0] = TreeViewBoxDrawing.column(line_a, line_o, line_n, branch);
				}
			}
		}
		if (width[0] == 0) {
			width[0] = 4;
		}
		return found;
	}

	static void emit(Uint16List line_a, int line_o, int line_n, int number, PooledChars output, PooledInts lines, List<bool> first) {
		TreeViewBoxDrawing.startLine(number, output, lines, first);
		output.addRange(line_a, line_o, line_n);
	}

	static void startLine(int number, PooledChars output, PooledInts lines, List<bool> first) {
		if (!first[0]) {
			output.add(10);
		}
		first[0] = false;
		lines.add(number);
	}

	static int column(Uint16List line_a, int line_o, int line_n, int index) {
		return index + (3 * CharSpan.countCharSpanChar(line_a, line_o, index, 9));
	}

	static bool isComment(Uint16List line_a, int line_o, int line_n) {
		int t16007_p = TreeViewBoxDrawing.trimStart(line_a, line_o, line_n);
		Uint16List t16004_a = line_a;
		int t16005_o = t16007_p ~/ 67108864;
		int t16006_n = t16007_p % 67108864;
		return CharSpan.startsWithCharSpanCharSpan(t16004_a, t16005_o, t16006_n, chars("%%"), 0, 2);
	}

	static bool isMetadata(Uint16List line_a, int line_o, int line_n) {
		int text_p = TreeViewBoxDrawing.trimStart(line_a, line_o, line_n);
		Uint16List text_a = line_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("title"), 0, 5)) {
			int t16008_p = 0;
			return (text_n > 5) && (((t16008_p = text_a[text_o + 5]) == 9) || (t16008_p == 32));
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accTitle"), 0, 8)) {
			int t16012_p = TreeViewBoxDrawing.skipBlanks(text_a, text_o + 8, text_n - 8);
			Uint16List t16009_a = text_a;
			int t16010_o = t16012_p ~/ 67108864;
			int t16011_n = t16012_p % 67108864;
			return CharSpan.startsWithCharSpanCharSpan(t16009_a, t16010_o, t16011_n, chars(":"), 0, 1);
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accDescr"), 0, 8)) {
			int rest_p = TreeViewBoxDrawing.skipBlanks(text_a, text_o + 8, text_n - 8);
			Uint16List rest_a = text_a;
			int rest_o = rest_p ~/ 67108864;
			int rest_n = rest_p % 67108864;
			int t16013_p = 0;
			return (!(rest_n == 0)) && (((t16013_p = rest_a[rest_o]) == 58) || (t16013_p == 123));
		}
		return false;
	}

	static bool isDecorationOnly(Uint16List line_a, int line_o, int line_n) {
		Uint16List t16014_a = line_a;
		int t16015_o = line_o;
		int t16016_n = line_n;
		for (int t16017_i = 0; t16017_i < t16016_n; t16017_i++) {
			int c = t16014_a[t16015_o + t16017_i];
			{
				if ((!((c == 9474) || (c == 9475))) && (!PreambleParser.isSpace(c))) {
					return false;
				}
			}
		}
		return !(line_n == 0);
	}

	static bool isDecoration(Uint16List line_a, int line_o, int line_n) {
		Uint16List t16018_a = line_a;
		int t16019_o = line_o;
		int t16020_n = line_n;
		for (int t16021_i = 0; t16021_i < t16020_n; t16021_i++) {
			int c = t16018_a[t16019_o + t16021_i];
			{
				if ((!TreeViewBoxDrawing.BoxChars.contains(c)) && (!PreambleParser.isSpace(c))) {
					return false;
				}
			}
		}
		return !(line_n == 0);
	}

	static int skipBlanks(Uint16List text_a, int text_o, int text_n) {
		int t16022_p = CharSpan.trimStartCharSpanCharSpan(text_a, text_o, text_n, chars(" \t"), 0, 2);
		int t16023_o = t16022_p ~/ 67108864;
		int t16024_n = t16022_p % 67108864;
		return t16023_o * 67108864 + t16024_n;
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int t16028_p = TreeViewBoxDrawing.trimStart(text_a, text_o, text_n);
		Uint16List t16025_a = text_a;
		int t16026_o = t16028_p ~/ 67108864;
		int t16027_n = t16028_p % 67108864;
		return TreeViewBoxDrawing.trimEnd(t16025_a, t16026_o, t16027_n);
	}

	static int trimStart(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		while ((start < text_n) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		return (text_o + start) * 67108864 + (text_n - start);
	}

	static int trimEnd(Uint16List text_a, int text_o, int text_n) {
		int end = text_n;
		while ((end > 0) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return text_o * 67108864 + end;
	}
}
