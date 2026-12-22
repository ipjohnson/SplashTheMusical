// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowMetadata {

	static bool stripLineTrailingCommas(Uint16List body_a, int body_o, int body_n, PooledChars output) {
		bool inSingle = false;
		bool inDouble = false;
		int flowDepth = 0;
		int blockScalarIndent = -1;
		bool changed = false;
		bool first = true;
		Uint16List t6147_a = body_a;
		int t6148_o = body_o;
		int t6149_n = body_n;
		int t6150_c = 10;
		int t6151_s = 0;
		int t6152_e = CharSpan.splitEnd(t6147_a, t6148_o, t6149_n, t6151_s, t6150_c);
		for (; t6151_s <= t6149_n; t6151_s = t6152_e + 1, t6152_e = CharSpan.splitEnd(t6147_a, t6148_o, t6149_n, t6151_s, t6150_c)) {
			{
				Uint16List line_a = body_a;
				int line_o = body_o + t6151_s;
				int line_n = t6152_e - t6151_s;
				if (!first) {
					output.add(10);
				}
				first = false;
				if (blockScalarIndent >= 0) {
					int indent = AgentflowMetadata.indent(line_a, line_o, line_n);
					if ((indent == line_n) || (indent > blockScalarIndent)) {
						output.addRange(line_a, line_o, line_n);
						continue;
					}
					blockScalarIndent = -1;
				}
				int commentStart = -1;
				for (int i = 0; i < line_n; i++) {
					int c = line_a[line_o + i];
					if (inDouble) {
						if (c == 92) {
							i++;
						} else if (c == 34) {
							inDouble = false;
						}
					} else if (inSingle) {
						if (c == 39) {
							inSingle = false;
						}
					} else if (c == 34) {
						inDouble = true;
					} else if (c == 39) {
						inSingle = true;
					} else {
						int t6153_p = 0;
						if ((c == 35) && ((i == 0) || (((t6153_p = line_a[line_o + (i - 1)]) == 32) || (t6153_p == 9)))) {
							commentStart = i;
							break;
						} else if ((c == 91) || (c == 123)) {
							flowDepth++;
						} else if ((c == 93) || (c == 125)) {
							flowDepth = math.max(0, flowDepth - 1);
						}
					}
				}
				if ((inSingle || inDouble) || (flowDepth > 0)) {
					output.addRange(line_a, line_o, line_n);
					continue;
				}
				Uint16List code_a = line_a;
				int code_o = line_o;
				int code_n = (commentStart >= 0) ? commentStart : line_n;
				if (AgentflowMetadata.opensBlockScalar(code_a, code_o, code_n)) {
					blockScalarIndent = AgentflowMetadata.indent(line_a, line_o, line_n);
					output.addRange(line_a, line_o, line_n);
					continue;
				}
				int end = code_n;
				int t6154_p;
				while ((end > 0) && (((t6154_p = code_a[code_o + (end - 1)]) == 32) || (t6154_p == 9))) {
					end--;
				}
				if ((end > 0) && (code_a[code_o + (end - 1)] == 44)) {
					output.addRange(code_a, code_o, end - 1);
					output.addRange(code_a, code_o + end, code_n - end);
					changed = true;
				} else {
					output.addRange(code_a, code_o, code_n);
				}
				output.addRange(line_a, line_o + code_n, line_n - code_n);
			}
		}
		output.add(10);
		return changed;
	}

	static int indent(Uint16List line_a, int line_o, int line_n) {
		int indent = 0;
		while ((indent < line_n) && PreambleParser.isSpace(line_a[line_o + indent])) {
			indent++;
		}
		return indent;
	}

	static bool opensBlockScalar(Uint16List code_a, int code_o, int code_n) {
		int at = code_n;
		while ((at > 0) && PreambleParser.isSpace(code_a[code_o + (at - 1)])) {
			at--;
		}
		int t6155_p;
		while ((at > 0) && (CharIsAscii.isAsciiDigit(code_a[code_o + (at - 1)]) || (((t6155_p = code_a[code_o + (at - 1)]) == 43) || (t6155_p == 45)))) {
			at--;
		}
		int t6156_p = 0;
		if ((at == 0) || ((!((t6156_p = code_a[code_o + (at - 1)]) == 62)) && (!(t6156_p == 124)))) {
			return false;
		}
		at--;
		while ((at > 0) && PreambleParser.isSpace(code_a[code_o + (at - 1)])) {
			at--;
		}
		return (at > 0) && (code_a[code_o + (at - 1)] == 58);
	}
}
