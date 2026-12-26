// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<RailroadToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late RailroadDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _elements = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledChars _value = PooledChars();
	PooledChars _converted = PooledChars();
	PooledChars _restored = PooledChars();
	PooledList<RailroadExpression> _stack = PooledList<RailroadExpression>();

	RailroadParser.ofCharSpanRailroadTokenSpanDiagramParseContextRailroadDocument(Uint16List text_a, int text_o, int text_n, List<RailroadToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, RailroadDocument document) {
		int t14140_o = text_o;
		int t14141_n = text_n;
		this.text_a = text_a;
		this._text_o = t14140_o;
		this._text_n = t14141_n;
		int t14142_o = tokens_o;
		int t14143_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t14142_o;
		this._tokens_n = t14143_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	RailroadParser();

	RailroadParser._copy(RailroadParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._document = other._document;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._elements = other._elements;
		this._error = other._error;
		this._errorAt = other._errorAt;
		this._value = other._value.copy();
		this._converted = other._converted.copy();
		this._restored = other._restored.copy();
		this._stack = other._stack.copy();
	}

	RailroadParser copy() {
		return RailroadParser._copy(this);
	}

	static RailroadDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context, int notation) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<RailroadToken> tokens = PooledList<RailroadToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t14148_p = text.asSpan();
			Uint16List t14145_a = text._items ?? emptyU16;
			int t14146_o = t14148_p ~/ 67108864;
			int t14147_n = t14148_p % 67108864;
			String? lexerError = RailroadLexer.lex(t14145_a, t14146_o, t14147_n, notation, tokens);
			RailroadDocument document = RailroadDocument();
			document.notation = notation;
			int t14152_p = text.asSpan();
			Uint16List t14149_a = text._items ?? emptyU16;
			int t14150_o = t14152_p ~/ 67108864;
			int t14151_n = t14152_p % 67108864;
			int t14156_p = tokens.asSpan();
			List<RailroadToken?> t14153_a = tokens._items ?? (const <RailroadToken?>[]);
			int t14154_o = t14156_p ~/ 67108864;
			int t14155_n = t14156_p % 67108864;
			RailroadParser parser = RailroadParser.ofCharSpanRailroadTokenSpanDiagramParseContextRailroadDocument(t14149_a, t14150_o, t14151_n, t14153_a, t14154_o, t14155_n, context, document);
			try {
				if ((!parser.parseDiagram()) || (lexerError != null)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._value.dispose();
		this._converted.dispose();
		this._restored.dispose();
		this._stack.dispose();
	}

	RailroadToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	RailroadToken take() {
		RailroadToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseDiagram() {
		if (this.peek != 0) {
			return this.fail("Expecting token of type '${RailroadLexer.header(this._document.notation)}' but found");
		}
		this.take();
		int t14158_p;
		while ((((t14158_p = this.peek) == 29) || (t14158_p == 30)) || (t14158_p == 31)) {
			this.parseTitleOrAccessibility();
		}
		while (this.peek == 32) {
			if (!this.parseRule()) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
		return (this.peek == 38) || this.fail("Expecting token of type 'EOF' but found");
	}

	void parseTitleOrAccessibility() {
		RailroadToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t14159_s = token.kind;
		if (t14159_s == 31) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			int t14163_p = this._value.asSpan();
			Uint16List t14160_a = this._value._items ?? emptyU16;
			int t14161_o = t14163_p ~/ 67108864;
			int t14162_n = t14163_p % 67108864;
			this._document.accessibilityDescription = this.store(t14160_a, t14161_o, t14162_n);
		} else if (t14159_s == 30) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			int t14167_p = this._value.asSpan();
			Uint16List t14164_a = this._value._items ?? emptyU16;
			int t14165_o = t14167_p ~/ 67108864;
			int t14166_n = t14167_p % 67108864;
			this._document.accessibilityTitle = this.store(t14164_a, t14165_o, t14166_n);
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			int title_p = this._value.asSpan();
			Uint16List title_a = this._value._items ?? emptyU16;
			int title_o = title_p ~/ 67108864;
			int title_n = title_p % 67108864;
			if (RailroadText.isQuoted(title_a, title_o, title_n)) {
				this._converted.truncate(0);
				RailroadText.unquote(title_a, title_o, title_n, this._document.notation, this._converted);
				int t14171_p = this._converted.asSpan();
				Uint16List t14168_a = this._converted._items ?? emptyU16;
				int t14169_o = t14171_p ~/ 67108864;
				int t14170_n = t14171_p % 67108864;
				title_a = t14168_a;
				title_o = t14169_o;
				title_n = t14170_n;
			}
			this._document.diagramTitle = this.store(title_a, title_o, title_n);
		}
	}

	bool parseRule() {
		RailroadToken name = this.take();
		int notation = this._document.notation;
		int t14172_p = 0;
		bool defined = (notation == 1) ? (((t14172_p = this.peek) == 1) || (t14172_p == 2)) : ((notation == 3) ? (this.peek == 17) : (this.peek == 1));
		if (defined) {
			this.take();
		} else {
			return this.fail((notation == 1) ? "Expecting: one of these possible Token sequences:\n  1. [=]\n  2. [::=]\nbut found:" : ((notation == 3) ? "Expecting token of type '<-' but found" : "Expecting token of type '=' but found"));
		}
		RailroadExpression? definition = (notation == 1) ? this.parseChoice(1) : ((notation == 2) ? this.parseAbnfAlternation(1) : ((notation == 3) ? this.parsePegChoice(1) : this.parseExpression(1)));
		if (definition == null) {
			return false;
		}
		if (!this.expect(3, ";")) {
			return false;
		}
		RailroadRule t14173_new = RailroadRule();
		t14173_new.name = this.store(this.text_a, this._text_o + name.start, name.length);
		t14173_new.definition = definition!;
		this._document.rules.add(t14173_new);
		return true;
	}

	RailroadExpression? parseExpression(int depth) {
		this._guard.depth(depth, this._cursor);
		this._guard.elements(++this._elements, this._cursor);
		int t14174_p;
		if (!(((((((((t14174_p = this.peek) == 21) || (t14174_p == 22)) || (t14174_p == 23)) || (t14174_p == 24)) || (t14174_p == 25)) || (t14174_p == 26)) || (t14174_p == 27)) || (t14174_p == 28))) {
			return this.failWith("Expecting: one of these possible Token sequences:\n  1. [sequence]\n  2. [choice]\n  3. [optional]\n  4. [oneOrMore]\n  5. [zeroOrMore]\n  6. [terminal]\n  7. [nonterminal]\n  8. [special]\nbut found:");
		}
		RailroadToken keyword = this.take();
		if (!this.expect(5, "(")) {
			return null;
		}
		RailroadExpression? result;
		int t14175_s = keyword.kind;
		if (((t14175_s == 26) || (t14175_s == 27)) || (t14175_s == 28)) {
			if (this.peek != 33) {
				return this.failWith("Expecting token of type 'RR_STRING' but found");
			}
			String value = this.stringValue(this.take());
			if (keyword.kind == 26) {
				RailroadTerminal t14176_new = RailroadTerminal();
				t14176_new.value = value;
				result = t14176_new;
			} else if (keyword.kind == 27) {
				RailroadNonterminal t14177_new = RailroadNonterminal();
				t14177_new.name = value;
				result = t14177_new;
			} else {
				RailroadSpecial t14178_new = RailroadSpecial();
				t14178_new.text = value;
				result = t14178_new;
			}
		} else if ((t14175_s == 21) || (t14175_s == 22)) {
			int start = this._stack.count;
			while (true) {
				RailroadExpression? element = null;
				if ((element = this.parseExpression(depth + 1)) == null) {
					return null;
				}
				this._stack.add(element!);
				if (this.peek != 4) {
					break;
				}
				this.take();
			}
			result = (keyword.kind == 21) ? this.sequence(start) : this.choice(start);
		} else {
			RailroadExpression? inner = null;
			if ((inner = this.parseExpression(depth + 1)) == null) {
				return null;
			}
			if (keyword.kind == 23) {
				RailroadOptional t14181_new = RailroadOptional();
				t14181_new.element = inner!;
				result = t14181_new;
			} else if (keyword.kind == 24) {
				RailroadRepetition t14182_new = RailroadRepetition();
				t14182_new.element = inner!;
				t14182_new.min = 1;
				result = t14182_new;
			} else {
				RailroadRepetition t14183_new = RailroadRepetition();
				t14183_new.element = inner!;
				t14183_new.min = 0;
				result = t14183_new;
			}
		}
		return this.expect(6, ")") ? result! : null;
	}

	RailroadExpression? parseChoice(int depth) {
		this._guard.depth(depth, this._cursor);
		int start = this._stack.count;
		while (true) {
			RailroadExpression? alternative = null;
			if ((alternative = this.parseSequence(depth)) == null) {
				return null;
			}
			this._stack.add(alternative!);
			if (this.peek != 11) {
				return this.choice(start);
			}
			this.take();
		}
	}

	RailroadExpression? parseSequence(int depth) {
		int start = this._stack.count;
		while (true) {
			RailroadExpression? term = null;
			if ((term = this.parseTerm(depth)) == null) {
				return null;
			}
			this._stack.add(term!);
			if (this.peek == 4) {
				this.take();
			} else if (!RailroadParser.startsPrimary(this.peek)) {
				return this.sequence(start);
			}
		}
	}

	RailroadExpression? parseTerm(int depth) {
		RailroadExpression? term = null;
		if ((term = this.parsePrimary(depth)) == null) {
			return null;
		}
		while (true) {
			int t14187_s = this.peek;
			if (t14187_s == 12) {
				this.take();
				RailroadOptional t14188_new = RailroadOptional();
				t14188_new.element = term!;
				term = t14188_new;
			} else if (t14187_s == 13) {
				this.take();
				RailroadRepetition t14189_new = RailroadRepetition();
				t14189_new.element = term!;
				t14189_new.min = 0;
				term = t14189_new;
			} else if (t14187_s == 14) {
				this.take();
				RailroadRepetition t14190_new = RailroadRepetition();
				t14190_new.element = term!;
				t14190_new.min = 1;
				term = t14190_new;
			} else if (t14187_s == 15) {
				this.take();
				RailroadExpression? except = null;
				if ((except = this.parsePrimary(depth)) == null) {
					return null;
				}
				RailroadExclusion t14192_new = RailroadExclusion();
				t14192_new.element = term!;
				t14192_new.except = except!;
				term = t14192_new;
			} else {
				return term!;
			}
			this._guard.elements(++this._elements, this._cursor);
		}
	}

	RailroadExpression? parsePrimary(int depth) {
		this._guard.elements(++this._elements, this._cursor);
		if (!RailroadParser.startsPrimary(this.peek)) {
			return this.failWith("Expecting: one of these possible Token sequences:\n  1. [EBNF_STRING]\n  2. [EBNF_SPECIAL_SEQUENCE]\n  3. [EBNF_ID]\n  4. [(]\n  5. [[]\n  6. [{]\nbut found:");
		}
		RailroadToken token = this.take();
		int t14193_s = token.kind;
		if (t14193_s == 33) {
			RailroadTerminal t14194_new = RailroadTerminal();
			t14194_new.value = this.stringValue(token);
			return t14194_new;
		} else if (t14193_s == 34) {
			Uint16List inner_a = this.text_a;
			int inner_o = this._text_o + (token.start + 1);
			int inner_n = token.length - 2;
			int start = 0;
			int end = inner_n;
			while ((start < end) && PreambleParser.isSpace(inner_a[inner_o + start])) {
				start++;
			}
			while ((end > start) && PreambleParser.isSpace(inner_a[inner_o + (end - 1)])) {
				end--;
			}
			RailroadSpecial t14195_new = RailroadSpecial();
			t14195_new.text = this.store(inner_a, inner_o + start, end - start);
			return t14195_new;
		} else if (t14193_s == 32) {
			RailroadNonterminal t14196_new = RailroadNonterminal();
			t14196_new.name = this.store(this.text_a, this._text_o + token.start, token.length);
			return t14196_new;
		} else if (t14193_s == 5) {
			RailroadExpression? group = this.parseChoice(depth + 1);
			return ((group != null) && this.expect(6, ")")) ? group! : null;
		} else if (t14193_s == 7) {
			RailroadExpression? optional = this.parseChoice(depth + 1);
			if ((optional == null) || (!this.expect(8, "]"))) {
				return null;
			}
			RailroadOptional t14197_new = RailroadOptional();
			t14197_new.element = optional!;
			return t14197_new;
		} else {
			RailroadExpression? repeated = this.parseChoice(depth + 1);
			if ((repeated == null) || (!this.expect(10, "}"))) {
				return null;
			}
			RailroadRepetition t14198_new = RailroadRepetition();
			t14198_new.element = repeated!;
			t14198_new.min = 0;
			return t14198_new;
		}
	}

	static bool startsPrimary(int kind) {
		return (((((kind == 33) || (kind == 34)) || (kind == 32)) || (kind == 5)) || (kind == 7)) || (kind == 9);
	}

	RailroadExpression? parseAbnfAlternation(int depth) {
		this._guard.depth(depth, this._cursor);
		int start = this._stack.count;
		while (true) {
			RailroadExpression? alternative = null;
			if ((alternative = this.parseAbnfConcatenation(depth)) == null) {
				return null;
			}
			this._stack.add(alternative!);
			if (this.peek != 16) {
				return this.choice(start);
			}
			this.take();
		}
	}

	RailroadExpression? parseAbnfConcatenation(int depth) {
		int start = this._stack.count;
		int t14201_p;
		do {
			RailroadExpression? element = null;
			if ((element = this.parseAbnfElement(depth)) == null) {
				return null;
			}
			this._stack.add(element!);
		} while ((((((((t14201_p = this.peek) == 36) || (t14201_p == 37)) || (t14201_p == 33)) || (t14201_p == 35)) || (t14201_p == 32)) || (t14201_p == 5)) || (t14201_p == 7));
		return this.sequence(start);
	}

	RailroadExpression? parseAbnfElement(int depth) {
		int? min = null;
		int? max = null;
		int t14202_p;
		if (((t14202_p = this.peek) == 36) || (t14202_p == 37)) {
			RailroadToken token = this.take();
			Uint16List repeat_a = this.text_a;
			int repeat_o = this._text_o + token.start;
			int repeat_n = token.length;
			int star = SpanIndexOf.indexOfCharSpanChar(repeat_a, repeat_o, repeat_n, 42);
			if (star < 0) {
				min = max = RailroadParser.count(repeat_a, repeat_o, repeat_n);
			} else {
				min = RailroadParser.count(repeat_a, repeat_o, star);
				max = ((star + 1) < repeat_n) ? RailroadParser.count(repeat_a, repeat_o + (star + 1), repeat_n - (star + 1)) : null;
			}
		}
		RailroadExpression? inner = null;
		if ((inner = this.parseAbnfPrimary(depth)) == null) {
			return null;
		}
		int? t14204_p;
		if ((t14204_p = min) == null) {
			return inner!;
		}
		this._guard.elements(++this._elements, this._cursor);
		int? t14205_p = null;
		if ((t14204_p! == 0) && (((t14205_p = max) != null) && (t14205_p! == 1))) {
			RailroadOptional t14206_new = RailroadOptional();
			t14206_new.element = inner!;
			return t14206_new;
		}
		RailroadRepetition t14207_new = RailroadRepetition();
		t14207_new.element = inner!;
		t14207_new.min = t14204_p!;
		t14207_new.max = max;
		return t14207_new;
	}

	static int count(Uint16List digits_a, int digits_o, int digits_n) {
		int count = 0;
		Uint16List t14208_a = digits_a;
		int t14209_o = digits_o;
		int t14210_n = digits_n;
		for (int t14211_i = 0; t14211_i < t14210_n; t14211_i++) {
			int digit = t14208_a[t14209_o + t14211_i];
			{
				count = math.min((count * 10) + (digit - 48), 2147483647);
			}
		}
		return count.toSigned(32);
	}

	RailroadExpression? parseAbnfPrimary(int depth) {
		this._guard.elements(++this._elements, this._cursor);
		RailroadToken token = this.current;
		int t14212_s = token.kind;
		if (t14212_s == 33) {
			this.take();
			RailroadTerminal t14213_new = RailroadTerminal();
			t14213_new.value = this.store(this.text_a, this._text_o + (token.start + 1), token.length - 2);
			return t14213_new;
		} else if (t14212_s == 35) {
			this.take();
			RailroadTerminal t14214_new = RailroadTerminal();
			t14214_new.value = this.store(this.text_a, this._text_o + token.start, token.length);
			return t14214_new;
		} else if (t14212_s == 32) {
			this.take();
			RailroadNonterminal t14215_new = RailroadNonterminal();
			t14215_new.name = this.store(this.text_a, this._text_o + token.start, token.length);
			return t14215_new;
		} else if (t14212_s == 5) {
			this.take();
			RailroadExpression? group = this.parseAbnfAlternation(depth + 1);
			return ((group != null) && this.expect(6, ")")) ? group! : null;
		} else if (t14212_s == 7) {
			this.take();
			RailroadExpression? optional = this.parseAbnfAlternation(depth + 1);
			if ((optional == null) || (!this.expect(8, "]"))) {
				return null;
			}
			RailroadOptional t14216_new = RailroadOptional();
			t14216_new.element = optional!;
			return t14216_new;
		} else {
			return this.failWith("Expecting: one of these possible Token sequences:\n  1. [ABNF_STRING]\n  2. [ABNF_NUMVAL]\n  3. [ABNF_RULENAME]\n  4. [(]\n  5. [[]\nbut found:");
		}
	}

	RailroadExpression? parsePegChoice(int depth) {
		this._guard.depth(depth, this._cursor);
		int start = this._stack.count;
		while (true) {
			RailroadExpression? alternative = null;
			if ((alternative = this.parsePegSequence(depth)) == null) {
				return null;
			}
			this._stack.add(alternative!);
			if (this.peek != 16) {
				return this.choice(start);
			}
			this.take();
		}
	}

	RailroadExpression? parsePegSequence(int depth) {
		int start = this._stack.count;
		int t14219_p;
		do {
			RailroadExpression? element = null;
			if ((element = this.parsePegPrefix(depth)) == null) {
				return null;
			}
			this._stack.add(element!);
		} while (((((((t14219_p = this.peek) == 18) || (t14219_p == 19)) || (t14219_p == 33)) || (t14219_p == 32)) || (t14219_p == 5)) || (t14219_p == 20));
		return this.sequence(start);
	}

	RailroadExpression? parsePegPrefix(int depth) {
		int t14220_p;
		int? prefix = (((t14220_p = this.peek) == 18) || (t14220_p == 19)) ? this.take().kind : null;
		RailroadExpression? term = null;
		if ((term = this.parsePegPrimary(depth)) == null) {
			return null;
		}
		int t14222_s = this.peek;
		if (t14222_s == 12) {
			this.take();
			RailroadOptional t14223_new = RailroadOptional();
			t14223_new.element = term!;
			term = t14223_new;
			this._guard.elements(++this._elements, this._cursor);
		} else if ((t14222_s == 13) || (t14222_s == 14)) {
			RailroadRepetition t14224_new = RailroadRepetition();
			t14224_new.element = term!;
			t14224_new.min = (this.take().kind == 14) ? 1 : 0;
			term = t14224_new;
			this._guard.elements(++this._elements, this._cursor);
		}
		if (prefix == null) {
			return term!;
		}
		this._guard.elements(++this._elements, this._cursor);
		RailroadLookahead t14225_new = RailroadLookahead();
		t14225_new.element = term!;
		t14225_new.negative = prefix! == 19;
		return t14225_new;
	}

	RailroadExpression? parsePegPrimary(int depth) {
		this._guard.elements(++this._elements, this._cursor);
		RailroadToken token = this.current;
		int t14226_s = token.kind;
		if (t14226_s == 33) {
			this.take();
			RailroadTerminal t14227_new = RailroadTerminal();
			t14227_new.value = this.stringValue(token);
			return t14227_new;
		} else if (t14226_s == 32) {
			this.take();
			RailroadNonterminal t14228_new = RailroadNonterminal();
			t14228_new.name = this.store(this.text_a, this._text_o + token.start, token.length);
			return t14228_new;
		} else if (t14226_s == 5) {
			this.take();
			RailroadExpression? group = this.parsePegChoice(depth + 1);
			return ((group != null) && this.expect(6, ")")) ? group! : null;
		} else if (t14226_s == 20) {
			this.take();
			RailroadSpecial t14229_new = RailroadSpecial();
			t14229_new.text = ".";
			return t14229_new;
		} else {
			return this.failWith("Expecting: one of these possible Token sequences:\n  1. [PEG_STRING]\n  2. [PEG_ID]\n  3. [(]\n  4. [.]\nbut found:");
		}
	}

	RailroadExpression sequence(int start) {
		if ((this._stack.count - start) == 1) {
			return this.pop(start);
		}
		RailroadSequence sequence = RailroadSequence();
		List<RailroadExpression> t14230_l = sequence.elements;
		int t14234_p = this._stack.asSpan();
		List<RailroadExpression?> t14231_a = this._stack._items ?? (const <RailroadExpression?>[]);
		int t14232_o = t14234_p ~/ 67108864;
		int t14233_n = t14234_p % 67108864;
		int t14235_o = t14232_o + start;
		int t14236_n = t14233_n - start;
		for (int t14237_i = 0; t14237_i < t14236_n; t14237_i++) {
			t14230_l.add(t14231_a[t14235_o + t14237_i]!);
		}
		this._stack.truncate(start);
		return sequence;
	}

	RailroadExpression choice(int start) {
		if ((this._stack.count - start) == 1) {
			return this.pop(start);
		}
		RailroadChoice choice = RailroadChoice();
		List<RailroadExpression> t14238_l = choice.alternatives;
		int t14242_p = this._stack.asSpan();
		List<RailroadExpression?> t14239_a = this._stack._items ?? (const <RailroadExpression?>[]);
		int t14240_o = t14242_p ~/ 67108864;
		int t14241_n = t14242_p % 67108864;
		int t14243_o = t14240_o + start;
		int t14244_n = t14241_n - start;
		for (int t14245_i = 0; t14245_i < t14244_n; t14245_i++) {
			t14238_l.add(t14239_a[t14243_o + t14245_i]!);
		}
		this._stack.truncate(start);
		return choice;
	}

	RailroadExpression pop(int start) {
		RailroadExpression only = this._stack.getItem(start);
		this._stack.truncate(start);
		return only;
	}

	bool expect(int kind, String image) {
		if (this.peek == kind) {
			this.take();
			return true;
		}
		return this.fail("Expecting token of type '${image}' but found");
	}

	String stringValue(RailroadToken token) {
		this._converted.truncate(0);
		RailroadText.unescape(this.text_a, this._text_o + token.start, token.length, this._converted);
		int t14249_p = this._converted.asSpan();
		Uint16List t14246_a = this._converted._items ?? emptyU16;
		int t14247_o = t14249_p ~/ 67108864;
		int t14248_n = t14249_p % 67108864;
		return this.store(t14246_a, t14247_o, t14248_n);
	}

	String store(Uint16List value_a, int value_o, int value_n) {
		if (!FlowchartText.hasPlaceholder(value_a, value_o, value_n)) {
			return String.fromCharCodes(value_a, value_o, value_o + value_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(value_a, value_o, value_n, this._restored);
		int t14253_p = this._restored.asSpan();
		Uint16List t14250_a = this._restored._items ?? emptyU16;
		int t14251_o = t14253_p ~/ 67108864;
		int t14252_n = t14253_p % 67108864;
		return String.fromCharCodes(t14250_a, t14251_o, t14251_o + t14252_n);
	}

	RailroadExpression? failWith(String message) {
		this.fail(message);
		return null;
	}

	bool fail(String message) {
		if (this._error == null) {
			this._error = message;
			this._errorAt = this._at;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context, String? lexerError) {
		String? parserError = null;
		if (this._error != null) {
			RailroadToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			if (token.kind == 38) {
				parserError = "Parse error on line ?, column ?: ${this._error!} ``.";
			} else {
				(int, int) t14254_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
				int line = t14254_t.$1;
				int column = t14254_t.$2;
				parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length)}`.";
			}
		}
		RailroadToken refused = (this._error == null) ? (RailroadToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
