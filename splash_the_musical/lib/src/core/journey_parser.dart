// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<JourneyToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late JourneyDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _strings = PooledStringTable();
	PooledList<JourneyStatement> _statements = PooledList<JourneyStatement>();
	PooledList<String> _people = PooledList<String>();
	PooledChars _scratch = PooledChars();
	JourneyToken _title = JourneyToken();
	JourneyToken _accTitle = JourneyToken();
	JourneyToken _accDescr = JourneyToken();

	JourneyParser.ofCharSpanJourneyTokenSpanDiagramParseContextJourneyDocument(Uint16List text_a, int text_o, int text_n, List<JourneyToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, JourneyDocument document) {
		int t12782_o = text_o;
		int t12783_n = text_n;
		this.text_a = text_a;
		this._text_o = t12782_o;
		this._text_n = t12783_n;
		int t12784_o = tokens_o;
		int t12785_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t12784_o;
		this._tokens_n = t12785_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	JourneyParser();

	JourneyParser._copy(JourneyParser other) {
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
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._strings = other._strings.copy();
		this._statements = other._statements.copy();
		this._people = other._people.copy();
		this._scratch = other._scratch.copy();
		this._title = other._title;
		this._accTitle = other._accTitle;
		this._accDescr = other._accDescr;
	}

	JourneyParser copy() {
		return JourneyParser._copy(this);
	}

	static JourneyDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<JourneyToken> tokens = PooledList<JourneyToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t12790_p = text.asSpan();
			Uint16List t12787_a = text._items ?? emptyU16;
			int t12788_o = t12790_p ~/ 67108864;
			int t12789_n = t12790_p % 67108864;
			JourneyLexer.lex(t12787_a, t12788_o, t12789_n, tokens);
			JourneyDocument document = JourneyDocument();
			int t12794_p = text.asSpan();
			Uint16List t12791_a = text._items ?? emptyU16;
			int t12792_o = t12794_p ~/ 67108864;
			int t12793_n = t12794_p % 67108864;
			int t12798_p = tokens.asSpan();
			List<JourneyToken?> t12795_a = tokens._items ?? (const <JourneyToken?>[]);
			int t12796_o = t12798_p ~/ 67108864;
			int t12797_n = t12798_p % 67108864;
			JourneyParser parser = JourneyParser.ofCharSpanJourneyTokenSpanDiagramParseContextJourneyDocument(t12791_a, t12792_o, t12793_n, t12795_a, t12796_o, t12797_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				parser.finish();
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
		this._people.dispose();
		this._scratch.dispose();
	}

	JourneyToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	JourneyToken take() {
		JourneyToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 4) {
			return this.fail("'journey'");
		}
		this.take();
		while (true) {
			int t12800_s = this.peek;
			if (t12800_s == 3) {
				this.take();
				continue;
			} else if (t12800_s == 1) {
				this.take();
				return (this.peek == 0) || this.fail("\$end");
			} else {
				if (!this.parseStatement()) {
					return false;
				}
				this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
				this._guard.statement(this._cursor);
				continue;
			}
		}
	}

	bool parseStatement() {
		int t12801_s = this.peek;
		if (t12801_s == 5) {
			this._title = this.take();
			return true;
		} else if (t12801_s == 6) {
			this.take();
			if (this.peek != 7) {
				return this.fail("'acc_title_value'");
			}
			this._accTitle = this.take();
			return true;
		} else if (t12801_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_descr_value'");
			}
			this._accDescr = this.take();
			return true;
		} else if (t12801_s == 10) {
			this._accDescr = this.take();
			return true;
		} else if (t12801_s == 11) {
			int t12805_p = this.value(this.take(), "section");
			Uint16List t12802_a = this.text_a;
			int t12803_o = t12805_p ~/ 67108864;
			int t12804_n = t12805_p % 67108864;
			this._statements.add(JourneySection(this.plain(t12802_a, t12803_o, t12804_n)));
			return true;
		} else if (t12801_s == 12) {
			{
				JourneyToken name = this.take();
				if (this.peek != 13) {
					return this.fail("'taskData'");
				}
				this.addTask(name, this.take());
				return true;
			}
		} else {
			return this.fail(null);
		}
	}

	void addTask(JourneyToken name, JourneyToken data) {
		int rest_p = data.text(this.text_a, this._text_o, this._text_n);
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int colon = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58);
		int t12809_p = name.text(this.text_a, this._text_o, this._text_n);
		Uint16List t12806_a = this.text_a;
		int t12807_o = t12809_p ~/ 67108864;
		int t12808_n = t12809_p % 67108864;
		String t12810_b = this.plain(t12806_a, t12807_o, t12808_n);
		int t12814_p = StateLexer.trim(rest_a, rest_o, (colon < 0) ? rest_n : colon);
		Uint16List t12811_a = rest_a;
		int t12812_o = t12814_p ~/ 67108864;
		int t12813_n = t12814_p % 67108864;
		JourneyTask task = JourneyTask(t12810_b, this.intern(t12811_a, t12812_o, t12813_n));
		if (colon >= 0) {
			int t12815_o = rest_o + (colon + 1);
			int t12816_n = rest_n - (colon + 1);
			rest_a = rest_a;
			rest_o = t12815_o;
			rest_n = t12816_n;
			int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58);
			if (end >= 0) {
				int t12817_o = rest_o;
				int t12818_n = end;
				rest_a = rest_a;
				rest_o = t12817_o;
				rest_n = t12818_n;
			}
			this._people.truncate(0);
			while (true) {
				int comma = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 44);
				int t12822_p = StateLexer.trim(rest_a, rest_o, (comma < 0) ? rest_n : comma);
				Uint16List t12819_a = rest_a;
				int t12820_o = t12822_p ~/ 67108864;
				int t12821_n = t12822_p % 67108864;
				this._people.add(this.intern(t12819_a, t12820_o, t12821_n));
				if (comma < 0) {
					break;
				}
				int t12823_o = rest_o + (comma + 1);
				int t12824_n = rest_n - (comma + 1);
				rest_a = rest_a;
				rest_o = t12823_o;
				rest_n = t12824_n;
			}
			List<String> t12825_l = task.people;
			int t12829_p = this._people.asSpan();
			List<String?> t12826_a = this._people._items ?? (const <String?>[]);
			int t12827_o = t12829_p ~/ 67108864;
			int t12828_n = t12829_p % 67108864;
			for (int t12830_i = 0; t12830_i < t12828_n; t12830_i++) {
				t12825_l.add(t12826_a[t12827_o + t12830_i]!);
			}
		}
		this._statements.add(task);
	}

	int value(JourneyToken token, String keyword) {
		int t12834_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t12831_a = this.text_a;
		int t12832_o = t12834_p ~/ 67108864;
		int t12833_n = t12834_p % 67108864;
		return (t12832_o + (keyword.length + 1)) * 67108864 + (t12833_n - (keyword.length + 1));
	}

	void finish() {
		if (this._title.kind == 5) {
			int t12838_p = this.value(this._title, "title");
			Uint16List t12835_a = this.text_a;
			int t12836_o = t12838_p ~/ 67108864;
			int t12837_n = t12838_p % 67108864;
			this._document.diagramTitle = this.plain(t12835_a, t12836_o, t12837_n);
		}
		if (this._accTitle.kind == 7) {
			int t12842_p = this._accTitle.text(this.text_a, this._text_o, this._text_n);
			Uint16List t12839_a = this.text_a;
			int t12840_o = t12842_p ~/ 67108864;
			int t12841_n = t12842_p % 67108864;
			int t12846_p = StateLexer.trim(t12839_a, t12840_o, t12841_n);
			Uint16List t12843_a = t12839_a;
			int t12844_o = t12846_p ~/ 67108864;
			int t12845_n = t12846_p % 67108864;
			this._document.accessibilityTitle = this.plain(t12843_a, t12844_o, t12845_n);
		}
		int t12847_p;
		if (((t12847_p = this._accDescr.kind) == 9) || (t12847_p == 10)) {
			int t12851_p = this._accDescr.text(this.text_a, this._text_o, this._text_n);
			Uint16List t12848_a = this.text_a;
			int t12849_o = t12851_p ~/ 67108864;
			int t12850_n = t12851_p % 67108864;
			int t12855_p = StateLexer.trim(t12848_a, t12849_o, t12850_n);
			Uint16List t12852_a = t12848_a;
			int t12853_o = t12855_p ~/ 67108864;
			int t12854_n = t12855_p % 67108864;
			this._document.accessibilityDescription = this.plain(t12852_a, t12853_o, t12854_n);
		}
		List<JourneyStatement> t12856_l = this._document.statements;
		int t12860_p = this._statements.asSpan();
		List<JourneyStatement?> t12857_a = this._statements._items ?? (const <JourneyStatement?>[]);
		int t12858_o = t12860_p ~/ 67108864;
		int t12859_n = t12860_p % 67108864;
		for (int t12861_i = 0; t12861_i < t12859_n; t12861_i++) {
			t12856_l.add(t12857_a[t12858_o + t12861_i]!);
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t12865_p = this._scratch.asSpan();
		Uint16List t12862_a = this._scratch._items ?? emptyU16;
		int t12863_o = t12865_p ~/ 67108864;
		int t12864_n = t12865_p % 67108864;
		return String.fromCharCodes(t12862_a, t12863_o, t12863_o + t12864_n);
	}

	String intern(Uint16List text_a, int text_o, int text_n) {
		if (FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			this._scratch.truncate(0);
			FlowchartText.restore(text_a, text_o, text_n, this._scratch);
			int t12869_p = this._scratch.asSpan();
			Uint16List t12866_a = this._scratch._items ?? emptyU16;
			int t12867_o = t12869_p ~/ 67108864;
			int t12868_n = t12869_p % 67108864;
			text_a = t12866_a;
			text_o = t12867_o;
			text_n = t12868_n;
		}
		return this._strings.getItem(this._strings.getOrAddCharSpan(text_a, text_o, text_n));
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t12870_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t12870_t.$1;
		JourneyToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t12871_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t12871_t.$1;
		int column = t12871_t.$2;
		String? t12872_p;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t12872_p = this._expected) != null) && (t12872_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15]), <String?>["End", "Eof", "Skip", "Newline", "Journey", "Title", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Section", "TaskName", "TaskData", "Colon", "Invalid"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t12874_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t12874_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
