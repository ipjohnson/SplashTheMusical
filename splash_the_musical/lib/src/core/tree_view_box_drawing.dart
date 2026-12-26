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
		TreeViewBoxDrawingLineRangesEnumerator t16148_e = (TreeViewBoxDrawingLineRanges.ofCharSpan(text_a, text_o, text_n)).getEnumerator();
		while (t16148_e.moveNext()) {
			(int, int) t16149_t = t16148_e.current;
			int range_1 = t16149_t.$1;
			int range_2 = t16149_t.$2;
			{
				int start = range_1;
				int end = range_2;
				int t16153_p = TreeViewBoxDrawing.trim(text_a, text_o + start, end - start);
				Uint16List t16150_a = text_a;
				int t16151_o = t16153_p ~/ 67108864;
				int t16152_n = t16153_p % 67108864;
				if (CharSpan.sequenceEqual(t16150_a, t16151_o, t16152_n, chars("treeView-beta"), 0, 13)) {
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
		TreeViewBoxDrawingLineRangesEnumerator t16154_e = (TreeViewBoxDrawingLineRanges.ofCharSpan(text_a, text_o, text_n)).getEnumerator();
		while (t16154_e.moveNext()) {
			(int, int) t16155_t = t16154_e.current;
			int range_1 = t16155_t.$1;
			int range_2 = t16155_t.$2;
			{
				int start = range_1;
				int end = range_2;
				Uint16List line_a = text_a;
				int line_o = text_o + start;
				int line_n = end - start;
				number++;
				bool t16160_b = number <= (keywordLine + 1);
				if (!t16160_b) {
					int t16159_p = TreeViewBoxDrawing.trim(line_a, line_o, line_n);
					Uint16List t16156_a = line_a;
					int t16157_o = t16159_p ~/ 67108864;
					int t16158_n = t16159_p % 67108864;
					t16160_b = t16158_n == 0;
				}
				if ((t16160_b || TreeViewBoxDrawing.isComment(line_a, line_o, line_n)) || TreeViewBoxDrawing.isMetadata(line_a, line_o, line_n)) {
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
					int t16161_p;
					while ((at < line_n) && (((t16161_p = line_a[line_o + at]) == 9472) || (t16161_p == 9473))) {
						at++;
					}
					int t16162_p;
					while ((at < line_n) && (((t16162_p = line_a[line_o + at]) == 32) || (t16162_p == 9))) {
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
					Uint16List t16163_a = content_a;
					int t16164_o = content_o;
					int t16165_n = content_n;
					for (int t16166_i = 0; t16166_i < t16165_n; t16166_i++) {
						int c = t16163_a[t16164_o + t16166_i];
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
		TreeViewBoxDrawingLineRangesEnumerator t16167_e = (TreeViewBoxDrawingLineRanges.ofCharSpan(body_a, body_o, body_n)).getEnumerator();
		while (t16167_e.moveNext()) {
			(int, int) t16168_t = t16167_e.current;
			int range_1 = t16168_t.$1;
			int range_2 = t16168_t.$2;
			{
				int start = range_1;
				int end = range_2;
				Uint16List line_a = body_a;
				int line_o = body_o + start;
				int line_n = end - start;
				int t16172_p = TreeViewBoxDrawing.trim(line_a, line_o, line_n);
				Uint16List t16169_a = line_a;
				int t16170_o = t16172_p ~/ 67108864;
				int t16171_n = t16172_p % 67108864;
				if ((((t16171_n == 0) || TreeViewBoxDrawing.isComment(line_a, line_o, line_n)) || TreeViewBoxDrawing.isMetadata(line_a, line_o, line_n)) || TreeViewBoxDrawing.isDecorationOnly(line_a, line_o, line_n)) {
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
		int t16176_p = TreeViewBoxDrawing.trimStart(line_a, line_o, line_n);
		Uint16List t16173_a = line_a;
		int t16174_o = t16176_p ~/ 67108864;
		int t16175_n = t16176_p % 67108864;
		return CharSpan.startsWithCharSpanCharSpan(t16173_a, t16174_o, t16175_n, chars("%%"), 0, 2);
	}

	static bool isMetadata(Uint16List line_a, int line_o, int line_n) {
		int text_p = TreeViewBoxDrawing.trimStart(line_a, line_o, line_n);
		Uint16List text_a = line_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("title"), 0, 5)) {
			int t16177_p = 0;
			return (text_n > 5) && (((t16177_p = text_a[text_o + 5]) == 9) || (t16177_p == 32));
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accTitle"), 0, 8)) {
			int t16181_p = TreeViewBoxDrawing.skipBlanks(text_a, text_o + 8, text_n - 8);
			Uint16List t16178_a = text_a;
			int t16179_o = t16181_p ~/ 67108864;
			int t16180_n = t16181_p % 67108864;
			return CharSpan.startsWithCharSpanCharSpan(t16178_a, t16179_o, t16180_n, chars(":"), 0, 1);
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accDescr"), 0, 8)) {
			int rest_p = TreeViewBoxDrawing.skipBlanks(text_a, text_o + 8, text_n - 8);
			Uint16List rest_a = text_a;
			int rest_o = rest_p ~/ 67108864;
			int rest_n = rest_p % 67108864;
			int t16182_p = 0;
			return (!(rest_n == 0)) && (((t16182_p = rest_a[rest_o]) == 58) || (t16182_p == 123));
		}
		return false;
	}

	static bool isDecorationOnly(Uint16List line_a, int line_o, int line_n) {
		Uint16List t16183_a = line_a;
		int t16184_o = line_o;
		int t16185_n = line_n;
		for (int t16186_i = 0; t16186_i < t16185_n; t16186_i++) {
			int c = t16183_a[t16184_o + t16186_i];
			{
				if ((!((c == 9474) || (c == 9475))) && (!PreambleParser.isSpace(c))) {
					return false;
				}
			}
		}
		return !(line_n == 0);
	}

	static bool isDecoration(Uint16List line_a, int line_o, int line_n) {
		Uint16List t16187_a = line_a;
		int t16188_o = line_o;
		int t16189_n = line_n;
		for (int t16190_i = 0; t16190_i < t16189_n; t16190_i++) {
			int c = t16187_a[t16188_o + t16190_i];
			{
				if ((!TreeViewBoxDrawing.BoxChars.contains(c)) && (!PreambleParser.isSpace(c))) {
					return false;
				}
			}
		}
		return !(line_n == 0);
	}

	static int skipBlanks(Uint16List text_a, int text_o, int text_n) {
		int t16191_p = CharSpan.trimStartCharSpanCharSpan(text_a, text_o, text_n, chars(" \t"), 0, 2);
		int t16192_o = t16191_p ~/ 67108864;
		int t16193_n = t16191_p % 67108864;
		return t16192_o * 67108864 + t16193_n;
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int t16197_p = TreeViewBoxDrawing.trimStart(text_a, text_o, text_n);
		Uint16List t16194_a = text_a;
		int t16195_o = t16197_p ~/ 67108864;
		int t16196_n = t16197_p % 67108864;
		return TreeViewBoxDrawing.trimEnd(t16194_a, t16195_o, t16196_n);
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
