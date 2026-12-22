// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	PacketLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t13262_o = source_o;
		int t13263_n = source_n;
		this.source_a = source_a;
		this._source_o = t13262_o;
		this._source_n = t13263_n;
	}

	PacketLexer();

	PacketLexer._copy(PacketLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	PacketLexer copy() {
		return PacketLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int start, PooledList<PacketToken> tokens) {
		PacketLexer lexer = PacketLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = start;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t13264_p;
				if ((t13264_p = kind[0]) != null) {
					tokens.add(PacketToken.ofPacketTokenKindIntInt(t13264_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t13265_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t13265_t.$1;
				int column = t13265_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(PacketToken.ofPacketTokenKindIntInt(11, source_n, 0));
		return error;
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("packet-beta"), 0, 11)) {
			kind[0] = 0;
			length[0] = "packet-beta".length;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("packet"), 0, 6)) {
			Uint16List after_a = text_a;
			int after_o = text_o + "packet".length;
			int after_n = text_n - "packet".length;
			if (((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2)) {
				kind[0] = 1;
				length[0] = "packet".length;
				return true;
			}
		}
		length[0] = 1;
		int t13266_s = text_a[text_o];
		if (t13266_s == 45) {
			kind[0] = 2;
			return true;
		} else if (t13266_s == 43) {
			kind[0] = 3;
			return true;
		} else if (t13266_s == 58) {
			kind[0] = 4;
			return true;
		}
		int indent = PacketLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 5;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 6;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 7;
			length[0] += indent;
			return true;
		}
		if ((length[0] = PacketLexer.int_(text_a, text_o, text_n)) > 0) {
			kind[0] = 8;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 9;
			return true;
		}
		int t13267_p;
		if (((t13267_p = text_a[text_o]) == 10) || (t13267_p == 13)) {
			kind[0] = 10;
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
		int t13268_p;
		while ((indent < text_n) && (((t13268_p = text_a[text_o + indent]) == 32) || (t13268_p == 9))) {
			indent++;
		}
		return indent;
	}

	static int int_(Uint16List text_a, int text_o, int text_n) {
		if (text_a[text_o] == 48) {
			return 1;
		}
		int t13269_p;
		if (((t13269_p = text_a[text_o]) < 49) || (t13269_p > 57)) {
			return 0;
		}
		int digits = 1;
		while ((digits < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + digits])) {
			digits++;
		}
		for (int end = digits; end > 0; end--) {
			if ((end == text_n) || (text_a[text_o + end] != 46)) {
				return end;
			}
		}
		return 0;
	}
}
