// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Parser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<C4Token?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late C4Document _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _depth = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _strings = PooledStringTable();
	PooledList<C4Statement> _statements = PooledList<C4Statement>();
	PooledList<C4Argument> _arguments = PooledList<C4Argument>();
	PooledChars _scratch = PooledChars();

	C4Parser.ofCharSpanC4TokenSpanDiagramParseContextC4Document(Uint16List text_a, int text_o, int text_n, List<C4Token?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, C4Document document) {
		int t7736_o = text_o;
		int t7737_n = text_n;
		this.text_a = text_a;
		this._text_o = t7736_o;
		this._text_n = t7737_n;
		int t7738_o = tokens_o;
		int t7739_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t7738_o;
		this._tokens_n = t7739_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	C4Parser();

	C4Parser._copy(C4Parser other) {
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
		this._depth = other._depth;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._strings = other._strings.copy();
		this._statements = other._statements.copy();
		this._arguments = other._arguments.copy();
		this._scratch = other._scratch.copy();
	}

	C4Parser copy() {
		return C4Parser._copy(this);
	}

	static C4Document? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<C4Token> tokens = PooledList<C4Token>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t7744_p = text.asSpan();
			Uint16List t7741_a = text._items ?? emptyU16;
			int t7742_o = t7744_p ~/ 67108864;
			int t7743_n = t7744_p % 67108864;
			C4Lexer.lex(t7741_a, t7742_o, t7743_n, tokens);
			C4Document document = C4Document();
			int t7748_p = text.asSpan();
			Uint16List t7745_a = text._items ?? emptyU16;
			int t7746_o = t7748_p ~/ 67108864;
			int t7747_n = t7748_p % 67108864;
			int t7752_p = tokens.asSpan();
			List<C4Token?> t7749_a = tokens._items ?? (const <C4Token?>[]);
			int t7750_o = t7752_p ~/ 67108864;
			int t7751_n = t7752_p % 67108864;
			C4Parser parser = C4Parser.ofCharSpanC4TokenSpanDiagramParseContextC4Document(t7745_a, t7746_o, t7747_n, t7749_a, t7750_o, t7751_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<C4Statement> t7754_l = document.statements;
				int t7758_p = parser._statements.asSpan();
				List<C4Statement?> t7755_a = parser._statements._items ?? (const <C4Statement?>[]);
				int t7756_o = t7758_p ~/ 67108864;
				int t7757_n = t7758_p % 67108864;
				for (int t7759_i = 0; t7759_i < t7757_n; t7759_i++) {
					t7754_l.add(t7755_a[t7756_o + t7759_i]!);
				}
			} finally {
				parser.dispose();
			}
			return document;
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._strings.dispose();
		this._statements.dispose();
		this._arguments.dispose();
		this._scratch.dispose();
	}

	C4Token get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	C4Token take() {
		C4Token token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	static bool isOther(int kind) {
		return ((((kind == 6) || (kind == 7)) || (kind == 8)) || (kind == 10)) || (kind == 12);
	}

	static bool isDiagram(int kind) {
		return (((kind == 14) || (kind == 15)) || (kind == 16)) || (kind == 17);
	}

	bool parseStart() {
		if (this.peek != 13) {
			return this.fail("'C4_CONTEXT', 'C4_CONTAINER', 'C4_COMPONENT', 'C4_DYNAMIC', 'C4_DEPLOYMENT', 'direction_tb', 'direction_bt', 'direction_rl', 'direction_lr'");
		}
		this._document.kind = this.take().value;
		if (this.peek != 4) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		if (!this.parseStatements(false)) {
			return false;
		}
		if (this.peek != 2) {
			return this.fail("'EOF'");
		}
		this.take();
		return (this.peek == 0) || this.fail("'\$end'");
	}

	bool parseStatements(bool inBoundary) {
		bool first = true;
		while (true) {
			if (C4Parser.isOther(this.peek)) {
				if (first && inBoundary) {
					return this.fail("'PERSON', 'SYSTEM', 'BOUNDARY', 'CONTAINER', 'COMPONENT', 'NODE', 'REL', 'UPDATE_EL_STYLE'");
				}
				if (!this.parseOther()) {
					return false;
				}
				first = false;
				if (this.peek == 4) {
					this.take();
					continue;
				}
				if (!C4Parser.isDiagram(this.peek)) {
					return true;
				}
			} else if (!C4Parser.isDiagram(this.peek)) {
				return (!first) || this.fail(inBoundary ? "'PERSON', 'SYSTEM', 'BOUNDARY', 'CONTAINER', 'COMPONENT', 'NODE', 'REL', 'UPDATE_EL_STYLE'" : "a statement");
			}
			if (!this.parseDiagram()) {
				return false;
			}
			first = false;
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
			if (this.peek != 4) {
				return true;
			}
			this.take();
		}
	}

	bool parseOther() {
		C4Token token = this.take();
		int t7760_s = token.kind;
		if (t7760_s == 6) {
			int t7764_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t7761_a = this.text_a;
			int t7762_o = t7764_p ~/ 67108864;
			int t7763_n = t7764_p % 67108864;
			this._document.diagramTitle = C4Parser.nullIfEmpty(this.plain(t7761_a, t7762_o + 6, t7763_n - 6));
			return true;
		} else if (t7760_s == 7) {
			int t7768_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t7765_a = this.text_a;
			int t7766_o = t7768_p ~/ 67108864;
			int t7767_n = t7768_p % 67108864;
			this._document.accessibilityDescription = C4Parser.nullIfEmpty(this.plain(t7765_a, t7766_o + 15, t7767_n - 15));
			return true;
		} else if (t7760_s == 8) {
			if (this.peek != 9) {
				return this.fail("'acc_title_value'");
			}
			int t7772_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t7769_a = this.text_a;
			int t7770_o = t7772_p ~/ 67108864;
			int t7771_n = t7772_p % 67108864;
			int t7776_p = StateLexer.trim(t7769_a, t7770_o, t7771_n);
			Uint16List t7773_a = t7769_a;
			int t7774_o = t7776_p ~/ 67108864;
			int t7775_n = t7776_p % 67108864;
			this._document.diagramTitle = C4Parser.nullIfEmpty(this.plain(t7773_a, t7774_o, t7775_n));
			return true;
		} else if (t7760_s == 10) {
			if (this.peek != 11) {
				return this.fail("'acc_descr_value'");
			}
			int t7780_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t7777_a = this.text_a;
			int t7778_o = t7780_p ~/ 67108864;
			int t7779_n = t7780_p % 67108864;
			int t7784_p = StateLexer.trim(t7777_a, t7778_o, t7779_n);
			Uint16List t7781_a = t7777_a;
			int t7782_o = t7784_p ~/ 67108864;
			int t7783_n = t7784_p % 67108864;
			this._document.accessibilityDescription = C4Parser.nullIfEmpty(this.plain(t7781_a, t7782_o, t7783_n));
			return true;
		} else {
			int t7788_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t7785_a = this.text_a;
			int t7786_o = t7788_p ~/ 67108864;
			int t7787_n = t7788_p % 67108864;
			int t7792_p = StateLexer.trim(t7785_a, t7786_o, t7787_n);
			Uint16List t7789_a = t7785_a;
			int t7790_o = t7792_p ~/ 67108864;
			int t7791_n = t7792_p % 67108864;
			this._document.accessibilityDescription = C4Parser.nullIfEmpty(this.plain(t7789_a, t7790_o, t7791_n));
			return true;
		}
	}

	static String? nullIfEmpty(String text) {
		return (text.length == 0) ? null : text;
	}

	bool parseDiagram() {
		C4Token macro = this.take();
		List<List<C4Argument>?> arguments_ = List<List<C4Argument>?>.filled(1, null);
		if (!this.parseAttributes(arguments_)) {
			return false;
		}
		int t7793_s = macro.kind;
		if (t7793_s == 14) {
			this._statements.add(C4Element(macro.value, arguments_[0]!));
			return true;
		} else if (t7793_s == 16) {
			this._statements.add(C4Relation(macro.value, arguments_[0]!));
			return true;
		} else if (t7793_s == 17) {
			this._statements.add(C4Update(macro.value, arguments_[0]!));
			return true;
		}
		if (this.peek == 22) {
			this.take();
			if (this.peek != 4) {
				return this.fail("'NEWLINE'");
			}
			this.take();
		} else if (this.peek == 4) {
			this.take();
			if (this.peek != 22) {
				return this.fail("'LBRACE'");
			}
			this.take();
			if (this.peek == 4) {
				this.take();
			}
		} else {
			return this.fail("'LBRACE', 'NEWLINE'");
		}
		this._depth++;
		this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
		this._guard.depth(this._depth, this._cursor);
		int from = this._statements.count;
		if (!this.parseStatements(true)) {
			return false;
		}
		if (this.peek != 23) {
			return this.fail("'RBRACE'");
		}
		this.take();
		this._depth--;
		int t7797_p = this._statements.asSpan();
		List<C4Statement?> t7794_a = this._statements._items ?? (const <C4Statement?>[]);
		int t7795_o = t7797_p ~/ 67108864;
		int t7796_n = t7797_p % 67108864;
		List<C4Statement?> children_a = t7794_a;
		int children_o = t7795_o + from;
		int children_n = t7796_n - from;
		List<C4Statement> statements = <C4Statement>[];
		for (int t7798_i = 0; t7798_i < children_n; t7798_i++) {
			statements.add(children_a[children_o + t7798_i]!);
		}
		this._statements.truncate(from);
		C4Boundary t7799_new = C4Boundary(macro.value, arguments_[0]!);
		t7799_new.statements = statements;
		this._statements.add(t7799_new);
		return true;
	}

	bool parseAttributes(List<List<C4Argument>?> arguments_) {
		arguments_[0] = null;
		int from = this._arguments.count;
		while (this.current.isAttribute) {
			C4Token token = this.take();
			int t7800_s = token.kind;
			if (t7800_s == 19) {
				this._arguments.add(C4Argument.ofString(this.value(token)));
			} else if (t7800_s == 20) {
				if (this.peek != 21) {
					this._arguments.truncate(from);
					return this.fail("'STR_VALUE'");
				}
				String name = this.value(token);
				this._arguments.add(C4Argument.ofStringString(name, this.value(this.take())));
			} else {
				this._arguments.add(C4Argument.ofString(""));
			}
		}
		if (this._arguments.count == from) {
			return this.fail("'ATTRIBUTE', 'ATTRIBUTE_EMPTY', 'STR', 'STR_KEY'");
		}
		int t7804_p = this._arguments.asSpan();
		List<C4Argument?> t7801_a = this._arguments._items ?? (const <C4Argument?>[]);
		int t7802_o = t7804_p ~/ 67108864;
		int t7803_n = t7804_p % 67108864;
		List<C4Argument?> items_a = t7801_a;
		int items_o = t7802_o + from;
		int items_n = t7803_n - from;
		arguments_[0] = <C4Argument>[];
		for (int t7805_i = 0; t7805_i < items_n; t7805_i++) {
			arguments_[0]!.add(items_a[items_o + t7805_i]!);
		}
		this._arguments.truncate(from);
		return true;
	}

	String value(C4Token token) {
		int t7809_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t7806_a = this.text_a;
		int t7807_o = t7809_p ~/ 67108864;
		int t7808_n = t7809_p % 67108864;
		int text_p = StateLexer.trim(t7806_a, t7807_o, t7808_n);
		Uint16List text_a = t7806_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._strings.getItem(this._strings.getOrAddCharSpan(text_a, text_o, text_n));
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t7813_p = this._scratch.asSpan();
		Uint16List t7810_a = this._scratch._items ?? emptyU16;
		int t7811_o = t7813_p ~/ 67108864;
		int t7812_n = t7813_p % 67108864;
		return this._strings.getItem(this._strings.getOrAddCharSpan(t7810_a, t7811_o, t7812_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t7817_p = this._scratch.asSpan();
		Uint16List t7814_a = this._scratch._items ?? emptyU16;
		int t7815_o = t7817_p ~/ 67108864;
		int t7816_n = t7817_p % 67108864;
		return String.fromCharCodes(t7814_a, t7815_o, t7815_o + t7816_n);
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		C4Token token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t7818_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t7818_t.$1;
		int column = t7818_t.$2;
		(int, int) t7819_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t7819_t.$1;
		String? t7820_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t7820_p = this._expected) != null) && (t7820_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23]), <String?>["End", "Error", "Eof", "EofInStruct", "Newline", "Direction", "Title", "AccDescription", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Header", "Element", "Boundary", "Relation", "Update", "AttributeEmpty", "Str", "StrKey", "StrValue", "LBrace", "RBrace"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t7822_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t7822_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
