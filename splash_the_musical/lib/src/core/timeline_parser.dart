// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<TimelineToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late TimelineDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	String? _scriptError = null;
	PooledList<TimelineSection> _sections = PooledList<TimelineSection>();
	PooledList<TimelinePeriod> _periods = PooledList<TimelinePeriod>();
	PooledList<String> _events = PooledList<String>();
	PooledChars _scratch = PooledChars();
	TimelineSection? _section = null;
	TimelinePeriod? _period = null;
	TimelineToken _title = TimelineToken();
	TimelineToken _accTitle = TimelineToken();
	TimelineToken _accDescr = TimelineToken();

	TimelineParser.ofCharSpanTimelineTokenSpanDiagramParseContextTimelineDocument(Uint16List text_a, int text_o, int text_n, List<TimelineToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, TimelineDocument document) {
		int t15840_o = text_o;
		int t15841_n = text_n;
		this.text_a = text_a;
		this._text_o = t15840_o;
		this._text_n = t15841_n;
		int t15842_o = tokens_o;
		int t15843_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t15842_o;
		this._tokens_n = t15843_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	TimelineParser();

	TimelineParser._copy(TimelineParser other) {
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
		this._scriptError = other._scriptError;
		this._sections = other._sections.copy();
		this._periods = other._periods.copy();
		this._events = other._events.copy();
		this._scratch = other._scratch.copy();
		this._section = other._section;
		this._period = other._period;
		this._title = other._title;
		this._accTitle = other._accTitle;
		this._accDescr = other._accDescr;
	}

	TimelineParser copy() {
		return TimelineParser._copy(this);
	}

	static TimelineDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<TimelineToken> tokens = PooledList<TimelineToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t15848_p = text.asSpan();
			Uint16List t15845_a = text._items ?? emptyU16;
			int t15846_o = t15848_p ~/ 67108864;
			int t15847_n = t15848_p % 67108864;
			TimelineLexer.lex(t15845_a, t15846_o, t15847_n, tokens);
			TimelineDocument document = TimelineDocument();
			int t15852_p = text.asSpan();
			Uint16List t15849_a = text._items ?? emptyU16;
			int t15850_o = t15852_p ~/ 67108864;
			int t15851_n = t15852_p % 67108864;
			int t15856_p = tokens.asSpan();
			List<TimelineToken?> t15853_a = tokens._items ?? (const <TimelineToken?>[]);
			int t15854_o = t15856_p ~/ 67108864;
			int t15855_n = t15856_p % 67108864;
			TimelineParser parser = TimelineParser.ofCharSpanTimelineTokenSpanDiagramParseContextTimelineDocument(t15849_a, t15850_o, t15851_n, t15853_a, t15854_o, t15855_n, context, document);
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
		this._sections.dispose();
		this._periods.dispose();
		this._events.dispose();
		this._scratch.dispose();
	}

	TimelineToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	TimelineToken take() {
		TimelineToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		int t15858_s = this.peek;
		if (t15858_s == 4) {
		} else if (t15858_s == 5) {
			this._document.direction = 0;
		} else if (t15858_s == 6) {
			this._document.direction = 1;
		} else {
			return this.fail("'timeline', 'timeline_lr', 'timeline_td'");
		}
		this.take();
		while (true) {
			int t15859_s = this.peek;
			if (t15859_s == 3) {
				this.take();
				continue;
			} else if (t15859_s == 1) {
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
		int t15860_s = this.peek;
		if (t15860_s == 7) {
			this._title = this.take();
			return true;
		} else if (t15860_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_title_value'");
			}
			this._accTitle = this.take();
			return true;
		} else if (t15860_s == 10) {
			this.take();
			if (this.peek != 11) {
				return this.fail("'acc_descr_value'");
			}
			this._accDescr = this.take();
			return true;
		} else if (t15860_s == 12) {
			this._accDescr = this.take();
			return true;
		} else if (t15860_s == 13) {
			this.flushPeriods();
			int t15864_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15861_a = this.text_a;
			int t15862_o = t15864_p ~/ 67108864;
			int t15863_n = t15864_p % 67108864;
			this._section = TimelineSection(this.plain(t15861_a, t15862_o + 8, t15863_n - 8));
			this._sections.add(this._section!);
			return true;
		} else if (t15860_s == 15) {
			this.flushEvents();
			int t15868_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15865_a = this.text_a;
			int t15866_o = t15868_p ~/ 67108864;
			int t15867_n = t15868_p % 67108864;
			this._period = TimelinePeriod(this.plain(t15865_a, t15866_o, t15867_n));
			this._periods.add(this._period!);
			return true;
		} else if (t15860_s == 14) {
			if (this._period == null) {
				this._scriptError = "Cannot read properties of undefined (reading 'events')";
				return false;
			}
			int t15872_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15869_a = this.text_a;
			int t15870_o = t15872_p ~/ 67108864;
			int t15871_n = t15872_p % 67108864;
			this._events.add(this.plain(t15869_a, t15870_o + 2, t15871_n - 2));
			return true;
		} else {
			return this.fail("'title', 'acc_title', 'acc_descr', 'acc_descr_multiline_value', 'section', 'period', 'event', 'NEWLINE', 'EOF'");
		}
	}

	void flushEvents() {
		if (this._period != null) {
			List<String> t15873_l = this._period!.events;
			int t15877_p = this._events.asSpan();
			List<String?> t15874_a = this._events._items ?? (const <String?>[]);
			int t15875_o = t15877_p ~/ 67108864;
			int t15876_n = t15877_p % 67108864;
			for (int t15878_i = 0; t15878_i < t15876_n; t15878_i++) {
				t15873_l.add(t15874_a[t15875_o + t15878_i]!);
			}
		}
		this._events.truncate(0);
	}

	void flushPeriods() {
		List<TimelinePeriod> t15879_l = (this._section == null) ? this._document.periods : this._section!.periods;
		int t15883_p = this._periods.asSpan();
		List<TimelinePeriod?> t15880_a = this._periods._items ?? (const <TimelinePeriod?>[]);
		int t15881_o = t15883_p ~/ 67108864;
		int t15882_n = t15883_p % 67108864;
		for (int t15884_i = 0; t15884_i < t15882_n; t15884_i++) {
			t15879_l.add(t15880_a[t15881_o + t15884_i]!);
		}
		this._periods.truncate(0);
	}

	void finish() {
		this.flushEvents();
		this.flushPeriods();
		List<TimelineSection> t15885_l = this._document.sections;
		int t15889_p = this._sections.asSpan();
		List<TimelineSection?> t15886_a = this._sections._items ?? (const <TimelineSection?>[]);
		int t15887_o = t15889_p ~/ 67108864;
		int t15888_n = t15889_p % 67108864;
		for (int t15890_i = 0; t15890_i < t15888_n; t15890_i++) {
			t15885_l.add(t15886_a[t15887_o + t15890_i]!);
		}
		if (this._title.kind == 7) {
			int t15894_p = this._title.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15891_a = this.text_a;
			int t15892_o = t15894_p ~/ 67108864;
			int t15893_n = t15894_p % 67108864;
			this._document.diagramTitle = this.plain(t15891_a, t15892_o + 6, t15893_n - 6);
		}
		if (this._accTitle.kind == 9) {
			int t15898_p = this._accTitle.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15895_a = this.text_a;
			int t15896_o = t15898_p ~/ 67108864;
			int t15897_n = t15898_p % 67108864;
			int t15902_p = StateLexer.trim(t15895_a, t15896_o, t15897_n);
			Uint16List t15899_a = t15895_a;
			int t15900_o = t15902_p ~/ 67108864;
			int t15901_n = t15902_p % 67108864;
			this._document.accessibilityTitle = this.plain(t15899_a, t15900_o, t15901_n);
		}
		int t15903_p;
		if (((t15903_p = this._accDescr.kind) == 11) || (t15903_p == 12)) {
			int t15907_p = this._accDescr.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15904_a = this.text_a;
			int t15905_o = t15907_p ~/ 67108864;
			int t15906_n = t15907_p % 67108864;
			int t15911_p = StateLexer.trim(t15904_a, t15905_o, t15906_n);
			Uint16List t15908_a = t15904_a;
			int t15909_o = t15911_p ~/ 67108864;
			int t15910_n = t15911_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15908_a, t15909_o, t15910_n);
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t15915_p = this._scratch.asSpan();
		Uint16List t15912_a = this._scratch._items ?? emptyU16;
		int t15913_o = t15915_p ~/ 67108864;
		int t15914_n = t15915_p % 67108864;
		return String.fromCharCodes(t15912_a, t15913_o, t15913_o + t15914_n);
	}

	bool fail(String expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t15916_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t15916_t.$1;
		String? error = null;
		if ((error = this._scriptError) != null) {
			int at = math.min(this.current.start, this._text_n);
			(int, int) t15918_t = TextPosition.of(this.text_a, this._text_o, this._text_n, at);
			int errorLine = t15918_t.$1;
			int errorColumn = t15918_t.$2;
			context.addErrorStringIntInt(error!, (errorLine + bodyLine) - 1, errorColumn);
			return;
		}
		TimelineToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t15919_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t15919_t.$1;
		int column = t15919_t.$2;
		String message = (token.kind == 0) ? "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got 'end of input'" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${TimelineParser.terminal(token.kind)}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	static String terminal(int kind) {
		return (kind == 4) ? "timeline" : ((kind == 5) ? "timeline_lr" : ((kind == 6) ? "timeline_td" : ((kind == 16) ? "INVALID" : ((kind == 1) ? "EOF" : ((kind == 3) ? "NEWLINE" : ((kind == 7) ? "title" : ((kind == 8) ? "acc_title" : ((kind == 10) ? "acc_descr" : ((kind == 12) ? "acc_descr_multiline_value" : ((kind == 13) ? "section" : ((kind == 14) ? "event" : ((kind == 15) ? "period" : ((kind == 0) ? "End" : ((kind == 1) ? "Eof" : ((kind == 2) ? "Skip" : ((kind == 3) ? "Newline" : ((kind == 4) ? "Timeline" : ((kind == 5) ? "TimelineLr" : ((kind == 6) ? "TimelineTd" : ((kind == 7) ? "Title" : ((kind == 8) ? "AccTitle" : ((kind == 9) ? "AccTitleValue" : ((kind == 10) ? "AccDescr" : ((kind == 11) ? "AccDescrValue" : ((kind == 12) ? "AccDescrMultilineValue" : ((kind == 13) ? "Section" : ((kind == 14) ? "Event" : ((kind == 15) ? "Period" : ((kind == 16) ? "Invalid" : NumberFormat.toDecimal(kind, 0))))))))))))))))))))))))))))));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t15920_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t15920_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
