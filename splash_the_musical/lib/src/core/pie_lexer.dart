// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	PieLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t13419_o = source_o;
		int t13420_n = source_n;
		this.source_a = source_a;
		this._source_o = t13419_o;
		this._source_n = t13420_n;
	}

	PieLexer();

	PieLexer._copy(PieLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	PieLexer copy() {
		return PieLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int start, PooledList<PieToken> tokens) {
		PieLexer lexer = PieLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = start;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t13421_p;
				if ((t13421_p = kind[0]) != null) {
					tokens.add(PieToken.ofPieTokenKindIntInt(t13421_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t13422_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t13422_t.$1;
				int column = t13422_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(PieToken.ofPieTokenKindIntInt(9, source_n, 0));
		return error;
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		if ((length[0] = PieLexer.keyword(text_a, text_o, text_n, "showData")) > 0) {
			kind[0] = 1;
			return true;
		}
		if ((length[0] = PieLexer.keyword(text_a, text_o, text_n, "pie")) > 0) {
			kind[0] = 0;
			return true;
		}
		if (text_a[text_o] == 58) {
			kind[0] = 2;
			length[0] = 1;
			return true;
		}
		if ((length[0] = PieLexer.number(text_a, text_o, text_n)) > 0) {
			kind[0] = 3;
			return true;
		}
		int indent = PieLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 4;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 5;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 6;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 7;
			return true;
		}
		int t13423_p;
		if (((t13423_p = text_a[text_o]) == 10) || (t13423_p == 13)) {
			kind[0] = 8;
			length[0] = CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2) ? 2 : 1;
			return true;
		}
		if (indent > 0) {
			length[0] = indent;
			return true;
		}
		return (length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0;
	}

	static int indent(Uint16List text_a, int text_o, int text_n) {
		int indent = 0;
		int t13424_p;
		while ((indent < text_n) && (((t13424_p = text_a[text_o + indent]) == 32) || (t13424_p == 9))) {
			indent++;
		}
		return indent;
	}

	static int keyword(Uint16List text_a, int text_o, int text_n, String keyword) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(keyword), 0, keyword.length)) {
			return 0;
		}
		Uint16List after_a = text_a;
		int after_o = text_o + keyword.length;
		int after_n = text_n - keyword.length;
		return (((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2)) ? keyword.length : 0;
	}

	static int number(Uint16List text_a, int text_o, int text_n) {
		int start = ((text_n > 0) && (text_a[text_o] == 45)) ? 1 : 0;
		int digits = PieLexer.digits(text_a, text_o + start, text_n - start);
		if (digits == 0) {
			return 0;
		}
		int dot = start + digits;
		if ((dot < text_n) && (text_a[text_o + dot] == 46)) {
			int fraction = PieLexer.digits(text_a, text_o + (dot + 1), text_n - (dot + 1));
			for (int taken = fraction; taken > 0; taken--) {
				int end = (dot + 1) + taken;
				if ((end == text_n) || (text_a[text_o + end] != 46)) {
					return end;
				}
			}
		}
		if (text_a[text_o + start] == 48) {
			return (((start + 1) == text_n) || (text_a[text_o + (start + 1)] != 46)) ? (start + 1) : 0;
		}
		for (int taken = digits; taken > 0; taken--) {
			int end = start + taken;
			if ((end == text_n) || (text_a[text_o + end] != 46)) {
				return end;
			}
		}
		return 0;
	}

	static int digits(Uint16List text_a, int text_o, int text_n) {
		int count = 0;
		while ((count < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + count])) {
			count++;
		}
		return count;
	}
}
