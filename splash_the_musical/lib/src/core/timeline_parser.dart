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
		int t16009_o = text_o;
		int t16010_n = text_n;
		this.text_a = text_a;
		this._text_o = t16009_o;
		this._text_n = t16010_n;
		int t16011_o = tokens_o;
		int t16012_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t16011_o;
		this._tokens_n = t16012_n;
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
			int t16017_p = text.asSpan();
			Uint16List t16014_a = text._items ?? emptyU16;
			int t16015_o = t16017_p ~/ 67108864;
			int t16016_n = t16017_p % 67108864;
			TimelineLexer.lex(t16014_a, t16015_o, t16016_n, tokens);
			TimelineDocument document = TimelineDocument();
			int t16021_p = text.asSpan();
			Uint16List t16018_a = text._items ?? emptyU16;
			int t16019_o = t16021_p ~/ 67108864;
			int t16020_n = t16021_p % 67108864;
			int t16025_p = tokens.asSpan();
			List<TimelineToken?> t16022_a = tokens._items ?? (const <TimelineToken?>[]);
			int t16023_o = t16025_p ~/ 67108864;
			int t16024_n = t16025_p % 67108864;
			TimelineParser parser = TimelineParser.ofCharSpanTimelineTokenSpanDiagramParseContextTimelineDocument(t16018_a, t16019_o, t16020_n, t16022_a, t16023_o, t16024_n, context, document);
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
		int t16027_s = this.peek;
		if (t16027_s == 4) {
		} else if (t16027_s == 5) {
			this._document.direction = 0;
		} else if (t16027_s == 6) {
			this._document.direction = 1;
		} else {
			return this.fail("'timeline', 'timeline_lr', 'timeline_td'");
		}
		this.take();
		while (true) {
			int t16028_s = this.peek;
			if (t16028_s == 3) {
				this.take();
				continue;
			} else if (t16028_s == 1) {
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
		int t16029_s = this.peek;
		if (t16029_s == 7) {
			this._title = this.take();
			return true;
		} else if (t16029_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_title_value'");
			}
			this._accTitle = this.take();
			return true;
		} else if (t16029_s == 10) {
			this.take();
			if (this.peek != 11) {
				return this.fail("'acc_descr_value'");
			}
			this._accDescr = this.take();
			return true;
		} else if (t16029_s == 12) {
			this._accDescr = this.take();
			return true;
		} else if (t16029_s == 13) {
			this.flushPeriods();
			int t16033_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t16030_a = this.text_a;
			int t16031_o = t16033_p ~/ 67108864;
			int t16032_n = t16033_p % 67108864;
			this._section = TimelineSection(this.plain(t16030_a, t16031_o + 8, t16032_n - 8));
			this._sections.add(this._section!);
			return true;
		} else if (t16029_s == 15) {
			this.flushEvents();
			int t16037_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t16034_a = this.text_a;
			int t16035_o = t16037_p ~/ 67108864;
			int t16036_n = t16037_p % 67108864;
			this._period = TimelinePeriod(this.plain(t16034_a, t16035_o, t16036_n));
			this._periods.add(this._period!);
			return true;
		} else if (t16029_s == 14) {
			if (this._period == null) {
				this._scriptError = "Cannot read properties of undefined (reading 'events')";
				return false;
			}
			int t16041_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t16038_a = this.text_a;
			int t16039_o = t16041_p ~/ 67108864;
			int t16040_n = t16041_p % 67108864;
			this._events.add(this.plain(t16038_a, t16039_o + 2, t16040_n - 2));
			return true;
		} else {
			return this.fail("'title', 'acc_title', 'acc_descr', 'acc_descr_multiline_value', 'section', 'period', 'event', 'NEWLINE', 'EOF'");
		}
	}

	void flushEvents() {
		if (this._period != null) {
			List<String> t16042_l = this._period!.events;
			int t16046_p = this._events.asSpan();
			List<String?> t16043_a = this._events._items ?? (const <String?>[]);
			int t16044_o = t16046_p ~/ 67108864;
			int t16045_n = t16046_p % 67108864;
			for (int t16047_i = 0; t16047_i < t16045_n; t16047_i++) {
				t16042_l.add(t16043_a[t16044_o + t16047_i]!);
			}
		}
		this._events.truncate(0);
	}

	void flushPeriods() {
		List<TimelinePeriod> t16048_l = (this._section == null) ? this._document.periods : this._section!.periods;
		int t16052_p = this._periods.asSpan();
		List<TimelinePeriod?> t16049_a = this._periods._items ?? (const <TimelinePeriod?>[]);
		int t16050_o = t16052_p ~/ 67108864;
		int t16051_n = t16052_p % 67108864;
		for (int t16053_i = 0; t16053_i < t16051_n; t16053_i++) {
			t16048_l.add(t16049_a[t16050_o + t16053_i]!);
		}
		this._periods.truncate(0);
	}

	void finish() {
		this.flushEvents();
		this.flushPeriods();
		List<TimelineSection> t16054_l = this._document.sections;
		int t16058_p = this._sections.asSpan();
		List<TimelineSection?> t16055_a = this._sections._items ?? (const <TimelineSection?>[]);
		int t16056_o = t16058_p ~/ 67108864;
		int t16057_n = t16058_p % 67108864;
		for (int t16059_i = 0; t16059_i < t16057_n; t16059_i++) {
			t16054_l.add(t16055_a[t16056_o + t16059_i]!);
		}
		if (this._title.kind == 7) {
			int t16063_p = this._title.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16060_a = this.text_a;
			int t16061_o = t16063_p ~/ 67108864;
			int t16062_n = t16063_p % 67108864;
			this._document.diagramTitle = this.plain(t16060_a, t16061_o + 6, t16062_n - 6);
		}
		if (this._accTitle.kind == 9) {
			int t16067_p = this._accTitle.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16064_a = this.text_a;
			int t16065_o = t16067_p ~/ 67108864;
			int t16066_n = t16067_p % 67108864;
			int t16071_p = StateLexer.trim(t16064_a, t16065_o, t16066_n);
			Uint16List t16068_a = t16064_a;
			int t16069_o = t16071_p ~/ 67108864;
			int t16070_n = t16071_p % 67108864;
			this._document.accessibilityTitle = this.plain(t16068_a, t16069_o, t16070_n);
		}
		int t16072_p;
		if (((t16072_p = this._accDescr.kind) == 11) || (t16072_p == 12)) {
			int t16076_p = this._accDescr.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16073_a = this.text_a;
			int t16074_o = t16076_p ~/ 67108864;
			int t16075_n = t16076_p % 67108864;
			int t16080_p = StateLexer.trim(t16073_a, t16074_o, t16075_n);
			Uint16List t16077_a = t16073_a;
			int t16078_o = t16080_p ~/ 67108864;
			int t16079_n = t16080_p % 67108864;
			this._document.accessibilityDescription = this.plain(t16077_a, t16078_o, t16079_n);
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t16084_p = this._scratch.asSpan();
		Uint16List t16081_a = this._scratch._items ?? emptyU16;
		int t16082_o = t16084_p ~/ 67108864;
		int t16083_n = t16084_p % 67108864;
		return String.fromCharCodes(t16081_a, t16082_o, t16082_o + t16083_n);
	}

	bool fail(String expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t16085_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t16085_t.$1;
		String? error = null;
		if ((error = this._scriptError) != null) {
			int at = math.min(this.current.start, this._text_n);
			(int, int) t16087_t = TextPosition.of(this.text_a, this._text_o, this._text_n, at);
			int errorLine = t16087_t.$1;
			int errorColumn = t16087_t.$2;
			context.addErrorStringIntInt(error!, (errorLine + bodyLine) - 1, errorColumn);
			return;
		}
		TimelineToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t16088_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t16088_t.$1;
		int column = t16088_t.$2;
		String message = (token.kind == 0) ? "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got 'end of input'" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${TimelineParser.terminal(token.kind)}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	static String terminal(int kind) {
		return (kind == 4) ? "timeline" : ((kind == 5) ? "timeline_lr" : ((kind == 6) ? "timeline_td" : ((kind == 16) ? "INVALID" : ((kind == 1) ? "EOF" : ((kind == 3) ? "NEWLINE" : ((kind == 7) ? "title" : ((kind == 8) ? "acc_title" : ((kind == 10) ? "acc_descr" : ((kind == 12) ? "acc_descr_multiline_value" : ((kind == 13) ? "section" : ((kind == 14) ? "event" : ((kind == 15) ? "period" : ((kind == 0) ? "End" : ((kind == 1) ? "Eof" : ((kind == 2) ? "Skip" : ((kind == 3) ? "Newline" : ((kind == 4) ? "Timeline" : ((kind == 5) ? "TimelineLr" : ((kind == 6) ? "TimelineTd" : ((kind == 7) ? "Title" : ((kind == 8) ? "AccTitle" : ((kind == 9) ? "AccTitleValue" : ((kind == 10) ? "AccDescr" : ((kind == 11) ? "AccDescrValue" : ((kind == 12) ? "AccDescrMultilineValue" : ((kind == 13) ? "Section" : ((kind == 14) ? "Event" : ((kind == 15) ? "Period" : ((kind == 16) ? "Invalid" : NumberFormat.toDecimal(kind, 0))))))))))))))))))))))))))))));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t16089_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t16089_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
