// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<CynefinToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late CynefinDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _elements = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	CynefinParser.ofCharSpanCynefinTokenSpanDiagramParseContextCynefinDocument(Uint16List text_a, int text_o, int text_n, List<CynefinToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, CynefinDocument document) {
		int t8430_o = text_o;
		int t8431_n = text_n;
		this.text_a = text_a;
		this._text_o = t8430_o;
		this._text_n = t8431_n;
		int t8432_o = tokens_o;
		int t8433_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t8432_o;
		this._tokens_n = t8433_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	CynefinParser();

	CynefinParser._copy(CynefinParser other) {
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
		this._restored = other._restored.copy();
	}

	CynefinParser copy() {
		return CynefinParser._copy(this);
	}

	static CynefinDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<CynefinToken> tokens = PooledList<CynefinToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t8438_p = text.asSpan();
			Uint16List t8435_a = text._items ?? emptyU16;
			int t8436_o = t8438_p ~/ 67108864;
			int t8437_n = t8438_p % 67108864;
			String? lexerError = CynefinLexer.lex(t8435_a, t8436_o, t8437_n, 0, tokens);
			CynefinDocument document = CynefinDocument();
			int t8442_p = text.asSpan();
			Uint16List t8439_a = text._items ?? emptyU16;
			int t8440_o = t8442_p ~/ 67108864;
			int t8441_n = t8442_p % 67108864;
			int t8446_p = tokens.asSpan();
			List<CynefinToken?> t8443_a = tokens._items ?? (const <CynefinToken?>[]);
			int t8444_o = t8446_p ~/ 67108864;
			int t8445_n = t8446_p % 67108864;
			CynefinParser parser = CynefinParser.ofCharSpanCynefinTokenSpanDiagramParseContextCynefinDocument(t8439_a, t8440_o, t8441_n, t8443_a, t8444_o, t8445_n, context, document);
			try {
				if ((!parser.parseCynefin()) || (lexerError != null)) {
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
		this._restored.dispose();
	}

	CynefinToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	int peekAt(int offset) {
		return this.tokens_a[this._tokens_o + math.min(this._at + offset, this._tokens_n - 1)]!.kind;
	}

	CynefinToken take() {
		CynefinToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseCynefin() {
		this.skipNewLines();
		int t8448_p;
		if (!(((t8448_p = this.peek) == 1) || (t8448_p == 0))) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [cynefin-beta]\n  2. [cynefin-beta:]\nbut found:");
		}
		this.take();
		while (true) {
			int t8449_s = this.peek;
			if (t8449_s == 9) {
				this.take();
				continue;
			} else if (((t8449_s == 5) || (t8449_s == 6)) || (t8449_s == 7)) {
				if (!this.parseTitleOrAccessibility()) {
					return false;
				}
			} else if ((t8449_s == 4) && ((this.peekAt(1) == 2) && this.isTransition())) {
				this.parseTransition();
			} else if (t8449_s == 4) {
				this.parseDomainBlock();
			} else if (t8449_s == 10) {
				return true;
			} else {
				return this.fail("Expecting end of file but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseTitleOrAccessibility() {
		CynefinToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t8450_s = token.kind;
		if (t8450_s == 5) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t8450_s == 6) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	bool isTransition() {
		if (this.peekAt(2) != 4) {
			return false;
		}
		int end = (this.peekAt(3) == 3) ? ((this.peekAt(4) == 8) ? this.peekAt(5) : 3) : this.peekAt(3);
		return (end == 9) || (end == 10);
	}

	void parseDomainBlock() {
		CynefinDomainBlock block = CynefinDomainBlock();
		block.domain = this.domainOf(this.take());
		this.skipNewLines();
		while (this.peek == 8) {
			block.items.add(this.stringValue(this.take()));
			this._guard.elements(++this._elements, this._cursor);
			this.skipNewLines();
		}
		this._document.domains.add(block);
	}

	void parseTransition() {
		int from = this.domainOf(this.take());
		this.take();
		int to = this.domainOf(this.take());
		String? label = null;
		if (this.peek == 3) {
			this.take();
			label = this.stringValue(this.take());
		}
		this.skipNewLines();
		CynefinTransition t8451_new = CynefinTransition();
		t8451_new.from = from;
		t8451_new.to = to;
		t8451_new.label = label;
		this._document.transitions.add(t8451_new);
		this._guard.elements(++this._elements, this._cursor);
	}

	int domainOf(CynefinToken token) {
		return CynefinLexer.domain(this.text_a, this._text_o + token.start, token.length);
	}

	String stringValue(CynefinToken token) {
		this._value.truncate(0);
		CommonTerminals.stringValue(this.text_a, this._text_o + token.start, token.length, this._value);
		return this.store();
	}

	bool parseEndOfLine() {
		if (this.peek == 10) {
			return true;
		}
		if (this.peek != 9) {
			return this.fail("Expecting token of type 'NEWLINE' but found");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 9) {
			this.take();
		}
	}

	String store() {
		int value_p = this._value.asSpan();
		Uint16List value_a = this._value._items ?? emptyU16;
		int value_o = value_p ~/ 67108864;
		int value_n = value_p % 67108864;
		if (!FlowchartText.hasPlaceholder(value_a, value_o, value_n)) {
			return String.fromCharCodes(value_a, value_o, value_o + value_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(value_a, value_o, value_n, this._restored);
		int t8455_p = this._restored.asSpan();
		Uint16List t8452_a = this._restored._items ?? emptyU16;
		int t8453_o = t8455_p ~/ 67108864;
		int t8454_n = t8455_p % 67108864;
		return String.fromCharCodes(t8452_a, t8453_o, t8453_o + t8454_n);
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
			CynefinToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t8456_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t8456_t.$1;
			int column = t8456_t.$2;
			String image = (token.kind == 10) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		CynefinToken refused = (this._error == null) ? (CynefinToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
