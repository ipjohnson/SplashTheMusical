// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class DirectiveReader {

	static bool tryRead(SourceCursor cursor, List<MermaidDiagnostic> diagnostics, ResourceLimits limits, List<MermaidDirective?> directive) {
		directive[0] = null;
		int source_p = cursor.remaining;
		Uint16List source_a = cursor.source_a;
		int source_o = source_p ~/ 67108864;
		int source_n = source_p % 67108864;
		int typeStart = DirectiveReader.skipSpace(source_a, source_o, source_n, 3);
		int typeEnd = DirectiveReader.skipWord(source_a, source_o, source_n, typeStart);
		if (typeEnd == typeStart) {
			return false;
		}
		String type = String.fromCharCodes(source_a, source_o + typeStart, (source_o + typeStart) + (typeEnd - typeStart));
		int afterType = DirectiveReader.skipSpace(source_a, source_o, source_n, typeEnd);
		if ((afterType < source_n) && (source_a[source_o + afterType] == 58)) {
			afterType++;
		}
		int argumentsStart = DirectiveReader.skipSpace(source_a, source_o, source_n, afterType);
		int wordEnd = DirectiveReader.skipWord(source_a, source_o, source_n, argumentsStart);
		int line = cursor.line;
		int column = cursor.column;
		List<MermaidValue?> arguments_ = List<MermaidValue?>.filled(1, null);
		arguments_[0] = null;
		int end;
		if (wordEnd > argumentsStart) {
			arguments_[0] = MermaidValue.fromString(String.fromCharCodes(source_a, source_o + argumentsStart, (source_o + argumentsStart) + (wordEnd - argumentsStart)));
			end = DirectiveReader.skipSpace(source_a, source_o, source_n, wordEnd);
		} else {
			int close = CharSpan.indexOf(source_a, source_o + argumentsStart, source_n - argumentsStart, chars("}%%"), 0, 3);
			end = (close < 0) ? source_n : (argumentsStart + close);
			int t20236_p = CharSpan.trimCharSpan(source_a, source_o + argumentsStart, end - argumentsStart);
			int t20237_o = t20236_p ~/ 67108864;
			int t20238_n = t20236_p % 67108864;
			Uint16List json_a = source_a;
			int json_o = t20237_o;
			int json_n = t20238_n;
			List<String?> error = List<String?>.filled(1, null);
			if ((!(json_n == 0)) && (!DirectiveJson.tryRead(json_a, json_o, json_n, limits.maxRecursionDepth, line, column, arguments_, error))) {
				int length = DirectiveReader.endAfterClose(source_a, source_o, source_n, end);
				MermaidDiagnostic t20239_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The '${type}' directive is ignored because its arguments are not valid JSON. ${error[0] ?? ""}", line, column);
				t20239_new.length = length;
				diagnostics.add(t20239_new);
				cursor.advance(length);
				MermaidDirective t20240_new = MermaidDirective(type, null);
				t20240_new.invalidArguments = String.fromCharCodes(json_a, json_o, json_o + json_n);
				directive[0] = t20240_new;
				return true;
			}
		}
		cursor.advance(DirectiveReader.endAfterClose(source_a, source_o, source_n, end));
		directive[0] = MermaidDirective(type, arguments_[0]);
		return true;
	}

	static int matchLength(Uint16List source_a, int source_o, int source_n) {
		if (!CharSpan.startsWithCharSpanCharSpan(source_a, source_o, source_n, chars("%%{"), 0, 3)) {
			return 0;
		}
		int typeStart = DirectiveReader.skipSpace(source_a, source_o, source_n, 3);
		int typeEnd = DirectiveReader.skipWord(source_a, source_o, source_n, typeStart);
		if (typeEnd == typeStart) {
			return 0;
		}
		int afterType = DirectiveReader.skipSpace(source_a, source_o, source_n, typeEnd);
		if ((afterType < source_n) && (source_a[source_o + afterType] == 58)) {
			afterType++;
		}
		int argumentsStart = DirectiveReader.skipSpace(source_a, source_o, source_n, afterType);
		int wordEnd = DirectiveReader.skipWord(source_a, source_o, source_n, argumentsStart);
		int end;
		if (wordEnd > argumentsStart) {
			end = DirectiveReader.skipSpace(source_a, source_o, source_n, wordEnd);
		} else {
			int close = CharSpan.indexOf(source_a, source_o + argumentsStart, source_n - argumentsStart, chars("}%%"), 0, 3);
			end = (close < 0) ? source_n : (argumentsStart + close);
		}
		return DirectiveReader.endAfterClose(source_a, source_o, source_n, end);
	}

	static int endAfterClose(Uint16List source_a, int source_o, int source_n, int end) {
		return CharSpan.startsWithCharSpanCharSpan(source_a, source_o + end, source_n - end, chars("}%%"), 0, 3) ? (end + "}%%".length) : end;
	}

	static int skipSpace(Uint16List source_a, int source_o, int source_n, int start) {
		int i = start;
		while ((i < source_n) && (CharIsWhiteSpace.isWhiteSpace(source_a[source_o + i]) || (source_a[source_o + i] == 65279))) {
			i++;
		}
		return i;
	}

	static int skipWord(Uint16List source_a, int source_o, int source_n, int start) {
		int i = start;
		while ((i < source_n) && (CharIsAscii.isAsciiLetterOrDigit(source_a[source_o + i]) || (source_a[source_o + i] == 95))) {
			i++;
		}
		return i;
	}
}
