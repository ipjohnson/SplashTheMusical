// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	GitLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t12308_o = source_o;
		int t12309_n = source_n;
		this.source_a = source_a;
		this._source_o = t12308_o;
		this._source_n = t12309_n;
	}

	GitLexer();

	GitLexer._copy(GitLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	GitLexer copy() {
		return GitLexer._copy(this);
	}

	static (String, int) keyword(int index) {
		return (index == 0) ? ("cherry-pick", 0) : ((index == 1) ? ("gitGraph:", 1) : ((index == 2) ? ("checkout", 2) : ((index == 3) ? ("gitGraph", 3) : ((index == 4) ? ("HIGHLIGHT", 4) : ((index == 5) ? ("REVERSE", 5) : ((index == 6) ? ("parent:", 6) : ((index == 7) ? ("commit", 7) : ((index == 8) ? ("branch", 8) : ((index == 9) ? ("switch", 9) : ((index == 10) ? ("NORMAL", 10) : ((index == 11) ? ("order:", 11) : ((index == 12) ? ("merge", 12) : ((index == 13) ? ("type:", 13) : ((index == 14) ? ("msg:", 14) : ((index == 15) ? ("tag:", 15) : ((index == 16) ? ("id:", 16) : ((index == 17) ? ("LR", 17) : ((index == 18) ? ("TB", 18) : ((index == 19) ? ("BT", 19) : ((index == 20) ? (":", 20) : (throw ArgumentError("ArgumentOutOfRangeException: index"))))))))))))))))))))));
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int start, PooledList<GitToken> tokens) {
		GitLexer lexer = GitLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = start;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t12310_p;
				if ((t12310_p = kind[0]) != null) {
					tokens.add(GitToken.ofGitTokenKindIntInt(t12310_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t12311_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t12311_t.$1;
				int column = t12311_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(GitToken.ofGitTokenKindIntInt(28, source_n, 0));
		return error;
	}

	static bool isReference(Uint16List text_a, int text_o, int text_n) {
		if (text_n == 0) {
			return false;
		}
		GitLexer lexer = GitLexer.ofCharSpan(text_a, text_o, text_n);
		List<int?> kind = List<int?>.filled(1, null);
		Int32List length = Int32List(1);
		return (lexer.match(0, kind, length) && ((kind[0] != null) && (kind[0]! == 27))) && (length[0] == text_n);
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		length[0] = 0;
		int t12312_p;
		while ((length[0] < text_n) && (((t12312_p = text_a[text_o + length[0]]) == 32) || (t12312_p == 9))) {
			length[0]++;
		}
		if (length[0] > 0) {
			return true;
		}
		for (int index = 0; index < 21; index++) {
			(String, int) t12313_t = GitLexer.keyword(index);
			String? keyword = t12313_t.$1;
			int keywordKind = t12313_t.$2;
			if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(keyword!), 0, keyword!.length)) {
				continue;
			}
			if (keywordKind == 3) {
				Uint16List after_a = text_a;
				int after_o = text_o + keyword!.length;
				int after_n = text_n - keyword!.length;
				if (((!(after_n == 0)) && (!PreambleParser.isSpace(after_a[after_o]))) && (!CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2))) {
					continue;
				}
			}
			length[0] = keyword!.length;
			kind[0] = keywordKind;
			if (GitLexer.reference(text_a, text_o, text_n) > length[0]) {
				length[0] = GitLexer.reference(text_a, text_o, text_n);
				kind[0] = 27;
			}
			return true;
		}
		if ((length[0] = CommonTerminals.accDescr(text_a, text_o, text_n)) > 0) {
			kind[0] = 21;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(text_a, text_o, text_n)) > 0) {
			kind[0] = 22;
			return true;
		}
		if ((length[0] = CommonTerminals.title(text_a, text_o, text_n)) > 0) {
			kind[0] = 23;
			return true;
		}
		if ((length[0] = PacketLexer.int_(text_a, text_o, text_n)) > 0) {
			kind[0] = 24;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 25;
			return true;
		}
		int t12314_p;
		if (((t12314_p = text_a[text_o]) == 10) || (t12314_p == 13)) {
			kind[0] = 26;
			length[0] = CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2) ? 2 : 1;
			return true;
		}
		if ((length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0) {
			return true;
		}
		if ((length[0] = GitLexer.reference(text_a, text_o, text_n)) > 0) {
			kind[0] = 27;
			return true;
		}
		return false;
	}

	static int reference(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (!GitLexer.isWord(text_a[text_o]))) {
			return 0;
		}
		int length = 1;
		int t12315_p;
		for (int at = 1; (at < text_n) && (GitLexer.isWord(text_a[text_o + at]) || ((((t12315_p = text_a[text_o + at]) == 45) || (t12315_p == 46)) || (t12315_p == 47))); at++) {
			int t12316_p;
			if (!(((t12316_p = text_a[text_o + at]) == 46) || (t12316_p == 47))) {
				length = at + 1;
			}
		}
		return length;
	}

	static bool isWord(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
