// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<PieToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late PieDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledList<PieSection> _sections = PooledList<PieSection>();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	PieParser.ofCharSpanPieTokenSpanDiagramParseContextPieDocument(Uint16List text_a, int text_o, int text_n, List<PieToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, PieDocument document) {
		int t13426_o = text_o;
		int t13427_n = text_n;
		this.text_a = text_a;
		this._text_o = t13426_o;
		this._text_n = t13427_n;
		int t13428_o = tokens_o;
		int t13429_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t13428_o;
		this._tokens_n = t13429_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	PieParser();

	PieParser._copy(PieParser other) {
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
		this._error = other._error;
		this._errorAt = other._errorAt;
		this._sections = other._sections.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	PieParser copy() {
		return PieParser._copy(this);
	}

	static PieDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<PieToken> tokens = PooledList<PieToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t13434_p = text.asSpan();
			Uint16List t13431_a = text._items ?? emptyU16;
			int t13432_o = t13434_p ~/ 67108864;
			int t13433_n = t13434_p % 67108864;
			String? lexerError = PieLexer.lex(t13431_a, t13432_o, t13433_n, 0, tokens);
			PieDocument document = PieDocument();
			int t13438_p = text.asSpan();
			Uint16List t13435_a = text._items ?? emptyU16;
			int t13436_o = t13438_p ~/ 67108864;
			int t13437_n = t13438_p % 67108864;
			int t13442_p = tokens.asSpan();
			List<PieToken?> t13439_a = tokens._items ?? (const <PieToken?>[]);
			int t13440_o = t13442_p ~/ 67108864;
			int t13441_n = t13442_p % 67108864;
			PieParser parser = PieParser.ofCharSpanPieTokenSpanDiagramParseContextPieDocument(t13435_a, t13436_o, t13437_n, t13439_a, t13440_o, t13441_n, context, document);
			try {
				bool parsed = parser.parsePie();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				int sections_p = parser._sections.asSpan();
				List<PieSection?> sections_a = parser._sections._items ?? (const <PieSection?>[]);
				int sections_o = sections_p ~/ 67108864;
				int sections_n = sections_p % 67108864;
				List<PieSection?> t13444_a = sections_a;
				int t13445_o = sections_o;
				int t13446_n = sections_n;
				for (int t13447_i = 0; t13447_i < t13446_n; t13447_i++) {
					PieSection section = t13444_a[t13445_o + t13447_i]!;
					{
						if (section.value < 0.0) {
							(int, int) t13448_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
							int line = t13448_t.$1;
							context.addErrorStringIntInt(PieParser.negativeMessage(section), line, 1);
							return null;
						}
					}
				}
				List<PieSection> t13449_l = document.sections;
				for (int t13450_i = 0; t13450_i < sections_n; t13450_i++) {
					t13449_l.add(sections_a[sections_o + t13450_i]!);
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

	static String negativeMessage(PieSection section) {
		return "\"${section.label}\" has invalid value: ${JsNumber.toString_(section.value)}. Negative values are not allowed in pie charts. All slice values must be >= 0.";
	}

	void dispose() {
		this._sections.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	PieToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	PieToken take() {
		PieToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parsePie() {
		this.skipNewLines();
		if (this.peek != 0) {
			return this.fail("Expecting token of type 'pie' but found");
		}
		this.take();
		if (this.peek == 1) {
			this.take();
			this._document.showData = true;
		}
		while (true) {
			int t13451_s = this.peek;
			if (t13451_s == 8) {
				this.take();
				continue;
			} else if (((t13451_s == 4) || (t13451_s == 5)) || (t13451_s == 6)) {
				if (!this.parseTitleOrAccessibility()) {
					return false;
				}
			} else if (t13451_s == 7) {
				if (!this.parseSection()) {
					return false;
				}
			} else if (t13451_s == 9) {
				return true;
			} else {
				return this.fail("Expecting token of type 'EOF' but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseTitleOrAccessibility() {
		PieToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t13452_s = token.kind;
		if (t13452_s == 4) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t13452_s == 5) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	bool parseSection() {
		PieToken label = this.take();
		if (this.peek != 2) {
			return this.fail("Expecting token of type ':' but found");
		}
		this.take();
		if (this.peek != 3) {
			return this.fail("Expecting token of type 'NUMBER_PIE' but found");
		}
		PieToken number = this.take();
		if (!this.parseEndOfLine()) {
			return false;
		}
		this._value.truncate(0);
		CommonTerminals.stringValue(this.text_a, this._text_o + label.start, label.length, this._value);
		double value = doubleParseSpan(this.text_a, this._text_o + number.start, number.length, 36);
		this._sections.add(PieSection(this.store(), value));
		this._guard.elements(this._sections.count, this._cursor);
		return true;
	}

	bool parseEndOfLine() {
		if (this.peek == 9) {
			return true;
		}
		if (this.peek != 8) {
			return this.fail("Expecting token of type 'NEWLINE' but found");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 8) {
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
		int t13456_p = this._restored.asSpan();
		Uint16List t13453_a = this._restored._items ?? emptyU16;
		int t13454_o = t13456_p ~/ 67108864;
		int t13455_n = t13456_p % 67108864;
		return String.fromCharCodes(t13453_a, t13454_o, t13454_o + t13455_n);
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
			PieToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t13457_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t13457_t.$1;
			int column = t13457_t.$2;
			String image = (token.kind == 9) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		PieToken refused = (this._error == null) ? (PieToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
